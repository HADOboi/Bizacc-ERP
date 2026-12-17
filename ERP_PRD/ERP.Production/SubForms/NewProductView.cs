using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
namespace atACC.Production.SubForms
{
    public partial class NewProductView : FormBase
    {
        #region Constructor
        private int _productid;
        private int _contextID;
        private bool NewRecord = false;
        public NewProductView(int productID, int ContextID)
        {
           
            _contextID = ContextID;
            _productid = productID;
            NewRecord = productID == 0 ? true : false;
            InitializeComponent();
        }
        #endregion

        #region Private Variable
        Product entProduct;
        ProductVRL entProductVRL;
        ProductRates entProductRate;
        ProductRates entProductRate1;
        ProductRates entProductRate2;
        ProductRates entProductRate3;
        ProductRates entProductRate4;
        ProductUnit entProductBaseUnit;
        ProductUnit entAdditionalUnit1;
        ProductUnit entAdditionalUnit2;
        ProductUnit entAdditionalUnit3;
        ProductUnit entAdditionalUnit4;
        ProductSlab entSlabPurchaseVAT;
        ProductSlab entSlabPurchaseGST;
        ProductSlab entSlabSalesVAT;
        ProductSlab entSlabSalesGST;
        atACCContextEntities2 db;
        CommonLibClasses objLib;
        #endregion

        #region PopulateEvent
        public void PopulateProductGroup()
        {
            cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x => x.id).ToList();
            cmbProductGroup.DisplayMember = "Name";
            cmbProductGroup.ValueMember = "id";
            cmbProductGroup.SelectedIndex = -1;
        }
        public void PopulateVAT()
        {
            cmbPurVAT.DataSource = db.Slabs.Where(x => x.FK_MasterValueSlabType == 13).OrderBy(x => x.Name).ToList();
            cmbPurVAT.DisplayMember = "Name";
            cmbPurVAT.ValueMember = "id";
            cmbPurVAT.SelectedIndex = -1;

            cmbSaleVAT.DataSource = db.Slabs.Where(x => x.FK_MasterValueSlabType == 13).OrderBy(x => x.Name).ToList();
            cmbSaleVAT.DisplayMember = "Name";
            cmbSaleVAT.ValueMember = "id";
            cmbSaleVAT.SelectedIndex = -1;
        }
        public void PopulateGST()
        {
            cmbPurGST.DataSource = db.Slabs.Where(x => x.FK_MasterValueSlabType == 14).OrderBy(x => x.Name).ToList();
            cmbPurGST.DisplayMember = "Name";
            cmbPurGST.ValueMember = "id";
            cmbPurGST.SelectedIndex = -1;

            cmbSaleGST.DataSource = db.Slabs.Where(x => x.FK_MasterValueSlabType == 14).OrderBy(x => x.Name).ToList();
            cmbSaleGST.DisplayMember = "Name";
            cmbSaleGST.ValueMember = "id";
            cmbSaleGST.SelectedIndex = -1;
        }
        private void EnablePanelBasedOnSettings()
        {
            if (GlobalFunctions.GetANISettings((int)ENANISettings.Unit))
            {
                pnlAdditionalUnitButtons.Visible = false;
                txtBaseUnit.Visible = false;
                lblBaseUnit.Visible = false;
            }
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
            {
                cmbPurVAT.Visible = false;
                cmbSaleVAT.Visible = false;
                lblPurVAT.Visible = false;
                lblSaleVAT.Visible = false;
            }
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
            {
                cmbPurGST.Visible = false;
                cmbSaleGST.Visible = false;
                lblPurGST.Visible = false;
                lblSaleGST.Visible = false;
            }
            if ((!GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
                 && (!GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST)))
            {
                pnlSlabsButton.Visible = false;
            }
        }
        #endregion

