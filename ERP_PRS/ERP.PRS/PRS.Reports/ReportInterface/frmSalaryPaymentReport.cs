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
    public partial class frmSalaryPaymentReport : atReportFormBase
    {
        #region Constructor
        public frmSalaryPaymentReport()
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
        private void PopulateCombos()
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

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region Salary Period
                List<SalaryPeriod> entSalaryPeriods = db.SalaryPeriods.ToList();
                SalaryPeriod entSalaryPeriod = new SalaryPeriod();
                entSalaryPeriod.id = 0;
                entSalaryPeriod.PeriodName = MessageKeys.MsgAll;
                entSalaryPeriods.Insert(0, entSalaryPeriod);
                objLib.fnFillCombo(ref cmbSalaryPeriod, entSalaryPeriods, "PeriodName", "id");
                #endregion

                #region VoucherNo
                List<SalaryPaymentHDR> salpro = db.SalaryPaymentHDRs.ToList();
                txtVoucherNo.LoadSuggest(salpro, "VoucherNo");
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
                sFilterCriteria = rbtSummarised.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgReportFormat + " = " + rbtSummarised.Text : sFilterCriteria;
                sFilterCriteria = rbtDetailed.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgReportFormat + " = " + rbtDetailed.Text : sFilterCriteria;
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
                sFilterCriteria = cmbDepartment.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDepartment + " = " + cmbDepartment.Text : sFilterCriteria;
                sFilterCriteria = cmbDesignation.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDesignation + " = " + cmbDesignation.Text : sFilterCriteria;
                sFilterCriteria = cmbCategory.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgCategory + " = " + cmbCategory.Text : sFilterCriteria;
                sFilterCriteria = cmbBranch.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text : sFilterCriteria;
                sFilterCriteria = cmbSalaryPeriod.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgSalaryPeriod + " = " + cmbSalaryPeriod.Text : sFilterCriteria;
                sFilterCriteria = txtHR.Text != string.Empty ? sFilterCriteria + "\n" + MessageKeys.MsgPayrollAdmin + " = " + txtHR.Text : sFilterCriteria;
                sFilterCriteria = txtVoucherNo.Text != string.Empty ? sFilterCriteria + "\n" + MessageKeys.MsgVoucherNo + " = " + txtVoucherNo.Text : sFilterCriteria;

                sFilterCriteria = rbtCashPay.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgPayment + " = " + rbtCashPay.Text : sFilterCriteria;
                sFilterCriteria = rbtBankPay.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + rbtBankPay.Text : sFilterCriteria;
                sFilterCriteria = rbtAllPay.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + rbtAllPay.Text : sFilterCriteria;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FormEvents
        private void frmSalaryPaymentReport_Load(object sender, EventArgs e)
        {
            PopulateCombos();
            ShowToolTip();
            rbtSummarised.Checked = true;
            txtName.Focus();
            ucrDatePicker.Initialise();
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
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    cmbEmployeeType.Enabled = cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled = true;
                }
                else
                {
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;

                    cmbEmployeeType.Enabled = cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtHR_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 0, 0, DateTime.Now, (int)ENMVEmployeeType.PayrollAdmin, 0);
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
        private void frmSalaryPaymentReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptSalaryPaymentReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalaryPaymentReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgSalaryPaymentReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("id", txtName.Text.Trim() != string.Empty ? txtName.Tag : 0));
                sqlParameters.Add(new SqlParameter("EmpType", cmbEmployeeType.SelectedValue));
                sqlParameters.Add(new SqlParameter("Dept", cmbDepartment.SelectedValue));
                sqlParameters.Add(new SqlParameter("Designation", cmbDesignation.SelectedValue));
                sqlParameters.Add(new SqlParameter("Category", cmbCategory.SelectedValue));
                sqlParameters.Add(new SqlParameter("Branch", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("SalaryPeriod", cmbSalaryPeriod.SelectedValue));
                sqlParameters.Add(new SqlParameter("HR", txtHR.Tag != null ? txtHR.Tag : 0));
                sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                if (rbtAllPay.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Mode", "0"));
                }
                else if (rbtCashPay.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Mode", "1"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("Mode", "2"));
                }
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPRS_SalaryPaymentReport", sqlParameters);
                ds.Tables[0].TableName = "dsSalaryPaymentReport";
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
        private void frmSalaryPaymentReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
        private void frmSalaryPaymentReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptSalaryPaymentReport.rdlc";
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
