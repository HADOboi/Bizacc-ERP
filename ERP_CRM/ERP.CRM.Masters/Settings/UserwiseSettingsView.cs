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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using System.Data.SqlClient;
using atACC.CRM.Masters.Classes;

namespace atACC.CRM.Masters
{
    public partial class UserwiseSettingsView : FormBase2
    {
        #region Constructor
        public UserwiseSettingsView()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        List<DefaultUserSetting> entDefaultUserSettings;
        DefaultUserSettingMapping entDefaultUserSettingMapping;
        List<DefaultUserSettingMapping> entDefaultUserSettingMappings;
        List<CRMLoginUser> entLoginUsers;
        #endregion

        #region Populate Events
        private void PopulateLoginUser()
        {
            int iLoginUser = GlobalFunctions.LoginUserID;
            CRMLoginUser entLogin = dbCRM.CRMLoginUsers.Where(x => x.id == iLoginUser).SingleOrDefault();
            if ((entLogin.FK_RoleID == (int)ENUserRole.Administrators) || (entLogin.FK_RoleID == (int)ENUserRole.PowerUsers) || (entLogin.issupervisor == true))
            {
                entLoginUsers = dbCRM.CRMLoginUsers.Where(x=>x.FK_RoleID != (int)ENUserRole.PowerUsers  ).ToList();
            }
            else
            {
                entLoginUsers = dbCRM.CRMLoginUsers.Where(x => x.id == iLoginUser).ToList();
            }
            cmbLoginUser.DataSource = entLoginUsers;
            cmbLoginUser.DisplayMember = "UserName";
            cmbLoginUser.ValueMember = "id";
        }
        private void PopulateDefaultUserSettings(int iUserID)
        {
            entDefaultUserSettings = dbCRM.DefaultUserSettings.OrderBy(x => x.DisplayPosition).ToList();
            lstLoginSettings.Items.Clear();
            entDefaultUserSettingMappings = dbCRM.DefaultUserSettingMappings.Where(x => x.FK_LoginUserID == iUserID).ToList();
            foreach (DefaultUserSetting loginSetting in entDefaultUserSettings)
            {
                atListBoxItem itm = new atListBoxItem();
                itm.Text = loginSetting.SettingsName;
                itm.Value = loginSetting.id;
                if (entDefaultUserSettingMappings.Where(x => x.FK_DefaultUserSettingsID == loginSetting.id).ToList().Count > 0)
                {
                    lstLoginSettings.Items.Add(itm, true);
                }
                else
                {
                    lstLoginSettings.Items.Add(itm, false);
                }
            }
        }
        #endregion

        #region Form Events
        private void UserwiseSettingsView_Load(object sender, EventArgs e)
        {
            objLib = new CommonLibClasses();
            dbCRM = atContext3.CreateContext();
            PopulateLoginUser();
            cmbLoginUser.Focus();
        }
        private void cmbLoginUser_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbLoginUser.SelectedValue != null)
            {
                int iUser = cmbLoginUser.SelectedValue.ToInt32();
                PopulateDefaultUserSettings(iUser);
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                int iUser = cmbLoginUser.SelectedValue.ToInt32();
                #region Delete
                foreach (DefaultUserSettingMapping mapp in entDefaultUserSettingMappings)
                {
                    dbCRM.DefaultUserSettingMappings.DeleteObject(mapp);
                }
                #endregion

                #region Save
                for (int i = 0; i < lstLoginSettings.Items.Count; i++)
                {
                    if (lstLoginSettings.GetItemChecked(i))
                    {
                        atListBoxItem itm = (atListBoxItem)lstLoginSettings.Items[i];
                        DefaultUserSettingMapping NewMapp = new DefaultUserSettingMapping();
                        NewMapp.FK_LoginUserID = iUser;
                        NewMapp.FK_DefaultUserSettingsID = itm.Value;
                        NewMapp.Value = 1;
                        dbCRM.DefaultUserSettingMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                dbCRM.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgSettingSaved);
                CRMGlobalMethods.LoadUserSettings();
                PopulateDefaultUserSettings(iUser);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
