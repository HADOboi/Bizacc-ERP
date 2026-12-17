using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class DiscountVoucherSearchView : FormBase
    {
        #region Private Variables
        List<DiscountVoucher> entCurrent;
        atACCContextEntities db;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        #endregion
        #region Public Properties
        public int SelectedDiscountVoucherID { get; set; }
        public string SelectedCustomerName { get; set; }
        public string SelectedMobileNo { get; set; }
        
        #endregion
        public DiscountVoucherSearchView(string CurrentCustomer)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            if (txtItem.Text == CurrentCustomer)
                SearchListView();
            else
                txtItem.Text = CurrentCustomer;
            SelectEnd();
        }
        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length;

        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text));
            sqlHelper.SqlParameters.Add(new SqlParameter("FinancialYearEndDate", GlobalFunctions.dtFinancialToDate.ToString("yyyy-MM-dd")));
            sqlHelper.SPName = "Sp_SearchDiscountVoucher";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new DiscountVoucher
                {
                    id = x["id"].ToString().ToInt32(),
                    CustomerName = x["CustomerName"].ToString(),
                    MobileNo = x["MobileNo"].ToString(),
                    ExpiryDate =  x["ExpiryDate"].ToString2().toDateTime(),
                    Remarks = x["Remarks"].ToString()
                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (DiscountVoucher cust in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(cust));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(DiscountVoucher cust)
        {
            string[] sColumns = new string[] { "id", "MobileNo", "CustomerName", "ExpiryDate", "Remarks" };
            return cust.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(cust, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        #endregion

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0)
            {
                if (e.KeyCode == Keys.Return)
                {
                    DiscountVoucherView cust = new DiscountVoucherView(txtItem.Text, false);
                    if (cust.ShowDialog() == DialogResult.OK)
                    {
                        SelectedDiscountVoucherID = cust.iCurrentDiscountVoucherID;
                        SelectedCustomerName = cust.strCurrentCustomerName;
                        SelectedMobileNo = cust.strCurrentMobileNo;
                        this.DialogResult = DialogResult.OK;
                        e.Handled = true;
                    }
                    
                }
                return;
            }
            if (lstItemSearch.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index < lstItemSearch.Items.Count - 1)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index + 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstItemSearch.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstItemSearch.Items[index].Selected = false;
                        index = index - 1;
                        this.lstItemSearch.Items[index].Selected = true;
                        lstItemSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Return:
                    SelectedDiscountVoucherID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedMobileNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    SelectedCustomerName = lstItemSearch.SelectedItems[0].SubItems[2].Text;                    
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedDiscountVoucherID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedMobileNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            SelectedCustomerName = lstItemSearch.SelectedItems[0].SubItems[2].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void DiscountVoucherSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void DiscountVoucherSearchView_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void DiscountVoucherSearchView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
        }
    }
}
