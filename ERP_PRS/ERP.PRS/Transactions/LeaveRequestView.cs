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
    public partial class LeaveRequestView : SearchFormBase2
    {
        #region Private Varibales
        private LeaveRequestHDR m_LeaveRequestView;
        private List<LeaveRequestHDR> m_LeaveRequestViews;
        private EmployeeOfficialVRL m_EmployeeOfficialVRL;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        #endregion Private Varibales

        #region Constructors
        public LeaveRequestView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_LeaveRequestView);
        }
        #endregion Constructors

        #region Populate Events
        public void PopulateLeaveRequestView()
        {
            try
            {
                m_LeaveRequestViews = db.LeaveRequestHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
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
                cmbLeaveType.DisplayMember = "Description";
                cmbLeaveType.ValueMember = "id";
                cmbLeaveType.SelectedIndex = -1;

                cmbStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SanctioningStatus).OrderBy(x => x.Name).ToList();
                cmbStatus.DisplayMember = "Description";
                cmbStatus.ValueMember = "id";
                cmbStatus.SelectedIndex = 0;
                cmbStatus.SelectedValue =(int)ENMVSanctioningStatus.Pending;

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
                tooltip.SetToolTip(cmbLeaveType, MessageKeys.MsgChooseLeaveType);
                tooltip.SetToolTip(cmbReportTo, MessageKeys.MsgChooseReportTo);
                tooltip.SetToolTip(dtFromDate, MessageKeys.MsgStartDate);
                tooltip.SetToolTip(dtToDate, MessageKeys.MsgEndDate);
                tooltip.SetToolTip(cmbStatus, MessageKeys.MsgChooseStatus);
                tooltip.SetToolTip(txtReason, MessageKeys.MsgEnterReasonForLeave);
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
                dtVoucherDate.Value = DateTime.Now;
                dtFromDate.Value = DateTime.Now.ToBegin();
                dtToDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.LeaveRequestAndAprroval, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        #endregion Populate Events

        #region Form Events
        private void txtVoucherNo_Validated(object sender, EventArgs e)
        {
            try
            {
                LeaveRequestHDR leavereq = db.LeaveRequestHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text.Trim()).SingleOrDefault();
                if (leavereq != null && txtVoucherNo.IsTextChanged())
                {
                    ReLoadData(leavereq.id);
                    onPopulate();
                }
                if (cmbStatus.SelectedValue.ToInt32() != (int)ENMVSanctioningStatus.Pending)
                {
                    EditButton.Visible = false;
                    DeleteButton.Visible = false;
                }
                else
                {
                    if (m_LeaveRequestView.Cancelled.toBool())
                    { EditButton.Visible = false; }
                    else { EditButton.Visible = true; }
                    DeleteButton.Visible = true;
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
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, dtVoucherDate.Value, 0,0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtName.Text = frm.SelectedEmployeeName;
                    txtName.Tag = frm.SelectedEmployeeID;
                    txtName.SelectAll();
                    e.Handled = true;

                    PopulateReportsTo();
                    int EmpId = txtName.Tag.ToInt32();
                    m_EmployeeOfficialVRL = db.EmployeeOfficialVRLs.Where(x => x.FK_EmployeeID == EmpId).SingleOrDefault();
                    if (m_EmployeeOfficialVRL != null && m_EmployeeOfficialVRL.FK_ReportsTo != null)
                    {
                        cmbReportTo.SelectedValue = m_EmployeeOfficialVRL.FK_ReportsTo.ToInt32();
                    }
                    else { cmbReportTo.SelectedIndex = 0; }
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
        private void txtReason_KeyDown(object sender, KeyEventArgs e)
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
        private void CheckEnableAndVisiblePropertyOnLoading()
        {
            try
            {
                MaximizeButton.Visible = MinimizeButton.Visible = false;
                ShareButton.Visible = SettingsButton.Visible = false;
                cmbStatus.Enabled = false;
                lblHR.Visible = lblRejectedReason.Visible = cmbHR.Visible = txtRejectedReason.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion Form Events

        #region Framework events
        private void LeaveRequestView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_LeaveRequestView = new LeaveRequestHDR();
                LoadSettings();
                GetSeqNo("");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void LeaveRequestView_atAfterInitialise()
        {
            try
            {
                PopulateLeaveRequestView();
                PopulateCombos();
                PopulateReportsTo();
                CheckEnableAndVisiblePropertyOnLoading();
                ShowToolTip();
                txtName.Focus();
                GetSeqNo("");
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
        private void LeaveRequestView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_LeaveRequestView = new LeaveRequestHDR();
                PopulateLeaveRequestView();
                PopulateCombos();
                PopulateReportsTo();
                CheckEnableAndVisiblePropertyOnLoading();
                ShowToolTip();
                LoadSettings();
                txtName.Focus();
                GetSeqNo("");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LeaveRequestView_atValidate(object source)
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

                Int32 dtValue = DateTime.Compare(dtFromDate.Value, dtToDate.Value);
                if (dtValue > 0)
                {
                    errProvider.SetError(dtToDate, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    dtToDate.Focus();
                    return false;
                }
                int entEmployeeID = txtName.Tag.ToInt32();
                DateTime entDate = dtFromDate.Value.ToBegin();
                LeaveRequestHDR entLeaveRequest = db.LeaveRequestHDRs.Where(x => x.FK_EmployeeID == entEmployeeID && x.FromDate == entDate && x.Cancelled == false).SingleOrDefault();
                if (entLeaveRequest != null && m_LeaveRequestView.id != entLeaveRequest.id)
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsForThisEmployeeInTheCurrenctPeriod);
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
        private bool LeaveRequestView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_LeaveRequestView = new LeaveRequestHDR();
                    GetSeqNo(txtVoucherNo.Text);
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
                m_LeaveRequestView.ReasonForLeave = txtReason.Text;
                m_LeaveRequestView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_LeaveRequestView.Sanctioned = true;
                m_LeaveRequestView.Cancelled = false;
                if (NewRecord)
                {
                    db.LeaveRequestHDRs.AddObject(m_LeaveRequestView);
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
        private bool LeaveRequestView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateLeaveRequestView();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void LeaveRequestView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_LeaveRequestViews.Select(x => new { x.id, Name = x.TB_ADM_Employee1.Name, x.VoucherNo }).OrderByDescending(x => x.id);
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
                        PopulateReportsTo();
                        cmbReportTo.SelectedValue = m_LeaveRequestView.FK_ReportTo.ToInt32();
                    }
                    else
                    {
                        cmbReportTo.SelectedValue = 0;
                    }
                    dtFromDate.Value = m_LeaveRequestView.FromDate.ToDateTime();
                    dtToDate.Value = m_LeaveRequestView.ToDate.ToDateTime();
                    cmbStatus.SelectedValue = m_LeaveRequestView.FK_Status.ToInt32();
                    txtReason.Text = m_LeaveRequestView.ReasonForLeave;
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
        private bool LeaveRequestView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLeaveRequest = new { id = 0, Name = string.Empty, VoucherNo = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vLeaveRequest).id);
                    if (cmbStatus.SelectedValue.ToInt32() != (int)ENMVSanctioningStatus.Pending)
                    {
                        EditButton.Visible = false;
                        DeleteButton.Visible = false;
                        cmbHR.Visible = lblHR.Visible = true;
                    }
                    else 
                    {
                        if (m_LeaveRequestView.Cancelled.toBool())
                        { EditButton.Visible = false; }
                        else { EditButton.Visible = true; }
                        DeleteButton.Visible = true;
                        cmbHR.Visible = lblHR.Visible = false;
                    }
                    if (txtRejectedReason.Text != string.Empty)
                    {
                        lblRejectedReason.Visible = txtRejectedReason.Visible = true;
                    }
                    else
                    {
                        lblRejectedReason.Visible = txtRejectedReason.Visible = false;
                    }
                    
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
        private void LeaveRequestView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                cmbStatus.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool LeaveRequestView_atPrint(object source)
        {
            if (m_LeaveRequestView.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Leave Request", m_LeaveRequestView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool LeaveRequestView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_LeaveRequestView.Cancelled = true;
                    db.ObjectStateManager.ChangeObjectState(m_LeaveRequestView, System.Data.EntityState.Modified);
                }
                else
                {
                    db.LeaveRequestHDRs.DeleteObject(m_LeaveRequestView);
                }
                db.SaveChanges();
                PopulateCombos();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LeaveRequestView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateLeaveRequestView();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion Framework events
    }
}