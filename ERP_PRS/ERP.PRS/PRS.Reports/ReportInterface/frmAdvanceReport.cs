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
    public partial class frmAdvanceReport : atReportFormBase
    {
        #region Constructor
        public frmAdvanceReport()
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
        string sFilterCriteria;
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
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region VoucherNo
                List<AdvanceorLoanHDR> advance = db.AdvanceorLoanHDRs.ToList();
                txtVoucherNo.LoadSuggest(advance, "VoucherNo");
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
        private void FilterCriteria()
        {
            try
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
                sFilterCriteria = rbtEmployee.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeName + " = " + txtName.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbEmployeeType.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeType + " = " + cmbEmployeeType.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbUserRole.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgUserRole + " = " + cmbUserRole.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbDepartment.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDepartment + " = " + cmbDepartment.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbDesignation.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDesignation + " = " + cmbDesignation.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbCategory.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgCategory + " = " + cmbCategory.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbAppointedAs.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgAppointedAs + " = " + cmbAppointedAs.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbSalaryFreequency.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgSalaryFreequency + " = " + cmbSalaryFreequency.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbWorkShift.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgWorkShift + " = " + cmbWorkShift.Text : sFilterCriteria;
                sFilterCriteria = rbtOfficialDetials.Checked && cmbBranch.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text : sFilterCriteria;
                sFilterCriteria = rbtVoucherNo.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNo.Text : sFilterCriteria;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmAdvanceReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateOfficialDetails();
                ShowToolTip();
                rbtEmployee.Checked = true;
                grpEmployee.Enabled = true;
                grpOfficialDetails.Enabled = grpVoucherNo.Enabled = false;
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
                    grpVoucherNo.Enabled = false;
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbUserRole.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;
                    cmbAppointedAs.SelectedIndex = 0;
                    cmbSalaryFreequency.SelectedIndex = 0;
                    cmbWorkShift.SelectedIndex = 0;
                    txtName.Focus();
                    txtVoucherNo.Text = "";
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
                if (rbtOfficialDetials.Checked)
                {
                    grpEmployee.Enabled = false;
                    grpOfficialDetails.Enabled = true;
                    txtName.Text = "";
                    txtVoucherNo.Text = "";
                    errProvider.Clear();
                    cmbEmployeeType.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtVoucherNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtVoucherNo.Checked)
                {
                    grpEmployee.Enabled = false;
                    grpOfficialDetails.Enabled = false;
                    grpVoucherNo.Enabled = true;
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbUserRole.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;
                    cmbAppointedAs.SelectedIndex = 0;
                    cmbSalaryFreequency.SelectedIndex = 0;
                    cmbWorkShift.SelectedIndex = 0;
                    txtVoucherNo.Focus();
                    txtName.Text = "";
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

                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 0, 0, DateTime.Now, 0,0);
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
        private bool frmAdvanceReport_atValidate(object source)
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
        private void frmAdvanceReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAdvanceReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAdvanceReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgAdvanceReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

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
                sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPRS_AdvanceReport", sqlParameters);
                ds.Tables[0].TableName = "dsAdvanceReport";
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
        private void frmAdvanceReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.PRS_AdvanceView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_PRS_AdvanceorLoanHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmAdvanceReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAdvanceReport.rdlc";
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
