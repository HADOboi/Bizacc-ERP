using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class DeliveryDetailsView : Form
    {
        public DeliveryDetailsClass entDeliveryDetails { get; set; }
        public DeliveryDetailsView(DeliveryDetailsClass _deliveryDetails)
        {
            InitializeComponent();
            txtcustomerName.Focus();
            entDeliveryDetails = _deliveryDetails;
            txtcustomerName.Text = _deliveryDetails.sCustomerName;
            txtmobileNumber.Text = _deliveryDetails.sMobileNumber;
            txtAddress.Text = _deliveryDetails.sAddress;
            txtLocation.Text = _deliveryDetails.sLocation;
            txtroad.Text = _deliveryDetails.sRoad;
            txtbuilding.Text = _deliveryDetails.sBuilding;
            txtflat.Text = _deliveryDetails.sFlat;
            txtcustomerName.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtcustomerName.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Customer name can't blank!");
                return;
            }
            if (txtLocation.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Location can't blank!");
                return;
            }
           

            entDeliveryDetails.sCustomerName = txtcustomerName.Text;
            entDeliveryDetails.sMobileNumber = txtmobileNumber.Text;
            entDeliveryDetails.sLocation = txtLocation.Text;
            entDeliveryDetails.sAddress = txtAddress.Text;
            entDeliveryDetails.sRoad = txtroad.Text;
            entDeliveryDetails.sBuilding = txtbuilding.Text;
            entDeliveryDetails.sFlat = txtflat.Text;


            this.DialogResult = DialogResult.OK;
        }
        
        private void fillDeliveryDetails()
        {
            if (txtmobileNumber.Text.Trim() == "") { return; }
            if (txtcustomerName.Text.Trim() != "") { return; }
            DataTable dt = new DataTable();
            string sql = @"select top 1 DeliveryCustomerName,DeliveryAddress,DeliveryLocation 
                from TB_RMS_KOTHDR WHERE DeliveryMobileNumber ='" + txtmobileNumber.Text + "'";
            dt = DbHelper.FillData(sql);
            if(dt.Rows.Count>0)
            {
                txtcustomerName.Text = dt.Rows[0]["DeliveryCustomerName"].ToString();
                txtAddress.Text = dt.Rows[0]["DeliveryAddress"].ToString();
                txtLocation.Text = dt.Rows[0]["DeliveryLocation"].ToString();
            }
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void txtmobileNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                fillDeliveryDetails();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DeliveryDetailsSearchView frm = new DeliveryDetailsSearchView();
            if(frm.ShowDialog()==DialogResult.OK)
            {
                txtmobileNumber.Text = frm.sSelectedMobileNumber;
                fillDeliveryDetails();
            }
        }
    }
}
