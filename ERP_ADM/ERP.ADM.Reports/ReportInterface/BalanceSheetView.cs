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
using atACC.Framework.NepaliDateConversion;
namespace atACC.ADM.Reports
{
    public partial class BalanceSheetView : atReportFormBase
    {
        #region Constructor
        public BalanceSheetView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            txtClosingStock.Format = NumberFormat;
            dtCurrAsOnDate = DateTime.MinValue;
        }
        #endregion

        #region Private Methods
        atACCContextEntities db;
        List<Branch> entBranches;
        string NumberFormat;
        List<MasterType> mvMasterType;
        List<MasterValue> mvMasterValue;
        string sAnalysisTypeID;
        string sAnalysisID;
        string sFilterCriteria;
        DateTime dtCurrAsOnDate;
        #endregion

        #region Populate Event
        private void fnPopulateBranches()
        {
            entBranches = ANIHelper.GetLoginBranches();
            cmbBranch.DataSource = entBranches;
            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "id";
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
            }
            catch (Exception)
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
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtasondate.Value.ToEnd().ToShortDateString();
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text;
            if(chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysisType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            sFilterCriteria = chkIgnoreZeroStock.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgApplyIgnoreZeroStock : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void BalanceSheetView_Load(object sender, EventArgs e)
        {
            try
            {
                fnPopulateBranches();
                PopulateAnalysisType();
                dtasondate.Value = DateTime.Now;
                grpAnalysisWise.Enabled = false;
                chkAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
                grpAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
                if (!GlobalFunctions.blnTransactionAnalysis)
                {
                    this.Height = pnlHeader2.Height + grpCommon.Height + grpBranchwise.Height +pnlBottom.Height+ 15;
                }
                dtasondate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    int entIgnoreZeroStock = chkIgnoreZeroStock.Checked ? 1 : 0;
                    ANIHelper anihelper = new ANIHelper();
                    txtClosingStock.Value = anihelper.getStockValue(dtasondate.Value, cmbBranch.SelectedValue.ToString2().ToInt32(), 0, 0, entIgnoreZeroStock, chkAnalysisWise.Checked, cmbAnalysisType.SelectedValue.ToInt32(), cmbAnalysisValue.SelectedValue.ToInt32());
                    dtCurrAsOnDate = dtasondate.Value;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Publish(ex);
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAnalysisWise_CheckedChanged(object sender, EventArgs e)
        {
            grpAnalysisWise.Enabled = true;
        }
        private void cmbAnalysisType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateAnalysisValue();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void BalanceSheetView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
				if(radSummary.Checked)
				{
					e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBalanceSheetSummary.rdlc";
				}
				else
				{
					e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBalanceSheetDetail.rdlc";
				}
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = dtasondate.LocalizedDateString + " " + MessageKeys.MsgAsOn + " " + MessageKeys.MsgBalanceSheetReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else 
                {
                    string sReportCaption = MessageKeys.MsgBalanceSheetReport+ " " + MessageKeys.MsgAsOn+ " " + dtasondate.LocalizedDateString;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

				DataSet ds = new DataSet();
				List<SqlParameter> sqlParameters = new List<SqlParameter>();
				sqlParameters.Add(new SqlParameter("AsOnDate", dtasondate.Value));
				sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue.ToInt32()));
				sqlParameters.Add(new SqlParameter("ClosingStock", txtClosingStock.Value));
				sqlParameters.Add(new SqlParameter("Mode", radSummary.Checked ? 1 : 2));
                if (chkAnalysisWise.Checked)
                {
                    sqlParameters.Add(new SqlParameter("AnalysisTypeID", cmbAnalysisType.SelectedValue.ToInt32()));
                    sqlParameters.Add(new SqlParameter("AnalysisValueID", cmbAnalysisValue.SelectedValue.ToInt32()));
                }
                sqlParameters.Add(new SqlParameter("IgnoreStockTransfer", chkIgnoreStockTransfer.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                if (chkAnalysisWise.Checked)
                {
                    ds = sqlh.ExecuteProcedure("sp_RptBalanceSheetAnalysisSummary", sqlParameters);
                }
                else
                {
                    ds = sqlh.ExecuteProcedure("sp_RptBalanceSheetSummary", sqlParameters);
                }
				ds.Tables[0].TableName = "dtRptBalanceSheetAsset";
				ds.Tables[1].TableName = "dtRptBalanceSheetLiab";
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
        private void BalanceSheetView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            Uri link = new Uri(e.Hyperlink);
            if (link.Authority == "ledger")
            {
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                int rowid = param[1].ToInt32();
                if (rowid == 0) { return; }
                string sLedgerID = "", sLedgerName = "";
                AccountLedger ledger = db.AccountLedgers.Where(x => x.id == rowid).FirstOrDefault();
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
                        string sReportCaption = MessageKeys.MsgPeriod + " " + dtasondate.Value.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + sLedgerName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sLedgerName + " " + MessageKeys.MsgBetween + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtasondate.Value.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", GlobalFunctions.dtFinancialFromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", dtasondate.Value));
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
                        string sReportCaption = MessageKeys.MsgPeriod + " " + dtasondate.Value.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + sGroupName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sGroupName + " " + MessageKeys.MsgBetween + " " + GlobalFunctions.dtFinancialFromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtasondate.Value.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                    DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", GlobalFunctions.dtFinancialFromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", dtasondate.Value));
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
        private void BalanceSheetView_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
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

        private bool BalanceSheetView_atValidate(object source)
        {
            if (dtCurrAsOnDate != dtasondate.Value && chkAutoCalculateStock.Checked)
            {
                btnCalculate_Click(null, null);
            }
            return true;
        }

        private void chkAutoCalculateStock_CheckedChanged(object sender, EventArgs e)
        {
            btnCalculate.Enabled = !chkAutoCalculateStock.Checked;
        }
    }
}
