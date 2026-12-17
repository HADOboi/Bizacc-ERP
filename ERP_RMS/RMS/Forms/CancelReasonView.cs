using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class CancelReasonView : Form
    {
        public string sCancelReason { get; set; }
        public CancelReasonView(string _cancelReason)
        {
            InitializeComponent();
            sCancelReason = _cancelReason;
            txtcancelReason.Text = sCancelReason;
        }

        private void CancelReasonView_Load(object sender, EventArgs e)
        {
            
            
            txtcancelReason.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtcancelReason.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Must enter cancel reason!");
                return;
            }
            sCancelReason = txtcancelReason.Text;
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }
    }
}
