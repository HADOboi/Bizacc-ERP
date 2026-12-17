using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using atACC.Payroll.SubForms;
using System.Globalization;

namespace atACC.Payroll
{
    public partial class AttendanceView : SearchFormBase2
    {
        #region Private Varibales
        private EmployeeAttendanceHDR m_EmployeeAttendance;
        private List<EmployeeAttendanceHDR> m_EmployeeAttendances;
        private List<EmployeeAttendanceDTL> entEmployeeAttendanceDtl;
        private List<EmployeeAttendanceDTL> entEmployeeAttendanceDtlOld;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        DateTimePicker dtpAttendanceTime = new DateTimePicker();
        Rectangle _rectangle;
        #endregion

        #region Constructors
        public AttendanceView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_EmployeeSalaryView);

            #region AttendanceTime Init
            dtpAttendanceTime.Format = DateTimePickerFormat.Custom;
            dtpAttendanceTime.CustomFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern 
                                            + " " + CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
            dtpAttendanceTime.ShowUpDown = true;
            dtpAttendanceTime.Visible = false;
            dtpAttendanceTime.TextChanged += new EventHandler(DtpAttendanceTime_TextChanged);
            gvEmpAttendance.Controls.Add(dtpAttendanceTime);
            #endregion

            SelectLastRowOfGrid();
        }

        #endregion

        #region Populate Events
        public void PopulatEmployeeAttendances()
        {
            try
            {
                m_EmployeeAttendances = db.EmployeeAttendanceHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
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
                List<MasterValue> m_LeaveModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveMode).OrderBy(x => x.Name).ToList();
                MasterValue m_LeaveMode = new MasterValue
                {
                    id = 0,
                    Name = MessageKeys.MsgNone
                };
                m_LeaveModes.Insert(0, m_LeaveMode);
                objLib.fnFillCombo(ref cmbLeaveMode, m_LeaveModes, "Name", "id");

                List<MasterValue> m_LeaveTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveType).OrderBy(x => x.Name).ToList();
                MasterValue m_LeaveType = new MasterValue
                {
                    id = 0,
                    Name = MessageKeys.MsgNone
                };
                m_LeaveTypes.Insert(0, m_LeaveType);
                objLib.fnFillCombo(ref cmbLeaveType, m_LeaveTypes, "Name", "id");

                ColShift.DataSource = db.WorkShiftHDRs.OrderBy(x => x.ShiftName).ToList();
                ColShift.DisplayMember = "ShiftName";
                ColShift.ValueMember = "id";

                ColAttandanceType.DataSource = db.MasterValues.Where(x => 
                    x.FK_MasterTypeID == (int)ENMasterTypeT4.AttendanceType
                    && x.id != (int)ENMVAttendanceType.BreakIn
                    && x.id != (int)ENMVAttendanceType.BreakOut)
                    .OrderBy(x => x.Name).ToList();
                ColAttandanceType.DisplayMember = "Description";
                ColAttandanceType.ValueMember = "id";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(cmbLeaveMode, MessageKeys.MsgChooseLeaveMode);
                tooltip.SetToolTip(cmbLeaveType, MessageKeys.MsgEnterLeaveType);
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
                gvEmpAttendance.AutoGenerateColumns = false;
                bsrcEmpAttendance.DataSource = null;
                bsrcEmpAttendance.DataSource = entEmployeeAttendanceDtl;
                gvEmpAttendance.DataSource = null;
                gvEmpAttendance.DataSource = bsrcEmpAttendance;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectLastRowOfGrid()
        {
            try
            {
                if (gvEmpAttendance.Rows.Count > 1)
                {
                    int rowindex = gvEmpAttendance.Rows.Count - 1;
                    gvEmpAttendance.ClearSelection();
                    gvEmpAttendance.Focus();
                    gvEmpAttendance.Rows[rowindex].Cells[0].Selected = true;
                    gvEmpAttendance.CurrentCell = gvEmpAttendance.Rows[rowindex].Cells[0];
                    SendKeys.Send("{Tab}");
                    SendKeys.Send("{Tab}");
                    SendKeys.Send("{Tab}");
                }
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
                string m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtOverTime.Format = m_NumberFormat;
                lblLeaveVoucherNo.Visible = false;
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
                objLib = new CommonLibClasses();
                m_EmployeeAttendance = new EmployeeAttendanceHDR();
                m_EmployeeAttendances = new List<EmployeeAttendanceHDR>();
                entEmployeeAttendanceDtl = new List<EmployeeAttendanceDTL>();
                entEmployeeAttendanceDtlOld = new List<EmployeeAttendanceDTL>();
                txtName.Focus();

                //dtpAttendanceTime.Format = DateTimePickerFormat.Time;
                //dtpAttendanceTime.ShowUpDown = true;
                //dtpAttendanceTime.Visible = false;
                //dtpAttendanceTime.TextChanged += new EventHandler(DtpAttendanceTime_TextChanged);

                FnBindGrid();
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
                EmployeeSearchView frm = new EmployeeSearchView(e.KeyChar.ToString(), 1, 1, DateTime.Now, 0,0);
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
        void DtpAttendanceTime_TextChanged(object sender, EventArgs e)
        {
            try
            {
                EmployeeAttendanceDTL dTL = (EmployeeAttendanceDTL)gvEmpAttendance.CurrentRow.DataBoundItem;
                if (dTL != null)
                    dTL.AttendanceTime = dtpAttendanceTime.Value;
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void gvEmpAttendance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void gvEmpAttendance_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                e.Cancel = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void gvEmpAttendance_ColumnWidthChanged(object sender, DataGridViewColumnEventArgs e)
        {
            try
            {
                dtpAttendanceTime.Visible = false;
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void gvEmpAttendance_Scroll(object sender, ScrollEventArgs e)
        {
            try
            {
                dtpAttendanceTime.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbLeaveMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLeaveMode.SelectedValue.ToInt32() == (int)ENMVLeaveMode.FullDay)
            {
                txtOverTime.Text = "";
                bsrcEmpAttendance.DataSource = null;
                txtOverTime.Enabled = gvEmpAttendance.Enabled = false;
            }
            else
            {
                txtOverTime.Enabled = gvEmpAttendance.Enabled = true;
            }
        }
        private void gvEmpAttendance_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex != -1 && gvEmpAttendance.Columns[e.ColumnIndex].Name == "ColAttendanceTime")
                {
                    _rectangle = gvEmpAttendance.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                    dtpAttendanceTime.Size = new Size(_rectangle.Width, _rectangle.Height);
                    dtpAttendanceTime.Location = new Point(_rectangle.X, _rectangle.Y);
                    dtpAttendanceTime.Visible = true;
                    EmployeeAttendanceDTL dTL = (EmployeeAttendanceDTL)gvEmpAttendance.CurrentRow.DataBoundItem;
                    if (dTL != null )
                    {                        
                        if (dTL.AttendanceTime == null)
                            dTL.AttendanceTime = dtAttandanceDate.Value;
                        dtpAttendanceTime.Value = dTL.AttendanceTime.Value;
                        dtpAttendanceTime.Focus();
                    }                    
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void gvEmpAttendance_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1 && gvEmpAttendance.Columns[e.ColumnIndex].Name == "ColAttendanceTime")
            {
                dtpAttendanceTime.Visible = false;
            }
        }
        private void btnLieveRequest_Click(object sender, EventArgs e)
        {
            LeaveRequestAttendanceMappingView view = new LeaveRequestAttendanceMappingView(db, m_EmployeeAttendance, dtAttandanceDate.Value.Date);
            if (view.ShowDialog() == DialogResult.OK)
            {
                if (view.SelectedLeaveRequestHDR != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == view.SelectedLeaveRequestHDR.FK_EmployeeID).SingleOrDefault();
                    if (employee != null)
                    {
                        txtName.Text = employee.Name;
                        txtName.Tag = employee.id;
                        cmbLeaveType.SelectedValue = view.SelectedLeaveRequestHDR.FK_LeaveTypeID;
                        txtName.Enabled = false;
                        cmbLeaveType.Enabled = false;
                        m_EmployeeAttendance.FK_LeaveRequestHDR = view.SelectedLeaveRequestHDR.id;
                        lblLeaveVoucherNo.Visible = true;
                        lblLeaveVoucherNo.Text = MessageKeys.MsgLeaveVoucherNo + " : " + view.SelectedLeaveRequestHDR.VoucherNo;
                    }
                    else
                    {
                        lblLeaveVoucherNo.Text = "";
                        lblLeaveVoucherNo.Visible = false;
                    }
                }
            }
        }
        #endregion

        #region Framework events
        private void AttendanceView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void AttendanceView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulatEmployeeAttendances();
                PopulateCombos();
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(65, 0);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void AttendanceView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                FnClearAll();
                PopulatEmployeeAttendances();
                PopulateCombos();
                LoadSettings();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool AttendanceView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEnterEmployeeName);
                    txtName.Focus();
                    return false;
                }
                if (cmbLeaveType.Text.Trim()== string.Empty)
                {
                    errProvider.SetError(cmbLeaveType, MessageKeys.MsgLeaveTypeMustBeChosen);
                    cmbLeaveType.Focus();
                    return false;
                }
                if (cmbLeaveMode.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbLeaveMode, MessageKeys.MsgChooseLeaveMode);
                    cmbLeaveMode.Focus();
                    return false;
                }
                int entEmployeeID = txtName.Tag.ToInt32();
                int entYear = dtAttandanceDate.Value.Year;
                DateTime entDate = dtAttandanceDate.Value.ToBegin();
                EmployeeAttendanceHDR entAttendance = db.EmployeeAttendanceHDRs.Where(x => 
                                        x.FK_EmployeeID == entEmployeeID 
                                        && x.AttendanceDate == entDate 
                                        && (x.Cancelled ?? false) == false
                                        && (x.Sanctioned ?? true) == true)
                                        .SingleOrDefault();
                if (entAttendance != null && m_EmployeeAttendance.id != entAttendance.id)
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsForThisEmployeeInTheCurrenctPeriod);
                    return false;
                }
                if (cmbLeaveType.SelectedValue.ToInt32() == (int)ENMVLeaveType.CasualLeave)
                {
                    EmployeeLeaveHDR entLeaveOpening = db.EmployeeLeaveHDRs.Where(x => 
                                                            x.FK_EmployeeID == entEmployeeID 
                                                            && x.LeaveYear == entYear 
                                                            && (x.Cancelled ?? false) == false
                                                            && (x.Sanctioned ?? true) == true)
                                                            .SingleOrDefault();
                    if (entLeaveOpening != null)
                    {
                        entLeaveOpening.ConsumedLeave = db.EmployeeAttendanceHDRs.Where(x =>
                                                           x.FK_EmployeeID == entEmployeeID
                                                           && x.FK_LeaveType == (int)ENMVLeaveType.CasualLeave
                                                           && x.AttendanceDate.Value.Year == entYear
                                                           && (x.Cancelled ?? false) == false
                                                           && (x.Sanctioned ?? true) == true
                                                           && x.id != m_EmployeeAttendance.id).Count();
                        entLeaveOpening.Balance = entLeaveOpening.LeaveOpening + entLeaveOpening.Compensatoryoff
                                                    + entLeaveOpening.PreviousYear - entLeaveOpening.ConsumedLeave
                                                    - entLeaveOpening.Encash;
                        if (entLeaveOpening.Balance < 1)
                        {
                            atMessageBox.Show(MessageKeys.MsgAllowedCausalLeaveForThisYearIsAlreadyOver);
                            return false;
                        }                    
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
        private bool AttendanceView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region EMP Attendance Header
                m_EmployeeAttendance.ContextID = iContextID;
                m_EmployeeAttendance.LocationID = GlobalFunctions.LoginLocationID;
                m_EmployeeAttendance.LoginUserID = GlobalFunctions.LoginUserID;
                m_EmployeeAttendance.AttendanceDate = dtAttandanceDate.Value.ToBegin();
                m_EmployeeAttendance.FK_EmployeeID = txtName.Tag.ToInt32();
                m_EmployeeAttendance.OverTime = txtOverTime.Value;
                m_EmployeeAttendance.Sanctioned = true;
                m_EmployeeAttendance.Cancelled = false;
                m_EmployeeAttendance.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                if (cmbLeaveType.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_EmployeeAttendance.FK_LeaveType = cmbLeaveType.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_EmployeeAttendance.FK_LeaveType = null;
                }
                if (cmbLeaveMode.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_EmployeeAttendance.FK_LeaveMode = cmbLeaveMode.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_EmployeeAttendance.FK_LeaveMode = null;
                }

                #endregion

                #region EMP Attendance Details

                #region Removing Deleted Attendance Details
                var deletedAttItems = entEmployeeAttendanceDtlOld.Where(a => !entEmployeeAttendanceDtl.Any(b => a.id == b.id));
                foreach (var deletedItem in deletedAttItems)
                {
                    EmployeeAttendanceDTL delItem = entEmployeeAttendanceDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.EmployeeAttendanceDTLs.DeleteObject(delItem);
                    entEmployeeAttendanceDtl.Remove(delItem);
                }
                #endregion

                foreach (EmployeeAttendanceDTL attendanceDTL in bsrcEmpAttendance.List)
                {
                    if (attendanceDTL.FK_ShiftID > 0 && attendanceDTL.FK_AttendanceTypeID > 0 && attendanceDTL.AttendanceTime != null)
                    {
                        attendanceDTL.ContextID = iContextID;
                        attendanceDTL.LocationID = GlobalFunctions.LoginLocationID;
                        attendanceDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        attendanceDTL.FK_AttendanceHDRID = m_EmployeeAttendance.id;
                        if (!db.EmployeeAttendanceDTLs.Any(x => x.id == attendanceDTL.id))
                        {
                            db.EmployeeAttendanceDTLs.AddObject(attendanceDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(attendanceDTL, EntityState.Modified);
                        }
                    }
                }
                #endregion

                if (NewRecord)
                {
                    db.EmployeeAttendanceHDRs.AddObject(m_EmployeeAttendance);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_EmployeeAttendance, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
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
        private bool AttendanceView_atAfterSave(object source)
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
        private void AttendanceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mEmployee = m_EmployeeAttendances.Select(x => new { x.id, Emp_name = x.TB_ADM_Employee.Name, Attendance_Date = x.AttendanceDate }).OrderByDescending(x => x.id);
                e.SearchEntityList = mEmployee;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
            }
        }
        private bool AttendanceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mEmpAttendance = new { id = 0, Emp_name = string.Empty, Attendance_Date = new DateTime?() };
                    ReLoadData(e.GetSelectedEntity().Cast(mEmpAttendance).id);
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
            m_EmployeeAttendance = db.EmployeeAttendanceHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (m_EmployeeAttendance != null)
            {
                Employee employee = db.Employees.Where(x => x.id == m_EmployeeAttendance.FK_EmployeeID).FirstOrDefault();
                

                entEmployeeAttendanceDtl = db.EmployeeAttendanceDTLs.Where(x => x.FK_AttendanceHDRID == m_EmployeeAttendance.id).OrderBy(x => x.AttendanceTime).ToList();
                entEmployeeAttendanceDtlOld = new List<EmployeeAttendanceDTL>(entEmployeeAttendanceDtl);

                dtAttandanceDate.Value = m_EmployeeAttendance.AttendanceDate.ToDateTime();
                txtName.Tag = employee.id;
                txtName.Text = employee.Name;
                cmbLeaveType.SelectedValue = m_EmployeeAttendance.FK_LeaveType.ToString2().ToInt32();
                cmbLeaveMode.SelectedValue = m_EmployeeAttendance.FK_LeaveMode.ToString2().ToInt32();
                txtOverTime.Value = (m_EmployeeAttendance.OverTime ?? 0);
                if (m_EmployeeAttendance.Cancelled.toBool())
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
                if (m_EmployeeAttendance.FK_LeaveRequestHDR != null)
                {
                    int LeaveID = m_EmployeeAttendance.FK_LeaveRequestHDR.ToInt32();
                    string LeaveVno = db.LeaveRequestHDRs.Where(x => x.id == LeaveID).Select(x => x.VoucherNo).SingleOrDefault();
                    lblLeaveVoucherNo.Visible = true;
                    lblLeaveVoucherNo.Text = MessageKeys.MsgLeaveVoucherNo + " : " + LeaveVno;
                }
                else
                {
                    lblLeaveVoucherNo.Visible = false;
                    lblLeaveVoucherNo.Text = "";
                }
                FnBindGrid();
            }
        }
        private void AttendanceView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool AttendanceView_atPrint(object source)
        {
            if (m_EmployeeAttendance.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Attendance", m_EmployeeAttendance.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool AttendanceView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_EmployeeAttendance.Cancelled = true;
                    db.ObjectStateManager.ChangeObjectState(m_EmployeeAttendance, System.Data.EntityState.Modified);
                }
                else
                {
                    foreach (EmployeeAttendanceDTL employeeAttendanceDTL in entEmployeeAttendanceDtl)
                    {
                        db.DeleteObject(employeeAttendanceDTL);
                    }
                    db.DeleteObject(m_EmployeeAttendance);
                }
                db.SaveChanges();
                PopulatEmployeeAttendances();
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
        private void AttendanceView_atAfterDelete(object source)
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
