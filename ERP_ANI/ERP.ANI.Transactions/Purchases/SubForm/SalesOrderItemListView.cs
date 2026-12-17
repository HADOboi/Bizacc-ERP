using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCORM;
using atACC.Common;
namespace atACC.ANI.Transactions
{
    public partial class SalesOrderItemListView : FormBase
    {
        List<int> SelectedSalesOrderHDRIDs;
        List<SalesOrderClass> entsalesOrderDTLs;
       public List<SalesOrderClass> entSelectedOrders { get; set; }
        public SalesOrderItemListView(List<int> _SelectedSalesOrderHDRIDs)
        {
            InitializeComponent();
            string sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            colQty.DefaultCellStyle.Format = sQtyFormat;
            SelectedSalesOrderHDRIDs = _SelectedSalesOrderHDRIDs;
            atACCContextEntities db = atContext.CreateContext();
            entsalesOrderDTLs = db.SalesOrderDTLs.Where(x => SelectedSalesOrderHDRIDs.Contains((int)x.FK_SalesOrderHDRID))
                 .Select(x => new SalesOrderClass
                 {
                     id=x.id,
                     slno=x.SlNo,
                     Code="",
                     ProductName="",
                     iProductID=x.FK_ProductID,
                     blnselect=false,
                     Unit="",
                     iUnitID=x.FK_UnitID,
                     Qty=x.Qty,
                     FK_HDRID=x.FK_SalesOrderHDRID,
                     VoucherNo=x.TB_ANI_SalesOrderHDR.VoucherNo
                 }
                 )
                .OrderBy(x => x.id).ToList();
            foreach(SalesOrderClass _so in entsalesOrderDTLs)
            {
                ProductUnit pu= db.ProductUnits.Where(x => x.FK_ProductID == _so.iProductID && x.id == _so.iUnitID).FirstOrDefault();
                if(pu!=null)
                {
                    _so.Unit = pu.Name;
                }
                Product p = db.Products.Where(x => x.id == _so.iProductID).SingleOrDefault();
                if(p!=null)
                {
                    _so.ProductName = p.Name;
                    _so.Code = p.Code;
                }
            }
            bindSalesOrders.DataSource = null;
            dgItems.DataSource = null;
            dgItems.AutoGenerateColumns = false;
            bindSalesOrders.DataSource = entsalesOrderDTLs;
            dgItems.DataSource = bindSalesOrders;
        }
        private void SelectAll(bool blnSelect)
        {
            foreach (SalesOrderClass dtl in entsalesOrderDTLs)
            {
                dtl.blnselect=blnSelect;
            }
            dgItems.Refresh();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            entSelectedOrders = entsalesOrderDTLs.Where(x => x.blnselect == true)
                .ToList();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SelectAll(chkAll.Checked);
        }
    }
}
