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
    public partial class CheckListProjectView : atReportFormBase
    {
        #region Constructor
        public CheckListProjectView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Methods
        atACCContextEntities db;
        List<Project> entProjects;
        List<MasterValue> entStatus;
        string sFilterCriteria;
        #endregion

        #region private Methods
        private void fnPopulateLevels()
        {
            entProjects = db.Projects.OrderBy(x => x.PlannedStartDate).ToList();
            cmbProjects.DataSource = entProjects;
            cmbProjects.DisplayMember = "ProjectName";
            cmbProjects.ValueMember = "id";

            entStatus = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ProjectStatus).ToList();
            cmbStatus.DataSource = entStatus;
            cmbStatus.DisplayMember = "Description";
            cmbStatus.ValueMember = "id";
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtProjectwise.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgProjectName + " = " + cmbProjects.Text;
            }
            if (rbtProjectStatus.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgProjectStatus + " = " + cmbStatus.Text;
            }
        }
        #endregion

        #region Form Events
        private void rbtProjectwise_CheckedChanged(object sender, EventArgs e)
        {
            grpProjectwise.Enabled = true;
            grpStatus.Enabled = false;
        }
        private void rbtProjectStatus_CheckedChanged(object sender, EventArgs e)
        {
            grpProjectwise.Enabled = false;
            grpStatus.Enabled = true;
        }
        private void tbtAll_CheckedChanged(object sender, EventArgs e)
        {
            grpProjectwise.Enabled = false;
            grpStatus.Enabled = false;
        }
        #endregion

        #region Framework Events
        private void CheckListProjectView_Load(object sender, EventArgs e)
        {
            fnPopulateLevels();
            grpProjectwise.Enabled = grpStatus.Enabled = false;
        }
        private bool CheckListProjectView_atValidate(object source)
        {
            try
            {
                if (rbtProjectwise.Checked == true && cmbProjects.Text == "")
                {
                    errProvider.SetError(cmbProjects, MessageKeys.MsgProjectNameMustBeEntered); return false;
                }
                if (rbtProjectStatus.Checked == true && cmbStatus.Text == "")
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgProjectStatusMustBeEntered); return false;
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
        private void CheckListProjectView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                string sReportCaption = "Project" + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            }
            else
            {
                string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + "Project";
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            }
            e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListProject.rdlc";
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProjectID", rbtProjectwise.Checked ? cmbProjects.SelectedValue : 0));
            sqlParameters.Add(new SqlParameter("Status", rbtProjectStatus.Checked ? cmbStatus.SelectedValue : 0));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SPCheckListProject", sqlParameters);
            ds.Tables[0].TableName = "dsCheckListProject";
            if (ds.Tables[0].Rows.Count > 0)
            {
                e.DataSource = ds;
            }
        }
        private void CheckListProjectView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListProject.rdlc";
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
