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
using atACC.ADM.Tools;
namespace atACC.ADM.Tools.SubForms
{
    public partial class SearchItemView : FormBase
    {
        #region Private Variables
        List<ProductSearchClass> entCurrent;
        atACCContextEntities db;
        #endregion

        #region public Properties
        public int selectedProductID;
        #endregion

        #region Constructor
        public SearchItemView(string CurrentProduct)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            txtItem.Text = CurrentProduct;
            SelectEnd();
        }
        #endregion

        #region Private Methods
        private void SelectEnd()
        {
            txtItem.SelectionStart = txtItem.Text.Length;

        }
        private void SearchListView()
        {
            entCurrent = db.Products
                .Where(x => x.Name.ToUpper()
                    .Contains(txtItem.Text.ToUpper())
                    ||
                     x.Code.ToUpper()
                        .Contains(txtItem.Text.ToUpper()))
                    .Take(100).Select(x => new ProductSearchClass { Name = x.Name, Code = x.Code, Id = x.id }).ToList();

            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (ProductSearchClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            if (lstItemSearch.Items.Count > 0)
                lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(ProductSearchClass prd)
        {
            string[] sColumns = new string[] { "Id", "Code", "Name" };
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
                    selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
                    this.DialogResult = DialogResult.OK;
                    e.Handled = true;
                    break;
            }
        }

        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedProductID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            this.DialogResult = DialogResult.OK;
        }
        private void SearchItemView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        #endregion
    }
}
        