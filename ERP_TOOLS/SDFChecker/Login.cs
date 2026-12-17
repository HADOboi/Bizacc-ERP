using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SDFChecker
{
    public partial class Login : Form
    {
        public string sBtnText { get; set; }
        public Login()
        {
            InitializeComponent();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (btnClose.Text == "Close")
                {
                    if (txtPassword.Text.ToLower() == "atl@123")
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Wrong password");
                        txtPassword.Focus();
                        txtPassword.SelectAll();
                    }
                }
                else
                {
                    if (txtPassword.Text != string.Empty)
                    {
                        this.DialogResult = DialogResult.OK;
                        Properties.Settings.Default.sPWord = txtPassword.Text.Trim();
                        Properties.Settings.Default.Save();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Please enter password");
                        txtPassword.Focus();
                        txtPassword.SelectAll();
                    }
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (btnClose.Text == "Close")
            {
                Application.Exit();
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (btnClose.Text == "Close")
            {
                if (txtPassword.Text.ToLower() == "atl@123")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong password");
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
            }
            else
            {
                if (txtPassword.Text != string.Empty)
                {
                    this.DialogResult = DialogResult.OK;
                    Properties.Settings.Default.sPWord = txtPassword.Text.Trim();
                    Properties.Settings.Default.Save();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Please enter password");
                    txtPassword.Focus();
                    txtPassword.SelectAll();
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
            if (sBtnText != string.Empty)
            {
                btnClose.Text = sBtnText;
            }
            btnOK_Click(sender, e);
        }
    }
}
