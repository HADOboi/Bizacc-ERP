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
using atACC.Common;
using System.Data.SqlClient;
namespace atACC.Production.SubForms
{
    
    public partial class BatchSelectionView : FormBase
    {
        int iProductID;
        atACCContextEntities2 db;
        List<BatchClass> entBatches;
        List<BatchClass> entBatchClasses;
        ENMVMTTransactionType _transtype;
        public int SelectedBatchID { get; set; }
		Form _parent;
        public int RowCount = 0;
        public BatchSelectionView(List<BatchClass> _entBatches,int _iProductID,string sProductName,ENMVMTTransactionType transtype, Form parent = null)
        {
            InitializeComponent();
            db = atContext2.CreateContext();
            _transtype = transtype;
            entBatches = _entBatches;
            iProductID = _iProductID;
            lblPCodeName.Text = sProductName;
            SelectedBatchID = 0;
            SearchListView();
			_parent = parent;
        }
        private void SearchListView()
        {
            if (txtItem.Text != "")
            {
                if (_transtype == ENMVMTTransactionType.Sales
                    || _transtype == ENMVMTTransactionType.SalesOrder
                    || _transtype == ENMVMTTransactionType.SalesEstimation
                    || _transtype == ENMVMTTransactionType.DeliveryNote
                    || _transtype == ENMVMTTransactionType.POS
                    || _transtype == ENMVMTTransactionType.FloorSales
                    || _transtype == ENMVMTTransactionType.CounterSales)
                {
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.ExpiryDate).ToList()
                    .Select(x => new BatchClass
                    {
                        id = x.id,
                        BatchName = x.BatchName,
                        ManufDate = x.ExpiryDate,
                        ExpiryDate = x.ManufDate,
                        Stock = x.Stock
                    }).Where(x => ((x.Stock.ToDecimal() > 0 && x.id != 0) || x.id == 0) && x.ExpiryDate.toDateTime() <= DateTime.Now.ToEnd()).ToList();
                }
                else if (_transtype == ENMVMTTransactionType.PurchaseReturn)
                {
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.ExpiryDate).ToList()
                    .Select(x => new BatchClass
                    {
                        id = x.id,
                        BatchName = x.BatchName,
                        ManufDate = x.ExpiryDate,
                        ExpiryDate = x.ManufDate,
                        Stock = x.Stock
                    }).Where(x => ((x.Stock.ToDecimal() > 0 && x.id != 0) || x.id == 0)).ToList();
                }
                else
                {
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.ExpiryDate).ToList()
                        .Select(x => new BatchClass
                        {
                            id = x.id,
                            BatchName = x.BatchName,
                            ManufDate = x.ExpiryDate,
                            ExpiryDate = x.ManufDate,
                            Stock = x.Stock
                        }).ToList();
                }
            }
            else
            {
                if (_transtype == ENMVMTTransactionType.Sales
                     || _transtype == ENMVMTTransactionType.SalesOrder
                     || _transtype == ENMVMTTransactionType.SalesEstimation
                     || _transtype == ENMVMTTransactionType.DeliveryNote
                     || _transtype == ENMVMTTransactionType.POS
                     || _transtype == ENMVMTTransactionType.FloorSales
                     || _transtype == ENMVMTTransactionType.CounterSales)
                {
                    entBatchClasses = entBatches.OrderBy(x => x.ExpiryDate).ToList()
                  .Select(x => new BatchClass
                  {
                      id = x.id,
                      BatchName = x.BatchName,
                      ManufDate = x.ExpiryDate,
                      ExpiryDate = x.ManufDate,
                      Stock = x.Stock
                  }).Where(x => ((x.Stock.ToDecimal() > 0 && x.id != 0) || x.id == 0) && x.ExpiryDate.toDateTime() <= DateTime.Now.ToEnd()).ToList();
                }
                else if (_transtype == ENMVMTTransactionType.PurchaseReturn)
                {
                    entBatchClasses = entBatches.OrderBy(x => x.ExpiryDate).ToList()
                  .Select(x => new BatchClass
                  {
                      id = x.id,
                      BatchName = x.BatchName,
                      ManufDate = x.ExpiryDate,
                      ExpiryDate = x.ManufDate,
                      Stock = x.Stock
                  }).Where(x => ((x.Stock.ToDecimal() > 0 && x.id != 0)|| x.id == 0)).ToList();
                }
                else 
                {
                    entBatchClasses = entBatches.OrderBy(x => x.ExpiryDate).ToList()
                   .Select(x => new BatchClass
                   {
                       id = x.id,
                       BatchName = x.BatchName,
                       ManufDate = x.ExpiryDate,
                       ExpiryDate = x.ManufDate,
                       Stock = x.Stock
                   }).ToList();
                }
            }
            RowCount = entBatchClasses.Count;
            BindListView();
        }
        private void BindListView()
        {
            lstItemSearch.View = View.Details;
            lstItemSearch.Items.Clear();
            foreach (BatchClass pBatch in entBatchClasses)
            {
                var listViewItem = new ListViewItem(ToStringArray(pBatch));
                lstItemSearch.Items.Add(listViewItem);
            }
            lstItemSearch.FullRowSelect = true;
			if(lstItemSearch.Items.Count > 0)
				lstItemSearch.Items[0].Selected = true;

        }
        private string[] ToStringArray(BatchClass prd)
        {
            string[] sColumns = new string[] { "id", "BatchName", "", "ManufDate", "ExpiryDate","Stock" };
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
        private void SelectBatch(ENMVMTTransactionType _transtype)
        {
            SelectedBatchID = lstItemSearch.SelectedItems[0].Text.ToInt32();
            if (ANICommon.SelectUnit(iProductID, lblPCodeName.Text, _transtype, this))
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                SelectedBatchID = 0;
                return;
            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectBatch(_transtype);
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
					SelectBatch(_transtype);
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

		private void BatchSelectionView_Shown(object sender, EventArgs e)
		{
			if(_parent != null)
			{
				_parent.Hide();
			}
		}

		private void BatchSelectionView_FormClosed(object sender, FormClosedEventArgs e)
		{
			if(this.DialogResult != System.Windows.Forms.DialogResult.OK && _parent != null)
			{
				_parent.Show();
			}
		}


    }
}
