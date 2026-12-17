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
    public partial class frmFundFlowReport : atReportFormBase
    {
        #region Constructor
        public frmFundFlowReport()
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
        
        private void EnableOrDisableValuesBasedOnSettings()
        {
            try
            {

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

            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (txtManualOB.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtManualOB.Text + cmbCrDr.Text) : sFilterCriteria;
            if (chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            
        }
        #endregion

        #region Form Events
        private void frmFundFlowReport_Load(object sender, EventArgs e)
        {
            try
            {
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
        private bool frmFundFlowReport_atValidate(object source)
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

        private void frmFundFlowReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked)
                {
                    if (chkAnalysisWise.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptFundFlowAnalysisReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    else
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptFundFlowReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgOf + " " + "Fund Flow Report";
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = "Fund Flow Report" +  " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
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
                        ds = sqlh.ExecuteProcedure("SPFundFlowAnalysis", sqlParameters);
                        ds.Tables[0].TableName = "dsFundFlowAnalysisLedger";
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPFundFlow", sqlParameters);
                        ds.Tables[0].TableName = "dsFundFlowIn";
                        ds.Tables[1].TableName = "dsFundFlowOut";
                    }
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }

                }
                else
                {
                    FilterCriteria();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptFundFlowReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " "  + "Fund Flow Report";
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = "Fund Flow Report" +  " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPFundFlowConsolidated", sqlParameters);
                    ds.Tables[0].TableName = "dsFundFlowIn";
                    ds.Tables[1].TableName = "dsFundFlowOut";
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
        
        private void frmFundFlowReport_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
        private void frmFundFlowReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked)
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptFundFlowReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                else
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptFundFlowConsolidatedReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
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
