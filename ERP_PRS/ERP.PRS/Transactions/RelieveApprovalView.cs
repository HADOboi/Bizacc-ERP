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
using System.Windows.Forms;
using atACC.Payroll.SubForms;
using System.Drawing;

namespace atACC.Payroll
{
    public partial class RelieveApprovalView : SearchFormBase2
    {
        #region Private Varibales
        private ReleaveRequestHDR m_RelieveApproval;
        private List<ReleaveRequestHDR> m_RelieveApprovals;
        private EmployeeOfficialVRL m_EmployeeOfficialVRL;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        LoginUser _LoginUser;
        bool RelievePending;
        int LoginEmployeeID;
        #endregion 

        #region Constructor
        public RelieveApprovalView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_RelieveApprovalView);
        }
        #endregion

        #region Populate Events
        public void PopulateRelieveApprovalView()
        {
            try
            {
                m_RelieveApprovals = db.ReleaveRequestHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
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

                cmRelieveType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.RelieveType).OrderBy(x => x.Name).ToList();
                cmRelieveType.DisplayMember = "Description";
                cmRelieveType.ValueMember = "id";
                cmRelieveType.SelectedIndex = -1;

                cmbStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SanctioningStatus).OrderBy(x => x.Name).ToList();
                cmbStatus.DisplayMember = "Description";
                cmbStatus.ValueMember = "id";
                cmbStatus.SelectedIndex = 0;

                List<Employee> entHRs = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.HR).ToList();
                Employee entHR = new Employee();
                entHR.id = 0;
                entHR.Name = MessageKeys.MsgNone;
                entHRs.Insert(0, entHR);
                objLib.fnFillCombo(ref cmbHR, entHRs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateReportsTo()
        {
            try
            {
                atACCContextEntities db = atContext.CreateContext();
                int CurrenctEmployee = txtName.Tag.ToInt32();
                List<Employee> _employees = (from emp in db.Employees
                                             where emp.id != CurrenctEmployee && emp.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.HR
                                             select emp).ToList();
                Employee _employee = new Employee();
                _employee.id = 0;
                _employee.Name = MessageKeys.MsgNone;
                _employees.Insert(0, _employee);
                objLib.fnFillCombo(ref cmbReportTo, _employees, "Name", "id");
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
                tooltip.SetToolTip(cmbStatus, MessageKeys.MsgChooseStatus);
                tooltip.SetToolTip(txtRejectedReason, MessageKeys.MsgEnterReasonForRejected);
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
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                lblCancelledStatus.Visible = false;
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                SaveButton.Visible = EditButton.Visible = true;
                SaveButton.Enabled = false;
                DeleteButton.Visible = false;
                dtVoucherDate.Value = DateTime.Now;
                dtRelieveDate.Value = DateTime.Now.ToBegin();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetLoginEmployee()
        {
            try
            {
                int LoginUserID = GlobalFunctions.LoginUserID;
                _LoginUser = db.LoginUsers.Where(x => x.id == LoginUserID).ToList().FirstOrDefault();
                LoginEmployeeID = _LoginUser.FK_EmployeeID.ToInt32();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadInitialEnable()
        {
            try
            {
                txtVoucherNo.Enabled = dtVoucherDate.Enabled = cmRelieveType.Enabled = cmbReportTo.Enabled = cmbStatus.Enabled
                        = dtRelieveDate.Enabled = txtReason.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, dtVoucherDate.Value, 0,0);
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
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbStatus.SelectedValue.ToInt32() == (int)ENMVSanctioningStatus.Rejected)
                {
                    lblRejectedReason.Visible = txtRejectedReason.Visible = true;
                }
                else
                {
                    lblRejectedReason.Visible = txtRejectedReason.Visible = false;
                    txtRejectedReason.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbHR_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return && !txtRejectedReason.Visible)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void txtRejectedReason_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void RelieveApprovalView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_RelieveApproval = new ReleaveRequestHDR();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void RelieveApprovalView_atAfterInitialise()
        {
            try
            {
                cmbStatus.Focus();
                ShowToolTip();
                PopulateCombos();
                PopulateReportsTo();
                PopulateRelieveApprovalView();
                GetLoginEmployee();
                LoadInitialEnable();
                RelievePending = false;
                txtVoucherNo.Enabled = dtVoucherDate.Enabled = false;
                txtName.Focus();
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(120, 0);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void RelieveApprovalView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_RelieveApproval = new ReleaveRequestHDR();
                PopulateCombos();
                PopulateReportsTo();
                PopulateRelieveApprovalView();
                LoadInitialEnable();
                LoadSettings();
                RelievePending = false;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool RelieveApprovalView_atValidate(object source)
        {

            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberCannotBeBlank);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEnterEmployeeName);
                    txtName.Focus();
                    return false;
                }
                if (cmbStatus.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgChooseStatus);
                    cmbStatus.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool RelieveApprovalView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_RelieveApproval = new ReleaveRequestHDR();
                }
                m_RelieveApproval.ContextID = iContextID;
                m_RelieveApproval.LocationID = GlobalFunctions.LoginLocationID;
                m_RelieveApproval.LoginUserID = GlobalFunctions.LoginUserID;
                m_RelieveApproval.VoucherNo = txtVoucherNo.Text;
                m_RelieveApproval.VoucherDate = dtVoucherDate.Value;
                m_RelieveApproval.FK_EmployeeID = txtName.Tag.ToInt32();
                if (cmRelieveType.SelectedValue != null)
                {
                    m_RelieveApproval.FK_ReleaveType = cmRelieveType.SelectedValue.ToInt32();
                }
                if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                {
                    m_RelieveApproval.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                }
                else
                {
                    m_RelieveApproval.FK_ReportTo = null;
                }
                m_RelieveApproval.DateofLeaving = dtRelieveDate.Value.ToBegin();
                if (cmbStatus.SelectedValue != null)
                {
                    m_RelieveApproval.FK_Status = cmbStatus.SelectedValue.ToInt32();
                }
                if (cmbHR.SelectedValue != null && cmbHR.SelectedValue.ToInt32() != 0)
                {
                    m_RelieveApproval.FK_ApprovedorRejectedBy = cmbHR.SelectedValue.ToInt32();
                }
                else 
                {
                    m_RelieveApproval.FK_ApprovedorRejectedBy = null;
                }
                m_RelieveApproval.ReasonForRejection = txtRejectedReason.Text;
                m_RelieveApproval.Sanctioned = true;
                m_RelieveApproval.Cancelled = false;
                m_RelieveApproval.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                if (NewRecord)
                {
                    // db.LeaveRequestHDRs.AddObject(m_LeaveRequestView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_RelieveApproval, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
        }
        private bool RelieveApprovalView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateRelieveApprovalView();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void RelieveApprovalView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                if (_LoginUser.FK_RoleID != (int)ENUserRole.Administrators && _LoginUser.FK_RoleID != 15)
                {
                    if (RelievePending)
                    {
                        m_RelieveApprovals = db.ReleaveRequestHDRs.Where(x => x.FK_ReportTo == LoginEmployeeID && x.FK_Status == (int)ENMVSanctioningStatus.Pending && x.Cancelled == false && x.Sanctioned == true && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                    else
                    {
                        m_RelieveApprovals = db.ReleaveRequestHDRs.Where(x => x.FK_ReportTo == LoginEmployeeID && x.FK_Status != (int)ENMVSanctioningStatus.Pending && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                }
                else
                {
                    if (RelievePending)
                    {
                        m_RelieveApprovals = db.ReleaveRequestHDRs.Where(x => x.FK_Status == (int)ENMVSanctioningStatus.Pending && x.Cancelled == false && x.Sanctioned == true && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                    else
                    {
                        m_RelieveApprovals = db.ReleaveRequestHDRs.Where(x => x.FK_Status != (int)ENMVSanctioningStatus.Pending && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                }
                if (txtName.Tag != null)
                {
                    int SelectedEmployeeID = txtName.Tag.ToInt32();
                    m_RelieveApprovals = m_RelieveApprovals.Where(x => x.FK_EmployeeID == SelectedEmployeeID).ToList();
                }
                e.SearchEntityList = m_RelieveApprovals.Select(x => new { x.id, x.VoucherNo, Name = x.TB_ADM_Employee1.Name, RelieveDate = (x.DateofLeaving.Value.ToShortDateString()) }).OrderByDescending(x => x.id);
                RelievePending = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_RelieveApproval = db.ReleaveRequestHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_RelieveApproval != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_RelieveApproval.FK_EmployeeID).FirstOrDefault();

                    txtVoucherNo.Text = m_RelieveApproval.VoucherNo;
                    dtVoucherDate.Value = m_RelieveApproval.VoucherDate.ToDateTime();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    cmRelieveType.SelectedValue = m_RelieveApproval.FK_ReleaveType.ToString().ToInt32();
                    if (m_RelieveApproval.FK_ReportTo != null)
                    {
                        cmbReportTo.SelectedValue = m_RelieveApproval.FK_ReportTo.ToString().ToInt32();
                    }
                    txtReason.Text = m_RelieveApproval.ReasonForReleave;
                    dtRelieveDate.Value = m_RelieveApproval.DateofLeaving.ToDateTime();
                    cmbStatus.SelectedValue = m_RelieveApproval.FK_Status.ToInt32();
                    if (m_RelieveApproval.FK_ApprovedorRejectedBy != null)
                    {
                        cmbHR.SelectedValue = m_RelieveApproval.FK_ApprovedorRejectedBy.ToInt32();
                    }
                    txtRejectedReason.Text = m_RelieveApproval.ReasonForRejection;

                    if (m_RelieveApproval.Cancelled.toBool())
                    {
                        lblCancelledStatus.Text = MessageKeys.MsgCancelledVoucher;
                        lblCancelledStatus.Visible = true;
                        EditButton.Visible = SaveButton.Visible = false;
                    }
                    else
                    {
                        lblCancelledStatus.Text = "";
                        lblCancelledStatus.Visible = false;
                        EditButton.Visible = SaveButton.Visible = true;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void btnRelieveRequest_Click(object sender, EventArgs e)
        {
            RelievePending = true;
            this.SearchButton.PerformClick();
        }
        private bool RelieveApprovalView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vRelieveApproval = new { id = 0, VoucherNo = string.Empty, Name = string.Empty, RelieveDate = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vRelieveApproval).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void RelieveApprovalView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtVoucherNo.Enabled = false;
                dtVoucherDate.Enabled = false;
                txtName.Enabled = false;
                cmRelieveType.Enabled = false;
                dtRelieveDate.Enabled = false;
                txtReason.Enabled = false;
                cmbReportTo.Enabled = false;
                cmbStatus.Focus();

                txtVoucherNo.Enabled = dtVoucherDate.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool RelieveApprovalView_atPrint(object source)
        {
            if (m_RelieveApproval.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Relieve Approval", m_RelieveApproval.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        #endregion
    }
}
