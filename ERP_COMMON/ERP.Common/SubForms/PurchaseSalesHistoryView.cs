using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using LocalORM;
using atACCORM;
using System.Data.SqlClient;
using atACC.CommonExtensions;
using atACCFramework.UserControls;

namespace atACC.Common
{
    public partial class PurchaseSalesHistoryView : BFormBase
    {

        #region Private Variables
        public int ProductID { get; set; }
        public int PartySupplierID { get; set; }
        public string PartyName { get; set; }
        string NumberFormat, sQtyFormat;
        #endregion

        #region Constructor
        public PurchaseSalesHistoryView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void pnlHeader2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                atACC.Common.SubForms.ItemSearchView frm = new atACC.Common.SubForms.ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    using (atACCContextEntities db = atContext.CreateContext())
                    {
                        Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                        txtProductName.Text = p.Name;
                        txtProductName.Tag = p.id;
                        txtProductName.SelectAll();
                        ShowSalesHistory();
                        ShowPurchaseHistory();
                        e.Handled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowSalesHistory()
        {
            if (txtProductName.Tag == null) { return; }
            SqlHelper sqlHelper = new SqlHelper();
            ANIHelper aniHelper = new ANIHelper();
             DataTable dtHistory = new DataTable();
             List<SqlParameter> sqlParameters = new List<SqlParameter>();
             sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Tag.ToString().ToInt32()));
            int iAccountID;
            if (txtPartySupplier.Text.Trim() == "" || txtPartySupplier.Tag==null)
            {
                iAccountID = 0;
                iAccountID = PartySupplierID;
            }
            else
            {
                iAccountID = txtPartySupplier.Tag.ToString().ToInt32();
            }
            sqlParameters.Add(new SqlParameter("CashAccountID", iAccountID));
            sqlParameters.Add(new SqlParameter("PartyName", PartyName));
            if (aniHelper.isUnderCashInHand(iAccountID))
            {
                sqlParameters.Add(new SqlParameter("isCash", 1));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("isCash", 0));
            }
            dtHistory = sqlHelper.ExecuteProcedure("SpSalesHistory", sqlParameters).Tables[0];
                dgSales.AutoGenerateColumns = false;
                bindSalesHistory.DataSource = null;
                dgSales.DataSource = null;
                bindSalesHistory.DataSource = dtHistory;
                dgSales.DataSource = bindSalesHistory;
            dgSales.ClearSelection();
        }
        private void ShowPurchaseHistory()
        {
            if (txtProductName.Tag == null) { return; }
            SqlHelper sqlHelper = new SqlHelper();
            ANIHelper aniHelper = new ANIHelper();
            DataTable dtHistory = new DataTable();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Tag.ToString().ToInt32()));
            int iAccountID;
            if (txtPartySupplier.Text.Trim() == "" || txtPartySupplier.Tag == null)
            {
                iAccountID = 0;
            }
            else
            {
                iAccountID = txtPartySupplier.Tag.ToString().ToInt32();
            }
            sqlParameters.Add(new SqlParameter("CashAccountID", iAccountID));
            sqlParameters.Add(new SqlParameter("PartyName", PartyName));
            if (aniHelper.isUnderCashInHand(iAccountID))
            {
                sqlParameters.Add(new SqlParameter("isCash", 1));
            }
            else
            {
                sqlParameters.Add(new SqlParameter("isCash", 0));
            }
            dtHistory = sqlHelper.ExecuteProcedure("SpPurchaseHistory", sqlParameters).Tables[0];
            dgPurchase.AutoGenerateColumns = false;
            bindPurchaseHistory.DataSource = null;
            dgPurchase.DataSource = null;
            bindPurchaseHistory.DataSource = dtHistory;
            dgPurchase.DataSource = bindPurchaseHistory;
            dgPurchase.ClearSelection();
        }
        private void PurchaseSalesHistoryView_Load(object sender, EventArgs e)
        {
            //History Grid
            col_his_usertype1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            col_his_usertype2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            col_his_usertype3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            col_his_usertype4.HeaderText = Common.GlobalFunctions.UserType4Caption;
            col_his_bacth.Visible = GlobalFunctions.blnBatch;
            col_his_unit.Visible = GlobalFunctions.blnUnit;
            col_his_multirate.Visible = GlobalFunctions.blnMultiRate;
            col_his_usertype1.Visible = GlobalFunctions.blnUserType1;
            col_his_usertype2.Visible = GlobalFunctions.blnUserType2;
            col_his_usertype3.Visible = GlobalFunctions.blnUserType3;
            col_his_usertype4.Visible = GlobalFunctions.blnUserType4;
            col_his_ExRate.Visible = GlobalFunctions.blnMultiCurrency;
            col_his_LCRate.Visible = GlobalFunctions.blnMultiCurrency;
            //History Grid
            col_his_pi_ustype1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            col_his_pi_ustype2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            col_his_pi_ustype3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            col_his_pi_ustype4.HeaderText = Common.GlobalFunctions.UserType4Caption;
            col_his_pi_colbatch.Visible = GlobalFunctions.blnBatch;
            col_his_pi_unit.Visible = GlobalFunctions.blnUnit;
            col_his_pi_mrate.Visible = GlobalFunctions.blnMultiRate;
            col_his_pi_ustype1.Visible = GlobalFunctions.blnUserType1;
            col_his_pi_ustype2.Visible = GlobalFunctions.blnUserType2;
            col_his_pi_ustype3.Visible = GlobalFunctions.blnUserType3;
            col_his_pi_ustype4.Visible = GlobalFunctions.blnUserType4;
            col_his_pi_ExRate.Visible = GlobalFunctions.blnMultiCurrency;
            col_his_pi_LCRate.Visible = GlobalFunctions.blnMultiCurrency;

            //Decimals settings
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
            col_his_qty.DefaultCellStyle.Format = sQtyFormat;
            col_his_pi_qty.DefaultCellStyle.Format = sQtyFormat;
            col_his_srate.DefaultCellStyle.Format = NumberFormat;
            col_his_ExRate.DefaultCellStyle.Format = NumberFormat;
            col_his_LCRate.DefaultCellStyle.Format = NumberFormat;
            col_his_pi_rate.DefaultCellStyle.Format = NumberFormat;
            col_his_pi_ExRate.DefaultCellStyle.Format = NumberFormat;
            col_his_pi_LCRate.DefaultCellStyle.Format = NumberFormat;

            atACCContextEntities db1 = atContext.CreateContext();
            if (ProductID != 0)
            {
                Product p = db1.Products.Where(x => x.id == ProductID).SingleOrDefault();
                if (p != null)
                {
                    txtProductName.Text = p.Name;
                    txtProductName.Tag = p.id;
                    txtProductName.SelectAll();
                }
            }
            if (PartySupplierID != 0)
            {
                AccountLedger al = db1.AccountLedgers.Where(x => x.id == PartySupplierID).SingleOrDefault();
                if (al != null)
                {
                    txtPartySupplier.Tag = PartySupplierID;
                    txtPartySupplier.Text = al.LedgerName;
                    txtPartySupplier.SelectAll();
                }
            }
            ShowSalesHistory();
            ShowPurchaseHistory();
        }
        private void txtPartySupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
            {
                return;
            }
            AccountSearchView frm = new AccountSearchView(e.KeyChar.ToString());
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.selectedAccountID != 0)
                {
                    txtPartySupplier.Tag = frm.selectedAccountID;
                    txtPartySupplier.Text = frm.selectedName;
                    txtPartySupplier.SelectAll();
                    e.Handled = true;
                    ShowSalesHistory();
                    ShowPurchaseHistory();
                    
                }
                else
                {
                    txtPartySupplier.Text = "";
                }
            }
        }
        private void txtPartySupplier_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                ShowSalesHistory();
                ShowPurchaseHistory();
                e.Handled = true;
            }
        }
        #endregion
    }
  
}

