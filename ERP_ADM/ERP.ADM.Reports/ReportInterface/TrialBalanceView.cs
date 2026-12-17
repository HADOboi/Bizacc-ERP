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
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
namespace atACC.ADM.Reports
{
    public partial class TrialBalanceView : atReportFormBase
    {
        
        #region Constructor
        public TrialBalanceView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            dtAsondate.Value = DateTime.Now;
        }
        #endregion

        #region Private Varaibles
        List<MasterValue> entMVLevels;
        atACCContextEntities db;
        List<Branch> entBranches;
		List<MasterType> mvMasterType;
		List<MasterValue> mvMasterValue;
        string sFilterCriteria;
        int _SelectedGroupID;
        string _SelectedGroupName;
        #endregion

        #region private Methods
        private void fnPopulateLevels()
        {
            entMVLevels = db.MasterValues.Where(x => x.FK_MasterTypeID ==(int)ENMasterTypeT4.TrialBalanceLevel
                && x.id != 475).ToList();
            cmbLevels.DataSource = entMVLevels;
            cmbLevels.DisplayMember = "Name";
            cmbLevels.ValueMember = "id";
        }
        private void fnPopulateBranches()
        {
            entBranches = ANIHelper.GetLoginBranches();
            cmbBranch.DataSource = entBranches;
            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "id";
        }
        //private bool IsAnySubGroupWithBalance(int iGroupID)
        //{
        //    ANIHelper aniHelper = new ANIHelper();
        //    List<AccountGroup> subGroups = aniHelper.GetAccountGroups(iGroupID).Where(x);
        //    foreach (AccountGroup item in subGroups)
        //    {

        //    }
        //}
        #endregion

