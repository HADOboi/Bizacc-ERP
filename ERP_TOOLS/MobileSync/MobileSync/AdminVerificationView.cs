using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace MobileSync
{
    public partial class AdminVerificationView : Form
    {
        public AdminVerificationView()
        {
            InitializeComponent();
        }
        public bool blnisAdmin = false;
        private bool isAdmin()
        {
            using (SqlConnection conn = new SqlConnection(FireHelper.sConnectionString))
            {
                conn.Open();
                try
                {
                    string sql = "select password from tb_adm_loginuser where id=3";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    object obj = cmd.ExecuteScalar();
                    if (obj != null)
                    {
                        if(obj.ToString().ToUpper()==txtpassword.Text.ToUpper())
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    else
                    {
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (isAdmin())
            {
                blnisAdmin = true;
            }
            else
            {
                blnisAdmin =false;
            }
            this.DialogResult = DialogResult.OK;

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            blnisAdmin = false;
            this.DialogResult = DialogResult.Cancel;
        }

        private void AdminVerificationView_Load(object sender, EventArgs e)
        {
            txtpassword.Focus();
        }

        private void txtpassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
    }
}
