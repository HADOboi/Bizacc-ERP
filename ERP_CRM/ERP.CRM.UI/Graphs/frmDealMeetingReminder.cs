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
    public partial class frmDealMeetingReminder : UserControl
    {
        #region Public Variable
        public int DealMeetingID { set; get; }
        public string DealName { set { lblDealName.Text = value; } }
        public string Customer { set { lblCustomer.Text = value; } }
        public string MeetingSubject { set { lblSubject.Text = value; } }
        public DateTime MeetingFrom { set { lblReminderDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public string MeetingMode { set { lblMeetingMode.Text = value; } }
        public string AssignedTo { set { lblAssignedTo.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmDealMeetingReminder()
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
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealMeeting, DealMeetingID);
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
                DealMeetingNotification entDealMeetingNotification = dbCRM.DealMeetingNotifications.Where(x => x.FK_DealMeetingID == DealMeetingID).SingleOrDefault();
                dbCRM.DeleteObject(entDealMeetingNotification);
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
