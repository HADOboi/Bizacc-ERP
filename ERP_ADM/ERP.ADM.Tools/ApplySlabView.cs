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
    public partial class ApplySlabView : DialogBase
    {
        #region Constructor
        public ApplySlabView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
			objLib = new CommonLibClasses();
            sqlHelper = new SqlHelper();
            iContextID = (int)EnContextID.ADM_ApplySlabView;
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        ProductSlab entProductSlab;
        SqlHelper sqlHelper;
        #endregion

        #region Populate Events
        private void PopualteProductGroup()
        {
            try
            {
                CmbProductGroup.DataSource = db.ProductGroups.ToList();
                CmbProductGroup.DisplayMember = "Name";
                CmbProductGroup.ValueMember = "id";
                CmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateDiscount()
        {
            try
            {
                List<Slab> entDiscountSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).OrderBy(x => x.Name).ToList();
                entDiscountSlabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entDiscountSlabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurDiscount, entDiscountSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesDiscount, entDiscountSlabs, "Name", "id");
            }
            catch (Exception e)
            {
                atMessageBox.Show(e.Message);
                throw;
            }
        }
        private void PopulateExciseDuty()
        {
            try
            {
                List<Slab> entExciseDutySlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).OrderBy(x => x.Name).ToList();
                entExciseDutySlabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entExciseDutySlabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurExciseDuty, entExciseDutySlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesExiceDuty, entExciseDutySlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax1()
        {
            try
            {
                List<Slab> entTax1Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
                entTax1Slabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entTax1Slabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurTax1, entTax1Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax1, entTax1Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax2()
        {
            try
            {
                List<Slab> entTax2Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
                entTax2Slabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entTax2Slabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurTax2, entTax2Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax2, entTax2Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTax3()
        {
            try
            {
                List<Slab> entTax3Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();
                entTax3Slabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entTax3Slabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurTax3, entTax3Slabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesTax3, entTax3Slabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAddlTax()
        {
            try
            {
                List<Slab> entAdditionalTaxSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).OrderBy(x => x.Name).ToList();
                entAdditionalTaxSlabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entAdditionalTaxSlabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurAddnlTax, entAdditionalTaxSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesAddnlTax, entAdditionalTaxSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateVAT()
        {
            try
            {
                List<Slab> entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
                entVATSlabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entVATSlabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurVAT, entVATSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesVAT, entVATSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateGST()
        {
            try
            {
                List<Slab> entGSTSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x => x.Name).ToList();
                entGSTSlabs.Insert(0, new Slab() { id = 0, Name = MessageKeys.MsgNone });
                entGSTSlabs.Insert(0, new Slab() { id = -1, Name = MessageKeys.MsgNoChange });
                objLib.fnFillCombo(ref cmbPurGST, entGSTSlabs, "Name", "id");
                objLib.fnFillCombo(ref cmbSalesGST, entGSTSlabs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnablePropertyBasedOnSettings()
        {
            try
            {
                //**SlabDiscount**//
                cmbPurDiscount.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount);
                cmbSalesDiscount.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount);
                lblPurDiscount.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount);
                lblSalesDiscount.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableSlabDiscount);

                //**SlabExciseDuty**//
                cmbPurExciseDuty.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty);
                cmbSalesExiceDuty.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty);
                lblPurExciseDuty.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty);
                lblSalesExciseDuty.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableExciseDuty);

                //**SlabTax1**//
                cmbPurTax1.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1);
                cmbSalesTax1.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1);
                lblPurTax1.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1);
                lblSalesTax1.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX1);

                //**SlabTax2**//
                cmbPurTax2.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2);
                cmbSalesTax2.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2);
                lblPurTax2.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2);
                lblSalesTax2.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX2);

                //**SlabTax3**//
                cmbPurTax3.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3);
                cmbSalesTax3.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3);
                lblPurTax3.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3);
                lblSalesTax3.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTAX3);

                //**SlabAdditioanlTax**//
                cmbPurAddnlTax.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax);
                cmbSalesAddnlTax.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax);
                lblPurAddnlTax.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax);
                lblSalesAddnlTax.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableAddnlTax);

                //**SlabVAT**//
                cmbPurVAT.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT);
                cmbSalesVAT.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT);
                lblPurVAT.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT);
                lblSalesVAT.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableVAT);

                //**SlabGST**//
                cmbPurGST.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST);
                cmbSalesGST.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST);
                lblPurGST.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST);
                lblSalesGST.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.EnableGST);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DeleteSlab(int iSlabTypeID, int iProductID, int iTransTypeID)
        {
            sqlHelper.ExecuteNonQuery("delete from TB_ADM_ProductSlab where FK_MasterValueSlabTypeID = " + iSlabTypeID
                + " and FK_ProductID = " + iProductID + " and FK_MasterValueTransactionType = " + iTransTypeID);
        }
        private void SetSlabsCaption()
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    lblPurDiscount.Text = GlobalFunctions.strSlabDiscountName;
                    lblSalesDiscount.Text = GlobalFunctions.strSlabDiscountName;

                    lblPurExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;
                    lblSalesExciseDuty.Text = GlobalFunctions.strSlabExciseDutyName;

                    lblPurTax1.Text = GlobalFunctions.strSlabTAX1Name;
                    lblSalesTax1.Text = GlobalFunctions.strSlabTAX1Name;

                    lblPurTax2.Text = GlobalFunctions.strSlabTAX2Name;
                    lblSalesTax2.Text = GlobalFunctions.strSlabTAX2Name;

                    lblPurTax3.Text = GlobalFunctions.strSlabTAX3Name;
                    lblSalesTax3.Text = GlobalFunctions.strSlabTAX3Name;

                    lblPurAddnlTax.Text = GlobalFunctions.strSlabAdditionalTaxName;
                    lblSalesAddnlTax.Text = GlobalFunctions.strSlabAdditionalTaxName;

                    lblPurVAT.Text = GlobalFunctions.strSlabVATName;
                    lblSalesVAT.Text = GlobalFunctions.strSlabVATName;

                    lblPurGST.Text = GlobalFunctions.strSlabGSTName;
                    lblSalesGST.Text = GlobalFunctions.strSlabGSTName;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void ApplySlabView_Load(object sender, EventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                rbtApplySelectedGrp.Checked = true;
                EnablePropertyBasedOnSettings();
                PopualteProductGroup();
                PopulateDiscount();
                PopulateExciseDuty();
                PopulateTax1();
                PopulateTax2();
                PopulateTax3();
                PopulateAddlTax();
                PopulateVAT();
                PopulateGST();
                rbtAll.Checked = true;
                btnSelected.Left = rbtAll.Left;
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
                pnlBasedOnRate.Enabled = true;
                txtProductName.Text = "";
                CmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtAll.Left;
                btnSelected.Width = rbtAll.Width;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                errProvider.Clear();
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                pnlBasedOnRate.Enabled = false;
                CmbProductGroup.SelectedIndex = -1;
                btnSelected.Left = rbtProductwise.Left;
                btnSelected.Width = rbtProductwise.Width;
                txtProductName.Focus();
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
                pnlBasedOnRate.Enabled = true;
                txtProductName.Text = "";
                btnSelected.Left = rbtGroupwise.Left;
                btnSelected.Width = rbtGroupwise.Width;
                CmbProductGroup.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplySlabToProduct(int ProductID)
        {
            try
            {
                db = atContext.CreateContext();

                #region Slab Discount
                if (cmbPurDiscount.SelectedValue!=null && cmbPurDiscount.SelectedValue.ToString2().ToInt32()!=-1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                        if (pslab != null)
                            db.DeleteObject(pslab);
                        if (cmbPurDiscount.SelectedValue.ToString2().ToInt32() != 0)
                        {
                            entProductSlab = new ProductSlab();
                            entProductSlab.id = -1;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                            entProductSlab.ContextID = iContextID;
                            entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                            entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                            entProductSlab.FK_ProductID = ProductID;
                            entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                            entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                            entProductSlab.FK_SlabID = cmbPurDiscount.SelectedValue.ToString2().ToInt32();
                            db.ProductSlabs.AddObject(entProductSlab);
                        }
                }
                if (cmbSalesDiscount.SelectedValue != null && cmbSalesDiscount.SelectedValue.ToString2().ToInt32()!=-1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesDiscount.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -2;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.Discount;
                        entProductSlab.FK_SlabID = cmbSalesDiscount.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region Excise Duty
                if (cmbPurExciseDuty.SelectedValue != null && cmbPurExciseDuty.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurExciseDuty.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -3;  // Dummy ID To Avoid Conflict in db.SaveChanges Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                        entProductSlab.FK_SlabID = cmbPurExciseDuty.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesExiceDuty.SelectedValue != null && cmbSalesExiceDuty.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesExiceDuty.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -4;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.ExciseDuty;
                        entProductSlab.FK_SlabID = cmbSalesExiceDuty.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region Tax 1
                if (cmbPurTax1.SelectedValue != null && cmbPurTax1.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurTax1.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -5;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                        entProductSlab.FK_SlabID = cmbPurTax1.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesTax1.SelectedValue != null && cmbSalesTax1.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesTax1.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -6;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX1;
                        entProductSlab.FK_SlabID = cmbSalesTax1.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region Tax 2
                if (cmbPurTax2.SelectedValue != null && cmbPurTax2.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurTax2.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -7;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                        entProductSlab.FK_SlabID = cmbPurTax2.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesTax2.SelectedValue != null && cmbSalesTax2.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesTax2.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -8;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX2;
                        entProductSlab.FK_SlabID = cmbSalesTax2.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region Tax 3
                if (cmbPurTax3.SelectedValue != null && cmbPurTax3.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurTax3.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -9;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                        entProductSlab.FK_SlabID = cmbPurTax3.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesTax3.SelectedValue != null && cmbSalesTax3.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesTax3.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -10;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.TAX3;
                        entProductSlab.FK_SlabID = cmbSalesTax3.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region Additional Tax
                if (cmbPurAddnlTax.SelectedValue != null && cmbPurAddnlTax.SelectedValue.ToString2().ToInt32() != -1 )
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurAddnlTax.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -11;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                        entProductSlab.FK_SlabID = cmbPurAddnlTax.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesAddnlTax.SelectedValue != null && cmbSalesAddnlTax.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesAddnlTax.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -12;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.AdditionalTax;
                        entProductSlab.FK_SlabID = cmbSalesAddnlTax.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region VAT
                if (cmbPurVAT.SelectedValue != null && cmbPurVAT.SelectedValue.ToString2().ToInt32() != -1 )
                {
                    //ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    //if (pslab != null)
                    //    db.DeleteObject(pslab);
                    DeleteSlab((int)ENMVMTSlabType.VAT, ProductID, (int)ENMVMTTransactionType.Purchase);

                    if (cmbPurVAT.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -13;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                        entProductSlab.FK_SlabID = cmbPurVAT.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesVAT.SelectedValue != null && cmbSalesVAT.SelectedValue.ToString2().ToInt32() != -1 )
                {
                    //ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    //if (pslab != null)
                    //    db.DeleteObject(pslab);

                    DeleteSlab((int)ENMVMTSlabType.VAT, ProductID, (int)ENMVMTTransactionType.Sales);

                    if (cmbSalesVAT.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -14;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.VAT;
                        entProductSlab.FK_SlabID = cmbSalesVAT.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                #region GST
                if (cmbPurGST.SelectedValue != null && cmbPurGST.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbPurGST.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -15;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = iContextID;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Purchase;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                        entProductSlab.FK_SlabID = cmbPurGST.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                if (cmbSalesGST.SelectedValue != null &&  cmbSalesGST.SelectedValue.ToString2().ToInt32() != -1)
                {
                    ProductSlab pslab = db.ProductSlabs.Where(x => x.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.GST && x.FK_ProductID == (int)ProductID && x.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
                    if (pslab != null)
                        db.DeleteObject(pslab);
                    if (cmbSalesGST.SelectedValue.ToString2().ToInt32() != 0)
                    {
                        entProductSlab = new ProductSlab();
                        entProductSlab.id = -16;  // Dummy ID To Avoid Conflict in db.SaveChanges  Function
                        entProductSlab.ContextID = 1124;
                        entProductSlab.LocationID = GlobalFunctions.LoginLocationID;
                        entProductSlab.LoginUserID = GlobalFunctions.LoginUserID;
                        entProductSlab.FK_ProductID = ProductID;
                        entProductSlab.FK_MasterValueTransactionType = (int)ENMVMTTransactionType.Sales;
                        entProductSlab.FK_MasterValueSlabTypeID = (int)ENMVMTSlabType.GST;
                        entProductSlab.FK_SlabID = cmbSalesGST.SelectedValue.ToString2().ToInt32();
                        db.ProductSlabs.AddObject(entProductSlab);
                    }
                }
                #endregion

                db.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Framework Events
        private bool IsProductRateWithInRange(Product p)
        {
            try
            {
                decimal MinPurRate = txtPurchaseRateFrom.Value;
                decimal MaxPurRate = txtPurchaseRateTo.Value;
                decimal MinSaleRate = txtSalesRateFrom.Value;
                decimal MaxSaleRate = txtSalesRateTo.Value;
                if (MinPurRate == 0 && MaxPurRate == 0 && MinSaleRate == 0 && MaxSaleRate == 0)
                {
                    return true; // No ProductRate Affecting in selection
                }
                ProductRates pr = db.ProductRates.Where(x => (x.FK_ProductID == p.id && x.FK_BatchID == null && x.FK_UnitID == null && x.FK_RateID == null && x.isDefault == true)).SingleOrDefault();
                if (pr == null)
                {
                    return true;  // No Default Rate Set For All Product in Working DB  ---------
                }
                else
                {
                    bool blnMinPurRate = MinPurRate == 0 || pr.PurchaseRate >= MinPurRate;
                    bool blnMaxPurRate = MaxPurRate == 0 || pr.PurchaseRate <= MaxPurRate;
                    bool blnMinSaleRate = MinSaleRate == 0 || pr.SalesRate >= MinSaleRate;
                    bool blnMaxSaleRate = MaxSaleRate == 0 || pr.SalesRate <= MaxSaleRate;
                    return blnMinPurRate && blnMaxPurRate && blnMinSaleRate && blnMaxSaleRate;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ApplySlabView_atValidate(object source)
        {
            if (rbtProductwise.Checked && txtProductName.Text.Trim() == string.Empty)
            {
                errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                txtProductName.Focus();
                return false;
            }
            else if (rbtGroupwise.Checked && CmbProductGroup.Text.Trim() == string.Empty)
            {
                errProvider.SetError(CmbProductGroup, MessageKeys.MsgGroupMustBeSelected);
                CmbProductGroup.Focus();
                return false;
            }
            return true;
        }
        private bool ApplySlabView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                if (txtProductName.Text != "")
                {
                    ApplySlabToProduct(txtProductName.Tag.ToString2().ToInt32());
                }
                else if (CmbProductGroup.SelectedValue != null)
                {
                    ANIHelper anihelper = new ANIHelper();
                    List<Product> products=new List<Product>();
                    if (rbtApplySelectedGrp.Checked)
                    {
                        int iGroupID=CmbProductGroup.SelectedValue.ToString2().ToInt32();
                        products = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).ToList();
                    }
                    else
                    {
                        products = anihelper.GetProducts(CmbProductGroup.SelectedValue.ToString2().ToInt32());
                    }
                    foreach (Product product in products)
                    {
                        if (IsProductRateWithInRange(product))
                        {
                            ApplySlabToProduct(product.id);
                        }
                    }
                }
                else if (rbtAll.Checked == true)
                {
                    progressBar.Visible = true;
                    List<Product> p = db.Products.ToList();
                    progressBar.Maximum = p.Count;
                    foreach (Product product in p)
                    {
                        if (IsProductRateWithInRange(product))
                        {
                            ApplySlabToProduct(product.id);
                        }

                        progressBar.Value++;
                        if (progressBar.Value % 100 == 0)
                        {
                            progressBar.Refresh();
                            Application.DoEvents();
                        }
                    }
                    progressBar.Visible = false;
                }
              
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion
    }
}
