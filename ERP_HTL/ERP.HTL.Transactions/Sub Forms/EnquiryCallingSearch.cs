using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACC.Common;
using System.Data.SqlClient;
using atACC.Common.Classes;
using atACC.HTL.ORM;
using atACC.HTL.Masters.Classes;
using atACC.HTL.Transactions.Classes;

namespace atACC.HTL.Transactions.Sub_Forms
{
    public partial class EnquiryCallingSearch : FormBase
    {
        #region Private Variables
        List<EnquiryCallingSearchClass> entCurrent;
        atACCHotelEntities dbh;
        DataTable dtSearchResult;
        SqlHelper sqlHelper;
        int SingleRoom;
        #endregion

        #region Public Properties
        public int SelectedEnquiryID { get; set; }
        public int SelectedGuestID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public string SelectedNoOfRooms { get; set; }
        public string SelectedNoofDays { get; set; }
        #endregion

        #region Constructor
        public EnquiryCallingSearch(int _SingleRoom)
        {
            InitializeComponent();
            SingleRoom = _SingleRoom;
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
            sqlHelper.SqlParameters.Add(new SqlParameter("FromDate", dtFromDate.Value));
            sqlHelper.SqlParameters.Add(new SqlParameter("ToDate", dtToDate.Value));
            sqlHelper.SqlParameters.Add(new SqlParameter("ApplyPeriod", chkApplyPeriod.Checked ? 1 : 0));
            sqlHelper.SqlParameters.Add(new SqlParameter("Branch", GlobalFunctions.LoginLocationID));
            sqlHelper.SqlParameters.Add(new SqlParameter("SrchString", txtItem.Text));
            sqlHelper.SqlParameters.Add(new SqlParameter("SingleRoom", SingleRoom));
            sqlHelper.SPName = "SPEnquiryList";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new EnquiryCallingSearchClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    VoucherNo = x["VoucherNo"].ToString(),
                    VoucherDate = x["VoucherDate"].ToString(),
                    Name = x["Name"].ToString(),
                    ContactPerson = x["ContactPerson"].ToString(),
                    City = x["City"].ToString(),
                    Telephone = x["Telephone"].ToString(),
                    Mobile = x["Mobile"].ToString(),
                    RoomType = x["RoomType"].ToString(),
                    FK_GuestID = x["FK_GuestID"].ToString().ToInt32(),
                    NoofDays = x["NoofDays"].ToString(),
                    NoofRooms = x["NoofRooms"].ToString(),
                }).ToList();
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (EnquiryCallingSearchClass gue in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(gue));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;
        }
        private string[] ToStringArray(EnquiryCallingSearchClass gue)
        {
            string[] sColumns = new string[] { "Id", "VoucherNo", "VoucherDate", "Name", "ContactPerson", "City", "Telephone", "Mobile", "RoomType", "FK_GuestID", "NoofDays", "NoofRooms" };
            return gue.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(gue, null);
                        return value == null ? null : value.ToString();
                    })
                    .ToArray();
        }
        #endregion

        #region Form Events
        private void EnquiryCallingSearch_Load(object sender, EventArgs e)
        {
            chkApplyPeriod.Checked = true;
            dtFromDate.Value = DateTime.Now.ToBegin();
            dtToDate.Value = DateTime.Now.ToEnd();
            dtFromDate.Enabled = dtToDate.Enabled = true;
        }
        private void chkApplyPeriod_CheckedChanged(object sender, EventArgs e)
        {
            if (chkApplyPeriod.Checked)
            {
                dtFromDate.Enabled = dtToDate.Enabled = true;
                txtItem.Focus();
            }
            else
            {
                dtFromDate.Enabled = dtToDate.Enabled = false;
                txtItem.Focus();
            }
        }
        private void EnquiryCallingSearch_Activated(object sender, EventArgs e)
        {
            SelectEnd();
        }
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        private void dtFromDate_ValueChanged(object sender, EventArgs e)
        {
            SearchListView();
            txtItem.Select();
        }
        private void dtToDate_ValueChanged(object sender, EventArgs e)
        {
            SearchListView();
            txtItem.Select();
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
                    SelectedEnquiryID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedVoucherNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    SelectedGuestID = lstItemSearch.SelectedItems[0].SubItems[9].Text.ToInt32();
                    SelectedNoofDays = lstItemSearch.SelectedItems[0].SubItems[10].Text;
                    SelectedNoOfRooms = lstItemSearch.SelectedItems[0].SubItems[11].Text;
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedEnquiryID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedVoucherNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            SelectedGuestID = lstItemSearch.SelectedItems[0].SubItems[9].Text.ToInt32();
            SelectedNoofDays = lstItemSearch.SelectedItems[0].SubItems[10].Text;
            SelectedNoOfRooms = lstItemSearch.SelectedItems[0].SubItems[11].Text;
            this.DialogResult = DialogResult.OK;
        }
        private void EnquiryCallingSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void EnquiryCallingSearch_KeyPress(object sender, KeyPressEventArgs e)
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
