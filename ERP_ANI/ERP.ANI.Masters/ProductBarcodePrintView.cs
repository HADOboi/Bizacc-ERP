using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ANI.Masters
{
    public partial class ProductBarcodePrintView : BFormBase
    {
        ANIHelper aniHelper;
        int productID;
        atACCContextEntities db;
        public ProductBarcodePrintView(string sBarcode, string sNumberFormat, atACCContextEntities db)
        {
            InitializeComponent();
            txtBarcodeCode.Text = sBarcode;
            aniHelper = new ANIHelper();
            txtSalesRate.Format = sNumberFormat;
            this.db = db;   
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
        public void FillBarcodeDetails()
        {
            Product product = db.Products.FirstOrDefault(x => x.Code == txtBarcodeCode.Text || x.InterNationalBarcode == txtBarcodeCode.Text);
            if (product != null)
            {
                productID = product.id;
                lblCode.Text = product.Code;
                lblProductName.Text = product.Name;

                List<ProductUnit> units = db.ProductUnits.Where(x => x.FK_ProductID == product.id)
                    .ToList();
                cmbUints.DataSource = units;
                ProductUnit baseUnit = units.FirstOrDefault(x => x.isBaseUnit == 1);
                if (baseUnit?.id != null)
                {
                    cmbUints.SelectedValue = baseUnit?.id;
                    txtSalesRate.Value = aniHelper.GetDefaultUnitRate(db, product.id, baseUnit?.id).SalesRate.ToDecimal();
                }
                else
                {
                    cmbUints.SelectedIndex = -1;
                    txtSalesRate.Value = aniHelper.GetDefaultRate(db, product.id).SalesRate.ToDecimal();
                }
                
            }
            else
            {
                Clear();
            }
        }

        private void cmbUints_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbUints.SelectedIndex != -1)
            {
                txtSalesRate.Value = aniHelper.GetDefaultUnitRate(db, productID, cmbUints.SelectedValue.ToInt32()).SalesRate.ToDecimal();
            }

        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            productID = 0;
            txtBarcodeCode.Text = lblCode.Text = lblProductName.Text = "";
            txtSalesRate.Value = 0;
            cmbUints.SelectedIndex = -1;
            txtBarcodeCode.Focus();
        }

        private void txtBarcodeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                FillBarcodeDetails();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if(txtQty.Value == 0)
            {
                atMessageBox.Show("Invalid Qty");
                txtQty.Focus();
                return;
            }
            BarcodeHelper barcodeHelper = new BarcodeHelper();
            List<InventoryDTL2> entInventoryDTLs = new List<InventoryDTL2>();
            int? unitID = cmbUints.SelectedIndex == -1 ? null : (int?)cmbUints.SelectedValue;
            entInventoryDTLs.Add(new InventoryDTL2
            {
                FK_ProductID = productID,
                FK_UnitID = unitID,
                FK_BatchID = null,
                FK_RateID = null,
                ProductCode = lblCode.Text,
                ProductName = lblProductName.Text,
                Qty = txtQty.Value,
                SalesRate = txtSalesRate.Value,
                InclusiveRate = txtSalesRate.Value
            });
            barcodeHelper.PrintBarcode(ref db, entInventoryDTLs, 0, ENMVBarcodeTransactions.PurchaseInvoice);
        }

        private void lblCode_TextChanged(object sender, EventArgs e)
        {
            pnInfo.Visible = lblCode.Text.Length > 0;
        }
    }
}
