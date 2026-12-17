using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Masters;
using atACC.CRM.Transactions.User_Controls;
using atACC.ADM.Masters;
using atACC.Common.SubForms;

namespace atACC.CRM.Transactions
{
    public partial class frmWarrantyRenewal : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        WarrantyRenewalHDR entWarrantyRenewalHDR;
        List<WarrantyRenewalHDR> entWarrantyRenewalHDRs;
        WarrantyRenewalDTL entWarrantyRenewalDTL;
        List<WarrantyRenewalDTL> entWarrantyRenewalDTLs;
        List<WarrantyRenewalDTL> entOldWarrantyRenewalDTLs;
        List<WarrantyRenewalPayment> entWarrantyRenewalPayments;
        List<WarrantyRenewalPayment> entOldWarrantyRenewalPayments;
        VoucherHDR entVoucherHdrPayment;
        CommonLibClasses objLib;
        ANIHelper3 aniHelper;
        string NumberFormat;
        string QtyFormat;
        string sKeyChar = "";
        bool onLoad = false;
        bool blnPartyUnderCashInHand;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        int PartyAccID, PartyID;
        #endregion

        #region Constructor
        public frmWarrantyRenewal()
        {
            InitializeComponent();
            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = MessageKeys.MsgSendEmail;
            mnuSendEmail.Image = Properties.Resources.Mail;
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);

