using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Common.Classes;
using atACC.CRM.ORM;

namespace atACC.CRM.UI.Graphs
{
    public partial class frmReminderDetailView : FormBase
    {
        #region Public Variable
        int ReminderID;
        atACCContextEntities3 dbCRM;
        Reminder entReminder;
        ReminderNotification entReminderNotification;
        #endregion

        #region Constructor
        public frmReminderDetailView(int _ReminderID, String _Message, String ReminderDateTime, String RegisteredBy,String ReportTo)
        {
            InitializeComponent();
            ReminderID = _ReminderID;
            lblMessage.Text = _Message;
            lblReminderDate.Text = ReminderDateTime;
            lblRegisteredBy.Text = RegisteredBy;
            lblReportTo.Text = ReportTo;
            dbCRM = atContext3.CreateContext();
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                entReminder = dbCRM.Reminders.Where(x => x.id == ReminderID).SingleOrDefault();
                entReminderNotification = dbCRM.ReminderNotifications.Where(x => x.FK_ReminderID == ReminderID).SingleOrDefault();
                entReminder.Active = false;
                dbCRM.ObjectStateManager.ChangeObjectState(entReminder, EntityState.Modified);
                dbCRM.DeleteObject(entReminderNotification);
                dbCRM.SaveChanges();
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.Close();
                this.DialogResult = DialogResult.Cancel;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
