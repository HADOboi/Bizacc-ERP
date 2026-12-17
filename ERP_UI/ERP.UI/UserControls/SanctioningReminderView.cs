using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACC.UI.UserControls;


namespace atACC.UI.UserControls
{
    public partial class SanctioningReminderView : UserControl
    {   
        
        #region Public Variable
        public int ReminderID {set {lblVoucherDate.Tag = value ; } get { return lblVoucherDate.Tag.ToInt32(); } }
        public string VoucherNo { set { lbVoucherNo.Text = value; } }
        public string VoucherDate { set { lblVoucherDate.Text = value; } }
        public string Party { set { lblParty.Text = value; } }
        public string GrandTotal { set { lblGrandTotal.Text = value; } }
        public int SlNo { set { lblHeading.Text += " " + value; } }
        public string Caption { set { lblHeading.Text = value + " " + lblHeading.Text; } }

        public event EventHandler RemoveReminder;
        #endregion

        #region Constructor
        public SanctioningReminderView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void atReminderListView_Load(object sender, EventArgs e)
        {
            
        }
        
        #endregion
    }
}
