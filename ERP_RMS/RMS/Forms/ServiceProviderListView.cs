using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;

namespace RMS.Forms
{
    public partial class ServiceProviderListView : Form
    {
        int iServiceProviderPerPage = 50;
        int iNoofPages;
        DataTable dtServiceProviders;
        public int SelectedServiceProviderID { get; set; }
        public string SelectedServiceProviderName { get; set; }
        public ServiceProviderListView()
        {
            InitializeComponent();
            string sql = @"select count(*) from TB_ANI_AccountLedger al
            inner join TB_ADM_Party p on p.FK_Account=al.id
            Where p.ServiceProvider=1
            ";

            int iCount= DbHelper.ExecuteScalar2(sql).ToInt32() + 1;
            sql = @"select top " + iServiceProviderPerPage + @"  al.id,al.LedgerName as Name,p.id as PartyID from TB_ANI_AccountLedger al
            inner join TB_ADM_Party p on p.FK_Account=al.id
            Where p.ServiceProvider=1
            union all
            Select 0 as id,'None' as Name,0 as PartyID
            order by Name asc";
            dtServiceProviders = DbHelper.FillData(sql);
            LoadServiceProviders();
            LoadPages(iCount);


        }

        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages = (decimal)itemCount / (decimal)iServiceProviderPerPage;
            decimal dcrounded = dcmNoofPages - Math2.Round(dcmNoofPages, 0);
            if (dcrounded != 0)
            {
                dcmNoofPages = dcmNoofPages + 1;
            }
            iNoofPages = (int)dcmNoofPages;
            flowpages.Controls.Clear();
            for (int i = 1; i <= iNoofPages; i++)
            {
                atPOSButton btnPage = new atPOSButton();
                btnPage.Text = i.ToString();
                btnPage.Size = new Size(60, 40);
                btnPage.Cursor = Cursors.Hand;
                btnPage.BackColor = Color.FromArgb(61, 77, 125);
                btnPage.ForeColor = Color.White;
                btnPage.Click += (sdd, ee) =>
                {
                    int iPageNumber = btnPage.Text.ToInt32();
                    string sql = @"select al.id,al.LedgerName as Name,p.id as PartyID from TB_ANI_AccountLedger al
                        inner join TB_ADM_Party p on p.FK_Account=al.id
                        Where p.ServiceProvider=1
                        union all
                        Select 0 as id,'None' as Name,0 as PartyID
                        order by Name
                        OFFSET     " + (iPageNumber - 1) * iServiceProviderPerPage + @" ROWS      
                        FETCH NEXT " + iServiceProviderPerPage + " ROWS ONLY;";

                    dtServiceProviders = DbHelper.FillData(sql);
                    LoadServiceProviders();
                };
                flowpages.Controls.Add(btnPage);
              
            }
            flowpages.Refresh();
        }
        private void LoadServiceProviders()
        {
            string sql = "";
            flowlayoutwaiters.Controls.Clear();
            foreach (DataRow drow in dtServiceProviders.Rows)
            {
                POSButtonTouch btnServiceProvider = new POSButtonTouch();
                btnServiceProvider.Text = drow["Name"].ToString();
                btnServiceProvider.Size = new Size(Properties.Settings.Default.WaiterWidth, Properties.Settings.Default.WaiterHeight);
                btnServiceProvider.ForeColor = Properties.Settings.Default.WaiterForeColor;
                btnServiceProvider.Cursor = Cursors.Hand;
                btnServiceProvider.RoundedRadius = 0;
                btnServiceProvider.BackColor = Properties.Settings.Default.WaiterBackColor;
                btnServiceProvider.Margin = new Padding(7, 3, 0, 3);
                btnServiceProvider.Font = Properties.Settings.Default.WaiterFont;
                btnServiceProvider.lblproduct.Font = Properties.Settings.Default.WaiterFont;
                btnServiceProvider.Tag = drow;
                int _partyid = drow["PartyID"].ToString().ToInt32();

                    sql = "select PartyImage from TB_ADM_PartyDTL where FK_PartyID=" + _partyid;
                    object objImg = DbHelper.ExecuteScalar(sql);

                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnServiceProvider.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnServiceProvider.picimg.BackgroundImage = null;
                    }
                    btnServiceProvider.Clicked += (sndd, ee) =>
                    {
                        DataRow _selectedDeliveryMan = (DataRow)btnServiceProvider.Tag;
                        if (_selectedDeliveryMan != null)
                        {
                            SelectedServiceProviderID = _selectedDeliveryMan["id"].ToString().ToInt32();
                            SelectedServiceProviderName = _selectedDeliveryMan["Name"].ToString();
                            this.DialogResult = DialogResult.OK;
                        }
                    };
                flowlayoutwaiters.Controls.Add(btnServiceProvider);
              
            }
            flowlayoutwaiters.Refresh();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