            ToolStripMenuItem mnuSendSMS = new ToolStripMenuItem();
            mnuSendSMS.BackColor = Color.White;
            mnuSendSMS.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendSMS.Text = MessageKeys.MsgSendSMS;
            mnuSendSMS.Image = Properties.Resources.SMS;
            mnuSendSMS.Click += new EventHandler(mnuSendSMS_Click);
            ShareMenu.Items.Add(mnuSendSMS);
        }
        #endregion

        #region Share Methods
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        void mnuSendSMS_Click(object sender, EventArgs e)
        {
            SendSMS();
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (txtParty.Text == "") 
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entWarrantyRenewalHDR != null && entWarrantyRenewalHDR.id != null && entWarrantyRenewalHDR.id != 0)
                {
                    string sTo = "";
                    int iPartyID = txtParty.Tag.ToInt32();
                    sTo = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault().Email;
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgReceiverEmailIdNotSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sExportPath = Application.StartupPath + "\\Temp\\CRMWarrantyRenewal_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.WarrantyRenewal;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                                .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                                .Replace("@PartyName@", txtParty.Name)
                                .Replace("@CompanyName@", dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault().CompanyName)
                                .Replace("@Remarks@", txtRemarks.Text);
                    _mailHelper.sSubject = MessageKeys.MsgWarrantyRenewal;
                    _mailHelper.sBody = sBody;
                    if (GlobalFunctions.blnConfirmationForEmail)
                    {
                        EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject, _mailHelper.sBody);
                        if (emailConfirm.ShowDialog() == DialogResult.OK)
                        {
                            _mailHelper.sSubject = emailConfirm.sSubject;
                            _mailHelper.sBody = emailConfirm.sBody;
                        }
                        this.Cursor = Cursors.WaitCursor;
                    }
                    if (entWarrantyRenewalHDR.id != 0) 
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM Warranty Renewal", entWarrantyRenewalHDR.id, 0, true, sExportPath);
                        if (File.Exists(sExportPath))
                        {
                            _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                        }
                    }
                    _mailHelper.SendEmail();
                    if (File.Exists(sExportPath))
                    {
                        File.Delete(sExportPath);
                    }
                    atMessageBox.Show(MessageKeys.MsgMailSendSuccessfully);
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private bool SendSMS()
        {
            if (txtParty.Text == "") 
            {
                errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                return false;
            }
            if (entWarrantyRenewalHDR == null || entWarrantyRenewalHDR.id == null || entWarrantyRenewalHDR.id == 0) 
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iPartyID = txtParty.Tag.ToInt32();
                string iMobileNumber = dbCRM.PartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault().Email;
                if (txtVoucherNo.Text.Trim() == "") { return false; } 
                if (iMobileNumber == "")
                {
                    atMessageBox.Show(MessageKeys.MsgReceiverMobileNumberNotSet);
                    return false;
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.WarrantyRenewal;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text)
                                .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                                .Replace("@PartyName@", txtParty.Name)
                                .Replace("@CompanyName@", dbCRM.CRMPartyDTLs.Where(x => x.FK_PartyID == iPartyID).SingleOrDefault().CompanyName)
                                .Replace("@Remarks@", txtRemarks.Text);

                string sResult = SMSHelper.SendSMSBash(iMobileNumber, sMessage);
                MessageBox.Show("SMS : " + sResult);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion

        #region Private Methods
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMWarrantyRenewal, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductOrService()
        {
            var items = new[] {
                      new { Text = "Product", Value = 1 },
                      new { Text = "Service", Value = 2 },
            };
            col_ProductOrService.DisplayMember = "Text";
            col_ProductOrService.ValueMember = "Value";
            col_ProductOrService.DataSource = items;
        }
        private void PopulateRenewedBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbRenewedBy, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                lblTotalPaymentValue.Format = NumberFormat;
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                Col_SerialNo1.Visible = GlobalFunctions.blnSerialNumberTracking;
                Col_SerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entWarrantyRenewalHDR = new WarrantyRenewalHDR();
            entWarrantyRenewalDTLs = new List<WarrantyRenewalDTL>();
            entOldWarrantyRenewalDTLs = new List<WarrantyRenewalDTL>();
            entWarrantyRenewalPayments = new List<WarrantyRenewalPayment>();
            entOldWarrantyRenewalPayments = new List<WarrantyRenewalPayment>();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper3();
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            PartyAccID = PartyID = 0;
            sKeyChar = string.Empty;
        }
        private void BindWarrantyRenewalDTL()
        {
            try
            {
                dgWarrantyDeatils.AutoGenerateColumns = false;
                dgWarrantyDeatils.DataSource = null;
                bindWarrantyRenewalDTL.DataSource = null;
                bindWarrantyRenewalDTL.DataSource = entWarrantyRenewalDTLs;
                dgWarrantyDeatils.DataSource = bindWarrantyRenewalDTL;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcTotals()
        {
            try
            {
                if (entWarrantyRenewalPayments.Count > 0)
                {
                    lblTotalPaymentValue.Value = entWarrantyRenewalPayments.Sum(x => x.Payment).ToDecimal();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadCurrentSerialNo()
        {
            if (dgWarrantyDeatils.CurrentRow == null) { return; }
            if (!bindWarrantyRenewalDTL.AllowNew) { return; }
            if (dgWarrantyDeatils.CurrentRow.Cells[Col_StartDate.Name].Value == null)
            {
                dgWarrantyDeatils.CurrentRow.Cells[Col_StartDate.Name].Value = DateTime.Now;
            }
            if (dgWarrantyDeatils.CurrentRow.Cells[Col_EndDate.Name].Value == null)
            {
                dgWarrantyDeatils.CurrentRow.Cells[Col_EndDate.Name].Value = DateTime.Now;
            }
            dgWarrantyDeatils.CurrentRow.Cells[col_SlNo.Name].Value = dgWarrantyDeatils.CurrentRow.Cells[col_SlNo.Name].RowIndex + 1;
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgWarrantyDeatils.Rows)
            {
                row.Cells[col_SlNo.Name].Value = i;
                i = i + 1;
            }
        }
        private WarrantyRenewalDTL getCurrentProductOrService()
        {
            try
            {
                if (dgWarrantyDeatils.CurrentRow != null)
                {
                    WarrantyRenewalDTL dtl = (WarrantyRenewalDTL)dgWarrantyDeatils.CurrentRow.DataBoundItem;
                    return dtl;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PostVoucher()
        {
            bool blnNewPaymentRecord = true;
            entVoucherHdrPayment = new VoucherHDR();
            if (!NewRecord)
            {
                if ((entWarrantyRenewalHDR.PaymentVoucherHDRID ?? 0) != 0) 
                {
                    entVoucherHdrPayment = dbCRM.VoucherHDRs.Where(x => x.id == entWarrantyRenewalHDR.PaymentVoucherHDRID).SingleOrDefault();
                    blnNewPaymentRecord = false;
                }
            }

            int iCashorPartyAccountID = PartyAccID;
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iCashorPartyAccountID);

            #region Payment Posting
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entWarrantyRenewalPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                int CompanyCurrency = dbCRM.CRMCompanies.Where(x => x.id == 2).SingleOrDefault().FK_Currency.ToInt32();

                //Voucher Hdr Entry
                CRMGlobalMethods.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value, CompanyCurrency, 0, txtVoucherNo.Text, "CRM-WRLP");

                decimal dcExRate = 1;
                foreach (WarrantyRenewalPayment payment in entWarrantyRenewalPayments)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            // Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * -1, "", txtRemarks.Text);
                        }
                    }
                    #endregion

                    #region Non Cash
                    else
                    {
                        int iSelectedBankAccount = (int)payment.FK_AccountID;
                        int CashorPartyAccountID = txtParty.Tag.ToInt32();
                        string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                        if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            string sCreditCardReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.CreditCardReceived_16);
                            // Debit to Credit Card Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * -1, "", txtRemarks.Text);
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            //Credit From Credit Card Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            string sChequeReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.ChequesReceived_15);

                            //Debit to Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            //Credit From Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), "", txtRemarks.Text);
                            //Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), "", txtRemarks.Text);
                        }
                    }
                    #endregion

                    #region Sales Account Posting
                    CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, "Service Sales Account", dcExRate, lblTotalPaymentValue.Value, "", "Warranty Renewal Payment -" + txtParty.Text);
                    CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, 302386, txtParty.Text, dcExRate, lblTotalPaymentValue.Value * -1, "", "Warranty Renewal Payment -" + txtParty.Text);
                    #endregion
                }
                List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
                CRMGlobalMethods.PostVoucher(blnNewPaymentRecord, entVoucherHdrPayment, entVoucherDtlsPayment, ref dbCRM, entAnalysisDTLs);
            }
            #endregion
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.WarrantyRenewalHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.Items.Clear();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            dbCRM = atContext3.CreateContext();
            int _id = dbCRM.WarrantyRenewalHDRs
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        #endregion

        #region Form Events
        private void frmWarrantyRenewal_Load(object sender, EventArgs e)
        {
            txtParty.Focus();
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtParty.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedPartyID;
                    PartyID = frm.SelectedPartyID;
                    PartyAccID = frm.SelectedAccountID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    PartyAccID = PartyID = 0;
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewReneweddBy_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateRenewedBy();
                        cmbRenewedBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            frmWarrantyRenewalPayment frm = new frmWarrantyRenewalPayment(ref entWarrantyRenewalPayments, NumberFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotals();
            } 
        }
        #endregion

        #region Grid Events
        private void dgWarrantyDeatils_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgWarrantyDeatils.CurrentCell.OwningColumn.Name == col_ProductOrService.Name)
            {
                dgWarrantyDeatils.NotifyCurrentCellDirty(true);
                dgWarrantyDeatils.BeginEdit(true);
            }
        }
        private void dgWarrantyDeatils_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

        }
        private void dgWarrantyDeatils_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        private void dgWarrantyDeatils_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                    }
                }
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void dgWarrantyDeatils_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
        }
        private void dgWarrantyDeatils_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgWarrantyDeatils.CurrentCell.OwningColumn.Name == Col_Name.Name)
            {
                if (e.KeyChar == (char)(Keys.Return)) { return; }
                if (e.KeyChar == (char)(Keys.Escape)) { return; }
                if (e.KeyChar == (char)(Keys.Back)) { return; }
                if (sKeyChar == string.Empty) { return; }
                e.Handled = true;
                dgWarrantyDeatils.CurrentRow.ErrorText = "";
                WarrantyRenewalDTL warrantyrenewaldtl = getCurrentProductOrService();
                if (warrantyrenewaldtl.ProductOrServiceType == null)
                {
                    dgWarrantyDeatils.CurrentRow.ErrorText = MessageKeys.MsgTypeMustBeSpecified;
                    return;
                }
                if (warrantyrenewaldtl.ProductOrServiceType == 1)
                {
                    ProductSearchView frm = new ProductSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        warrantyrenewaldtl.FK_ProductID = frm.selectedProductID;
                        warrantyrenewaldtl.FK_serviceID = null;
                        dgWarrantyDeatils.CurrentCell = dgWarrantyDeatils.CurrentRow.Cells[Col_ItemNote.Name];
                        warrantyrenewaldtl.Name = frm.selectedProductName;
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
                else
                {
                    ServiceSearchView frm = new ServiceSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        warrantyrenewaldtl.FK_ProductID = null;
                        warrantyrenewaldtl.FK_serviceID = frm.selectedServiceID;
                        warrantyrenewaldtl.Name = frm.selectedServiceName;
                        dgWarrantyDeatils.CurrentCell = dgWarrantyDeatils.CurrentRow.Cells[Col_ItemNote.Name];
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
            }
        }
        #endregion

        #region Framework Events
        private void frmWarrantyRenewal_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper3();
                ShareButton.Visible = true;
                SettingsButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmWarrantyRenewal_atAfterInitialise()
        {
            try
            {
                LoadSettings();
                FnClearAll();
                PopulateRenewedBy();
                PopulateProductOrService();
                BindWarrantyRenewalDTL();
                GetSeqNo();
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmWarrantyRenewal_atNewClick(object source)
        {
            try
            {
                LoadSettings();
                FnClearAll();
                PopulateRenewedBy();
                PopulateProductOrService();
                BindWarrantyRenewalDTL();
                GetSeqNo();
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmWarrantyRenewal_atValidate(object source)
        {
            try
            {
                if (txtParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    txtParty.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (entWarrantyRenewalDTLs.Count == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneRowMustBeEntered);
                    return false;
                }
                foreach (DataGridViewRow drow in dgWarrantyDeatils.Rows) 
                {
                    WarrantyRenewalDTL wdtl = (WarrantyRenewalDTL)drow.DataBoundItem;
                    if (wdtl != null && wdtl.EndDate < wdtl.StartDate)
                    {
                        drow.ErrorText = MessageKeys.MsgEndDateCanotBeLessThanStartDate;
                        dgWarrantyDeatils.CurrentCell = drow.Cells[Col_EndDate.Name]; 
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmWarrantyRenewal_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entWarrantyRenewalHDR = new WarrantyRenewalHDR();
                    entWarrantyRenewalHDR.CreatedDate = DateTime.Now;
                }

                #region Voucher Posting
                PostVoucher();
                if (entWarrantyRenewalPayments.Count() > 0)
                {
                    entWarrantyRenewalHDR.PaymentVoucherHDRID = entVoucherHdrPayment.id;
                }
                else
                {
                    CRMGlobalMethods.DeleteVoucher(entWarrantyRenewalHDR.PaymentVoucherHDRID, ref dbCRM);
                    entWarrantyRenewalHDR.PaymentVoucherHDRID = null;
                }
                #endregion

                #region Save Data into WarrantyRenewalHDR
                entWarrantyRenewalHDR.ModifiedDate = DateTime.Now;
                entWarrantyRenewalHDR.ContextID = (int)EnContextID.CRM_frmWarrantyRenewal;
                entWarrantyRenewalHDR.LocationID = GlobalFunctions.LoginLocationID;
                entWarrantyRenewalHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entWarrantyRenewalHDR.VoucherNo = txtVoucherNo.Text;
                entWarrantyRenewalHDR.VoucherDate = dtVoucherDate.Value;
                entWarrantyRenewalHDR.PartyID = PartyID;
                entWarrantyRenewalHDR.FK_AccountID = PartyAccID;
                entWarrantyRenewalHDR.Remarks = txtRemarks.Text.ToString();
                entWarrantyRenewalHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                if (cmbRenewedBy.SelectedValue != null && cmbRenewedBy.SelectedValue.ToInt32() != 0)
                {
                    entWarrantyRenewalHDR.FK_RenewedBy = cmbRenewedBy.SelectedValue.ToInt32();
                }
                entWarrantyRenewalHDR.Cancelled = false;
                if (NewRecord)
                {
                    dbCRM.WarrantyRenewalHDRs.AddObject(entWarrantyRenewalHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entWarrantyRenewalHDR, EntityState.Modified);
                }
                #endregion

                #region Removing Deleted DTLs
                var d1 = entOldWarrantyRenewalDTLs.Select(x => new { id = x.id });
                var d2 = entWarrantyRenewalDTLs.Select(y => new { id = y.id });
                var deleteddetails = d1.Except(d2);
                foreach (var deletedItem in deleteddetails)
                {
                    WarrantyRenewalDTL delt = entOldWarrantyRenewalDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.WarrantyRenewalDTLs.DeleteObject(delt);
                }
                #endregion

                #region Adding or Updating DTLs
                foreach (WarrantyRenewalDTL entWarrantyRenewalDTL in entWarrantyRenewalDTLs)
                {
                    if (entWarrantyRenewalDTL.EndDate != null)
                    {
                        entWarrantyRenewalDTL.FK_WarrantyRenewalHDRID = entWarrantyRenewalHDR.id;
                        entWarrantyRenewalDTL.ProductOrService = (byte)entWarrantyRenewalDTL.ProductOrServiceType;
                        if (dbCRM.WarrantyRenewalDTLs.Where(x => x.id == entWarrantyRenewalDTL.id).ToList().Count == 0)
                        {
                            dbCRM.WarrantyRenewalDTLs.AddObject(entWarrantyRenewalDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entWarrantyRenewalDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Removing Deleted Payments
                var p1 = entOldWarrantyRenewalPayments.Select(x => new { id = x.id });
                var p2 = entWarrantyRenewalPayments.Select(y => new { id = y.id }); 
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    WarrantyRenewalPayment delItPay = entOldWarrantyRenewalPayments.Where(x => x.id == deletedItem.id).First();
                    dbCRM.WarrantyRenewalPayments.DeleteObject(delItPay);
                }
                #endregion

                #region Adding or Updating Payments
                foreach (WarrantyRenewalPayment entPaymentDTL in entWarrantyRenewalPayments)
                {
                    if (entPaymentDTL.Payment != 0)
                    {
                        entPaymentDTL.FK_WarrantyRenewalHDRID = entWarrantyRenewalHDR.id;
                        if (entPaymentDTL.FK_MVInstrumentTypeID == 0)
                        {
                            entPaymentDTL.FK_MVInstrumentTypeID = null;
                        }
                        if (dbCRM.AdvancePaymentDTLs.Where(x => x.id == entPaymentDTL.id).ToList().Count == 0)
                        {
                            dbCRM.WarrantyRenewalPayments.AddObject(entPaymentDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entPaymentDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                
                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_WarrantyRenewalVoucherNo"))
                    {
                        return frmWarrantyRenewal_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmWarrantyRenewal_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginWarranty)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginWarranty)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginWarranty)
                {
                    SendSMS();
                }
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void frmWarrantyRenewal_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entWarrantyRenewalHDRs = dbCRM.WarrantyRenewalHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entWarrantyRenewalHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Party = x.TB_ADM_Party.Name
                }).OrderByDescending(x => x.id); 
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            dbCRM = atContext3.CreateContext();
            onLoad = true;
            entWarrantyRenewalHDR = dbCRM.WarrantyRenewalHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entWarrantyRenewalHDR != null)
            {
                txtVoucherNo.Text = entWarrantyRenewalHDR.VoucherNo;
                dtVoucherDate.Value = entWarrantyRenewalHDR.VoucherDate.Value;
                txtParty.Text = entWarrantyRenewalHDR.TB_ADM_Party.Name;
                txtParty.Tag = entWarrantyRenewalHDR.TB_ADM_Party.id;
                txtRemarks.Text = entWarrantyRenewalHDR.Remarks;
                PartyID = entWarrantyRenewalHDR.TB_ADM_Party.id;
                PartyAccID = entWarrantyRenewalHDR.TB_ADM_Party.FK_Account.toInt32();
                if (entWarrantyRenewalHDR.FK_RenewedBy != null)
                {
                    cmbRenewedBy.SelectedValue = entWarrantyRenewalHDR.FK_RenewedBy;
                }
                else
                {
                    cmbRenewedBy.SelectedIndex = -1;
                }

                entWarrantyRenewalDTLs = dbCRM.WarrantyRenewalDTLs.Where(x => x.FK_WarrantyRenewalHDRID == ID).ToList();
                foreach(WarrantyRenewalDTL dtl in entWarrantyRenewalDTLs)
                {
                    dtl.ProductOrServiceType = dtl.ProductOrService;
                    if (dtl.ProductOrService == 1)
                    {
                        dtl.Name = dbCRM.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault().Name;
                    }
                    else
                    {
                        dtl.Name = dbCRM.Services.Where(x => x.id == dtl.FK_serviceID).SingleOrDefault().ServiceName;
                    }
                }
                entOldWarrantyRenewalDTLs = new List<WarrantyRenewalDTL>(entWarrantyRenewalDTLs);

                entWarrantyRenewalPayments = dbCRM.WarrantyRenewalPayments.Where(x => x.FK_WarrantyRenewalHDRID == ID).ToList();
                entOldWarrantyRenewalPayments = new List<WarrantyRenewalPayment>(entWarrantyRenewalPayments);
                BindWarrantyRenewalDTL();
                CalcTotals();
                onLoad = false;
            }
        }
        private bool frmWarrantyRenewal_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mWarrantyRenewal = new { id = 0, VoucherNo = "", Party = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mWarrantyRenewal).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool frmWarrantyRenewal_atPrint(object source)
        {
            try
            {
                if (entWarrantyRenewalHDR.id == 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM Warranty Renewal", entWarrantyRenewalHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmWarrantyRenewal_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void frmWarrantyRenewal_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = false;
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmWarrantyRenewal_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                CRMGlobalMethods.DeleteVoucher(entWarrantyRenewalHDR.PaymentVoucherHDRID, ref dbCRM);
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entWarrantyRenewalHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entWarrantyRenewalHDR, EntityState.Modified);
                }
                else
                {
                    foreach (WarrantyRenewalPayment Payment in entWarrantyRenewalPayments) //**Delete Payments ** 
                    {
                        dbCRM.WarrantyRenewalPayments.DeleteObject(Payment);
                    }
                    foreach (WarrantyRenewalDTL dtl in entWarrantyRenewalDTLs) //**Delete Details** 
                    {
                        dbCRM.WarrantyRenewalDTLs.DeleteObject(dtl); 
                    }
                    dbCRM.DeleteObject(entWarrantyRenewalHDR); 
                }
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmWarrantyRenewal_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}
