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
    public partial class atDealInfo : UserControl
    {
        #region Constructor
        public atDealInfo()
        {
            InitializeComponent();
            atRating1.Enabled = false;
        }
        #endregion

        #region Public Variable
        public Point downPoint = Point.Empty;
        #endregion

        #region Public Properties & Events
        public new string DealName { set { lblDealName.Text = value; } get { return lblDealName.Text; } }
        public new string MobileNo { set { lblMobileNoValue.Text = value; } get { return lblMobileNoValue.Text; } }
        public new string DealSource { set { lblDealSourceValue.Text = value; } get { return lblDealSourceValue.Text; } }
        public new string DealMode { set { lblDealModeValue.Text = value; } get { return lblDealModeValue.Text; } }
        public new string DealStatus { set { lblDealStatusValue.Text = value; } get { return lblDealStatusValue.Text; } }
        public new string DealStage { set { lblDealStageValue.Text = value; } get { return lblDealStageValue.Text; } }
        public new int DealRating { set { atRating1.Rating = value; } get { return atRating1.Rating; } }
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
