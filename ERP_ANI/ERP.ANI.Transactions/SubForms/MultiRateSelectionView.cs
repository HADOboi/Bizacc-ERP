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
    
    public partial class MultiRateSelectionView : FormBase
    {
        int iProductID;
        atACCContextEntities db;
        List<MultiRate> entMultiRates;
        List<MultiRate> entMultiRatesClass;
		Form _parent;
        int iDefaultMultiRateID = 0;
        int iDefaultDepotID = 0;
        ENMVMTTransactionType _transtype;
        public int SelectedMultiRateID { get; set; }
        public MultiRateSelectionView(List<MultiRate> _entMultiRates,int _iProductID, string sProductName, ENMVMTTransactionType transtype, Form parent = null, int _iDefaultMultiRateID=0, int _iDefaultDepotID = 0)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            iDefaultMultiRateID = _iDefaultMultiRateID;
            iDefaultDepotID = _iDefaultDepotID;
            entMultiRates = _entMultiRates;
            iProductID = _iProductID;
            lblPCodeName.Text = sProductName;
            _transtype = transtype;
            SelectedMultiRateID = 0;
            SearchListView();
			_parent = parent;
        }
        private void SearchListView()
        {
            if (txtItem.Text != "")
            {
                entMultiRatesClass = entMultiRates.Where(x => x.RateName.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.RateName).ToList()
                    .Select(x => new MultiRate
                    {
                        id = x.id,
                        RateName = x.RateName
                    }).ToList();
            }
            else
            {
                entMultiRatesClass = entMultiRates.OrderBy(x => x.RateName).ToList()
                   .Select(x => new MultiRate
                   {
                       id = x.id,
                       RateName = x.RateName
                   }).ToList();
            }
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (MultiRate prate in entMultiRatesClass)
            {
                var listViewItem = new ListViewItem(ToStringArray(prate));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;

            bool blnMultiRateSelected = false;
            if (lstItemSearch.Items.Count > 0)
            {
                if (iDefaultMultiRateID != 0)
                {
                    for (int i = 0; i < lstItemSearch.Items.Count; i++)
                    {
                        if (lstItemSearch.Items[i].Text.ToInt32() == iDefaultMultiRateID)
                        {
                            lstItemSearch.Items[i].Selected = true;
                            blnMultiRateSelected = true;
                        }
                    }
                }
                if (!blnMultiRateSelected)
                {
                    lstItemSearch.Items[0].Selected = true;
                }
            }

           

        }
        private string[] ToStringArray(MultiRate rate)
        {
            string[] sColumns = new string[] { "id", "RateName"};
            return rate.GetType()
                    .GetProperties()
                    .Where(x => sColumns.Contains(x.Name))
                    .Select(p =>
                    {
                        object value = p.GetValue(rate, null);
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
        private void SelectMultiRate()
        {
            SelectedMultiRateID = lstItemSearch.SelectedItems[0].Text.ToInt32();

            if(ANICommon.SelectDepot(iProductID, lblPCodeName.Text, _transtype, this, iDefaultDepotID))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                SelectedMultiRateID = 0;
                return;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectMultiRate();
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
					SelectMultiRate();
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

		private void MultiRateSelectionView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
		}

		private void MultiRateSelectionView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}
       
    }
}
