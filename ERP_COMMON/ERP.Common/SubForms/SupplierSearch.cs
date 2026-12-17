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
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Common.Classes;

namespace atACC.Common.SubForms
{
    public partial class SupplierSearch : FormBase
    {
        #region Private Variables
        List<PartySupplierSearchClass> entCurrent;
        atACCContextEntities db;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        int Cash, Party, Supplier;
        #endregion

        #region Public Properties
        public int SelectedSupplierID { get; set; }
        public int SelectedAccountID { get; set; }
        public string SelectedSupplierCode { get; set; }
        public string SelectedSupplierName { get; set; }
        public string SelectedMobileNumber { get; set; }
        #endregion

        #region Constructor
        public SupplierSearch(string _CurrentSupplier, int _CashList, int _PartyList, int _SupplierList)
        {
            InitializeComponent();
            hdrCode.Width = 80;
            hdrName.Width = 250;
            hdrDescription.Width = 250;
            hdrMobileNumber.Width = 110;
            hdrGroupUnder.Width = 110;
            hdrSupplierGroup.Width = 110;
            Cash = _CashList;
            Party = _PartyList;
            Supplier = _SupplierList;
            txtItem.Text = _CurrentSupplier;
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
            sqlHelper.SqlParameters.Add(new SqlParameter("LocationID", GlobalFunctions.LoginLocationID));
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text));
            sqlHelper.SqlParameters.Add(new SqlParameter("Cash", Cash));
            sqlHelper.SqlParameters.Add(new SqlParameter("Party", Party));
            sqlHelper.SqlParameters.Add(new SqlParameter("Supplier", Supplier));
            sqlHelper.SPName = "SPSearchSupplierAndCash";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new PartySupplierSearchClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    AccountID = x["AccountID"].ToString().ToInt32(),
                    Code = x["Code"].ToString(),
                    Name = x["Name"].ToString(),
                    AccountDescription = x["AccountDescription"].ToString(),
                    MobileNumber = x["MobileNumber"].ToString(),
                    GroupUnder = x["GroupUnder"].ToString(),
                    PartyGroup = x["SupplierGroup"].ToString(),
                }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (PartySupplierSearchClass pty in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(pty));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(PartySupplierSearchClass pty)
        {
            string[] sColumns = new string[] { "Id", "AccountID", "Code", "Name", "AccountDescription", "MobileNumber", "GroupUnder", "SupplierGroup" };
            return pty.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(pty, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        #endregion

        #region Form Events
        private void SupplierSearch_Activated(object sender, EventArgs e)
        {
            SelectEnd();
            if (!GlobalFunctions.blnArabicAccountNameAndGroupName)
            {
                hdrDescription.Width = 0;
            }
        }
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            int index;
            if (lstItemSearch.Items.Count <= 0) { return; }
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
                    SelectedSupplierID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedAccountID = lstItemSearch.SelectedItems[0].SubItems[1].Text.ToInt32();
                    SelectedSupplierCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
                    SelectedSupplierName = lstItemSearch.SelectedItems[0].SubItems[3].Text;
                    SelectedMobileNumber = lstItemSearch.SelectedItems[0].SubItems[5].Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedSupplierID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedAccountID = lstItemSearch.SelectedItems[0].SubItems[1].Text.ToInt32();
            SelectedSupplierCode = lstItemSearch.SelectedItems[0].SubItems[2].Text;
            SelectedSupplierName = lstItemSearch.SelectedItems[0].SubItems[3].Text;
            SelectedMobileNumber = lstItemSearch.SelectedItems[0].SubItems[5].Text;
            this.DialogResult = DialogResult.OK;
        }
        private void SupplierSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void SupplierSearch_KeyPress(object sender, KeyPressEventArgs e)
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
        private void lstItemSearch_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (e.Item.Selected)
            {
                int ListViewPosition = lstItemSearch.Location.Y;
                int itemposition = e.Item.Position.Y;
                btnSelectedItem.Location = new Point(btnSelectedItem.Location.X, itemposition + ListViewPosition);
            }
            else if (!e.Item.Selected)
            {

            }
        }
        #endregion
    }
}
