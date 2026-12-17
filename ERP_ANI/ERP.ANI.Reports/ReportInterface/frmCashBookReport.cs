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
using Microsoft.Reporting.WinForms;
namespace atACC.ANI.Reports
{
    public partial class frmCashBookReport : atReportFormBase
    {
        #region Constructor
        public frmCashBookReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        Branch mvBranch;
        List<Branch> mvBranches;
        List<MasterType> mvMasterType;
        List<MasterValue> mvMasterValue;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sAnalysisTypeID;
        string sAnalysisID;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCashAccount()
        {
            try
            {
                cmbCashAccount.DataSource = aniHelper.GetAllAccounts().Where(x => x.FK_AccountGroupID == 27).ToList();
                cmbCashAccount.DisplayMember = "LedgerName";
                cmbCashAccount.ValueMember = "id";

                cmbCashAccount.Enabled = !GlobalFunctions.blnUsrLockCashAccountInReports;
                int iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
                cmbCashAccount.SelectedValue = iDefaultCash;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableOrDisableValuesBasedOnSettings()
        {
            try
            {
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                chkAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
                grpAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranch()
        {
            try
            {
                mvBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, mvBranches, "Name", "id");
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
        private void PopulateAnalysisType()
        {
            try
            {
                mvMasterType = db.MasterTypes.Where(x => x.id == (int)ENMasterTypeT4.Projects || x.id == (int)ENMasterTypeT4.CostCenter).ToList();
                cmbAnalysisType.DataSource = mvMasterType;
                cmbAnalysisType.DisplayMember = "Description";
                cmbAnalysisType.ValueMember = "id";
                //cmbAnalysisType.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAnalysisValue()
        {
            try
            {
                int typid = cmbAnalysisType.SelectedValue.ToString().ToInt32();
                mvMasterValue = db.MasterValues.Where(x => x.FK_MasterTypeID == typid).ToList();
                cmbAnalysisValue.DataSource = mvMasterValue;
                cmbAnalysisValue.DisplayMember = "Description";
                cmbAnalysisValue.ValueMember = "id";
                //cmbAnalysisValue.SelectedIndex = -1;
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
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbCashAccount.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashAccount + " = " + cmbCashAccount.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashAccount + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (txtManualOB.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtManualOB.Text + cmbCrDr.Text) : sFilterCriteria;
            if (chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            if (radHomeCur.Visible)
            {
                sFilterCriteria = (radHomeCur.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
        }
        #endregion

        #region Form Events
        private void frmCashBookReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCashAccount();
                PopulateBranch();
                fnFillCombocrdr();
                PopulateAnalysisType();
                EnableOrDisableValuesBasedOnSettings();

                cmbFormats.DataSource = GlobalFunctions.getReportFormats();
                cmbFormats.DisplayMember = "Name";
                cmbFormats.ValueMember = "id";
                cmbFormats.SelectedIndex = 0;

                txtManualOB.Enabled = true;
                cmbCrDr.Enabled = false;
                txtManualOB.Enabled = false;
                ucrDatePicker.Initialise();
                grpAnalysisWise.Enabled = false;
                radAll.Enabled = !GlobalFunctions.blnUsrLockCashAccountInReports;
                if (!GlobalFunctions.blnTransactionAnalysis)
                {
                    this.Height = pnlHeader2.Height + grpMain.Height + grpOpeningBalance.Height +
                                  ucrDatePicker.Height + pnlBottom.Height + 15;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        private void ChkManualOB_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkManualOB.Checked == true)
                {
                    txtManualOB.Enabled = true;
                    cmbCrDr.Enabled = true;
                }
                else
                {
                    txtManualOB.Enabled = false;
                    cmbCrDr.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radLedgerwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbCashAccount.Enabled = !GlobalFunctions.blnUsrLockCashAccountInReports;
                lblCashAccount.Enabled = true;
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
                cmbCashAccount.Enabled = false;
                lblCashAccount.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAnalysisWise_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAnalysisWise.Checked)
            {
                grpAnalysisWise.Enabled = true;
            }
            else
            {
                grpAnalysisWise.Enabled = false;
            }
        }
        private void cmbAnalysisType_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulateAnalysisValue();
        }
        #endregion

        #region Framework Events
        private bool frmCashBookReport_atValidate(object source)
        {
            try
            {
                if (ChkManualOB.Checked && txtManualOB.Text.Trim() == "")
                {
                    errProvider.SetError(txtManualOB, MessageKeys.MsgPleaseEnterManualOpeningBalance); return false;
                }
                if (chkAnalysisWise.Checked && cmbAnalysisValue.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAnalysisValue, MessageKeys.MsgAnalysisValueMustBeSelected);
                    cmbAnalysisValue.Focus();
                    return false;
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

        private void frmCashBookReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked)
                {
                    if (radLedgerwise.Checked)
                    {
                        if (chkAnalysisWise.Checked)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookAnalysisReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                        }
                        else
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                        }
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbCashAccount.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgCashBookReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgCashBookReport + " " + MessageKeys.MsgOf + " " + cmbCashAccount.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                        sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                        sqlParameters.Add(new SqlParameter("AccountID", cmbCashAccount.SelectedValue));
                        sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                        sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                        if (chkAnalysisWise.Checked)
                        {
                            sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                            sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                        }
                        SqlHelper sqlh = new SqlHelper();
                        if (chkAnalysisWise.Checked)
                        {
                            ds = sqlh.ExecuteProcedure("SPCashBookAnalysis", sqlParameters);
                            ds.Tables[0].TableName = "dsCashBookAnalysisLedger";
                        }
                        else
                        {
                            ds = sqlh.ExecuteProcedure("SPCashBook", sqlParameters);
                            ds.Tables[0].TableName = "dsCashBookLedger";
                        }
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                    }
                    else
                    {
                        if (chkAnalysisWise.Checked)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookReportAnalysisHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                        }
                        else
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookReportHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                        }
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAllCashAccounts + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgCashBookReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgCashBookReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAllCashAccounts + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        DataTable dt = new DataTable();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                        sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                        sqlParameters.Add(new SqlParameter("AccGroupID", "27"));
                        sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                        sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                        if (chkAnalysisWise.Checked)
                        {
                            sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                            sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                        }
                        SqlHelper sqlh = new SqlHelper();
                        if (chkAnalysisWise.Checked)
                        {
                            ds = sqlh.ExecuteProcedure("SPCashBookAnalysisHDR", sqlParameters);
                            ds.Tables[0].TableName = "dsCashBookReportAnalysisHDR";
                        }
                        else
                        {
                            ds = sqlh.ExecuteProcedure("SPCashBookHDR", sqlParameters);
                            ds.Tables[0].TableName = "dsCashBookReportHDR";
                        }
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                    }
                }
                else
                {
                    FilterCriteria();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookConsolidatedReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbCashAccount.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgCashBookReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgCashBookReport + " " + MessageKeys.MsgOf + " " + cmbCashAccount.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccountID", cmbCashAccount.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashBookConsolidated", sqlParameters);
                    ds.Tables[0].TableName = "dsOB";
                    ds.Tables[1].TableName = "dsReceipt";
                    ds.Tables[2].TableName = "dsPayment";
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
        private void frmCashBookReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                string sTransactionFrom = e.Parameters["TransactionFrom"].Values[0].ToString();
                string sTransactionTo = e.Parameters["TransactionTo"].Values[0].ToString();
                string sAccountID = e.Parameters["AccountID"].Values[0].ToString();
                string sManualOB = e.Parameters["ManualOB"].Values[0].ToString();
                string sManualOBAmount = e.Parameters["ManualOBAmount"].Values[0].ToString();
                string sLedgerCurrency = e.Parameters["LedgerCurrency"].Values[0].ToString();
                string sStrOBCaption = e.Parameters["StrOBCaption"].Values[0].ToString();
                string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
                if (chkAnalysisWise.Checked)
                {
                    sAnalysisTypeID = e.Parameters["AnalysisTypeID"].Values[0].ToString();
                    sAnalysisID = e.Parameters["AnalysisID"].Values[0].ToString();
                }
                DataSet ds = new DataSet();
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsCashBookReportSub")
                {
                    List<SqlParameter> sqlParameters;
                    {
                        sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom.toDateTime()));
                        sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo.toDateTime()));
                        sqlParameters.Add(new SqlParameter("AccountID", sAccountID));
                        sqlParameters.Add(new SqlParameter("ManualOB", sManualOB));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", sManualOBAmount));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", sLedgerCurrency));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", sStrOBCaption));
                        sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashBook", sqlParameters);
                    ds.Tables[0].TableName = "dsCashBookReportSub";
                    ReportDataSource rds = new ReportDataSource("dsCashBookReportSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCashBookReportAnalysisSub")
                {
                    List<SqlParameter> sqlParameters;
                    {
                        sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom.toDateTime()));
                        sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo.toDateTime()));
                        sqlParameters.Add(new SqlParameter("AccountID", sAccountID));
                        sqlParameters.Add(new SqlParameter("ManualOB", sManualOB));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", sManualOBAmount));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", sLedgerCurrency));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", sStrOBCaption));
                        sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", sAnalysisTypeID));
                        sqlParameters.Add(new SqlParameter("AnalysisID", sAnalysisID));
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashBookAnalysis", sqlParameters);
                    ds.Tables[0].TableName = "dsCashBookReportAnalysisSub";
                    ReportDataSource rds = new ReportDataSource("dsCashBookReportAnalysisSub", ds.Tables[0]);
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
        private void frmCashBookReport_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransactionFromType(transtype, irowid);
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
                    aniHelper.ShowHistoryFromType(History, irowid);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCashBookReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radLedgerwise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashBookReportDtl" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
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
