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
    public partial class ProjectReportView : atReportFormBase
    {
        #region Private Methods
        atACCContextEntities db;
        List<Project> entProjects;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public ProjectReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            rbtSalesAndPurchase.Visible = GlobalFunctions.blnGenerateSalesForProjectUsingPurchase;
        }
        #endregion

        #region private Methods
        private void fnPopulateLevels()
        {
            entProjects = db.Projects.OrderBy(x => x.PlannedStartDate).ToList();
            cmbProjects.DataSource = entProjects;
            cmbProjects.DisplayMember = "ProjectName";
            cmbProjects.ValueMember = "id";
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
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgProjectName + " = " + cmbProjects.Text;
        }
        #endregion

        #region FormEvents
        private void ProjectReportView_Load(object sender, EventArgs e)
        {
            fnPopulateLevels();
        }
        private void ProjectReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            if (rbtTransactionwise.Checked)
            {                
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + cmbProjects.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgProjectReport;
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgProjectReport + " " + MessageKeys.MsgOf + " " + cmbProjects.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectReport.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ProjectID", cmbProjects.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProjectReport", sqlParameters);
                ds.Tables[0].TableName = "dsProjectDetailsReport";
                ds.Tables[1].TableName = "dsProjectReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            else if(rbtAssetAndLiabilities.Checked)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + cmbProjects.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgProjectwiseIncomeAndExpence;
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgProjectwiseAssetAndLiability+ " " +MessageKeys.MsgReport+ " " + MessageKeys.MsgOf + " " + cmbProjects.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectAssetAndLiabilities.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ProjectID", cmbProjects.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProjectAssetAndLiability", sqlParameters);
                ds.Tables[0].TableName = "dsAsset";
                ds.Tables[1].TableName = "dsLiabilities";  
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            else if (rbtIncomeAndExpence.Checked)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + cmbProjects.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgProjectwiseIncomeAndExpence;
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgProjectwiseIncomeAndExpence + " " +MessageKeys.MsgReport+ " " + MessageKeys.MsgOf + " " + cmbProjects.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectIncomeAndExpence.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ProjectID", cmbProjects.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProjectIncomeAndExpence", sqlParameters);
                ds.Tables[0].TableName = "dsIncome";
                ds.Tables[1].TableName = "dsExpence";  
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            else if (rbtSalesAndPurchase.Checked)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + cmbProjects.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgProjectwiseSalesandPurchase;
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgProjectwiseSalesandPurchase + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgOf + " " + cmbProjects.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectSalesAndPurchase.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ProjectID", cmbProjects.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProjectSalesAndPurchase", sqlParameters);
                ds.Tables[0].TableName = "dsProjectSalesAndPurchase";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
        }
        private bool ProjectReportView_atValidate(object source)
        {

            if (cmbProjects.SelectedValue == null || cmbProjects.Text == "")
            {
                errProvider.SetError(cmbProjects, MessageKeys.MsgProjectNameMustBeEntered);
                return false;
            }
            return true;
        }
        private void ProjectReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtTransactionwise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectReport.rdlc";
                }
                else if (rbtAssetAndLiabilities.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectAssetAndLiabilities.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectIncomeAndExpence.rdlc";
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
