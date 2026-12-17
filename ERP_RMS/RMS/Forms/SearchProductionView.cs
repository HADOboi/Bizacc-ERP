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
    public partial class SearchProductionView : Form
    {
        List<ProductionList> entProductions;
        string sNumberFormat;
        string sQtyFormat;
        public int SelectedID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public SearchProductionView(string _snumberformat,string _sQtyFormat)
        {
            InitializeComponent();
            sNumberFormat = _snumberformat;
            sQtyFormat = _sQtyFormat;
            LoadBills();
            ShowBills();

        }
        private void LoadBills()
        {
            entProductions = new List<ProductionList>();
            DataTable dt = new DataTable();
            string sql = @"select hdr.id, hdr.VoucherNo,hdr.VoucherDate
            ,p.Code as ProductCode
            ,p.Name as ProductName
            ,isnull(pu.Name,'') as Unit
            ,hdr.Rate
            ,hdr.Qty
            ,hdr.Amount
             from TB_ANI_BundlingHDR hdr
            inner join TB_ADM_Product p on hdr.FK_ProductID=p.id
            left join TB_ADM_ProductUnits pu on hdr.FK_UnitID=pu.id and pu.FK_ProductID=p.id ";
            sql = sql + " where convert(date,hdr.VoucherDate) between '" + dtfrom.Value.ToString("yyyyMMdd") + "' and '" + dtto.Value.ToString("yyyyMMdd") + "'";
            sql = sql + " and ( hdr.VoucherNo like '%" + txtsearch.Text + "%' or p.Name like '%" + txtsearch.Text + "%') order by hdr.id desc ";
            
            dt = DbHelper.FillData(sql);
            entProductions= dt.AsEnumerable().Select(x => new ProductionList
            {
                id=x["id"].ToString().ToInt32(),
                VoucherNo=x["VoucherNo"].ToString(),
                VoucherDate=x["VoucherDate"].ToString().ToDateTime(),
                ProductCode=x["ProductCode"].ToString(),
                ProductName=x["ProductName"].ToString(),
                dcmQty=x["Qty"].ToString().ToDecimal().ToString(sQtyFormat),
                dcmRate = x["Rate"].ToString().ToDecimal().ToString(sNumberFormat),
                dcmAmount=x["Amount"].ToString().ToDecimal().ToString(sNumberFormat)
            }).ToList();


        }
        private void ShowBills()
        {
            lstbills.View = View.Details;
            lstbills.Items.Clear();
            foreach (var p in entProductions)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstbills.Items.Add(listViewItem);
            }
            lstbills.FullRowSelect = true;
            if (lstbills.Items.Count > 0)
                lstbills.Items[0].Selected = true;
        }
        private string[] ToStringArray(ProductionList prd)
        {
            string[] sColumns = new string[] { "id", "VoucherNo", "VoucherDate", "ProductCode", "ProductName", "dcmQty", "dcmRate", "dcmAmount"};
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

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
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

        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstbills.Items.Count <= 0)
            {
                if (e.KeyCode == Keys.Return)
                {
                    SelectedID = 0;
                    SelectedVoucherNo = "";
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                }
            }
            if (lstbills.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstbills.SelectedItems[0].Index;
                    if (index < lstbills.Items.Count - 1)
                    {
                        this.lstbills.Items[index].Selected = false;
                        index = index + 1;
                        this.lstbills.Items[index].Selected = true;
                        lstbills.EnsureVisible(index);
                    }
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstbills.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstbills.Items[index].Selected = false;
                        index = index - 1;
                        this.lstbills.Items[index].Selected = true;
                        lstbills.EnsureVisible(index);
                    }
                    break;
                case Keys.Return:
                    SelectedID = lstbills.SelectedItems[0].Text.ToInt32();
                    SelectedVoucherNo = lstbills.SelectedItems[0].SubItems[1].Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstbills_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (lstbills.SelectedItems.Count <= 0) { return; }
            SelectedID = lstbills.SelectedItems[0].Text.ToInt32();
            SelectedVoucherNo = lstbills.SelectedItems[0].SubItems[1].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void dtfrom_ValueChanged(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void dtto_ValueChanged(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }
    }
}
