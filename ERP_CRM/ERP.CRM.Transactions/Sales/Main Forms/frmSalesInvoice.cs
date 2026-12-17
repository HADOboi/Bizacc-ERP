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
    public partial class frmSalesInvoice : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SalesTransactionHDR entSalesTransactionHDR;
        List<SalesTransactionHDR> entSalesTransactionHDRs;
        List<SalesTransactionDTL> entSalesTransactionDTLs;
        List<SalesTransactionDTL> entOldSalesTransactionDTLs;
        List<SalesTrnsactionPayment> entSalesTrnsactionPayments;
        List<SalesTrnsactionPayment> entOldSalesTrnsactionPayments;
        DealProductOrService entDealProductOrService;
        List<DealProductOrService> entDealProductOrServiceList;
        VoucherHDR entVoucherHdrPayment;
        CommonLibClasses objLib;
        ANIHelper3 aniHelper;
        string NumberFormat;
        string QtyFormat;
        bool onLoad = true;
        bool blnPartyUnderCashInHand;
        #endregion

        #region Constructor
        public frmSalesInvoice()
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
                if (entSalesTransactionHDR != null && entSalesTransactionHDR.id != null && entSalesTransactionHDR.id != 0)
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
                    string sExportPath = Application.StartupPath + "\\Temp\\CRMSalesInvoice_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbCRM.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.DealDemo;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                                .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                                .Replace("@DealName@", txtDealName.Text)
                                .Replace("@DealOwner@", txtCustomer.Text)
                                .Replace("@CompanyName@", entDealAddHDR.CompanyName.ToString())
                                .Replace("@GrandTotal@", lblGrandTotalValue.Value.ToString())
                                .Replace("@Payment@", lblTotalPaymentValue.Value.ToString())
                                .Replace("@Advance@", lblAdvance.Value.ToString())
                                .Replace("@Balance@", lblBalanceValue.Value.ToString())
                                .Replace("@Comments@", txtCommments.Text);
                    _mailHelper.sSubject = MessageKeys.MsgSales;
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
                    if (entSalesTransactionHDR.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                        printInvoice.PrintOut("CRM Sales Invoice", entSalesTransactionHDR.id, 0, true, sExportPath);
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
            if (txtDealVoucherNo.Text == "")
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgRecordNotFound);
                return false;
            }
            if (entSalesTransactionHDR == null || entSalesTransactionHDR.id == null || entSalesTransactionHDR.id == 0)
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
                sMessage = sMessage.Replace("@GrandTotal@", lblGrandTotalValue.Value.ToString());
                sMessage = sMessage.Replace("@Payment@", lblTotalPaymentValue.Value.ToString());
                sMessage = sMessage.Replace("@Advance@", lblAdvance.Value.ToString());
                sMessage = sMessage.Replace("@Balance@", lblBalanceValue.Value.ToString());
                sMessage = sMessage.Replace("@Comments@", txtCommments.Value.ToString());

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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMSalesInvoice, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAgent()
        {
            try
            {
                List<Agent> entAgents = dbCRM.Agents.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                cmbAgent.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateEmployee()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbEmployee, entEmployees, "Name", "id"); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                PopulateAgent();
                PopulateEmployee();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void LoadSettings()
        {
            try
            {
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                QtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
                Col_Qty.DefaultCellStyle.Format = QtyFormat;
                lblSalesInvoiceValue.Format = NumberFormat;
                txtServiceSalesInvoice.Format = NumberFormat;
                lblTotalValue.Format = NumberFormat;
                txtQuotedAmount.Format = QtyFormat;
                txtDiscount.Format = NumberFormat;
                lblAdvance.Format = lblTotalPaymentValue.Format = lblBalanceValue.Format = NumberFormat;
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
            entSalesTransactionHDR = new SalesTransactionHDR();
            entSalesTransactionHDRs = new List<SalesTransactionHDR>();
            entSalesTransactionDTLs = new List<SalesTransactionDTL>();
            entOldSalesTransactionDTLs = new List<SalesTransactionDTL>();
            entSalesTrnsactionPayments = new List<SalesTrnsactionPayment>();
            entOldSalesTrnsactionPayments = new List<SalesTrnsactionPayment>();
            entDealProductOrServiceList = new List<DealProductOrService>();
            entVoucherHdrPayment = new VoucherHDR();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atDealInfo.Visible = false; atDealInfo.DealRating = 0;
            txtDealVoucherNo.Tag = txtFinalEstimation.Tag = txtSalesInvoice.Tag = txtServiceSalesInvoice.Tag = null;
            lblAgent.Enabled = cmbAgent.Enabled = false; 
            txtDealName.Enabled = txtCustomer.Enabled = txtParty.Enabled = txtQuotedAmount.Enabled = txtDiscount.Enabled = txtFinalEstimation.Enabled = txtSalesInvoice.Enabled = txtServiceSalesInvoice.Enabled = false;
            lblDealName.Enabled = lblCustomer.Enabled = lblParty.Enabled = lblQuotedAmount.Enabled = lblDiscount.Enabled = lblFinalEstimation.Enabled = lblSalesInvoiceVoucher.Enabled = lblServiceSalesInvoiceVoucher.Enabled = false;
            BindProductDetailsGrid();
            BindSalesTransactionDTLGrid();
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
        private void LoadDealProduct(int DealHDRID)
        {
            List<DealDTL> entDealDTLs = dbCRM.DealDTLs.Where(x => x.FK_DealHDRID == DealHDRID).ToList();
            if (entDealDTLs.Count > 0)
            {
                var items = new[] {
                      new { Text = "Product", Value = 1 },
                      new { Text = "Service", Value = 2 },
                };
                Col_ProductOrService.DisplayMember = "Text";
                Col_ProductOrService.ValueMember = "Value";
                Col_ProductOrService.DataSource = items;

                entDealProductOrServiceList = new List<DealProductOrService>();
                foreach (DealDTL Dealdtl in entDealDTLs)
                {
                    entDealProductOrService = new DealProductOrService();
                    entDealProductOrService.Id = Dealdtl.id;
                    entDealProductOrService.DealHDRID = Dealdtl.FK_DealHDRID;
                    entDealProductOrService.ProductOrService = Dealdtl.ProductOrService.ToInt32();
                    entDealProductOrService.SlNo = Dealdtl.SlNo;
                    entDealProductOrService.ProductID = Dealdtl.FK_ProductID;
                    entDealProductOrService.ServiceID = Dealdtl.FK_ServiceID;
                    if (entDealProductOrService.ProductOrService == 1)
                    {
                        entDealProductOrService.ProductOrService = 1;
                        Product prod = dbCRM.Products.Where(x => x.id == Dealdtl.FK_ProductID).SingleOrDefault();
                        entDealProductOrService.Code = prod.Code;
                        entDealProductOrService.Name = prod.Name;
                    }
                    else
                    {
                        entDealProductOrService.ProductOrService = 2;
                        Service serv = dbCRM.Services.Where(x => x.id == Dealdtl.FK_ServiceID).SingleOrDefault();
                        entDealProductOrService.Code = serv.ServiceCode;
                        entDealProductOrService.Name = serv.ServiceName;
                    }
                    entDealProductOrService.Qty = Dealdtl.Qty;
                    entDealProductOrService.ItemNote = Dealdtl.ItemNote;
                    entDealProductOrServiceList.Add(entDealProductOrService);
                }
                BindProductDetailsGrid();
            }
        }
        private void FindSalesInvoiceCountAndAdvance(int DealHDRID)
        {
            DateTime voucherdate = dtVoucherDate.Value;
            decimal TotalSalesValue = 0,PendingAdvance = 0, TotalAdvance = 0;

            #region Sales TransactionValue
            List<SalesTransactionHDR> entSalesTransactionHDRs = dbCRM.SalesTransactionHDRs.Where(x => x.FK_DealHDRID == DealHDRID && x.VoucherDate < voucherdate).ToList();
            if (entSalesTransactionHDRs.Count > 0)
            {
                txtCountOfInvoice.Value = entSalesTransactionHDRs.Count + 1;
                TotalSalesValue = entSalesTransactionHDRs.Sum(x => x.GrandTotal).ToDecimal();
            }
            else
            {
                txtCountOfInvoice.Value = 1;
                TotalSalesValue = 0;
            }
            #endregion

            #region Advance
            List<AdvancePaymentHDR> entAdvancePayments = dbCRM.AdvancePaymentHDRs.Where(x => x.FK_DealHDRID == DealHDRID ).ToList();
            if (entAdvancePayments.Count > 0)
            {
                TotalAdvance = entAdvancePayments.Sum(x => x.TotalPayment).ToDecimal();
            }
            else
            {
                TotalAdvance = 0;
            }
            PendingAdvance = TotalAdvance == 0 ? 0 : (TotalAdvance - TotalSalesValue);
            lblAdvance.Value = PendingAdvance;
            #endregion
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
        private void GetLastSalesEstimation(int DealHDRID)
        {
            List<SalesEstimation> estimations = dbCRM.SalesEstimations.Where(x => x.FK_DealHDRID == DealHDRID).ToList();
            if (estimations.Count > 0)
            {
                SalesEstimation estimation = estimations.LastOrDefault();
                if (estimation != null)
                {
                    CRMSalesEstimationHDR salesestimation = dbCRM.CRMSalesEstimationHDRs.Where(x => x.id == estimation.FK_SalesEstimationHDRID).SingleOrDefault();
                    txtFinalEstimation.Text = salesestimation.VoucherNo;
                    txtFinalEstimation.Tag = salesestimation.id;
                }
                else
                {
                    txtFinalEstimation.Text = "";
                    txtFinalEstimation.Tag = null;
                }
            }
            else
            {
                txtFinalEstimation.Text = "";
                txtFinalEstimation.Tag = null;
            }
        }
        private void BindProductDetailsGrid()
        {
            try
            {
                dgProductDetails.AutoGenerateColumns = false;
                dgProductDetails.DataSource = null;
                bindProductDetails.DataSource = null;
                bindProductDetails.DataSource = entDealProductOrServiceList;
                dgProductDetails.DataSource = bindProductDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindSalesTransactionDTLGrid()
        {
            try
            {
                dgWarrantyDeatils.AutoGenerateColumns = false;
                dgWarrantyDeatils.DataSource = null;
                bindSalesTransactionDTL.DataSource = null;
                bindSalesTransactionDTL.DataSource = entSalesTransactionDTLs;
                dgWarrantyDeatils.DataSource = bindSalesTransactionDTL;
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
                if (entSalesTrnsactionPayments.Count > 0)
                {
                    lblTotalPaymentValue.Value = entSalesTrnsactionPayments.Sum(x => x.Payment).ToDecimal();
                }
                lblTotalValue.Value = lblSalesInvoiceValue.Value + lblServiceInvoiceValue.Value;
                lblGrandTotalValue.Value = lblTotalValue.Value;
                lblBalanceValue.Value = lblTotalValue.Value - (lblAdvance.Value + lblTotalPaymentValue.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSalesDetails(int SalesHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SalesHDRID", SalesHDRID));
            sqlHelper.SPName = "SPCRM_GetSalesDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                SalesTransactionDTL entSalesTransactionDTL = new SalesTransactionDTL();
                entSalesTransactionDTL.SlNo = entSalesTransactionDTLs.Count +1;
                entSalesTransactionDTL.ProductOrService = 1;
                entSalesTransactionDTL.FK_SalesHDRID = row["SalesHDRID"].ToInt32();
                entSalesTransactionDTL.FK_SalesDTLID = row["SalesDTLID"].ToInt32();
                entSalesTransactionDTL.FK_ProductID = row["ProductID"].ToInt32();
                entSalesTransactionDTL.FK_ServiceSalesHDRID = null;
                entSalesTransactionDTL.FK_ServiceSalesDTLID = null;
                entSalesTransactionDTL.FK_ServiceID = null;
                entSalesTransactionDTL.Name = row["ProductName"].ToString();
                entSalesTransactionDTL.SerialNo1 = row["SerialNo1"].ToString();
                entSalesTransactionDTL.SerialNo2 = row["SerialNo2"].ToString();
                entSalesTransactionDTL.WarrantyDate = CRMGlobalMethods.GetDeafultWarrantyDate(dtVoucherDate.Value.ToBegin());
                if (!entSalesTransactionDTLs.Where(x => x.FK_SalesDTLID == entSalesTransactionDTL.FK_SalesDTLID).Any())
                {
                    entSalesTransactionDTLs.Add(entSalesTransactionDTL);
                }
            }
            BindSalesTransactionDTLGrid();
        }
        private void GetServiceSalesDetails(int ServiceSalesHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("ServiceSalesHDRID", ServiceSalesHDRID));
            sqlHelper.SPName = "SPCRM_GetServiceSalesDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                SalesTransactionDTL entSalesTransactionDTL = new SalesTransactionDTL();
                entSalesTransactionDTL.SlNo = entSalesTransactionDTLs.Count + 1;
                entSalesTransactionDTL.ProductOrService = 2;
                entSalesTransactionDTL.FK_SalesHDRID = null;
                entSalesTransactionDTL.FK_SalesDTLID = null;
                entSalesTransactionDTL.FK_ProductID = null;
                entSalesTransactionDTL.FK_ServiceSalesHDRID = row["ServiceSalesHDRID"].ToInt32();
                entSalesTransactionDTL.FK_ServiceSalesDTLID = row["ServiceSalesDTLID"].ToInt32();
                entSalesTransactionDTL.FK_ServiceID = row["ServiceID"].ToInt32();
                entSalesTransactionDTL.Name = row["ServiceName"].ToString();
                entSalesTransactionDTL.SerialNo1 = null;
                entSalesTransactionDTL.SerialNo2 = null;
                entSalesTransactionDTL.WarrantyDate = CRMGlobalMethods.GetDeafultWarrantyDate(dtVoucherDate.Value.ToBegin());

                if (!entSalesTransactionDTLs.Where(x => x.FK_ServiceSalesDTLID == entSalesTransactionDTL.FK_ServiceSalesDTLID).Any())
                {
                    entSalesTransactionDTLs.Add(entSalesTransactionDTL);
                }
            }
            BindSalesTransactionDTLGrid();
        }
        private void PostVoucher()
        {
            bool blnNewPaymentRecord = true;
            entVoucherHdrPayment = new VoucherHDR(); 
            if (!NewRecord)
            {
                if ((entSalesTransactionHDR.FK_PaymentVoucherHDRID ?? 0) != 0)
                {
                    entVoucherHdrPayment = dbCRM.VoucherHDRs.Where(x => x.id == entSalesTransactionHDR.FK_PaymentVoucherHDRID).SingleOrDefault();
                    blnNewPaymentRecord = false;
                }
            }

            int iCashorPartyAccountID = txtParty.Tag.ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iCashorPartyAccountID);

            #region Payment Posting
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entSalesTrnsactionPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                int CompanyCurrency = dbCRM.CRMCompanies.Where(x => x.id == 2).SingleOrDefault().FK_Currency.ToInt32();

                //Voucher Hdr Entry
                CRMGlobalMethods.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value, CompanyCurrency, 0, txtVoucherNo.Text, "CRM-SIP");

                decimal dcExRate = 1;
                foreach (SalesTrnsactionPayment payment in entSalesTrnsactionPayments)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            // Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtCommments.Text, "");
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
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, txtDealName.Text, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtCommments.Text, "");
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            //Credit From Credit Card Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtCommments.Text, "");
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            string sChequeReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.ChequesReceived_15);

                            //Debit to Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, txtDealName.Text, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), txtCommments.Text, "");
                            }

                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            //Credit From Cheque Received
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtCommments.Text, "");
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Debit to Bank Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, txtParty.Text, dcExRate, payment.Payment.ToDecimal(), txtCommments.Text, "");
                            //Credit From Party Account
                            CRMGlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtCommments.Text, "");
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
                List<UpDownData> _Vouchers = dbCRM.SalesTransactionHDRs.OrderByDescending(x => x.id)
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
            int _id = dbCRM.SalesTransactionHDRs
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
        private void dgProductDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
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
                        if (entDealHDR.FK_Agent != null)
                        {
                            cmbAgent.SelectedValue = entDealHDR.FK_Agent;
                        }
                        txtQuotedAmount.Value = entDealHDR.QuotedAmount.ToDecimal();
                        txtDiscount.Value = entDealHDR.Discount.ToDecimal();
                        LoadDealInfo(frm.SelectedDealID);
                        LoadDealProduct(frm.SelectedDealID);
                        GetParty(frm.SelectedDealID);
                        GetLastSalesEstimation(frm.SelectedDealID);
                        FindSalesInvoiceCountAndAdvance(frm.SelectedDealID);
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
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtDealVoucherNo.Text == string.Empty)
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
                            txtParty.Tag = frm.CurrentParty.id;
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
                        PopulateEmployee();
                        cmbEmployee.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtCommments_KeyDown(object sender, KeyEventArgs e)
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
        private void txtDealVoucherNo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    cmbEmployee.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewSalesInvoice_Click(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Tag == null || txtDealVoucherNo.Tag.ToInt32() == 0)
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                txtDealVoucherNo.Focus();
                return;
            }
            if (txtParty.Tag == null || txtParty.Tag.ToInt32() == 0)
            {
                errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                txtParty.Focus();
                return;
            }
            else
            {
                int? iSalesInvoiceID = null; int? iAgentID = null; int? iPartyAccID = null; int? iEstimationID = null;
                if (txtSalesInvoice.Tag.ToInt32() != 0 && txtSalesInvoice.Tag != null)
                {
                    iSalesInvoiceID = txtSalesInvoice.Tag.ToInt32();
                }
                if (cmbAgent.SelectedValue.ToInt32() != 0 && cmbAgent.SelectedValue != null)
                {
                    iAgentID = cmbAgent.SelectedValue.ToInt32();
                }
                int iDealHdrid = txtDealVoucherNo.Tag.ToInt32();
                CRMPartyDTL pdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == iDealHdrid).SingleOrDefault();
                if (pdtl != null)
                {
                    iPartyAccID = dbCRM.Parties.Where(x => x.id == pdtl.FK_PartyID).SingleOrDefault().FK_Account;
                }
                if (txtFinalEstimation.Tag.ToInt32() != 0 && txtFinalEstimation.Tag != null)
                {
                    iEstimationID = txtFinalEstimation.Tag.ToInt32();
                }
                else
                {
                    iEstimationID = null;
                }
                atACC.ANI.Transactions.SalesInvoiceView frm = new ANI.Transactions.SalesInvoiceView(iSalesInvoiceID, iAgentID, iPartyAccID, iEstimationID);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.FromOtherForm = true;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.SelectedVoucherID != 0)
                    {
                        txtSalesInvoice.Text = frm.SelectedVoucherNo;
                        txtSalesInvoice.Tag = frm.SelectedVoucherID;
                        lblSalesInvoiceValue.Value = frm.SelectedVoucherGrandTotal;
                        GetSalesDetails(frm.SelectedVoucherID);
                    }
                }
                CalcTotals();
            }
        }
        private void btnNewServiceSalesInvoice_Click(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Tag == null || txtDealVoucherNo.Tag.ToInt32() == 0)
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                txtDealVoucherNo.Focus();
                return;
            }
            if (txtParty.Tag == null || txtParty.Tag.ToInt32() == 0)
            {
                errProvider.SetError(txtParty, MessageKeys.MsgPartyMustBeSelected);
                txtParty.Focus();
                return;
            }
            else
            {
                int? iServiceSalesInvoiceID = null; int? iAgentID = null; int? iPartyAccID = null;
                if (txtServiceSalesInvoice.Tag.ToInt32() != 0 && txtServiceSalesInvoice.Tag != null)
                {
                    iServiceSalesInvoiceID = txtServiceSalesInvoice.Tag.ToInt32();
                } if (cmbAgent.SelectedValue.ToInt32() != 0 && cmbAgent.SelectedValue != null)
                {
                    iAgentID = cmbAgent.SelectedValue.ToInt32();
                }
                int iDealHdrid = txtDealVoucherNo.Tag.ToInt32();
                CRMPartyDTL pdtl = dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == iDealHdrid).SingleOrDefault();
                if (pdtl != null)
                {
                    iPartyAccID = dbCRM.Parties.Where(x => x.id == pdtl.FK_PartyID).SingleOrDefault().FK_Account;
                }
                atACC.ANI.Transactions.ServiceSalesInvoiceView frm = new ANI.Transactions.ServiceSalesInvoiceView(iServiceSalesInvoiceID,iPartyAccID);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.FromOtherForm = true;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.SelectedVoucherID != 0)
                    {
                        txtServiceSalesInvoice.Text = frm.SelectedVoucherNo;
                        txtServiceSalesInvoice.Tag = frm.SelectedVoucherID;
                        lblServiceInvoiceValue.Value = frm.SelectedVoucherGrandTotal;
                        GetServiceSalesDetails(frm.SelectedVoucherID);
                    }
                }
                CalcTotals();
            }
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            frmSalesPaymentView frm = new frmSalesPaymentView(ref entSalesTrnsactionPayments,lblGrandTotalValue.Value,lblAdvance.Value,NumberFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotals();
            }
        }
        #endregion

        #region Framework Events
        private void frmSalesInvoice_atInitialise()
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
        private void frmSalesInvoice_atAfterInitialise()
        {
            try
            {
                LoadSettings();
                PopulateCombos();
                FnClearAll();
                GetSeqNo();
                CalcTotals();
                txtDealVoucherNo.Focus();
                txtCountOfInvoice.ReadOnly = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmSalesInvoice_atNewClick(object source)
        {
            try
            {
                LoadSettings();
                PopulateCombos();
                FnClearAll();
                GetSeqNo();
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
        private bool frmSalesInvoice_atValidate(object source)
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
                if (cmbEmployee.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbEmployee, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbEmployee.Focus();
                    return false;
                }
                if (txtSalesInvoice.Text.Trim() == string.Empty && txtServiceSalesInvoice.Text.Trim() == string.Empty)
                {
                    atMessageBox.Show(MessageKeys.MsgSalesOrServiceVoucherMustBeSelected);
                    return false;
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
        private bool frmSalesInvoice_atSaveClick(object source, SaveClickEventArgs e)
        {
            
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entSalesTransactionHDR = new SalesTransactionHDR();
                    entSalesTransactionDTLs = new List<SalesTransactionDTL>();
                    entSalesTransactionHDR.CreatedDate = DateTime.Now;
                }
                #region Voucher Posting
                PostVoucher();
                if (entSalesTrnsactionPayments.Count() > 0) 
                {
                    entSalesTransactionHDR.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                }
                else
                {
                    CRMGlobalMethods.DeleteVoucher(entSalesTransactionHDR.FK_PaymentVoucherHDRID, ref dbCRM);
                    entSalesTransactionHDR.FK_PaymentVoucherHDRID = null;
                }
                #endregion

                #region Save Data into TB_CRM_SalesTransactionHDR
                entSalesTransactionHDR.ModifiedDate = DateTime.Now;
                entSalesTransactionHDR.ContextID = (int)EnContextID.CRM_frmSalesInvoice;
                entSalesTransactionHDR.LocationID = GlobalFunctions.LoginLocationID;
                entSalesTransactionHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entSalesTransactionHDR.VoucherNo = txtVoucherNo.Text;
                entSalesTransactionHDR.VoucherDate = dtVoucherDate.Value;
                entSalesTransactionHDR.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                if(txtSalesInvoice.Tag.ToInt32() != 0 && txtSalesInvoice.Tag != null)
                    entSalesTransactionHDR.FK_SalesHDRID = txtSalesInvoice.Tag.ToInt32();
                if (txtServiceSalesInvoice.Tag.ToInt32() != 0 && txtServiceSalesInvoice.Tag != null)
                    entSalesTransactionHDR.FK_ServiceSalesHDRID = txtServiceSalesInvoice.Tag.ToInt32();
                entSalesTransactionHDR.FK_PartyAccountID = txtParty.Tag.ToInt32();
                if (cmbEmployee.SelectedValue.ToInt32() != 0 && cmbEmployee.SelectedValue != null)
                    entSalesTransactionHDR.FK_Employee = cmbEmployee.SelectedValue.ToInt32();
                entSalesTransactionHDR.Comments = txtCommments.Text;
                entSalesTransactionHDR.SalesAmount = lblSalesInvoiceValue.Value;
                entSalesTransactionHDR.ServiceSalesAmount = lblServiceInvoiceValue.Value;
                entSalesTransactionHDR.GrandTotal = lblGrandTotalValue.Value;
                entSalesTransactionHDR.Payment = lblTotalPaymentValue.Value; 
                entSalesTransactionHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSalesTransactionHDR.Cancelled = false;
                #endregion

                #region Removing Deleted DTLs
                var d1 = entOldSalesTransactionDTLs.Select(x => new { id = x.id });
                var d2 = entSalesTransactionDTLs.Select(y => new { id = y.id });
                var deleteddetails = d1.Except(d2);
                foreach (var deletedItem in deleteddetails)
                {
                    SalesTransactionDTL delt = entOldSalesTransactionDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.SalesTransactionDTLs.DeleteObject(delt);
                }
                #endregion

                #region Adding or Updating DTLs
                foreach (SalesTransactionDTL entSalesTransactionDTL in entSalesTransactionDTLs)
                {
                    if (entSalesTransactionDTL.WarrantyDate != null)
                    {
                        entSalesTransactionDTL.FK_SalesTransactionHDRID = entSalesTransactionHDR.id;
                        if (dbCRM.SalesTransactionDTLs.Where(x => x.id == entSalesTransactionDTL.id).ToList().Count == 0)
                        {
                            dbCRM.SalesTransactionDTLs.AddObject(entSalesTransactionDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entSalesTransactionDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Removing Deleted Payments
                var p1 = entOldSalesTrnsactionPayments.Select(x => new { id = x.id });
                var p2 = entSalesTrnsactionPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    SalesTrnsactionPayment delItPay = entOldSalesTrnsactionPayments.Where(x => x.id == deletedItem.id).First();
                    dbCRM.SalesTrnsactionPayments.DeleteObject(delItPay); 
                }
                #endregion

                #region Adding or Updating Payments
                foreach (SalesTrnsactionPayment entPaymentDTL in entSalesTrnsactionPayments)
                {
                    if (entPaymentDTL.Payment != 0)
                    {
                        entPaymentDTL.FK_SalesTransactionHDRID = entSalesTransactionHDR.id;
                        if (entPaymentDTL.FK_MVInstrumentTypeID == 0)
                        {
                            entPaymentDTL.FK_MVInstrumentTypeID = null;
                        }
                        if (dbCRM.AdvancePaymentDTLs.Where(x => x.id == entPaymentDTL.id).ToList().Count == 0)
                        {
                            dbCRM.SalesTrnsactionPayments.AddObject(entPaymentDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entPaymentDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                //#region Update Deal Status
                //if (txtDealVoucherNo.Tag != null && txtDealVoucherNo.Tag.ToInt32() != 0 && NewRecord) 
                //{
                //    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entSalesTransactionHDR.FK_DealHDRID).SingleOrDefault();
                //    entDealHDR.FK_DealStatus = (int)atACC.CRM.ORM.ENMVDealStatus.Close;
                //    dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                //}
                //#endregion

                if (NewRecord)
                {
                    dbCRM.SalesTransactionHDRs.AddObject(entSalesTransactionHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entSalesTransactionHDR, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_CRMSalesTransactionVoucherNo"))
                    {
                        return frmSalesInvoice_atSaveClick(source, e);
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
        private bool frmSalesInvoice_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginSales)
                {
                    PrintClick();
                }
                if (CRMGlobalProperties.SendEmailwhilesavinginSales)
                {
                    SendEmail();
                }
                if (CRMGlobalProperties.SendSMSwhilesavinginSales)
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
        private void frmSalesInvoice_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entSalesTransactionHDRs = dbCRM.SalesTransactionHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entSalesTransactionHDRs.Select(x => new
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
            entSalesTransactionHDR = dbCRM.SalesTransactionHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entSalesTransactionHDR != null)
            {
                txtVoucherNo.Text = entSalesTransactionHDR.VoucherNo;
                dtVoucherDate.Value = entSalesTransactionHDR.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entSalesTransactionHDR.FK_DealHDRID).SingleOrDefault();
                int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                if (entDealHDR.FK_Agent != null)
                {
                    cmbAgent.SelectedValue = entDealHDR.FK_Agent;
                }
                txtQuotedAmount.Value = entDealHDR.QuotedAmount.ToDecimal();
                txtDiscount.Value = entDealHDR.Discount.ToDecimal();
                cmbEmployee.SelectedValue = entSalesTransactionHDR.FK_Employee;
                txtCommments.Text = entSalesTransactionHDR.Comments;
                lblSalesInvoiceValue.Value = entSalesTransactionHDR.SalesAmount.ToDecimal();
                lblServiceInvoiceValue.Value = entSalesTransactionHDR.ServiceSalesAmount.ToDecimal();
                lblTotalPaymentValue.Value = entSalesTransactionHDR.Payment.ToDecimal();
                lblGrandTotalValue.Value = entSalesTransactionHDR.GrandTotal.ToDecimal();
                LoadDealInfo(entDealHDR.id);
                LoadDealProduct(entDealHDR.id);
                GetParty(entDealHDR.id);
                GetLastSalesEstimation(entDealHDR.id);
                FindSalesInvoiceCountAndAdvance(entDealHDR.id);

                if (entSalesTransactionHDR.FK_SalesHDRID != null)
                {
                    CRMSalesHDR SalesHDR = dbCRM.CRMSalesHDRs.Where(x => x.id == entSalesTransactionHDR.FK_SalesHDRID).SingleOrDefault();
                    txtSalesInvoice.Text = SalesHDR.VoucherNo;
                    txtSalesInvoice.Tag = SalesHDR.id;
                }
                else
                {
                    txtSalesInvoice.Text = "";
                    txtSalesInvoice.Tag = null;
                }
                if (entSalesTransactionHDR.FK_ServiceSalesHDRID != null)
                {
                    CRMServiceSalesHDR ServiceSalesHDR = dbCRM.CRMServiceSalesHDRs.Where(x => x.id == entSalesTransactionHDR.FK_ServiceSalesHDRID).SingleOrDefault();
                    txtServiceSalesInvoice.Text = ServiceSalesHDR.VoucherNo;
                    txtServiceSalesInvoice.Tag = ServiceSalesHDR.id;
                }
                else
                {
                    txtServiceSalesInvoice.Text = "";
                    txtServiceSalesInvoice.Tag = null;
                }

                entSalesTransactionDTLs = dbCRM.SalesTransactionDTLs.Where(x => x.FK_SalesTransactionHDRID == ID).ToList();
                foreach (SalesTransactionDTL dtl in entSalesTransactionDTLs)
                {
                    if (dtl.ProductOrService == 1)
                    {
                        Product prod = dbCRM.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault();
                        dtl.Name = prod.Name;
                    }
                    else if (dtl.ProductOrService == 2)
                    {
                        Service serv = dbCRM.Services.Where(x => x.id == dtl.FK_ServiceID).SingleOrDefault();
                        dtl.Name = serv.ServiceName;
                    }
                }
                entOldSalesTransactionDTLs = new List<SalesTransactionDTL>(entSalesTransactionDTLs);

                entSalesTrnsactionPayments = dbCRM.SalesTrnsactionPayments.Where(x => x.FK_SalesTransactionHDRID == ID).ToList();
                entOldSalesTrnsactionPayments = new List<SalesTrnsactionPayment>(entSalesTrnsactionPayments);
                BindSalesTransactionDTLGrid();
                CalcTotals();
            }
        }
        private bool frmSalesInvoice_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mSalesInvoice = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mSalesInvoice).id);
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
        private bool frmSalesInvoice_atPrint(object source)
        {
            try
            {
                if (entSalesTransactionHDR.id == 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM Sales Invoice", entSalesTransactionHDR.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private void frmSalesInvoice_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtDealVoucherNo.Focus();
                lblAgent.Enabled = cmbAgent.Enabled = false;
                txtDealName.Enabled = txtCustomer.Enabled = txtParty.Enabled = txtQuotedAmount.Enabled = txtDiscount.Enabled = txtFinalEstimation.Enabled = txtSalesInvoice.Enabled = txtServiceSalesInvoice.Enabled = false;
                lblDealName.Enabled = lblCustomer.Enabled = lblParty.Enabled = lblQuotedAmount.Enabled = lblDiscount.Enabled = lblFinalEstimation.Enabled = lblSalesInvoiceVoucher.Enabled = lblServiceSalesInvoiceVoucher.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmSalesInvoice_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                CRMGlobalMethods.DeleteVoucher(entSalesTransactionHDR.FK_PaymentVoucherHDRID, ref dbCRM); 
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entSalesTransactionHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSalesTransactionHDR, EntityState.Modified);
                }
                else
                {
                    foreach (SalesTrnsactionPayment Payment in entSalesTrnsactionPayments) //**Delete Payments ** 
                    {
                        dbCRM.SalesTrnsactionPayments.DeleteObject(Payment); 
                    }
                    foreach (SalesTransactionDTL dtl in entSalesTransactionDTLs) //**Delete Payments ** 
                    {
                        dbCRM.SalesTransactionDTLs.DeleteObject(dtl); 
                    }
                    dbCRM.DeleteObject(entSalesTransactionHDR);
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
        private void frmSalesInvoice_atAfterDelete(object source)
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
