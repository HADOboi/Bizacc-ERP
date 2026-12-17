using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.SubForms
{
    public partial class SearchBookingView : FormBase
    {
        List<BookingList> entBookings;
        public int SelectedID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public SearchBookingView()
        {
            InitializeComponent();
            SetHeight(lstbills, 55);
        }
        private void SetHeight(ListView listView, int height)
        {
            ImageList imgList = new ImageList();
            imgList.ImageSize = new Size(1, height);
            listView.SmallImageList = imgList;
        }

        private void LoadBookings()
        {
            string sql = @"select bk.id,bk.VoucherNo,bk.VoucherDate,bk.CustomerName,bk.BookingDate,tb.Name as TableName,bk.status from TB_RMS_Booking bk
                        inner join TB_RMS_Table tb on bk.FK_TableID = tb.id
             where convert(date,bk.VoucherDate) between '" + dtfrom.Value.ToString("yyyyMMdd") + "' and '" + dtto.Value.ToString("yyyyMMdd") + @"'";
            if(txtsearch.Text!="")
            {
                sql += " and (bk.CustomerName like '%" + txtsearch.Text + "%' or bk.VoucherNo like '%" + txtsearch.Text + "%' )";
            }
            if(radActive.Checked)
            {
                sql += " and bk.status=1";
            }
            else if(radInActive.Checked)
            {
                sql += " and bk.status=0";
            }
            sql += " order by bk.id asc ";
            DataTable dtBookings = new DataTable();
            dtBookings= DbHelper.FillData(sql);
            entBookings = dtBookings.AsEnumerable()
               .Select(x => new BookingList
               {
                   id = x["id"].ToString(),
                   VoucherNo = x["VoucherNo"].ToString(),
                   VoucherDate = x["VoucherDate"].ToString().ToDateTime(),
                   CustomerName = x["CustomerName"].ToString(),
                   BookingDate = x["BookingDate"].ToString().ToDateTime(),
                   TableName = x["TableName"].ToString(),
                   Status = x["status"].ToString().ToBool()?"Active":"InActive",

               }).ToList();

        }
        private void ShowBookings()
        {
            lstbills.View = View.Details;
            lstbills.Items.Clear();
            foreach (var p in entBookings)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstbills.Items.Add(listViewItem);
            }
            lstbills.FullRowSelect = true;
            if (lstbills.Items.Count > 0)
                lstbills.Items[0].Selected = true;
        }
        private string[] ToStringArray(BookingList prd)
        {
            string[] sColumns = new string[] { "id", "VoucherNo", "VoucherDate", "CustomerName", "BookingDate", "TableName", "Status"};
            return prd.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(prd, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (lstbills.SelectedItems.Count <= 0) { return; }
            SelectedID = lstbills.SelectedItems[0].Text.ToInt32();
            SelectedVoucherNo = lstbills.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void lstbills_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstbills.SelectedItems.Count <= 0) { return; }
            SelectedID = lstbills.SelectedItems[0].Text.ToInt32();
            SelectedVoucherNo = lstbills.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void SearchBookingView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
            if (e.KeyCode == Keys.F12)
            {
                btnOk_Click(sender, e);
            }
        }

        private void dtfrom_ValueChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void dtto_ValueChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void radActive_CheckedChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void radInActive_CheckedChanged(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }

        private void SearchBookingView_Load(object sender, EventArgs e)
        {
            LoadBookings();
            ShowBookings();
        }
    }
}
