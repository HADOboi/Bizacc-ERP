using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ADM;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
namespace atACC.ADM.Masters
{
    public partial class UserRoleView : SearchFormBase2
    {
        #region Constructor
        public UserRoleView()
        {
            InitializeComponent();
            iContextID = 45;
        }
        #endregion

        #region Public Properties
        public int parentRoleID;// For Loading From Other UI
        public UserRole CreatedRole { get; set; }
        #endregion

        #region Private Variables
        UserRole m_UserRole;
        List<UserRole>m_UserRoles;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion 

        #region Populate Events
        public void PopulateUserRole()
        {
            try
            {
                LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
                if (loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
                {
                    m_UserRoles = db.UserRoles
                        //.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                       // .ToList()
                        .Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                        ).OrderBy(x => x.RoleName).ToList();
                }
                else if (loginUser.FK_RoleID == (int)ENUserRole.Administrators)
                {
                    m_UserRoles = db.UserRoles
                      //  .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                      //  .ToList()
                        .Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                        && x.id != (int)ENUserRole.PowerUsers
                        ).OrderBy(x => x.RoleName).ToList();
                }
                else
                {
                    m_UserRoles = db.UserRoles
                       // .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                      //  .ToList()
                        .Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                        && x.id != (int)ENUserRole.PowerUsers
                        && x.id != (int)ENUserRole.Administrators
                        ).OrderBy(x => x.RoleName).ToList();
                }

                cmbParRole.DataSource = m_UserRoles;
                cmbParRole.DisplayMember = "RoleName";
                cmbParRole.ValueMember = "id";
                cmbParRole.SelectedIndex = -1;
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
                tooltip.SetToolTip(txtUserRole, MessageKeys.MsgEnterUserRole);
                tooltip.SetToolTip(cmbParRole, MessageKeys.MsgChoose+" "+MessageKeys.MsgParentRole);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void cmbParRole_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void UserRoleView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_UserRole = new UserRole();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void UserRoleView_atAfterInitialise()
        {
            try
            {
                txtUserRole.Focus();
                lblAdminRole.Visible = false;
                ShowToolTip();
                PopulateUserRole();
                if (parentRoleID != 0)
                {
                    cmbParRole.SelectedValue = parentRoleID;
                    cmbParRole.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void UserRoleView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_UserRole = new UserRole();
                txtUserRole.Focus();
                lblAdminRole.Visible = false;
                DeleteButton.Visible = true;
                SaveButton.Visible = true;
                PopulateUserRole();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool UserRoleView_atValidate(object source)
        {
            try
            {
                if (m_UserRole.id == 1)
                {
                    if (txtUserRole.Text.Trim() == "") { errProvider.SetError(txtUserRole, MessageKeys.MsgUserRoleMustBeEntered); return false; }
                }
                else
                {
                    if (txtUserRole.Text.Trim() == "") { errProvider.SetError(txtUserRole, MessageKeys.MsgUserRoleMustBeEntered); return false; }
                    if (cmbParRole.Text.Trim() == "") { errProvider.SetError(cmbParRole, MessageKeys.MsgParentRoleMustBeSelected); return false; }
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
        private bool UserRoleView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_UserRole = new UserRole();
                }
                m_UserRole.ContextID = iContextID;
                m_UserRole.LocationID = GlobalFunctions.LoginLocationID;
                m_UserRole.LoginUserID = GlobalFunctions.LoginUserID;
                m_UserRole.RoleName = txtUserRole.Text;
                m_UserRole.FK_ParentRole = cmbParRole.SelectedValue.ToString().ToInt32();
                if (NewRecord)
                {
                    db.UserRoles.AddObject(m_UserRole);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_UserRole, EntityState.Modified);
                }
                db.SaveChanges();
                CreatedRole = m_UserRole;
                if (FromOtherForm) DialogResult = DialogResult.OK;
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_RoleName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgUserRole + " (" + txtUserRole.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtUserRole.Focus();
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
        private bool UserRoleView_atAfterSave(object source)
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
        private void UserRoleView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vUserRole = m_UserRoles.Select(x => new { id = x.id, UserRole = x.RoleName, ParentRole = x.FK_ParentRole }).OrderByDescending(x => x.id);
                e.SearchEntityList = vUserRole;
                PopulateUserRole();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                PopulateUserRole();
                m_UserRole = db.UserRoles.Where(x => x.id == ID).SingleOrDefault();
                if (m_UserRole != null)
                {
                    txtUserRole.Text = m_UserRole.RoleName;
                    cmbParRole.SelectedValue = m_UserRole.FK_ParentRole;
                }
                if (m_UserRole.id == (int)ENUserRole.BuiltinAdmin || m_UserRole.id == (int)ENUserRole.Administrators || m_UserRole.id == (int)ENUserRole.PowerUsers)
                {
                    lblAdminRole.Visible = true;
                    DeleteButton.Visible = false;
                    SaveButton.Visible = false;
                }
                else
                {
                    DeleteButton.Visible = true;
                    SaveButton.Visible = true;
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool UserRoleView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vUserRole = new { id = 0, UserRole = "", ParentRole = 0 };
                    ReLoadData(e.GetSelectedEntity().Cast(vUserRole).id);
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
        private void UserRoleView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtUserRole.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool UserRoleView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (m_UserRole.id > 1)
                {
                    db.DeleteObject(m_UserRole);
                    db.SaveChanges();
                }
                else
                {
                    lblAdminRole.Visible = true;
                    atMessageBox.Show(MessageKeys.MsgAdministratorRoleCouldNotBeDeleted);
                    return false;
                }
                PopulateUserRole();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void UserRoleView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}
