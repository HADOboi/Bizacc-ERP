using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMS;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class SearchInvoiceView : FormBase
    {
        List<InvoiceList> _invoices;
        string sNumberFormat;
        public int SelectedID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public SearchInvoiceView(ENMVKOTType _kottype, string _sNumberFormat, bool blnHold=false,int iCurrentWaiter=0)
        {
            InitializeComponent();
            sNumberFormat = _sNumberFormat;
            btnOrder.Selected = true;
            if (iCurrentWaiter != 0)
            {
                btnWaiter.Tag = iCurrentWaiter;
                btnWaiter.Text = Common.getEmployeeNameFromID(iCurrentWaiter);
                chkAll.Checked = false;
                chkAll.Enabled = !Common.blnUsrLockWaiter;
                btnWaiter.Enabled = !Common.blnUsrLockWaiter;
            }
            else
            {
                chkAll.Checked = true;
            }
            
            if (_kottype == 0)
            {
                btnAll.Selected = true;
                btnDineIn.Enabled = true;
                btnDelivery.Enabled = true; btnTakeAway.Enabled = true;
                btnDriveThru.Enabled = true; btnQuickServe.Enabled = true;
            }
            else
            {
                switch(_kottype)
                {
                    case ENMVKOTType.Dinein:
                        btnDineIn.Selected = true;
                        btnDineIn.Enabled = false; btnAll.Enabled = false;
                        btnDelivery.Enabled = false; btnTakeAway.Enabled = false;
                        btnDriveThru.Enabled = false; btnQuickServe.Enabled = false;
                        break;
                    case ENMVKOTType.Delivery:
                        btnDelivery.Selected = true;
                        btnDelivery.Enabled = false; btnAll.Enabled = false;
                        btnDineIn.Enabled = false; btnTakeAway.Enabled = false;
                        btnDriveThru.Enabled = false; btnQuickServe.Enabled = false;
                        break;
                    case ENMVKOTType.TakeAway:
                        btnTakeAway.Selected = true;
                        btnAll.Enabled = false; btnTakeAway.Enabled = false;
                        btnDineIn.Enabled = false; btnDelivery.Enabled = false;
                        btnDriveThru.Enabled = false; btnQuickServe.Enabled = false;
                        break;
                    case ENMVKOTType.DriveThru:
                        btnDriveThru.Selected = true;
                        btnAll.Enabled = false; btnDriveThru.Enabled = false;
                        btnDineIn.Enabled = false; btnDelivery.Enabled = false;
                        btnTakeAway.Enabled = false; btnQuickServe.Enabled = false;
                        break;
                    case ENMVKOTType.QuickServe:
                        btnQuickServe.Selected = true;
                        btnAll.Enabled = false; btnQuickServe.Enabled = false;
                        btnDineIn.Enabled = false; btnDelivery.Enabled = false;
                        btnTakeAway.Enabled = false; btnDriveThru.Enabled = false;
                        break;
                }
            }
            SetHeight(lstbills, 55);
            if(blnHold)
            {
                btnOrder.Selected = false;
                btnBill.Selected = false;
                btnHolded.Selected = true;
                btnOrder.Enabled = false;
                btnBill.Enabled = false;
            }
            else
            {
                if(!Common.blnUsrSearchOrder)
                {
                    btnOrder.Selected = false;
                    btnOrder.Enabled = false;
                   
                }
                if(!Common.blnUsrSearchBill)
                {
                    btnBill.Selected = false;
                    btnBill.Enabled = false;
                    
                }
            }
            btnDineIn.Visible = Common.blnUsrDining;
            btnDelivery.Visible = Common.blnUsrDelivery;
            btnDriveThru.Visible = Common.blnUsrDriveThru;
            btnTakeAway.Visible = Common.blnUsrTakeAway;
            btnQuickServe.Visible = Common.blnUsrQuickServe;

            if (Common.blnUsrDining && Common.blnUsrDelivery && Common.blnUsrDriveThru && Common.blnUsrTakeAway
                && Common.blnUsrQuickServe)
            {
                btnAll.Visible = true;
                
            }
            else
            {
                btnAll.Visible = false;
                btnAll.Selected = false;
            }
           

            LoadBills();
            ShowBills();
            txtsearch.Focus();
        }
        private void SetHeight(ListView listView, int height)
        {
            ImageList imgList = new ImageList();
            imgList.ImageSize = new Size(1, height);
            listView.SmallImageList = imgList;
        }
        private void LoadBills()
        {
            
            _invoices = new List<InvoiceList>();
            string sql = @"select hdr.id,hdr.VoucherNo,hdr.VoucherDate,hdr.GrandTotal,al.LedgerName
            ,ISNULL(mv.Name,'') AS KotType,isnull(tb.Name,'') as TableName 
            ,hdr.MobileNumber
            ,hdr.TockenNumber
            ,isnull(hotelpaid.paid,0) + isnull(paid.Payments,0) as Payments
            ,isnull(emp.Name,'') as Waiter
            ,isnull(hdr.Complimentary,0) as Complimentary
            from TB_RMS_KOTHDR hdr
            inner join TB_ANI_AccountLedger al on hdr.FK_CashAccountID=al.id
            left join TB_ADM_MasterValue mv on mv.id=hdr.FK_MVKOTType
            left join TB_RMS_Table tb on tb.id=hdr.FK_TableID
            left join TB_ADM_Employee emp on emp.id=hdr.FK_WaiterID
            left join (
            select FK_KOTHDRID,sum(isnull(Payment,0)) as Payments from TB_RMS_RMSPayment
            group by FK_KOTHDRID
                ) as paid on paid.FK_KOTHDRID=hdr.id
            left join (
                select sum(isnull(Amount,0)) as paid,FK_TransactionID from 
                TB_HTL_BillAllocation WHERE FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + @"
                group by FK_TransactionID
            ) as hotelpaid on hotelpaid.FK_TransactionID=hdr.id
            where 
            CONVERT(date,VoucherDate) between '" + dtfrom.Value.ToString("yyyyMMdd") + @"' and '" + dtto.Value.ToString("yyyyMMdd") +  "'";
            if(!chkAll.Checked)
            {
                if (btnWaiter.Tag == null) { return; }
                if (btnWaiter.Tag.ToString().ToInt32() == 0) { return; }
                sql = sql + " and hdr.FK_WaiterID=" + btnWaiter.Tag.ToString().ToInt32();
            }
            sql = sql + @" and ( VoucherNo like '%" + txtsearch.Text + "%'" +
                " or MobileNumber like '%" + txtsearch.Text + "%'" +
                " or TockenNumber like '%" + txtsearch.Text + "%' ) ";
            hdrpaid.Width = 0;
            if(btnBill.Selected)
            {
                sql = sql + " and hdr.BilledStatus=1";
                hdrpaid.Width = 100;

            }
            else if(btnOrder.Selected)
            {
                sql = sql + " and hdr.BilledStatus=0 and hdr.isHolded=0 ";
            }
            else
            {
                sql = sql + " and hdr.BilledStatus=0 and hdr.isHolded=1 ";
            }
            if(!btnAll.Selected)
            {
                hdrkottype.Width = 0;
                if (btnDineIn.Selected)
                {
                    sql = sql + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.Dinein;
                    hdrkottype.Width = 90;
                }
                else if(btnTakeAway.Selected)
                {
                    sql = sql + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.TakeAway;
                  
                }
                else if(btnDelivery.Selected)
                {
                    sql = sql + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.Delivery;
                   
                }
                else if(btnDriveThru.Selected)
                {
                    sql = sql + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.DriveThru;
                   
                }
                else if(btnQuickServe.Selected)
                {
                    sql = sql + " and hdr.FK_MVKOTType=" + (int)ENMVKOTType.QuickServe;
                   
                }
                else
                {
                    sql = sql + " and 1=2 ";
                }
            }
            else
            {
                hdrkottype.Width = 90;
            }
            sql = sql + " Order by hdr.id desc ";
            DataTable dtResult = DbHelper.FillData(sql);
            _invoices= dtResult.AsEnumerable()
                .Select(x => new InvoiceList
                {
                    VoucherNo=x["VoucherNo"].ToString(),
                    id= x["id"].ToString(),
                    VoucherDate= x["VoucherDate"].ToString().ToDateTime(),
                    PartyName = x["LedgerName"].ToString(),
                    BillAmount = x["GrandTotal"].ToString().ToDecimal().ToString(sNumberFormat).ToDecimal(),
                    KOTType= x["KotType"].ToString(),
                    TableName=x["TableName"].ToString(),
                    MobileNumber= x["MobileNumber"].ToString(),
                    TockenNumber = x["TockenNumber"].ToString(),
                    Paid = x["Complimentary"].ToString() == "True" ? "Complimentary" : (x["Payments"].ToString().ToString().ToDecimal() == 0 ? "Not Paid" : x["Payments"].ToString().ToString().ToDecimal().ToString(sNumberFormat)),
                    Waiter=x["Waiter"].ToString()

                }).ToList();
        }
        private void ShowBills()
        {
            lstbills.View = View.Details;
            lstbills.Items.Clear();
            foreach (var p in _invoices)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstbills.Items.Add(listViewItem);
            }
            lstbills.FullRowSelect = true;
            if (lstbills.Items.Count > 0)
                lstbills.Items[0].Selected = true;
        }

        private string[] ToStringArray(InvoiceList prd)
        {
            string[] sColumns = new string[] { "id", "VoucherNo", "VoucherDate", "PartyName", "BillAmount", "KOTType","TableName", "MobileNumber", "TockenNumber", "Paid","Waiter" };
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

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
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

        private void SearchInvoiceView_KeyDown(object sender, KeyEventArgs e)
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

       

        private void periodSelect1_Load(object sender, EventArgs e)
        {

        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnQuickServe_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnDriveThru_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnTakeAway_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnDineIn_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void btnHolded_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            LoadBills();
            ShowBills();
            this.Cursor = Cursors.Arrow;
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            btnWaiter.Enabled = !chkAll.Checked;
        }

        private void btnWaiter_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Employee where FK_MVEmployeeTypeID=686 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnWaiter.Text = frm.sSelectedName;
                btnWaiter.Tag = frm.iSelectedID;
                this.Cursor = Cursors.WaitCursor;
                LoadBills();
                ShowBills();
                this.Cursor = Cursors.Arrow;
            }
        }
    }
}
