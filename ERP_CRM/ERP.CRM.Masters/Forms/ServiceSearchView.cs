using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CRM.ORM;
using atACC.CommonExtensions;
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
using atACC.CRM.Masters.Classes;
using System.Data.SqlClient;
using atACC.Common;
using atACC.CRM.Masters;
namespace atACC.CRM.Masters
{
    public partial class ServiceSearchView : FormBase2
    {
        #region Private Variables
        List<ServiceSearchClass> entCurrent;
        atACCContextEntities3 dbCRM;
        SqlHelper3 sqlHelper;
        DataTable dtSearchResult;
        #endregion

        #region public Properties
        public int selectedServiceID;
        public string selectedServiceCode;
        public string selectedServiceName;
        
        #endregion

        #region Constructor
        public ServiceSearchView(string CurrentService)
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            txtItem.Text = CurrentService;
            SelectEnd();
        }
        #endregion

        #region Private Methods
        private void SelectEnd()
        {
            txtItem.Focus();
            txtItem.SelectionStart = txtItem.Text.Length;
        }
        private void SearchListView()
        {

            dtSearchResult = new DataTable();
            sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("SearchString", txtItem.Text.Replace("'", "")));
            SqlParameter paramLoginBranchID = new SqlParameter("BranchID", SqlDbType.Int);
            SqlParameter paramStatus = new SqlParameter("Status", SqlDbType.Int);
            if (GlobalFunctions.blnFilterBranchInMasters)
            {
                paramLoginBranchID.Value = GlobalFunctions.LoginLocationID;
            }
            else
            {
                paramLoginBranchID.Value = 0;
            }
            if(radActive.Checked)
                paramStatus.Value = 1;
            else
                paramStatus.Value = 0;
            sqlHelper.SqlParameters.Add(paramLoginBranchID);
            sqlHelper.SqlParameters.Add(paramStatus);
            sqlHelper.SPName = "SPSearchService";
            dtSearchResult = sqlHelper.ExecuteProcedure().Tables[0];
            entCurrent = dtSearchResult.AsEnumerable()
                .Select(x => new ServiceSearchClass
                {
                    Id = x["id"].ToString().ToInt32(),
                    Code = x["ServiceCode"].ToString(),
                    Name = x["ServiceName"].ToString(),
                    ServiceGroup = x["ServiceGroup"].ToString(),
                }).ToList();
            BindListView();
        }      
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (ServiceSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if(lstItemSearch.Items.Count>0)
            lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(ServiceSearchClass prd)
        {
            string[] sColumns = new string[] { "Id", "Code", "Name", "ServiceGroup" };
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

        #region Form events
        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
            SelectEnd();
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
                   selectedServiceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                   selectedServiceCode = lstItemSearch.SelectedItems[0].SubItems[1].Text.ToString();
                   selectedServiceName = lstItemSearch.SelectedItems[0].SubItems[2].Text.ToString();
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;            
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedServiceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            selectedServiceCode = lstItemSearch.SelectedItems[0].SubItems[1].Text.ToString();
            selectedServiceName = lstItemSearch.SelectedItems[0].SubItems[2].Text.ToString();
            this.DialogResult = DialogResult.OK;
        }
        private void ItemSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void ServiceSearchView_Activated(object sender, EventArgs e)
        {
            SelectEnd();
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
        private void radActive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        private void radInactive_CheckedChanged(object sender, EventArgs e)
        {
            SearchListView();
        }
        #endregion
    }
}
