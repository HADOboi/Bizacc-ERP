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
using System.Data.SqlClient;
using atACCORM;
namespace atACC.ANI.Reports
{
    public partial class frmDayBookReport : atReportFormBase
    {
        #region Constructor
        public frmDayBookReport()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
		StringBuilder _AnalysisCondition = new StringBuilder();
        Branch mvBranch;
		List<MasterType> mvMasterType;
        List<MasterValue> mvMasterValue;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulateBranch()
        {
            try
            {
                db = atContext.CreateContext();
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbBranchName, mvBranchs, "Name", "id");
                //cmbBranchName.SelectedIndex = 1;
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
                cmbAnalysistype.DataSource = mvMasterType;
                cmbAnalysistype.DisplayMember = "Description";
                cmbAnalysistype.ValueMember = "id";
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
                int typid = cmbAnalysistype.SelectedValue.ToString().ToInt32();
                mvMasterValue = db.MasterValues.Where(x => x.FK_MasterTypeID == typid).ToList();
                cmbAnalysisValue.DataSource = mvMasterValue;
                cmbAnalysisValue.DisplayMember = "Description";
                cmbAnalysisValue.ValueMember = "id";
                //cmbAnalysisValue.SelectedIndex = -1;
			}
			catch(Exception)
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
            sFilterCriteria = (radSummarised.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSummary) : (sFilterCriteria + "\n" + MessageKeys.MsgDetail);
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (chkBranchUnder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludeSubbranches ) : sFilterCriteria;
            if (chkAnalysisWise.Checked)
            {
                sFilterCriteria = (cmbAnalysistype.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysistype.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisValue.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisValue + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
            }
            if (rbtHomeCurrency.Visible && radDetailed.Checked)
            {
                sFilterCriteria = (rbtHomeCurrency.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
        }
        #endregion

        #region FormEvents
        private void frmDayBookReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                ucrDatePicker.Initialise();
				PopulateAnalysisType();
				PopulateAnalysisValue();
                chkAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
                grpAnalysisWise.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
				grpAnalysisWise.Enabled = false;
                cmbFormats.DataSource = GlobalFunctions.getReportFormats();
                cmbFormats.DisplayMember = "Name";
                cmbFormats.ValueMember = "id";
                cmbFormats.SelectedIndex = 0;
                if (!GlobalFunctions.blnTransactionAnalysis)
                {
                    this.Height = pnlHeader2.Height + grpBranch.Height +ucrDatePicker.Height + pnlBottom.Height + 15;
                }
            }
            catch (Exception)
            {
                throw;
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
        private void radSummarised_CheckedChanged(object sender, EventArgs e)
        {
            if (radSummarised.Checked == true)
            {
                rbtTransactionCurreny.Checked = true;
                pnlCurrencyCriteria.Enabled = false;
            }
            else
            {
                pnlCurrencyCriteria.Enabled = true;
            }
        }
		private void cmbAnalysistype_SelectedIndexChanged(object sender, EventArgs e)
		{
			
		}
        private void cmbAnalysistype_SelectedValueChanged(object sender, EventArgs e)
        {
            PopulateAnalysisValue();
        }
        #endregion

        #region Framework Events
        private bool frmDayBookReport_atValidate(object source)
        {
            if (chkAnalysisWise.Checked && cmbAnalysisValue.Text.Trim() == string.Empty)
            {
                errProvider.SetError(cmbAnalysisValue, MessageKeys.MsgAnalysisValueMustBeSelected);
                cmbAnalysisValue.Focus();
                return false;
            }
            return true;
        }
        private void frmDayBookReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (radSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDayBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDayBookReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgDayBookReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysistype.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisValue", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPDayBookSummaryAnalysisWise", sqlParameters);
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPDayBookSummary", sqlParameters);
                    }
                    ds.Tables[0].TableName = "dsDayBookSummary";
                    e.DataSource = ds;
                }
                else if (radDetailed.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDayBookReportDtl" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDayBookReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgDayBookReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("CashOB", MessageKeys.MsgCashOpeningBalance));
                    sqlParameters.Add(new SqlParameter("BankOB", MessageKeys.MsgBankOpeningBalance));
                    sqlParameters.Add(new SqlParameter("CashCB", MessageKeys.MsgCashClosingBalance));
                    sqlParameters.Add(new SqlParameter("BankCB", MessageKeys.MsgBankClosingBalance));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("Homecurrency", rbtHomeCurrency.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    if (chkAnalysisWise.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysistype.SelectedValue));
                        sqlParameters.Add(new SqlParameter("AnalysisValue", cmbAnalysisValue.SelectedValue));
                    }
                    SqlHelper sqlh = new SqlHelper();
                    if (chkAnalysisWise.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPDayBookAnalysisWise", sqlParameters);
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPDayBook", sqlParameters);
                    }
                    ds.Tables[0].TableName = "dsDayBook";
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
        private void frmDayBookReport_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
        private void frmDayBookReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDayBookReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDayBookReportDtl" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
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
