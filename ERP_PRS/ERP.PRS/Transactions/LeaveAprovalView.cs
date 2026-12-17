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
    public partial class LeaveAprovalView : SearchFormBase2
    {
        #region Private Varibales
        LeaveRequestHDR m_LeaveRequestView;
        List<LeaveRequestHDR> m_LeaveRequestViews;
        List<LeaveRequestHDR> m_LeaveApproval;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        LoginUser _LoginUser;
        bool LeavePending;
        int LoginEmployeeID;
        public object S;
        #endregion Private Varibales

        #region Constructors
        public LeaveAprovalView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_LeaveAprovalView);
        }
        #endregion Constructors

        #region Populate Events
        private void PopulateLeaveApproval()
        {
            try
            {
                m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))&& x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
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
              
                cmbLeaveType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveType).OrderBy(x => x.Name).ToList();
                cmbLeaveType.DisplayMember = "Name";
                cmbLeaveType.ValueMember = "id";
                cmbLeaveType.SelectedIndex = -1;

                cmbStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SanctioningStatus).ToList();
                cmbStatus.DisplayMember = "Name";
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
                dtFromDate.Value = DateTime.Now.ToBegin();
                dtToDate.Value = DateTime.Now.ToEnd();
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
                txtVoucherNo.Enabled = dtVoucherDate.Enabled = cmbLeaveType.Enabled = cmbReportTo.Enabled = cmbStatus.Enabled
                        = dtFromDate.Enabled = dtToDate.Enabled = txtReason.Enabled = false;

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

        #region Framework events
        private void LeaveApproveView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_LeaveRequestView = new LeaveRequestHDR();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void LeaveApproveView_atAfterInitialise()
        {
            try
            {
                cmbStatus.Focus();
                ShowToolTip();
                PopulateCombos();
                PopulateReportsTo();
                PopulateLeaveApproval();
                GetLoginEmployee();
                LoadInitialEnable();
                LeavePending = false;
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
        private void LeaveAprovalView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_LeaveRequestView = new LeaveRequestHDR();
                PopulateCombos();
                PopulateReportsTo();
                PopulateLeaveApproval();
                LoadInitialEnable();
                LoadSettings();
                LeavePending = false;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool LeaveApproveView_atValidate(object source)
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
                if (cmbLeaveType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbLeaveType, MessageKeys.MsgLeaveTypeMustBeChosen);
                    cmbLeaveType.Focus();
                    return false;
                }
                if (cmbReportTo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbReportTo, MessageKeys.MsgReportToMustBeChosen);
                    cmbReportTo.Focus();
                    return false;
                }

                Int32 dtValue = DateTime.Compare(dtFromDate.Value, dtToDate.Value);
                if (dtValue > 0)
                {
                    errProvider.SetError(dtToDate, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    dtToDate.Focus();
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
        private bool LeaveApproveView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_LeaveRequestView = new LeaveRequestHDR();
                }
                m_LeaveRequestView.ContextID = iContextID;
                m_LeaveRequestView.LocationID = GlobalFunctions.LoginLocationID;
                m_LeaveRequestView.LoginUserID = GlobalFunctions.LoginUserID;
                m_LeaveRequestView.VoucherNo = txtVoucherNo.Text;
                m_LeaveRequestView.VoucherDate = dtVoucherDate.Value;
                m_LeaveRequestView.FK_EmployeeID = txtName.Tag.ToInt32();
                if (cmbLeaveType.SelectedValue != null)
                {
                    m_LeaveRequestView.FK_LeaveTypeID = cmbLeaveType.SelectedValue.ToInt32();
                }
                if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                {
                    m_LeaveRequestView.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                }
                else
                {
                    m_LeaveRequestView.FK_ReportTo = null;
                }
                m_LeaveRequestView.FromDate = dtFromDate.Value.ToBegin();
                m_LeaveRequestView.ToDate = dtToDate.Value.ToEnd();
                if (cmbStatus.SelectedValue != null)
                {
                    m_LeaveRequestView.FK_Status = cmbStatus.SelectedValue.ToInt32();
                }
                if (cmbHR.SelectedValue != null && cmbHR.SelectedValue.ToInt32() != 0)
                {
                    m_LeaveRequestView.FK_ApprovedorRejectedBy = cmbHR.SelectedValue.ToInt32();
                }
                else
                {
                    m_LeaveRequestView.FK_ApprovedorRejectedBy = null;
                }
                m_LeaveRequestView.ReasonForRejection = txtRejectedReason.Text;
                m_LeaveRequestView.Sanctioned = true;
                m_LeaveRequestView.Cancelled = false;
                m_LeaveRequestView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                if (NewRecord)
                {
                    // db.LeaveRequestHDRs.AddObject(m_LeaveRequestView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_LeaveRequestView, EntityState.Modified);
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
        private bool LeaveApproveView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateLeaveApproval();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void LeaveApproveView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                if (_LoginUser.FK_RoleID != (int)ENUserRole.Administrators && _LoginUser.FK_RoleID != 15)
                {
                    if (LeavePending)
                    {
                        m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => x.FK_ReportTo == LoginEmployeeID && x.FK_Status == (int)ENMVSanctioningStatus.Pending && x.Cancelled == false && x.Sanctioned == true && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                    else
                    {
                        m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => x.FK_ReportTo == LoginEmployeeID && x.FK_Status != (int)ENMVSanctioningStatus.Pending && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                }
                else 
                {
                    if (LeavePending)
                    {
                        m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => x.FK_Status == (int)ENMVSanctioningStatus.Pending && x.Cancelled == false && x.Sanctioned == true && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                    else
                    {
                        m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => x.FK_Status != (int)ENMVSanctioningStatus.Pending && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                            .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList();
                    }
                }
                if (txtName.Tag != null)
                {
                    int SelectedEmployeeID = txtName.Tag.ToInt32();
                    m_LeaveRequestViews = m_LeaveRequestViews.Where(x => x.FK_EmployeeID == SelectedEmployeeID).ToList();
                }
                e.SearchEntityList = m_LeaveRequestViews.Select(x => new { x.id, x.VoucherNo, Name = x.TB_ADM_Employee1.Name,LeavePeriod = (x.FromDate.Value.ToShortDateString() + " - " + x.ToDate.Value.ToShortDateString()) }).OrderByDescending(x => x.id);
                LeavePending = false;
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
                m_LeaveRequestView = db.LeaveRequestHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_LeaveRequestView != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_LeaveRequestView.FK_EmployeeID).FirstOrDefault();

                    txtVoucherNo.Text = m_LeaveRequestView.VoucherNo;
                    dtVoucherDate.Value = m_LeaveRequestView.VoucherDate.ToDateTime();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    cmbLeaveType.SelectedValue = m_LeaveRequestView.FK_LeaveTypeID.ToString().ToInt32();
                    if (m_LeaveRequestView.FK_ReportTo != null)
                    {
                        cmbReportTo.SelectedValue = m_LeaveRequestView.FK_ReportTo.ToString().ToInt32();
                    }
                    txtReason.Text = m_LeaveRequestView.ReasonForLeave;
                    dtFromDate.Value = m_LeaveRequestView.FromDate.ToDateTime();
                    dtToDate.Value = m_LeaveRequestView.ToDate.ToDateTime();
                    cmbStatus.SelectedValue = m_LeaveRequestView.FK_Status.ToInt32();
                    cmbStatus.Enabled = true;
                    if (m_LeaveRequestView.FK_ApprovedorRejectedBy != null)
                    {
                        cmbHR.SelectedValue = m_LeaveRequestView.FK_ApprovedorRejectedBy.ToInt32();
                    }
                    txtRejectedReason.Text = m_LeaveRequestView.ReasonForRejection;

                    if (m_LeaveRequestView.Cancelled.toBool())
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
        private void btnLeaveRequest_Click(object sender, EventArgs e)
        {
            LeavePending = true;
            this.SearchButton.PerformClick();
        }
        private bool LeaveApproveView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLeaveRequest = new { id = 0, VoucherNo = string.Empty, Name = string.Empty, LeavePeriod = string.Empty};
                    ReLoadData(e.GetSelectedEntity().Cast(vLeaveRequest).id);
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
        private void LeaveApproveView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtVoucherNo.Enabled = false;
                dtVoucherDate.Enabled = false;
                txtName.Enabled = false;
                cmbLeaveType.Enabled = false;
                dtFromDate.Enabled = false;
                dtToDate.Enabled = false;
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
        private bool LeaveAprovalView_atPrint(object source)
        {
            if (m_LeaveRequestView.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Leave Approval", m_LeaveRequestView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        #endregion Framework events
    }
}