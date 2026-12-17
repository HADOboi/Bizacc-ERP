using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.CRM.Transactions.User_Controls
{
    public partial class atLeadInfo : UserControl
    {
        #region Constructor
        public atLeadInfo()
        {
            InitializeComponent();
            atRating1.Enabled = false;
        }
        #endregion

        #region Public Variable
        public Point downPoint = Point.Empty;
        #endregion

        #region Public Properties & Events
        public new string LeadName { set { lblLeadName.Text = value; } get { return lblLeadName.Text; } }
        public new string MobileNo { set { lblMobileNoValue.Text = value; } get { return lblMobileNoValue.Text; } }
        public new string LeadSource { set { lblLeadSourceValue.Text = value; } get { return lblLeadSourceValue.Text; } }
        public new string LeadMode { set { lblLeadModeValue.Text = value; } get { return lblLeadModeValue.Text; } }
        public new string LeadStatus { set { lblLeadStatusValue.Text = value; } get { return lblLeadStatusValue.Text; } }
        public new int LeadRating { set { atRating1.Rating = value; } get { return atRating1.Rating; } }
        #endregion

        #region Form Events
        private void lblLeadDetails_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void lblLeadDetails_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void lblLeadDetails_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }
        #endregion
    }
}
