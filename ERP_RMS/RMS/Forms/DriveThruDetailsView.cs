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
    public partial class DriveThruDetailsView : Form
    {
        ENMVKOTType m_kottype;
        public DriveThruDetailsClass entDriveThruDetails { get; set; }
        public DriveThruDetailsView(DriveThruDetailsClass _driveThruDetails,ENMVKOTType _kottype)
        {
            InitializeComponent();
            m_kottype = _kottype;
            txtvehicleName.Focus();
            entDriveThruDetails = _driveThruDetails;
            txtvehicleName.Text = _driveThruDetails.VehicleName;
            txtvehicleNo.Text = _driveThruDetails.VehicleNo;
            txtmobileNo.Text = _driveThruDetails.MobileNo;
            txtvehicleName.Focus();
        }
        private void fillTakeAwaydetails()
        {
            if (txtmobileNo.Text.Trim() == "") { return; }
            if (txtvehicleName.Text.Trim() != "") { return; }
            string sql = @"select top 1 VehicleName,VehicleNo from TB_RMS_KOTHDR where VehicleMobileNo='" + txtmobileNo.Text + "'";
            DataTable dt = new DataTable();
            dt=DbHelper.FillData(sql);
            if(dt.Rows.Count>0)
            {
                txtvehicleName.Text=dt.Rows[0]["VehicleName"].ToString();
                txtvehicleNo.Text = dt.Rows[0]["VehicleNo"].ToString();
            }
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
            if (m_kottype == ENMVKOTType.DriveThru)
            {
                if (txtvehicleNo.Text.Trim() == "")
                {
                    AnimatedMsgBox.Show("Vehicle No can't be blank!");
                    txtvehicleNo.Focus();
                    return;
                }
                if (txtvehicleName.Text.Trim() == "")
                {
                    AnimatedMsgBox.Show("Vehicle Name can't blank!");
                    txtvehicleName.Focus();
                    return;
                }
               
            }
            else if(m_kottype==ENMVKOTType.TakeAway)
            {
                if (txtmobileNo.Text.Trim() == "")
                {
                    AnimatedMsgBox.Show("Mobile No can't be blank for take away!");
                    txtmobileNo.Focus();
                    return;
                }
            }
            entDriveThruDetails.VehicleName = txtvehicleName.Text;
            entDriveThruDetails.VehicleNo = txtvehicleNo.Text;
            entDriveThruDetails.MobileNo = txtmobileNo.Text;
            this.DialogResult = DialogResult.OK;
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void txtmobileNo_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                fillTakeAwaydetails();
            }
        }
    }
}
