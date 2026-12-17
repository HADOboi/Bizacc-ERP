using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonMessages;
using atACCFramework.Common;

//****Created by Dinesh****

namespace atACC.ADM.Reports
{
    public partial class frmCheckListEmployee : atReportFormBase
    {
        #region Constructor
        public frmCheckListEmployee()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateEmployee()
        {
            try
            {
                List<Employee> mvEmployees = db.Employees.ToList();
                txtCode.LoadSuggest(mvEmployees, "Code");
                txtName.LoadSuggest(mvEmployees, "Name");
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
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(rbtEmployeeWise, MessageKeys.MsgEnableToSearchUsingNameOrCode);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgChecklist;
            sFilterCriteria = rbtEmployeeWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeName + " = " + txtName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListEmployee_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateEmployee();
                ShowToolTip();
                txtCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Employee> emp = db.Employees.ToList();
                List<Employee> selEmp = emp.Where(x => x.Code == txtCode.Text).ToList();
                if (selEmp.Count > 0)
                {
                    txtName.Text = selEmp.Select(x => x.Name).Single();
                    txtName.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Employee> emp = db.Employees.ToList();
                List<Employee> selEmp = emp.Where(x => x.Name == txtName.Text).ToList();
                if (selEmp.Count > 0)
                {
                    txtCode.Text = selEmp.Select(x => x.Code).Single();
                    txtName.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlMain.Enabled = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtEmployeeWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlMain.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListEmployee_atValidate(object source)
        {
            try
            {
                if (rbtEmployeeWise.Checked == true && txtCode.Text == "" && txtName.Text == "")
                {
                    errProvider.SetError(rbtEmployeeWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListEmployee_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListEmployee.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgEmployee + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgEmployee;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("EmployeeName", txtName.Text));
                sqlParameters.Add(new SqlParameter("EmployeeCode", txtCode.Text));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListEmployee", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListEmployee";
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
        private void frmCheckListEmployee_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransaction(EnContextID.ADM_Employee, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListEmployee_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListEmployee.rdlc";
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
