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
    
    public partial class BatchSelectionPOSView : FormBase
    {
        int iProductID;
        int index = 0;
        atACCContextEntities db;
        List<BatchClass> entBatches;
        List<BatchClass> entBatchClasses;
        ENMVMTTransactionType _transtype;
        string NumberFormat;
        bool _isNonStock;
        public int SelectedBatchID { get; set; }
		Form _parent;
        public BatchSelectionPOSView(List<BatchClass> _entBatches,int _iProductID,string sProductName,ENMVMTTransactionType transtype, Form parent = null)
        {
            InitializeComponent();
            dgBatch.ColumnHeadersDefaultCellStyle.BackColor = Color.Gray;
            db = atContext.CreateContext();
            _transtype = transtype;
            entBatches = _entBatches;
            iProductID = _iProductID;
            lblPCodeName.Text = sProductName;
            SelectedBatchID = 0;
            _isNonStock = IsNonStock();
            NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals.ToString();
            col_PRate.Visible = !GlobalFunctions.blnUsrHidePurchaseRateWhileSelling;
            col_PRate.DefaultCellStyle.Format = NumberFormat;
            col_SRate.DefaultCellStyle.Format = NumberFormat;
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
                entBatchClasses = entBatches.Where(x => x.BatchName.ToUpper().Contains(txtItem.Text.ToUpper()) && (_isNonStock || ((x.ExpiryDate ?? DateTime.Now.Date) >= DateTime.Now.Date && x.Stock.ToDecimal() > 0))).OrderBy(x => x.ExpiryDate).ToList()
                    .Select(x => new BatchClass {id=x.id,
                        BatchName=x.BatchName,
                        ManufDate = x.ManufDate,
                        ExpiryDate = x.ExpiryDate,
                        ManufDatePart = (x.ManufDate == null? "" : x.ManufDate.ToDateTime().ToShortDateString()),
                        ExpiryDatePart = (x.ExpiryDate == null ? "" : x.ExpiryDate.ToDateTime().ToShortDateString()),
                        PurchaseRate = x.PurchaseRate,
                        SalesRate = x.SalesRate,
                        Stock = x.Stock
                    }).ToList();
            }
            else
            {
                entBatchClasses = entBatches.Where(x=> (_isNonStock || ((x.ExpiryDate ?? DateTime.Now.Date) >= DateTime.Now.Date && x.Stock.ToDecimal() > 0))).OrderBy(x => x.ExpiryDate).ToList()
                   .Select(x => new BatchClass
                   {
                       id = x.id,
                       BatchName = x.BatchName,
                       ManufDate = x.ManufDate.ToDateTime(),
                       ExpiryDate = x.ExpiryDate.ToDateTime(),
                       ManufDatePart = (x.ManufDate == null ? "" : x.ManufDate.ToDateTime().ToShortDateString()),
                       ExpiryDatePart = (x.ExpiryDate == null ? "" : x.ExpiryDate.ToDateTime().ToShortDateString()),
                       PurchaseRate = x.PurchaseRate,
                       SalesRate = x.SalesRate,
                       Stock  = x.Stock
                   }).ToList();
            }
            BindListView();
        }
        private void BindListView()
        {
            dgBatch.AutoGenerateColumns = false;
            dgBatch.DataSource = null;
            bindBatch.DataSource = null;
            bindBatch.DataSource = entBatchClasses;
            dgBatch.DataSource = bindBatch;
        }

        private void txtItem_TextChanged(object sender, EventArgs e)
        {
			SearchListView();
        }

        private void txtItem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                bindBatch.MovePrevious();
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                bindBatch.MoveNext();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActiveControl = dgBatch;
                SelectData();

            }
        }
        private void lstItemSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
        }
        private void BatchSelectionView_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
              
                if (dgBatch.SelectedRows.Count <= 0) { return; }
                switch (e.KeyCode)
                {
                    case Keys.Down:
                        e.Handled = true;
                        index = dgBatch.SelectedRows[0].Index;
                        if (index < dgBatch.Rows.Count - 1)
                        {
                            this.dgBatch.Rows[index].Selected = false;
                            index = index + 1;
                            this.dgBatch.Rows[index].Selected = true;
                        }
                        break;
                    case Keys.Up:
                        e.Handled = true;
                        index = dgBatch.SelectedRows[0].Index;
                        if (index > 0)
                        {
                            this.dgBatch.Rows[index].Selected = false;
                            index = index - 1;
                            this.dgBatch.Rows[index].Selected = true;
                        }
                        break;
                    case Keys.Return:
                        SelectDataByEnter();
                        e.Handled = true;
                        break;
                    case Keys.Escape:
                        this.DialogResult = DialogResult.Cancel;
                        break;
                }

            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message);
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

        private void dgBatch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            SelectData();
        }

        private void SelectData()
        {
            try
            {
                if (dgBatch.CurrentRow.DataBoundItem != null)
                {
                    BatchClass al = (BatchClass)dgBatch.CurrentRow.DataBoundItem;
                    SelectedBatchID = al.id;
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        private void SelectDataByEnter()
        {
            try
            {
                if (dgBatch.CurrentRow.DataBoundItem != null)
                {
                    BatchClass al = (BatchClass)dgBatch.Rows[index].DataBoundItem;
                    SelectedBatchID = al.id;
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        private void dgBatch_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void dgBatch_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            SelectData();
        }


    }
}
