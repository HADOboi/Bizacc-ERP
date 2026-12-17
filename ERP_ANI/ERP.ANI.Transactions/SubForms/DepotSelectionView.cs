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
namespace atACC.ANI.Transactions
{
    
    public partial class DepotSelectionView : FormBase
    {
        int iProductID;
        atACCContextEntities db;
        List<DepotClass> entDepots;
        List<DepotClass> entDepotClasses;
        int? iDefaultDepot;
		Form _parent;
        bool blnDepotSelected = false;
        public int SelectedDepotID { get; set; }
        public DepotSelectionView(List<DepotClass> _entDepots,int? _DefaultDepot,int _iProductID, string sProductName, Form parent = null)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            iProductID=_iProductID;
            entDepots = _entDepots;
            lblPCodeName.Text = sProductName;
            iDefaultDepot = _DefaultDepot;
            SelectedDepotID = 0;
            SearchListView();
			_parent = parent;
        }
        private void SearchListView()
        {
            if (txtItem.Text != "")
            {
                entDepotClasses = entDepots.Where(x => x.Name.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.Name).ToList()
                    .Select(x => new DepotClass
                    {
                        id = x.id,
                        Name=x.Name,
                        Stock = x.Stock
                    }).ToList();
            }
            else
            {
                entDepotClasses = entDepots.OrderBy(x => x.Name).ToList()
                   .Select(x => new DepotClass
                   {
                       id = x.id,
                       Name = x.Name,
                       Stock = x.Stock
                   }).ToList();
            }
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (DepotClass pDepot in entDepotClasses)
            {
                var listViewItem = new ListViewItem(ToStringArray(pDepot));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            
            if (lstItemSearch.Items.Count > 0)
            {
                if (iDefaultDepot != null)
                {
                    for (int i = 0; i < lstItemSearch.Items.Count; i++)
                    {
                        if (lstItemSearch.Items[i].Text.ToInt32() == iDefaultDepot.toInt32())
                        {
                            lstItemSearch.Items[i].Selected = true;
                            blnDepotSelected = true;
                        }
                    }
                }
                if(!blnDepotSelected)
                {
                    lstItemSearch.Items[0].Selected = true;
                    blnDepotSelected = true;
                }
                

            }
        }
        private string[] ToStringArray(DepotClass prd)
        {
            string[] sColumns = new string[] { "id", "Name", "Stock"};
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
        private void SelectDepot()
        {
            SelectedDepotID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            this.DialogResult = DialogResult.OK;
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectDepot();
        }
        private void DepotSelectionView_KeyDown(object sender, KeyEventArgs e)
        {
			int index;
			if(lstItemSearch.SelectedItems.Count <= 0) { return; }
			switch(e.KeyCode)
			{
				case Keys.Down:
					e.Handled = true;
					index = lstItemSearch.SelectedItems[0].Index;
					if(index < lstItemSearch.Items.Count - 1)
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
					if(index > 0)
					{
						this.lstItemSearch.Items[index].Selected = false;
						index = index - 1;
						this.lstItemSearch.Items[index].Selected = true;
						lstItemSearch.EnsureVisible(index);
					}
					break;
				case Keys.Return:
					SelectDepot();
					e.Handled = true;
					break;
				case Keys.Escape:
					this.DialogResult = DialogResult.Cancel;
					break;
			}
        }

        private void txtItem_KeyPress(object sender, KeyPressEventArgs e)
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

		private void DepotSelectionView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
            if (blnDepotSelected && lstItemSearch.Items.Count == 1)
                SelectDepot();
        }

		private void DepotSelectionView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}
       
    }
}
