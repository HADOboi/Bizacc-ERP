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
    public partial class StatementOfAccounts : atReportFormBase
    {
        #region Constructor
        public StatementOfAccounts()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Varibales
        atACCContextEntities db;
        ToolTip tooltip;
        List<AccountGroup> entAccountGroups;
        List<AccountGroup> entDebtorsGroups;
        List<AccountGroup> entCreditorsGroups;
        List<AccountLedger> entAccountLedger;
        List<Branch> entBranches;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateAccountGroup()
        {
            try
            {
                entDebtorsGroups = aniHelper.GetAccountGroups(25);
                entCreditorsGroups = aniHelper.GetAccountGroups(36);
                entAccountGroups = entDebtorsGroups.Union(entCreditorsGroups).ToList();
                cmbAccGrp.DataSource = entAccountGroups;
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
                entAccountLedger = aniHelper.GetPartyorSuppierEntity(db);
                cmbLedgerName.DataSource = entAccountLedger;
                cmbLedgerName.DisplayMember = "LedgerName";
                cmbLedgerName.ValueMember = "id";
                cmbLedgerName.SelectedIndex = -1;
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
                entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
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
            sFilterCriteria = (cmbLedgerName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbLedgerName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAccGrp.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccGrp.Text) : sFilterCriteria;
            
            sFilterCriteria = (txtManualOB.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance + " = " + txtManualOB.Text + cmbCrDr.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod1 + " = " + txtPeriod1.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod2 + " = " + txtPeriod2.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod3 + " = " + txtPeriod3.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod4 + " = " + txtPeriod4.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod5 + " = " + txtPeriod5.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod6 + " = " + txtPeriod6.Text);
            if (radHomeCur.Visible)
            {
                sFilterCriteria = (radHomeCur.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
        }
        #endregion

        #region Form Events
        private void StatementOfAccounts_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAccountGroup();
                PopulateAccountLedger();
                PopulateBranch();
                fnFillCombocrdr();
                ShowToolTip();
                grpled.Enabled = true;
                grpAccGrp.Enabled = false;
                txtManualOB.Enabled = false;
                cmbCrDr.Enabled = false;
                EnableOrDisableValuesBasedOnSettings();
                ucrDatePicker.Initialise();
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
        #endregion

        #region Framework Events
        private bool StatementOfAccounts_atValidate(object source)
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
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void StatementOfAccounts_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStatementOfAccountsHDR.rdlc";
                string sReportCaption = MessageKeys.MsgStatementOfAccountReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ManualOB", ChkManualOB.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("ManualOBAmount", (ChkManualOB.Checked && cmbCrDr.SelectedValue.ToInt32() == (int)ENMVMTDebitOrCredit.Credit ? -1 : 1) * txtManualOB.Value));
                sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                sqlParameters.Add(new SqlParameter("LedgerCurrency", radLedCurr.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("AccGroupID", radLed.Checked ? 0 : cmbAccGrp.SelectedValue));
                sqlParameters.Add(new SqlParameter("AccountID", radGrp.Checked ? 0 : cmbLedgerName.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("PDC", chkPDC.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Period1", txtPeriod1.Value));
                sqlParameters.Add(new SqlParameter("Period2", txtPeriod2.Value));
                sqlParameters.Add(new SqlParameter("Period3", txtPeriod3.Value));
                sqlParameters.Add(new SqlParameter("Period4", txtPeriod4.Value));
                sqlParameters.Add(new SqlParameter("Period5", txtPeriod5.Value));
                sqlParameters.Add(new SqlParameter("Period6", txtPeriod6.Value));

                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPStatementOfAccountsHDR", sqlParameters);
                ds.Tables[0].TableName = "dsStatementOfAccountsHDR";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void StatementOfAccounts_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sTransactionFrom = e.Parameters["TransactionFrom"].Values[0].ToString();
                string sTransactionTo = e.Parameters["TransactionTo"].Values[0].ToString();
                string sManualOB = e.Parameters["ManualOB"].Values[0].ToString();
                string sManualOBAmount = e.Parameters["ManualOBAmount"].Values[0].ToString();
                string sStrOBCaption = e.Parameters["StrOBCaption"].Values[0].ToString();
                string sLedgerCurrency = e.Parameters["LedgerCurrency"].Values[0].ToString();
                string sAccountID = e.Parameters["AccountID"].Values[0].ToString();
                string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
                string sPDC = e.Parameters["PDC"].Values[0].ToString();
                string sPeriod1 = e.Parameters["Period1"].Values[0].ToString();
                string sPeriod2 = e.Parameters["Period2"].Values[0].ToString();
                string sPeriod3 = e.Parameters["Period3"].Values[0].ToString();
                string sPeriod4 = e.Parameters["Period4"].Values[0].ToString();
                string sPeriod5 = e.Parameters["Period5"].Values[0].ToString();
                string sPeriod6 = e.Parameters["Period6"].Values[0].ToString();

                DataSet ds = new DataSet();
                DataTable dt = new DataTable();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom.toDateTime()));
                sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo.toDateTime()));
                sqlParameters.Add(new SqlParameter("ManualOB", sManualOB));
                sqlParameters.Add(new SqlParameter("ManualOBAmount", sManualOBAmount));
                sqlParameters.Add(new SqlParameter("StrOBCaption", sStrOBCaption));
                sqlParameters.Add(new SqlParameter("LedgerCurrency", sLedgerCurrency));
                sqlParameters.Add(new SqlParameter("AccountID", sAccountID));
                sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                sqlParameters.Add(new SqlParameter("PDC", sPDC));
                sqlParameters.Add(new SqlParameter("Period1", sPeriod1));
                sqlParameters.Add(new SqlParameter("Period2", sPeriod2));
                sqlParameters.Add(new SqlParameter("Period3", sPeriod3));
                sqlParameters.Add(new SqlParameter("Period4", sPeriod4));
                sqlParameters.Add(new SqlParameter("Period5", sPeriod5));
                sqlParameters.Add(new SqlParameter("Period6", sPeriod6));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPStatementOfAccountsSub", sqlParameters);
                ds.Tables[0].TableName = "dsStatementOfAccountsSub";
                ds.Tables[1].TableName = "dsStatementOfAccountsAgeing";
                ds.Tables[2].TableName = "dsStatementOfAccountsPDC";
                ReportDataSource rds = new ReportDataSource("dsStatementOfAccountsSub", ds.Tables[0]);
                ReportDataSource rds1 = new ReportDataSource("dsStatementOfAccountsAgeing", ds.Tables[1]);
                ReportDataSource rds2 = new ReportDataSource("dsStatementOfAccountsPDC", ds.Tables[2]);
                e.DataSources.Add(rds);
                e.DataSources.Add(rds1);
                e.DataSources.Add(rds2);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void StatementOfAccounts_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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

        private void StatementOfAccounts_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStatementOfAccountsHDR.rdlc";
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
