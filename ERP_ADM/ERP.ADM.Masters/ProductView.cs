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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.Common.SubForms;
namespace atACC.ADM.Masters
{
    /// <summary>
    ///  Product Master
    ///  Master Form Form For Creating Products,Units,Batches,Slabs and Product Rates
    ///  Created By :Lenin
    ///  Pending Works:
    ///  1.Validation for Saving Grid Data,2.Enter Key Navigation for Data Grid User Control
    ///  3.Format Search Entity 4.Add Additional Product Master Fields
    ///  5.Add Product Master TreeView
    ///  6.Enable Batch,Unit,Multirate etc Based on Global Settings 
    /// </summary>
    public partial class ProductView : SearchFormBase2
    {

        #region Private Variable
        Product entProduct;
        ProductVRL entProductVRL;
        List<ProductRates> entproductRatesOld;
        List<ProductBatch> entProductBatchesOld;
        List<ProductUnit> entProductUnitsOld;
        List<ProductSlab> entProductSlabsOld;
        List<ProductRates> entproductRates;
        List<ProductBatch> entProductBatches;
        List<MultiRate> entMultiRates;
        List<ProductUnit> entProductUnits;
        List<ProductSlab> entProductSlabs;
        List<ProductGroup> entProductGroups;
        List<MasterValue> entTransactionType;
        List<MasterValue> entSlabTypes;
        List<Slab> entSlabs;
        List<Product> entProducts;
        atACCContextEntities db;
        CommonLibClasses objLib;
        #endregion
        #region Constructor
        ToolTip tooltip;
        public ProductView()
        {
            InitializeComponent();
            iContextID = 53;
        }
        #endregion
        #region private Methods
        /// <summary>
        /// For Populating All Entities
        /// </summary>
        public virtual void InitialiseEntSets()
        {
           
            
            entProductBatches = db.ProductBatches.Where("1=2").ToList();
            entProductUnits = db.ProductUnits.Where("1=2").ToList();
            entProductSlabs = db.ProductSlabs.Where("1=2").ToList();
            entproductRates = db.ProductRates.Where("1=2").ToList();
            entProductBatchesOld = new List<ProductBatch>(entProductBatches);
            entproductRatesOld = new List<ProductRates>(entproductRates);
            entProductSlabsOld = new List<ProductSlab>(entProductSlabs);
            entProductUnitsOld = new List<ProductUnit>(entProductUnits);
            entMultiRates = db.MultiRates.ToList();
            entProductGroups = db.ProductGroups.ToList();
            entTransactionType = db.MasterValues.Where(x => x.FK_MasterTypeID == 13).ToList();
            entSlabTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == 8).ToList();
            entSlabs = db.Slabs.ToList();
            entProducts = db.Products.ToList();
        }
        private void initGridColumns()
        {
            col_UserType1.HeaderText = Common.GlobalFunctions.UserType1Caption;
            col_UserType2.HeaderText = Common.GlobalFunctions.UserType2Caption;
            col_UserType3.HeaderText = Common.GlobalFunctions.UserType3Caption;
            col_UserType4.HeaderText = Common.GlobalFunctions.UserType4Caption;
            col_UserType1.Visible = GlobalFunctions.GetANISettings("UserType1");
            col_UserType2.Visible = GlobalFunctions.GetANISettings("UserType2");
            col_UserType3.Visible = GlobalFunctions.GetANISettings("UserType3");
            col_UserType4.Visible = GlobalFunctions.GetANISettings("UserType4");
            
        }
        private void fnBindGrids()
        {
            dgUnits.AutoGenerateColumns = false;
            dgBatches.AutoGenerateColumns = false;
            dgProductRates.AutoGenerateColumns = false;
            dgProductSlab.AutoGenerateColumns = false;

            bindUnits.DataSource = entProductUnits;
            dgUnits.DataSource = bindUnits;
            bindBatches.DataSource = entProductBatches;
            dgBatches.DataSource = bindBatches;
            bindSlabs.DataSource = entProductSlabs;
            dgProductSlab.DataSource = bindSlabs;
            bindRates.DataSource = entproductRates;
            dgProductRates.DataSource = bindRates;
            
        }
        private void fnPopulateGridCombos()
        {
            col_MVTransactionType.DataSource = entTransactionType;
            col_MVTransactionType.DisplayMember = "Name";
            col_MVTransactionType.ValueMember = "id";

            col_SlabType.DataSource = entSlabTypes;
            col_SlabType.DisplayMember = "Name";
            col_SlabType.ValueMember = "id";

            col_Slab.DataSource = entSlabs;
            col_Slab.DisplayMember = "Name";
            col_Slab.ValueMember = "id";

            col_PratesBatchID.DataSource = entProductBatches;
            col_PratesBatchID.DisplayMember = "BatchName";
            col_PratesBatchID.ValueMember = "id";

            col_PrateUnit.DataSource = entProductUnits;
            col_PrateUnit.DisplayMember = "Name";
            col_PrateUnit.ValueMember = "id";

            col_prateMultiRate.DataSource = entMultiRates;
            col_prateMultiRate.DisplayMember = "RateName";
            col_prateMultiRate.ValueMember = "id";

            var entUserType1 = (db.ProductRates).Select(x => new { Name = x.UserType1 }).ToList();
            col_UserType1.DataSource = entUserType1.ToList(); col_UserType1.DisplayMember = "Name"; col_UserType1.ValueMember = "Name";
            var entUserType2 = (db.ProductRates).Select(x => new { Name = x.UserType2 }).ToList();
            col_UserType2.DataSource = entUserType2.ToList(); col_UserType2.DisplayMember = "Name"; col_UserType2.ValueMember = "Name";
            var entUserType3 = (db.ProductRates).Select(x => new { Name = x.UserType3 }).ToList();
            col_UserType3.DataSource = entUserType3.ToList(); col_UserType3.DisplayMember = "Name"; col_UserType3.ValueMember = "Name";
            var entUserType4 = (db.ProductRates).Select(x => new { Name = x.UserType4 }).ToList();
            col_UserType4.DataSource = entUserType4.ToList(); col_UserType4.DisplayMember = "Name"; col_UserType4.ValueMember = "Name";

           
            

        }
        #endregion
        #region Control Events
        private void bindUnits_AddingNew(object sender, AddingNewEventArgs e)
        {

        }
        private void txtMaximumLimit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SelectButtonUnitandBatches();
                dgUnits.Focus();
            }
        }
        #endregion
        #region FrameWork Events
        private void ProductView_atInitialise()
        {
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            entProduct = new Product();
            entProductVRL = new ProductVRL();
            initGridColumns();
            InitialiseEntSets();
            objLib.fnFillCombo(ref cbProductGroup, entProductGroups, "Name", "id");
            fnPopulateGridCombos();
            fnBindGrids();
            txtCode.Focus();
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtCode,MessageKeys.MsgEnterCode);
            tooltip.SetToolTip(txtProductName, MessageKeys.MsgEnterProductName);
            tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterProductDescription);
            tooltip.SetToolTip(cbProductGroup, MessageKeys.MsgChooseProductGroup);
            tooltip.SetToolTip(txtMinLimit, MessageKeys.MsgEnterMinimumLimit);
            tooltip.SetToolTip(txtMaximumLimit,MessageKeys.MsgEnterMaximumLimit);
            tooltip.SetToolTip(txtReOrderLimit, MessageKeys.MsgEnterReorderLimit.GetMsg());
            col_CF.ToolTipText = MessageKeys.MsgEnterCfValueCorrespondingToBaseUnit;
            col_BarCode.ToolTipText = MessageKeys.MsgScanOrEnterBarcodeNumber;
            col_BatchName.ToolTipText = MessageKeys.MsgEnterBatchName;
            col_Description.ToolTipText = MessageKeys.MsgEnterDescription;
            col_ExpiryDate.ToolTipText = MessageKeys.MsgChooseExpiryDate;
            col_isBaseUnit.ToolTipText = MessageKeys.MsgEnableToSetAsBaseUnit;
            col_ManufDate.ToolTipText = "";
            col_MinimumSalesRate.ToolTipText = MessageKeys.MsgEnterMinimumSalesRate;
            col_MRPRate.ToolTipText = MessageKeys.MsgEnterMaximumRetailPrice;
            col_MVTransactionType.ToolTipText = MessageKeys.MsgChooseTransactionType;
            col_prateMultiRate.ToolTipText = MessageKeys.MsgChooseMultiRate;
            col_PratesBatchID.ToolTipText = MessageKeys.MsgChooseBatch;
            col_PrateUnit.ToolTipText = MessageKeys.MsgChooseUnit;
            col_PurchaseRate.ToolTipText = MessageKeys.MsgEnterPurchaseRate;
            col_QrCode.ToolTipText = MessageKeys.MsgScanOrEnterQRCode;
            col_RevCF.ToolTipText = MessageKeys.MsgEnterPackingValueCorrespondingToBaseUnit;
            col_SalesRate.ToolTipText = MessageKeys.MsgEnterSalesRate;
            col_Slab.ToolTipText = MessageKeys.MsgChooseSlab;
            col_SlabType.ToolTipText = MessageKeys.MsgEnterUnitShortName;
            col_UserType1.ToolTipText = MessageKeys.MsgChooseUserField1;
            col_UserType2.ToolTipText = MessageKeys.MsgChooseUserField2;
            col_UserType3.ToolTipText = MessageKeys.MsgChooseUserField3;
            col_UserType4.ToolTipText = MessageKeys.MsgChooseUserField4;
            PrintButton.Visible = false;
            ShareButton.Visible = false;
        }
        private bool ProductView_atValidate(object source)
        {


            if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); return false; }
            if (txtProductName.Text.Trim() == "") { errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false; }
            if (cbProductGroup.Text.Trim() == "") { errProvider.SetError(cbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false; }

            return true;
        }
        private bool ProductView_atSaveClick(object source, SaveClickEventArgs e)
        {
            #region Initialize Primary Entity
            if (NewRecord)
            {
                entProduct = new Product();
                entProductVRL = new ProductVRL();
            }
            #endregion
            #region Saving Product Entity
            entProduct.ContextID = 53;
            entProduct.LocationID = GlobalFunctions.LoginLocationID;
            entProduct.LoginUserID = GlobalFunctions.LoginUserID;
            entProduct.Code = txtCode.Text;
            entProduct.Name = txtProductName.Text;
            entProduct.FK_ProductGroupID = cbProductGroup.SelectedValue.ToString().ToInt32();
           
            if (NewRecord)
            {
                db.Products.AddObject(entProduct);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entProduct, EntityState.Modified);
            }
            #endregion
            #region Saving ProductVRL
            entProductVRL.ContextID = 53;
            entProductVRL.LocationID = GlobalFunctions.LoginLocationID;
            entProductVRL.LoginUserID = GlobalFunctions.LoginUserID;
            entProductVRL.MinLimit = txtMinLimit.Text.ToDecimal();
            entProductVRL.MaxLimit = txtMaximumLimit.Text.ToDecimal();
            entProductVRL.ReorderLimit = txtReOrderLimit.Text.ToDecimal();
            entProductVRL.FK_ProductID = entProduct.id;
            if (NewRecord)
            {
                db.ProductVRLs.AddObject(entProductVRL);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entProductVRL, EntityState.Modified);
            }
            #endregion
            #region Removing Deleted Grid Items
            if (!NewRecord)
            {
                var subselectRates = (from b in entproductRates select b.id).ToList();
                var resultRates = from c in entproductRatesOld where !subselectRates.Contains(c.id) select c;
                List<ProductRates> entDeletedProductRates =resultRates.ToList();
                foreach (ProductRates productRateDel in entDeletedProductRates)
                {
                    db.ProductRates.DeleteObject(productRateDel);
                }

                List<ProductUnit> entDeletedUnits =entProductUnitsOld.Where(c => !entProductUnits.Select(b => b.id).Contains(c.id)).ToList();
                foreach (ProductUnit productUnitDel in entDeletedUnits)
                {
                    db.ProductUnits.DeleteObject(productUnitDel);
                }
                List<ProductBatch> entDeletedProductBatches = entProductBatchesOld.Where(c => !entProductBatches.Select(b => b.id).Contains(c.id)).ToList();
                foreach (ProductBatch productBatchDel in entDeletedProductBatches)
                {
                    db.ProductBatches.DeleteObject(productBatchDel);
                }
                List<ProductSlab> entDeletedProductSlabs = entProductSlabsOld.Where(c => !entProductSlabs.Select(b => b.id).Contains(c.id)).ToList();
                foreach (ProductSlab productSlabDel in entDeletedProductSlabs)
                {
                    db.ProductSlabs.DeleteObject(productSlabDel);
                }
            }
            #endregion
            #region Adding or Updating Product Units
            foreach (ProductUnit productUnit in bindUnits.List)
            {
                productUnit.FK_ProductID = entProduct.id;
                productUnit.ContextID = 53;
                productUnit.LocationID = GlobalFunctions.LoginLocationID;
                productUnit.LoginUserID = GlobalFunctions.LoginUserID;
                
                if (db.ProductUnits.Where(x => x.id == productUnit.id).ToList().Count == 0)
                {
                    db.ProductUnits.AddObject(productUnit);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(productUnit, EntityState.Modified);
                }
            }
            #endregion
            #region Adding or Updating ProductBatch
            
            foreach (ProductBatch productBatch in bindBatches.List)
            {
                productBatch.FK_ProductID = entProduct.id;
                productBatch.ContextID = 53;
                productBatch.LocationID = GlobalFunctions.LoginLocationID;
                productBatch.LoginUserID = GlobalFunctions.LoginUserID;
                if (db.ProductBatches.Where(x => x.id == productBatch.id).ToList().Count == 0)
                {
                    db.ProductBatches.AddObject(productBatch);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(productBatch, EntityState.Modified);
                }
            }
            #endregion
            #region Adding or Updating ProductSlab
            foreach (ProductSlab productSlab in bindSlabs.List)
            {
                productSlab.FK_ProductID = entProduct.id;
                productSlab.ContextID = 53;
                productSlab.LocationID = GlobalFunctions.LoginLocationID;
                productSlab.LoginUserID = GlobalFunctions.LoginUserID;
                if (db.ProductSlabs.Where(x => x.id == productSlab.id).ToList().Count == 0)
                {
                    db.ProductSlabs.AddObject(productSlab);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(productSlab, EntityState.Modified);
                }
            }
            #endregion
            #region Adding Or Updating ProductRates
            foreach (ProductRates productRates in bindRates.List)
            {
                productRates.FK_ProductID = entProduct.id;
                productRates.ContextID = 53;
                productRates.LocationID = GlobalFunctions.LoginLocationID;
                productRates.LoginUserID = GlobalFunctions.LoginUserID;
                if (db.ProductRates.Where(x => x.id == productRates.id).ToList().Count == 0)
                {
                    db.ProductRates.AddObject(productRates);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(productRates, EntityState.Modified);
                }
            }
            #endregion
            db.SaveChanges();
            ProductView_atNewClick(source);
            return true;
        }
        private void ProductView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            var mProduct = entProducts.Select(x => new { id = x.id, Code = x.Code, Name = x.Name });
            e.SearchEntityList = mProduct;
            //e.SearchEntityList = entProducts;
        }
        private bool ProductView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            if (e.GetSelectedEntity() != null)
            {
                var mProduct = new { id = 0, Code = "", Name = "" };

                entProduct = entProducts.Where(x => x.id == e.GetSelectedEntity().Cast(mProduct).id).Single();
                //entProduct = (Product)e.GetSelectedEntity();
                if (entProduct != null)
                {
                    entProductVRL = db.ProductVRLs.Where(x => x.FK_ProductID == entProduct.id).Single();

                    txtCode.Text = entProduct.Code;
                    txtProductName.Text = entProduct.Name;
                    txtDescription.Text = entProduct.Description;
                    cbProductGroup.SelectedValue = entProduct.FK_ProductGroupID;
                    txtMinLimit.Text = entProductVRL.MinLimit.ToString();
                    txtReOrderLimit.Text = entProductVRL.ReorderLimit.ToString();
                    txtMaximumLimit.Text = entProductVRL.MaxLimit.ToString();
                    entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == entProduct.id).ToList();
                    entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == entProduct.id).ToList();
                    entProductSlabs = db.ProductSlabs.Where(x => x.FK_ProductID == entProduct.id).ToList();
                    entproductRates = db.ProductRates.Where(x => x.FK_ProductID == entProduct.id).ToList();
                    entProductUnitsOld = new List<ProductUnit>(entProductUnits);
                    entProductBatchesOld = new List<ProductBatch>(entProductBatches);
                    entProductSlabsOld = new List<ProductSlab>(entProductSlabs);
                    entproductRatesOld = new List<ProductRates>(entproductRates);
                    fnPopulateGridCombos();
                    fnBindGrids();
                }
            }
            return true;
        }
        private void ProductView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private void ProductView_atNewClick(object source)
        {
            InitialiseEntSets();
            initGridColumns();
            fnPopulateGridCombos();
            fnBindGrids();
            SelectButtonStockLevel();
            txtCode.Focus();
        }
        private void ProductView_atAfterInitialise()
        {
            txtCode.Focus();
        }
        private bool ProductView_atDelete(object source, DeleteClickEventArgs e)
        {
            foreach (ProductRates mprd in entproductRates)
            {
                db.DeleteObject(mprd);
            }
            foreach (ProductSlab mSlab in entProductSlabs)
            {
                db.DeleteObject(mSlab);
            }
            foreach (ProductUnit mUnit in entProductUnits)
            {
                db.DeleteObject(mUnit);
            }
            foreach (ProductBatch mBatch in entProductBatches)
            {
                db.DeleteObject(mBatch);
            }
            db.DeleteObject(entProductVRL);
            db.DeleteObject(entProduct);
            db.SaveChanges();
            ProductView_atNewClick(source);
            return true;
        }
        #endregion
        #region GridView Events
        private void dgBatches_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void dgBatches_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgBatches.CurrentCell.OwningColumn.Name == col_BatchName.Name)
            {
                if (dgBatches.CurrentRow.DataBoundItem != null)
                {
                    ProductBatch mBatch = (ProductBatch)dgBatches.CurrentRow.DataBoundItem;
                    if (mBatch.id == 0)
                    {
                        mBatch.id = entProductBatches.Count + 99999999;
                    }
                }
            }
        }
        private void dgUnits_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgUnits.CurrentRow.DataBoundItem != null)
            {
                ProductUnit mUnit = (ProductUnit)dgUnits.CurrentRow.DataBoundItem;
                if (dgUnits.CurrentCell.OwningColumn.Name == col_UnitShortName.Name)
                {
                    if (mUnit.id == 0)
                    {
                        mUnit.id = entProductUnits.Count + 99999999;
                    }
                }
                if (dgUnits.CurrentCell.OwningColumn.Name == col_isBaseUnit.Name)
                {
                    if (mUnit.isBaseUnit == 1)
                    {
                        mUnit.CF = 1; mUnit.RevCF = 1;
                    }
                    else
                    {
                        if (mUnit.CF == 1) { mUnit.CF = 0; mUnit.RevCF = 0; }
                    }
                }
                if (dgUnits.CurrentCell.OwningColumn.Name == col_CF.Name)
                {
                    if (mUnit.isBaseUnit != 1)
                    {
                        mUnit.RevCF = (1 / (mUnit.CF == 0 ? 1 : mUnit.CF)).ToString().ToDecimal();
                    }
                }

            }
        }
        private void dgUnits_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgUnits.CurrentRow.DataBoundItem != null)
            {
                ProductUnit pUnit = (ProductUnit)dgUnits.CurrentRow.DataBoundItem;
                if (dgUnits.CurrentCell.OwningColumn.Name == col_CF.Name)
                {
                    if (pUnit.isBaseUnit == 1)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgUnits.CurrentCell.OwningColumn.Name == col_isBaseUnit.Name)
                {
                    if (pUnit.isBaseUnit == null || pUnit.isBaseUnit == 0)
                    {
                        if (entProductUnits.Where(x => x.isBaseUnit == 1).ToList().Count > 0)
                        {
                            e.Cancel = true;
                        }
                    }
                }
            }

        }
        private void dgBatches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void dgBatches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }
        private void dgBatches_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                ProductBatch pbatch = (ProductBatch)dgBatches.CurrentRow.DataBoundItem;
                if (pbatch == null)
                {

                    SelectButtonProductSlab();
                    dgProductSlab.Focus();
                    return;
                }
                if (pbatch.BatchName.ToString() == "")
                {
                    SelectButtonProductSlab();
                    dgProductSlab.Focus();
                    return;
                }
            }
        }
        private void dgUnits_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                ProductUnit pUnit = (ProductUnit)dgUnits.CurrentRow.DataBoundItem;
                if (pUnit == null)
                {
                    dgBatches.Focus();
                    return;
                }
                if (pUnit.Name.ToString() == "")
                {
                    dgBatches.Focus();
                    return;
                }
            }
        }
        private void dgProductSlab_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                ProductSlab pSlab = (ProductSlab)dgProductSlab.CurrentRow.DataBoundItem;
                if (pSlab == null)
                {
                    SelectButtonProductRates();
                    dgProductRates.Focus();
                    return;
                }
                if (pSlab.FK_SlabID.ToString() == "0")
                {
                    SelectButtonProductRates();
                    dgProductRates.Focus();
                    return;
                }
            }
        }

        private void dgProductRates_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                ProductRates pRate = (ProductRates)dgProductRates.CurrentRow.DataBoundItem;
                if (pRate == null)
                {
                    SelectButtonUserFields();
                    txtUserField1.Focus();
                    return;
                }
            }
        }

        private void dgUnits_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }
        #endregion
        #region FormEvents
        private void dgProductRates_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            ComboBox box = e.Control as ComboBox;
            if (box != null)
            {
                box.DropDownStyle = ComboBoxStyle.DropDown;
                box.AutoCompleteSource = AutoCompleteSource.ListItems;
                box.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
        }

        private void ProductView_Load(object sender, EventArgs e)
        {
            SelectButtonStockLevel();
        }

        private void chkWeighingScale_Leave(object sender, EventArgs e)
        {
            SelectButtonStockLevel();
            txtMinLimit.Focus();
        }

        private void rbtStockLevel_Click(object sender, EventArgs e)
        {
            SelectButtonStockLevel();
            txtMinLimit.Focus();
        }

        private void rbtUnitandBatches_Click(object sender, EventArgs e)
        {
            SelectButtonUnitandBatches();
            dgUnits.Focus();
        }

        private void rbtProductSlab_Click(object sender, EventArgs e)
        {
            SelectButtonProductSlab();
            dgProductSlab.Focus();
        }

        private void rbtProductRates_Click(object sender, EventArgs e)
        {
            SelectButtonProductRates();
            dgProductRates.Focus();
        }

        private void rbtUserFileds_Click(object sender, EventArgs e)
        {
            SelectButtonUserFields();
            txtUserField1.Focus();
        }

        private void SelectButtonStockLevel()
        {
            tbProduct.SelectedTab = tbpStcokLevel;
            btnStockLevel.FlatStyle = FlatStyle.System;
            btnUnitandBatches.FlatStyle = FlatStyle.Flat;
            btnProductSlab.FlatStyle = FlatStyle.Flat;
            btnProductRates.FlatStyle = FlatStyle.Flat;
            btnUserFileds.FlatStyle = FlatStyle.Flat;
        }

        private void SelectButtonUnitandBatches()
        {
            tbProduct.SelectedTab = tbpUnitsBatches;
            btnStockLevel.FlatStyle = FlatStyle.Flat;
            btnUnitandBatches.FlatStyle = FlatStyle.System;
            btnProductSlab.FlatStyle = FlatStyle.Flat;
            btnProductRates.FlatStyle = FlatStyle.Flat;
            btnUserFileds.FlatStyle = FlatStyle.Flat;
        }

        private void SelectButtonProductSlab()
        {
            tbProduct.SelectedTab = tbpProductSlab;
            btnStockLevel.FlatStyle = FlatStyle.Flat;
            btnUnitandBatches.FlatStyle = FlatStyle.Flat;
            btnProductSlab.FlatStyle = FlatStyle.System;
            btnProductRates.FlatStyle = FlatStyle.Flat;
            btnUserFileds.FlatStyle = FlatStyle.Flat;
        }

        private void SelectButtonProductRates()
        {
            tbProduct.SelectedTab = tbpProductRates;
            btnStockLevel.FlatStyle = FlatStyle.Flat;
            btnUnitandBatches.FlatStyle = FlatStyle.Flat;
            btnProductSlab.FlatStyle = FlatStyle.Flat;
            btnProductRates.FlatStyle = FlatStyle.System;
            btnUserFileds.FlatStyle = FlatStyle.Flat;
        }

        private void SelectButtonUserFields()
        {
            tbProduct.SelectedTab = tbpUserFields;
            btnStockLevel.FlatStyle = FlatStyle.Flat;
            btnUnitandBatches.FlatStyle = FlatStyle.Flat;
            btnProductSlab.FlatStyle = FlatStyle.Flat;
            btnProductRates.FlatStyle = FlatStyle.Flat;
            btnUserFileds.FlatStyle = FlatStyle.System;
        }

        private void txtUserField4_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SaveClick();
            }
        }
        #endregion

        private void ProductView_KeyDown(object sender, KeyEventArgs e)
        {
           
        }
    }
}
