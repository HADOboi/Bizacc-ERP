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
using Microsoft.Reporting.WinForms;

namespace atACC.ANI.Reports
{
    public partial class frmDailySummaryReport : atReportFormBase
    {
        #region Constructor
        public frmDailySummaryReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariables
        List<Branch> entBranchs;
        List<LoginUser> entLoginUsers;
        LoginUser entLoginUser;
        ANIHelper aniHelper;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                entBranchs = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranchs, "Name", "id");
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
        private void fnFillCombocrdr()
        {
            try
            {
                var crDr = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTDebitOrCredit).ToList();
                cmbCrDr.DataSource = crDr;
                cmbCrDr.DisplayMember = "Name";
                cmbCrDr.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            if(rbtFormat1.Checked)
                sFilterCriteria = (cmbLoginUser.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLoginUser + " = " + cmbLoginUser.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            if (rbtFormat1.Checked)
                sFilterCriteria = (txtOpeningBalance.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtOpeningBalance.Text + cmbCrDr.Text) : sFilterCriteria;

        }
        private void UpdateControlVisibilty()
        {
            lblLoginUser.Visible = cmbLoginUser.Visible = rbtFormat1.Checked;
            grpManualOB.Visible = rbtFormat1.Checked;
        }
        #endregion

        #region Form Events
        private void rbtFormat_CheckedChanged(object sender, EventArgs e)
        {
            UpdateControlVisibilty();
        }
        private void chkManualCashOB_CheckedChanged(object sender, EventArgs e)
        {
            if (chkManualCashOB.Checked)
            {
                txtOpeningBalance.Enabled = cmbCrDr.Enabled = true;
            }
            else
            {
                txtOpeningBalance.Enabled = cmbCrDr.Enabled = false;
            }
        }
        private void frmDailySummaryReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                PopulateLoginUser();
                fnFillCombocrdr();
                chkManualCashOB.Checked = false;
                txtOpeningBalance.Enabled = cmbCrDr.Enabled = false;
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmDailySummaryReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtFormat1.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDailySummaryReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDailySummaryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgDailySummaryReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("LoginUserID", cmbLoginUser.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ManualCash", chkManualCashOB.Checked));
                    sqlParameters.Add(new SqlParameter("ManualCashOB", (chkManualCashOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtOpeningBalance.Value));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPDailySummaryReport", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesInvoice";
                    ds.Tables[1].TableName = "dsPOS";
                    ds.Tables[2].TableName = "dsPurchaseInvoice";
                    ds.Tables[3].TableName = "dsSalesReturn";
                    ds.Tables[4].TableName = "dsPurchaseReturn";
                    ds.Tables[5].TableName = "dsServicePurchase";
                    ds.Tables[6].TableName = "dsServiceSales";
                    ds.Tables[7].TableName = "dsCashReceipt";
                    ds.Tables[8].TableName = "dsCashPayment";
                    ds.Tables[9].TableName = "dsBankReceipt";
                    ds.Tables[10].TableName = "dsBankPayment";
                    ds.Tables[11].TableName = "dsOpeningAndClosingBalance";
                    ds.Tables[12].TableName = "dsPaymentDet";
                    ds.Tables[13].TableName = "dsCashAccountDet";
                    ds.Tables[14].TableName = "dsContraVoucher";

                    for(int i=0; i< ds.Tables.Count - 1; i++)
                    {
                        if (ds.Tables[i].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                            break;
                        }
                    }
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDailySummaryReportFormat2.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDailySummaryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgDailySummaryReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPDailySummaryReportFormat2", sqlParameters);
                    ds.Tables[0].TableName = "dsDailySummaryFormat2";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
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
        private void frmDailySummaryReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if(rbtFormat1.Checked)
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDailySummaryReport.rdlc";
                else
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDailySummaryReportFormat2.rdlc";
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
