using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ADM;
using atACC.ADM.Masters.SubForms;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
namespace atACC.ADM.Masters
{
    public partial class LoginUserView : SearchFormBase2
    {
        #region Constructor
        public LoginUserView()
        {
            InitializeComponent();
            iContextID = 46;
        }
        #endregion

        #region Private variables
        LoginUser m_Loginuser;
        List<LoginUser> m_LoginUsers;
        List<UserRole> m_UserRoles;
        atACCContextEntities db;
        ToolTip tooltip;
        List<MenuDetail> m_MenuDetails;
        List<LoginUserProductGroupMapp> entUserProductGroup;
        List<LoginUserProductGroupMapp> entOldUserProductGroup;
        List<LoginUserAccountGroupMapp> entUserAccountGroup;
        List<LoginUserAccountGroupMapp> entOldUserAccountGroup;

        #endregion 

        #region Public Properties
        public int CurrentRole;// For Loading From Other UI
        public LoginUser CurrentUser { get; set; }
        #endregion

        #region Populate Events
        public void PopulateLoginUser()
        {
            try
            {
                m_LoginUsers = db.LoginUsers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x=>x.UserName).ToList();
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void PopulateUserRole()
        {
            try
            {
                cmbUserRole.DataSource = null;
                cmbUserRole.DataSource = m_UserRoles;
                cmbUserRole.DisplayMember = "RoleName";
                cmbUserRole.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateEmployees()
        {
            try
            {
                int _SelectedUserRole = cmbUserRole.SelectedValue.ToString2().ToInt32();
                cmbEmployee.DataSource = db.Employees.Where(x => x.FK_UserRoleID == _SelectedUserRole).OrderBy(x => x.Name).ToList();
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSanctionLevel()
        {
            List<MasterValue> masterValues = new List<MasterValue>();
            for (int i = 0; i <= GlobalFunctions.strSanctioningLevelLimit.ToInt16(); i++)
            {
                masterValues.Add(new MasterValue { id = i, Name = "Level " + i.ToString() });
            }
            cmbSanctionLevel.DataSource = masterValues;
            cmbSanctionLevel.DisplayMember = "Name";
            cmbSanctionLevel.ValueMember = "id";
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtUserName, MessageKeys.MsgEnterUserName);
                tooltip.SetToolTip(txtPassword, MessageKeys.MsgEnterPassword);
                tooltip.SetToolTip(cmbUserRole, MessageKeys.MsgChooseUserRole);
                tooltip.SetToolTip(cmbEmployee, MessageKeys.MsgChooseEmployee);
                tooltip.SetToolTip(btnNewEmployee, MessageKeys.MsgCreateNew + " " + MessageKeys.MsgEmployee);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void btnNewUserRole_Click(object sender, EventArgs e)
        {
            MenuDetail md = db.MenuDetails.Where(x=> x.id == (int)EnContextID.ADM_UserRole).SingleOrDefault();
            if(md != null)
            {
                GlobalFunctions.ActivateDialog(md);
                PopulateUserRoleEntity();
                PopulateUserRole();
            }            
        }
        private void cmbUserRole_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateEmployees();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                EmployeeView frm = new EmployeeView(true);
                frm.CurrentUserRole = cmbUserRole.SelectedValue.ToString2().ToInt32();
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateEmployees();
                        cmbEmployee.SelectedValue = frm.CurrentEmployee.id;
                        txtUserName.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (lblAdminRole.Visible && e.Shift == false && e.KeyCode == Keys.Return)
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
        private void radActive_KeyDown(object sender, KeyEventArgs e)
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
        private void radInactive_KeyDown(object sender, KeyEventArgs e)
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
        private void btnProductGroupMapping_Click(object sender, EventArgs e)
        {
            UserProductGroupMappView frm = new UserProductGroupMappView(txtUserName.Text, entUserProductGroup);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entUserProductGroup = frm.entUserProductGroup;
            }
        }
        #endregion

        #region Framework Events
        private void LoginUserView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Loginuser = new LoginUser();
                entUserProductGroup = new List<LoginUserProductGroupMapp>();
                entOldUserProductGroup = new List<LoginUserProductGroupMapp>();
                entUserAccountGroup = new List<LoginUserAccountGroupMapp>();
                entOldUserAccountGroup = new List<LoginUserAccountGroupMapp>();
                PopulateUserRoleEntity();
                PopulateSanctionLevel();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;

                lblSanctionLevel.Visible = cmbSanctionLevel.Visible = 
                    GlobalFunctions.blnMultiSanctioningLevelPurchaseEstimation || GlobalFunctions.blnMultiSanctioningLevelPurchaseOrder;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }

        private void PopulateUserRoleEntity()
        {
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
            {
                m_UserRoles = db.UserRoles.Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                    ).OrderBy(x => x.RoleName).ToList();
            }
            else if (loginUser.FK_RoleID == (int)ENUserRole.Administrators)
            {
                m_UserRoles = db.UserRoles.Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                    && x.id != (int)ENUserRole.PowerUsers
                    && x.id != (int)ENUserRole.Administrators
                    ).OrderBy(x => x.RoleName).ToList();
            }
            else
            {
                m_UserRoles = db.UserRoles.Where(x => x.id != (int)ENUserRole.BuiltinAdmin
                    && x.id != (int)ENUserRole.PowerUsers
                    && x.id != (int)ENUserRole.Administrators
                    ).OrderBy(x => x.RoleName).ToList();
            }
        }

        private void LoginUserView_atAfterInitialise()
        {
            try
            {
                txtUserName.Focus();
                radActive.Checked = true;
                ShowToolTip();
                PopulateLoginUser();
                PopulateUserRole();
                if (CurrentRole != 0)
                {
                    cmbUserRole.SelectedValue = CurrentRole;
                    cmbUserRole.Enabled = false;
                }
                btnProductGroupMapping.Visible = GlobalFunctions.blnLoginUserWiseProductGroup;
                btnAccountGroupMapping.Visible = GlobalFunctions.blnLoginUserWiseAccountGroup;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void LoginUserView_atNewClick(object source)
        {
            try
            {
                m_Loginuser = new LoginUser();
                db = atContext.CreateContext();
                txtUserName.Focus();
                radActive.Checked = true;
                lblAdminRole.Visible = false;
                SaveButton.Visible = true;
                entUserProductGroup = new List<LoginUserProductGroupMapp>();
                entOldUserProductGroup = new List<LoginUserProductGroupMapp>();
                entUserAccountGroup = new List<LoginUserAccountGroupMapp>();
                entOldUserAccountGroup = new List<LoginUserAccountGroupMapp>();
                PopulateLoginUser();
                PopulateUserRole();
                lblMandatory3.Enabled = lblUserRole.Enabled = cmbUserRole.Enabled = true;
                lblMandatory4.Enabled = lblEmployee.Enabled = cmbEmployee.Enabled = btnNewEmployee.Enabled = true;
                lblStatus.Enabled = radActive.Enabled = radInactive.Enabled = true;
                chksupervisor.Checked = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LoginUserView_atValidate(object source)
        {
            try
            {
                if (txtUserName.Text.Trim() == "") { errProvider.SetError(txtUserName, MessageKeys.MsgLoginNameMustBeEntered); txtUserName.Focus(); return false; }
                if (txtPassword.Text.Trim() == "") { errProvider.SetError(txtPassword, MessageKeys.MsgPasswordMustBeEntered); txtPassword.Focus(); return false; }
                if (lblAdminRole.Visible == false && m_Loginuser.id != (int)ENLoginUser.Admin)
                {
                    if (cmbUserRole.Text.Trim() == "") { errProvider.SetError(cmbUserRole, MessageKeys.MsgUserRoleMustBeChosen); cmbUserRole.Focus(); return false; }
                    if (cmbEmployee.Text.Trim() == "") { errProvider.SetError(cmbEmployee, MessageKeys.MsgEmployeeMustBeChosen); cmbEmployee.Focus(); return false; }
                }
                if(txtPinNumber.Value != 0 && txtPinNumber.Text.Trim() != string.Empty)
                {
                    LoginUser _DuplPassword = db.LoginUsers.Where(x => x.PINNumber == txtPinNumber.Value && x.id != m_Loginuser.id).SingleOrDefault();
                    if (_DuplPassword != null)
                    {
                        errProvider.SetError(txtPinNumber, MessageKeys.MsgDuplicateValuesNotAllowed);
                        txtPinNumber.Focus();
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
        private bool LoginUserView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Loginuser = new LoginUser();
                }
                m_Loginuser.ContextID = iContextID;
                m_Loginuser.LocationID = GlobalFunctions.LoginLocationID;
                m_Loginuser.LoginUserID = GlobalFunctions.LoginUserID;
                m_Loginuser.UserName = txtUserName.Text;
                m_Loginuser.Password = PasswordEncryption.Encrypt(txtPassword.Text);
                m_Loginuser.PINNumber = txtPinNumber.Text.ToInt32();
                m_Loginuser.issupervisor = chksupervisor.Checked;
                if (cmbEmployee.SelectedValue != null)
                {
                    m_Loginuser.FK_EmployeeID = cmbEmployee.SelectedValue.ToString2().ToInt32();
                }
                if(cmbUserRole.SelectedValue!= null)
                {
                    m_Loginuser.FK_RoleID = cmbUserRole.SelectedValue.ToString2().ToInt32();
                }
                m_Loginuser.Status = radActive.Checked;
                m_Loginuser.SanctioningLevel = (short)cmbSanctionLevel.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    db.LoginUsers.AddObject(m_Loginuser);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Loginuser, EntityState.Modified);
                }
                #region Removing Deleted Mapp Items
                var a1 = entOldUserProductGroup.Select(x => new { id = x.id });
                var a2 = entUserProductGroup.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    LoginUserProductGroupMapp delItem = entOldUserProductGroup.Where(x => x.id == deletedItem.id).First();
                    db.LoginUserProductGroupMapps.DeleteObject(delItem);
                }
                #endregion
                foreach (LoginUserProductGroupMapp _mapp in entUserProductGroup)
                {
                    if(_mapp.FK_ProductGroupID!=null && _mapp.FK_ProductGroupID!=0)
                    {
                        if (db.LoginUserProductGroupMapps.Where(x => x.id == _mapp.id).ToList().Count == 0)
                        {
                            _mapp.FK_UserID = m_Loginuser.id;
                            db.LoginUserProductGroupMapps.AddObject(_mapp);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(_mapp, System.Data.EntityState.Modified);
                        }
                            
                    }
                }

                #region Removing Deleted Mapp Account Group
                var aa1 = entOldUserAccountGroup.Select(x => new { id = x.id });
                var aa2 = entUserAccountGroup.Select(y => new { id = y.id });
                var aDeletedItems = aa1.Except(aa2);
                foreach (var deletedItem in aDeletedItems)
                {
                    LoginUserAccountGroupMapp delItem = entOldUserAccountGroup.Where(x => x.id == deletedItem.id).First();
                    db.LoginUserAccountGroupMapps.DeleteObject(delItem);
                }
                #endregion
                foreach (LoginUserAccountGroupMapp _mapp in entUserAccountGroup)
                {
                    if (_mapp.FK_AccountGroupID != null && _mapp.FK_AccountGroupID != 0)
                    {
                        if (db.LoginUserAccountGroupMapps.Where(x => x.id == _mapp.id).ToList().Count == 0)
                        {
                            _mapp.FK_UserID = m_Loginuser.id;
                            db.LoginUserAccountGroupMapps.AddObject(_mapp);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(_mapp, System.Data.EntityState.Modified);
                        }

                    }
                }

                db.SaveChanges();
                CurrentUser = m_Loginuser;
                if (NewRecord)
                {
                    SaveLoginUserRights();
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                     if (updEx.InnerException.Message.Contains("UC_UserName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgUserName + " (" + txtUserName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtUserName.Focus();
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
        private void PopulateUserRoleMenuDetails(int iUserRoleID)
        {
            List<RoleAccessRights> entRoleAccessRights = new List<RoleAccessRights>();
            m_MenuDetails = new List<MenuDetail>();
            entRoleAccessRights = db.RoleAccessRights.Where(x => x.FK_UserRoleID == iUserRoleID).ToList();
            var menudetails = (
                from md in db.MenuDetails.ToList()
                join ar in entRoleAccessRights on md.id equals ar.FK_MenuContextID into mdr
                from m in mdr.DefaultIfEmpty()
                select new
                {
                    md,
                    MenuVisible = (m == null ? false : m.MenueVisible.toBool()),
                    EnableSave = (m == null ? false : m.EnableSave.toBool()),
                    EnableDelete = (m == null ? false : m.EnableDelete.toBool()),
                    EnablePrint = (m == null ? false : m.EnablePrint.toBool()),
                    EnableEdit = (m == null ? false : m.EnableEdit.toBool())
                }).ToList();
            menudetails.ForEach(x =>
            {
                x.md.MenuVisible = x.MenuVisible;
                if (!x.MenuVisible)
                {
                    x.md.EnableSave = false;
                    x.md.EnableEdit = false;
                    x.md.EnablePrint = false;
                    x.md.EnableDelete = false;
                }
                else
                {
                    x.md.EnableSave = x.EnableSave;
                    x.md.EnableEdit = x.EnableEdit;
                    x.md.EnablePrint = x.EnablePrint;
                    x.md.EnableDelete = x.EnableDelete;
                }
            });
            m_MenuDetails = menudetails.Select(x => x.md).ToList();
        }
        private void SaveLoginUserRights()
        {
            #region SaveNewRights
            db = atContext.CreateContext();
            PopulateUserRoleMenuDetails(CurrentUser.FK_RoleID.ToInt32());
            foreach (MenuDetail md in m_MenuDetails)
            {
                if (md.MenuVisible.toBool())
                {
                    MenuAccessRights Newrights = new MenuAccessRights();
                    Newrights.LocationID = GlobalFunctions.LoginLocationID;
                    Newrights.LoginUserID = GlobalFunctions.LoginUserID;
                    Newrights.FK_MenuContextID = md.id;
                    Newrights.FK_UserID = CurrentUser.id;
                    Newrights.MenueVisible = md.MenuVisible;
                    Newrights.EnableSave = md.EnableSave;
                    Newrights.EnableEdit = md.EnableEdit;
                    Newrights.EnableDelete = md.EnableDelete;
                    Newrights.EnablePrint = md.EnablePrint;
                    db.MenuAccessRights.AddObject(Newrights);
                }
            }
            db.SaveChanges();
            #endregion
        }
        private bool LoginUserView_atAfterSave(object source)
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
        private void LoginUserView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vLoginuser = m_LoginUsers.Select(x => new vLoginUser() { id = x.id, UserName = x.UserName, Employee = x.FK_EmployeeID, UserRole = x.FK_RoleID }).OrderByDescending(x => x.id);
                e.SearchEntityList = vLoginuser;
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
                m_Loginuser = db.LoginUsers.Where(x => x.id == ID).SingleOrDefault();
                if (m_Loginuser != null)
                {
                    if (m_Loginuser.id == (int)ENLoginUser.PowerUser)
                    {
                        SaveButton.Visible = EditButton.Visible = DeleteButton.Visible = false;
                        lblAdminRole.Visible = true;
                        atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                    }
                    else if (m_Loginuser.id == (int)ENLoginUser.Admin && GlobalFunctions.LoginUserID != (int)ENLoginUser.Admin)
                    {
                        SaveButton.Visible = EditButton.Visible = DeleteButton.Visible = false;
                        lblAdminRole.Visible = true;
                        atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                    }
                    else if (m_Loginuser.id == (int)ENLoginUser.Admin && GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin)
                    {
                        DeleteButton.Visible = false;
                        SaveButton.Visible = true;
                        lblAdminRole.Visible = true;
                        lblMandatory3.Enabled = lblUserRole.Enabled = cmbUserRole.Enabled = false;
                        lblMandatory4.Enabled = lblEmployee.Enabled = cmbEmployee.Enabled = btnNewEmployee.Enabled = false;
                        lblStatus.Enabled = radActive.Enabled = radInactive.Enabled = false;
                    }
                    else
                    {
                        SaveButton.Visible = EditButton.Visible = DeleteButton.Visible = true;
                        lblAdminRole.Visible = false;
                        lblMandatory3.Enabled = lblUserRole.Enabled = cmbUserRole.Enabled = true;
                        lblMandatory4.Enabled = lblEmployee.Enabled = cmbEmployee.Enabled = btnNewEmployee.Enabled = true;
                        lblStatus.Enabled = radActive.Enabled = radInactive.Enabled = true;
                    }

                    txtUserName.Text = m_Loginuser.UserName;
                    txtPassword.Text = PasswordEncryption.Decrypt(m_Loginuser.Password);
                    txtPinNumber.Value = m_Loginuser.PINNumber==null?0: m_Loginuser.PINNumber.Value;
                    cmbUserRole.SelectedValue = m_Loginuser.FK_RoleID;
                    chksupervisor.Checked = m_Loginuser.issupervisor.toBool();
                    if (m_Loginuser.FK_EmployeeID != null)
                    {
                        cmbEmployee.SelectedValue = m_Loginuser.FK_EmployeeID;
                    }
                    radActive.Checked = m_Loginuser.Status.toBool();
                    radInactive.Checked = !m_Loginuser.Status.toBool();
                    cmbSanctionLevel.SelectedValue = m_Loginuser.SanctioningLevel.ToInt32();
                    entUserProductGroup = db.LoginUserProductGroupMapps.Where(x => x.FK_UserID == m_Loginuser.id)
                        .OrderBy(x=>x.id)
                        .ToList();
                    entOldUserProductGroup = new List<LoginUserProductGroupMapp>(entUserProductGroup);

                    entUserAccountGroup = db.LoginUserAccountGroupMapps.Where(x => x.FK_UserID == m_Loginuser.id)
                        .OrderBy(x => x.id)
                        .ToList();
                    entOldUserAccountGroup = new List<LoginUserAccountGroupMapp>(entUserAccountGroup);

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool LoginUserView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    ReLoadData(((vLoginUser)e.GetSelectedEntity()).id);
                }
                PopulateLoginUser();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool LoginUserView_atEditClick(object source, EditClickEventArgs e)
        {
            return true;
        }
        private void LoginUserView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtUserName.Focus();
                if (m_Loginuser.id != (int)ENLoginUser.Admin && (GlobalFunctions.LoginUserID == (int)ENLoginUser.PowerUser || GlobalFunctions.LoginUserID == (int)ENLoginUser.Admin))
                {
                    DeleteButton.Visible = true;
                    SaveButton.Visible = true;
                    lblMandatory3.Enabled = lblUserRole.Enabled = cmbUserRole.Enabled = true;
                    lblMandatory4.Enabled = lblEmployee.Enabled = cmbEmployee.Enabled = btnNewEmployee.Enabled = true;
                    lblStatus.Enabled = radActive.Enabled = radInactive.Enabled = true;
                }
                else
                {
                    DeleteButton.Visible = false;
                    SaveButton.Visible = true;
                    lblAdminRole.Visible = true;
                    lblMandatory3.Enabled = lblUserRole.Enabled = cmbUserRole.Enabled = false;
                    lblMandatory4.Enabled = lblEmployee.Enabled = cmbEmployee.Enabled = btnNewEmployee.Enabled = false;
                    lblStatus.Enabled = radActive.Enabled = radInactive.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool LoginUserView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (LoginUserProductGroupMapp mapp in entUserProductGroup)
                {
                    db.DeleteObject(mapp);
                }
                foreach (LoginUserAccountGroupMapp mapp in entUserAccountGroup)
                {
                    db.DeleteObject(mapp);
                }
                db.DeleteObject(m_Loginuser);
                db.SaveChanges();
                PopulateLoginUser();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LoginUserView_atAfterDelete(object source)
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

        private void btnAccountGroupMapping_Click(object sender, EventArgs e)
        {
            UserAccountGroupMappView frm = new UserAccountGroupMappView(txtUserName.Text, entUserAccountGroup);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entUserAccountGroup = frm.entUserAccountGroup;
            }
        }
    }
}
