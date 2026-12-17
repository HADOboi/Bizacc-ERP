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
using atACC.CRM.Masters.Forms;
namespace atACC.CRM.Transactions
{
    public partial class frmAdvancePayment : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        AdvancePaymentHDR entAdvancePaymentHDR;
        List<AdvancePaymentHDR> entAdvancePaymentHDRs;
        List<AdvancePaymentDTL> entAdvancePaymentDTLs;
        List<AdvancePaymentDTL> entOldAdvancePaymentDTLs;
        List<MasterValue> entPaymentModes;
        List<MasterValue> entCardTypes;
        List<MasterValue> entInstrumentStatus;
        bool blnPartyUnderCashInHand;
        decimal dcmGrandAmount;
        List<AccountLedger> entCashOrBankAccounts;
        List<AccountLedger> entCashAccounts;
        VoucherHDR entVoucherHdrPayment;
        ANIHelper3 aniHelper;
        string NumberFormat;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmAdvancePayment()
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
                if (txtDealVoucherNo.Text == "")
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entAdvancePaymentHDR != null && entAdvancePaymentHDR.id != null && entAdvancePaymentHDR.id != 0)
                {
                    string sTo = "";
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                    sTo = entDealAddHDR.Email;
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgReceiverEmailIdNotSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sExportPath = Application.StartupPath + "\\Temp\\DealAdvancePayment_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.DealAdvancePayment;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@DealName@", txtDealName.Text)
                    .Replace("@DealOwner@", txtCustomer.Text)
                    .Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString())
                    .Replace("@TotalPayment@", lblTotalPayment.Text)
                    .Replace("@Comments@", txtComments.Text);
                    _mailHelper.sSubject = MessageKeys.MsgAdvancePayment;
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
                    if (entAdvancePaymentHDR.id != 0) 
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM Advance Payment", entAdvancePaymentHDR.id, 0, true, sExportPath);
                        if (File.Exists(sExportPath))
                        {
                            _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                        }
                    }
                    _mailHelper.SendEmail();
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
            if (txtDealVoucherNo.Text == "")
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgRecordNotFound);
                return false;
            }
            if (entAdvancePaymentHDR == null || entAdvancePaymentHDR.id == null || entAdvancePaymentHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            try
            {
                int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == iDealHDRID).SingleOrDefault();
                if (txtDealVoucherNo.Text.Trim() == "") { return false; }
                if (entDealAddHDR.MobileNumber == "")
                {
                    atMessageBox.Show(MessageKeys.MsgReceiverMobileNumberNotSet);
                    return false;
                }
                MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.DealDemo;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@DealName@", txtDealName.Text);
                sMessage = sMessage.Replace("@DealOwner@", txtCustomer.Text);
                sMessage = sMessage.Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString());
                sMessage = sMessage.Replace("@TotalPayment@", lblTotalPayment.Text);
                sMessage = sMessage.Replace("@Comments@", txtComments.Text);
                string sResult = SMSHelper.SendSMSBash(entDealAddHDR.MobileNumber, sMessage);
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMAdvancePayment, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCashier()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbCashier, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entAdvancePaymentHDR = new AdvancePaymentHDR();
            entAdvancePaymentHDRs = new List<AdvancePaymentHDR>();
            entAdvancePaymentDTLs = new List<AdvancePaymentDTL>();
            entOldAdvancePaymentDTLs = new List<AdvancePaymentDTL>();
            entVoucherHdrPayment = new VoucherHDR();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper3();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            txtDealVoucherNo.Tag = null;
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atDealInfo.Visible = false; atDealInfo.DealRating = 0;
            lblParty.Enabled = txtParty.Enabled = false;
        }
        private void LoadSettings()
        {
            try
            {
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                colAmount.DefaultCellStyle.Format = NumberFormat;
                lblTotalPayment.Format = NumberFormat;
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateEntities()
        {
            try
            {
                entCashOrBankAccounts = dbCRM.AccountLedgers.Where(x => x.FK_AccountGroupID == (int)ENAccountGroups.CashinHand || x.FK_AccountGroupID == (int)ENAccountGroups.Banks)
                  .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                  .OrderBy(x => x.LedgerName).ToList();
                entCashAccounts = dbCRM.AccountLedgers.Where(x => x.FK_AccountGroupID == 25)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x => x.LedgerName).ToList();

                List<int> excludeModes = new List<int>();
                excludeModes.Add((int)ENMVInstrumentType.DD);
                excludeModes.Add((int)ENMVInstrumentType.OnlineBanking);
                excludeModes.Add((int)ENMVInstrumentType.EWallet);

                List<int> PaymentMode = new List<int>();
                PaymentMode.Add((int)ENMVInstrumentType.CreditCard);
                PaymentMode.Add((int)ENMVInstrumentType.Cheque);
                PaymentMode.Add((int)ENMVInstrumentType.DD);
                PaymentMode.Add((int)ENMVInstrumentType.OnlineBanking);
                PaymentMode.Add((int)ENMVInstrumentType.EWallet);

                entCardTypes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x => x.Name).ToList();
                entPaymentModes = new List<MasterValue>();
                if (blnPartyUnderCashInHand)
                {
                    entPaymentModes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                        && (!excludeModes.Contains(x.id)) && (PaymentMode.Contains(x.id))
                        ).OrderBy(x => x.Name).ToList();
                }
                else
                {
                    entPaymentModes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                         && (PaymentMode.Contains(x.id))).OrderBy(X => X.Name).ToList();
                    MasterValue mvCash = new MasterValue();
                    mvCash.Name = mvCash.Description = MessageKeys.MsgCash;
                    mvCash.id = 0;
                    entPaymentModes.Add(mvCash);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                colCardType.DisplayMember = "Description";
                colCardType.ValueMember = "id";
                colCardType.DataSource = entCardTypes;

                colMode.DisplayMember = "Description";
                colMode.ValueMember = "id";
                colMode.DataSource = entPaymentModes;

                colInstrumentStatus.DataSource = entInstrumentStatus;
                colInstrumentStatus.DisplayMember = "Description";
                colInstrumentStatus.ValueMember = "id";

                colAccount.DisplayMember = "LedgerName";
                colAccount.ValueMember = "id";
                colAccount.DataSource = entCashOrBankAccounts;

                PopulateCashier();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadDealInfo(int DealHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("DealHDRID", DealHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetDealDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atDealInfo.DealName = row["DealName"].ToString();
                atDealInfo.MobileNo = row["MobileNumber"].ToString();
                atDealInfo.DealSource = row["DealSource"].ToString();
                atDealInfo.DealMode = row["DealMode"].ToString();
                atDealInfo.DealStatus = row["DealStatus"].ToString();
                atDealInfo.DealStage = row["DealStage"].ToString();
                atDealInfo.DealRating = row["RatingOfDeal"].ToInt32();
            }
        }
        private void GetParty(int DealHDRID)
        {
            CRMPartyDTL dtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == DealHDRID).SingleOrDefault();
            if (dtl != null)
            {
                Party pty = dbCRM.Parties.Where(x => x.id == dtl.FK_PartyID).SingleOrDefault();
                txtParty.Text = pty.Name;
                txtParty.Tag = pty.FK_Account;
            }
            else
            {
                txtParty.Text = "";
                txtParty.Tag = null;
            }
        }
        private void ApplyZeroToInstrumentTypeID()
        {
            try
            {
                foreach (AdvancePaymentDTL _AdvancePay in entAdvancePaymentDTLs)
                {
                    if (_AdvancePay.FK_MVInstrumentTypeID == null)
                    {
                        _AdvancePay.FK_MVInstrumentTypeID = 0;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgPayment.AutoGenerateColumns = false;
                dgPayment.DataSource = null;
                bindPayment.DataSource = null;
                bindPayment.DataSource = entAdvancePaymentDTLs;
                dgPayment.DataSource = bindPayment;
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
                if (entAdvancePaymentDTLs != null)
                    lblTotalPayment.Value = entAdvancePaymentDTLs.Sum(x => x.Payment).ToDecimal();
                else
                    lblTotalPayment.Value = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ValidatePayment()
        {
            try
            {
                foreach (DataGridViewRow dgRow in dgPayment.Rows)
                {
                    dgRow.ErrorText = "";
                    AdvancePaymentDTL _AdvancePay = (AdvancePaymentDTL)dgRow.DataBoundItem;
                    if (_AdvancePay != null && _AdvancePay.FK_MVInstrumentTypeID != null)
                    {
                        if (_AdvancePay.FK_AccountID == null)
                        {
                            dgRow.ErrorText = MessageKeys.MsgAccountMustBeSelected;
                            dgPayment.CurrentCell = dgRow.Cells[colAccount.Name];
                            return false;
                        }
                        if (_AdvancePay.Payment == null || _AdvancePay.Payment == 0)
                        {
                            dgRow.ErrorText = MessageKeys.MsgPaymentAmountCannotBeZero; dgPayment.CurrentCell = dgRow.Cells[colAmount.Name];
                            return false;
                        }
                        if (_AdvancePay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            if (_AdvancePay.InstrumentNo == null || _AdvancePay.InstrumentNo == "")
                            {
                                dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name];
                                return false;
                            }
                        }
                        else if (_AdvancePay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            if (_AdvancePay.InstrumentNo == null && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory)
                                || _AdvancePay.InstrumentNo == "" && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory))
                            {
                                dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name];
                                return false;
                            }
                            if (_AdvancePay.FK_MVCardType == null)
                            {
                                dgRow.ErrorText = MessageKeys.MsgCardTypeMustBeSelected; dgPayment.CurrentCell = dgRow.Cells[colCardType.Name];
                                return false;
                            }
                        }
                    }
                }
                var grpResult = (from sp in entAdvancePaymentDTLs
                                 where (sp.InstrumentNo ?? string.Empty) != string.Empty
                                 group sp by new
                                 {
                                     sp.FK_MVInstrumentTypeID,
                                     sp.InstrumentNo
                                 } into result
                                 select new
                                 {
                                     result.Key.FK_MVInstrumentTypeID,
                                     result.Key.InstrumentNo,
                                     result.ToList().Count
                                 }).ToList();
                var Result2 = grpResult.Where(x => x.Count > 1).FirstOrDefault();
                if (Result2 != null)
                {
                    atMessageBox.Show(MessageKeys.MsgInstrumentNumber + " " + Result2.InstrumentNo + " " + MessageKeys.MsgCannotBeDuplicated);
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PostVoucher()
        {
            bool blnNewPaymentRecord = true;
            entVoucherHdrPayment = new VoucherHDR();
            if (!NewRecord)
            {
                if ((entAdvancePaymentHDR.FK_VoucherHDRID ?? 0) != 0) 
                {
                    entVoucherHdrPayment = dbCRM.VoucherHDRs.Where(x => x.id == entAdvancePaymentHDR.FK_VoucherHDRID).SingleOrDefault();
                    blnNewPaymentRecord = false;
                }
            }

            int iCashorPartyAccountID = txtParty.Tag.ToInt32(); 
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iCashorPartyAccountID);

            #region Payment Posting
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entAdvancePaymentDTLs.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                int CompanyCurrency = dbCRM.CRMCompanies.Where(x => x.id == 2).SingleOrDefault().FK_Currency.ToInt32();

                //Voucher Hdr Entry
                CRMGlobalMethods.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value,CompanyCurrency, 0, txtVoucherNo.Text, "CRM-DADVP");

                decimal dcExRate = 1;
                foreach (AdvancePaymentDTL payment in entAdvancePaymentDTLs)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, 0, iCashAccountID, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            // Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, 0, iCashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtComments.Text, "");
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
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, txtDealName.Text, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtComments.Text, "");
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            //Credit From Credit Card Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtComments.Text, "");
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            string sChequeReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.ChequesReceived_15);

                            //Debit to Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, txtDealName.Text, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), txtComments.Text, "");
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            //Credit From Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtComments.Text, "");
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), txtComments.Text, "");
                            //Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtComments.Text, "");
                        }
                    }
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
                List<UpDownData> _Vouchers = dbCRM.AdvancePaymentHDRs.OrderByDescending(x => x.id)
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
            int _id = dbCRM.AdvancePaymentHDRs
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
        private void txtDealVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Close);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucherNo.Tag = frm.SelectedDealID;
                    txtDealVoucherNo.Text = frm.SelectedVoucherNo;
                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == frm.SelectedDealID).SingleOrDefault();
                    int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    txtDealVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtDealVoucherNo.Text != string.Empty)
                    {
                        LoadDealInfo(frm.SelectedDealID);
                        GetParty(frm.SelectedDealID);
                        atDealInfo.Visible = true;
                    }
                    else
                    {
                        atDealInfo.Visible = false;
                    }
                }
                else
                {
                    txtDealName.Text = txtDealName.Text = txtCustomer.Text = "";
                    txtDealName.SelectionStart = txtDealName.Text.Length;
                    txtParty.Text = "";
                    txtParty.Tag = null;
                    txtDealName.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDealVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    txtDealVoucherNo.Focus();
                    return;
                }
                if (txtParty.Text.Trim() != string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyAlreadyExists);
                    txtParty.Focus();
                    return;
                }
                int _contextid = (int)EnContextID.ANI_Party;
                if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
                {
                    atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                    return;
                }
                else
                {
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    atACC.CRM.Masters.PartyView frm = new atACC.CRM.Masters.PartyView(true, iDealHDRID);
                    frm.EditButton.Enabled = false;
                    frm.NewButton.Enabled = false;
                    frm.DeleteButton.Enabled = false;
                    frm.SearchButton.Enabled = false;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (frm.CurrentParty != null)
                        {
                            txtParty.Text = frm.CurrentParty.Name;
                            txtParty.Tag = frm.CurrentParty.FK_Account;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateAssignedTo_Click(object sender, EventArgs e)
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
                        PopulateCashier();
                        cmbCashier.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtComments_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtDealVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_Leave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        private void txtDealVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        #endregion

        #region Grid Events
        private void dgPayment_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentRow.DataBoundItem == null) { return; }
                AdvancePaymentDTL _Payment = (AdvancePaymentDTL)dgPayment.CurrentRow.DataBoundItem;
                if (dgPayment.CurrentCell.OwningColumn.Name == colCardType.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentDate.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.Cheque)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentNo.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID == 0)
                    {
                        e.Cancel = true;
                    }
                }
                dgPayment.CurrentCell.Tag = dgPayment.CurrentCell.Value;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.Tag.ToString2() == dgPayment.CurrentCell.Value.ToString2()) { return; }
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    CalcTotals();
                }
                else if (dgPayment.CurrentCell.OwningColumn.Name == colMode.Name)
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgPayment.Rows[e.RowIndex].Cells[colMode.Name];
                    AdvancePaymentDTL pPayment = (AdvancePaymentDTL)dgPayment.CurrentRow.DataBoundItem;
                    if (pPayment != null)
                    {
                        if (pPayment.FK_MVInstrumentTypeID != null)
                        {
                            switch (pPayment.FK_MVInstrumentTypeID.ToInt32())
                            {
                                case 0: //Cash
                                    pPayment.isCash = true;
                                    if (CRMGlobalProperties.DefaultCashAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultCashAccount;
                                    break;
                                case (int)ENMVInstrumentType.CreditCard:
                                    pPayment.isCash = false;
                                    if (CRMGlobalProperties.DefaultCardAccount > 0)
                                    {
                                        pPayment.FK_AccountID = CRMGlobalProperties.DefaultCardAccount;
                                        if (CRMGlobalProperties.DefaultCardType > 0) pPayment.FK_MVCardType = CRMGlobalProperties.DefaultCardType;
                                    };
                                    break;
                                case (int)ENMVInstrumentType.Cheque:
                                    pPayment.isCash = false;
                                    if (CRMGlobalProperties.DefaultChequeAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultChequeAccount;
                                    break;
                                case (int)ENMVInstrumentType.DD:
                                    pPayment.isCash = false;
                                    if (CRMGlobalProperties.DefaultDDAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultDDAccount;
                                    break;
                                case (int)ENMVInstrumentType.OnlineBanking:
                                    pPayment.isCash = false;
                                    if (CRMGlobalProperties.DefaultOnlineBankingAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultOnlineBankingAccount;
                                    break;
                                case (int)ENMVInstrumentType.EWallet:
                                    pPayment.isCash = false;
                                    if (CRMGlobalProperties.DefaultEWalletAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultEWalletAccount;
                                    break;
                            }
                            if (pPayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                            {
                                pPayment.FK_MVCardType = null;
                            }
                        }
                        if (pPayment.InstrumentDate == null)
                        {
                            pPayment.InstrumentDate = DateTime.Now.Date;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    decimal dcmPayments = 0;
                    foreach (DataGridViewRow dgRow in dgPayment.Rows)
                    {
                        if (dgRow.Cells[colMode.Name].Value != null)
                        {
                            if (dgRow.Index != dgPayment.CurrentRow.Index && dgRow.Cells[colAmount.Name].Value != null)
                            {
                                dcmPayments += dgRow.Cells[colAmount.Name].Value.ToString().ToDecimal();
                            }
                        }
                    }
                    decimal dcmNetPayment = dcmPayments + e.FormattedValue.ToString().ToDecimal();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void dgPayment_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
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
            }
            catch (Exception)
            {
                throw;
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    GlobalFunctions.AllowNumericCharOnly(sender, e);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            try
            {
                CalcTotals();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmAdvancePayment_atInitialise()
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
        private void frmAdvancePayment_atAfterInitialise()
        {
            try
            {
                LoadSettings();
                PopulateEntities();
                PopulateCombos();
                FnClearAll();
                ApplyZeroToInstrumentTypeID();
                GetSeqNo();
                BindGrid();
                CalcTotals();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmAdvancePayment_atNewClick(object source)
        {
            try
            {
                LoadSettings();
                PopulateEntities();
                PopulateCombos();
                FnClearAll();
                ApplyZeroToInstrumentTypeID();
                GetSeqNo();
                BindGrid();
                CalcTotals();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmAdvancePayment_atValidate(object source)
        {
            try
            {
                if (txtDealVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    txtDealVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtDealName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealName, MessageKeys.MsgNameMustBeEntered);
                    txtDealName.Focus();
                    return false;
                }
                if (txtParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                    txtParty.Focus();
                    return false;
                }
                if (cmbCashier.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbCashier, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbCashier.Focus();
                    return false;
                }
                if (entAdvancePaymentDTLs.Count == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneRowMustBeEntered);
                    return false;
                }
                if (!ValidatePayment()) 
                { return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmAdvancePayment_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entAdvancePaymentHDR = new AdvancePaymentHDR();
                    entAdvancePaymentHDR.CreatedDate = DateTime.Now;
                }
                #region Voucher Posting
                PostVoucher();
                if (entAdvancePaymentDTLs.Count() > 0) 
                {
                    entAdvancePaymentHDR.FK_VoucherHDRID = entVoucherHdrPayment.id;
                }
                else
                {
                    CRMGlobalMethods.DeleteVoucher(entAdvancePaymentHDR.FK_VoucherHDRID, ref dbCRM);
                    entAdvancePaymentHDR.FK_VoucherHDRID = null;
                }
                #endregion

                #region Save Data into TB_CRM_AdvancePaymetHDR
                entAdvancePaymentHDR.ModifiedDate = DateTime.Now;
                entAdvancePaymentHDR.ContextID = (int)EnContextID.CRM_frmAdvancePayment;
                entAdvancePaymentHDR.LocationID = GlobalFunctions.LoginLocationID;
                entAdvancePaymentHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entAdvancePaymentHDR.VoucherNo = txtVoucherNo.Text;
                entAdvancePaymentHDR.VoucherDate = dtVoucherDate.Value;
                entAdvancePaymentHDR.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entAdvancePaymentHDR.FK_PartyAccountID = txtParty.Tag.ToInt32();
                entAdvancePaymentHDR.FK_Cashier = cmbCashier.SelectedValue.ToInt32();
                entAdvancePaymentHDR.TotalPayment = lblTotalPayment.Value;
                entAdvancePaymentHDR.Comments = txtComments.Text;
                entAdvancePaymentHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entAdvancePaymentHDR.Cancelled = false;
                
                #endregion

                #region Removing Deleted Payments
                var p1 = entOldAdvancePaymentDTLs.Select(x => new { id = x.id });
                var p2 = entAdvancePaymentDTLs.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    AdvancePaymentDTL delItPay = entOldAdvancePaymentDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.AdvancePaymentDTLs.DeleteObject(delItPay);
                }
                #endregion

                #region Adding or Updating Payments
                foreach (AdvancePaymentDTL entAdvancePaymentDTL in entAdvancePaymentDTLs)
                {
                    if (entAdvancePaymentDTL.Payment != 0)
                    {
                        entAdvancePaymentDTL.FK_AdvancePaymentHDRID = entAdvancePaymentHDR.id;
                        if (entAdvancePaymentDTL.FK_MVInstrumentTypeID == 0)
                        {
                            entAdvancePaymentDTL.FK_MVInstrumentTypeID = null;
                            entAdvancePaymentDTL.isCash = true;
                        }
                        else
                        {
                            entAdvancePaymentDTL.isCash = false;
                        }
                        if (dbCRM.AdvancePaymentDTLs.Where(x => x.id == entAdvancePaymentDTL.id).ToList().Count == 0)
                        {
                            dbCRM.AdvancePaymentDTLs.AddObject(entAdvancePaymentDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entAdvancePaymentDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                if (NewRecord)
                {
                    dbCRM.AdvancePaymentHDRs.AddObject(entAdvancePaymentHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entAdvancePaymentHDR, EntityState.Modified);
                }
                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_AdvancePaymentHDRVoucherNo"))
                    {
                        return frmAdvancePayment_atSaveClick(source, e);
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
        private bool frmAdvancePayment_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginDealActivity)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginDealActivity)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginDealActivity)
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
        private void frmAdvancePayment_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entAdvancePaymentHDRs = dbCRM.AdvancePaymentHDRs.OrderByDescending(x => x.id) 
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entAdvancePaymentHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    DealName = x.TB_CRM_DealHDR.DealName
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
            entAdvancePaymentHDR = dbCRM.AdvancePaymentHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entAdvancePaymentHDR != null)
            {
                txtVoucherNo.Text = entAdvancePaymentHDR.VoucherNo;
                dtVoucherDate.Value = entAdvancePaymentHDR.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entAdvancePaymentHDR.FK_DealHDRID).SingleOrDefault();
                int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                cmbCashier.SelectedValue = entAdvancePaymentHDR.FK_Cashier;
                txtComments.Text = entAdvancePaymentHDR.Comments;
                GetParty(entAdvancePaymentHDR.FK_DealHDRID);
                LoadDealInfo(entDealHDR.id);

                entAdvancePaymentDTLs = dbCRM.AdvancePaymentDTLs.Where(x => x.FK_AdvancePaymentHDRID == ID).ToList();
                foreach (AdvancePaymentDTL dtl in entAdvancePaymentDTLs)
                {
                    if (dtl.isCash == true)
                    {
                        dtl.FK_MVInstrumentTypeID = 0;
                    }
                }
                entOldAdvancePaymentDTLs = new List<AdvancePaymentDTL>(entAdvancePaymentDTLs);
                BindGrid();
            }
        }
        private bool frmAdvancePayment_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mAdvancePayment = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mAdvancePayment).id);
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
        private bool frmAdvancePayment_atPrint(object source)
        {
            try
            {
                if (entAdvancePaymentHDR.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM Advance Payment", entAdvancePaymentHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmAdvancePayment_atEditClick(object source, EditClickEventArgs e)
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
        private void frmAdvancePayment_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtDealVoucherNo.Focus();
                lblParty.Enabled = txtParty.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmAdvancePayment_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                CRMGlobalMethods.DeleteVoucher(entAdvancePaymentHDR.FK_VoucherHDRID, ref dbCRM);
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entAdvancePaymentHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entAdvancePaymentHDR, EntityState.Modified);
                }
                else
                {
                    foreach (AdvancePaymentDTL Payment in entAdvancePaymentDTLs) //**Delete Payments **
                    {
                        dbCRM.AdvancePaymentDTLs.DeleteObject(Payment);
                    }
                    dbCRM.DeleteObject(entAdvancePaymentHDR);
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
        private void frmAdvancePayment_atAfterDelete(object source)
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
