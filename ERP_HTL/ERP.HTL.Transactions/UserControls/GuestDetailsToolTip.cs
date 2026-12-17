using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.HTL.Transactions.UserControls
{
    public partial class GuestDetailsToolTip : UserControl
    {
        #region Constructor
        public GuestDetailsToolTip()
        {
            InitializeComponent();
        }
        #endregion

        public Point downPoint = Point.Empty;

        #region Public Properties & Events
        public new string ContactPerson { set { lblContactPersonValue.Text = value; } get { return lblContactPersonValue.Text; } }
        public new string Address1 { set { lblAdd1Value.Text = value; } get { return lblAdd1Value.Text; } }
        public new string Address2 { set { lblAdd2Value.Text = value; } get { return lblAdd2Value.Text; } } 
        public new string City { set { lblCityValue.Text = value; } get { return lblCityValue.Text; } }
        public new string Country { set { lblCountryValue.Text = value; } get { return lblCountryValue.Text; } }
        public new string Mobile { set { lblMobileValue.Text = value; } get { return lblMobileValue.Text; } }
        public new string EMail { set { lblEmailValue.Text = value; } get { return lblEmailValue.Text; } }
        public new string ProofType { set { lblProofTypeValue.Text = value; } get { return lblProofTypeValue.Text; } }
        public new string ProofNumber { set { lblProofNumberValue.Text = value; } get { return lblProofNumberValue.Text; } }
        public new string Preference { set { lblPreferenceValue.Text = value; } get { return lblPreferenceValue.Text; } }
        public Image GuestImage { set { pcGuestImage.BackgroundImage = value; } }
        public Image ProofImage { set { pcProofImage.BackgroundImage = atACC.HTL.ORM.GlobalMethods.FixedSize(value, pcProofImage.Width, pcProofImage.Height) ; } }
        #endregion
        
        #region Form Events
        private void lblGuestDetails_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void lblGuestDetails_MouseMove(object sender, MouseEventArgs e)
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
        private void lblGuestDetails_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
        private void lblGuestDetailsClose_Click(object sender, EventArgs e)
        {
            this.Visible = false;
        }
        #endregion
    }
}
