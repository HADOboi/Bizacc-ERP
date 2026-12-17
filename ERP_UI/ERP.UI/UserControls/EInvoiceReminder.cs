using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;

namespace atACC.UI.UserControls
{
    public partial class EInvoiceReminder : UserControl
    {
        public EInvoiceReminder()
        {
            InitializeComponent();
        }
        #region Public Variable
        public int ReminderID { set { lblVoucherDate.Tag = value; } get { return lblVoucherDate.Tag.ToInt32(); } }
        public string VoucherNo { set { lbVoucherNo.Text = value; } get { return lbVoucherNo.Text; } }
        public string VoucherDate { set { lblVoucherDate.Text = value; } }
        public string Status { set { lblStatus.Text = value; } get { return lblStatus.Text; } }
        public int SlNo { set { lblHeading.Text += " " + value; } }

        public event EventHandler RemoveReminder;
        #endregion

        private void lbVoucherNo_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(lbVoucherNo.Text);
            lbVoucherNo.ForeColor = Color.Green;
        }

        
    }
}
