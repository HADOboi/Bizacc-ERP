using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
namespace atACC.ANI.Reports
{
    public partial class frmTAX1Report : atReportFormBase
    {
        #region Constructor
        public frmTAX1Report()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        List<MasterValue> entMasterValues;
        StringBuilder _SlabName = new StringBuilder();
        ANIHelper aniHelper;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                //**PurchaseType**//
                var entPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
                var entPurchaseType = new MasterValue();
                entPurchaseType.id = 0;
                entPurchaseType.Description = MessageKeys.MsgAll;
                entPurchaseTypes.Insert(0, entPurchaseType);
                objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseTypes, "Description", "id");
                cmbPurchaseType.SelectedIndex = 0;

                //**SalesType**//
                var entSalesTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
                var entSalesType = new MasterValue();
                entSalesType.id = 0;
                entSalesType.Description = MessageKeys.MsgAll;
                entSalesTypes.Insert(0, entSalesType);
                objLib.fnFillCombo(ref cmbSalesType, entSalesTypes, "Description", "id");
                cmbSalesType.SelectedIndex = 0;

                //**Slabs**//
                var entSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).ToList();
                var entslab = new Slab();
                entslab.id = 0;
                entslab.Name = MessageKeys.MsgAll;
                entSlabs.Insert(0, entslab);
                objLib.fnFillCombo(ref cmbSlabs, entSlabs, "Name", "id");
                cmbSlabs.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableAllSortByCheckBox()
        {
            try
            {
                foreach (Control c in pnlSortBy.Controls)
                {
                    if (c is atCheckBox)
                    {
                        atCheckBox CheckBox = c as atCheckBox;
                        if (CheckBox.Checked == false)
                        {
                            CheckBox.Checked = true;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillDefaultValueinTypeCombo()
        {
            try
            {
                cmbPurchaseType.SelectedIndex = 0;
                cmbSalesType.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetSubReportConditions()
        {
            try
            {
                _SlabName.Clear();
                if (cmbSlabs.Text.Trim() != MessageKeys.MsgAll)
                {
                    _SlabName.Append(" slab = '" + cmbSlabs.Text + "'And");
                }
                if (_SlabName.ToString() != string.Empty)
                {
                    _SlabName.Remove(_SlabName.ToString().Length - 3, 3);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummarised.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (rbtCollected.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCollected) : sFilterCriteria;
            sFilterCriteria = (rbtPaid.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgPaid) : sFilterCriteria;

            sFilterCriteria = (cmbPurchaseType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseType + " = " + cmbPurchaseType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesType + " = " + cmbSalesType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSlabs.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSlab + " = " + cmbSlabs.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgFilterBy;
            sFilterCriteria = (chkPurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchase) : sFilterCriteria;
            sFilterCriteria = (chkServicePurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServicePurchase) : sFilterCriteria;
            sFilterCriteria = (chkServiceSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceSales) : sFilterCriteria;
            sFilterCriteria = (chkreceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgReceipt) : sFilterCriteria;
            sFilterCriteria = (chkpayment.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPayment) : sFilterCriteria;
            sFilterCriteria = (chkdebitnote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDebitNote) : sFilterCriteria;
            sFilterCriteria = (chkCreditNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCreditNote) : sFilterCriteria;
            
        }
        #endregion

        #region Form Event
        private void frmTAX1Report_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                rbtSummarised.Checked = true;
                rbtAll.Checked = true;
                cmbSlabs.Visible = false;
                lblSlabs.Visible = false;
                EnableAllSortByCheckBox();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtSummarised_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblSlabs.Visible = false;
                cmbSlabs.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtDetailed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblSlabs.Visible = true;
                cmbSlabs.Visible = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                chkServicePurchase.Enabled = true;
                chkServiceSales.Enabled = true;
                EnableAllSortByCheckBox();
                FillDefaultValueinTypeCombo();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCollected_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                chkServicePurchase.Checked = false;
                chkServiceSales.Checked = true;
                chkServicePurchase.Enabled = false;
                chkServiceSales.Enabled = true;
                FillDefaultValueinTypeCombo();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPaid_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                chkServicePurchase.Checked = true;
                chkServiceSales.Checked = false;
                chkServicePurchase.Enabled = true;
                chkServiceSales.Enabled = false;
                FillDefaultValueinTypeCombo();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkPurchase.Checked == true)
                {
                    lblSalesType.Enabled = false;
                    cmbSalesType.Enabled = false;
                    FillDefaultValueinTypeCombo();
                }
                else
                {
                    lblSalesType.Enabled = true;
                    cmbSalesType.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkSales_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkSales.Checked == true)
                {
                    lblPurchaseType.Enabled = false;
                    cmbPurchaseType.Enabled = false;
                    FillDefaultValueinTypeCombo();
                }
                else
                {
                    lblPurchaseType.Enabled = true;
                    cmbPurchaseType.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkServicePurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkServicePurchase.Checked == true)
                {
                    lblSalesType.Enabled = false;
                    cmbSalesType.Enabled = false;
                    FillDefaultValueinTypeCombo();
                }
                else
                {
                    lblSalesType.Enabled = true;
                    cmbSalesType.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkServiceSales_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkServiceSales.Checked == true)
                {
                    lblPurchaseType.Enabled = false;
                    cmbPurchaseType.Enabled = false;
                    FillDefaultValueinTypeCombo();
                }
                else
                {
                    lblPurchaseType.Enabled = true;
                    cmbPurchaseType.Enabled = true;
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmTAX1Report_atValidate(object source)
        {
            try
            {
                if (chkPurchase.Checked == false && chkSales.Checked == false && chkServicePurchase.Checked == false && chkServiceSales.Checked == false &&
                    chkreceipt.Checked == false && chkpayment.Checked == false && chkCreditNote.Checked == false && chkdebitnote.Checked == false && rbtAll.Checked == true)
                {
                    errProvider.SetError(pnlSortBy, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void frmTAX1Report_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptTAX1ReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgTax1Report;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgTax1Report + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Collected", rbtCollected.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Paid", rbtPaid.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("TransFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("Purchase", chkPurchase.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Sales", chkSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ServicePurchase", chkServicePurchase.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ServiceSales", chkServiceSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Receipt", chkreceipt.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Payment", chkpayment.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("DebitNote", chkdebitnote.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CreditNote", chkCreditNote.Checked ? 1 : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPTAX1ReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsTAX1ReportSummary";
                    StringBuilder strCondition = new StringBuilder();
                    if (cmbPurchaseType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" TransactionType = '" + cmbPurchaseType.Text + "'And");
                    }
                    if (cmbSalesType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" TransactionType = '" + cmbSalesType.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsTAX1ReportSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptTAX1ReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgTax1Report;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgTax1Report + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Collected", rbtCollected.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Paid", rbtPaid.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("TransFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("Purchase", chkPurchase.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Sales", chkSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ServicePurchase", chkServicePurchase.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ServiceSales", chkServiceSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Receipt", chkreceipt.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Payment", chkpayment.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("DebitNote", chkdebitnote.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CreditNote", chkCreditNote.Checked ? 1 : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPTAX1ReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsTAX1ReportDetail";
                    StringBuilder strCondition = new StringBuilder();

                    if (cmbPurchaseType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" TransactionType = '" + cmbPurchaseType.Text + "'And");
                    }
                    if (cmbSalesType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" TransactionType = '" + cmbSalesType.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsTAX1ReportDetail";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmTAX1Report_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sTransactionid = e.Parameters["transactionid"].Values[0].ToString();
                string sID = e.Parameters["ID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsTAX1ReportDetailSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("transactionid", sTransactionid));
                    sqlParameters.Add(new SqlParameter("ID", sID));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPTAX1ReportDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsSlabDetail = new DataSet();
                    DataTable dtSlabName = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_SlabName.ToString());
                    if (rows.Length > 0)
                    {
                        dtSlabName = rows.CopyToDataTable();
                    }
                    dtSlabName.TableName = "dsTAX1ReportDetailSub";
                    dsSlabDetail.Tables.Add(dtSlabName);
                    ReportDataSource rds = new ReportDataSource("dsTAX1ReportDetailSub", dsSlabDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmTAX1Report_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities db = atContext.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransactionFromID(transtype, irowid);
                    //switch (transtype)
                    //{
                    //    case "PI":
                    //        PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (PurchaseHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                    //        }
                    //        break;
                    //    case "PR":
                    //        PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (PurchaseReturnHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
                    //        }
                    //        break;
                    //    case "SI":
                    //        SalesHDR SalesHDR = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (SalesHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, SalesHDR.id);
                    //        }
                    //        break;
                    //    case "SR":
                    //        SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (salesReturnHdr != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
                    //        }
                    //        break;
                    //    case "SV":
                    //        FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (FloorSalesHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, FloorSalesHDR.id);
                    //        }
                    //        break;
                    //    case "SVP":
                    //        CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (CounterSalesHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_srvPurchaseInvoice, CounterSalesHDR.id);
                    //        }
                    //        break;
                    //    //case "POS":
                    //    //    POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //    //    if (POSHDR != null)
                    //    //    {
                    //    //        aniHelper.DrillDownTransaction(EnContextID.ANI_POS, POSHDR.id);
                    //    //    }
                    //    //    break;
                    //    case "CR":
                    //        CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (CashReceiptHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_CashReceiptView, CashReceiptHDR.id);
                    //        }
                    //        break;
                    //    case "CP":
                    //        CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (CashPaymentHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_CashPaymentView, CashPaymentHDR.id);
                    //        }
                    //        break;
                    //    case "BR":
                    //        BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (BankReceiptHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                    //        }
                    //        break;
                    //    case "BP":
                    //        BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (BankPaymentHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                    //        }
                    //        break;
                    //    case "CN":
                    //        CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (CreditnoteHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_CreditNoteView, CreditnoteHDR.id);
                    //        }
                    //        break;
                    //    case "DN":
                    //        DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //        if (DebitNoteHDR != null)
                    //        {
                    //            aniHelper.DrillDownTransaction(EnContextID.ANI_DebitNoteView, DebitNoteHDR.id);
                    //        }
                    //        break;
                    //}
                }
                else if (link.Authority == "history")
                {

                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string History = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (History)
                    {
                        case "PI":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", PurchaseHDR.id);
                            }
                            break;
                        case "PR":
                            PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseReturnHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_PurchaseReturnHDR_Log", PurchaseReturnHDR.id);
                            }
                            break;
                        case "SI":
                            SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesHdr != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", salesHdr.id);
                            }
                            break;
                        case "SR":
                            SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesReturnHdr != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_SalesReturnHDR_Log", salesReturnHdr.id);
                            }
                            break;
                        //case "POS":
                        //    POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        //    if (POSHDR != null)
                        //    {
                        //        aniHelper.ShowHistory("TB_ANI_POSHDR_Log", POSHDR.id);
                        //    }
                        //    break;
                        case "SV":
                            OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (OpeningStockHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_ServiceSalesHDR_Log", OpeningStockHDR.id);
                            }
                            break;
                        case "SVP":
                            ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ExcessHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_ServicePurchaseHDR_Log", ExcessHDR.id);
                            }
                            break;
                        case "CR":
                            CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CashReceiptHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_CashHDR_Log", CashReceiptHDR.id);
                            }
                            break;
                        case "CP":
                            CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CashPaymentHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_CashHDR_Log", CashPaymentHDR.id);
                            }
                            break;
                        case "BR":
                            BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankReceiptHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", BankReceiptHDR.id);
                            }
                            break;
                        case "BP":
                            BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankPaymentHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", BankPaymentHDR.id);
                            }
                            break;
                        case "CN":
                            CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CreditnoteHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_CreditNoteHDR_Log", CreditnoteHDR.id);
                            }
                            break;
                        case "DN":
                            DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DebitNoteHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_DebitNoteHDR_Log", DebitNoteHDR.id);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmTAX1Report_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptTAX1ReportSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptTAX1ReportDetail.rdlc";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion
    }
}
