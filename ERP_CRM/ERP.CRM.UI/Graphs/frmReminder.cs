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
    public partial class frmReminder : UserControl
    {
        #region Public Variable
        public int ReminderID { set { lblMessage.Tag = value; } get { return lblMessage.Tag.ToInt32(); } }
        public string Message { set { lblMessage.Text = value; } }
        public string RegisteredBy { set; get; }
        public string ReportTo { set { lblReportTo.Text = value; } } 
        public DateTime ReminderDateTime { set { lblReminderDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public frmReminder()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void btnView_Click(object sender, EventArgs e)
        {
            frmReminderDetailView frm = new frmReminderDetailView( ReminderID,lblMessage.Text,lblReminderDate.Text,RegisteredBy,lblReportTo.Text);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                    RemoveReminder(null, null);
            }
        }
        #endregion
    }
}
