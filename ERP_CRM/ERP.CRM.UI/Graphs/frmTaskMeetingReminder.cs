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
    public partial class frmTaskMeetingReminder : UserControl
    {
        #region Public Variable
        public int TaskMeetingID { set; get; }
        public string MeetingName { set { lblTaskMeetingName.Text = value; } }
        public string Customer { set { lblCustomer.Text = value; } }
        public string Subject { set { lblSubject.Text = value; } }
        public string MeetingLocation { set { lblMeetingLocation.Text = value; } }
        public string MeetingMode { set { lblMeetingMode.Text = value; } } 
        public DateTime ReminderDateTime { set { lblReminderDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public string AssignedTo { set { lblAssignedTo.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmTaskMeetingReminder()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void btnView_Click(object sender, EventArgs e)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmMeeting, TaskMeetingID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                atACCContextEntities3 dbCRM = atContext3.CreateContext();
                TaskMeetingNotification entTaskMeetingNotification = dbCRM.TaskMeetingNotifications.Where(x => x.FK_TaskMeetingID == TaskMeetingID).SingleOrDefault();
                dbCRM.DeleteObject(entTaskMeetingNotification);
                dbCRM.SaveChanges();
                RemoveReminder(null, null);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
