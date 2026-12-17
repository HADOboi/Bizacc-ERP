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
namespace atACC.ANI.Transactions.SubForms
{
    public partial class ServiceSearchView : FormBase
    {
        #region Private Variables
        List<ServiceSearchClass> entCurrent;
        atACCContextEntities db;
        #endregion
        #region public Properties
        public int selectedServiceID;
        #endregion
        #region Constructor
        public ServiceSearchView(string CurrentService)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            txtItem.Text = CurrentService;
            SelectEnd();

        }
        #endregion
        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length ;
            
        }
        private void SearchListView()
        {
            entCurrent = db.Services
                .Where(x => x.Status==true
                    &&
                    (x.ServiceName.ToUpper()
                    .Contains(txtItem.Text.ToUpper())
                    ||
                     x.ServiceCode.ToUpper()
                        .Contains(txtItem.Text.ToUpper())
                     ||( x.ServiceName != "" && txtItem.Text == "")))
                    .Take(100).Select(x => new ServiceSearchClass { Name = x.ServiceName, Code = x.ServiceCode, Id = x.id }).ToList();
                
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
            string[] sColumns = new string[]{ "Id", "Code", "Name" };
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
        #region private events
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
                   selectedServiceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;            
                    break;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedServiceID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            this.DialogResult = DialogResult.OK;
        }
        private void ItemSearchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        #endregion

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
    }
}
