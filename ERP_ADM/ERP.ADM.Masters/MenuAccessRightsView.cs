using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Diagnostics;
namespace atACC.ADM.Masters
{
    public partial class MenuAccessRightsView : FormBase
    {
        #region Constructor
        public MenuAccessRightsView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        TreeNode RightclickedNode;
        public List<MenuDetail> m_MenuDetails;
        public List<Module> m_Modules;
        List<LoginUser> entLoginUsers;
        List<MenuAccessRights> entMenuAccessRights;
        List<RoleAccessRights> entRoleAccessRights;
        atACCContextEntities db;
        MenuDetail CurrentmenuDetail;
        List<UserRole> entUserRoles;
        List<LoginSetting> entLoginSettings;
        List<LoginSettingsMapping> entLoginSettingMapp;
        ContextMenu contextmenu;
        #endregion

        #region Public Methods
        private void PopulateUserRoleMenuDetails(int iUserRoleID)
        {
            m_MenuDetails = new List<MenuDetail>();
            entRoleAccessRights = db.RoleAccessRights.Where(x => x.FK_UserRoleID == iUserRoleID).ToList();
            var menudetails = (
                from md in db.MenuDetails.Where(x=> x.status == true).ToList()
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
            if (GlobalFunctions.POSMode)
            {
                m_MenuDetails = m_MenuDetails.Where(x => GlobalFunctions.GetPOSMenuIDs().Contains((EnContextID)x.id)).ToList();
                GlobalFunctions.ChangeMenuParent(m_MenuDetails);
            }
        }
        private void PopulateLoginUserMenuDetails(int iLoginUserID)
        {
            m_MenuDetails = new List<MenuDetail>();
            entMenuAccessRights = db.MenuAccessRights.Where(x => x.FK_UserID == iLoginUserID).ToList();
            var menudetails =(
                from md in db.MenuDetails.Where(x => x.status == true).ToList()
                join ar in entMenuAccessRights on md.id equals ar.FK_MenuContextID into mdr
                from m in mdr.DefaultIfEmpty()
                select new { 
                    md,
                    MenuVisible = (m == null ? false : m.MenueVisible.toBool()),
                    EnableSave=(m== null ?false:m.EnableSave.toBool()),
                    EnableDelete=(m== null ?false:m.EnableDelete.toBool()),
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
            if (GlobalFunctions.POSMode)
            {
                m_MenuDetails = m_MenuDetails.Where(x => GlobalFunctions.GetPOSMenuIDs().Contains((EnContextID)x.id)).ToList();
                GlobalFunctions.ChangeMenuParent(m_MenuDetails);
            }
        }
        public void fnPopulateRoles()
        {
            try
            {
                entUserRoles = db.UserRoles
                   // .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(X=>X.RoleName).ToList();
                entLoginUsers = db.LoginUsers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).ToList()
                    .Where(x => x.FK_RoleID != (int)ENUserRole.Administrators
                    && x.FK_RoleID != (int)ENUserRole.PowerUsers
                    && x.FK_RoleID != (int)ENUserRole.BuiltinAdmin).OrderBy(x=>x.UserName).ToList();
                trvRoles.Nodes.Clear();
                foreach (UserRole role in entUserRoles.Where(x=>x.FK_ParentRole==0).ToList())
                {
                    TreeNode tnode = new TreeNode();
                    tnode.Tag = role;
                    tnode.Expand();
                    Font f = new System.Drawing.Font("Open Sans", 11, FontStyle.Regular);
                    tnode.NodeFont = f;
                    tnode.ForeColor = Color.Black;
                    string lineAlignedLeft = String.Format("{0,-50}", role.RoleName);
                    tnode.Text = lineAlignedLeft;
                    fnPopulateChildRoles(tnode,role.id);
                    trvRoles.Nodes.Add(tnode);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public void fnPopulateChildRoles(TreeNode tParent,int parentRoleID)
        {
            foreach (UserRole userRole in entUserRoles.Where(x => x.FK_ParentRole == parentRoleID).OrderBy(x => x.id).ToList())
            {
                TreeNode tnode = new TreeNode();
                tnode.Tag = userRole;
                tnode.Expand();
                Font f = new System.Drawing.Font("Open Sans", 11, FontStyle.Regular);
                tnode.NodeFont = f;
                tnode.ForeColor = Color.Blue;
                string lineAlignedLeft = String.Format("{0,-50}", userRole.RoleName);
                tnode.Text = lineAlignedLeft;
                fnPopulateLoginUser(tnode, userRole.id);
                fnPopulateChildRoles(tnode, userRole.id);
                tParent.Nodes.Add(tnode);

            }
        }
        private void AddUserRole(TreeNode tParent,UserRole userRole)
        {
            TreeNode tnode = new TreeNode();
            tnode.Tag = userRole;
            tnode.Expand();
            Font f = new System.Drawing.Font("Open Sans", 11, FontStyle.Regular);
            tnode.NodeFont = f;
            tnode.ForeColor = Color.Blue;
            string lineAlignedLeft = String.Format("{0,-50}", userRole.RoleName);
            tnode.Text = lineAlignedLeft;
            tParent.Nodes.Add(tnode);
        }
        public void fnPopulateLoginUser(TreeNode tParent, int parentRoleID)
        {
            foreach (LoginUser loginUser in entLoginUsers.Where(x => x.FK_RoleID == parentRoleID).OrderBy(x => x.id).ToList())
            {
                AddLoginUser(tParent, loginUser);
            }
        }
        private void AddLoginUser(TreeNode tParent,LoginUser loginUser)
        {
            TreeNode tnode = new TreeNode();
            tnode.Tag = loginUser;
            tnode.Expand();
            Font f = new System.Drawing.Font("Open Sans", 11, FontStyle.Regular);
            tnode.NodeFont = f;
            tnode.ForeColor = Color.Red;
            string lineAlignedLeft = String.Format("{0,-50}", loginUser.UserName);
            tnode.Text = lineAlignedLeft;
            tParent.Nodes.Add(tnode);
        }
        
        public bool isVisibleMenuInsideModule(int iModuleID)
        {
            var visibleMenus=m_MenuDetails.Where(x => x.FK_ModuleID == iModuleID && x.MenuVisible==true).ToList();
            if (visibleMenus.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void fnPopulateModules()
        {
            try
            {
                //m_Modules = db.Modules.Where(x=>x.status==true).ToList();
                if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition || GlobalFunctions.POSMode)
                {
                    m_Modules = db.Modules.Where(x => x.id == 1 || x.id == 8).Where(x => x.id != 6 && x.id != 9).ToList(); // Accounting and Inventory / Administration modules
                }
                else
                {
                    m_Modules = db.Modules.Where(x => x.status == true && x.id != 6 && x.id != 9).ToList();
                }
                trvMenue.Nodes.Clear();
                foreach (Module module in m_Modules.ToList())
                {
                    TreeNode tnode = new TreeNode();
                    tnode.Tag = module;
                    tnode.Expand();
                    Font f = new System.Drawing.Font("Open Sans", 11, FontStyle.Regular);
                    tnode.NodeFont = f;
                    string lineAlignedLeft = String.Format("{0,-50}", module.ModuleName);
                    tnode.Text = lineAlignedLeft;
                    if (isVisibleMenuInsideModule(module.id))
                    {
                        tnode.Checked = true;
                    }
                    trvMenue.Nodes.Add(tnode);
                    fnPopulateMenus(tnode, module.id);
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        public bool isAnyActiveChild(int menuID)
        {
            bool isActive = m_MenuDetails.Where(x => x.Parentid == menuID && x.MenuVisible == true).Any();
            if (isActive)
            {
                return true;
            }
            else
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.Parentid == menuID).ToList())
                {
                    isActive = isActive || isAnyActiveChild(menu.id);
                }
            }
            return isActive;
        }
        public void fnPopulateMenus(TreeNode ParentNode, int ModuleID)
        {

            try
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.FK_ModuleID == ModuleID && x.Parentid == 0).OrderBy(x => x.DisplayPosition).ToList())
                {
                    TreeNode tnode = new TreeNode(menu.MenuName);
                    tnode.Text = menu.MenuCaption;
                    tnode.Name = menu.MenuName;
                    tnode.Tag = menu;
                    Font f = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
                    tnode.NodeFont = f;     
                    tnode.Checked = menu.MenuVisible.toBool();
                    if (isAnyActiveChild(menu.id))
                    {
                        tnode.Checked = true;
                    }

                    ParentNode.Nodes.Add(tnode);
                    fnAddChildTree(tnode, menu.id);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }
        public void fnAddChildTree(TreeNode tParent, int MenueID)
        {
            try
            {
                foreach (MenuDetail menu in m_MenuDetails.Where(x => x.Parentid == MenueID).OrderBy(x => x.DisplayPosition).ToList())
                {
                    TreeNode tnode = new TreeNode(menu.MenuName);
                    tnode.Text = menu.MenuCaption;
                    tnode.Name = menu.MenuName;
                    tnode.Tag = menu;
                    Font f = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
                    tnode.NodeFont = f;
                    tnode.Checked = menu.MenuVisible.toBool();
                    if (isAnyActiveChild(menu.id))
                    {
                        tnode.Checked = true;
                    }
                    tParent.Nodes.Add(tnode);
                    fnAddChildTree(tnode, menu.id);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectCheckBoxes()
        {
            chkSave.Checked = CurrentmenuDetail.EnableSave.toBool();
            chkEdit.Checked = CurrentmenuDetail.EnableEdit.toBool();
            chkDelete.Checked = CurrentmenuDetail.EnableDelete.toBool();
            chkPrint.Checked = CurrentmenuDetail.EnablePrint.toBool();
        }
        private void SelectAllMenu(bool blnSelect)
        {
            foreach (MenuDetail md in m_MenuDetails)
            {
                md.MenuVisible = blnSelect;
                md.EnableSave = blnSelect;
                md.EnableDelete = blnSelect;
                md.EnableEdit = blnSelect;
                md.EnablePrint = blnSelect;
            }
             fnPopulateModules();
        }
        private void PopulateUserMenus()
        {
            if ((trvRoles.SelectedNode.Tag is LoginUser))
            {
                LoginUser loginUser = (LoginUser)trvRoles.SelectedNode.Tag;
                pnlDiscountLimit.Visible = true && !GlobalFunctions.POSMode;
                lstLoginSettings.Visible = true && !GlobalFunctions.POSMode;
                grpIsLoginSettings.Visible = lstLoginSettings.Visible;
                txtDiscountLimit.Value = loginUser.DiscountPercentage.ToDecimal();
                grpCrud.Visible = false;
                lblUserPath.Text = trvRoles.SelectedNode.FullPath.Replace(" ", "");
                populateLoginSettings(loginUser.id);
                bool blnRightsFound=false;
                using (atACCContextEntities db2 = atContext.CreateContext())
                {
                    blnRightsFound = db2.MenuAccessRights.Where(x => x.FK_UserID == loginUser.id).Any();
                }
                if (blnRightsFound)
                {
                    PopulateLoginUserMenuDetails(loginUser.id);
                    fnPopulateModules();
                }
                else
                {
                    PopulateLoginUserMenuDetails(loginUser.id);
                    PopulateUserRoleMenuDetails(loginUser.FK_RoleID.ToInt32());
                    fnPopulateModules();
                }
            }
            else if((trvRoles.SelectedNode.Tag is UserRole))
            {
                pnlDiscountLimit.Visible = false;
                lstLoginSettings.Visible = false;
                UserRole _UserRole = (UserRole)trvRoles.SelectedNode.Tag;
                grpCrud.Visible = false;
                lblUserPath.Text = trvRoles.SelectedNode.FullPath.Replace(" ", "");
                PopulateUserRoleMenuDetails(_UserRole.id);
                fnPopulateModules();
            }
        }
        private void populateLoginSettings(int iUserID)
        {
            entLoginSettings = db.LoginSettings.OrderBy(x=>x.DisplayPosition).ToList();
            lstLoginSettings.Items.Clear();
            entLoginSettingMapp = db.LoginSettingsMappings.Where(x => x.FK_UserID == iUserID).ToList();
            foreach (LoginSetting loginSetting in entLoginSettings)
            {
                atListBoxItem itm = new atListBoxItem();
                itm.Text = loginSetting.SettingsName;
                itm.Value = loginSetting.id;
                if (entLoginSettingMapp.Where(x => x.FK_LoginSettingID == loginSetting.id).ToList().Count > 0)
                {
                    lstLoginSettings.Items.Add(itm, true);
                }
                else
                {
                    lstLoginSettings.Items.Add(itm, false);
                }
            }
            
        }
        private void SelectAllChild(TreeNode tnParent)
        {
            foreach (TreeNode tn in tnParent.Nodes)
            {
                tn.Checked = tnParent.Checked;
            }
        }
        #endregion

        #region ContextMenue
        public void CreateContextMenu()
        {
            contextmenu = new ContextMenu();
            contextmenu.MenuItems.Clear();
            MenuItem menuItemNewUser = new MenuItem("New User");
            menuItemNewUser.Click += new EventHandler(menuItemNewUser_Click);
            contextmenu.MenuItems.Add(menuItemNewUser);

            MenuItem menuItemNewRole = new MenuItem("New Role");
            menuItemNewRole.Click += new EventHandler(menuItemNewRole_Click);
            contextmenu.MenuItems.Add(menuItemNewRole);

            //MenuItem menuItemEditUser = new MenuItem("Edit User");
            //menuItemEditUser.Click += new EventHandler(menuItemEditUser_Click);
            //contextmenu.MenuItems.Add(menuItemEditUser);

        }
        void menuItemNewRole_Click(object sender, EventArgs e)
        {
            UserRole parentRole = (UserRole)RightclickedNode.Tag;
            UserRoleView frm = new UserRoleView();
            frm.parentRoleID = (int)parentRole.id;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CreatedRole != null)
                {
                    AddUserRole(RightclickedNode, frm.CreatedRole);
                }
            }
            
        }
        void menuItemEditUser_Click(object sender, EventArgs e)
        {

        }
        void menuItemNewUser_Click(object sender, EventArgs e)
        {
            UserRole loginUser = (UserRole)RightclickedNode.Tag;
            LoginUserView frm = new LoginUserView();
            frm.CurrentRole = (int)loginUser.id;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentUser != null)
                {
                    AddLoginUser(RightclickedNode, frm.CurrentUser);
                }
            }
        }
        #endregion

        #region Form Events
        private void MenuAccessRightsView_Load(object sender, EventArgs e)
        {
            CreateContextMenu();
            fnPopulateRoles();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion

        #region Control Events
        private void SaveLoginUserRights()
        {
            LoginUser loginUser = (LoginUser)trvRoles.SelectedNode.Tag;
            int iSelectedUser = loginUser.id;

            #region Delete Existing Menu Access Rights
            foreach (MenuAccessRights rights in entMenuAccessRights)
            {
                db.DeleteObject(rights);
            }
            #endregion

            #region Delete Existing Login Settings
            foreach (LoginSettingsMapping mapp in entLoginSettingMapp)
            {
                db.LoginSettingsMappings.DeleteObject(mapp);
            }
            #endregion

            #region SaveNewRights
            foreach (MenuDetail md in m_MenuDetails)
            {
                if (md.MenuVisible.toBool())
                {
                    MenuAccessRights Newrights = new MenuAccessRights();
                    Newrights.LocationID = GlobalFunctions.LoginLocationID;
                    Newrights.LoginUserID = GlobalFunctions.LoginUserID;
                    Newrights.FK_MenuContextID = md.id;
                    Newrights.FK_UserID = iSelectedUser;
                    Newrights.MenueVisible = md.MenuVisible;
                    Newrights.EnableSave = md.EnableSave;
                    Newrights.EnableEdit = md.EnableEdit;
                    Newrights.EnableDelete = md.EnableDelete;
                    Newrights.EnablePrint = md.EnablePrint;
                    db.MenuAccessRights.AddObject(Newrights);
                }
            }
            #endregion

            #region Saving New Login Settings Mapp
            for (int i = 0; i < lstLoginSettings.Items.Count; i++)
            {
                if (lstLoginSettings.GetItemChecked(i))
                {
                    atListBoxItem itm = (atListBoxItem)lstLoginSettings.Items[i];
                    LoginSettingsMapping NewMapp = new LoginSettingsMapping();
                    NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                    NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                    NewMapp.FK_UserID = loginUser.id;
                    NewMapp.FK_LoginSettingID = itm.Value;
                    NewMapp.Value = true;
                    db.LoginSettingsMappings.AddObject(NewMapp);
                }
            }
            #endregion

            LoginUser _loginUserUpdate = db.LoginUsers.Where(x => x.id == loginUser.id).SingleOrDefault();
            if (_loginUserUpdate != null)
            {
                _loginUserUpdate.DiscountPercentage = txtDiscountLimit.Value;
            }
            db.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgUserRightsSavedSuccessfully);
            GlobalFunctions.fnLoadLoginSettings();
        }
        private void SaveUserRoleRights()
        {
            UserRole _UserRole = (UserRole)trvRoles.SelectedNode.Tag;
            int iSelectedRole = _UserRole.id;

            #region Delete Existing Menu Access Rights
            foreach (RoleAccessRights rights in entRoleAccessRights)
            {
                db.DeleteObject(rights);
            }
            #endregion

            #region SaveNewRights
            foreach (MenuDetail md in m_MenuDetails)
            {
                if (md.MenuVisible.toBool())
                {
                    RoleAccessRights Newrights = new RoleAccessRights();
                    Newrights.LocationID = GlobalFunctions.LoginLocationID;
                    Newrights.LoginUserID = GlobalFunctions.LoginUserID;
                    Newrights.FK_MenuContextID = md.id;
                    Newrights.FK_UserRoleID = iSelectedRole;
                    Newrights.MenueVisible = md.MenuVisible;
                    Newrights.EnableSave = md.EnableSave;
                    Newrights.EnableEdit = md.EnableEdit;
                    Newrights.EnableDelete = md.EnableDelete;
                    Newrights.EnablePrint = md.EnablePrint;
                    db.RoleAccessRights.AddObject(Newrights);
                }
            }
            #endregion
            db.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgRoleAccessRightsSavedSuccessfully);
            lstLoginSettings.Items.Clear();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if ((trvRoles.SelectedNode.Tag is LoginUser))
            {
                SaveLoginUserRights();
            }
            else if((trvRoles.SelectedNode.Tag is UserRole))
            {
                SaveUserRoleRights();
            }
            PopulateUserMenus();

        }
        private void chkSave_CheckedChanged(object sender, EventArgs e)
        {
            if (CurrentmenuDetail != null)
            {
                CurrentmenuDetail.EnableSave = chkSave.Checked;
            }
        }
        private void chkEdit_CheckedChanged(object sender, EventArgs e)
        {
            if (CurrentmenuDetail != null)
            {
                CurrentmenuDetail.EnableEdit = chkEdit.Checked;
            }
        }
        private void chkDelete_CheckedChanged(object sender, EventArgs e)
        {
            if (CurrentmenuDetail != null)
            {
                CurrentmenuDetail.EnableDelete = chkDelete.Checked;
            }
        }
        private void chkPrint_CheckedChanged(object sender, EventArgs e)
        {
            if (CurrentmenuDetail != null)
            {
                CurrentmenuDetail.EnablePrint = chkPrint.Checked;
            }
        }
        private void cmdSelectAll_Click(object sender, EventArgs e)
        {
            SelectAllMenu(true);
        }
        private void cmdSelectNone_Click(object sender, EventArgs e)
        {
            SelectAllMenu(false);
        }
        #endregion

        #region TreeViewEvents
        private void trvMenue_AfterSelect(object sender, TreeViewEventArgs e)
        {
            Debug.WriteLine("On After Select");
            if (e.Node.Tag is MenuDetail)
            {
                CurrentmenuDetail = (MenuDetail)e.Node.Tag;
                SelectCheckBoxes();
                CurrentmenuDetail.MenuVisible = e.Node.Checked;
                lblSelected.Text = CurrentmenuDetail.MenuCaption;
            }
        }
        private void trvMenue_AfterCheck(object sender, TreeViewEventArgs e)
        {
            Debug.WriteLine("On After Check");
            SelectAllChild(e.Node);
            if (e.Node.Tag is MenuDetail)
            {
                CurrentmenuDetail = (MenuDetail)e.Node.Tag;
                SelectCheckBoxes();
                lblSelected.Text = CurrentmenuDetail.MenuCaption;
                CurrentmenuDetail.MenuVisible = e.Node.Checked;
            }
        }
        private void trvMenue_BeforeSelect(object sender, TreeViewCancelEventArgs e)
        {
            Debug.WriteLine("On Before Select");
            if (e.Node.Tag is MenuDetail)
            {
                CurrentmenuDetail = (MenuDetail)e.Node.Tag;
                grpCrud.Visible = CurrentmenuDetail.isCrudMenu.toBool();
            }
        }
        private void trvMenue_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            Debug.WriteLine("On Before Check");
            if (e.Node.Tag is MenuDetail)
            {
                CurrentmenuDetail = (MenuDetail)e.Node.Tag;
                if ((!CurrentmenuDetail.MenuVisible.toBool()) && (!e.Node.Checked))
                {
                    chkSave.Enabled = true; chkEdit.Enabled = true;
                    chkDelete.Enabled = true; chkPrint.Enabled = true;
                    CurrentmenuDetail.EnableSave = true; CurrentmenuDetail.EnableDelete = true;
                    CurrentmenuDetail.EnableEdit = true; CurrentmenuDetail.EnablePrint = true;
                }
                grpCrud.Visible = CurrentmenuDetail.isCrudMenu.toBool();
            }
        }
        private void trvRoles_AfterSelect(object sender, TreeViewEventArgs e)
        {
            PopulateUserMenus();
        }
        private void trvRoles_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                RightclickedNode = e.Node;
                if (RightclickedNode.Tag is UserRole)
                {
                    UserRole userRole = (UserRole)RightclickedNode.Tag;
                    if (userRole.id !=(int)ENUserRole.PowerUsers && userRole.id != (int)ENUserRole.BuiltinAdmin
                        && userRole.id !=(int)ENUserRole.Administrators)
                    {
                        contextmenu.Show(trvRoles, e.Location);
                    }
                }
            }
        }
        #endregion
    }
}
