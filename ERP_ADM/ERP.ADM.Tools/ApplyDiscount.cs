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
using atACCFramework;
using atACC.Common.SubForms;
namespace atACC.ADM.Tools
{
    public partial class ApplyDiscount : DialogBase
    {
        #region Constructor
        public ApplyDiscount()
        {
            InitializeComponent();
            iContextID = 1400;
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        List<ProductSlab> entProductSlabs;
        List<Product> entProducts;
        ProductSlab entProductSlab;
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<ApplyProductDiscount> entApplyDiscounts;
        ANIHelper aniHelper;
        Slab entSlab;
        string SlabNameAndCode;
        int SlabValueType;
        decimal SlabValue;
        bool _onLoad = true;
        string _NumberFormat;
        #endregion

        #region Populate Events
        private void PopulateProuctGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void InitializeEntities()
        {
            try
            {
                if (rbtAll.Checked)
                {
                    if (rbtAllRates.Checked)
                    {
                        entProducts = db.Products.ToList();
                    }
                    if (rbtSalesRate.Checked && txtSalesRateFrom.Value != 0 && txtSalesRateTo.Value != 0)
                    {
                        entProducts = (from p in db.Products.ToList()
                                       join prr in db.ProductRates on p.id equals prr.FK_ProductID
                                       where (prr.FK_BatchID == null && prr.FK_UnitID == null && prr.FK_RateID == null && prr.isDefault == true
                                       && prr.SalesRate >= txtSalesRateFrom.Value && prr.SalesRate <= txtSalesRateTo.Value)
                                       select p).ToList();
                    }
                    if (rbtMRP.Checked && txtSalesRateFrom.Value != 0 && txtSalesRateTo.Value != 0)
                    {
                        entProducts = (from p in db.Products.ToList()
                                       join prr in db.ProductRates on p.id equals prr.FK_ProductID
                                       where (prr.FK_BatchID == null && prr.FK_UnitID == null && prr.FK_RateID == null && prr.isDefault == true
                                       && prr.MRPRate >= txtSalesRateFrom.Value && prr.MRPRate <= txtSalesRateTo.Value)
                                       select p).ToList();
                    }
                }
                else if (cmbProductGroup.SelectedValue != null)
                {
                    if (rbtApplySelectedGrp.Checked)
                    {
                        int iGroupID = cmbProductGroup.SelectedValue.ToString2().ToInt32();
                        entProducts = db.Products.Where(x=>x.FK_ProductGroupID == iGroupID).ToList();
                    }
                    else
                    {
                        List<Int32> products = aniHelper.GetProducts(cmbProductGroup.SelectedValue.ToInt32()).Select(x => x.id).ToList();

                        if (rbtAllRates.Checked)
                        {
                            entProducts = (from p in db.Products.ToList()
                                           join prd in products on p.id equals prd
                                           select p).ToList();
                        }
                        if (rbtSalesRate.Checked && txtSalesRateFrom.Value != 0 && txtSalesRateTo.Value != 0)
                        {
                            entProducts = (from p in db.Products.ToList()
                                           join prd in products on p.id equals prd
                                           join prr in db.ProductRates on p.id equals prr.FK_ProductID
                                           where (prr.FK_BatchID == null && prr.FK_UnitID == null && prr.FK_RateID == null && prr.isDefault == true
                                           && prr.SalesRate >= txtSalesRateFrom.Value && prr.SalesRate <= txtSalesRateTo.Value)
                                           select p).ToList();
                        }
                        if (rbtMRP.Checked && txtSalesRateFrom.Value != 0 && txtSalesRateTo.Value != 0)
                        {
                            entProducts = (from p in db.Products.ToList()
                                           join prd in products on p.id equals prd
                                           join prr in db.ProductRates on p.id equals prr.FK_ProductID
                                           where (prr.FK_BatchID == null && prr.FK_UnitID == null && prr.FK_RateID == null && prr.isDefault == true
                                           && prr.MRPRate >= txtSalesRateFrom.Value && prr.MRPRate <= txtSalesRateTo.Value)
                                           select p).ToList();
                        }
                    }
                }
                else if (txtProductName.Tag != null)
                {
                    int prodID = txtProductName.Tag.ToInt32();
                    entProducts = db.Products.Where(x => x.id == prodID).ToList();  
                }
                else
                {
                    entProducts = new List<Product>();
                }
                foreach (Product product in entProducts)
                {
                    ApplyProductDiscount applydiscount = new ApplyProductDiscount();
                    GlobalFunctions.CopyData(product, applydiscount);
                    entProductSlab = db.ProductSlabs.Where(x => x.FK_ProductID == product.id && x.FK_MasterValueSlabTypeID
                                         == (int)ENMVMTSlabType.Discount && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    
                    applydiscount.FK_ProductID = product.id;
                    if (entProductSlab != null)
                    {
                        applydiscount.ProductSlabID = entProductSlab.id;
                    }
                    entApplyDiscounts.Add(applydiscount);
                }
                var productDtl = (from pr in entApplyDiscounts.ToList()
                                  join pro in db.Products on pr.FK_ProductID equals pro.id
                                  select new { pro, pr }).ToList();
                productDtl.ForEach(x =>
                {
                    x.pr.ProductID = x.pro.id;
                    x.pr.ProductName = x.pro.Name;
                    x.pr.ProductCode = x.pro.Code;
                    x.pr.DiscountPercentage = 0;
                    x.pr.DiscountAmount = 0;
                    x.pr.StartDate = DateTime.Now.ToBegin();
                    x.pr.EndDate = DateTime.Now.ToEnd();
                });
                txtProductName.Text = "";
                txtProductName.Tag = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplyDiscountPercentage(decimal Perc)
        {
            try
            {
                foreach (ApplyProductDiscount item in entApplyDiscounts)
                {
                    item.DiscountPercentage = Perc;
                    item.DiscountAmount = 0;
                    item.StartDate = dtStartDate.Value.ToBegin();
                    item.EndDate = dtEndDate.Value.ToEnd();
                }
                bindApplyDiscount.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplyDiscountAmount(decimal Amount)
        {
            try
            {
                foreach (ApplyProductDiscount item in entApplyDiscounts)
                {
                    item.DiscountPercentage = 0;
                    item.DiscountAmount = Amount;
                    item.StartDate = dtStartDate.Value.ToBegin();
                    item.EndDate = dtEndDate.Value.ToEnd();
                }
                bindApplyDiscount.ResetBindings(false);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrids()
        {
            try
            {
                dgMain.AutoGenerateColumns = false;
                dgMain.EndEdit();
                dgMain.DataSource = null;
                bindApplyDiscount.DataSource = null;
                bindApplyDiscount.DataSource = entApplyDiscounts;
                dgMain.DataSource = bindApplyDiscount;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillFullSlNos()
        {
            try
            {
                foreach (DataGridViewRow item in dgMain.Rows)
                {
                    item.Cells[Col_Slno.Name].Value = item.Index + 1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                _NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                Col_DiscountPerc.DefaultCellStyle.Format = _NumberFormat;
                Col_DiscountAmount.DefaultCellStyle.Format = _NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateGrid()
        {
            try
            {
                db = atContext.CreateContext();
                InitializeEntities();
                fnBindGrids();
                FillFullSlNos();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                cmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtProductwise.Left;
                btnSelected.Width = rbtProductwise.Width;
                txtProductName.Focus();
                grpBasedOnRate.Enabled = false;
                rbtAllRates.Checked = true;
                txtSalesRateFrom.Text = txtSalesRateTo.Text = "0";
                entApplyDiscounts = new List<ApplyProductDiscount>();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = true;
                txtProductName.Text = "";
                btnSelected.Left = rbtGroupwise.Left;
                btnSelected.Width = rbtGroupwise.Width;
                cmbProductGroup.Focus();
                rbtAllRates.Checked = true;
                grpBasedOnRate.Enabled = true;
                entApplyDiscounts = new List<ApplyProductDiscount>();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtAll.Left;
                btnSelected.Width = rbtAll.Width;
                grpBasedOnRate.Enabled = true;
                rbtAllRates.Checked = true;
                entApplyDiscounts = new List<ApplyProductDiscount>();
                PopulateGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPercentagewise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtDiscPercentage.Enabled = true;
                txtDiscAmount.Enabled = false;
                btnSelected2.Left = rbtPercentagewise.Left;
                btnSelected2.Width = rbtPercentagewise.Width;
                txtDiscPercentage.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAmountwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtDiscPercentage.Enabled = false;
                txtDiscAmount.Enabled = true;
                btnSelected2.Left = rbtAmountwise.Left;
                btnSelected2.Width = rbtAmountwise.Width;
                txtDiscAmount.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Return) { return; }
                if (e.KeyCode == Keys.Escape) { return; }
                ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    PopulateGrid();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbProductGroup_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_onLoad)
                {
                    entApplyDiscounts = new List<ApplyProductDiscount>();
                    PopulateGrid();
                    FillFullSlNos();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtApplySelectedGrp_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_onLoad)
                {
                    entApplyDiscounts = new List<ApplyProductDiscount>();
                    PopulateGrid();
                    FillFullSlNos();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtApplySubGroupInside_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_onLoad)
                {
                    entApplyDiscounts = new List<ApplyProductDiscount>();
                    PopulateGrid();
                    FillFullSlNos();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAllRates_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                dgMain.DataSource = null;
                txtSalesRateFrom.Value = txtSalesRateTo.Value = 0;
                txtSalesRateFrom.Enabled = txtSalesRateTo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtSalesRate_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                dgMain.DataSource = null;
                txtSalesRateFrom.Enabled = txtSalesRateTo.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtMRP_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                dgMain.DataSource = null;
                txtSalesRateFrom.Enabled = txtSalesRateTo.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnApplyRate_Click(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                if (!rbtAllRates.Checked)
                {
                    if (txtSalesRateFrom.Value == 0)
                    {
                        errProvider.SetError(txtSalesRateFrom, MessageKeys.MsgValueMustBeGreaterThanZero);
                        txtSalesRateFrom.Focus();
                        return;
                    }
                    if(txtSalesRateTo.Value == 0)
                    {
                        errProvider.SetError(txtSalesRateTo,MessageKeys.MsgValueMustBeGreaterThanZero);
                        txtSalesRateTo.Focus();
                        return;
                    }
                }
                entApplyDiscounts = new List<ApplyProductDiscount>();
                PopulateGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            errProvider.Clear();
            if (rbtPercentagewise.Checked && txtDiscPercentage.Text == string.Empty)
            {
                errProvider.SetError(txtDiscPercentage, MessageKeys.MsgDiscountPercentage + " " + MessageKeys.MsgMustBeEntered);
                txtDiscPercentage.Focus();
                return;
            }
            if (rbtPercentagewise.Checked && txtDiscPercentage.Value == 0)
            {
                errProvider.SetError(txtDiscPercentage, MessageKeys.MsgValueCanotBeLessthanOrEqualToZero);
                txtDiscPercentage.Focus();
                return;
            }
            if (rbtAmountwise.Checked && txtDiscAmount.Text == string.Empty)
            {
                errProvider.SetError(txtDiscAmount, MessageKeys.MsgAmount + " " + MessageKeys.MsgMustBeEntered);
                txtDiscAmount.Focus();
                return;
            }
            if (rbtAmountwise.Checked && txtDiscAmount.Value == 0)
            {
                errProvider.SetError(txtDiscAmount, MessageKeys.MsgValueCanotBeLessthanOrEqualToZero);
                txtDiscAmount.Focus();
                return;
            }
            if (dtStartDate.Value > dtEndDate.Value)
            {
                errProvider.SetError(dtEndDate, MessageKeys.MsgEndDateCanotBeLessThanStartDate);
                return;
            }
            if (rbtPercentagewise.Checked)
            {
                ApplyDiscountPercentage(txtDiscPercentage.Value);
            }
            else
            {
                ApplyDiscountAmount(txtDiscAmount.Value);
            }
            FillFullSlNos();
        }
        private ApplyProductDiscount getCurrent()
        {
            try
            {

                if (dgMain.CurrentRow != null)
                {
                    ApplyProductDiscount entApplyProductDisc = (ApplyProductDiscount)dgMain.CurrentRow.DataBoundItem;
                    return entApplyProductDisc;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void dgMain_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgMain.CurrentCell.OwningColumn.Name == Col_DiscountPerc.Name)
            {
                if (dgMain.CurrentCell.Value == null) { return; }
                ApplyProductDiscount pdisc = getCurrent();
                if (pdisc != null)
                {
                    pdisc.DiscountAmount = 0;
                }
            }
            if (dgMain.CurrentCell.OwningColumn.Name == Col_DiscountAmount.Name)
            {
                if (dgMain.CurrentCell.Value == null) { return; }
                ApplyProductDiscount pdisc = getCurrent();
                if (pdisc != null)
                {
                    pdisc.DiscountPercentage = 0;
                }
            }
        }
        #endregion

        #region Framework Events
        private void ApplyDiscount_atInitialise()
        {
            try
            {
                entApplyDiscounts = new List<ApplyProductDiscount>();
                rbtProductwise.Checked = true;
                rbtPercentagewise.Checked = true;
                rbtApplySelectedGrp.Checked = true;
                PopulateProuctGroup();
                LoadSettings();
                _onLoad = false;
                txtProductName.Focus();
                MaximizeButton.Visible = MinimizeButton.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ApplyDiscount_atValidate(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool ApplyDiscount_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                var Slabs = entApplyDiscounts.Select(x=> new {StartDate = x.StartDate,EndDate = x.EndDate,DiscPerc = x.DiscountPercentage, DiscAmt = x.DiscountAmount}).Distinct().ToList();
                if (Slabs != null)
                {
                    int i; i = 0;
                    foreach (var slab in Slabs)
                    {
                        i--;
                        if (slab.DiscPerc != 0)
                        {
                            entSlab = db.Slabs.Where(x => x.StartDate == slab.StartDate && x.EndDate == slab.EndDate 
                                && x.Value == slab.DiscPerc && x.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage
                                && x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                        }
                        else if (slab.DiscAmt != 0)
                        {
                            entSlab = db.Slabs.Where(x => x.StartDate == slab.StartDate && x.EndDate == slab.EndDate
                                && x.Value == slab.DiscPerc && x.FK_MasterValueValueType == (int)ENMVMTValueType.FLAT
                                && x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                        }
                        if (entSlab == null)
                        {
                            entSlab = new Slab();
                            entSlab.id = i;
                            entSlab.ContextID = iContextID;
                            entSlab.LocationID = GlobalFunctions.LoginLocationID;
                            entSlab.LoginUserID = GlobalFunctions.LoginUserID;
                            if (slab.DiscPerc != 0)
                            {
                                SlabNameAndCode = slab.DiscPerc + " % - " + slab.StartDate.Value.ToShortDateString() + " - " + slab.EndDate.Value.ToShortDateString();
                                SlabValueType = (int)ENMVMTValueType.Percentage;
                                SlabValue = slab.DiscPerc.ToDecimal();
                            }
                            else if (slab.DiscAmt != 0)
                            {
                                SlabNameAndCode = slab.DiscAmt + " - " + slab.StartDate.Value.ToShortDateString() + " - " + slab.EndDate.Value.ToShortDateString();
                                SlabValueType = (int)ENMVMTValueType.FLAT;
                                SlabValue = slab.DiscAmt.ToDecimal();
                            }
                            entSlab.Code = SlabNameAndCode;
                            entSlab.Name = SlabNameAndCode;
                            entSlab.FK_MasterValueSlabType = (int)ENMVMTSlabType.Discount;
                            entSlab.isRangeApplicable = 0;
                            entSlab.RangeFrom = 0;
                            entSlab.RangeTo = 0;
                            entSlab.StartDate = slab.StartDate;
                            entSlab.EndDate = slab.EndDate;
                            entSlab.FK_MasterValueValueType = SlabValueType;
                            entSlab.Value = SlabValue;
                            entSlab.AddorLess = 0;
                            entSlab.isInclusive = 0;
                            entSlab.FK_MasterValueBase = (int)ENMVMTBase.Gross;
                            entSlab.FK_AnotherSlab = null;
                            db.Slabs.AddObject(entSlab);
                        }
                        db.SaveChanges();
                    }
                }
                int j; j = 0;
                foreach (ApplyProductDiscount applyProductdisc in entApplyDiscounts)
                {
                    j--;
                    ProductSlab productslab;
                    if (applyProductdisc.DiscountPercentage != 0)
                    {
                        entSlab = db.Slabs.Where(x => x.StartDate == applyProductdisc.StartDate && x.EndDate == applyProductdisc.EndDate
                            && x.Value == applyProductdisc.DiscountPercentage && x.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage
                            && x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                    }
                    else if (applyProductdisc.DiscountAmount != 0)
                    {
                        entSlab = db.Slabs.Where(x => x.StartDate == applyProductdisc.StartDate && x.EndDate == applyProductdisc.EndDate
                            && x.Value == applyProductdisc.DiscountAmount && x.FK_MasterValueValueType == (int)ENMVMTValueType.FLAT
                            && x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).SingleOrDefault();
                    }

                    productslab = db.ProductSlabs.Where(x => x.id == applyProductdisc.ProductSlabID).SingleOrDefault();
                    if (productslab == null)
                    {
                        productslab = new ProductSlab();
                        productslab.id = j;
                        productslab.ContextID = iContextID;
                        productslab.LocationID = GlobalFunctions.LoginLocationID;
                        productslab.LoginUserID = GlobalFunctions.LoginUserID;
                        productslab.FK_ProductID = applyProductdisc.ProductID;
                        productslab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        productslab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                        productslab.FK_SlabID = entSlab.id;
                        db.ProductSlabs.AddObject(productslab);
                    }
                    else
                    {
                        productslab.FK_SlabID = entSlab.id;
                        db.ObjectStateManager.ChangeObjectState(productslab, EntityState.Modified);
                    }
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
