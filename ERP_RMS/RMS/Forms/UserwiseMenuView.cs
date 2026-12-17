using RMS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class UserwiseMenuView : Form
    {
        public UserwiseMenuView()
        {
            InitializeComponent();
        }
        private void ClearAll()
        {
            chkFloor.Checked = false;
            chktable.Checked = false;
            chkmodifier.Checked = false;
            chkwaiter.Checked = false;
            chkdeliveryman.Checked = false;
            chksalesreport.Checked = false;
            chkclosecash.Checked = false;
            chklockwaiter.Checked = false;
            chkblockitemdelete.Checked = false;
            chkdirectbill.Checked = false;
            chkcomplimentary.Checked = false;
            chkbooking.Checked = false;
            chksettings.Checked = false;
            chktablelist.Checked = false;
            chkdining.Checked = false;
            chktakeaway.Checked = false;
            chkdelivery.Checked = false;
            chkdrivethru.Checked = false;
            chkquickserve.Checked = false;
            chkkot.Checked = false;
            chkRateEdit.Checked = false;

            chksavebill.Checked = false;
            chkupdatebill.Checked = false;
            chksearchbill.Checked = false;
            chkprintbill.Checked = false;
            chkpayment.Checked = false;
            chkdeletebill.Checked = false;

            chksaveorder.Checked = false;
            chkupdateorder.Checked = false;
            chksearchorder.Checked = false;
            chkprintorder.Checked = false;
            chkdeleteorder.Checked = false;

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if(btnUser.Tag.ToString()=="")
            {
                AnimatedMsgBox.Show("User must be selected!");
                return;
            }
            string sql = "delete from TB_RMS_LoginUserSetting where FK_LoginUserID=" + btnUser.Tag.ToString().ToInt32();
            DbHelper.ExecuteNonQuery(sql);
            string sqlField="", sqlValues = "";
            sqlField += "FK_LoginUserID,";sqlValues += btnUser.Tag.ToString().ToInt32() + ",";
            sqlField += "FloorMaster,"; sqlValues += (chkFloor.Checked?1:0) + ",";
            sqlField += "TableMaster,"; sqlValues += (chktable.Checked ? 1 : 0) + ",";
            sqlField += "Modifiers,"; sqlValues += (chkmodifier.Checked ? 1 : 0) + ",";
            sqlField += "WaiterMaster,"; sqlValues += (chkwaiter.Checked ? 1 : 0) + ",";
            sqlField += "DeliveryMan,"; sqlValues += (chkdeliveryman.Checked ? 1 : 0) + ",";
            sqlField += "SalesReport,"; sqlValues += (chksalesreport.Checked ? 1 : 0) + ",";
            sqlField += "CloseCash,"; sqlValues += (chkclosecash.Checked ? 1 : 0) + ",";
            sqlField += "Dining,"; sqlValues += (chkdining.Checked ? 1 : 0) + ",";
            sqlField += "TakeAway,"; sqlValues += (chktakeaway.Checked ? 1 : 0) + ",";
            sqlField += "Delivery,"; sqlValues += (chkdelivery.Checked ? 1 : 0) + ",";
            sqlField += "DriveThru,"; sqlValues += (chkdrivethru.Checked ? 1 : 0) + ",";
            sqlField += "QuickServe,"; sqlValues += (chkquickserve.Checked ? 1 : 0) + ",";
            sqlField += "KOT,"; sqlValues += (chkkot.Checked ? 1 : 0) + ",";
            sqlField += "Booking,"; sqlValues += (chkbooking.Checked ? 1 : 0) + ",";
            sqlField += "Settings,"; sqlValues += (chksettings.Checked ? 1 : 0) + ",";
            sqlField += "TableList,"; sqlValues += (chktablelist.Checked ? 1 : 0) + ",";
            sqlField += "SavOrder,"; sqlValues += (chksaveorder.Checked ? 1 : 0) + ",";
            sqlField += "UpdateOrder,"; sqlValues += (chkupdateorder.Checked ? 1 : 0) + ",";
            sqlField += "SearchOrder,"; sqlValues += (chksearchorder.Checked ? 1 : 0) + ",";
            sqlField += "PrintOrder,"; sqlValues += (chkprintorder.Checked ? 1 : 0) + ",";
            sqlField += "DeleteOrder,"; sqlValues += (chkdeleteorder.Checked ? 1 : 0) + ",";
            sqlField += "SavBill,"; sqlValues += (chksavebill.Checked ? 1 : 0) + ",";
            sqlField += "UpdateBill,"; sqlValues += (chkupdatebill.Checked ? 1 : 0) + ",";
            sqlField += "SearchBill,"; sqlValues += (chksearchbill.Checked ? 1 : 0) + ",";
            sqlField += "PrintBill,"; sqlValues += (chkprintbill.Checked ? 1 : 0) + ",";
            sqlField += "DeleteBill,"; sqlValues += (chkdeletebill.Checked ? 1 : 0) + ",";
            sqlField += "Payment,"; sqlValues += (chkpayment.Checked ? 1 : 0) + ",";
            sqlField += "LockWaiter,"; sqlValues += (chklockwaiter.Checked ? 1 : 0) + ",";
            sqlField += "blockitemdelete,"; sqlValues += (chkblockitemdelete.Checked ? 1 : 0) + ",";
            sqlField += "DirectBill,"; sqlValues += (chkdirectbill.Checked ? 1 : 0) + ",";
            sqlField += "Complimentary,"; sqlValues += (chkcomplimentary.Checked ? 1 : 0) + ",";
            sqlField += "RateEdit"; sqlValues += (chkRateEdit.Checked ? 1 : 0) + "";
            sql = "insert into TB_RMS_LoginUserSetting(" + sqlField + ") values(" + sqlValues + ")";
            DbHelper.ExecuteNonQuery(sql);
            AnimatedMsgBox.Show("User Settings Updated!");
            btnUser.Tag = "";
            btnUser.Text = "Select User";
            ClearAll();
            Common.LoadUserSetting();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void UserwiseMenuView_Load(object sender, EventArgs e)
        {
            btnUser.Tag = "";
            btnUser.Text = "Select User";
            ClearAll();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            btnUser.Tag = "";
            btnUser.Text = "Select User";
            ClearAll();

        }
        private void LoadUserSettings(int iUserID)
        {
            DataTable dtLoginUserSetting = new DataTable();
            string sql = @" select FloorMaster, TableMaster, Modifiers, WaiterMaster, DeliveryMan, SalesReport
        , CloseCash, Dining, TakeAway, Delivery, DriveThru, QuickServe, Booking, Settings, TableList, RateEdit 
                ,SavOrder,UpdateOrder,SearchOrder,PrintOrder,DeleteOrder,SavBill,UpdateBill,SearchBill,PrintBill
            ,DeleteBill,Payment,LockWaiter,blockitemdelete,KOT,isnull(DirectBill,0) as DirectBill
                ,isnull(Complimentary,0) as Complimentary
                from TB_RMS_LoginUserSetting where FK_LoginUserID=" + iUserID;
            dtLoginUserSetting = DbHelper.FillData(sql);
            if (dtLoginUserSetting.Rows.Count > 0)
            {
                chkFloor.Checked = dtLoginUserSetting.Rows[0]["FloorMaster"].ToString().ToBool();
                chktable.Checked = dtLoginUserSetting.Rows[0]["TableMaster"].ToString().ToBool();
                chkmodifier.Checked = dtLoginUserSetting.Rows[0]["Modifiers"].ToString().ToBool();
                chkwaiter.Checked = dtLoginUserSetting.Rows[0]["WaiterMaster"].ToString().ToBool();
                chkdeliveryman.Checked = dtLoginUserSetting.Rows[0]["DeliveryMan"].ToString().ToBool();
                chksalesreport.Checked = dtLoginUserSetting.Rows[0]["SalesReport"].ToString().ToBool();
                chkclosecash.Checked = dtLoginUserSetting.Rows[0]["CloseCash"].ToString().ToBool();
                chkdining.Checked = dtLoginUserSetting.Rows[0]["Dining"].ToString().ToBool();
                chktakeaway.Checked = dtLoginUserSetting.Rows[0]["TakeAway"].ToString().ToBool();
                chkdelivery.Checked = dtLoginUserSetting.Rows[0]["Delivery"].ToString().ToBool();
                chkdrivethru.Checked = dtLoginUserSetting.Rows[0]["DriveThru"].ToString().ToBool();
                chkquickserve.Checked = dtLoginUserSetting.Rows[0]["QuickServe"].ToString().ToBool();
                chkkot.Checked = dtLoginUserSetting.Rows[0]["KOT"].ToString().ToBool();
                chkbooking.Checked = dtLoginUserSetting.Rows[0]["Booking"].ToString().ToBool();
                chksettings.Checked = dtLoginUserSetting.Rows[0]["Settings"].ToString().ToBool();
                chktablelist.Checked = dtLoginUserSetting.Rows[0]["TableList"].ToString().ToBool();
                chkRateEdit.Checked = dtLoginUserSetting.Rows[0]["RateEdit"].ToString().ToBool();

                chksaveorder.Checked= dtLoginUserSetting.Rows[0]["SavOrder"].ToString().ToBool();
                chkupdateorder.Checked = dtLoginUserSetting.Rows[0]["UpdateOrder"].ToString().ToBool();
                chksearchorder.Checked = dtLoginUserSetting.Rows[0]["SearchOrder"].ToString().ToBool();
                chkprintorder.Checked = dtLoginUserSetting.Rows[0]["PrintOrder"].ToString().ToBool();
                chkdeleteorder.Checked = dtLoginUserSetting.Rows[0]["DeleteOrder"].ToString().ToBool();
                chksavebill.Checked = dtLoginUserSetting.Rows[0]["SavBill"].ToString().ToBool();
                chkupdatebill.Checked = dtLoginUserSetting.Rows[0]["UpdateBill"].ToString().ToBool();
                chksearchbill.Checked = dtLoginUserSetting.Rows[0]["SearchBill"].ToString().ToBool();
                chkprintbill.Checked = dtLoginUserSetting.Rows[0]["PrintBill"].ToString().ToBool();
                chkdeletebill.Checked = dtLoginUserSetting.Rows[0]["DeleteBill"].ToString().ToBool();
                chkpayment.Checked = dtLoginUserSetting.Rows[0]["Payment"].ToString().ToBool();
                chklockwaiter.Checked = dtLoginUserSetting.Rows[0]["LockWaiter"].ToString().ToBool();
                chkblockitemdelete.Checked = dtLoginUserSetting.Rows[0]["blockitemdelete"].ToString().ToBool();
                chkdirectbill.Checked = dtLoginUserSetting.Rows[0]["DirectBill"].ToString().ToBool();
                chkcomplimentary.Checked= dtLoginUserSetting.Rows[0]["Complimentary"].ToString().ToBool();

            }
        }
        private void btnUser_Click(object sender, EventArgs e)
        {
            string sql = "select id,UserName as Name from TB_ADM_LOGINUSER where id not in(" + (int)ENLoginUser.Administrator + "," + (int)ENLoginUser.PowerUser + ") order by id asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ClearAll();
                btnUser.Text = frm.sSelectedName;
                btnUser.Tag = frm.iSelectedID;
                LoadUserSettings(frm.iSelectedID);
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
    }
}
