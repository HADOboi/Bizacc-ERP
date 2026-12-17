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
    public partial class RelieveRequestView : SearchFormBase2
    {
        #region Private Varibales
        private ReleaveRequestHDR m_RelieveRequest;
        private List<ReleaveRequestHDR> m_RelieveRequestes;
        private EmployeeOfficialVRL m_EmployeeOfficialVRL;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        #endregion 

        #region Constructors
        public RelieveRequestView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_RelieveRequestView);
        }
        #endregion Constructors

        #region Populate Events
        public void PopulateRelieveRequestView()
        {
            try
            {
                m_RelieveRequestes = db.ReleaveRequestHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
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
                cmbStatus.SelectedValue = (int)ENMVSanctioningStatus.Pending;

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
                tooltip.SetToolTip(cmRelieveType, MessageKeys.MsgChooseRelieveType);
                tooltip.SetToolTip(cmbReportTo, MessageKeys.MsgChooseReportTo);
                tooltip.SetToolTip(dtRelieveDate, MessageKeys.MsgDateOfRelieving);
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
                dtRelieveDate.Value = DateTime.Now.ToBegin();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.RelieveRequestAndAprroval, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        #endregion

        #region Form Events
        private void txtVoucherNo_Validated(object sender, EventArgs e)
        {
            try
            {
                ReleaveRequestHDR entReleave = db.ReleaveRequestHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text.Trim()).SingleOrDefault();
                if (entReleave != null && txtVoucherNo.IsTextChanged())
                {
                    ReLoadData(entReleave.id);
                    onPopulate();
                }
                if (cmbStatus.SelectedValue.ToInt32() != (int)ENMVSanctioningStatus.Pending)
                {
                    EditButton.Visible = false;
                    DeleteButton.Visible = false;
                }
                else
                {
                    if (m_RelieveRequest.Cancelled.toBool())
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
        #endregion

        #region Framework Events
        private void RelieveRequestView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_RelieveRequest = new ReleaveRequestHDR();
                LoadSettings();
                GetSeqNo("");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void RelieveRequestView_atAfterInitialise()
        {
            try
            {
                PopulateRelieveRequestView();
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
        private void RelieveRequestView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_RelieveRequest = new ReleaveRequestHDR();
                PopulateRelieveRequestView();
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
        private bool RelieveRequestView_atValidate(object source)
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
                if (cmRelieveType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmRelieveType, MessageKeys.MsgRelieveTypeMustBeChosen);
                    cmRelieveType.Focus();
                    return false;
                }
                if (dtVoucherDate.Value > dtRelieveDate.Value)
                {
                    errProvider.SetError(dtRelieveDate, MessageKeys.MsgRelievingDateMustBeGreaterThanVoucherDate);
                    dtRelieveDate.Focus();
                    return false;
                }
                int entEmployeeID = txtName.Tag.ToInt32();
                ReleaveRequestHDR entRelieve = db.ReleaveRequestHDRs.Where(x => x.FK_EmployeeID == entEmployeeID && x.Cancelled == false).SingleOrDefault();
                if (entRelieve != null && m_RelieveRequest.id != entRelieve.id)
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
        private bool RelieveRequestView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_RelieveRequest = new ReleaveRequestHDR();
                    GetSeqNo(txtVoucherNo.Text);
                }
                m_RelieveRequest.ContextID = iContextID;
                m_RelieveRequest.LocationID = GlobalFunctions.LoginLocationID;
                m_RelieveRequest.LoginUserID = GlobalFunctions.LoginUserID;
                m_RelieveRequest.VoucherNo = txtVoucherNo.Text;
                m_RelieveRequest.VoucherDate = dtVoucherDate.Value;
                m_RelieveRequest.FK_EmployeeID = txtName.Tag.ToInt32();
                if (cmRelieveType.SelectedValue != null)
                {
                    m_RelieveRequest.FK_ReleaveType = cmRelieveType.SelectedValue.ToInt32();
                }
                if (cmbReportTo.SelectedValue != null && cmbReportTo.SelectedValue.ToInt32() != 0)
                {
                    m_RelieveRequest.FK_ReportTo = cmbReportTo.SelectedValue.ToInt32();
                }
                else
                {
                    m_RelieveRequest.FK_ReportTo = null;
                }
                m_RelieveRequest.DateofLeaving = dtRelieveDate.Value.ToBegin();
                if (cmbStatus.SelectedValue != null)
                {
                    m_RelieveRequest.FK_Status = cmbStatus.SelectedValue.ToInt32();
                }
                m_RelieveRequest.ReasonForReleave = txtReason.Text;
                m_RelieveRequest.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_RelieveRequest.Sanctioned = true;
                m_RelieveRequest.Cancelled = false;
                if (NewRecord)
                {
                    db.ReleaveRequestHDRs.AddObject(m_RelieveRequest);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_RelieveRequest, EntityState.Modified);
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
        private bool RelieveRequestView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateRelieveRequestView();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void RelieveRequestView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_RelieveRequestes.Select(x => new { x.id, Name = x.TB_ADM_Employee1.Name, x.VoucherNo }).OrderByDescending(x => x.id);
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
                m_RelieveRequest = db.ReleaveRequestHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_RelieveRequest != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_RelieveRequest.FK_EmployeeID).FirstOrDefault();

                    txtVoucherNo.Text = m_RelieveRequest.VoucherNo;
                    dtVoucherDate.Value = m_RelieveRequest.VoucherDate.ToDateTime();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    cmRelieveType.SelectedValue = m_RelieveRequest.FK_ReleaveType.ToString().ToInt32();
                    if (m_RelieveRequest.FK_ReportTo != null)
                    {
                        PopulateReportsTo();
                        cmbReportTo.SelectedValue = m_RelieveRequest.FK_ReportTo.ToInt32();
                    }
                    else
                    {
                        cmbReportTo.SelectedValue = 0;
                    }
                    txtReason.Text = m_RelieveRequest.ReasonForReleave;
                    dtRelieveDate.Value = m_RelieveRequest.DateofLeaving.ToDateTime();
                    cmbStatus.SelectedValue = m_RelieveRequest.FK_Status.ToInt32();
                    if (m_RelieveRequest.FK_ApprovedorRejectedBy != null)
                    {
                        cmbHR.SelectedValue = m_RelieveRequest.FK_ApprovedorRejectedBy.ToInt32();
                    }
                    txtRejectedReason.Text = m_RelieveRequest.ReasonForRejection;

                    if (m_RelieveRequest.Cancelled.toBool())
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
        private bool RelieveRequestView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vRelieveRequest = new { id = 0, Name = string.Empty, VoucherNo = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vRelieveRequest).id);
                    onPopulate();
                    if (cmbStatus.SelectedValue.ToInt32() != (int)ENMVSanctioningStatus.Pending)
                    {
                        EditButton.Visible = false;
                        DeleteButton.Visible = false;
                        cmbHR.Visible = lblHR.Visible = true;
                    }
                    else
                    {
                        if (m_RelieveRequest.Cancelled.toBool())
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
        private void RelieveRequestView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool RelieveRequestView_atPrint(object source)
        {
            if (m_RelieveRequest.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Relieve Request", m_RelieveRequest.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool RelieveRequestView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_RelieveRequest.Cancelled = true;
                    db.ObjectStateManager.ChangeObjectState(m_RelieveRequest, System.Data.EntityState.Modified);
                }
                else
                {
                    db.ReleaveRequestHDRs.DeleteObject(m_RelieveRequest);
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
        private void RelieveRequestView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateRelieveRequestView();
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
