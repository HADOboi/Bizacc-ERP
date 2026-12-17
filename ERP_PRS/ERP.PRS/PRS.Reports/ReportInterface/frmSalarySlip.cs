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
using atACC.Payroll.SubForms;

namespace atACC.Payroll
{
    public partial class frmSalarySlip : atReportFormBase
    {
        #region Constructor
        public frmSalarySlip()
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
        List<Employee> mvEmployees;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void PopulateOfficialDetails()
        {
            try
            {
                #region EmployeeType
                List<MasterValue> entEmployeeType = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.EmployeeType).OrderBy(x => x.Name).ToList();
                MasterValue entEmpType = new MasterValue();
                entEmpType.id = 0;
                entEmpType.Description = MessageKeys.MsgAll;
                entEmployeeType.Insert(0, entEmpType);
                objLib.fnFillCombo(ref cmbEmployeeType, entEmployeeType, "Description", "id");
                #endregion

                #region UserRole
                List<UserRole> entUserRoles = db.UserRoles.OrderBy(x => x.RoleName).ToList();
                UserRole entUserRole = new UserRole();
                entUserRole.id = 0;
                entUserRole.RoleName = MessageKeys.MsgAll;
                entUserRoles.Insert(0, entUserRole);
                objLib.fnFillCombo(ref cmbUserRole, entUserRoles, "RoleName", "id");
                #endregion

                #region Department
                List<Department> entDepartments = db.Departments.OrderBy(x => x.Name).ToList();
                Department entDepartment = new Department();
                entDepartment.id = 0;
                entDepartment.Name = MessageKeys.MsgAll;
                entDepartments.Insert(0, entDepartment);
                objLib.fnFillCombo(ref cmbDepartment, entDepartments, "Name", "id");
                #endregion

                #region Designation
                List<Designation> entDesignations = db.Designations.OrderBy(x => x.Name).ToList();
                Designation entDesignation = new Designation();
                entDesignation.id = 0;
                entDesignation.Name = MessageKeys.MsgAll;
                entDesignations.Insert(0, entDesignation);
                objLib.fnFillCombo(ref cmbDesignation, entDesignations, "Name", "id");
                #endregion

                #region Category
                List<Category> entCategorys = db.Categorys.OrderBy(x => x.Name).ToList();
                Category entCategory = new Category();
                entCategory.id = 0;
                entCategory.Name = MessageKeys.MsgAll;
                entCategorys.Insert(0, entCategory);
                objLib.fnFillCombo(ref cmbCategory, entCategorys, "Name", "id");
                #endregion

                #region AppointedAs
                List<MasterValue> entAppointedAsList = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.Appointedas).OrderBy(x => x.Name).ToList();
                MasterValue entAppointedAs = new MasterValue();
                entAppointedAs.id = 0;
                entAppointedAs.Description = MessageKeys.MsgAll;
                entAppointedAsList.Insert(0, entAppointedAs);
                objLib.fnFillCombo(ref  cmbAppointedAs, entAppointedAsList, "Description", "id");
                #endregion

                #region SalaryFrequency
                List<MasterValue> entSalaryFrequencys = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryFrequency).OrderBy(x => x.Name).ToList();
                MasterValue entSalaryFrequency = new MasterValue();
                entSalaryFrequency.id = 0;
                entSalaryFrequency.Description = MessageKeys.MsgAll;
                entSalaryFrequencys.Insert(0, entSalaryFrequency);
                objLib.fnFillCombo(ref cmbSalaryFreequency, entSalaryFrequencys, "Description", "id");
                #endregion

                #region WorkShift
                List<WorkShiftHDR> entShifts = db.WorkShiftHDRs.OrderBy(x => x.ShiftName).ToList();
                WorkShiftHDR entShift = new WorkShiftHDR();
                entShift.id = 0;
                entShift.ShiftName = MessageKeys.MsgAll;
                entShifts.Insert(0, entShift);
                objLib.fnFillCombo(ref cmbWorkShift, entShifts, "ShiftName", "id");
                #endregion

