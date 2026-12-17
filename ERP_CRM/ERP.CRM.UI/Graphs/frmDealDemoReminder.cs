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
    public partial class frmDealDemoReminder : UserControl
    {
        #region Public Variable
        public int DealDemoID { set; get; }
        public string DealName { set { lblDealName.Text = value; } }
        public string Customer { set { lblCustomer.Text = value; } }
        public DateTime DemoFrom { set { lblReminderDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public string DemoMode { set { lblDemoMode.Text = value; } }
        public string AssignedTo { set { lblAssignedTo.Text = value; } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmDealDemoReminder()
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
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealDemo, DealDemoID);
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
                DealDemoNotification entDealDemoNotification = dbCRM.DealDemoNotifications.Where(x => x.FK_DealDemoID == DealDemoID).SingleOrDefault();
                dbCRM.DeleteObject(entDealDemoNotification);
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
