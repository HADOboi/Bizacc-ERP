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
    public partial class frmDocumentList : atReportFormBase
    {
        #region Constructor
        public frmDocumentList()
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

                #region HR
                List<Employee> entHRs = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.HR).ToList();
                Employee entHR = new Employee();
                entHR.id = 0;
                entHR.Name = MessageKeys.MsgAll;
                entHRs.Insert(0, entHR);
                objLib.fnFillCombo(ref cmbHR, entHRs, "Name", "id");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region DocumentName
                List<EmployeeDocumentDTL> entDoc = db.EmployeeDocumentDTLs.Where(x => x.DocumentName != null).ToList();
                txtDocumentName.LoadSuggest(entDoc, "DocumentName");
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
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtAsOn.Value.ToShortDateString();
                sFilterCriteria = sFilterCriteria + "\n" +MessageKeys.MsgWithin + " = " + txtWithIn.Text + " "  +MessageKeys.MsgDays;
                sFilterCriteria = rbtPassport.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgDocumentType + " = " + rbtPassport.Text : sFilterCriteria;
                sFilterCriteria = rbtVisa.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgDocumentType + " = " + rbtVisa.Text : sFilterCriteria;
                sFilterCriteria = rbtOtherDocuments.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgDocumentType + " = " + rbtOtherDocuments.Text : sFilterCriteria;
                sFilterCriteria = txtName.Text != string.Empty ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeName + " = " + txtName.Text : sFilterCriteria;
                sFilterCriteria = cmbEmployeeType.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgEmployeeType + " = " + cmbEmployeeType.Text : sFilterCriteria;
                sFilterCriteria = cmbDepartment.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgDepartment + " = " + cmbDepartment.Text : sFilterCriteria;
                sFilterCriteria = cmbDesignation.Text != MessageKeys.MsgAll ?sFilterCriteria + "\n" + MessageKeys.MsgDesignation + " = " + cmbDesignation.Text : sFilterCriteria;
                sFilterCriteria = cmbCategory.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgCategory + " = " + cmbCategory.Text : sFilterCriteria;
                sFilterCriteria = cmbBranch.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text : sFilterCriteria;
                sFilterCriteria = cmbHR.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgReportTo + " = " + cmbHR.Text : sFilterCriteria;
                sFilterCriteria = txtDocumentName.Text != string.Empty ? sFilterCriteria + "\n" + MessageKeys.MsgDocumentName + " = " + txtDocumentName.Text : sFilterCriteria;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmDocumentList_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateOfficialDetails();
                ShowToolTip();
                rbtAll.Checked = true;
                txtName.Focus();
                dtAsOn.Value = DateTime.Now.ToEnd();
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
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    cmbEmployeeType.Enabled =  cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled
                        = cmbBranch.Enabled = cmbHR.Enabled = true;
                }
                else
                {
                    cmbEmployeeType.SelectedIndex = 0;
                    cmbDepartment.SelectedIndex = 0;
                    cmbDesignation.SelectedIndex = 0;
                    cmbCategory.SelectedIndex = 0;
                    cmbHR.SelectedIndex = 0;

                    cmbEmployeeType.Enabled =  cmbDepartment.Enabled = cmbDesignation.Enabled = cmbCategory.Enabled
                        = cmbBranch.Enabled = cmbHR.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            txtDocumentName.Enabled = true;
        }
        private void rbtPassport_CheckedChanged(object sender, EventArgs e)
        {
            txtDocumentName.Text = "";
            txtDocumentName.Enabled = false;
        }
        private void rbtVisa_CheckedChanged(object sender, EventArgs e)
        {
            txtDocumentName.Text = "";
            txtDocumentName.Enabled = false;
        }
        private void rbtOtherDocuments_CheckedChanged(object sender, EventArgs e)
        {
            txtDocumentName.Enabled = true;
        }
        #endregion

        #region Framework Events
        private void frmDocumentList_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptDocumentList.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = dtAsOn.Value + " " + MessageKeys.MsgAsOn + " " + MessageKeys.MsgSalaryComponentSettingsReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = "Document List" + " " + MessageKeys.MsgAsOn + " " + dtAsOn.Value;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Ason", dtAsOn.Value));
                sqlParameters.Add(new SqlParameter("ExpiryWithIn", txtWithIn.Text));
                sqlParameters.Add(new SqlParameter("Passport", rbtPassport.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Visa", rbtVisa.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Document", rbtOtherDocuments.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("AllDoc",rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("EmployeeID", txtName.Text.Trim() != string.Empty ? txtName.Tag : 0));
                sqlParameters.Add(new SqlParameter("EmployeeType", cmbEmployeeType.SelectedValue));
                sqlParameters.Add(new SqlParameter("Department", cmbDepartment.SelectedValue));
                sqlParameters.Add(new SqlParameter("Designation", cmbDesignation.SelectedValue));
                sqlParameters.Add(new SqlParameter("Category", cmbCategory.SelectedValue));
                sqlParameters.Add(new SqlParameter("HR", cmbHR.SelectedValue));
                sqlParameters.Add(new SqlParameter("DocumentName", txtDocumentName.Text));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDocumentList", sqlParameters);
                ds.Tables[0].TableName = "dsDocumentList";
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
        private void frmDocumentList_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.PRS_EmployeeView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ADM_Employee_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmDocumentList_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\PRS.Reports\\rptDocumentList.rdlc";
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