		#region Populate events
		private void PopulateAnalysisType()
		{
			try
			{
				mvMasterType = db.MasterTypes.Where(x => x.id == (int)ENMasterTypeT4.Projects || x.id == (int)ENMasterTypeT4.CostCenter).ToList();
				cmbAnalysisType.DataSource = mvMasterType;
				cmbAnalysisType.DisplayMember = "Description";
				cmbAnalysisType.ValueMember = "id";
			}
			catch(Exception)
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
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (radSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (radDetails.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }
            if (radAsOnDate.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtAsondate.Value.ToEnd().ToShortDateString();
            }
            if (radPeriod.Checked)
            {
                if (reportCriteria.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + reportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + reportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDate.ToShortDateString();
                }
            }
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text;
            sFilterCriteria = chkLevels.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgLevel + " = " + cmbLevels.Text : sFilterCriteria;
            if (chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysisType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            sFilterCriteria = chkExcludeZeroLedger.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgApplyExcludeZeroBalanceLedger : sFilterCriteria;
            sFilterCriteria = chkExcludeZeroGroup.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgApplyExcludeZeroBalanceGroup : sFilterCriteria;
        }
		#endregion

        #region FormEvents
        private void TrialBalanceView_Load(object sender, EventArgs e)
        {
            fnPopulateLevels();
            fnPopulateBranches();
            chkExcludeZeroLedger.Checked = true;
			PopulateAnalysisType();
            grpLevelwise.Enabled = false;
			grpAnalysisWise.Enabled = false;
            this.Height = pnlHeader2.Height + grpCommon.Height + grpLevelwise.Height + grpAnalysisWise.Height +  reportCriteria.Height + pnlBottom.Height + 30;
            if (!GlobalFunctions.blnTransactionAnalysis)
            {
                chkAnalysisWise.Visible = grpAnalysisWise.Visible = false;
                this.Height -= grpAnalysisWise.Height - 30;
            }
            reportCriteria.Initialise();
            dtAsondate.Value = DateTime.Now.ToEnd();
        }
        private void radDetails_Click(object sender, EventArgs e)
        {
            if (radSummary.Checked)
            {
                chkLevels.Enabled = true;
            }
            else
            {
                chkLevels.Enabled = false;
                chkLevels.Checked = false;
            }
        }
		private void chkAnalysisWise_CheckedChanged(object sender, EventArgs e)
		{
			if(chkAnalysisWise.Checked)
			{
				grpAnalysisWise.Enabled = true;
			}
			else
			{
				grpAnalysisWise.Enabled = false;
			}
		}
        private void chkLevels_CheckedChanged(object sender, EventArgs e)
        {
               grpLevelwise.Enabled = chkLevels.Checked;
        }
		private void cmbAnalysisType_SelectedValueChanged(object sender, EventArgs e)
		{
			PopulateAnalysisValue();
		}
        private void radPeriod_CheckedChanged(object sender, EventArgs e)
        {
            grpAsonDate.Visible = false;
            reportCriteria.Visible = true;
        }
        private void radAsOnDate_CheckedChanged(object sender, EventArgs e)
        {
            reportCriteria.Visible = false;
            grpAsonDate.Visible = true;            
        }
        #endregion

        #region Framework Events
        private bool TrialBalanceView_atValidate(object source)
        {
            if (chkLevels.Checked)
            {
                if (cmbLevels.SelectedValue == null || cmbLevels.Text == "")
                {
                    errProvider.SetError(cmbLevels, MessageKeys.MsgLevelMustBeSelected);
                    return false;
                }
            }
            return true;
        }
        private void TrialBalanceView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            string sReportCaption;
            if (source != null) _SelectedGroupID = 0;
            if (radPeriod.Checked)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = reportCriteria.ToDate + " " + MessageKeys.MsgAnd + " " + reportCriteria.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgTrialBalanceReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgTrialBalanceReport + " " + MessageKeys.MsgBetween + " " + reportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDate;
                }
            }
            else
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = dtAsondate.LocalizedDateString + " " + MessageKeys.MsgAsOn + " " + MessageKeys.MsgTrialBalanceReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgTrialBalanceReport + " " + MessageKeys.MsgAsOn + " " + dtAsondate.LocalizedDateString;
                }
            }
            if (_SelectedGroupID > 0)
            {
                sReportCaption += " " + MessageKeys.MsgUnder +  " " + _SelectedGroupName;
            }
            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            e.reportParameters.Add(new atReportParameter("ExcludeZeroGroup", chkExcludeZeroGroup.Checked ? "1" : "0"));
            e.reportParameters.Add(new atReportParameter("ExcludeZeroLedger", chkExcludeZeroLedger.Checked ? "1" : "0"));
            e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
    
            string sReportName = "";
            if (radDetails.Checked)
            {
                sReportName = radPeriod.Checked ? "rptTrialBalancePeriodDetail.rdlc" : "rptTrialBalanceDetail.rdlc";
            }
            else
            {
                if (radPeriod.Checked)
                {
                    sReportName = chkLevels.Checked ? "rptTrialBalancePeriodLevelSummary.rdlc" : "rptTrialBalancePeriodSummary.rdlc";
                }
                else
                {                    
                    sReportName = chkLevels.Checked ? "rptTrialBalanceLevelsReport.rdlc" : "rptTrialBalanceSummary.rdlc";
                }
            }
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\" + sReportName;
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            if (radPeriod.Checked)
            {
                sqlParameters.Add(new SqlParameter("FromDate", reportCriteria.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", reportCriteria.ToDate));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("AsOnDate", dtAsondate.Value));
            }
            sqlParameters.Add(new SqlParameter("Level", chkLevels.Checked ? cmbLevels.SelectedValue.ToInt32() : 0));
            sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue.ToInt32()));
            sqlParameters.Add(new SqlParameter("ExcludeZeroGroup", chkExcludeZeroGroup.Checked ? "1" : "0"));
            sqlParameters.Add(new SqlParameter("ExcludeZeroLedger", chkExcludeZeroLedger.Checked ? "1" : "0"));
            if (chkAnalysisWise.Checked)
            {
                sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysisType.SelectedValue.ToInt32()));
                sqlParameters.Add(new SqlParameter("AnalysisValue", cmbAnalysisValue.SelectedValue.ToInt32()));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("AnalysisType", "0"));
                sqlParameters.Add(new SqlParameter("AnalysisValue", "0"));
            }
            sqlParameters.Add(new SqlParameter("SelectedGroupID", _SelectedGroupID));

            SqlHelper sqlh = new SqlHelper();

            if (radPeriod.Checked)
            {
                ds = sqlh.ExecuteProcedure("sp_RptTrialBalancePeriodWise", sqlParameters);
            }            
            else
            {
                ds = sqlh.ExecuteProcedure("sp_RptTrialBalance", sqlParameters);
            }
            if (radDetails.Checked)
            {
                if (radPeriod.Checked)
                    ds.Tables[0].TableName = "dsTrialBalancePeriod";
                else
                    ds.Tables[0].TableName = "dsTrialBalanceDetail";
            }
            else if (radPeriod.Checked)
            {
                ds.Tables[0].TableName = "dsTrialBalancePeriod";
            }
            else if(chkLevels.Checked)
            {
                ds.Tables[0].TableName = "dsTrialBalanceLevels";
            }
            else
            {
                ds.Tables[0].TableName = "dtRptTrialBalanceSummary";
            }

            if (ds.Tables[0].Rows.Count > 0)
            {
                e.DataSource = ds;
            }
            
        }
        private void TrialBalanceView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            Uri link = new Uri(e.Hyperlink);
            if (link.Authority == "ledger")
            {
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                string rowid = param[1];
                if (rowid == "") { return; }
                string sLedgerID = "", sLedgerName = "";
                AccountLedger ledger = db.AccountLedgers.Where(x => x.LedgerCode == rowid).FirstOrDefault();
                if (ledger != null)
                {
                    sLedgerID = ledger.id.ToString();
                    sLedgerName = ledger.LedgerName;
                    sFilterCriteria = MessageKeys.MsgLedgerName + " = " + ledger.LedgerName;
                }
                if (sLedgerID == "") { return; }
                ANIHelper aniHelper = new ANIHelper();
                try
                {
                    List<atReportParameter> reportParameters = new List<atReportParameter>();
                    string sReportPath;
                    if (chkAnalysisWise.Checked)
                    {
                        sReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportAnalysisLedgerwise.rdlc";
                    }
                    else
                    {
                        sReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportLedgerwise.rdlc";
                    }

                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption;
                        if (radPeriod.Checked)
                            sReportCaption = MessageKeys.MsgPeriod + " " + reportCriteria.ToDateString + " " + MessageKeys.MsgAnd + " " + reportCriteria.FromDateString + " " + MessageKeys.MsgBetween + " " + sLedgerName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        else
                            sReportCaption = MessageKeys.MsgPeriod + " " + dtAsondate.Value.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + sLedgerName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption;
                        if (radPeriod.Checked)
                            sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sLedgerName + " " + MessageKeys.MsgBetween + " " + reportCriteria.FromDateString + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDateString + " " + MessageKeys.MsgPeriod;
                        else
                            sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sLedgerName + " " + MessageKeys.MsgBetween + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtAsondate.Value.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    if (radPeriod.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("TransactionFrom", reportCriteria.FromDate));
                        sqlParameters.Add(new SqlParameter("TransactionTo", reportCriteria.ToDate));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("TransactionFrom", GlobalFunctions.dtFinancialFromDate));
                        sqlParameters.Add(new SqlParameter("TransactionTo", dtAsondate.Value));
                    }
                    sqlParameters.Add(new SqlParameter("AccountID", sLedgerID));
                    sqlParameters.Add(new SqlParameter("ManualOB", "0"));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", "0"));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", "0"));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", "0"));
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

                    if (GlobalFunctions.GetANISettings((int)ENANISettings.ModernDashboard))
                    {
                        atReportViewer rptV = new atReportViewer();
                        rptV.frmReportBase = this;
                        //rptV.Show();
                        rptV.Text = this.Text;
                        rptV.ShowReport(sReportPath, ds, reportParameters);
                        atACC.UI.NewDash.CreateNewPage(rptV);
                        this.Cursor = Cursors.Arrow;
                    }
                    else
                    {
                        atReportViewer rptV = new atReportViewer();
                        rptV.frmReportBase = this;
                        rptV.Show();
                        rptV.ShowReport(sReportPath, ds, reportParameters);
                        this.Cursor = Cursors.Arrow;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (link.Authority == "group")
            {
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                int rowid = param[1].ToInt32();
                if (rowid == 0) { return; }
                string sGroupID = "", sGroupName = "";
                AccountGroup group = db.AccountGroups.Where(x => x.id == rowid).FirstOrDefault();
                if (group != null)
                {
                    sGroupID = group.id.ToString();
                    sGroupName = group.GroupName;
                    sFilterCriteria = MessageKeys.MsgGroupName + " = " + group.GroupName;
                }
                if (sGroupID == "") { return; }

                
                ANIHelper aniHelper = new ANIHelper();
                try
                {
                    if (chkLevels.Checked)
                    {
                        _SelectedGroupID = sGroupID.ToInt32();
                        _SelectedGroupName = sGroupName;

                        if (GetSubGroupBalance() == 0)
                            chkLevels.Checked = false; //Show ledger details
                        PreviewClick(null, e);
                        chkLevels.Checked = true;
                    }
                    else
                    {
                        List<atReportParameter> reportParameters = new List<atReportParameter>();
                        string sReportPath;
                        if (chkAnalysisWise.Checked)
                        {
                            sReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportAnalysisHDR.rdlc";
                        }
                        else
                        {
                            sReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportHDR.rdlc";
                        }
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption;
                            if (radPeriod.Checked)
                                sReportCaption = MessageKeys.MsgPeriod + " " + reportCriteria.ToDateString + " " + MessageKeys.MsgAnd + " " + reportCriteria.FromDateString + " " + MessageKeys.MsgBetween + " " + sGroupName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                            else
                                sReportCaption = MessageKeys.MsgPeriod + " " + dtAsondate.Value.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + sGroupName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                            reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption;
                            if (radPeriod.Checked)
                                sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sGroupName + " " + MessageKeys.MsgBetween + " " + reportCriteria.FromDateString + " " + MessageKeys.MsgAnd + " " + reportCriteria.ToDateString + " " + MessageKeys.MsgPeriod;
                            else
                                sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sGroupName + " " + MessageKeys.MsgBetween + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtAsondate.Value.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                            reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                        DataSet ds = new DataSet();
                        DataTable dt = new DataTable();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>();
                        if (radPeriod.Checked)
                        {
                            sqlParameters.Add(new SqlParameter("TransactionFrom", reportCriteria.FromDate));
                            sqlParameters.Add(new SqlParameter("TransactionTo", reportCriteria.ToDate));
                        }
                        else
                        {
                            sqlParameters.Add(new SqlParameter("TransactionFrom", GlobalFunctions.dtFinancialFromDate));
                            sqlParameters.Add(new SqlParameter("TransactionTo", dtAsondate.Value));
                        }
                        sqlParameters.Add(new SqlParameter("AccGroupID", sGroupID.ToInt32()));
                        sqlParameters.Add(new SqlParameter("ManualOB", "0"));
                        sqlParameters.Add(new SqlParameter("ManualOBAmount", "0"));
                        sqlParameters.Add(new SqlParameter("LedgerCurrency", "0"));
                        sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                        sqlParameters.Add(new SqlParameter("PDC", "0"));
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

                        if (GlobalFunctions.GetANISettings((int)ENANISettings.ModernDashboard))
                        {
                            atReportViewer rptV = new atReportViewer();
                            rptV.frmReportBase = this;
                            //rptV.Show();
                            rptV.Text = this.Text;
                            rptV.ShowReport(sReportPath, ds, reportParameters);
                            atACC.UI.NewDash.CreateNewPage(rptV);
                            this.Cursor = Cursors.Arrow;
                        }
                        else
                        {
                            atReportViewer rptV = new atReportViewer();
                            rptV.frmReportBase = this;
                            rptV.Show();
                            rptV.ShowReport(sReportPath, ds, reportParameters);
                            this.Cursor = Cursors.Arrow;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (link.Authority == "ataccplus")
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

        private decimal GetSubGroupBalance()
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            if (radPeriod.Checked)
            {
                sqlParameters.Add(new SqlParameter("AsOnDate", reportCriteria.ToDate));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("AsOnDate", dtAsondate.Value));
            }
            sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue.ToInt32()));
            if (chkAnalysisWise.Checked)
            {
                sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysisType.SelectedValue.ToInt32()));
                sqlParameters.Add(new SqlParameter("AnalysisValue", cmbAnalysisValue.SelectedValue.ToInt32()));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("AnalysisType", "0"));
                sqlParameters.Add(new SqlParameter("AnalysisValue", "0"));
            }
            sqlParameters.Add(new SqlParameter("GroupID", _SelectedGroupID));
            SqlHelper sqlh = new SqlHelper();
            DataSet dsBalance = sqlh.ExecuteProcedure("sp_GetAccountGroupBalance", sqlParameters);
            return dsBalance.Tables[0].Rows[0][0].ToString2().ToDecimal();
        }

        private void TrialBalanceView_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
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
                string sAnalysisTypeID = "";
                string sAnalysisID = "";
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
                        sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom));
                        sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo));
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
                        sqlParameters.Add(new SqlParameter("TransactionFrom", sTransactionFrom));
                        sqlParameters.Add(new SqlParameter("TransactionTo", sTransactionTo));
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

        #endregion

    }
}
