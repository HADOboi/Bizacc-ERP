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
    
    public partial class UnitSelectionView : FormBase
    {
        int iProductID;
        atACCContextEntities db;
        List<ProductUnit> entUnits;
        List<UnitClass> entUnitClasses;
        ENMVMTTransactionType _transtype;
        int? iDefaultUnit;
		Form _parent;
        int iDefaultMultiRateID = 0;
        int iDefaultDepotID = 0;
        bool blnUnitSelected = false;
        public int SelectedUnitID { get; set; }
        public UnitSelectionView(List<ProductUnit> _entUnits,int? _DefaultUnit,int _iProductID, string sProductName, ENMVMTTransactionType transtype, Form parent = null,int _idefaultMultiRateID=0, int _iDefaultDepotID = 0)
        {
            InitializeComponent();
            iDefaultMultiRateID = _idefaultMultiRateID;
            iDefaultDepotID = _iDefaultDepotID;
            _transtype = transtype;
            db = atContext.CreateContext();
            iProductID=_iProductID;
            entUnits = _entUnits;
            lblPCodeName.Text = sProductName;
            iDefaultUnit = _DefaultUnit;
            SelectedUnitID = 0;
            SearchListView();
			_parent = parent;
        }
        private void SearchListView()
        {
            if (txtItem.Text != "")
            {
                entUnitClasses = entUnits.Where(x => x.Name.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.Name).ToList()
                    .Select(x => new UnitClass
                    {
                        id = x.id,
                        UnitName=x.Name,
                        CF=x.CF.ToDecimal()
                    }).ToList();
            }
            else
            {
                entUnitClasses = entUnits.OrderBy(x => x.Name).ToList()
                   .Select(x => new UnitClass
                   {
                       id = x.id,
                       UnitName = x.Name,
                       CF = x.CF.ToDecimal()
                   }).ToList();
            }
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (UnitClass pUnit in entUnitClasses)
            {
                var listViewItem = new ListViewItem(ToStringArray(pUnit));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
            
            if (lstItemSearch.Items.Count > 0)
            {
                if (iDefaultUnit != null)
                {
                    for (int i = 0; i < lstItemSearch.Items.Count; i++)
                    {
                        if (lstItemSearch.Items[i].Text.ToInt32() == iDefaultUnit.toInt32())
                        {
                            lstItemSearch.Items[i].Selected = true;
                            blnUnitSelected = true;
                        }
                    }
                }
                if(!blnUnitSelected)
                {
                    lstItemSearch.Items[0].Selected = true;
                    blnUnitSelected = true;
                }
                

            }
        }
        private string[] ToStringArray(UnitClass prd)
        {
            string[] sColumns = new string[] { "id", "UnitName", "", "CF"};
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
        private void SelectUnit()
        {
            SelectedUnitID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            if (ANICommon.SelectMultiRate(iProductID, lblPCodeName.Text,_transtype, this, iDefaultMultiRateID, iDefaultDepotID))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                SelectedUnitID=0;
                return;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectUnit();
        }
        private void BatchSelectionView_KeyDown(object sender, KeyEventArgs e)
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
					SelectUnit();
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

		private void UnitSelectionView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
            if (blnUnitSelected && lstItemSearch.Items.Count == 1)
                SelectUnit();
        }

		private void UnitSelectionView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}
       
    }
}
