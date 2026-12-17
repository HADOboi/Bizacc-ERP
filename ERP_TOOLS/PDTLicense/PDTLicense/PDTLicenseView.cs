using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Threading.Tasks;
using Firebase.Database.Query;
using System.Reactive.Linq;
using Firebase.Database;
using System.Data;
namespace PDTLicense
{
    public partial class PDTLicenseView : Form
    {
        public static string sFirebasepath = "https://stockreader-cd38f-default-rtdb.firebaseio.com";
        public PDTLicenseView()
        {
            InitializeComponent();
        }
        private void ClearAll()
        {
            txtmobilenumber.Text = "";
            txtcustomername.Text = "";
            txtaddress.Text = "";
            txtmobilenumber.Focus(); 
        }

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtmobilenumber.Text.Trim()=="")
            {
                errPrvdr.SetError(txtmobilenumber, "MobileNumber must be entered!");txtmobilenumber.Focus();
                return;
            }
            if (txtcustomername.Text.Trim() == "")
            {
                errPrvdr.SetError(txtcustomername, "Customer Name must be entered!"); txtcustomername.Focus();
                return;
            }
            if (txtConnectionID.Text.Trim() == "")
            {
                errPrvdr.SetError(txtcustomername, "Connection ID must be entered!"); txtcustomername.Focus();
                return;
            }
            Mobile _mobile = new Mobile();
            _mobile.MobileNumber = txtmobilenumber.Text.Trim();
            _mobile.Address = txtaddress.Text;
            _mobile.CustomerName = txtcustomername.Text;
            Dictionary<string, Mobile> entMobiles = new Dictionary<string, Mobile>();
            entMobiles.Add(txtmobilenumber.Text.Trim(), _mobile);

            FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
            string sPath = "StockReader/Mobile/"+ txtConnectionID.Text;
            await _firebaseClient
                   .Child(sPath)
                   .PatchAsync(entMobiles);

            MessageBox.Show("Mobile Number Added!");
            ClearAll();
        }

        private async void btnRemove_Click(object sender, EventArgs e)
        {
            if (txtmobilenumber.Text.Trim() == "")
            {
                errPrvdr.SetError(txtmobilenumber, "MobileNumber must be entered!"); txtmobilenumber.Focus();
                return;
            }
            if (txtConnectionID.Text.Trim() == "")
            {
                errPrvdr.SetError(txtcustomername, "Connection ID must be entered!"); txtcustomername.Focus();
                return;
            }
            FirebaseClient _firebaseClient = new FirebaseClient(sFirebasepath);
            string sPath = "StockReader/Mobile/" + txtConnectionID.Text;
            await _firebaseClient
                   .Child(sPath)
                   .Child(txtmobilenumber.Text.Trim())
                   .DeleteAsync();

            MessageBox.Show("Mobile Number Removed!");
            ClearAll();
        }

        private void PDTLicenseView_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
