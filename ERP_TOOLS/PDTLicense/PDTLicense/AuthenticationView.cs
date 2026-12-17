using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PDTLicense
{
    public partial class AuthenticationView : Form
    {
        public AuthenticationView()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtpassword.Text.Trim()=="")
            {
                MessageBox.Show("Password can't be blank!");
                txtpassword.Focus();
                return;
            }
            if(txtpassword.Text.Trim()=="atl@123")
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Invalid Password!");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
