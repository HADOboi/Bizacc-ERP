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
    public partial class frmLeadMeetingReminder : UserControl
    {
        #region Public Variable
        public int LeadMeetingID { set; get; }
        public string LeadName { set { lblLeadName.Text = value; } }
        public string Customer { set { lblCustomer.Text = value; } }
        public string MeetingSubject { set { lblSubject.Text = value; } }
        public DateTime MeetingFrom { set { lblReminderDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public string MeetingMode { set { lblMeetingMode.Text = value; } }
        public string AssignedTo { set { lblAssignedTo.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmLeadMeetingReminder()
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
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmLeadMeeting, LeadMeetingID);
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
                LeadMeetingNotification entLeadMeetingNotification = dbCRM.LeadMeetingNotifications.Where(x => x.FK_LeadMeetingID == LeadMeetingID).SingleOrDefault();
                dbCRM.DeleteObject(entLeadMeetingNotification);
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
