using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using System.Data.Linq.SqlClient;
using System.Data.Objects.SqlClient;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
namespace atACC.ANI.Transactions
{
    public partial class BarcodeSearchView : FormBase
    {
        #region Constructor
        public BarcodeSearchView(List<BarcodeSearchClass> _BarcodeSearch)
        {
            InitializeComponent();
            entBarcodeSearch = new List<BarcodeSearchClass>(_BarcodeSearch);
        }
        public BarcodeSearchView()
        {
            InitializeComponent();
            db = atContext.CreateContext();


            BindGrid();
        }
        #endregion

        #region private Variables
        List<BarcodeSearchClass> entBarcodeSearch;
        atACCContextEntities db;
        private int _BarcodeID;
        #endregion

        #region Public Properties
        public int BarcodeID
        {
            get { return _BarcodeID; }
            set { _BarcodeID = value; }
        }
        #endregion

        #region Form Events
        private void BarcodeSearchView_Load(object sender, EventArgs e)
        {
            
        }
        private void BindGrid()
        {
            entBarcodeSearch = (from pr in db.ProductRates 
                                join p in db.Products on pr.FK_ProductID equals p.id
                                from pb in db.ProductBatches
                                .Where(batch => batch.id == pr.FK_BatchID)
                                .DefaultIfEmpty()
                                from pu in db.ProductUnits
                                .Where(unit => unit.id == pr.FK_UnitID)
                                .DefaultIfEmpty()
                                from mu in db.MultiRates
                                .Where(multirate => multirate.id == pr.FK_RateID)
                                .DefaultIfEmpty()
                                select new BarcodeSearchClass
                                {
                                    Barcode = pr.id,
                                    Code = p.Code,
                                    ProductName = p.Name,
                                    BatchName = pb == null ? "" : pb.BatchName,
                                    Unit = pu == null ? "" : pu.Name,
                                    MultiRate = mu == null ? "" : mu.RateName,
                                    PurchaseRate = pr.PurchaseRate,
                                    SalesRate = pr.SalesRate,
                                    Stock = 0
                                  
                                }).ToList()
                                .Where(x => 
                                    (x.Barcode.ToString()).Contains(txtSearch.Text)
                                || (x.Code.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                || (x.ProductName.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                || (x.BatchName.ToUpper().ToString().Contains(txtSearch.Text.ToUpper()))
                                ).Take(100)
                                .OrderBy(x => x.Barcode)
                                .ToList();

            dgBarcodeSearch.AutoGenerateColumns = false;
            bindBarcodeSearch.DataSource = null;
            bindBarcodeSearch.DataSource = entBarcodeSearch;
            dgBarcodeSearch.DataSource = entBarcodeSearch;
        }
        private void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            BindGrid();
            
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgBarcodeSearch.CurrentRow == null) { return; }
            switch (e.KeyCode)
            {
                case Keys.Return:
                    SelectProduct();
                    break;
                case Keys.Down:
                    MoveDown(dgBarcodeSearch);
                    e.Handled = true;
                    break;
                case Keys.Up:
                    MoveUp(dgBarcodeSearch);
                    e.Handled = true;
                    break;
            }
            e.Handled = true;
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
        #endregion

        #region Private Methods
        private static void MoveUp(DataGridView dgv)
        {
            if (dgv.RowCount <= 0)
                return;
            var index = dgv.SelectedCells[0].OwningRow.Index;
            if (index == 0)
                return;
            dgv.CurrentCell = dgv.Rows[index - 1].Cells[0];
        }
        private static void MoveDown(DataGridView dgv)
        {
            if (dgv.RowCount <= 0)
                return;
            var rowCount = dgv.Rows.Count;
            var index = dgv.SelectedCells[0].OwningRow.Index;
            if (index == (rowCount - 1)) // include the header row
                return;
            dgv.CurrentCell = dgv.Rows[index + 1].Cells[0];
        }
        private void SelectProduct()
        {
            if (dgBarcodeSearch.CurrentRow == null) { return; }
            BarcodeSearchClass obj =(BarcodeSearchClass) dgBarcodeSearch.CurrentRow.DataBoundItem;
            if (obj != null)
            {
                _BarcodeID = obj.Barcode;
                this.DialogResult = DialogResult.OK;
            }
        }
        #endregion
    }
}
