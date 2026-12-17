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
using atACCORM;
using atACC.Common;
using atACC.CommonExtensions;
namespace PRSCartSync
{
    public partial class AdminVerficationView : Form
    {
        public bool blnSucess = false;
        public AdminVerficationView()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtpassword.Text.Trim()=="")
            {
                errPrvdr.SetError(txtpassword, "Password can't be blank!");
                txtpassword.Focus();
                return;
            }
            blnSucess = false;
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                var _password = db1.LoginUsers.Where(x => x.FK_RoleID == (int)ENUserRole.Administrators).Select(x=>x.Password).FirstOrDefault();
                if(_password != null)
                {
                    if(_password.ToString().Trim().ToUpper()==txtpassword.Text.Trim().ToUpper())
                    {
                        blnSucess = true;
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Password!");
                        txtpassword.Text = "";
                        txtpassword.Focus();
                    }
                }
            }

                
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            blnSucess = false;
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
