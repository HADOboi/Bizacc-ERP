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
    public partial class DeliveryManListView : Form
    {
        int iDeliveryManPerPage = 50;
        int iNoofPages;
        DataTable dtDeliveryMans;
        public int SelectedDeliveryManID { get; set; }
        public string SelectedDeliveryManName { get; set; }
        public DeliveryManListView()
        {
            InitializeComponent();
            string sql = @"select count(id) from TB_ADM_Employee 
                    where FK_MVEmployeeTypeID = " + (int)ENMVEmployeeType.DeliveryMan + @" and Status = 1 ";

            int iCount= DbHelper.ExecuteScalar2(sql).ToInt32();
            sql = @"select top " + iDeliveryManPerPage + @" id,Code,Name from TB_ADM_Employee 
                    where FK_MVEmployeeTypeID=" + (int)ENMVEmployeeType.DeliveryMan + @" and Status=1 
                    order by Name ";
            dtDeliveryMans = DbHelper.FillData(sql);
            LoadDeliveryMan();
            LoadPages(iCount);


        }

        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages = (decimal)itemCount / (decimal)iDeliveryManPerPage;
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
                    string sql = @"select id,Code,Name from TB_ADM_Employee 
                    where FK_MVEmployeeTypeID=" + (int)ENMVEmployeeType.DeliveryMan + @" and Status=1 
                    order by Name 
                    OFFSET     " + (iPageNumber - 1) * iDeliveryManPerPage + @" ROWS      
                    FETCH NEXT " + iDeliveryManPerPage + " ROWS ONLY;";

                    dtDeliveryMans = DbHelper.FillData(sql);
                    LoadDeliveryMan();
                };
                flowpages.Controls.Add(btnPage);
              
            }
            flowpages.Refresh();
        }
        private void LoadDeliveryMan()
        {

            string sql = "";

            flowlayoutwaiters.Controls.Clear();
            foreach (DataRow drow in dtDeliveryMans.Rows)
            {
                POSButtonTouch btnDeliveryMan = new POSButtonTouch();
                btnDeliveryMan.Text = drow["Name"].ToString();
                btnDeliveryMan.Size = new Size(Properties.Settings.Default.WaiterWidth, Properties.Settings.Default.WaiterHeight);
                btnDeliveryMan.ForeColor = Properties.Settings.Default.WaiterForeColor;
                btnDeliveryMan.Cursor = Cursors.Hand;
                btnDeliveryMan.RoundedRadius = 0;
                btnDeliveryMan.BackColor = Properties.Settings.Default.WaiterBackColor;
                btnDeliveryMan.Margin = new Padding(7, 3, 0, 3);
                btnDeliveryMan.Font = Properties.Settings.Default.WaiterFont;
                btnDeliveryMan.lblproduct.Font = Properties.Settings.Default.WaiterFont;
                btnDeliveryMan.Tag = drow;
                int _id = drow["id"].ToString().ToInt32();

                    sql = "select EmployeeImage from TB_ADM_EmployeeDTL where FK_EmployeeID=" + _id;
                    object objImg = DbHelper.ExecuteScalar(sql);

                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnDeliveryMan.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnDeliveryMan.picimg.BackgroundImage = null;
                    }
                    btnDeliveryMan.Clicked += (sndd, ee) =>
                    {
                        DataRow _selectedDeliveryMan = (DataRow)btnDeliveryMan.Tag;
                        if (_selectedDeliveryMan != null)
                        {
                            SelectedDeliveryManID = _selectedDeliveryMan["id"].ToString().ToInt32();
                            SelectedDeliveryManName = _selectedDeliveryMan["Name"].ToString();
                            this.DialogResult = DialogResult.OK;
                        }
                    };
                flowlayoutwaiters.Controls.Add(btnDeliveryMan);
              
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
