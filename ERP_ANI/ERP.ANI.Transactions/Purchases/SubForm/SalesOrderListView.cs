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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class SalesOrderListView : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        List<SalesOrderHDRClass> entSalesOrders;
        public List<SalesOrderClass> entSelectedOrderDtls { get; set; }
        List<int> SelectedSalesOrderHDRIDs { get; set; }
        #endregion

        #region Constructor
        public SalesOrderListView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            SelectedSalesOrderHDRIDs = new List<int>();
           string NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            colGrandTotal.DefaultCellStyle.Format = NumberFormat;
            PopulateAllSalesOrders();
        }
        #endregion

        #region Form Events
        private void PopulateAllSalesOrders()
        {
            if (txtOrderNo.Text.Trim() == "")
            {
                entSalesOrders = db.SalesOrderHDRs
                    .Select(x=>new SalesOrderHDRClass
                    {
                        id=x.id,
                        VoucherNo=x.VoucherNo,
                        VoucherDate=x.VoucherDate,
                        GrandTotal=x.GrandTotal,
                        Select=false
                    }
                    )
                    .OrderBy(x => x.id).ToList();
            }
            else
            {
                string sOrderNo = txtOrderNo.Text.ToUpper();
                entSalesOrders = db.SalesOrderHDRs
                    .Where(x=>x.VoucherNo.ToUpper().Contains(sOrderNo))
                    .Select(x => new SalesOrderHDRClass
                     {
                         id = x.id,
                         VoucherNo = x.VoucherNo,
                         VoucherDate = x.VoucherDate,
                         GrandTotal = x.GrandTotal,
                         Select = false
                     }
                     )
                     .OrderBy(x => x.id).ToList();
            }
            bindSalesOrders.DataSource = null;
            dgVouchers.DataSource = null;
            dgVouchers.AutoGenerateColumns = false;
            bindSalesOrders.DataSource = entSalesOrders;
            dgVouchers.DataSource = bindSalesOrders;
        }
        private bool SelectOrders()
        {
            SelectedSalesOrderHDRIDs = entSalesOrders.Where(x => x.Select == true).Select(x=>x.id).ToList();
            if (SelectedSalesOrderHDRIDs.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void dgVouchers_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            btnOK_Click(sender, e);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (SelectOrders())
            {
                SalesOrderItemListView frm = new SalesOrderItemListView(SelectedSalesOrderHDRIDs);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    entSelectedOrderDtls = frm.entSelectedOrders;
                    this.DialogResult = DialogResult.OK;
                }   
            }

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            entSelectedOrderDtls = new List<SalesOrderClass>();
            this.DialogResult = DialogResult.Cancel;
        }
        private void txtOrderNo_TextChanged(object sender, EventArgs e)
        {
            PopulateAllSalesOrders();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            btnCancel_Click(sender, e);
        }
        private void txtOrderNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if (txtOrderNo.Text.Trim() == "") { return; }
                btnOK_Click(sender, e);
            }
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
    }
}
