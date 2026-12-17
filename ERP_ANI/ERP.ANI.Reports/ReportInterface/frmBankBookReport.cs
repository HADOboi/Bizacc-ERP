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
    public partial class frmBankBookReport : atReportFormBase
    {
        #region Constructor
        public frmBankBookReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        //Branch mvBranch;
        List<Branch> mvBranches;
        List<MasterType> mvMasterType;
        List<MasterValue> mvMasterValue;
        string sAnalysisTypeID;
        string sAnalysisID;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBank()
        {
            try
            {
                cmbBankName.DataSource = aniHelper.GetAllAccounts().Where(x => x.FK_AccountGroupID == 26).ToList();
                cmbBankName.DisplayMember = "LedgerName";
                cmbBankName.ValueMember = "id";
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
            sFilterCriteria = (cmbBankName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + cmbBankName.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (txtManualOB.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtManualOB.Text + cmbCrDr.Text) : sFilterCriteria;
            if (chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;            
            if (rbtCompany.Visible)
            {
                sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
        }
        #endregion

        #region Form Events
        private void frmBankBookReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBank();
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
        private void radBankwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbBankName.Enabled = true;
                lblBankName.Enabled = true;
                chkPDC.Visible = true;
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
                cmbBankName.Enabled = false;
                lblBankName.Enabled = false;
                chkPDC.Visible = chkPDC.Checked = false;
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
        private bool frmBankBookReport_atValidate(object source)
        {
            try
            {
                if (ChkManualOB.Checked && txtManualOB.Text == "")
                {
                    errProvider.SetError(txtManualOB, MessageKeys.MsgPleaseEnterManualOpeningBalance); return false;
                }
                if (cmbBankName.Text == "" && radBankwise.Checked)
                {
                    errProvider.SetError(cmbBankName, MessageKeys.MsgPleaseChooseBankName); return false;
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
        private void frmBankBookReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (radBankwise.Checked)
                {
                    if (chkAnalysisWise.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookAnalysisReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    else
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbBankName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBankBookReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBankBookReport + " " + MessageKeys.MsgOf + " " + cmbBankName.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccountID", cmbBankName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", rbtTransaction.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", chkPDC.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPBankBookAnalysis", sqlParameters);
                        ds.Tables[0].TableName = "dsBankBookAnalysisLedger";
                        ds.Tables[1].TableName = "dsBankBookAnalysisPDC";
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPBankBook", sqlParameters);
                        ds.Tables[0].TableName = "dsBankBookLedger";
                        ds.Tables[1].TableName = "dsBankLedgerPDC";
                    }
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                    if (ds.Tables[1].Rows.Count > 1)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (radAll.Checked)
                {
                    if (chkAnalysisWise.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookReportAnalysisHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    else
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookReportHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAllBanks + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBankBookReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBankBookReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAllBanks + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccGroupID", "26"));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", rbtTransaction.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", chkPDC.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPBankBookAnalysisHDR", sqlParameters);
                        ds.Tables[0].TableName = "dsBankBookReportAnalysisHDR";
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPBankBookHDR", sqlParameters);
                        ds.Tables[0].TableName = "dsBankBookReportHDR";
                    }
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
        private void frmBankBookReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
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
                string sPDC = e.Parameters["PDC"].Values[0].ToString();
                string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
                if (chkAnalysisWise.Checked)
                {
                    sAnalysisTypeID = e.Parameters["AnalysisTypeID"].Values[0].ToString();
                    sAnalysisID = e.Parameters["AnalysisID"].Values[0].ToString();
                }
                DataSet ds = new DataSet();
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsBankBookReportSub")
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
                        sqlParameters.Add(new SqlParameter("PDC", sPDC));
                        sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBankBook", sqlParameters);
                    ds.Tables[0].TableName = "dsBankBookReportSub";
                    ReportDataSource rds = new ReportDataSource("dsBankBookReportSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsBankBookReportAnalysisSub")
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
                        sqlParameters.Add(new SqlParameter("PDC", sPDC));
                        sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", sAnalysisTypeID));
                        sqlParameters.Add(new SqlParameter("AnalysisID", sAnalysisID));
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBankBookAnalysis", sqlParameters);
                    ds.Tables[0].TableName = "dsBankBookReportAnalysisSub";
                    ReportDataSource rds = new ReportDataSource("dsBankBookReportAnalysisSub", ds.Tables[0]);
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
        private void frmBankBookReport_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
        private void frmBankBookReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radBankwise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankBookReportDtl" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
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
