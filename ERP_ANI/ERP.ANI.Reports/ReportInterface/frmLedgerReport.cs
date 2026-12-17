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
    public partial class frmLedgerReport : atReportFormBase
    {
        #region Constructor
        public frmLedgerReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();

        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        ToolTip tooltip;
        List<AccountGroup> mvAccountGroups;
        List<AccountLedger> mvAccountLedger;
        List<Branch> mvBranches;
        List<MasterType> mvMasterType;
        List<MasterValue> mvMasterValue;
        Branch mvBranch;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sAnalysisTypeID;
        string sAnalysisID;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateAccountGroup()
        {
            try
            {
                mvAccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                if (GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin)
                {
                    mvAccountGroups = mvAccountGroups.Where(x=> GlobalFunctions.entCurrentUserAccountGroups.Contains(x.id)).ToList();
                }
                cmbAccGrp.DataSource = mvAccountGroups;
                cmbAccGrp.DisplayMember = "GroupName";
                cmbAccGrp.ValueMember = "id";
                cmbAccGrp.SelectedValue = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccountLedger()
        {
            try
            {
                mvAccountLedger = aniHelper.GetAllAccounts();
                if (GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin)
                {
                    mvAccountLedger = mvAccountLedger.Where(x => GlobalFunctions.entCurrentUserAccountGroups.Contains(x.FK_AccountGroupID)).ToList();
                }
                cmbLedgerName.DataSource = mvAccountLedger;
                cmbLedgerName.DisplayMember = "LedgerName";
                cmbLedgerName.ValueMember = "id";
                cmbLedgerName.SelectedIndex = -1;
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
                objLib.fnFillCombo(ref cmbBranch, mvBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbLedgerName, MessageKeys.MsgChooseAccount);
                tooltip.SetToolTip(cmbAccGrp, MessageKeys.MsgChoose + " " + MessageKeys.MsgAccountGroup);
                tooltip.SetToolTip(radAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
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
            sFilterCriteria = (cmbLedgerName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger +" = " + cmbLedgerName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAccGrp.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccGrp.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (txtManualOB.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtManualOB.Text+cmbCrDr.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch +" = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;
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
        private void frmLedgerReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAccountGroup();
                PopulateAccountLedger();
                PopulateBranch();
                PopulateAnalysisType();
                fnFillCombocrdr();
                ShowToolTip();

                cmbFormats.DataSource = GlobalFunctions.getReportFormats();
                cmbFormats.DisplayMember = "Name";
                cmbFormats.ValueMember = "id";
                cmbFormats.SelectedIndex = 0;

                grpled.Enabled = true;
                grpAccGrp.Enabled = false;
                txtManualOB.Enabled = false;
                cmbCrDr.Enabled = false;
                EnableOrDisableValuesBasedOnSettings();
                ucrDatePicker.Initialise();
                //PopulateAnalysisValue();
                grpAnalysisWise.Enabled = false;
                if (!GlobalFunctions.blnTransactionAnalysis)
                {
                    this.Height = pnlHeader2.Height + grpled.Height + grpAccGrp.Height + grpManualOpeningBalance.Height +
                                  grpBranchwise.Height + ucrDatePicker.Height + pnlBottom.Height + 15;
                }
                radAll.Enabled = !(GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin);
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

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpled.Enabled = false;
                grpAccGrp.Enabled = false;
                cmbAccGrp.SelectedValue = 0;
                cmbLedgerName.SelectedIndex = -1;
                chkPDC.Visible = chkPDC.Checked = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGrp_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpled.Enabled = false;
                cmbLedgerName.SelectedIndex = -1;
                grpAccGrp.Enabled = true;
                chkPDC.Visible = chkPDC.Checked = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radLed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbAccGrp.SelectedValue = 0;
                grpled.Enabled = true;
                grpAccGrp.Enabled = false;
                chkPDC.Visible = true;
                errProvider.Clear();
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
                    txtManualOB.Clear();
                }
                else
                {
                    txtManualOB.Enabled = false;
                    cmbCrDr.Enabled = false;
                    txtManualOB.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbAnalysisType_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulateAnalysisValue();
        }
        #endregion

        #region Framework Events
        private bool frmLedgerReport_atValidate(object source)
        {
            try
            {                
                if (cmbLedgerName.Text.Trim() == "" && radLed.Checked == true)
                {
                    errProvider.SetError(cmbLedgerName, MessageKeys.MsgLedgerNameMustBeChoosen);
                    cmbLedgerName.Focus();
                    return false;
                }
                if (cmbAccGrp.Text.Trim() == "" && radGrp.Checked == true)
                {
                    errProvider.SetError(cmbAccGrp, MessageKeys.MsgGroupNameMustBeChoosen);
                    cmbAccGrp.Focus();
                    return false;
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
        private void frmLedgerReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (radLed.Checked == true)
                {
                    if (chkAnalysisWise.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportAnalysisLedgerwise" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    else
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportLedgerwise" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbLedgerName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + cmbLedgerName.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccountID", cmbLedgerName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", chkPDC.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPLedgerReportAnalysis", sqlParameters);
                        ds.Tables[0].TableName = "dsLedgerReportAnalysisLedgerwise";
                        ds.Tables[1].TableName = "dsLedgerAnalysisPDC";
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPLedgerReport", sqlParameters);
                        ds.Tables[0].TableName = "dsLedgerReportLedgerwise";
                        ds.Tables[1].TableName = "dsLedgerPDC";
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
                else if (radGrp.Checked == true || radAll.Checked == true)
                {
                    if (chkAnalysisWise.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportAnalysisHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    else
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    }
                    if (radGrp.Checked == true)
                    {
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbAccGrp.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + cmbAccGrp.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    else
                    {
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAllLedgers + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAllLedgers + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccGroupID", radAll.Checked ? 0 : cmbAccGrp.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", chkPDC.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPLedgerReportAnalysisHDR", sqlParameters);
                        ds.Tables[0].TableName = "dsLedgerReportAnalysisHDR";
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPLedgerReportHDR", sqlParameters);
                        ds.Tables[0].TableName = "dsLedgerReportHDR";
                        ds.Tables[1].TableName = "dsLedgerReportFTR";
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
        private void frmLedgerReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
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
                if (e.DataSourceNames[0] == "dsLedgerReportSub")
                {
                    List<SqlParameter> sqlParameters;
                    {
                        sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom.toDateTime()));
                        sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo.toDateTime().AddMilliseconds(997)));
                        sqlParameters.Add(new SqlParameter("AccountID", sAccountID));
                        sqlParameters.Add(new SqlParameter("ManualOB", sManualOB));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", sManualOBAmount));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", sLedgerCurrency));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", sStrOBCaption));
                        sqlParameters.Add(new SqlParameter("PDC", sPDC));
                        sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPLedgerReport", sqlParameters);
                    ds.Tables[0].TableName = "dsLedgerReportSub";
                    ReportDataSource rds = new ReportDataSource("dsLedgerReportSub", ds.Tables[0]);
                     e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsLedgerReportAnalysisSub")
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
                    ds = sqlh.ExecuteProcedure("SPLedgerReportAnalysis", sqlParameters);
                    ds.Tables[0].TableName = "dsLedgerReportAnalysisSub";
                    ReportDataSource rds = new ReportDataSource("dsLedgerReportAnalysisSub", ds.Tables[0]);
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
        private void frmLedgerReport_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                else if (link.Authority == "pdc")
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
                    switch (transtype)
                    {
                        case "Receipt":
                            BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                            }
                            break;
                        case "Payment":                            
                            BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankPaymentHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                            }
                            break;
                        default:
                            break;
                    }                    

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
        private void frmLedgerReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radLed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportLedgerwise" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                }
                else if (radGrp.Checked == true || radAll.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportHDR" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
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
