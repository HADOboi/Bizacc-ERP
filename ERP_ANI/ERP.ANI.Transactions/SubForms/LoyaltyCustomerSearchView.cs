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
    public partial class LoyaltyCustomerSearchView : FormBase
    {
        #region Private Variables
        List<CustomerSearchClass> entCurrent;
        atACCContextEntities db;
        bool blnFromMobileNo;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        int iAccountID;
        #endregion
        #region Public Properties
        public int SelectedCustomerID { get; set; }
        public int SelectedCardID { get; set; }
        public string SelectedCustomerName { get; set; }
        public string SelectedMobileNo { get; set; }
        public string SelectedCardNo { get; set; }
        #endregion
        public LoyaltyCustomerSearchView(string CurrentCustomer,bool _blnFromMobile,int _iAccountID)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            hdrCardID.Width = 0;
            txtItem.Text = CurrentCustomer;
            blnFromMobileNo = _blnFromMobile;
            iAccountID = _iAccountID;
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
            sqlHelper.SPName = "Sp_SearchCustomer";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new CustomerSearchClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    Name = x["CustomerName"].ToString(),
                    MobileNumber = x["MobileNo"].ToString(),
                    Address = x["Addresses"].ToString(),
                    CardNo = x["CardNo"].ToString(),
                    CardID=x["CardID"].ToString().ToInt32()
                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (CustomerSearchClass cust in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(cust));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(CustomerSearchClass cust)
        {
            string[] sColumns = new string[] { "Id", "Name", "MobileNumber", "Address", "CardNo", "CardID" };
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
                    LoyaltyCustomerView cust = new LoyaltyCustomerView(txtItem.Text, blnFromMobileNo,iAccountID);
                    if (cust.ShowDialog() == DialogResult.OK)
                    {
                        SelectedCardID = cust.iCurrentCardID;
                        SelectedCustomerID = cust.iCurrentCustomerID;
                        SelectedCustomerName = cust.strCurrentCustomerName;
                        SelectedMobileNo = cust.strCurrentMobileNumber;
                        SelectedCardNo = "";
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
                    SelectedCustomerID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedCustomerName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    SelectedMobileNo = lstItemSearch.SelectedItems[0].SubItems[2].Text;
                    SelectedCardNo = lstItemSearch.SelectedItems[0].SubItems[4].Text;
                    SelectedCardID = lstItemSearch.SelectedItems[0].SubItems[5].Text.ToInt32();
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedCustomerID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedCustomerName = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            SelectedMobileNo = lstItemSearch.SelectedItems[0].SubItems[2].Text;
            SelectedCardNo = lstItemSearch.SelectedItems[0].SubItems[4].Text;
            SelectedCardID = lstItemSearch.SelectedItems[0].SubItems[5].Text.ToInt32();
            this.DialogResult = DialogResult.OK;
        }

        private void LoyaltyCustomerSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void LoyaltyCustomerSearchView_KeyPress(object sender, KeyPressEventArgs e)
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

        private void LoyaltyCustomerSearchView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
        }
    }
}
