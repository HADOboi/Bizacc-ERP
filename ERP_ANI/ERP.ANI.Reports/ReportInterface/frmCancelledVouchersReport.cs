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
using atACCFramework.Common;
using atACCORM;
using System.Data.SqlClient;
using System.Data.Entity;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
namespace atACC.ANI.Reports
{
    public partial class frmCancelledVouchersReport : atReportFormBase
    {
        #region Constructor
        public frmCancelledVouchersReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch entBranch;
        LoginUser entLoginUser;
        List<Branch> entBranches;
        List<LoginUser> entLoginUsers;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateLoginUser()
        {
            try
            {
                entLoginUsers = db.LoginUsers.ToList();
                entLoginUser = new LoginUser();
                entLoginUser.id = 0;
                entLoginUser.UserName = MessageKeys.MsgAll;
                entLoginUsers.Insert(0, entLoginUser);
                objLib.fnFillCombo(ref cmbLoginUser, entLoginUsers, "UserName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowCheckBoxBasedOnSettings()
        {
            try
            {
                chkPurchaseOrder.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.PurchaseOrder);
                chkPurchaseEstimation.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.PurchaseEstimation);
                chkMaterialReceipt.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.MaterialReceipt);
                chkSalesOrder.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SalesOrder);
                chkSalesEstimation.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SalesEstimation);
                chkDeliveryNote.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.DeliveryNote);
                chkPOS.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.POS);
                chkCounterSales.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.CounterSales);
                chkFloorSales.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.FloorSales);
                cgrpService.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Service);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            try
            {
                sFilterCriteria = "";
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                if (radTransactionwise.Checked)
                {
                    sFilterCriteria = (chkCashReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashReceipt) : sFilterCriteria;
                    sFilterCriteria = (chkCashPayment.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashPayment) : sFilterCriteria;
                    sFilterCriteria = (chkBankReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBankReceipt) : sFilterCriteria;
                    sFilterCriteria = (chkBankPayment.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBankPayment) : sFilterCriteria;
                    sFilterCriteria = (chkOpeningBalance.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance) : sFilterCriteria;
                    sFilterCriteria = (chkJournalEntry.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgJournalEntry) : sFilterCriteria;
                    sFilterCriteria = (chkCreditNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCreditNote) : sFilterCriteria;
                    sFilterCriteria = (chkDebitNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDebitNote) : sFilterCriteria;
                    sFilterCriteria = (chkExcess.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgExcess) : sFilterCriteria;
                    sFilterCriteria = (chkShortage.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgShortage) : sFilterCriteria;
                    sFilterCriteria = (chkDamage.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDamage) : sFilterCriteria;
                    sFilterCriteria = (chkOpeningStock.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningStock) : sFilterCriteria;
                    sFilterCriteria = (chkServicePurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServicePurchase) : sFilterCriteria;
                    sFilterCriteria = (chkServicePurchaseOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServicePurchaseOrder) : sFilterCriteria;
                    sFilterCriteria = (chkServiceSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceSales) : sFilterCriteria;
                    sFilterCriteria = (chkServiceSalesOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceSalesOrder) : sFilterCriteria;
                    sFilterCriteria = (chkPurchaseInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseInvoice) : sFilterCriteria;
                    sFilterCriteria = (chkPurchaseReturn.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseReturn) : sFilterCriteria;
                    sFilterCriteria = (chkPurchaseOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseOrder) : sFilterCriteria;
                    sFilterCriteria = (chkPurchaseEstimation.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseEstimation) : sFilterCriteria;
                    sFilterCriteria = (chkMaterialReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgMaterialReceipt) : sFilterCriteria;
                    sFilterCriteria = (chkSalesInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesInvoice) : sFilterCriteria;
                    sFilterCriteria = (chkSalesReturn.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesReturn) : sFilterCriteria;
                    sFilterCriteria = (chkSalesOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesOrder) : sFilterCriteria;
                    sFilterCriteria = (chkSalesEstimation.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesEstimation) : sFilterCriteria;
                    sFilterCriteria = (chkDeliveryNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDeliveryNote) : sFilterCriteria;
                    sFilterCriteria = (chkFloorSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgFloorSales) : sFilterCriteria;
                    sFilterCriteria = (chkCounterSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCounterSales) : sFilterCriteria;
                    sFilterCriteria = (chkPOS.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPOS) : sFilterCriteria;
                }
                else
                {
                    sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgAll) : sFilterCriteria;
                }                
                sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
                sFilterCriteria = (cmbLoginUser.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLoginUser + " = " + cmbLoginUser.Text) : sFilterCriteria;

            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region FormEvents
        private void frmCancelledVouchersReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                PopulateLoginUser();
                ShowCheckBoxBasedOnSettings();
                ucrDatePicker.Initialise();
                cgrpVouchers.Checked = false;
                cgrpJournalEntry.Checked = false;
                cgrpInventory.Checked = false;
                cgrpService.Checked = false;
                cgrpPurchase.Checked = false;
                cgrpSales.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radTransactionwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cgrpVouchers.Checked = false;
                cgrpJournalEntry.Checked = false;
                cgrpInventory.Checked = false;
                cgrpService.Checked = false;
                cgrpPurchase.Checked = false;
                cgrpSales.Checked = false;
                pnlMain.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cgrpVouchers.Checked = true;
                cgrpJournalEntry.Checked = true;
                cgrpInventory.Checked = true;
                cgrpService.Checked = cgrpService.Enabled;
                cgrpPurchase.Checked = true;
                cgrpSales.Checked = true;
                pnlMain.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpVouchers_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpVouchers.Checked;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpJournalEntry_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpJournalEntry.Checked;
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void cgrpInventory_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpInventory.Checked;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpService_CheckedChanged(object childControl)
        {
            try
            {
                if (((atCheckBox)childControl).Enabled)
                {
                    ((atCheckBox)childControl).Checked = cgrpService.Checked;
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void cgrpPurchase_CheckedChanged(object childControl)
        {
            try
            {
                if (((atCheckBox)childControl).Enabled)
                {
                    ((atCheckBox)childControl).Checked = cgrpPurchase.Checked;
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void cgrpSales_CheckedChanged(object childControl)
        {
            try
            {
                if (((atCheckBox)childControl).Enabled)
                {
                    ((atCheckBox)childControl).Checked = cgrpSales.Checked;
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        #endregion

        #region FrameworkEvents
        private void frmCancelledVouchersReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCancelledVouchersReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCancelledVouchersReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgCancelledVouchersReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("CR", chkCashReceipt.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("CP", chkCashPayment.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BR", chkBankReceipt.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BP", chkBankPayment.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("EX", chkExcess.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SH", chkShortage.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("DG", chkDamage.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("OS", chkOpeningStock.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("OB", chkOpeningBalance.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("JE", chkJournalEntry.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("CN", chkCreditNote.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("DN", chkDebitNote.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PI", chkPurchaseInvoice.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PR", chkPurchaseReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PE", chkPurchaseEstimation.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("PO", chkPurchaseOrder.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("MR", chkMaterialReceipt.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SI", chkSalesInvoice.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SR", chkSalesReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SE", chkSalesEstimation.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SO", chkSalesOrder.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("DRN", chkDeliveryNote.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("FS", chkFloorSales.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("CS", chkCounterSales.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SVP", chkServicePurchase.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SVPO", chkServicePurchaseOrder.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SVS", chkServiceSales.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SVSO", chkServiceSalesOrder.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCancelledReport", sqlParameters);
                ds.Tables[0].TableName = "dsCancelledVouchersReport";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (cmbBranch.Text.Trim() != string.Empty && cmbBranch.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Branch = '" + cmbBranch.Text + "'And");
                }
                if (cmbLoginUser.Text.Trim() != string.Empty && cmbLoginUser.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" UserName = '" + cmbLoginUser.Text + "'And");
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
                    dt.TableName = "dsCancelledVouchersReport";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
            }
            catch (Exception ex)
            {
               ExceptionManager.Publish(ex);
               atMessageBox.Show(ex, ENOperation.Preview);
               return;
            }
        }
        private void frmCancelledVouchersReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCancelledVouchersReport.rdlc";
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
