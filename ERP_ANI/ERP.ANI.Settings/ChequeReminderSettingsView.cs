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
    public partial class ChequeReminderSettingsView : FormBase
    {
        #region Constructor
        public ChequeReminderSettingsView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        List<LoginUser> loginusers;
        ChequeReminderSettings chequeremindersettings;
        atACCContextEntities db;
        ANIHelper anihelper;
        bool NewRecord;
        #endregion

        #region Populate Function
        private void PopulateUsers()
        {
            try
            {
                loginusers = db.LoginUsers.Where(x=>x.id != (int)ENLoginUser.PowerUser).ToList();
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
                chequeremindersettings = db.ChequeReminderSettings.Where(x => x.FK_UserID == _UserID).SingleOrDefault();
                if (chequeremindersettings != null)
                {
                    NewRecord = false;
                    txtRemindBeforeDays.Value = chequeremindersettings.BeforeDays.toInt32();
                    chkReceipt.Checked = chequeremindersettings.Receipt == 1 ? true : false;
                    chkPayment.Checked = chequeremindersettings.Payment == 1 ? true : false;
                    radActive.Checked = chequeremindersettings.Status == 1 ? true : false;
                    radInactive.Checked = chequeremindersettings.Status == 1 ? false : true;
                }
                else 
                {
                    NewRecord = true;
                    txtRemindBeforeDays.Value = 0;
                    chkReceipt.Checked = chkPayment.Checked = radInactive.Checked = false;
                    radActive.Checked = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void ChequeReminderSettingsView_Load(object sender, EventArgs e)
        {
            PopulateUsers();
            cmbLoginUser_SelectedIndexChanged(sender, e);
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
        private void cmbLoginUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateRemindSettingsBasedUser();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!chkReceipt.Checked && !chkPayment.Checked)
            {
                atMessageBox.Show(MessageKeys.MsgReceiptOrPaymentMustBeSeletcted);
                return;
            }
            else
            {
                if (NewRecord)
                {
                    chequeremindersettings = new ChequeReminderSettings();
                }
                chequeremindersettings.LocationID = GlobalFunctions.LoginLocationID;
                chequeremindersettings.LoginUserID = GlobalFunctions.LoginUserID;
                chequeremindersettings.FK_UserID = cmbLoginUser.SelectedValue.ToInt32();
                chequeremindersettings.BeforeDays = txtRemindBeforeDays.Value.ToInt32();
                chequeremindersettings.Receipt = chkReceipt.Checked ? 1 : 0;
                chequeremindersettings.Payment = chkPayment.Checked ? 1 : 0;
                chequeremindersettings.Status = radActive.Checked ? 1 : 0;
                if (NewRecord)
                {
                    db.ChequeReminderSettings.AddObject(chequeremindersettings);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(chequeremindersettings, System.Data.EntityState.Modified);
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
