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
namespace atACC.ANI.Transactions
{
    public partial class EditPOSItemView : FormBase
    {
        #region Constructor
        atACCContextEntities db;
        int iProductID;
        List<ProductUnit> entProductUnits;
        List<MultiRate> entMultiRates;
        List<Employee> entSalesMans;
        List<PromotionHDR> entPromotions;
        Product entProduct;
        public POSDTL posDTL;
        POSView parent;
        ANIHelper anihelper;
        string NumberFormat,sQtyFormat;
        string Column;
        public bool blnFromRate { get; set; }
        public EditPOSItemView(POSDTL _posDtl, string _NumberFormat,string _sQtyFormat,POSView _parent,string _Column, List<Employee> _entSalesMans, List<PromotionHDR> _entPromotions)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            sQtyFormat = _sQtyFormat;
            db = atContext.CreateContext();
            anihelper = new ANIHelper();
            posDTL = _posDtl;
            parent = _parent;
            entSalesMans = _entSalesMans;
            entPromotions = _entPromotions;
            iProductID = posDTL.FK_ProductID.toInt32();
            LoadSettings();
            populateEntities();
            populateUnits();
            populateMultiRates();
            PopulatePromotions();
            if (_posDtl.FK_SalesManID != null) SetEmployee(_posDtl.FK_SalesManID);

            lblProduct.Text = entProduct.Name;
            pnlUnits.Visible = GlobalFunctions.blnUnit;
            pnlMultiRates.Visible = GlobalFunctions.blnMultiRate;
            txtInclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInSales;
            lblInclusiveCap.Visible = GlobalFunctions.blnInclusiveRateInSales;
            fillPOSDtls();
            txtFreeQty.Visible = GlobalFunctions.blnFreeIssues;
            lblFreeCap.Visible = GlobalFunctions.blnFreeIssues;
            //numkeypad.QtyButton.Enabled = false;
            //numkeypad.RateButton.Enabled = false;

            Column = _Column;
            lblSpecDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
            txtSpecDiscount.Visible = GlobalFunctions.blnSpecialDiscount;
            lblSpecDiscountPercentage.Visible = GlobalFunctions.blnSpecialDiscount;
            txtSpecDiscountPercentage.Visible = GlobalFunctions.blnSpecialDiscount;
            txtSalesRate.Enabled = txtQty.Enabled = txtFreeQty.Enabled = !GlobalFunctions.blnUsrLockRateEdit;
            txtInclusiveRate.Enabled = !GlobalFunctions.blnUsrLockRateEdit;
            cmbPromotion.SelectedValue = _posDtl.FK_PromotionHDRID ?? 0;
        }

        private void SetEmployee(int? iEmpleyeeID)
        {
            Employee emp = db.Employees.Where(x => x.id == iEmpleyeeID).SingleOrDefault();
            btnSalesMan.Text = emp.Name;
            btnSalesMan.Tag = emp.id;
            btnSalesMan.Refresh();
        }
        #endregion

