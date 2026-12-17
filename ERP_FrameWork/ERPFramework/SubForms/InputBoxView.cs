using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACCFramework
{
    public partial class InputBoxView : Form
    {
        public string ReturnValue { get { return txtInput.Text; } }
        public InputBoxView(string sCap,string sCapDescription,string initVal)
        {
            InitializeComponent();
            lblCap.Text = sCapDescription;
            this.Text = sCap;
            txtInput.Text = initVal;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
