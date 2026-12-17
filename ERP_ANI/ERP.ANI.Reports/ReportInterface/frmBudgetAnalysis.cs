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

namespace atACC.ANI.Reports
{
    public partial class frmBudgetAnalysis : atReportFormBase
    {
        #region Constructor
        public frmBudgetAnalysis()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        AccountGroup entAccountGroup;
        BudgetHDR entBudget;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulateBudget()
        {
            try
            {
                List<BudgetHDR> entBudgetlist = db.BudgetHDRs.ToList();
                entBudget = new BudgetHDR();
                entBudget.id = 0;
                entBudget.BudgetName = MessageKeys.MsgAll;
                entBudgetlist.Insert(0, entBudget);
                objLib.fnFillCombo(ref cmbBudgetName, entBudgetlist, "BudgetName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccountGroup()
        {
            try
            {
                List<AccountGroup> entAccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                entAccountGroup = new AccountGroup();
                entAccountGroup.id = 0;
                entAccountGroup.Code = "0";
                entAccountGroup.GroupName = MessageKeys.MsgAll;
                entAccountGroups.Insert(0, entAccountGroup);
                objLib.fnFillCombo(ref cmbAccountGroup, entAccountGroups, "GroupName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (radSummarised.Checked) ? ("\n" + MessageKeys.MsgSummary + " " + MessageKeys.MsgReport) : ("\n" + MessageKeys.MsgDetail + " " + MessageKeys.MsgReport);
            sFilterCriteria = (cmbBudgetName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBudgetName + " = " + cmbBudgetName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAccountGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccountGroup.Text) : sFilterCriteria;
        }
        #endregion

        #region FormEvents
        private void frmBudgetAnalysis_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBudget();
                PopulateAccountGroup();
                radSummarised.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameworkEvents
        private void frmBudgetAnalysis_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
				int iGroupID = cmbAccountGroup.SelectedValue == null ? 0 : cmbAccountGroup.SelectedValue.ToInt32();
                if (radSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBudgetAnalysisReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = cmbBudgetName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBudgetAnalysisReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBudgetAnalysisReport + " " + MessageKeys.MsgOf + " " + cmbBudgetName.Text;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("GroupID", iGroupID));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBudgetAnalysisReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsBudgetAnalysisReportSummary";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (cmbBudgetName.Text != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" BudgetName = '" + cmbBudgetName.Text + "'And");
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
                        dt.TableName = "dsBudgetAnalysisReportSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
                else if (radDetailed.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBudgetAnalysisReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = cmbBudgetName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBudgetAnalysisReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBudgetAnalysisReport + " " + MessageKeys.MsgOf + " " + cmbBudgetName.Text;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("GroupID", iGroupID));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBudgetAnalysisReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsBudgetAnalysisReportDetail";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (cmbBudgetName.Text != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" BudgetName = '" + cmbBudgetName.Text + "'And");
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
                        dt.TableName = "dsBudgetAnalysisReportDetail";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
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
        private void frmBudgetAnalysis_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBudgetAnalysisReportSummary.rdlc";
                }
                else if (radDetailed.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBudgetAnalysisReportDetail.rdlc";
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
