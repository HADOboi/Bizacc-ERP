using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;

namespace atACC.Payroll
{
    public partial class DepartmentView : SearchFormBase2
    {
        #region Constructor
        public DepartmentView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_DepartmentView);
        }
        #endregion

        #region Private Variable
        Department m_Department;
        List<Department> m_Departments;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateDepartment()
        {
            try
            {
                m_Departments = db.Departments.ToList();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Department, 0, 0, txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                Department department = db.Departments.Where(x => x.Code == txtCode.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (department != null && txtCode.IsTextChanged())
                {
                    ReLoadData(department.id);
                    onPopulate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_KeyDown(object sender, KeyEventArgs e)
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
        private void DepartmentView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                CommonLibClasses objLib = new CommonLibClasses();
                m_Department = new Department();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void DepartmentView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                ShowToolTip();
                PopulateDepartment();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void DepartmentView_atNewClick(object source)
        {
            try
            {
                m_Department = new Department();
                db = atContext.CreateContext();
                txtCode.Focus();
                ShowToolTip();
                PopulateDepartment();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
            }
        }
        private bool DepartmentView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim()== string.Empty)
                {
                    errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered);
                    txtCode.Focus();
                    return false;
                }
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered);
                    txtName.Focus();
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
        private bool DepartmentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Department = new Department();
                }
                m_Department.ContextID = iContextID;
                m_Department.LocationID = GlobalFunctions.LoginLocationID;
                m_Department.LoginUserID = GlobalFunctions.LoginUserID;
                m_Department.Code = txtCode.Text;
                m_Department.Name = txtName.Text;
                if (NewRecord)
                {
                    db.Departments.AddObject(m_Department);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Department, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_DepartmentCode"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " " +MessageKeys.MsgDepartment + " (" + txtCode.Text + ") "
                        + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                    txtCode.Focus();
                    return false;
                }
                if (updEx.InnerException != null && updEx.InnerException.Message.Contains("UC_DepartmentName"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " " + MessageKeys.MsgDepartment + " (" + txtCode.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtCode.Focus();
                    return false;
                }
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
        private bool DepartmentView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateDepartment();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void DepartmentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_Departments.Select(x => new { x.id, x.Code, x.Name }).OrderByDescending(x => x.id);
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
                m_Department = db.Departments.Where(x => x.id == id).SingleOrDefault();
                if (m_Department != null)
                {
                    txtCode.Text = m_Department.Code;
                    txtName.Text = m_Department.Name;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool DepartmentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vDepartment = new { id = 0, Code = string.Empty, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vDepartment).id);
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
        private void DepartmentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool DepartmentView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.Departments.DeleteObject(m_Department);
                db.SaveChanges();
                PopulateDepartment();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void DepartmentView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
            }
        }
        #endregion
    }
}
