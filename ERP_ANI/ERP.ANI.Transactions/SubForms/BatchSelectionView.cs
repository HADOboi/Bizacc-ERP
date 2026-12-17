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
    
    public partial class BatchSelectionView : FormBase
    {
        int iProductID;
        atACCContextEntities db;
        List<BatchClass> entBatches;
        List<BatchClass> entBatchClasses;
        ENMVMTTransactionType _transtype;
        int _iDefaultDepot;
        bool _isNonStock;
        public int SelectedBatchID { get; set; }
		Form _parent;
        public BatchSelectionView(List<BatchClass> _entBatches,int _iProductID,string sProductName,ENMVMTTransactionType transtype, Form parent = null, int iDefaultDepot = 0)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _transtype = transtype;
            _iDefaultDepot = iDefaultDepot;
            entBatches = _entBatches;
            iProductID = _iProductID;
            _isNonStock = IsNonStock();
            lblPCodeName.Text = sProductName;
            SelectedBatchID = 0;
            hdrPurchaseRate.DisplayIndex = 4;
            hdrSalesRate.DisplayIndex = 5;
            hdtStock.DisplayIndex = 6;
            if (GlobalFunctions.blnUsrHidePurchaseRateWhileSelling)
            {
                hdrPurchaseRate.Width = 0;
                hdrSalesRate.Width = 200;
            }
            SearchListView();
			_parent = parent;
        }
        private bool IsNonStock()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                int? i = db.ProductVRLs.Where(x => x.FK_ProductID == iProductID).Select(x => x.IsNonStock).FirstOrDefault();
                return (i ?? 0) == 1;
            }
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
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())
                                        && (_isNonStock || x.Stock.ToDecimal() > 0 && (x.ExpiryDate ?? DateTime.Now) >= DateTime.Now.ToBegin()))
                                    .OrderBy(x => x.ExpiryDate).ToList();
                }
                else if (_transtype == ENMVMTTransactionType.PurchaseReturn)
                {
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())
                                        && (_isNonStock || x.Stock.ToDecimal() > 0)).OrderBy(x => x.ExpiryDate).ToList();
                }
                else
                {
                    entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper())).OrderBy(x => x.ExpiryDate).ToList();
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
                    entBatchClasses = entBatches
                        .Where(x => (_isNonStock || x.Stock.ToDecimal() > 0 && (x.ExpiryDate ?? DateTime.Now) >= DateTime.Now.ToBegin()))
                        .OrderBy(x => x.ExpiryDate).ToList();
                }
                else if (_transtype == ENMVMTTransactionType.PurchaseReturn)
                {
                    entBatchClasses = entBatches.Where(x => _isNonStock || x.Stock.ToDecimal() > 0).OrderBy(x => x.ExpiryDate).ToList();
                }
                else 
                {
                    entBatchClasses = entBatches.OrderBy(x => x.ExpiryDate).ToList();
                }
            }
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
            string[] sColumns = new string[] { "id", "BatchName", "", "ManufDatePart", "ExpiryDatePart", "PurchaseRate","SalesRate", "Stock" };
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
        private void ShowNewBatch(string BatchName)
        {
            if (entBatches.Where(x =>  x.BatchName == BatchName).ToList().Count > 0)
            {
                return;
            }
            int iContextID = (int)EnContextID.ANI_PurchaseInvoice;
            NewBatchView frmBatch = new NewBatchView(iContextID, iProductID, BatchName);
            if (frmBatch.ShowDialog() == DialogResult.OK)
            {
                SelectedBatchID = frmBatch.BatchID;
                if (ANICommon.SelectUnit(iProductID, lblPCodeName.Text, _transtype, this, 0, _iDefaultDepot))
                {
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    SelectedBatchID = 0;
                    return;
                }

            }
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
            if (ANICommon.SelectUnit(iProductID, lblPCodeName.Text, _transtype, this, 0 , _iDefaultDepot))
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
            if(lstItemSearch.Items.Count == 0 && e.KeyCode == Keys.Return && txtItem.Text.Trim() != "")
            {
                ShowNewBatch(txtItem.Text);
            }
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
