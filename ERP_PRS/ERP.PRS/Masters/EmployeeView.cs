using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using System.Drawing;
using atACC.Payroll.SubForms;

namespace atACC.Payroll
{
    public partial class EmployeeView : SearchFormBase2
    {
        #region Constructors
        public EmployeeView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_EmployeeSalaryView);
        }
        public EmployeeView(bool _blnFromOtherForm)
        {
            blnFromOtherForm = _blnFromOtherForm;
            InitializeComponent();
        }
        #endregion

        #region Private Varibales
        private Employee m_Employee;
        private List<Employee> m_Employees;
        private EmployeeDTL m_EmployeeDTL;
        private EmployeeOfficialVRL m_EmployeeOfficialVRL;
        private List<EmployeeEducationDTL> entEmployeeEducationDtl;
        private List<EmployeeEducationDTL> entEmployeeEducationDtlOld;
        private List<EmployeeExperienceDTL> entEmployeeExperienceDtl;
        private List<EmployeeExperienceDTL> entEmployeeExperienceDtlOld;
        private List<EmployeeDocumentDTL> entEmployeeDocumentDtl;
        private List<EmployeeDocumentDTL> entEmployeeDocumentDtlOld;
        private EmployeeDocumentDTL employeeDocumentDTL;
        UserRole m_UserRole;
        AccountLedger Ledger;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        bool blnFromOtherForm = false;
        bool VRLNewRecord = false;
        bool Rejoining = false;
        #endregion

        #region Public Properties
        public int CurrentEmployeeType;// For Loading From Other UI
        public int CurrentUserRole;
        public Employee CurrentEmployee { get; set; }
        #endregion

        #region Populate Events
        public void PopulatEmployees()
        {
            try
            {
                m_Employees = db.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                List<UserRole> m_UserRoles = db.UserRoles.OrderBy(x => x.RoleName).ToList();
                m_UserRole = new UserRole
                {
                    id = 0,
                    RoleName = MessageKeys.MsgNone
                };
                m_UserRoles.Insert(0, m_UserRole);
                objLib.fnFillCombo(ref cmbUserRole, m_UserRoles, "RoleName", "id");

                cmbEmployeeType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.EmployeeType).OrderBy(x => x.Name).ToList();
                cmbEmployeeType.DisplayMember = "Description";
                cmbEmployeeType.ValueMember = "id";
                cmbEmployeeType.SelectedIndex = -1;

                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";

                List<Branch>  entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");

                cmbGender.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.Gender).OrderBy(x => x.Name).ToList();
                cmbGender.DisplayMember = "Description";
                cmbGender.ValueMember = "id";
                cmbGender.SelectedIndex = -1;

                cmbBloodGroup.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BloodGroup).OrderBy(x => x.Name).ToList();
                cmbBloodGroup.DisplayMember = "Description";
                cmbBloodGroup.ValueMember = "id";
                cmbBloodGroup.SelectedIndex = -1;

                cmbMaritalStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MaritalStatus).OrderBy(x => x.Name).ToList();
                cmbMaritalStatus.DisplayMember = "Description";
                cmbMaritalStatus.ValueMember = "id";
                cmbMaritalStatus.SelectedIndex = -1;

                List<Designation> _designations = db.Designations.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbDesignation, _designations, "Name", "id");
                cmbDesignation.SelectedIndex = -1;

                List<Department> _Departments = db.Departments.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbDepartment, _Departments, "Name", "id");
                cmbDepartment.SelectedIndex = -1;

                List<Category> _Categorys = db.Categorys.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbCategory, _Categorys, "Name", "id");
                cmbCategory.SelectedIndex = -1;
                
                List<MasterValue> _AppointedAsList = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.Appointedas).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAppointedAs, _AppointedAsList, "Description", "id");
                cmbAppointedAs.SelectedIndex = -1;

                cmbSalaryFrequency.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SalaryFrequency).OrderBy(x => x.Name).ToList();
                cmbSalaryFrequency.DisplayMember = "Description";
                cmbSalaryFrequency.ValueMember = "id";
                cmbSalaryFrequency.SelectedIndex = -1;

                cmbWorkShift.DataSource = db.WorkShiftHDRs.OrderBy(x => x.ShiftName).ToList();
                cmbWorkShift.DisplayMember = "ShiftName";
                cmbWorkShift.ValueMember = "id";
                cmbWorkShift.SelectedIndex = -1;

                cmbEducationLevel.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.EducationLevel).OrderBy(x => x.Name).ToList();
                cmbEducationLevel.DisplayMember = "Description";
                cmbEducationLevel.ValueMember = "id";
                cmbEducationLevel.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void PopulateReportsTo()
        {
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                List<Employee> _employees = (from emp in db.Employees
                                             where (emp.id != m_Employee.id) && (emp.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.HR)
                                             select emp).ToList();
                Employee _employee = new Employee();
                _employee.id = 0;
                _employee.Name = MessageKeys.MsgNone;
                _employees.Insert(0, _employee);
                objLib.fnFillCombo(ref cmbReportsTo, _employees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Employee, 0, 0, txtCode.Text);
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
                tooltip.SetToolTip(txtAccount, MessageKeys.MsgAccount);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbEmployeeType, MessageKeys.MsgChooseEmployeeType);
                tooltip.SetToolTip(cmbUserRole, MessageKeys.MsgChooseUserRole);
                tooltip.SetToolTip(cmbBranch, MessageKeys.MsgChooseBranch);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtinactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtAddress1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAddress2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAddress3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(cmbGender, MessageKeys.MsgChooseGender);
                tooltip.SetToolTip(dtDOB, MessageKeys.MsgChooseDateOfBirth);
                tooltip.SetToolTip(txtReligion, MessageKeys.MsgEnterReligion);
                tooltip.SetToolTip(cmbBloodGroup, MessageKeys.MsgChooseBloodGroup);
                tooltip.SetToolTip(cmbMaritalStatus, MessageKeys.MsgChooseMaritalStatus);
                tooltip.SetToolTip(txtFatherName, MessageKeys.MsgEnterFatherName);
                tooltip.SetToolTip(txtSpouseName, MessageKeys.MsgEnterSpouseName);

                tooltip.SetToolTip(cmbDesignation, MessageKeys.MsgChooseDesignation);
                tooltip.SetToolTip(cmbDepartment, MessageKeys.MsgChooseDepartment);
                tooltip.SetToolTip(cmbCategory, MessageKeys.MsgChooseCategory);
                tooltip.SetToolTip(cmbAppointedAs, MessageKeys.MsgChooseAppointedAs);
                tooltip.SetToolTip(cmbSalaryFrequency, MessageKeys.MsgChooseSalaryFrequency);
                tooltip.SetToolTip(cmbWorkShift, MessageKeys.MsgChooseWorkShift);
                tooltip.SetToolTip(txtWorkLocation, MessageKeys.MsgEnterWorkLocation);
                tooltip.SetToolTip(txtBadgeNumber, MessageKeys.MsgEnterBadgeNumber);
                tooltip.SetToolTip(txtCardNumber, MessageKeys.MsgEnterCardNumber);
                tooltip.SetToolTip(dtJoiningDate, MessageKeys.MsgChooseJoiningDate);
                tooltip.SetToolTip(dtDateofConfirmation, MessageKeys.MsgChooseDateOfConfirmation);
                tooltip.SetToolTip(dtProbationEndDate, MessageKeys.MsgChooseProbationEndDate);
                tooltip.SetToolTip(cmbReportsTo, MessageKeys.MsgChooseReportTo);
                tooltip.SetToolTip(txtOfficialEmail, MessageKeys.MsgEnterOfficialEmail);
                tooltip.SetToolTip(txtOfficialPhone, MessageKeys.MsgEnterOfficialPhone);
                tooltip.SetToolTip(txtPhoneExtension, MessageKeys.MsgEnterPhoneExtension);
                tooltip.SetToolTip(txtSeatNo, MessageKeys.MsgEnterSeatNumber);
                tooltip.SetToolTip(cmbEducationLevel, MessageKeys.MsgChooseEducationLevel);

                tooltip.SetToolTip(txtEMAddress1, MessageKeys.MsgEnterEmergencyAddress1);
                tooltip.SetToolTip(txtEMAddress2, MessageKeys.MsgEnterEmergencyAddress2);
                tooltip.SetToolTip(txtEMCity, MessageKeys.MsgEnterEmergencyCity);
                tooltip.SetToolTip(txtEMState, MessageKeys.MsgEnterEmergencyState);
                tooltip.SetToolTip(txtEMPostalCode, MessageKeys.MsgEnterEmergencyPostalCode);
                tooltip.SetToolTip(txtEMTelephone, MessageKeys.MsgEnterEmergencyTelephone);
                tooltip.SetToolTip(txtEMMobile, MessageKeys.MsgEnterEmergencyMobile);

                tooltip.SetToolTip(txtPassportNo, MessageKeys.MsgEnterPassportNumber);
                tooltip.SetToolTip(txtVisaNo, MessageKeys.MsgEnterVisaNumber);
                tooltip.SetToolTip(afPassport, MessageKeys.MsgScanOrAttachPassportDocument);
                tooltip.SetToolTip(afVisaAttachament, MessageKeys.MsgScanOrAttachVisaDocument);

                tooltip.SetToolTip(txtBankName, MessageKeys.MsgEnterBankName);
                tooltip.SetToolTip(txtBankAccountNo, MessageKeys.MsgEnterAccountNumber);
                tooltip.SetToolTip(txtBranchName, MessageKeys.MsgEnterBranchName);
                tooltip.SetToolTip(txtIFSCCode, MessageKeys.MsgEnterSWIFTCode);

                tooltip.SetToolTip(txtUANNo, MessageKeys.MsgEnterPFUANNumber);
                tooltip.SetToolTip(txtPFNo, MessageKeys.MsgEnterPFNumber);
                tooltip.SetToolTip(dtPFJoiningDate, MessageKeys.MsgChoosePFJoiningDate);
                tooltip.SetToolTip(dtPFLeavingDate, MessageKeys.MsgChoosePFLeavingDate);
                tooltip.SetToolTip(txtReasonForPFLeave, MessageKeys.MsgEnterReasonForPFLeave);

                tooltip.SetToolTip(txtESINo, MessageKeys.MsgEnterESINumber);
                tooltip.SetToolTip(dtEsiJoiningDate, MessageKeys.MsgChooseESIJoiningDate);
                tooltip.SetToolTip(dtESILeavingDate, MessageKeys.MsgChooseESILeavingDate);
                tooltip.SetToolTip(txtReasonForLeavingESI,MessageKeys.MsgEnterReasonForLeavingESI);

                tooltip.SetToolTip(gvEmpEducation, MessageKeys.MsgEnterEmployeeEducationDetails);
                tooltip.SetToolTip(gvEmpExperience, MessageKeys.MsgEnterEmployeeExperienceDetails);

                tooltip.SetToolTip(txtDocumentName, MessageKeys.MsgEnterDocumentName);
                tooltip.SetToolTip(txtDocumentNo, MessageKeys.MsgEnterDocumentNumber);
                tooltip.SetToolTip(txtDocDescription, MessageKeys.MsgEnterDocumentDescription);
                tooltip.SetToolTip(dtDocIssueDate, MessageKeys.MsgChooseDocumentIssueDate);
                tooltip.SetToolTip(dtDocExpiryDate, MessageKeys.MsgChooseDocumentExpiryDate);
                tooltip.SetToolTip(txtDocRemarks, MessageKeys.MsgEnterDocumentRemarks);
                tooltip.SetToolTip(afDocAttach, MessageKeys.MsgChooseDocumentAttach);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                string m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                ColEdMarkPercentage.DefaultCellStyle.Format = m_NumberFormat;
                txtRejoiningEmployee.Enabled = false;
                if (GlobalFunctions.CompanyCurrencyID == 62817) //For India Only
                {
                    btnPFandESIDetails.Visible = true;
                }
                else { btnPFandESIDetails.Visible = false; }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnBindGrid()
        {
            try
            {
                gvEmpEducation.AutoGenerateColumns = false;
                gvEmpEducation.DataSource = null;
                bindEducation.DataSource = null;
                bindEducation.DataSource = entEmployeeEducationDtl;
                gvEmpEducation.DataSource = bindEducation;

                gvEmpExperience.AutoGenerateColumns = false;
                gvEmpExperience.DataSource = null;
                bindingExperience.DataSource = null;
                bindingExperience.DataSource = entEmployeeExperienceDtl;
                gvEmpExperience.DataSource = bindingExperience;
                FnBindDocGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnBindDocGrid()
        {
            try
            {
                gvEmpDocuments.AutoGenerateColumns = false;
                gvEmpDocuments.DataSource = null;
                bindDocuments.DataSource = null;
                bindDocuments.DataSource = entEmployeeDocumentDtl;
                gvEmpDocuments.DataSource = bindDocuments;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            try
            {
                GetSeqNo();
                m_Employee = new Employee();
                m_Employees = new List<Employee>();
                objLib = new CommonLibClasses();
                Ledger = new AccountLedger();

                m_EmployeeDTL = new EmployeeDTL();
                m_EmployeeOfficialVRL = new EmployeeOfficialVRL();
                entEmployeeEducationDtl = new List<EmployeeEducationDTL>();
                entEmployeeEducationDtlOld = new List<EmployeeEducationDTL>();
                entEmployeeExperienceDtl = new List<EmployeeExperienceDTL>();
                entEmployeeExperienceDtlOld = new List<EmployeeExperienceDTL>();
                entEmployeeDocumentDtl = new List<EmployeeDocumentDTL>();
                entEmployeeDocumentDtlOld = new List<EmployeeDocumentDTL>();
                txtName.Focus();
                rbtActive.Checked = true;
                FnBindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonContactDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabContactDetails;
                btnContactDetails.BackColor = Color.White;
                btnContactDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnContactDetails.Top;
                btnOfficialDetails.BackColor = btnEmergencyContact.BackColor = btnStatutoryDetails.BackColor =
                    btnBankDetails.BackColor = btnPFandESIDetails.BackColor = btnEducationDetails.BackColor =
                    btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor = btnStatutoryDetails.ForeColor =
                   btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonOfficialDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabOfficialDetails;
                btnOfficialDetails.BackColor = Color.White;
                btnOfficialDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnOfficialDetails.Top;
                btnContactDetails.BackColor = btnEmergencyContact.BackColor = btnStatutoryDetails.BackColor =
                        btnBankDetails.BackColor = btnPFandESIDetails.BackColor = btnEducationDetails.BackColor =
                        btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnEmergencyContact.ForeColor = btnStatutoryDetails.ForeColor =
                   btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonEmergencyDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabEmergencyContact;
                btnEmergencyContact.BackColor = Color.White;
                btnEmergencyContact.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnEmergencyContact.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnStatutoryDetails.BackColor =
                            btnBankDetails.BackColor = btnPFandESIDetails.BackColor = btnEducationDetails.BackColor =
                            btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnStatutoryDetails.ForeColor =
                   btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonStatutoryDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabStatutoryDetails;
                btnStatutoryDetails.BackColor = Color.White;
                btnStatutoryDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnStatutoryDetails.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnBankDetails.BackColor = btnPFandESIDetails.BackColor = btnEducationDetails.BackColor =
                            btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                   btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonBankDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabBankDetails;
                btnBankDetails.BackColor = Color.White;
                btnBankDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnBankDetails.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnStatutoryDetails.BackColor = btnPFandESIDetails.BackColor = btnEducationDetails.BackColor =
                            btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                   btnStatutoryDetails.ForeColor = btnPFandESIDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonPFAndESIDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabPFAndESIDetails;
                btnPFandESIDetails.BackColor = Color.White;
                btnPFandESIDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnPFandESIDetails.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnStatutoryDetails.BackColor = btnBankDetails.BackColor = btnEducationDetails.BackColor =
                            btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                   btnStatutoryDetails.ForeColor = btnBankDetails.ForeColor = btnEducationDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonEducationalDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabEducationDetails;
                btnEducationDetails.BackColor = Color.White;
                btnEducationDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnEducationDetails.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnStatutoryDetails.BackColor = btnBankDetails.BackColor = btnPFandESIDetails.BackColor =
                            btnExperienceDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                   btnStatutoryDetails.ForeColor = btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor =
                   btnExperienceDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonExperienceDetails()
        {
            try
            {
                tbcEmployee.SelectedTab = tabExperienceDetails;
                btnExperienceDetails.BackColor = Color.White;
                btnExperienceDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnExperienceDetails.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnStatutoryDetails.BackColor = btnBankDetails.BackColor = btnPFandESIDetails.BackColor =
                            btnEducationDetails.BackColor = btnDocuments.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                            btnStatutoryDetails.ForeColor = btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor =
                            btnEducationDetails.ForeColor = btnDocuments.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonDocument()
        {
            try
            {
                tbcEmployee.SelectedTab = tabDocuments;
                btnDocuments.BackColor = Color.White;
                btnDocuments.ForeColor = Color.FromArgb(61, 77, 125);
                btnSelected.Top = pnlOptionButton.Location.Y + btnDocuments.Top;
                btnContactDetails.BackColor = btnOfficialDetails.BackColor = btnEmergencyContact.BackColor =
                            btnStatutoryDetails.BackColor = btnBankDetails.BackColor = btnPFandESIDetails.BackColor =
                            btnEducationDetails.BackColor = btnExperienceDetails.BackColor = Color.Transparent;
                btnContactDetails.ForeColor = btnOfficialDetails.ForeColor = btnEmergencyContact.ForeColor =
                            btnStatutoryDetails.ForeColor = btnBankDetails.ForeColor = btnPFandESIDetails.ForeColor =
                            btnEducationDetails.ForeColor = btnExperienceDetails.ForeColor = Color.White;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void TxtEmpCode_Validated(object sender, EventArgs e)
        {
            try
            {
                m_Employee = db.Employees.Where(x => x.Code == txtCode.Text.Trim()).SingleOrDefault();
                if (m_Employee != null && txtCode.IsTextChanged())
                {
                    ReLoadData(m_Employee.id);
                    onPopulate();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAccount.Text = txtName.Text;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        private void chkRejoining_CheckedChanged(object sender, EventArgs e)
        {
            if (chkRejoining.Checked)
            {
                txtRejoiningEmployee.Enabled = true;
                txtRejoiningEmployee.Focus();
            }
            else
            {
                txtRejoiningEmployee.Enabled = false;
                txtRejoiningEmployee.Text = "";
            }
        }
        private void txtRejoiningEmployee_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 2, DateTime.Now, 0, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                txtRejoiningEmployee.Text = "";
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtRejoiningEmployee.Text = frm.SelectedEmployeeName;
                    txtRejoiningEmployee.Tag = frm.SelectedEmployeeID;
                    txtRejoiningEmployee.SelectAll();
                    e.Handled = true;

                    if (txtRejoiningEmployee.Tag != null && txtRejoiningEmployee.Tag.ToInt32() != 0)
                    {
                        Rejoining = true;
                        ReLoadData(txtRejoiningEmployee.Tag.ToInt32());
                    }
                }
                else
                {
                    txtRejoiningEmployee.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BtnDocAdd_Click(object sender, EventArgs e)
        {
            if (entEmployeeDocumentDtl == null)
            {
                entEmployeeDocumentDtl = new List<EmployeeDocumentDTL>();
            }
            if (txtDocumentNo.Text.Trim() == string.Empty) { errProvider.SetError(txtDocumentNo, MessageKeys.MsgDocumentNumberMustBeEntered); txtDocumentNo.Focus(); return; }
            if (txtDocumentName.Text.Trim() == string.Empty) { errProvider.SetError(txtDocumentName, MessageKeys.MsgDocumentNameMustBeEntered); txtDocumentName.Focus(); return; }
            if (dtDocIssueDate.Text.Trim() == string.Empty) { errProvider.SetError(dtDocIssueDate, MessageKeys.MsgDocumentIssueDateMustBeEntered); dtDocIssueDate.Focus(); return; }
            if (dtDocExpiryDate.Text.Trim() == string.Empty) { errProvider.SetError(dtDocExpiryDate, MessageKeys.MsgDocumentExpiryDateMustBeEntered); dtDocExpiryDate.Focus(); return; }

            bool blnNewDoc = false;
            if (employeeDocumentDTL == null)
            {
                employeeDocumentDTL = new EmployeeDocumentDTL();
                blnNewDoc = true;
            }
            employeeDocumentDTL.DocumentNo = txtDocumentNo.Text;
            employeeDocumentDTL.DocumentName = txtDocumentName.Text;
            employeeDocumentDTL.Description = txtDocDescription.Text;
            employeeDocumentDTL.IssueDate = dtDocIssueDate.Value.ToBegin();
            employeeDocumentDTL.ExpiryDate = dtDocExpiryDate.Value.ToBegin();
            employeeDocumentDTL.Remarks = txtDocRemarks.Text;
            employeeDocumentDTL.Attachment = afDocAttach.ImageData;
            if (blnNewDoc)
            {
                entEmployeeDocumentDtl.Add(employeeDocumentDTL);
            }
            FnBindDocGrid();
            FnClearDocuments();
        }
        private void BtnEmpDocClear_Click(object sender, EventArgs e)
        {
            FnClearDocuments();
        }
        private void FnClearDocuments()
        {
            try
            {
                txtDocumentNo.Text = string.Empty;
                txtDocumentName.Text = string.Empty;
                txtDocDescription.Text = string.Empty;
                dtDocIssueDate.Value = DateTime.Now; dtDocIssueDate.SetShortFormat();
                dtDocExpiryDate.Value = DateTime.Now; dtDocExpiryDate.SetShortFormat();
                txtDocRemarks.Text = string.Empty;
                afDocAttach.ImageData = null;
                employeeDocumentDTL = null;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnContactDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonContactDetails();
                txtAddress1.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnOfficialDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonOfficialDetails();
                cmbDepartment.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnEmergencyContact_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonEmergencyDetails();
                txtEMAddress1.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnStatutoryDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonStatutoryDetails();
                txtPassportNo.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnBankDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonBankDetails();
                txtBankName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnPFandESIDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonPFAndESIDetails();
                txtUANNo.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnEducationDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonEducationalDetails();
                txtUANNo.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnExperienceDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonExperienceDetails();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnDocuments_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonDocument();
                txtDocumentName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    txtAddress1.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtinactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    txtAddress1.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtAddress1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    if (rbtActive.Checked)
                    {
                        rbtActive.Focus();
                        e.Handled = true;
                    }
                    else
                    { 
                        rbtinactive.Focus();
                        e.Handled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSpouseName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonOfficialDetails();
                    cmbDepartment.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbDepartment_KeyDown(object sender, KeyEventArgs e)
        {
           try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonContactDetails();
                    txtSpouseName.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbEducationLevel_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonEmergencyDetails();
                    txtEMAddress1.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtEMAddress1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonOfficialDetails();
                    cmbEducationLevel.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtEMTelephone_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonStatutoryDetails();
                    txtPassportNo.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPassportNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == true && e.KeyCode == Keys.Enter)
            {
                SelectButtonEmergencyDetails();
                txtEMTelephone.Focus();
                e.Handled = true;
            }
        }
        private void txtVisaRemarks_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonBankDetails();
                    txtBankName.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtBankName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonStatutoryDetails();
                    txtVisaRemarks.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtIFSCCode_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    if (btnPFandESIDetails.Visible)
                    {
                        SelectButtonPFAndESIDetails();
                        txtUANNo.Focus();
                        e.Handled = true;
                    }
                    else
                    {
                        SelectButtonEducationalDetails();
                        e.Handled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtUANNo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonBankDetails();
                    txtIFSCCode.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtReasonForLeavingESI_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonEducationalDetails();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtDocumentName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    SelectButtonExperienceDetails();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void gvEmpDocuments_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (gvEmpDocuments.SelectedRows.Count > 0)
            {
                employeeDocumentDTL = (EmployeeDocumentDTL)gvEmpDocuments.SelectedRows[0].DataBoundItem;
                if (employeeDocumentDTL != null)
                {
                    txtDocumentName.Text = employeeDocumentDTL.DocumentName;
                    txtDocumentNo.Text = employeeDocumentDTL.DocumentNo;
                    txtDocDescription.Text = employeeDocumentDTL.Description;
                    dtDocIssueDate.Value = employeeDocumentDTL.IssueDate.Value;
                    dtDocExpiryDate.Value = employeeDocumentDTL.ExpiryDate.Value;
                    txtDocRemarks.Text = employeeDocumentDTL.Remarks;
                    afDocAttach.ImageData = employeeDocumentDTL.Attachment;
                }
            }
        }
        #endregion

        #region Framework events
        private void EmployeeView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                LoadSettings();
                txtRejoiningEmployee.Tag = 0;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void EmployeeView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                ShowToolTip();
                PopulatEmployees();
                PopulateCombos();
                PopulateReportsTo();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                SelectButtonContactDetails();
                VRLNewRecord = false;
                if (CurrentEmployeeType != 0)
                {
                    cmbEmployeeType.SelectedValue = CurrentEmployeeType;
                    cmbEmployeeType.Enabled = false;
                }
                if (CurrentUserRole != 0)
                {
                    cmbUserRole.SelectedValue = CurrentUserRole;
                    cmbUserRole.Enabled = false;
                }
                dtPassportIssueDate.Value = dtPassportExpiryDate.Value = DateTime.Now.ToBegin();
                dtVisaIssueDate.Value = dtVisaExpiryDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void EmployeeView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                PopulatEmployees();
                PopulateCombos();
                PopulateReportsTo();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                SelectButtonContactDetails();
                VRLNewRecord = false;
                afPassport.ImageData = null;
                afVisaAttachament.ImageData = null;
                afDocAttach.ImageData = null;
                LoadSettings();
                dtPassportIssueDate.Value = dtPassportExpiryDate.Value = DateTime.Now.ToBegin();
                dtVisaIssueDate.Value = dtVisaExpiryDate.Value = DateTime.Now.ToEnd();
                Rejoining = false;
                txtRejoiningEmployee.Tag = 0;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool EmployeeView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered);
                    tbcEmployee.SelectedIndex = 0;
                    txtCode.Focus();
                    return false;
                }
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    tbcEmployee.SelectedIndex = 0;
                    txtName.Focus();
                    return false;
                }
                if (txtName.Text == txtRejoiningEmployee.Text)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameCanotBeDuplicate);
                    txtName.Focus();
                    return false;
                }
                if (cmbEmployeeType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbEmployeeType, MessageKeys.MsgSelectEmployeeType);
                    tbcEmployee.SelectedIndex = 0;
                    cmbEmployeeType.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode);
                    tbcEmployee.SelectedIndex = 0;
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    tbcEmployee.SelectedIndex = 0;
                    txtMobile.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    tbcEmployee.SelectedIndex = 0;
                    txtEmail.Focus();
                    return false;
                }
                if (cmbBranch.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbBranch, MessageKeys.MsgBranchMustBeSelected);
                    tbcEmployee.SelectedIndex = 0;
                    cmbBranch.Focus();
                    return false;
                }
                if (cmbDepartment.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDepartment, MessageKeys.MsgDepartmentMustBeChosen);
                    tbcEmployee.SelectedIndex = 1;
                    cmbDepartment.Focus();
                    return false;
                }
                if (cmbDesignation.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDesignation, MessageKeys.MsgDesignationMustBeChosen);
                    tbcEmployee.SelectedIndex = 1;
                    cmbDesignation.Focus();
                    return false;
                }
                if (cmbCategory.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbCategory, MessageKeys.MsgCategoryMustBeChosen);
                    tbcEmployee.SelectedIndex = 1;
                    cmbCategory.Focus();
                    return false;
                }
                if (cmbAppointedAs.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAppointedAs, MessageKeys.MsgAppointedAsMustBeChosen);
                    tbcEmployee.SelectedIndex = 1;
                    cmbAppointedAs.Focus();
                    return false;
                }
                if (cmbSalaryFrequency.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbSalaryFrequency, MessageKeys.MsgSalaryFrequencyMustBeChosen);
                    tbcEmployee.SelectedIndex = 1;
                    cmbSalaryFrequency.Focus();
                    return false;
                }
                if( !NewRecord)
                {
                    int _ReportTo = cmbReportsTo.SelectedValue.ToInt32();
                    if (m_Employee.id != null && m_Employee.id == _ReportTo)
                    {
                        errProvider.SetError(cmbReportsTo, MessageKeys.MsgDuplicateValuesNotAllowed);
                        cmbReportsTo.Focus();
                        return false;
                    }
                    if (m_Employee.id != null && m_Employee.id == txtRejoiningEmployee.Tag.ToInt32())
                    {
                        errProvider.SetError(cmbReportsTo, MessageKeys.MsgDuplicateValuesNotAllowed);
                        txtRejoiningEmployee.Focus();
                        return false;
                    }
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
        private bool EmployeeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = db.Companies.Select(X => X.FK_Currency).Single().Value;
                    Ledger = objHelper.CreateAccount(ref db, 43, txtCode.Text, txtAccount.Text, 41, CurrencyID, rbtActive.Checked ? 1 : 0);
                }
                if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = db.Companies.Select(X => X.FK_Currency).Single().Value;
                    objHelper.UpdateAccount(ref db, 43, txtAccount.Text, 41, CurrencyID, rbtActive.Checked ? 1 : 0, Ledger);
                }

                #region EMP Basic Details
                if (m_Employee == null)
                {
                    m_Employee = new Employee();
                }
                m_Employee.ContextID = iContextID;
                m_Employee.LocationID = GlobalFunctions.LoginLocationID;
                m_Employee.LoginUserID = GlobalFunctions.LoginUserID;
                m_Employee.Code = txtCode.Text;
                m_Employee.Name = txtName.Text;
                m_Employee.Description = txtDescription.Text;
                m_Employee.Status = rbtActive.Checked ? 1 : 0;
                if (cmbEmployeeType.SelectedValue != null)
                {
                    m_Employee.FK_MVEmployeeTypeID = cmbEmployeeType.SelectedValue.ToString2().ToInt32();
                }
                m_Employee.FK_Account = Ledger.id;
                if (cmbUserRole.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_Employee.FK_UserRoleID = cmbUserRole.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_Employee.FK_UserRoleID = null;
                }
                if (cmbBranch.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_Employee.FK_BranchID = cmbBranch.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_Employee.FK_BranchID = null;
                }
                if (txtRejoiningEmployee.Tag != null && txtRejoiningEmployee.Tag.ToInt32() != 0 && txtRejoiningEmployee.Text != string.Empty)
                {
                    m_Employee.PreviousEmployeeID = txtRejoiningEmployee.Tag.ToInt32();
                }
                else 
                {
                    m_Employee.PreviousEmployeeID = null;
                }
                #endregion

                #region Contact Details
                m_EmployeeDTL.ContextID = iContextID;
                m_EmployeeDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_EmployeeDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_EmployeeDTL.FK_EmployeeID = m_Employee.id;
                m_EmployeeDTL.Address1 = txtAddress1.Text;
                m_EmployeeDTL.Address2 = txtAddress2.Text;
                m_EmployeeDTL.Address3 = txtAddress3.Text;
                m_EmployeeDTL.City = txtCity.Text;
                m_EmployeeDTL.PostalCode = txtPostalCode.Text;
                m_EmployeeDTL.Telephone = txtTelephone.Text;
                m_EmployeeDTL.Mobile = txtMobile.Text;
                m_EmployeeDTL.Email = txtEmail.Text;
                m_EmployeeDTL.State = txtState.Text;
                if (CmbCountry.SelectedValue != null)
                {
                    m_EmployeeDTL.FK_CountryID = CmbCountry.SelectedValue.ToString2().ToInt32();
                }

                m_EmployeeDTL.EmployeeImage = ifEmpPhoto.ImageData;
                if (cmbGender.SelectedValue != null)
                {
                    m_EmployeeDTL.FK_Gender = cmbGender.SelectedValue.ToString2().ToInt32();
                }
                m_EmployeeDTL.DateofBirth = dtDOB.Value.ToBegin();
                m_EmployeeDTL.Religion = txtReligion.Text;
                if (cmbBloodGroup.SelectedValue != null)
                {
                    m_EmployeeDTL.FK_BloodGroup = cmbBloodGroup.SelectedValue.ToString2().ToInt32();
                }
                if (cmbMaritalStatus.SelectedValue != null)
                {
                    m_EmployeeDTL.FK_MaritalStatus = cmbMaritalStatus.SelectedValue.ToString2().ToInt32();
                }
                m_EmployeeDTL.FatherName = txtFatherName.Text;
                m_EmployeeDTL.SpouseName = txtSpouseName.Text;
                #endregion

                #region Official Details
                if (m_EmployeeOfficialVRL == null || NewRecord)
                {
                    m_EmployeeOfficialVRL = new EmployeeOfficialVRL();
                    VRLNewRecord = true;
                }
                m_EmployeeOfficialVRL.ContextID = iContextID;
                m_EmployeeOfficialVRL.LocationID = GlobalFunctions.LoginLocationID;
                m_EmployeeOfficialVRL.LoginUserID = GlobalFunctions.LoginUserID;
                m_EmployeeOfficialVRL.FK_EmployeeID = m_Employee.id;
                if (cmbDepartment.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_Department = cmbDepartment.SelectedValue.ToString2().ToInt32();
                }
                if (cmbDesignation.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_Designation = cmbDesignation.SelectedValue.ToString2().ToInt32();
                }
                if (cmbCategory.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_Category = cmbCategory.SelectedValue.ToString2().ToInt32();
                }
                if (cmbAppointedAs.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_AppointedAs = cmbAppointedAs.SelectedValue.ToString2().ToInt32();
                }
                if (cmbSalaryFrequency.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_SalaryFrequency = cmbSalaryFrequency.SelectedValue.ToString2().ToInt32();
                }
                if (cmbWorkShift.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_WorkShift = cmbWorkShift.SelectedValue.ToString2().ToInt32();
                }
                m_EmployeeOfficialVRL.WorkLocation = txtWorkLocation.Text;
                m_EmployeeOfficialVRL.BadgeNumber = txtBadgeNumber.Text;
                m_EmployeeOfficialVRL.CardNumber = txtCardNumber.Text;
                m_EmployeeOfficialVRL.JoiningDate = dtJoiningDate.Value.ToBegin();
                m_EmployeeOfficialVRL.DateofConfirmation = dtDateofConfirmation.Value.ToBegin();
                m_EmployeeOfficialVRL.ProbationEndDate = dtProbationEndDate.Value.ToBegin();
                if (cmbReportsTo.SelectedValue != null && cmbReportsTo.SelectedValue.ToInt32() != 0)
                {
                    m_EmployeeOfficialVRL.FK_ReportsTo = cmbReportsTo.SelectedValue.ToInt32();
                }
                m_EmployeeOfficialVRL.OfficialEmail = txtOfficialEmail.Text;
                m_EmployeeOfficialVRL.OfficialPhone = txtOfficialPhone.Text;
                m_EmployeeOfficialVRL.PhoneExtension = txtPhoneExtension.Text;
                m_EmployeeOfficialVRL.SeatNo = txtSeatNo.Text;
                if (cmbEducationLevel.SelectedValue != null)
                {
                    m_EmployeeOfficialVRL.FK_EducationLevel = cmbEducationLevel.SelectedValue.ToString2().ToInt32();
                }
                m_EmployeeOfficialVRL.EMAddress1 = txtEMAddress1.Text;
                m_EmployeeOfficialVRL.EMAddress2 = txtEMAddress2.Text;
                m_EmployeeOfficialVRL.EMCity = txtCity.Text;
                m_EmployeeOfficialVRL.EMState = txtEMState.Text;
                m_EmployeeOfficialVRL.EMPostalCode = txtEMPostalCode.Text;
                m_EmployeeOfficialVRL.EMTelephone = txtEMTelephone.Text;
                m_EmployeeOfficialVRL.EMMobile = txtEMMobile.Text;

                m_EmployeeOfficialVRL.PassportNo = txtPassportNo.Text;
                m_EmployeeOfficialVRL.PassportIssueDate = dtPassportIssueDate.Value;
                m_EmployeeOfficialVRL.PassportExpiryDate = dtPassportExpiryDate.Value;
                m_EmployeeOfficialVRL.PassportRemarks = txtPassportRemarks.Text;
                m_EmployeeOfficialVRL.PassportAttachment = afPassport.ImageData;
                m_EmployeeOfficialVRL.VisaNo = txtVisaNo.Text;
                m_EmployeeOfficialVRL.VisaIssueDate = dtVisaIssueDate.Value;
                m_EmployeeOfficialVRL.VisaExpiryDate = dtVisaExpiryDate.Value;
                m_EmployeeOfficialVRL.VisaRemarks = txtVisaRemarks.Text;
                m_EmployeeOfficialVRL.VisaAttachment = afVisaAttachament.ImageData;

                m_EmployeeOfficialVRL.BankName = txtBankName.Text;
                m_EmployeeOfficialVRL.BankAccountNo = txtBankAccountNo.Text;
                m_EmployeeOfficialVRL.BranchName = txtBranchName.Text;
                m_EmployeeOfficialVRL.IFSCCode = txtIFSCCode.Text;

                m_EmployeeOfficialVRL.UANNo = txtUANNo.Text;
                m_EmployeeOfficialVRL.PFNo = txtPFNo.Text;
                m_EmployeeOfficialVRL.PFJoiningDate = dtPFJoiningDate.Value.ToBegin();
                m_EmployeeOfficialVRL.PFLeavingDate = dtPFLeavingDate.Value.ToEnd();
                m_EmployeeOfficialVRL.ReasonForLeavingPF = txtReasonForPFLeave.Text;

                m_EmployeeOfficialVRL.ESINo = txtESINo.Text;
                m_EmployeeOfficialVRL.ESIJoiningDate = dtEsiJoiningDate.Value.ToBegin();
                m_EmployeeOfficialVRL.ESILeavingDate = dtESILeavingDate.Value.ToEnd();
                m_EmployeeOfficialVRL.ReasonForLeavingESI = txtReasonForLeavingESI.Text;

                #endregion

                #region Education Details

                #region Removing Deleted Education Details
                var deletedEduItems = entEmployeeEducationDtlOld.Where(a => !entEmployeeEducationDtl.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedEduItems)
                {
                    EmployeeEducationDTL delItem = entEmployeeEducationDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeEducationDTLs.DeleteObject(delItem);
                    entEmployeeEducationDtl.Remove(delItem);
                }
                #endregion

                foreach (EmployeeEducationDTL educationDTL in bindEducation.List)
                {
                    if (!string.IsNullOrEmpty(educationDTL.CollegeOrUniversity) && !string.IsNullOrEmpty(educationDTL.Cource) && educationDTL.StartDate != null && educationDTL.EndDate != null)
                    {
                        educationDTL.ContextID = iContextID;
                        educationDTL.LocationID = GlobalFunctions.LoginLocationID;
                        educationDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        educationDTL.FK_EmployeeID = m_Employee.id;
                        if (!db.EmployeeEducationDTLs.Any(x => x.id == educationDTL.id))
                        {
                            db.EmployeeEducationDTLs.AddObject(educationDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(educationDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion

                #region Experience Details

                #region Removing Deleted Experience Details
                var deletedempExpItems = entEmployeeExperienceDtlOld.Where(a => !entEmployeeExperienceDtl.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedempExpItems)
                {
                    EmployeeExperienceDTL delItem = entEmployeeExperienceDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeExperienceDTLs.DeleteObject(delItem);
                    entEmployeeExperienceDtl.Remove(delItem);
                }
                #endregion

                foreach (EmployeeExperienceDTL experienceDTL in bindingExperience.List)
                {
                    if (!string.IsNullOrEmpty(experienceDTL.CompanyInstName) && !string.IsNullOrEmpty(experienceDTL.Designation) && experienceDTL.StartDate != null && experienceDTL.EndDate != null)
                    {
                        experienceDTL.ContextID = iContextID;
                        experienceDTL.LocationID = GlobalFunctions.LoginLocationID;
                        experienceDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        experienceDTL.FK_EmployeeID = m_Employee.id;
                        if (!db.EmployeeExperienceDTLs.Any(x => x.id == experienceDTL.id))
                        {
                            db.EmployeeExperienceDTLs.AddObject(experienceDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(experienceDTL, EntityState.Modified);
                        }
                    }
                }


                #endregion

                #region Documents Details

                #region Removing Deleted Education Details
                var deletedDocItems = entEmployeeDocumentDtlOld.Where(a => !entEmployeeDocumentDtl.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedDocItems)
                {
                    EmployeeDocumentDTL delItem = entEmployeeDocumentDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeDocumentDTLs.DeleteObject(delItem);
                }
                #endregion

                foreach (EmployeeDocumentDTL documentDTL in bindDocuments.List)
                {
                    if (!string.IsNullOrEmpty(documentDTL.DocumentNo) && !string.IsNullOrEmpty(documentDTL.DocumentName) && documentDTL.IssueDate != null && documentDTL.ExpiryDate != null)
                    {
                        documentDTL.ContextID = iContextID;
                        documentDTL.LocationID = GlobalFunctions.LoginLocationID;
                        documentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        documentDTL.FK_EmployeeID = m_Employee.id;
                        if (!db.EmployeeDocumentDTLs.Any(x => x.id == documentDTL.id))
                        {
                            db.EmployeeDocumentDTLs.AddObject(documentDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(documentDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion

                if (NewRecord)
                {
                    db.Employees.AddObject(m_Employee);
                    db.EmployeeDTLs.AddObject(m_EmployeeDTL);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Employee, EntityState.Modified);
                    if (m_EmployeeDTL != null)
                        db.ObjectStateManager.ChangeObjectState(m_EmployeeDTL, EntityState.Modified);
                }
                if (VRLNewRecord == true)
                {
                    db.EmployeeOfficialVRLs.AddObject(m_EmployeeOfficialVRL);
                }
                else 
                {
                    if (m_EmployeeOfficialVRL != null)
                        db.ObjectStateManager.ChangeObjectState(m_EmployeeOfficialVRL, EntityState.Modified);
                }
                db.SaveChanges();
                CurrentEmployee = m_Employee;
                if (blnFromOtherForm)
                {
                    try
                    {
                        Assembly assembly = Assembly.LoadFile(Application.StartupPath + "\\atACC.UI.exe");
                        Type type = assembly.GetType("atACC.UI.UIClasses.UICommon");
                        IUICommon _uicommon = (IUICommon)Activator.CreateInstance(type);
                        _uicommon.ShowLoginEmployeeImage();
                    }
                    catch { }
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_EmployeeCode"))
                    {
                        if (FirstSaveClick && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return EmployeeView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_EmployeeName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgEmployee + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtAccount.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool EmployeeView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void EmployeeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mEmployee = m_Employees.Select(x => new { x.id, x.Code, x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = mEmployee;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
            }
        }
        private bool EmployeeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mEmployee = new { id = 0, Code = string.Empty, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(mEmployee).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            m_Employee = db.Employees.Where(x => x.id == ID).SingleOrDefault();
            if (m_Employee != null)
            {
                m_EmployeeDTL = db.EmployeeDTLs.Where(x => x.FK_EmployeeID == m_Employee.id).SingleOrDefault();
                m_EmployeeOfficialVRL = db.EmployeeOfficialVRLs.Where(x => x.FK_EmployeeID == m_Employee.id).SingleOrDefault();
                entEmployeeEducationDtl = db.EmployeeEducationDTLs.Where(x => x.FK_EmployeeID == m_Employee.id).ToList();
                entEmployeeEducationDtlOld = new List<EmployeeEducationDTL>(entEmployeeEducationDtl);
                entEmployeeExperienceDtl = db.EmployeeExperienceDTLs.Where(x => x.FK_EmployeeID == m_Employee.id).ToList();
                entEmployeeExperienceDtlOld = new List<EmployeeExperienceDTL>(entEmployeeExperienceDtl);
                entEmployeeDocumentDtl = db.EmployeeDocumentDTLs.Where(x => x.FK_EmployeeID == m_Employee.id).ToList();
                entEmployeeDocumentDtlOld = new List<EmployeeDocumentDTL>(entEmployeeDocumentDtl);

                #region Emp Basic Details
                if (Rejoining == false)
                {
                    txtCode.Text = m_Employee.Code;
                }
                txtName.Text = m_Employee.Name;
                Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Employee.FK_Account).First();
                txtAccount.Text = Ledger.LedgerName;
                txtDescription.Text = m_Employee.Description;
                cmbEmployeeType.SelectedValue = m_Employee.FK_MVEmployeeTypeID.ToString2().ToInt32();
                cmbUserRole.SelectedValue = m_Employee.FK_UserRoleID.ToString2().ToInt32();
                rbtActive.Checked = m_Employee.Status == 1 ? true : false;
                rbtinactive.Checked = m_Employee.Status == 1 ? false : true;
                cmbBranch.SelectedValue = m_Employee.FK_BranchID.ToString2().ToInt32();
                if (m_Employee.PreviousEmployeeID != null)
                {
                    int RejoinEmpID = m_Employee.PreviousEmployeeID.toInt32();
                    Employee entRejoinEmp = db.Employees.Where(x => x.id == RejoinEmpID).SingleOrDefault();
                    txtRejoiningEmployee.Text = entRejoinEmp.Name;
                    txtRejoiningEmployee.Tag = entRejoinEmp.id;
                    chkRejoining.Checked = true;
                }
                #endregion

                #region Emp Contact
                if (m_EmployeeDTL != null)
                {
                    txtAddress1.Text = m_EmployeeDTL.Address1;
                    txtAddress2.Text = m_EmployeeDTL.Address2;
                    txtAddress3.Text = m_EmployeeDTL.Address3;
                    txtCity.Text = m_EmployeeDTL.City;
                    txtState.Text = m_EmployeeDTL.State;
                    CmbCountry.SelectedValue = m_EmployeeDTL.FK_CountryID.ToString2().ToInt32();
                    txtPostalCode.Text = m_EmployeeDTL.PostalCode;
                    txtTelephone.Text = m_EmployeeDTL.Telephone;
                    txtMobile.Text = m_EmployeeDTL.Mobile;
                    txtEmail.Text = m_EmployeeDTL.Email;
                    ifEmpPhoto.ImageData = m_EmployeeDTL.EmployeeImage;
                    cmbGender.SelectedValue = m_EmployeeDTL.FK_Gender.ToString2().ToInt32();
                    dtDOB.Value = m_EmployeeDTL.DateofBirth.ToDateTime();
                    txtReligion.Text = m_EmployeeDTL.Religion;
                    cmbBloodGroup.SelectedValue = m_EmployeeDTL.FK_BloodGroup.ToString2().ToInt32();
                    cmbMaritalStatus.SelectedValue = m_EmployeeDTL.FK_MaritalStatus.ToString2().ToInt32();
                    txtFatherName.Text = m_EmployeeDTL.FatherName;
                    txtSpouseName.Text = m_EmployeeDTL.SpouseName;
                }
                #endregion

                #region Emp Officail
                if (m_EmployeeOfficialVRL != null)
                {
                    cmbDepartment.SelectedValue = m_EmployeeOfficialVRL.FK_Department.ToString2().ToInt32();
                    cmbDesignation.SelectedValue = m_EmployeeOfficialVRL.FK_Designation.ToString2().ToInt32();
                    cmbCategory.SelectedValue = m_EmployeeOfficialVRL.FK_Category.ToString2().ToInt32();
                    cmbSalaryFrequency.SelectedValue = m_EmployeeOfficialVRL.FK_SalaryFrequency.ToString2().ToInt32();
                    cmbAppointedAs.SelectedValue = m_EmployeeOfficialVRL.FK_AppointedAs.ToString2().ToInt32();
                    cmbWorkShift.SelectedValue = m_EmployeeOfficialVRL.FK_WorkShift.ToString2().ToInt32();
                    txtWorkLocation.Text = m_EmployeeOfficialVRL.WorkLocation;
                    txtBadgeNumber.Text = m_EmployeeOfficialVRL.BadgeNumber;
                    txtCardNumber.Text = m_EmployeeOfficialVRL.BadgeNumber;
                    dtJoiningDate.Value = m_EmployeeOfficialVRL.JoiningDate.ToDateTime();
                    dtDateofConfirmation.Value = m_EmployeeOfficialVRL.DateofConfirmation.ToDateTime();
                    dtProbationEndDate.Value = m_EmployeeOfficialVRL.ProbationEndDate.ToDateTime();
                    cmbReportsTo.SelectedValue = m_EmployeeOfficialVRL.FK_ReportsTo.ToInt32();
                    txtOfficialEmail.Text = m_EmployeeOfficialVRL.OfficialEmail;
                    txtOfficialPhone.Text = m_EmployeeOfficialVRL.OfficialPhone;
                    txtPhoneExtension.Text = m_EmployeeOfficialVRL.PhoneExtension;
                    txtSeatNo.Text = m_EmployeeOfficialVRL.SeatNo;
                    cmbEducationLevel.SelectedValue = m_EmployeeOfficialVRL.FK_EducationLevel.ToString2().ToInt32();

                    txtEMAddress1.Text = m_EmployeeOfficialVRL.EMAddress1;
                    txtEMAddress2.Text = m_EmployeeOfficialVRL.EMAddress2;
                    txtEMCity.Text = m_EmployeeOfficialVRL.EMCity;
                    txtEMState.Text = m_EmployeeOfficialVRL.EMState;
                    txtEMPostalCode.Text = m_EmployeeOfficialVRL.EMPostalCode;
                    txtEMTelephone.Text = m_EmployeeOfficialVRL.EMTelephone;
                    txtEMMobile.Text = m_EmployeeOfficialVRL.EMMobile;

                    txtPassportNo.Text = m_EmployeeOfficialVRL.PassportNo;
                    dtPassportIssueDate.Value = m_EmployeeOfficialVRL.PassportIssueDate.Value;
                    dtPassportExpiryDate.Value = m_EmployeeOfficialVRL.PassportExpiryDate.Value;
                    txtPassportRemarks.Text = m_EmployeeOfficialVRL.PassportRemarks;
                    afPassport.ImageData = m_EmployeeOfficialVRL.PassportAttachment;
                    txtVisaNo.Text = m_EmployeeOfficialVRL.VisaNo;
                    dtVisaIssueDate.Value = m_EmployeeOfficialVRL.VisaIssueDate.Value;
                    dtVisaExpiryDate.Value = m_EmployeeOfficialVRL.VisaExpiryDate.Value;
                    txtVisaRemarks.Text = m_EmployeeOfficialVRL.VisaRemarks;
                    afVisaAttachament.ImageData = m_EmployeeOfficialVRL.VisaAttachment;

                    txtBankName.Text = m_EmployeeOfficialVRL.BankName;
                    txtBankAccountNo.Text = m_EmployeeOfficialVRL.BankAccountNo;
                    txtBranchName.Text = m_EmployeeOfficialVRL.BranchName;
                    txtIFSCCode.Text = m_EmployeeOfficialVRL.IFSCCode;

                    txtUANNo.Text = m_EmployeeOfficialVRL.UANNo;
                    txtPFNo.Text = m_EmployeeOfficialVRL.PFNo;
                    dtPFJoiningDate.Value = m_EmployeeOfficialVRL.PFJoiningDate.ToDateTime();
                    dtPFLeavingDate.Value = m_EmployeeOfficialVRL.PFLeavingDate.ToDateTime();
                    txtReasonForPFLeave.Text = m_EmployeeOfficialVRL.ReasonForLeavingPF;

                    txtESINo.Text = m_EmployeeOfficialVRL.ESINo;
                    dtEsiJoiningDate.Value = m_EmployeeOfficialVRL.ESIJoiningDate.ToDateTime();
                    dtESILeavingDate.Value = m_EmployeeOfficialVRL.ESILeavingDate.ToDateTime();
                    txtReasonForLeavingESI.Text = m_EmployeeOfficialVRL.ReasonForLeavingESI;
                }
                #endregion;

                FnBindGrid();

                if (Rejoining == true)
                {
                    m_Employee = new Employee();
                    m_EmployeeDTL = new EmployeeDTL();
                    m_EmployeeOfficialVRL = new EmployeeOfficialVRL();
                    NewRecord = true;
                }

            }
        }
        private void EmployeeView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
                if (chkRejoining.Checked)
                { txtRejoiningEmployee.Enabled = true; }
                else { txtRejoiningEmployee.Enabled = false; }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool EmployeeView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (Ledger != null)
                    db.DeleteObject(Ledger);
                if (m_EmployeeDTL != null)
                    db.DeleteObject(m_EmployeeDTL);
                if (m_EmployeeOfficialVRL != null)
                    db.DeleteObject(m_EmployeeOfficialVRL);
                foreach (EmployeeEducationDTL employeeEducationDTL in entEmployeeEducationDtl)
                {
                    db.DeleteObject(employeeEducationDTL);
                }
                foreach (EmployeeExperienceDTL employeeExperienceDTL in entEmployeeExperienceDtl)
                {
                    db.DeleteObject(employeeExperienceDTL);
                }
                foreach (EmployeeDocumentDTL empDocDTL in entEmployeeDocumentDtl)
                {
                    db.DeleteObject(empDocDTL);
                }
                db.DeleteObject(m_Employee);
                db.SaveChanges();
                PopulatEmployees();
                FnClearAll();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void EmployeeView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion

    }
}
