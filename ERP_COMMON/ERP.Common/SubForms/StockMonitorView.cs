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
namespace atACC.Common
{
    public partial class StockMonitorView : BFormBase
    {
        int ProductID;
        string NumberFormat;
        public StockMonitorView(int _iproductid)
        {
            InitializeComponent();
            ProductID = _iproductid;
            txtProductName.Tag = _iproductid;
            using (atACCContextEntities db = atContext.CreateContext())
            {
                Product p = db.Products.Where(x => x.id == _iproductid).SingleOrDefault();
                if (p != null)
                {
                    txtProductName.Text = p.Name;
                }
            }
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            pnlUnit.Visible = GlobalFunctions.blnUnit;    
            ShowStockMonitor();
            dgMonitor.BackgroundColor = dgUnitRates.BackgroundColor = dgMultirates.BackgroundColor = Color.White;
        }
        private void ShowStockMonitor()
        {
            colPurchaseRate.DefaultCellStyle.Format = NumberFormat;
            colSalesRate.DefaultCellStyle.Format = NumberFormat;
            colSrate.DefaultCellStyle.Format = NumberFormat;
            int iProductID = txtProductName.Tag.ToInt32();
            DataSet dsStockMonitor = new DataSet();
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.SPName = "Sp_StockMonitor";
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("ProductID", iProductID));
            dsStockMonitor=sqlHelper.ExecuteProcedure();

            int? iBaseUnitID=null;
            DataTable dtBaseUnit = new DataTable();
            string sql = "select id,ISNULL(Name,'') AS Unit from TB_ADM_ProductUnits where FK_ProductID=" + iProductID + " AND isBaseUnit=1";
            dtBaseUnit = sqlHelper.FillData(sql);
            if (dtBaseUnit.Rows.Count > 0)
            {
                lblBaseUnit.Text = dtBaseUnit.Rows[0]["Unit"].ToString();
                iBaseUnitID = dtBaseUnit.Rows[0]["id"].ToString().ToInt32();
            }
            sql = @"select p.id,isnull(pu.Name,'') as Unit,isnull(pr.PurchaseRate,0) as PurchaseRate
                ,isnull(pr.SalesRate,0) as SalesRate
                ,isnull(pu.CF,1) as CF,isnull(pu.RevCF,1) AS RevCF from TB_ADM_Product p
                left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id
                left join TB_ADM_ProductRates pr on pr.FK_ProductID=p.id and pr.FK_UnitID=pu.id and pr.FK_BatchID is null
                and pr.FK_RateID is null and pr.isDefault=1 
                where p.id=" + iProductID + @" and isnull(pu.isBaseUnit,0)=0 order by pu.id asc " ;
                
            DataTable dtUnitRates = new DataTable();
            dtUnitRates = sqlHelper.FillData(sql);
            dgUnitRates.AutoGenerateColumns = false;
            dgUnitRates.DataSource = null;
            dgUnitRates.DataSource = dtUnitRates.DefaultView;
            dgUnitRates.CurrentCell = null;
            decimal cf1, cf2, cf3, cf4;
            cf1 = 0;cf2 = 0;cf3 = 0;cf4 = 0;
            colUnit1.Visible = false; colUnit2.Visible = false; colUnit3.Visible = false;
            colUnit4.Visible = false;
            if (dtUnitRates.Rows.Count > 0 && dtUnitRates.Rows[0]["Unit"].ToString() != "")
            {
                cf1 = dtUnitRates.Rows[0]["CF"].ToString().ToDecimal();
                colUnit1.Visible = true;
                colUnit1.HeaderText = dtUnitRates.Rows[0]["Unit"].ToString();
            }
            if (dtUnitRates.Rows.Count > 1)
            {
                cf2 = dtUnitRates.Rows[1]["CF"].ToString().ToDecimal();
                colUnit2.Visible = true;
                colUnit2.HeaderText = dtUnitRates.Rows[1]["Unit"].ToString();
            }
            if (dtUnitRates.Rows.Count > 2)
            {
                cf3 = dtUnitRates.Rows[2]["CF"].ToString().ToDecimal();
                colUnit3.Visible = true;
                colUnit3.HeaderText = dtUnitRates.Rows[2]["Unit"].ToString();
            }
            if (dtUnitRates.Rows.Count > 3)
            {
                cf4 = dtUnitRates.Rows[3]["CF"].ToString().ToDecimal();
                colUnit4.Visible = true;
                colUnit4.HeaderText = dtUnitRates.Rows[3]["Unit"].ToString();
            }
            foreach (DataRow drow in dsStockMonitor.Tables[0].Rows)
            {
                if (cf1 != 0)
                {
                    drow["Unit1"] = drow["Stock"].ToString().ToDecimal() / cf1;
                }
                if (cf2 != 0)
                {
                    drow["Unit2"] = drow["Stock"].ToString().ToDecimal() / cf2;
                }
                if (cf3 != 0)
                {
                    drow["Unit3"] = drow["Stock"].ToString().ToDecimal() / cf3;
                }
                if (cf4 != 0)
                {
                    drow["Unit4"] = drow["Stock"].ToString().ToDecimal() / cf4;
                }
            }

            dgMonitor.AutoGenerateColumns = false;
            dgMonitor.DataSource = dsStockMonitor.Tables[0].DefaultView;
            dgMonitor.CurrentCell = null;
            fillLastRates(iProductID, iBaseUnitID);

            //Multirate
            sql = @"select p.id,isnull(m.RateName,'') as Multirate,isnull(pr.PurchaseRate,0) as PurchaseRate
                ,isnull(pr.SalesRate,0) as SalesRate
                from TB_ADM_Product p
                left join TB_ADM_MultiRate m on 1=1
                left join TB_ADM_ProductRates pr on pr.FK_ProductID=p.id and pr.FK_UnitID is null and pr.FK_BatchID is null
                and pr.FK_RateID = m.id and pr.isDefault=1 
                where p.id=" + iProductID + @" order by m.id asc ";
            dgMultirates.AutoGenerateColumns = false;
            dgMultirates.DataSource = sqlHelper.FillData(sql);
            dgMultirates.CurrentCell = null;
        }
        private void fillLastRates(int iproductid, int? iBaseUnitID)
        {
            
            ANIHelper _anihelper = new ANIHelper();
            atACCContextEntities db=atContext.CreateContext();
            lblLastPurchaseRate.Text = _anihelper
                .GetLastPurchaseRate(db, iproductid, null, null, iBaseUnitID, "", "", "", "")
                .ToString(NumberFormat);
            lblLastSalesRate.Text = _anihelper
                .GetLastSalesRate(db, iproductid, null, null, iBaseUnitID, "", "", "", "")
                .ToString(NumberFormat);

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
                        txtProductName.SelectAll();
                        ShowStockMonitor();
                        e.Handled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void StockMonitorView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }

        private void StockMonitorView_Load(object sender, EventArgs e)
        {
           
        }

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void StockMonitorView_Shown(object sender, EventArgs e)
        {
            txtProductName.Focus();
        }
    }
}