        #region FormEvent
        private void NewProductView_Load(object sender, EventArgs e)
        {
            txtCode.Focus();
            pnlStockLevel.Visible = false;
            pnlAdditionalUnit.Visible = false;
            pnlSlabs.Visible = false;
            EnablePanelBasedOnSettings();
            DefaultFormHeight();

            //**Initilise Section**//
            db = atContext2.CreateContext();
            objLib = new CommonLibClasses();
            entProduct = new Product();
            entProductVRL = new ProductVRL();
            PopulateProductGroup();
            if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT))
            {
                PopulateVAT();
            }
            if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST))
            {
                PopulateGST();
            }
            if (!NewRecord)
            {
                #region FillValueFromProductTable
                entProduct = db.Products.Where(x => x.id == _productid).Single();
                txtCode.Text = entProduct.Code;
                txtProductName.Text = entProduct.Name;
                txtDescription.Text = entProduct.Description;
                cmbProductGroup.SelectedValue = entProduct.FK_ProductGroupID.ToString2().ToInt32();
                #endregion

                #region FillValueFromProductUnitTable
                entProductBaseUnit = db.ProductUnits.Where(x => x.id == _productid & x.isBaseUnit == 1).Single();
                txtBaseUnit.Text = entProductBaseUnit.Name;
                List<ProductUnit> productunits = db.ProductUnits.Where(x => x.id == _productid & x.isBaseUnit != 1).ToList();
                int AdditionalUnitNumber = 0;
                foreach (ProductUnit pu in productunits)
                {
                    AdditionalUnitNumber++;
                    if (AdditionalUnitNumber == 1)
                    {
                        entAdditionalUnit1.id = pu.id;
                        txtUnit1.Text = pu.Name;
                        txtcfunit1.Text = pu.CF.ToString2();
                        txtrevcf1.Text = pu.RevCF.ToString2();
                    }
                    else if (AdditionalUnitNumber == 2)
                    {
                        entAdditionalUnit2.id = pu.id;
                        txtUnit2.Text = pu.Name;
                        txtcfUnit2.Text = pu.CF.ToString2();
                        txtrevcf2.Text = pu.RevCF.ToString2();
                    }
                    else if (AdditionalUnitNumber == 3)
                    {
                        entAdditionalUnit3.id = pu.id;
                        txtUnit3.Text = pu.Name;
                        txtcfunit3.Text = pu.CF.ToString2();
                        txtrevcf3.Text = pu.RevCF.ToString2();
                    }
                    else if (AdditionalUnitNumber == 4)
                    {
                        entAdditionalUnit4.id = pu.id;
                        txtUnit4.Text = pu.Name;
                        txtcfUnit4.Text = pu.CF.ToString2();
                        txtrevcf4.Text = pu.RevCF.ToString2();
                    }
                }
                #endregion

                #region FillValueFromProductRateTable
                //**BasicRate Section**//
                entProductRate = db.ProductRates.Where(x => x.id == _productid & x.FK_UnitID == entProductBaseUnit.id).Single();
                txtPurchaseRate.Value = entProductRate.PurchaseRate.Value;
                txtSalesRate.Value = entProductRate.SalesRate.Value;

                //**UnitWiseRate1 Section**//
                entProductRate1 = db.ProductRates.Where(x => x.id == _productid & x.FK_UnitID == entAdditionalUnit1.id).Single();
                txtPRate1.Value = entProductRate.PurchaseRate.Value;
                txtSRate1.Value = entProductRate.SalesRate.Value;

                //**UnitWiseRate2 Section**//
                entProductRate2 = db.ProductRates.Where(x => x.id == _productid & x.FK_UnitID == entAdditionalUnit2.id).Single();
                txtPRate2.Value = entProductRate.PurchaseRate.Value;
                txtSRate2.Value = entProductRate.SalesRate.Value;

                //**UnitWiseRate3 Section**//
                entProductRate3 = db.ProductRates.Where(x => x.id == _productid & x.FK_UnitID == entAdditionalUnit3.id).Single();
                txtPRate3.Value = entProductRate.PurchaseRate.Value;
                txtSRate3.Value = entProductRate.SalesRate.Value;

                //**UnitWiseRate3 Section**//
                entProductRate4 = db.ProductRates.Where(x => x.id == _productid & x.FK_UnitID == entAdditionalUnit4.id).Single();
                txtPRate4.Value = entProductRate.PurchaseRate.Value;
                txtSRate4.Value = entProductRate.SalesRate.Value;
                #endregion

                #region FillValueFromProductVRLTable
                entProductVRL = db.ProductVRLs.Where(x => x.id == _productid).Single();
                txtMinLimit.Text = entProductVRL.MinLimit.ToString2();
                txtReOrderLimit.Text = entProductVRL.ReorderLimit.ToString2();
                txtMaximumLimit.Text = entProductVRL.MaxLimit.ToString2();
                chkNonStockItem.Checked = entProductVRL.IsNonStock == 1 ? true : false;
                chkWeighingScale.Checked = entProductVRL.IsWeighingScaleProduct == 1 ? true : false;
                cmbPurUnit.SelectedValue = entProductVRL.FK_DefaultPurchaseUnit.ToString2().ToInt32();
                cmbSaleUnit.SelectedValue = entProductVRL.FK_DefaultSalesUnit.ToString2().ToInt32();
                #endregion

                #region FillValurFromProductSlabs
                entSlabPurchaseVAT = db.ProductSlabs.Where(x => x.id == _productid  && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID==(int)ENMVMTSlabType.VAT).Single();
                cmbPurVAT.SelectedValue = entSlabPurchaseVAT.FK_SlabID.ToString2().ToInt32();
                entSlabPurchaseGST = db.ProductSlabs.Where(x => x.id == _productid && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST).Single();
                cmbPurGST.SelectedValue = entSlabPurchaseGST.FK_SlabID.ToString2().ToInt32();
                entSlabSalesVAT = db.ProductSlabs.Where(x => x.id == _productid && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT).Single();
                cmbSaleVAT.SelectedValue = entSlabSalesVAT.FK_SlabID.ToString2().ToInt32();
                entSlabSalesGST = db.ProductSlabs.Where(x => x.id == _productid && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales && x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST).Single();
                cmbSaleGST.SelectedValue = entSlabSalesGST.FK_SlabID.ToString2().ToInt32();
                #endregion
            }
        }

        public Boolean  NewProductValidation()
        {
            errorProvider1.Clear();
            if (txtCode.Text == "") { errorProvider1.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered.GetMsg()); return false; }
            if (txtProductName.Text == "") { errorProvider1.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered.GetMsg()); return false; }
            if (cmbProductGroup.Text == "") { errorProvider1.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected.GetMsg()); return false; }
            if (txtUnit1.Text.Trim() != string.Empty && txtcfunit1.Text.ToDouble() <=0) { errorProvider1.SetError(txtcfunit1, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit2.Text.Trim() != string.Empty && txtcfUnit2.Text.ToDouble() <=0) { errorProvider1.SetError(txtcfUnit2, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit3.Text.Trim() != string.Empty && txtcfunit3.Text.ToDouble() <=0) { errorProvider1.SetError(txtcfunit3, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit4.Text.Trim() != string.Empty && txtcfUnit4.Text.ToDouble() <=0) { errorProvider1.SetError(txtcfUnit4, MessageKeys.MsgCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit1.Text.Trim() != string.Empty && txtrevcf1.Text.ToDouble() <=0) { errorProvider1.SetError(txtrevcf1, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit2.Text.Trim() != string.Empty && txtrevcf2.Text.ToDouble() <=0) { errorProvider1.SetError(txtrevcf2, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit3.Text.Trim() != string.Empty && txtrevcf3.Text.ToDouble() <=0) { errorProvider1.SetError(txtrevcf3, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            if (txtUnit4.Text.Trim() != string.Empty && txtrevcf4.Text.ToDouble() <=0) { errorProvider1.SetError(txtrevcf4, MessageKeys.MsgRevCFValueShouldNotBeEqualToOrLessThanZero.GetMsg()); return false; }
            return true;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (NewProductValidation() == false)
                return;
            NewProductValidation();

            #region ProductTableSection
            if (NewRecord)
            {
                entProduct = new Product();
            }
            entProduct.ContextID = _contextID;
            entProduct.LoginUserID = GlobalFunctions.LoginUserID;
            entProduct.LocationID = GlobalFunctions.LoginLocationID;
            entProduct.Code = txtCode.Text;
            entProduct.Name = txtProductName.Text;
            entProduct.Description = txtDescription.Text;
            if (cmbProductGroup.SelectedValue != null)
            {
                entProduct.FK_ProductGroupID = cmbProductGroup.SelectedValue.ToString2().ToInt32();
            }
            if (NewRecord)
            {
                db.Products.AddObject(entProduct);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProduct, EntityState.Modified);
            }
            #endregion

            #region ProductUnitTableSection
            //**Base Unit Section**//
            if (txtBaseUnit.Text != null)
            {
                if (NewRecord)
                {
                    entProductBaseUnit = new ProductUnit();
                }
                entProductBaseUnit.ContextID = _contextID;
                entProductBaseUnit.LocationID = GlobalFunctions.LoginLocationID;
                entProductBaseUnit.LoginUserID = GlobalFunctions.LoginUserID;
                entProductBaseUnit.Name = txtBaseUnit.Text;
                entProductBaseUnit.isBaseUnit = 1;
                entProductBaseUnit.CF = 1;
                entProductBaseUnit.RevCF = 1;
                entProductBaseUnit.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductUnits.AddObject(entProductBaseUnit);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entProductBaseUnit, EntityState.Modified);
                }
            }

            //**AdditionalUnit1**//
            if (txtUnit1.Text != null)
            {
                if (NewRecord)
                {
                    entAdditionalUnit1 = new ProductUnit();
                }
                entAdditionalUnit1.ContextID = _contextID;
                entAdditionalUnit1.LocationID = GlobalFunctions.LoginLocationID;
                entAdditionalUnit1.LoginUserID = GlobalFunctions.LoginUserID;
                entAdditionalUnit1.Name = txtUnit1.Text;
                entAdditionalUnit1.CF = txtcfunit1.Text.ToDecimal();
                entAdditionalUnit1.RevCF = txtrevcf1.Text.ToDecimal();
                entAdditionalUnit1.FK_ProductID = entProduct.id; ;
                if (NewRecord)
                {
                    db.ProductUnits.AddObject(entAdditionalUnit1);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entAdditionalUnit1, EntityState.Modified);
                }
            }

            //**AdditionalUnit2**//
            if (txtUnit2.Text != null)
            {
                if (NewRecord)
                {
                    entAdditionalUnit2 = new ProductUnit();
                }
                entAdditionalUnit2.ContextID = _contextID;
                entAdditionalUnit2.LocationID = GlobalFunctions.LoginLocationID;
                entAdditionalUnit2.LoginUserID = GlobalFunctions.LoginUserID;
                entAdditionalUnit2.Name = txtUnit2.Text;
                entAdditionalUnit2.CF = txtcfUnit2.Text.ToDecimal();
                entAdditionalUnit2.RevCF = txtrevcf2.Text.ToDecimal();
                entAdditionalUnit2.FK_ProductID = entProduct.id; ;
                if (NewRecord)
                {
                    db.ProductUnits.AddObject(entAdditionalUnit2);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entAdditionalUnit2, EntityState.Modified);
                }
            }

            //**AdditionalUnit3**//
            if (txtUnit3.Text != null)
            {
                if (NewRecord)
                {
                    entAdditionalUnit3 = new ProductUnit();
                }
                entAdditionalUnit3.ContextID = _contextID;
                entAdditionalUnit3.LocationID = GlobalFunctions.LoginLocationID;
                entAdditionalUnit3.LoginUserID = GlobalFunctions.LoginUserID;
                entAdditionalUnit3.Name = txtUnit3.Text;
                entAdditionalUnit3.CF = txtcfunit3.Text.ToDecimal();
                entAdditionalUnit3.RevCF = txtrevcf3.Text.ToDecimal();
                entAdditionalUnit3.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductUnits.AddObject(entAdditionalUnit3);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entAdditionalUnit3, EntityState.Modified);
                }
            }

            //**AdditionalUnit4**//
            if (txtUnit4.Text != null)
            {
                if (NewRecord)
                {
                    entAdditionalUnit4 = new ProductUnit();
                }
                entAdditionalUnit4.ContextID = _contextID;
                entAdditionalUnit4.LocationID = GlobalFunctions.LoginLocationID;
                entAdditionalUnit4.LoginUserID = GlobalFunctions.LoginUserID;
                entAdditionalUnit4.Name = txtUnit4.Text;
                entAdditionalUnit4.CF = txtcfUnit4.Text.ToDecimal();
                entAdditionalUnit4.RevCF = txtrevcf4.Text.ToDecimal();
                entAdditionalUnit4.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductUnits.AddObject(entAdditionalUnit4);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entAdditionalUnit4, EntityState.Modified);
                }
            }
            #endregion

            #region ProductRatesTableSection
            //**BasicRate Section**//
            if (NewRecord)
            {
                entProductRate = new ProductRates();
            }
            entProductRate.ContextID = _contextID;
            entProductRate.LocationID = GlobalFunctions.LoginLocationID;
            entProductRate.LoginUserID = GlobalFunctions.LoginUserID;
            entProductRate.PurchaseRate = txtPurchaseRate.Text.ToDecimal();
            entProductRate.SalesRate = txtSalesRate.Text.ToDecimal();
            entProductRate.isDefault = true; 
            entProductRate.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductRates.AddObject(entProductRate);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductRate, EntityState.Modified);
            }

            //**UnitRate1 Section**//
            if (NewRecord)
            {
                entProductRate1 = new ProductRates();
            }
            entProductRate1.ContextID = _contextID;
            entProductRate1.LocationID = GlobalFunctions.LoginLocationID;
            entProductRate1.LoginUserID = GlobalFunctions.LoginUserID;
            entProductRate1.PurchaseRate = txtPRate1.Text.ToDecimal();
            entProductRate1.SalesRate = txtSRate1.Text.ToDecimal();
            entProductRate1.isDefault = true;
            entProductRate1.FK_UnitID = entAdditionalUnit1.id;
            entProductRate1.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductRates.AddObject(entProductRate1);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductRate1, EntityState.Modified);
            }

            //**UnitRate2 Section**//
            if (NewRecord)
            {
                entProductRate2 = new ProductRates();
            }
            entProductRate2.ContextID = _contextID;
            entProductRate2.LocationID = GlobalFunctions.LoginLocationID;
            entProductRate2.LoginUserID = GlobalFunctions.LoginUserID;
            entProductRate2.PurchaseRate = txtPRate2.Text.ToDecimal();
            entProductRate2.SalesRate = txtSRate2.Text.ToDecimal();
            entProductRate2.isDefault = true;
            entProductRate2.FK_UnitID = entAdditionalUnit2.id;
            entProductRate2.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductRates.AddObject(entProductRate2);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductRate2, EntityState.Modified);
            }

            //**UnitRate3 Section**//
            if (NewRecord)
            {
                entProductRate3 = new ProductRates();
            }
            entProductRate3.ContextID = _contextID;
            entProductRate3.LocationID = GlobalFunctions.LoginLocationID;
            entProductRate3.LoginUserID = GlobalFunctions.LoginUserID;
            entProductRate3.PurchaseRate = txtPRate3.Text.ToDecimal();
            entProductRate3.SalesRate = txtSRate3.Text.ToDecimal();
            entProductRate3.isDefault = true;
            entProductRate3.FK_UnitID = entAdditionalUnit3.id;
            entProductRate3.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductRates.AddObject(entProductRate3);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductRate3, EntityState.Modified);
            }

            //**UnitRate4 Section**//
            if (NewRecord)
            {
                entProductRate4 = new ProductRates();
            }
            entProductRate4.ContextID = _contextID;
            entProductRate4.LocationID = GlobalFunctions.LoginLocationID;
            entProductRate4.LoginUserID = GlobalFunctions.LoginUserID;
            entProductRate4.PurchaseRate = txtPRate4.Text.ToDecimal();
            entProductRate4.SalesRate = txtSRate4.Text.ToDecimal();
            entProductRate4.isDefault = true;
            entProductRate4.FK_UnitID = entAdditionalUnit4.id;
            entProductRate4.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductRates.AddObject(entProductRate4);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductRate4, EntityState.Modified);
            }
            #endregion

            #region ProductVRLTableSection
            if (NewRecord)
            {
                entProductVRL = new ProductVRL();
            }
            entProductVRL.ContextID = _contextID;
            entProductVRL.LocationID = GlobalFunctions.LoginLocationID;
            entProductVRL.LoginUserID = GlobalFunctions.LoginUserID;
            entProductVRL.IsNonStock = chkNonStockItem.Checked ? 1 : 0;
            entProductVRL.IsWeighingScaleProduct = chkWeighingScale.Checked ? 1 : 0;
            entProductVRL.MinLimit = txtMinLimit.Text.ToDecimal();
            entProductVRL.MaxLimit = txtMaximumLimit.Text.ToDecimal();
            entProductVRL.ReorderLimit = txtReOrderLimit.Text.ToDecimal();

            //**Select and Save Default PurchaseUnitid**//
			if(cmbPurUnit.SelectedValue.ToString2() == txtBaseUnit.Text)
            {
                entProductVRL.FK_DefaultPurchaseUnit = entProductBaseUnit.id;
            }
			else if(cmbPurUnit.SelectedValue.ToString2() == txtUnit1.Text)
            {
                entProductVRL.FK_DefaultPurchaseUnit = entAdditionalUnit1.id;
            }
			else if(cmbPurUnit.SelectedValue.ToString2() == txtUnit2.Text)
            {
                entProductVRL.FK_DefaultPurchaseUnit = entAdditionalUnit2.id;
            }
			else if(cmbPurUnit.SelectedValue.ToString2() == txtUnit3.Text)
            {
                entProductVRL.FK_DefaultPurchaseUnit = entAdditionalUnit3.id;
            }
			else if(cmbPurUnit.SelectedValue.ToString2() == txtUnit4.Text)
            {
                entProductVRL.FK_DefaultPurchaseUnit = entAdditionalUnit4.id;
            }

            //**Select and Save Default Salesunitid**//
			if(cmbSaleUnit.SelectedValue.ToString2() == txtBaseUnit.Text)
            {
                entProductVRL.FK_DefaultSalesUnit = entProductBaseUnit.id;
            }
			else if(cmbSaleUnit.SelectedValue.ToString2() == txtUnit1.Text)
            {
                entProductVRL.FK_DefaultSalesUnit = entAdditionalUnit1.id;
            }
			else if(cmbSaleUnit.SelectedValue.ToString2() == txtUnit2.Text)
            {
                entProductVRL.FK_DefaultSalesUnit = entAdditionalUnit2.id;
            }
			else if(cmbSaleUnit.SelectedValue.ToString2() == txtUnit3.Text)
            {
                entProductVRL.FK_DefaultSalesUnit = entAdditionalUnit3.id;
            }
            else if (cmbSaleUnit.SelectedValue.ToString2() == txtUnit4.Text)
            {
                entProductVRL.FK_DefaultSalesUnit = entAdditionalUnit4.id;
            }
            entProductVRL.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductVRLs.AddObject(entProductVRL);
            }
            else if (!NewRecord)
            {
                db.ObjectStateManager.ChangeObjectState(entProductVRL, EntityState.Modified);
            }
            #endregion

            #region ProductSlabTableSection
            //**Slabs Purchase VAT Section**//
            if (cmbPurVAT.SelectedValue != null)
            {
                if (NewRecord)
                {
                    entSlabPurchaseVAT = new ProductSlab();
                }
                entSlabPurchaseVAT.ContextID = _contextID;
                entSlabPurchaseVAT.LocationID = GlobalFunctions.LoginLocationID;
                entSlabPurchaseVAT.LoginUserID = GlobalFunctions.LoginUserID;
                entSlabPurchaseVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                entSlabPurchaseVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                entSlabPurchaseVAT.FK_SlabID = cmbPurVAT.SelectedValue.ToString2().ToInt32();
                entSlabPurchaseVAT.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductSlabs.AddObject(entSlabPurchaseVAT);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entSlabPurchaseVAT, EntityState.Modified);
                }
            }

            //**Slabs Purchase GST Section**//
            if (cmbPurGST.SelectedValue != null)
            {
                if (NewRecord)
                {
                    entSlabPurchaseGST = new ProductSlab();
                }
                entSlabPurchaseGST.ContextID = _contextID;
                entSlabPurchaseGST.LocationID = GlobalFunctions.LoginLocationID;
                entSlabPurchaseGST.LoginUserID = GlobalFunctions.LoginUserID;
                entSlabPurchaseGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                entSlabPurchaseGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                entSlabPurchaseGST.FK_SlabID = cmbPurGST.SelectedValue.ToString2().ToInt32();
                entSlabPurchaseGST.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductSlabs.AddObject(entSlabPurchaseGST);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entSlabPurchaseGST, EntityState.Modified);
                }
            }

            //**Slabs Sales VAT Section**//
            if (cmbSaleVAT.SelectedValue != null)
            {
                if (NewRecord)
                {
                    entSlabSalesVAT = new ProductSlab();
                }
                entSlabSalesVAT.ContextID = _contextID;
                entSlabSalesVAT.LocationID = GlobalFunctions.LoginLocationID;
                entSlabSalesVAT.LoginUserID = GlobalFunctions.LoginUserID;
                entSlabSalesVAT.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                entSlabSalesVAT.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                entSlabSalesVAT.FK_SlabID = cmbSaleVAT.SelectedValue.ToString2().ToInt32();
                entSlabSalesVAT.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductSlabs.AddObject(entSlabSalesVAT);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entSlabSalesVAT, EntityState.Modified);
                }
            }

            //**Slabs Sales GST Section**//
            if (cmbSaleGST.SelectedValue != null)
            {
                if (NewRecord)
                {
                    entSlabSalesGST = new ProductSlab();
                }
                entSlabSalesGST.ContextID = _contextID;
                entSlabSalesGST.LocationID = GlobalFunctions.LoginLocationID;
                entSlabSalesGST.LoginUserID = GlobalFunctions.LoginUserID;
                entSlabSalesGST.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                entSlabSalesGST.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                entSlabSalesGST.FK_SlabID = cmbSaleGST.SelectedValue.ToString2().ToInt32();
                entSlabSalesGST.FK_ProductID = entProduct.id;
                if (NewRecord)
                {
                    db.ProductSlabs.AddObject(entSlabSalesGST);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entSlabSalesGST, EntityState.Modified);
                }
            }
            #endregion

            db.SaveChanges();
            atMessageBox.Show(MessageKeys.MsgSavedSucessfully.GetMsg());
            FormClear();
        }

        #region ProfitCalCulation
        private void CalcProfitAmountFromPerc()
        {
            txtProfitAmount.Value = txtPurchaseRate.Value * txtProfitPerc.Value / 100;
            txtSalesRate.Value = txtPurchaseRate.Value + txtProfitAmount.Value;
        }
        private void CalcProfitPercFromAmount()
        {
            if (txtPurchaseRate.Value > 0)
            {
                txtProfitPerc.Value = txtProfitAmount.Value / txtPurchaseRate.Value * 100;
            }
            else
            {
                txtProfitPerc.Value = 0;
            }
            txtSalesRate.Value = txtPurchaseRate.Value + txtProfitAmount.Value;
        }
        private void CalcProfitAmountfromSaleRate()
        {
            if (txtPurchaseRate.Value != 0)
            {
                txtProfitAmount.Value = (txtSalesRate.Value - txtPurchaseRate.Value);
                txtProfitPerc.Value = ((txtProfitAmount.Value * 100) / txtPurchaseRate.Value);
            }
            else
            {
                txtProfitAmount.Value = 0;
                txtProfitPerc.Value = 0;
            }
        }
        private void txtProfitPerc_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtProfitPerc.isValueChanged)
            {
                CalcProfitAmountFromPerc();
            }
        }
        private void txtProfitAmount_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtProfitAmount.isValueChanged)
            {
                CalcProfitPercFromAmount();
            }
        }
        private void txtSaleRate_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtSalesRate.isValueChanged)
            {
                CalcProfitAmountfromSaleRate();
            }
        }
        #endregion

        #region FormClearEvent
        public void FormClear()
        {
            errorProvider1.Clear();
            foreach (Control c in grpProductdetails.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
            foreach (Control c in grpProductRate.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
            foreach (Control c in grpStockLevel.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
            foreach (Control c in grpAdditionalUnit.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
            foreach (Control c in grpDefaultUnit.Controls)
            {
                if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
            }
            foreach (Control c in grpPurchaseSlab.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
            foreach (Control c in grpSlabSales.Controls)
            {
                if (c is TextBoxExt)
                {
                    c.Text = "";
                }
                else if (c is ComboBox)
                {
                    ComboBox cmb = (ComboBox)c;
                    cmb.SelectedIndex = -1;
                }
                else if (c is atCheckBox)
                {
                    atCheckBox chk = (atCheckBox)c;
                    chk.Checked = false;
                }
            }
        }
        #endregion

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion

        #region ControlEvents
        public void FillDefaultPurchaseUnit()
        {
            cmbPurUnit.Items.Clear();
            cmbPurUnit.Items.Add(txtBaseUnit.Text);
            cmbPurUnit.Items.Add(txtUnit1.Text);
            cmbPurUnit.Items.Add(txtUnit2.Text);
            cmbPurUnit.Items.Add(txtUnit3.Text);
            cmbPurUnit.Items.Add(txtUnit4.Text);
        }
        public void FillDefaultSalesUnit()
        {
            cmbSaleUnit.Items.Clear();
            cmbSaleUnit.Items.Add(txtBaseUnit.Text);
            cmbSaleUnit.Items.Add(txtUnit1.Text);
            cmbSaleUnit.Items.Add(txtUnit2.Text);
            cmbSaleUnit.Items.Add(txtUnit3.Text);
            cmbSaleUnit.Items.Add(txtUnit4.Text);
        }
        private void txtBaseUnit_Leave(object sender, EventArgs e)
        {
            FillDefaultPurchaseUnit();
            FillDefaultSalesUnit();
        }
        private void txtUnit1_Leave(object sender, EventArgs e)
        {
            FillDefaultPurchaseUnit();
            FillDefaultSalesUnit();
        }
        private void txtUnit2_Leave(object sender, EventArgs e)
        {
            FillDefaultPurchaseUnit();
            FillDefaultSalesUnit();
        }
        private void txtUnit3_Leave(object sender, EventArgs e)
        {
            FillDefaultPurchaseUnit();
            FillDefaultSalesUnit();
        }
        private void txtUnit4_Leave(object sender, EventArgs e)
        {
            FillDefaultPurchaseUnit();
            FillDefaultSalesUnit();
        }
        #endregion

        #region FormSizeChanged
        ////**SizeDeclaration**//
        public void DefaultFormHeight()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlAdditionalUnitButtons.Height + pnlSlabs.Height + pnlOkCancel.Height;
        }
        public void StockLevelEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlStockLevel.Height + pnlAdditionalUnitButtons.Height + pnlSlabsButton.Height + pnlOkCancel.Height + 50;
        }
        public void AdditionalUnitEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlAdditionalUnitButtons.Height + pnlAdditionalUnit.Height + pnlSlabsButton.Height + pnlOkCancel.Height + 50;
        }
        public void SlabsEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlAdditionalUnitButtons.Height + pnlSlabsButton.Height + pnlSlabs.Height + pnlOkCancel.Height + 50;
        }
        public void StockLevelandAdditionalUnitEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlStockLevel.Height + pnlAdditionalUnitButtons.Height + pnlAdditionalUnit.Height + pnlSlabsButton.Height + pnlOkCancel.Height + 50;
        }
        public void StockLevelandSlabsEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlStockLevel.Height + pnlAdditionalUnitButtons.Height + pnlSlabsButton.Height + pnlSlabs.Height + pnlOkCancel.Height + 50;
        }
        public void AdditionalUnitandSlabsEnabled()
        {
            this.Height = pnlHeading.Height + pnlMain.Height + pnlStockLevelButton.Height + pnlAdditionalUnitButtons.Height + pnlAdditionalUnit.Height + pnlSlabsButton.Height + pnlSlabs.Height + pnlOkCancel.Height + 50;
        }
        public void StocklevelandAdditionalUnitandSlabsEnabled()
        {
            this.Height = 550;
            this.Width = pnlHeading.Width + 40;
            flpProduct.AutoScroll = true;
        }

        //**ButtonEvents**//
        private void btnStocklevelAdd_Click_1(object sender, EventArgs e)
        {
            pnlStockLevel.Visible = true;
            btnStocklevelCancel.Visible = true;
            btnStocklevelAdd.Visible = false;
            txtMinLimit.Focus();
            if (pnlStockLevel.Visible == true)
            {
                StockLevelEnabled();
            }
            if (pnlAdditionalUnit.Visible == true)
            {
                StockLevelandAdditionalUnitEnabled();
            }
            if (pnlSlabs.Visible == true)
            {
                StockLevelandSlabsEnabled();
            }
            if (pnlAdditionalUnit.Visible == true & pnlSlabs.Visible == true)
            {
                StocklevelandAdditionalUnitandSlabsEnabled();
            }
        }
        private void btnStocklevelCancel_Click_1(object sender, EventArgs e)
        {
            pnlStockLevel.Visible = false;
            btnStocklevelCancel.Visible = false;
            btnStocklevelAdd.Visible = true;
            if (pnlStockLevel.Visible == false)
            {
                DefaultFormHeight();
            }
            if (pnlAdditionalUnit.Visible == true)
            {
                AdditionalUnitEnabled();
            }
            if (pnlSlabs.Visible == true)
            {
                SlabsEnabled();
            }
            if (pnlAdditionalUnit.Visible == true & pnlSlabs.Visible == true)
            {
                AdditionalUnitandSlabsEnabled();
            }
        }
        private void btnUnitAdd_Click(object sender, EventArgs e)
        {
            pnlAdditionalUnit.Visible = true;
            btnUnitAdd.Visible = false;
            btnUnitCancel.Visible = true;
            txtUnit1.Focus();
            if (pnlAdditionalUnit.Visible == true)
            {
                AdditionalUnitEnabled();
            }
            if (pnlStockLevel.Visible == true)
            {
                StockLevelandAdditionalUnitEnabled();
            }
            if (pnlSlabs.Visible == true)
            {
                AdditionalUnitandSlabsEnabled();
            }
            if (pnlStockLevel.Visible == true & pnlSlabs.Visible == true)
            {
                StocklevelandAdditionalUnitandSlabsEnabled();
            }
        }
        private void btnUnitCancel_Click(object sender, EventArgs e)
        {
            pnlAdditionalUnit.Visible = false;
            btnUnitAdd.Visible = true;
            btnUnitCancel.Visible = false;
            if (pnlAdditionalUnit.Visible == false)
            {
                DefaultFormHeight();
            }
            if (pnlStockLevel.Visible == true & pnlSlabs.Visible == true)
            {
                StockLevelandSlabsEnabled();
            }
            if (pnlStockLevel.Visible == true)
            {
                StockLevelEnabled();
            }
            if (pnlSlabs.Visible == true)
            {
                SlabsEnabled();
            }
        }
        private void btnSlabsAdd_Click(object sender, EventArgs e)
        {
            pnlSlabs.Visible = true;
            btnSlabsAdd.Visible = false;
            btnSlabsCancel.Visible = true;
            if (pnlSlabs.Visible == true)
            {
                SlabsEnabled();
            }
            if (pnlStockLevel.Visible == true & pnlAdditionalUnit.Visible == true)
            {
                StocklevelandAdditionalUnitandSlabsEnabled();
            }
            if (pnlStockLevel.Visible == true)
            {
                StockLevelandSlabsEnabled();
            }
            if (pnlAdditionalUnit.Visible == true)
            {
                AdditionalUnitandSlabsEnabled();
            }
        }
        private void btnSlabsCancel_Click(object sender, EventArgs e)
        {
            pnlSlabs.Visible = false;
            btnSlabsAdd.Visible = true;
            btnSlabsCancel.Visible = false;
            if (pnlSlabs.Visible == false)
            {
                DefaultFormHeight();
            }
            if (pnlStockLevel.Visible == true)
            {
                StockLevelEnabled();
            }
            if (pnlAdditionalUnit.Visible == true)
            {
                AdditionalUnitEnabled();
            }
            if (pnlStockLevel.Visible == true & pnlAdditionalUnit.Visible == true)
            {
                StockLevelandAdditionalUnitEnabled();
            }
        }
        #endregion

        private void txtUnit4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUnit3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUnit2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUnit1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrevcf1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrevcf2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrevcf3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrevcf4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcfUnit4_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcfunit3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcfUnit2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtcfunit1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPRate1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSRate1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPRate2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSRate2_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPRate3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSRate3_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPRate4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}