                #region Branch
                List<Branch> entBranchs = db.Branches.OrderBy(x => x.Name).ToList();
                Branch entBranch = new Branch();
                entBranch.id = 0;
                entBranch.Name = MessageKeys.MsgAll;
                entBranchs.Insert(0, entBranch);
                objLib.fnFillCombo(ref cmbBranch, entBranchs, "Name", "id");
                #endregion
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(rbtOfficialDetials, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(rbtEmployee, MessageKeys.MsgEnableToSearchUsingNameOrCode);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmSalarySlip_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateOfficialDetails();
                ShowToolTip();
                rbtEmployee.Checked = true;
                grpEmployee.Enabled = true;
                grpOfficialDetails.Enabled = false;
                txtName.Focus();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtEmployee_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtEmployee.Checked)
                {
                    grpEmployee.Enabled = true;
                    grpOfficialDetails.Enabled = false;
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbUserRole.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;
                    cmbAppointedAs.SelectedIndex = 0;
                    cmbSalaryFreequency.SelectedIndex = 0;
                    cmbWorkShift.SelectedIndex = 0;
                    cmbBranch.SelectedIndex = 0;
                    txtName.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtOfficialDetials_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtOfficialDetials.Checked)
                {
                    grpEmployee.Enabled = false;
                    grpOfficialDetails.Enabled = true;
                    txtName.Text = "";
                    errProvider.Clear();
                    cmbEmployeeType.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 0, 0, DateTime.Now, 0, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtName.Text = frm.SelectedEmployeeName;
                    txtName.Tag = frm.SelectedEmployeeID;
                    txtName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtName.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmSalarySlip_atValidate(object source)
        {
            try
            {
                if (rbtEmployee.Checked == true && txtName.Text == "")
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEnterEmployeeName);
                    txtName.Focus();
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
        private void frmSalarySlip_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptSalarySlipReportHDR.rdlc";
                string sReportCaption = MessageKeys.MsgSalarySlip;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();

                sqlParameters.Add(new SqlParameter("id", txtName.Text.Trim() != string.Empty ? txtName.Tag : 0));
                sqlParameters.Add(new SqlParameter("EmpType", cmbEmployeeType.SelectedValue));
                sqlParameters.Add(new SqlParameter("UserRole", cmbUserRole.SelectedValue));
                sqlParameters.Add(new SqlParameter("Dept", cmbDepartment.SelectedValue));
                sqlParameters.Add(new SqlParameter("Designation", cmbDesignation.SelectedValue));
                sqlParameters.Add(new SqlParameter("Category", cmbCategory.SelectedValue));
                sqlParameters.Add(new SqlParameter("Appointedas", cmbAppointedAs.SelectedValue));
                sqlParameters.Add(new SqlParameter("Salaryfrequency", cmbSalaryFreequency.SelectedValue));
                sqlParameters.Add(new SqlParameter("WorkShift", cmbWorkShift.SelectedValue));
                sqlParameters.Add(new SqlParameter("Branch", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPRS_SalarySlipReportHDR", sqlParameters);
                ds.Tables[0].TableName = "dsSalarySlipReportHDR";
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
        private void frmSalarySlip_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sHDRID = e.Parameters["HDRID"].Values[0].ToString();
                string sEmployeeID = e.Parameters["EmployeeID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsSalarySlipReportDTL")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("EmployeeID", sEmployeeID));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPRS_SalarySlipReportDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsSalarySlipReportDTL";
                    ReportDataSource rds = new ReportDataSource("dsSalarySlipReportDTL", ds.Tables[0]);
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
        private void frmSalarySlip_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.PRS_SalaryPaymentView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_PRS_SalaryPaymentHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalarySlip_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptSalarySlip.rdlc";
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
