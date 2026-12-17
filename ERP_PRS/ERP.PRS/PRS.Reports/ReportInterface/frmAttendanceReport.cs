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
    public partial class frmAttendanceReport : atReportFormBase
    {
        #region Constructor
        public frmAttendanceReport()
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

                #region LeaveType
                List<MasterValue> m_LeaveTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveType).OrderBy(x => x.Name).ToList();
                MasterValue m_LeaveType = new MasterValue
                {
                    id = 0,
                    Name = MessageKeys.MsgAll
                };
                m_LeaveTypes.Insert(0, m_LeaveType);
                objLib.fnFillCombo(ref cmbLeaveType, m_LeaveTypes, "Name", "id");
                #endregion

                #region LeaveMode
                List<MasterValue> m_LeaveModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveMode).OrderBy(x => x.Name).ToList();
                MasterValue m_LeaveMode = new MasterValue
                {
                    id = 0,
                    Name = MessageKeys.MsgAll
                };
                m_LeaveModes.Insert(0, m_LeaveMode);
                objLib.fnFillCombo(ref cmbLeaveMode, m_LeaveModes, "Name", "id");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region WorkShift
                List<WorkShiftHDR> entShifts = db.WorkShiftHDRs.OrderBy(x => x.ShiftName).ToList();
                WorkShiftHDR entShift = new WorkShiftHDR();
                entShift.id = 0;
                entShift.ShiftName = MessageKeys.MsgAll;
                entShifts.Insert(0, entShift);
                objLib.fnFillCombo(ref cmbShift, entShifts, "ShiftName", "id");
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
                sFilterCriteria = rbtEmployeewise.Checked ? MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgEmployeewise : sFilterCriteria;
                sFilterCriteria = rbtDateWise.Checked ? MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgDatewise : sFilterCriteria;
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                sFilterCriteria = txtName.Text != string.Empty ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeName + " = " + txtName.Text : sFilterCriteria;
                sFilterCriteria = cmbEmployeeType.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeType + " = " + cmbEmployeeType.Text : sFilterCriteria;
                sFilterCriteria = cmbUserRole.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgUserRole + " = " + cmbUserRole.Text : sFilterCriteria;
                sFilterCriteria = cmbDepartment.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDepartment + " = " + cmbDepartment.Text : sFilterCriteria;
                sFilterCriteria = cmbDesignation.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDesignation + " = " + cmbDesignation.Text : sFilterCriteria;
                sFilterCriteria = cmbCategory.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgCategory + " = " + cmbCategory.Text : sFilterCriteria;
                sFilterCriteria = cmbAppointedAs.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgAppointedAs + " = " + cmbAppointedAs.Text : sFilterCriteria;
                sFilterCriteria = cmbSalaryFreequency.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgSalaryFreequency + " = " + cmbSalaryFreequency.Text : sFilterCriteria;
                sFilterCriteria = cmbBranch.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text : sFilterCriteria;
                sFilterCriteria = cmbLeaveType.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgLeaveType + " = " + cmbLeaveType.Text : sFilterCriteria;
                sFilterCriteria = cmbLeaveMode.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgLeaveMode + " = " + cmbLeaveMode.Text : sFilterCriteria;
                sFilterCriteria = cmbShift.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgWorkShift + " = " + cmbShift.Text : sFilterCriteria;
                sFilterCriteria = rbtCheckIn.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgAttendanceMode + " = " + MessageKeys.MsgCheckIn : sFilterCriteria;
                sFilterCriteria = rbtCheckOut.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgAttendanceMode + " = " + MessageKeys.MsgCheckOut : sFilterCriteria;
                sFilterCriteria = rbtBreakIn.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgAttendanceMode + " = " + MessageKeys.MsgBreakIn : sFilterCriteria;
                sFilterCriteria = rbtBreakOut.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgAttendanceMode + " = " + MessageKeys.MsgBreakOut : sFilterCriteria;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmAttendanceReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateOfficialDetails();
                ShowToolTip();
                rbtAllAttendanceType.Checked = true;
                txtName.Focus();
                ucrDatePicker.Initialise();
                rbtBreakIn.Visible = rbtBreakOut.Visible = false;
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
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    cmbEmployeeType.Enabled = cmbUserRole.Enabled = cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled
                       = cmbAppointedAs.Enabled = cmbSalaryFreequency.Enabled = cmbBranch.Enabled = true;
                }
                else
                {
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbUserRole.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;
                    cmbAppointedAs.SelectedIndex = 0;
                    cmbSalaryFreequency.SelectedIndex = 0;
                    
                    cmbEmployeeType.Enabled = cmbUserRole.Enabled = cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled
                        = cmbAppointedAs.Enabled = cmbSalaryFreequency.Enabled = cmbBranch.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmAttendanceReport_atValidate(object source)
        {
            return true;
        }
        private void frmAttendanceReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtEmployeewise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAttendanceReportEmployeewise.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAttendanceReport.rdlc";
                }
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAttendanceReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgAttendanceReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                sqlParameters.Add(new SqlParameter("Branch", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("LeaveType", cmbLeaveType.SelectedValue));
                sqlParameters.Add(new SqlParameter("LeaveMode", cmbLeaveMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("WorkShift", cmbShift.SelectedValue));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("BreakIn", rbtBreakIn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BreakOut", rbtBreakOut.Checked ? 1 :0));
                sqlParameters.Add(new SqlParameter("CheckIn", rbtCheckIn.Checked?1:0));
                sqlParameters.Add(new SqlParameter("CheckOut", rbtCheckOut.Checked?1:0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPRS_AttendanceReport", sqlParameters);
                ds.Tables[0].TableName = "dsAttendanceReport";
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
        private void frmAttendanceReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.PRS_AttendanceView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_PRS_EmployeeAttendanceDTL_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmAttendanceReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtEmployeewise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAttendanceReportEmployeewise.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptAttendanceReport.rdlc";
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
