using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public partial class AccountSearchView : FormBase
    {
        #region private variable
        List<AccountSearch> entCurrent;
        atACCContextEntities db;
        SqlHelper sqlHelper;
        DataTable dtSearchResult;
        #endregion
        #region public properties
        public int selectedAccountID;
        public string selectedName;
        int iType;
        #endregion
        #region Constructor
        public AccountSearchView(int _itype)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            iType = _itype;
            hdrCode.Width = 100;
            hdrLedgerCode.Width = 90;
            hdrid.Width = 0;
            hdrName.Width = 200;
            hdrMobileNumber.Width = 120;
            hdrContactPerson.Width = 180;
            hdrVATNo.Width = 125;
            SearchListView();
        }
        public AccountSearchView(int _itype, string text): this(_itype)
        {
            txtItem.Text = text;
        }
        public AccountSearchView(string CurrentParty)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            hdrCode.Width = 100;
            hdrLedgerCode.Width = 90;
            hdrid.Width = 0;
            hdrName.Width = 200;
            hdrMobileNumber.Width = 150;
            hdrContactPerson.Width = 180;
            SearchListView();
            txtItem.Text = CurrentParty;
        }
        #endregion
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
            SqlParameter paramLoginBranchID = new SqlParameter("LocationID", SqlDbType.Int);
            if (GlobalFunctions2.blnFilterBranchInMasters)
            {
                paramLoginBranchID.Value = GlobalFunctions2.LoginLocationID;
            }
            else
            {
                paramLoginBranchID.Value = 0;
            }
            sqlHelper.SqlParameters.Add(paramLoginBranchID);
            sqlHelper.SqlParameters.Add(new SqlParameter("SrchString", txtItem.Text.Replace("'", "")));
            SqlParameter paramType = new SqlParameter("Type", SqlDbType.Int);
            paramType.Value = iType;
            sqlHelper.SqlParameters.Add(paramType);
            sqlHelper.SqlParameters.Add(new SqlParameter("Status", radActive.Checked ? 1 : 0));
            sqlHelper.SPName = "spSearchAccount2";


            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new AccountSearch
                {
                    Id = x["id"].ToString().ToInt32(),
                    Code = x["Code"].ToString(),
                    LedgerCode = x["LedgerCode"].ToString(),
                    Name = x["Name"].ToString(),
                    MobileNumber = x["MobileNumber"].ToString(),
                    ContactPerson = x["ContactPerson"].ToString(),
                    VATNo = x["VATNo"].ToString()
                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstAccountSearch.View = View.Details;
            lstAccountSearch.Items.Clear();
            foreach (AccountSearch p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstAccountSearch.Items.Add(listViewItem);
            }
            lstAccountSearch.FullRowSelect = true;
            if (lstAccountSearch.Items.Count > 0)
                lstAccountSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(AccountSearch prd)
        {
            string[] sColumns = new string[] { "Id", "Code","LedgerCode", "Name", "MobileNumber", "ContactPerson" , "VATNo"};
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
        #endregion

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstAccountSearch.SelectedItems.Count <= 0) { return; }
            switch (e.KeyCode)
            {
                case Keys.Down:
                    e.Handled = true;
                    index = lstAccountSearch.SelectedItems[0].Index;
                    if (index < lstAccountSearch.Items.Count - 1)
                    {
                        this.lstAccountSearch.Items[index].Selected = false;
                        index = index + 1;
                        this.lstAccountSearch.Items[index].Selected = true;
                        lstAccountSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Up:
                    e.Handled = true;
                    index = lstAccountSearch.SelectedItems[0].Index;
                    if (index > 0)
                    {
                        this.lstAccountSearch.Items[index].Selected = false;
                        index = index - 1;
                        this.lstAccountSearch.Items[index].Selected = true;
                        lstAccountSearch.EnsureVisible(index);
                    }
                    break;
                case Keys.Return:
                    selectedAccountID = lstAccountSearch.SelectedItems[0].Text.ToInt32();
                    selectedName = lstAccountSearch.SelectedItems[0].SubItems[2].Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstAccountSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedAccountID = lstAccountSearch.SelectedItems[0].Text.ToInt32();
            selectedName = lstAccountSearch.SelectedItems[0].SubItems[2].Text;
            this.DialogResult = DialogResult.OK;
        }

        private void AccountSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
        }

        private void lstAccountSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                txtItem_KeyDown(sender, e);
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

        private void AccountSearchView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
        }

        private void radActive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }

        private void radInactive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
    }
}
