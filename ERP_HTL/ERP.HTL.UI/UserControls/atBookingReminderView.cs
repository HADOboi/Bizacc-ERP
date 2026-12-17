using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACC.HTL.UI.UserControls;
using atACC.HTL.ORM;
using atACC.Common;

namespace atACC.HTL.UI.UserControls
{
    public partial class atBookingReminderView : UserControl
    {
        #region Public Variable
        public int BookingID { set { lblVoucherNo.Tag = value; } get { return lblVoucherNo.Tag.ToInt32(); } }
        public string GuestName { set { lblGuestName.Text = value; } }
        public string Room { set { lblRoomNo.Text = value; } }
        public DateTime BookingDate { set { lblBookingDate.Text = value.ToString("dd-MM-yyyy hh:mm tt"); } }
        public string VoucherNo { set { lblVoucherNo.Text = value; } }

        public string Type { set; get; }
        #endregion

        #region Constructor
        public atBookingReminderView()
        {
            InitializeComponent();
            
        }
        #endregion

        #region Form Events
        private void btnok_Click(object sender, EventArgs e)
        {
            ANIHelper aniHelper = new ANIHelper();
            if (Type == "SBR")
            {
                aniHelper.DrillDownTransaction(EnContextID.HTL_BookingView, BookingID);
            }
            else if(Type == "GBR")
            {
                aniHelper.DrillDownTransaction(EnContextID.HTL_GroupBookingView, BookingID);
            }
        }
        #endregion
    }
}