        #region Public Events
        private void fillPOSDtls()
        {
            if (posDTL.FK_RateID != null)
            {
                MultiRate mrate = db.MultiRates.Where(x => x.id == posDTL.FK_RateID).SingleOrDefault();
                if (mrate != null)
                {
                    lblMultiRate.Text = mrate.RateName;
                    lblMultiRate.Tag = mrate.id;
                }
                else
                {
                    lblMultiRate.Text = GlobalFunctions.strDefaultCaption;
                    lblMultiRate.Tag = null;
                }
            }
            if (posDTL.FK_UnitID != null)
            {
                ProductUnit punit = db.ProductUnits.Where(x => x.id == posDTL.FK_UnitID && x.FK_ProductID == posDTL.FK_ProductID).SingleOrDefault();
                if (punit != null)
                {
                    lblUnitCap.Text = punit.Name;
                    lblUnitCap.Tag = punit.id;
                }
                else
                {
                    lblUnitCap.Text =GlobalFunctions.strDefaultCaption;
                    lblUnitCap.Tag = null;
                }
            }
            txtQty.Value2 = posDTL.Qty.ToDecimal();
            txtSalesRate.Value2 = posDTL.Rate.ToDecimal();
            txtInclusiveRate.Value2 = posDTL.InclusiveRate.ToDecimal();
            lblVAT.Visible = GlobalFunctions.blnVAT;
            vatCap.Visible = GlobalFunctions.blnVAT;
            lblExciseDuty.Visible = GlobalFunctions.blnExiseDuty;
            exiseDutyCap.Visible = GlobalFunctions.blnExiseDuty;
            lblAddnlTax.Visible = GlobalFunctions.blnAddnlTax;
            addnlTaxCap.Visible = GlobalFunctions.blnAddnlTax;
            lblTax1.Visible = GlobalFunctions.blnTax1;
            tax1Cap.Visible = GlobalFunctions.blnTax1;
            lblTax2.Visible = GlobalFunctions.blnTax2;
            tax2Cap.Visible = GlobalFunctions.blnTax2;
            lblTax3.Visible = GlobalFunctions.blnTax3;
            tax3Cap.Visible = GlobalFunctions.blnTax3;

            txtItemNote.Text = posDTL.ItemNote;
            if (posDTL!=null)
            {
                lblGross.Value = posDTL.Amount.ToDecimal();
                lblTotDiscount.Value = posDTL.SlabDiscount.ToDecimal() + posDTL.AddnlDiscount.ToDecimal() + posDTL.SpcialDiscount.ToDecimal();
                lblTax1.Value = posDTL.Tax1Amount.ToDecimal();
                lblTax2.Value = posDTL.Tax2Amount.ToDecimal();
                lblTax3.Value = posDTL.Tax3Amount.ToDecimal();
                lblAddnlTax.Value = posDTL.AddnlTaxAmount.ToDecimal();
                lblExciseDuty.Value = posDTL.ExciseAmount.ToDecimal();
                lblVAT.Value = posDTL.VATAmount.ToDecimal();
                lblCGST.Value = posDTL.CGSTAmount.ToDecimal();
                lblSGST.Value = posDTL.SGSTAmount.ToDecimal();
                lblIGST.Value = posDTL.IGSTAmount.ToDecimal();
                lblNetAmount.Value = posDTL.NetAmount.ToDecimal();
                txtSpecDiscount.Value2 = posDTL.SpcialDiscount.ToDecimal();
                if(posDTL.DiscountPerc.ToDecimal() > 0)
                {
                    txtSpecDiscountPercentage.Value2 = posDTL.DiscountPerc.ToDecimal();
                }
                else if (posDTL.Amount > 0 && posDTL.SpcialDiscount > 0)
                {
                    txtSpecDiscountPercentage.Value2 = (posDTL.SpcialDiscount.ToDecimal() / posDTL.Amount.ToDecimal()) * 100;
                }
            }
        }
        private void LoadSettings()
        {
            txtSalesRate.Format = NumberFormat;
            txtInclusiveRate.Format = NumberFormat;
            txtQty.Format = sQtyFormat;
            txtFreeQty.Format = NumberFormat;
            lblNetAmount.Format = NumberFormat;
            txtSpecDiscount.Format = NumberFormat;
            txtSpecDiscountPercentage.Format = NumberFormat;
        }
        private void populateEntities()
        {
            entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == iProductID).ToList();
            entMultiRates = db.MultiRates.OrderBy(x=>x.id).ToList();
            entProduct = db.Products.Where(x => x.id == iProductID).SingleOrDefault();
        }
       
        private void populateUnits()
        {
            foreach (ProductUnit productunit in entProductUnits)
            {
                atPOSButton btnProductUnit = new atPOSButton();
                btnProductUnit.Text = productunit.Name;
                btnProductUnit.Size = new Size(80, 60);
                btnProductUnit.FlatStyle = FlatStyle.Flat;
                btnProductUnit.FlatAppearance.BorderSize = 0;
                btnProductUnit.ForeColor = Color.Black;
                btnProductUnit.BackColor = SystemColors.ButtonShadow;
                btnProductUnit.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnProductUnit.Tag = productunit;
                btnProductUnit.Click += (sndd, ee) =>
                {
                    ProductUnit _selectedUnit = (ProductUnit)btnProductUnit.Tag;
                    lblUnitCap.Text = _selectedUnit.Name;
                    lblUnitCap.Tag = _selectedUnit.id;
                    SelectRate();
                };
                pnlUnits.Controls.Add(btnProductUnit);
            }
            // Add Default Unit
            atPOSButton btnDefaultUnit = new atPOSButton();
            btnDefaultUnit.Text = "Default";
            btnDefaultUnit.Size = new Size(80, 60);
            btnDefaultUnit.FlatStyle = FlatStyle.Flat;
            btnDefaultUnit.FlatAppearance.BorderSize = 0;
            btnDefaultUnit.ForeColor = Color.Black;
            btnDefaultUnit.BackColor = SystemColors.ButtonShadow;
            btnDefaultUnit.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnDefaultUnit.Tag = null;
            btnDefaultUnit.Click += (sndd, ee) =>
            {
                lblUnitCap.Text = "Default";
                lblUnitCap.Tag = null;
                SelectRate();
            };
            pnlUnits.Controls.Add(btnDefaultUnit);
        }
        private void populateMultiRates()
        {
            // Add Default MultiRate
            atPOSButton btnDefault = new atPOSButton();
            btnDefault.Text = "Default";
            btnDefault.Size = new Size(80, 60);
            btnDefault.FlatStyle = FlatStyle.Flat;
            btnDefault.FlatAppearance.BorderSize = 0;
            btnDefault.ForeColor = Color.Black;
            btnDefault.BackColor = SystemColors.ButtonShadow;
            btnDefault.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnDefault.Tag = null;
            btnDefault.Click += (sndd, ee) =>
            {
                lblMultiRate.Text = "Default";
                lblMultiRate.Tag = null;
                SelectRate();
            };
            pnlMultiRates.Controls.Add(btnDefault);

            foreach (MultiRate multiRate in entMultiRates)
            {
                atPOSButton btnMultiRate = new atPOSButton();
                btnMultiRate.Text = multiRate.RateName;
                btnMultiRate.Size = new Size(80, 60);
                btnMultiRate.FlatStyle = FlatStyle.Flat;
                btnMultiRate.FlatAppearance.BorderSize = 0;
                btnMultiRate.ForeColor = Color.Black;
                btnMultiRate.BackColor = SystemColors.ButtonShadow;
                btnMultiRate.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnMultiRate.Tag = multiRate;
                btnMultiRate.Click += (sndd, ee) =>
                {
                    MultiRate _selectedRate = (MultiRate)btnMultiRate.Tag;
                    lblMultiRate.Text = _selectedRate.RateName;
                    lblMultiRate.Tag = _selectedRate.id;
                    SelectRate();
                };
                pnlMultiRates.Controls.Add(btnMultiRate);
            }
            
        }
        private void PopulatePromotions()
        {
            cmbPromotion.DataSource = entPromotions;
            cmbPromotion.DisplayMember = "Name";
            cmbPromotion.ValueMember = "id";
        }

        private void SelectRate()
        {
            if (lblUnitCap.Tag != null)
            {
                posDTL.FK_UnitID = lblUnitCap.Tag.ToInt32();
            }
            else
            {
                posDTL.FK_UnitID = null;
            }
            if (lblMultiRate.Tag != null)
            {
                posDTL.FK_RateID = lblMultiRate.Tag.ToInt32();
            }
            else
            {
                posDTL.FK_RateID = null;
            }
            int iPartyID = (parent.btnCustomer.Tag == null ? 0 : parent.btnCustomer.Tag.ToInt32());
            posDTL.Rate=anihelper.SelectRateFromProduct(posDTL, db, ENMVMTTransactionType.POS, iPartyID);
            posDTL.InclusiveRate = posDTL.Rate;
            parent.TaxCalculations(posDTL, true, true, false);
            fillPOSDtls();
        }
        #endregion

        #region Form Events
        private void EditPOSItemView_Load(object sender, EventArgs e)
        {
            if (Column == "colQty")
            {
                this.ActiveControl = txtQty;
                txtQty.SelectAll();
            }
            else if (Column == "colFreeQty")
            {
                this.ActiveControl = txtFreeQty;
                txtFreeQty.SelectAll();
            }
            else if (Column == "colRate" && GlobalFunctions.blnInclusiveRateInSales)
            {
                this.ActiveControl = txtInclusiveRate;
                txtInclusiveRate.SelectAll();
            }
            else if (Column == "colRate" && !GlobalFunctions.blnInclusiveRateInSales)
            {
                this.ActiveControl = txtSalesRate;
                txtSalesRate.SelectAll();
            }
            else if (Column == "colSpecialDiscount")
            {
                this.ActiveControl = txtSpecDiscount;
                txtSpecDiscount.SelectAll();
            }
            else
            {
 
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtQty.Value2 == 0) 
            {
                errPrvdr.SetError(txtQty, MessageKeys.MsgQuantityMustBeGreaterThanZero);
                return;
            }
            if (txtSalesRate.Value2 <= 0)
            {
                errPrvdr.SetError(txtSalesRate, MessageKeys.MsgRateMustBeGreaterThanZero);
                return;
            }
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtFreeQty_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }

        private void txtSalesRate_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtSalesRate_Enter(object sender, EventArgs e)
        {
          
        }

        private void txtInclusiveRate_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtInclusiveRate_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtSalesRate_Validated(object sender, EventArgs e)
        {
            posDTL.Rate = txtSalesRate.Value2;
            posDTL.Qty = txtQty.Value2;
            posDTL.FreeQty = txtFreeQty.Value2;
            parent.TaxCalculations(posDTL, true, true, true);
            fillPOSDtls();
        }

        private void txtInclusiveRate_Validated(object sender, EventArgs e)
        {
            posDTL.InclusiveRate = txtInclusiveRate.Value2;
            blnFromRate = false;
            parent.TaxCalculations(posDTL, true, true, false);
            fillPOSDtls();
        }

        private void EditPOSItemView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.D:
                        txtSpecDiscountPercentage.Focus();
                        break;
                    case Keys.V:
                        txtSpecDiscount.Focus();
                        break;
                    case Keys.F1:
                        txtQty.Focus();
                        break;
                    case Keys.F2:
                        txtSalesRate.Focus();
                        break;
                    case Keys.I:
                        txtInclusiveRate.Focus();
                        break;
                }
            }
            switch (e.KeyCode)
            {                
                case Keys.F4:
                    btnSalesMan_Click(sender, e);
                    break;
            }
        }

        private void txtSalesRate_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void txtQty_Validated(object sender, EventArgs e)
        {
            posDTL.Rate = txtSalesRate.Value2;
            posDTL.Qty = txtQty.Value2;
            posDTL.FreeQty = txtFreeQty.Value2;
            if (GlobalFunctions.blnEnablePromotion)
                parent.ApplyPromotion(posDTL);
            parent.TaxCalculations(posDTL, true, true, true);
            fillPOSDtls();
        }
        private void txtSpecDiscount_Validated(object sender, EventArgs e)
        {
            posDTL.SpcialDiscount = txtSpecDiscount.Value2;
            if (posDTL.Amount > 0 && posDTL.SpcialDiscount > 0)
            {
                txtSpecDiscountPercentage.Value2 = (posDTL.SpcialDiscount.ToDecimal() / posDTL.Amount.ToDecimal()) * 100;
            }
            parent.TaxCalculations(posDTL, true, true, true);
            fillPOSDtls();
        }
        private void txtSpecDiscountPercentage_Validated(object sender, EventArgs e)
        {
            txtSpecDiscount.Value2 = (posDTL.Amount.ToDecimal() * (txtSpecDiscountPercentage.Value2)) / 100;
            posDTL.SpcialDiscount = txtSpecDiscount.Value2;
            posDTL.DiscountPerc = txtSpecDiscountPercentage.Value2;
            parent.TaxCalculations(posDTL, true, true, true);
            fillPOSDtls();
        }

        private void txtSpecDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtSpecDiscountPercentage_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void txtSpecDiscount_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtSpecDiscountPercentage_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtItemNote_Validated(object sender, EventArgs e)
        {
            posDTL.ItemNote = txtItemNote.Text;
        }

        private void btnSalesMan_Click(object sender, EventArgs e)
        {
            SelectSalesMan salesMan = new SelectSalesMan(entSalesMans);
            if (salesMan.ShowDialog() == DialogResult.OK)
            {
                if (salesMan.SelectedID != null)
                {
                    SetEmployee(salesMan.SelectedID);
                    posDTL.FK_SalesManID = salesMan.SelectedID;
                }
            }
        }

        private void numkeypad_atQtyClick(object source)
        {
            txtQty.Focus();
            txtQty.SelectAll();
        }

        private void numkeypad_atRateClick(object source)
        {
            txtSalesRate.Focus();
            txtSalesRate.SelectAll();
        }

        private void txtQty_Validating(object sender, CancelEventArgs e)
        {
            if (txtQty.Value > GlobalFunctions.dcQtyRateLimit)
            {
                Console.Beep(600, 1000);
                atMessageBox.Show("Limit exceed for Qty ");
                e.Cancel = true;
            }
        }

        private void txtFreeQty_Validating(object sender, CancelEventArgs e)
        {
            if (txtFreeQty.Value > GlobalFunctions.dcQtyRateLimit)
            {
                Console.Beep(600, 1000);
                atMessageBox.Show("Limit exceed for Free ");
                e.Cancel = true;
            }
        }

        private void txtSalesRate_Validating(object sender, CancelEventArgs e)
        {
            if (txtSalesRate.Value > GlobalFunctions.dcQtyRateLimit)
            {
                Console.Beep(600, 1000);
                atMessageBox.Show("Limit exceed for Rate ");
                e.Cancel = true;
            }
        }

        private void txtInclusiveRate_Validating(object sender, CancelEventArgs e)
        {
            if (txtInclusiveRate.Value > GlobalFunctions.dcQtyRateLimit)
            {
                Console.Beep(600, 1000);
                atMessageBox.Show("Limit exceed for Rate ");
                e.Cancel = true;
            }
        }

        private void txtFreeQty_Validated(object sender, EventArgs e)
        {
            posDTL.Rate = txtSalesRate.Value2;
            posDTL.Qty = txtQty.Value2;
            posDTL.FreeQty = txtFreeQty.Value2;
            parent.TaxCalculations(posDTL, true, true, true);
            fillPOSDtls();
        }
        #endregion
    }
}
