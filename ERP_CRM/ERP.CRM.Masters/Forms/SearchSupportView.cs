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
using atACC.CRM.ORM;
using atACC.CRM.Masters.Classes;
using atACC.Common;
using atACC.CommonMessages;

namespace atACC.CRM.Masters
{
    public partial class SearchSupportView : FormBase2
    {
        #region Private Variables
        List<SearchSupportClass> entCurrent;
        atACCContextEntities3 dbCRM;
        DataTable dtSearchResult;
        SqlHelper3 sqlHelper;
        #endregion

        #region Public Properties
        public int SelectedSupportID { get; set; }
        public string SelectedVoucherNo { get; set; }
        public string SelectedParty { get; set; }
        public int SelectedTokenNumber { get; set; }
        #endregion

        #region Constructor
        public SearchSupportView(string _SearchString, int _SupportStatus)
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            PopulateStatus();
            cmbStatus.SelectedValue = _SupportStatus;
            hdrVoucherNo.Width = 100;
            txtItem.Text = _SearchString;
        }
        #endregion

        #region Private Methods
        private void PopulateStatus()
        {
            try
            {
                List<CRMMasterValue> entStatues = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStatus && x.id != (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
                    .OrderBy(x => x.id).ToList();
                CRMMasterValue entStatus = new CRMMasterValue();
                entStatus.id = 0;
                entStatus.EnglishCaption = MessageKeys.MsgAll;
                entStatus.ArabicCaption = MessageKeys.MsgAll;
                entStatues.Add(entStatus);
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = entStatues.OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length;
        }
        private void SearchListView()
        {
            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlHelper.SqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
            sqlHelper.SPName = "SPCRM_SearchSupport";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new SearchSupportClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    VoucherNo = x["VoucherNo"].ToString(),
                    Party = x["Party"].ToString(),
                    TokenNumber = x["TokenNumber"].ToString().ToInt32(),
                    SupportMode = x["SupportMode"].ToString(),
                    TypeOfSupport = x["TypeOfSupport"].ToString(),
                    Potential = x["Potential"].ToString(),
                    Response = x["Response"].ToString(),
                }).ToList();
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (SearchSupportClass gue in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(gue));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;
        }
        private string[] ToStringArray(SearchSupportClass gue)
        {
            string[] sColumns = new string[] { "Id", "VoucherNo", "Party", "TokenNumber", "SupportMode", "TypeOfSupport", "Potential", "Response" };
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
        private void SearchSupportView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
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
                    SelectedSupportID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    SelectedVoucherNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
                    SelectedParty = lstItemSearch.SelectedItems[0].SubItems[2].Text;
                    SelectedTokenNumber = lstItemSearch.SelectedItems[0].SubItems[3].Text.ToInt32(); 
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectedSupportID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            SelectedVoucherNo = lstItemSearch.SelectedItems[0].SubItems[1].Text;
            SelectedParty = lstItemSearch.SelectedItems[0].SubItems[2].Text;
            SelectedTokenNumber = lstItemSearch.SelectedItems[0].SubItems[3].Text.ToInt32(); 
            this.DialogResult = DialogResult.OK;
        }
        private void SearchSupportView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void SearchSupportView_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '\'')
            {
                e.Handled = true;
            }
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
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbStatus.Text != string.Empty)
                SearchListView();
        }
        #endregion
    }
}
