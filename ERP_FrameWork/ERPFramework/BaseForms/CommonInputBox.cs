using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.UserControls;

namespace atACCFramework.BaseClasses
{
    public partial class CommonInputBox : FormBase
    {
        public CommonInputBox()
        {
            InitializeComponent();
        }
        public string Caption { get { return lblCaption.Text; } set { lblCaption.Text = value; } }
        public string Message { get { return lblMessage.Text; } set { lblMessage.Text = value; } }
        public string Value { get { return txtInput.Text; } set { txtInput.Text = value; } }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                btnOK_Click(null, null);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
