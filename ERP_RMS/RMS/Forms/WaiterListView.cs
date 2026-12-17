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
    public partial class WaiterListView : Form
    {
        int iWaitersPerPage = 50;
        int iNoofPages;
        DataTable dtWaiters;
        public int SelectedWaiterID { get; set; }
        public string SelectedWaiterName { get; set; }
        public WaiterListView()
        {
            InitializeComponent();
            string sql = @"select count(id) from TB_ADM_Employee 
                    where FK_MVEmployeeTypeID = " + (int)ENMVEmployeeType.Waiter + @" and Status = 1 ";

            int iWaiterCount= DbHelper.ExecuteScalar2(sql).ToInt32();
            sql = @"select top " + iWaitersPerPage + @" id,Code,Name from TB_ADM_Employee 
                    where FK_MVEmployeeTypeID=" + (int)ENMVEmployeeType.Waiter + @" and Status=1 
                    order by Name ";
            dtWaiters = DbHelper.FillData(sql);
            LoadWaiters();
            LoadPages(iWaiterCount);


        }

        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages = (decimal)itemCount / (decimal)iWaitersPerPage;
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
                    where FK_MVEmployeeTypeID=" + (int)ENMVEmployeeType.Waiter + @" and Status=1 
                    order by Name 
                    OFFSET     " + (iPageNumber - 1) * iWaitersPerPage + @" ROWS      
                    FETCH NEXT " + iWaitersPerPage + " ROWS ONLY;";

                    dtWaiters = DbHelper.FillData(sql);
                    LoadWaiters();
                };
                flowpages.Controls.Add(btnPage);
              
            }
            flowpages.Refresh();
        }
        private void LoadWaiters()
        {

            string sql = "";

            flowlayoutwaiters.Controls.Clear();
            foreach (DataRow drow in dtWaiters.Rows)
            {
                POSButtonTouch btnWaiter = new POSButtonTouch();
                btnWaiter.Text = drow["Name"].ToString();
                btnWaiter.Size = new Size(Properties.Settings.Default.WaiterWidth, Properties.Settings.Default.WaiterHeight);
                btnWaiter.ForeColor = Properties.Settings.Default.WaiterForeColor;
                btnWaiter.Cursor = Cursors.Hand;
                btnWaiter.RoundedRadius = 0;
                btnWaiter.BackColor = Properties.Settings.Default.WaiterBackColor;
                btnWaiter.Margin = new Padding(7, 3, 0, 3);
                btnWaiter.Font = Properties.Settings.Default.WaiterFont;
                btnWaiter.lblproduct.Font = Properties.Settings.Default.WaiterFont;
                btnWaiter.Tag = drow;
                int _id = drow["id"].ToString().ToInt32();

                    sql = "select EmployeeImage from TB_ADM_EmployeeDTL where FK_EmployeeID=" + _id;
                    object objImg = DbHelper.ExecuteScalar(sql);

                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnWaiter.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnWaiter.picimg.BackgroundImage = null;
                    }
                    btnWaiter.Clicked += (sndd, ee) =>
                    {
                        DataRow _selectedWaiter = (DataRow)btnWaiter.Tag;
                        if (_selectedWaiter != null)
                        {
                            SelectedWaiterID = _selectedWaiter["id"].ToString().ToInt32();
                            SelectedWaiterName = _selectedWaiter["Name"].ToString();
                            this.DialogResult = DialogResult.OK;
                        }
                    };
                flowlayoutwaiters.Controls.Add(btnWaiter);
              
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
