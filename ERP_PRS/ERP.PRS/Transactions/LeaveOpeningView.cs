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
    public partial class LeaveOpeningView : SearchFormBase2
    {
        #region Private Varibales
        private EmployeeLeaveHDR m_LeaveOpeningView;
        private List<EmployeeLeaveHDR> m_LeaveOpeningViews;
        private atACCContextEntities db;
        private CommonLibClasses objLib;
        private ToolTip tooltip;
        #endregion Private Varibales

        #region Constructors
        public LeaveOpeningView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_LeaveOpeningView);
        }
        #endregion Constructors

        #region Populate Events
        public void PopulateLeaveOpening()
        {
            try
            {
                m_LeaveOpeningViews = db.EmployeeLeaveHDRs.Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadConsumedAndEncashLeave(int iEmpID)
        {
            txtConsumedLeave.Value = db.EmployeeAttendanceHDRs.Where(x =>
                       x.FK_EmployeeID == iEmpID
                       && x.FK_LeaveType == (int)ENMVLeaveType.CasualLeave
                       && x.AttendanceDate.Value.Year == dtYear.Value.Year
                       && x.Sanctioned == true && x.Cancelled == false).Count();
            CalculateBalance();
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(txtLeaveOpening, MessageKeys.MsgEnterLeaveOpening);
                tooltip.SetToolTip(txtCompensatoryOff, MessageKeys.MsgEnterCompensatoryOff);
                tooltip.SetToolTip(txtPreviousYear, MessageKeys.MsgEnterPreviousYear);
                tooltip.SetToolTip(txtConsumedLeave, MessageKeys.MsgEnterConsumedLeave);
                tooltip.SetToolTip(txtEncash, MessageKeys.MsgEnterEncash);
                tooltip.SetToolTip(dtYear, MessageKeys.MsgChooseYear);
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
                txtLeaveOpening.Format = m_NumberFormat;
                txtCompensatoryOff.Format = m_NumberFormat;
                txtPreviousYear.Format = m_NumberFormat;
                txtConsumedLeave.Format = m_NumberFormat;
                txtEncash.Format = m_NumberFormat;
                txtBalance.Format = m_NumberFormat;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                lblCancelledStatus.Visible = false;
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                SaveButton.Visible = EditButton.Visible = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DisableControls()
        {
            txtConsumedLeave.Enabled = txtBalance.Enabled = false;
        }
        private void FnClearAll()
        {
            try
            {
                DisableControls();
                objLib = new CommonLibClasses();
                m_LeaveOpeningView = new EmployeeLeaveHDR();
                dtYear.Value = DateTime.Now;
                txtName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion Populate Events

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
                    LoadConsumedAndEncashLeave(frm.SelectedEmployeeID);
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
        private void txtEncash_KeyDown(object sender, KeyEventArgs e)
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
        public void CalculateBalance()
        {
            try
            {
                decimal LeaveOp = 0, CompOff = 0, PreYear = 0, EnCash = 0, ConsLeave = 0, Balance = 0;

                decimal.TryParse(txtLeaveOpening.Text, out LeaveOp);
                decimal.TryParse(txtCompensatoryOff.Text, out CompOff);
                decimal.TryParse(txtPreviousYear.Text, out PreYear);
                decimal.TryParse(txtEncash.Text, out EnCash);
                decimal.TryParse(txtConsumedLeave.Text, out ConsLeave);
                Balance = (LeaveOp + CompOff + PreYear) - (ConsLeave + EnCash);
                txtBalance.Value = Balance;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLeaveOpening_TextChanged(object sender, EventArgs e)
        {
            try
            {
                CalculateBalance();
            }
            catch
            {
            }
        }
        private void dtpYear_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                    txtLeaveOpening.Focus();
                e.Handled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion Form Events

        #region Framework events
        private void LeaveOpeningView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_LeaveOpeningView = new EmployeeLeaveHDR();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void LeaveOpeningView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateLeaveOpening();
                dtYear.Format = DateTimePickerFormat.Custom;
                dtYear.CustomFormat = "yyyy";
                dtYear.ShowUpDown = true;
                FnClearAll();
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(50, 0);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void LeaveOpeningView_atNewClick(object source)
        {
            try
            {
                m_LeaveOpeningView = new EmployeeLeaveHDR();
                db = atContext.CreateContext();                
                ShowToolTip();
                PopulateLeaveOpening();
                LoadSettings();
                FnClearAll();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LeaveOpeningView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgEnterEmployeeName);
                    txtName.Focus();
                    return false;
                }
                if (txtLeaveOpening.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeaveOpening, MessageKeys.MsgLeaveOpeningMustBeEntered);
                    txtLeaveOpening.Focus();
                    return false;
                }
                if (txtCompensatoryOff.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtCompensatoryOff, MessageKeys.MsgCompensatoryOffMustBeEntered);
                    txtCompensatoryOff.Focus();
                    return false;
                }
                if (txtPreviousYear.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtPreviousYear, MessageKeys.MsgPreviousYearMustBeEntered);
                    txtPreviousYear.Focus();
                    return false;
                }
                if (txtConsumedLeave.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtConsumedLeave, MessageKeys.MsgConsumedLeaveMustBeEntered);
                    txtConsumedLeave.Focus();
                    return false;
                }
                if (txtEncash.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtEncash, MessageKeys.MsgEncashMustBeEntered);
                    txtEncash.Focus();
                    return false;
                }
                int entEmployeeID = txtName.Tag.ToInt32();
                int entYear = dtYear.Value.Year.ToInt32();
                EmployeeLeaveHDR entLeaveRecord = db.EmployeeLeaveHDRs.Where(x => x.FK_EmployeeID == entEmployeeID && x.LeaveYear == entYear && x.Cancelled == false).SingleOrDefault();
                if (entLeaveRecord != null && m_LeaveOpeningView.id != entLeaveRecord.id)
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
        private bool LeaveOpeningView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_LeaveOpeningView = new EmployeeLeaveHDR();
                }
                m_LeaveOpeningView.ContextID = iContextID;
                m_LeaveOpeningView.LocationID = GlobalFunctions.LoginLocationID;
                m_LeaveOpeningView.LoginUserID = GlobalFunctions.LoginUserID;
                m_LeaveOpeningView.FK_EmployeeID = txtName.Tag.ToInt32();
                m_LeaveOpeningView.LeaveYear = dtYear.Value.Year.ToInt32();
                m_LeaveOpeningView.LeaveOpening = txtLeaveOpening.Text.ToDecimal();
                m_LeaveOpeningView.Compensatoryoff = txtCompensatoryOff.Text.ToDecimal();
                m_LeaveOpeningView.PreviousYear = txtPreviousYear.Text.ToDecimal();
                m_LeaveOpeningView.ConsumedLeave = txtConsumedLeave.Text.ToDecimal();
                m_LeaveOpeningView.Encash = txtEncash.Text.ToDecimal();
                m_LeaveOpeningView.Balance = txtBalance.Text.ToDecimal();
                m_LeaveOpeningView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_LeaveOpeningView.Sanctioned = true;
                m_LeaveOpeningView.Cancelled = false;
                if (NewRecord)
                {
                    db.EmployeeLeaveHDRs.AddObject(m_LeaveOpeningView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_LeaveOpeningView, EntityState.Modified);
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
        private bool LeaveOpeningView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateLeaveOpening();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void LeaveOpeningView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_LeaveOpeningViews.Select(x => new { x.id, EmployeeName = x.TB_ADM_Employee.Name ,Year = x.LeaveYear.ToString2()}).OrderByDescending(x => x.id);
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
                m_LeaveOpeningView = db.EmployeeLeaveHDRs.Where(x => x.id == id).SingleOrDefault();
                if (m_LeaveOpeningView != null)
                {
                    Employee employee = db.Employees.Where(x => x.id == m_LeaveOpeningView.FK_EmployeeID).FirstOrDefault();
                    txtName.Tag = employee.id;
                    txtName.Text = employee.Name;
                    DateTime DDate = new DateTime(m_LeaveOpeningView.LeaveYear.toInt32(), 1, 1);
                    dtYear.Value = DDate;
                    txtLeaveOpening.Value = m_LeaveOpeningView.LeaveOpening.Value;
                    txtCompensatoryOff.Value = m_LeaveOpeningView.Compensatoryoff.Value;
                    txtPreviousYear.Value = m_LeaveOpeningView.PreviousYear.Value;
                    txtEncash.Value = m_LeaveOpeningView.Encash.Value;

                    LoadConsumedAndEncashLeave(employee.id);

                    if (m_LeaveOpeningView.Cancelled.toBool())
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
        private bool LeaveOpeningView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLeaveOpening = new { id = 0, EmployeeName = string.Empty, Year  = string.Empty};
                    ReLoadData(e.GetSelectedEntity().Cast(vLeaveOpening).id);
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
        private void LeaveOpeningView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                DisableControls();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool LeaveOpeningView_atPrint(object source)
        {
            if (m_LeaveOpeningView.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgNothingToPrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Payroll Leave Opening", m_LeaveOpeningView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        private bool LeaveOpeningView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    m_LeaveOpeningView.Cancelled = true;
                    db.ObjectStateManager.ChangeObjectState(m_LeaveOpeningView, System.Data.EntityState.Modified);
                }
                else
                {
                    db.EmployeeLeaveHDRs.DeleteObject(m_LeaveOpeningView);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LeaveOpeningView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateLeaveOpening();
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