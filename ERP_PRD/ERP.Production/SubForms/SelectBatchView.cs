using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;
using atACC.CommonExtensions;
using System.Data.Linq.SqlClient;
using atACCFramework.BaseClasses;
namespace atACC.Production.SubForms
{
    public partial class SelectBatchView : FormBase
    {
        int iProductID;
        List<BatchListClass> entCurrent;
        List<ProductRates> entProductRates;
        atACCContextEntities2 db;
        Product product;
		Form _parent;
        #region public Properties
        public int selectedProductRateID;
        #endregion
		public SelectBatchView(int _ProductID, List<ProductRates> _entProductRates, Form parent = null)
        {
            InitializeComponent();
            iProductID = _ProductID;
            db = atContext2.CreateContext();
            product = db.Products.Where(x => x.id == _ProductID).SingleOrDefault();
            lblPCodeName.Text = product.Code + " - " + product.Name;
            entProductRates = _entProductRates;
			_parent = parent;
            SearchListView();
        }
        private void SearchListView()
        {
            entCurrent = entProductRates
                .Where(x => x.id.ToString().ToUpper()
                    .Contains(txtItem.Text.ToUpper()))
                    .Take(100).Select(x => new BatchListClass {  Id=x.id, PurchaseRate=x.PurchaseRate.ToDecimal(),SalesRate=x.SalesRate.ToDecimal(),Stock=x.Balance.ToDecimal() }).OrderBy(x=>x.Id).ToList();

            BindListView();
        }      
        private void BindListView()
        {
            lstBatches.View = View.Details;
            lstBatches.Items.Clear();
            foreach (BatchListClass p in entCurrent)
            {
                var listViewItem = new ListViewItem(ToStringArray(p));
                lstBatches.Items.Add(listViewItem);
            }
            lstBatches.FullRowSelect = true;
            if (lstBatches.Items.Count > 0)
                lstBatches.Items[0].Selected = true;

        }
        private string[] ToStringArray(BatchListClass prd)
        {
            string[] sColumns = new string[] { "Id", "PurchaseRate", "SalesRate","Stock" };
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

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
            SearchListView();
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void lstBatches_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            selectedProductRateID = lstBatches.SelectedItems[0].Text.ToInt32();
            this.DialogResult = DialogResult.OK;
        }

        private void SelectBatchView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
			int index;
			if(lstBatches.Items.Count <= 0) { return; }
			if(lstBatches.SelectedItems.Count <= 0) { return; }
			switch(e.KeyCode)
			{
				case Keys.Down:
					e.Handled = true;
					index = lstBatches.SelectedItems[0].Index;
					if(index < lstBatches.Items.Count - 1)
					{
						this.lstBatches.Items[index].Selected = false;
						index = index + 1;
						this.lstBatches.Items[index].Selected = true;
						lstBatches.EnsureVisible(index);
					}
					break;
				case Keys.Up:
					e.Handled = true;
					index = lstBatches.SelectedItems[0].Index;
					if(index > 0)
					{
						this.lstBatches.Items[index].Selected = false;
						index = index - 1;
						this.lstBatches.Items[index].Selected = true;
						lstBatches.EnsureVisible(index);
					}
					break;
				case Keys.Return:
					selectedProductRateID = lstBatches.SelectedItems[0].Text.ToInt32();
					this.DialogResult = DialogResult.OK;
					e.Handled = true;
					break;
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

		private void SelectBatchView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
		}

		private void SelectBatchView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}
    }
}
