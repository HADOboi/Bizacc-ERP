using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Forms;
using RMS.Controls;
namespace RMS
{
    public partial class MainView : Form
    {
        public MainView()
        {
            InitializeComponent();
        }
        private bool Login()
        {
            LoginView frmLog = new LoginView();
            if (frmLog.ShowDialog() == DialogResult.OK)
            {
                Common.isLogined = true;
                Common.iCurrentUserID = frmLog.iSelectedUserID;
                Common.sCurrentUserName = frmLog.selectedUserName;
                btnTableList.Enabled = true;
                btnSales.Enabled = true;
                btnTableList.Enabled = true;
                btnMasters.Enabled = true;
                btnSales.Enabled = true;
                btnStockList.Enabled = true;
                btnCloseCash.Enabled = true;
                btnSettings.Enabled = true;
                btnLogIn.Text = "LogOut";
                lblusername.Text = "User : " + Common.sCurrentUserName;
                string sql = @"select CompanyName,Address1,Address2,Address3,City,State,FK_Country,FK_Currency,NoofDecimals
                    , NoofDecimalinQty, GSTNumber, VATNumber from TB_ADM_Company ";
                DataTable dtCompany = new DataTable();
                dtCompany= DbHelper.FillData(sql);
                if(dtCompany.Rows.Count>0)
                {
                    Common.sCompanyName = dtCompany.Rows[0]["CompanyName"].ToString();
                    Common.sAddress1 = dtCompany.Rows[0]["Address1"].ToString();
                    Common.sAddress2 = dtCompany.Rows[0]["Address2"].ToString();
                    Common.sAddress3 = dtCompany.Rows[0]["Address3"].ToString();
                    Common.sCity = dtCompany.Rows[0]["City"].ToString();
                    Common.sState = dtCompany.Rows[0]["State"].ToString();
                    Common.iCountryID = dtCompany.Rows[0]["FK_Country"].ToString().ToInt32();
                    Common.iCurrencyID = dtCompany.Rows[0]["FK_Currency"].ToString().ToInt32();
                    Common.iNoofDecimals = dtCompany.Rows[0]["NoofDecimals"].ToString().ToInt32();
                    Common.iNoofDecimalsQty = dtCompany.Rows[0]["NoofDecimalinQty"].ToString().ToInt32();
                    Common.sGSTNumber = dtCompany.Rows[0]["GSTNumber"].ToString();
                    Common.sVatNumber = dtCompany.Rows[0]["VATNumber"].ToString();

                }
                sql = @"select p.id, isnull(grp.PrinterName,'') as PrinterName,grp.Name as GroupName from TB_ADM_Product p 
                    inner join TB_ADM_ProductGroup grp on p.FK_ProductGroupID=grp.id
                        where isnull(grp.PrinterName,'')<>'' order by p.id asc ";
               DataTable dtResult = DbHelper.FillData(sql);
                Common.entGroupPrinterMapping = new Dictionary<int, GroupPrinterMapp>();
                foreach(DataRow drow in dtResult.Rows)
                {
                    GroupPrinterMapp mapp = new GroupPrinterMapp();
                    mapp.id = drow["id"].ToString().ToInt32();
                    mapp.GroupName = drow["id"].ToString();
                    mapp.PrinterName = drow["id"].ToString();
                    Common.entGroupPrinterMapping.Add(mapp.id, mapp);

                }
                sql = @"select id, Name as GroupName,isnull(PrinterName,'') as PrinterName from TB_ADM_ProductGroup 
                    where isnull(PrinterName,'')<>'' order by Name asc
                    ";
                Common.dtGroupPrinters = DbHelper.FillData(sql);
                Common.LoadANISettings();
                Common.LoadAllCashAccounts();
                return true;
            }
            else
            {
                return false;
            }
        }
        private void LogOut()
        {
            btnTableList.Enabled = false;
            btnSales.Enabled = false;
            btnTableList.Enabled = false;
            btnMasters.Enabled = false;
            btnSales.Enabled = false;
            btnStockList.Enabled = false;
            btnCloseCash.Enabled = false;
            btnSettings.Enabled = false;
            btnLogIn.Text = "LogIn";
            Common.isLogined =false;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void MainView_Load(object sender, EventArgs e)
        {
            OpenCompanyView frm = new OpenCompanyView();
            if(frm.ShowDialog()==DialogResult.OK)
            {
                DbHelper.sConnectionstring = @"Server=" + frm.selectedServerName + ";Integrated Security=False;User ID=" + DbHelper.sSqlUserName + ";Password=" + DbHelper.sSqlPassword + ";database=" + frm.selectedDatabaseName + ";";
                Login();
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            if(Common.isLogined)
            {
                LogOut();
            }
            else
            {
                Login();
            }
        }

        private void btnMasters_Click(object sender, EventArgs e)
        {
            MastersView frm = new MastersView();
            frm.ShowDialog();
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsView frm = new SettingsView();
            if(frm.ShowDialog()==DialogResult.OK)
            {

            }
        }

        private void btnTableList_Click(object sender, EventArgs e)
        {
            TableSelectionView frm = new TableSelectionView(0);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                KOTView objKot = new KOTView(frm.SelectedTableID, frm.SelectedTableName,frm.iNoofChairs,ENMVKOTType.Dinein);
                objKot.ShowDialog();
            }
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            KOTView objKot = new KOTView(0, "",0,ENMVKOTType.Dinein);
            objKot.ShowDialog();
        }

        private void btnCloseCash_Click(object sender, EventArgs e)
        {

        }
    }
}
