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
using System.Data.Objects;
using System.Diagnostics;

namespace atACC.ANI.Settings
{
    public partial class DocumentReminderSettingsView : FormBase
    {
        #region Constructor
        public DocumentReminderSettingsView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        List<LoginUser> loginusers;
        DocumentReminderSettings entdocremindersettings;
        atACCContextEntities db;
        ANIHelper anihelper;
        bool NewRecord;
        #endregion

        #region Populate Function
        private void PopulateUsers()
        {
            try
            {
                loginusers = db.LoginUsers.Where(x => x.id != (int)ENLoginUser.PowerUser).ToList();
                cmbLoginUser.DataSource = loginusers;
                cmbLoginUser.DisplayMember = "UserName";
                cmbLoginUser.ValueMember = "id";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateRemindSettingsBasedUser()
        {
            try
            {
                int _UserID = cmbLoginUser.SelectedValue.ToInt32();
                entdocremindersettings = db.DocumentReminderSettings.Where(x => x.FK_UserID == _UserID).SingleOrDefault();
                if (entdocremindersettings != null)
                {
                    NewRecord = false;
                    txtRemindBeforeDays.Value = entdocremindersettings.BeforeDays.toInt32();
                    chkPassport.Checked = entdocremindersettings.Passport == 1 ? true : false;
                    chkVisa.Checked = entdocremindersettings.Visa == 1 ? true : false;
                    chkOtherDocument.Checked = entdocremindersettings.Document == 1 ? true : false;
                    radActive.Checked = entdocremindersettings.Status == 1 ? true : false;
                    radInactive.Checked = entdocremindersettings.Status == 1 ? false : true;
                }
                else
                {
                    NewRecord = true;
                    txtRemindBeforeDays.Value = 0;
                    chkPassport.Checked = chkVisa.Checked = chkOtherDocument.Checked = radInactive.Checked = false;
                    radActive.Checked = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framewor Events
        private void DocumentReminderSettingsView_Load(object sender, EventArgs e)
        {
            PopulateUsers();
            cmbLoginUser_SelectedIndexChanged(sender, e);
        }
        private void cmbLoginUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateRemindSettingsBasedUser();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!chkPassport.Checked && !chkVisa.Checked && !chkOtherDocument.Checked)
            {
                atMessageBox.Show(MessageKeys.MsgAtleastOneOptionMustBeSelected);
                return;
            }
            else
            {
                if (NewRecord)
                {
                    entdocremindersettings = new DocumentReminderSettings();
                }
                entdocremindersettings.LocationID = GlobalFunctions.LoginLocationID;
                entdocremindersettings.LoginUserID = GlobalFunctions.LoginUserID;
                entdocremindersettings.FK_UserID = cmbLoginUser.SelectedValue.ToInt32();
                entdocremindersettings.BeforeDays = txtRemindBeforeDays.Value.ToInt32();
                entdocremindersettings.Passport = chkPassport.Checked ? 1 : 0;
                entdocremindersettings.Visa = chkVisa.Checked ? 1 : 0;
                entdocremindersettings.Document = chkOtherDocument.Checked ? 1 : 0;
                entdocremindersettings.Status = radActive.Checked ? 1 : 0;
                if (NewRecord)
                {
                    db.DocumentReminderSettings.AddObject(entdocremindersettings);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entdocremindersettings, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
                if (NewRecord)
                {
                    atMessageBox.Show(MessageKeys.MsgSettingSaved);
                }
                else
                {
                    atMessageBox.Show(MessageKeys.MsgUpdated);
                }
            }
        }
        #endregion
    }
}
