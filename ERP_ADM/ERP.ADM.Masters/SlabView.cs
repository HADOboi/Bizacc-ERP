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
namespace atACC.ADM.Masters
{
    public partial class SlabView : SearchFormBase2
    {  
        #region Constructor
        public SlabView()
        {
            InitializeComponent();
            iContextID = 51;
        }
        #endregion

        #region Private Variable
        Slab m_Slab;
        List<Slab> m_Slabs;
        List<MasterValue> m_mvValueTypes;
        List<MasterValue> m_mvCalculationBases;
        List<SlabClass> m_mvSlabTypes;
        List<SlabClass> m_mvAnoterSlab;
        atACCContextEntities db;
        CommonLibClasses objLib;
        string m_NumberFormat;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void EnableRangeBasedonSettings()
        {
            try
            {
                if (!chkRangeApplicable.Checked)
                {
                    txtRangeFrom.Enabled = false;
                    txtRangeTo.Enabled = false;
                    lblRangeFrom.Enabled = false;
                    lblRangeTo.Enabled = false;
                }
                if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.Discount)
                {
                    cmbCalculationBase.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableInclusiveOption()
        {
            if (GlobalFunctions.blnInclusiveRateInSales || GlobalFunctions.blnInclusiveRateInPurchase || GlobalFunctions.blnInclusiveRateInServicePurchase
                || GlobalFunctions.blnInclusiveRateInServiceSales || GlobalFunctions.blnInclusiveRateInCreditDebitNote || GlobalFunctions.blnInclusiveAmountinReceiptAndPayment)
            {
                grpInclusive.Visible = true;
            }
        }
        private void PopulateSlabs()
        {
            try
            {
                m_Slabs = db.Slabs.ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateSlabTypes()
        {
            try
            {
                m_mvSlabTypes = new List<SlabClass>();
                SlabClass obj;
                if (GlobalFunctions.blnSlabDiscount)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x=>x.id==(int)ENMVMTSlabType.Discount)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                    m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnExiseDuty)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.ExciseDuty)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 1 }).Single();
                    m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnTax1)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 2 }).Single();
					obj.Name = GlobalFunctions.Tax1Caption;
					m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnTax2)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 3 }).Single();
					obj.Name = GlobalFunctions.Tax2Caption;
					m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnTax3)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 4 }).Single();
					obj.Name = GlobalFunctions.Tax3Caption;
					m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnAddnlTax)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.AdditionalTax)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 5 }).Single();
                    m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnVAT)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.VAT)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 6 }).Single();
                    m_mvSlabTypes.Add(obj);
                }
                if (GlobalFunctions.blnGST)
                {
                    obj = new SlabClass();
                    obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.GST)
                                .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 7 }).Single();
                    m_mvSlabTypes.Add(obj);
                }
                objLib.fnFillCombo(ref cmbSlabType, m_mvSlabTypes, "Name", "Id");
                cmbSlabType.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateValueType()
        {
            try
            {
                if (cmbSlabType.SelectedValue == null) { return; }
                if (cmbSlabType.SelectedValue.ToString().ToInt32() == (int)ENMVMTSlabType.Discount)
                {
                    m_mvValueTypes = db.MasterValues.Where(x => x.id ==
                    (int)ENMVMTValueType.Percentage || x.id == (int)ENMVMTValueType.FLAT)
                        .OrderBy(x => x.Name).ToList();
                }
                else
                {
                    m_mvValueTypes = db.MasterValues.Where(x => x.id == (int)ENMVMTValueType.Percentage).ToList(); //Percentage Only 
                }
                objLib.fnFillCombo(ref cmbValueType, m_mvValueTypes, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCalculationBaseAccordingToSlabType()
        {
            try
            {
                if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.Discount)
                {
                    radLess.Checked = radLess.Enabled = true;
                    radAdd.Enabled = false;
                    m_mvCalculationBases = db.MasterValues.Where(x => x.id == (int)ENMVMTBase.Gross).ToList();
                    objLib.fnFillCombo(ref cmbCalculationBase, m_mvCalculationBases, "Name", "id");
                    cmbCalculationBase.Enabled = false;
                    return;
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.ExciseDuty)
                {
                    radAdd.Enabled = radAdd.Checked = true;
                    radLess.Enabled = false;
                    cmbCalculationBase.Enabled = true;
                    m_mvCalculationBases = db.MasterValues.Where(x => (x.id == (int)ENMVMTBase.Gross || x.id == (int)ENMVMTBase.TaxableAmount)).ToList();
                    objLib.fnFillCombo(ref cmbCalculationBase, m_mvCalculationBases, "Name", "id");
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1)
                {
                    radAdd.Enabled = radAdd.Checked = true;
                    radLess.Enabled = false;
                    cmbCalculationBase.Enabled = true;
                    m_mvCalculationBases = db.MasterValues.Where(x => (x.id == (int)ENMVMTBase.Gross || x.id == (int)ENMVMTBase.TaxableAmount || x.id == (int)ENMVMTBase.NetAmount)).ToList();
                    objLib.fnFillCombo(ref cmbCalculationBase, m_mvCalculationBases, "Name", "id");
                }
                else
                {
                    radAdd.Enabled = radAdd.Checked = true;
                    radLess.Enabled = false;
                    cmbCalculationBase.Enabled = true;
                    m_mvCalculationBases = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTBase).ToList();
                    objLib.fnFillCombo(ref cmbCalculationBase, m_mvCalculationBases, "Name", "id");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAnotherSlabs()
        {
            try
            {
                m_mvAnoterSlab = new List<SlabClass>();
                SlabClass obj;
                if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2)
                {
                    if (GlobalFunctions.blnTax1)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    objLib.fnFillCombo(ref cmbCalculationOn, m_mvAnoterSlab, "Name", "id");
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3)
                {
                    if (GlobalFunctions.blnTax1)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax2)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 1 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    objLib.fnFillCombo(ref cmbCalculationOn, m_mvAnoterSlab, "Name", "id");
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.AdditionalTax)
                {
                    if (GlobalFunctions.blnTax1)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax2)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 1 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax3)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 2 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    objLib.fnFillCombo(ref cmbCalculationOn, m_mvAnoterSlab, "Name", "id");
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT)
                {
                    if (GlobalFunctions.blnTax1)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax2)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 1 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax3)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 2 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    objLib.fnFillCombo(ref cmbCalculationOn, m_mvAnoterSlab, "Name", "id");
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST)
                {
                    if (GlobalFunctions.blnTax1)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 0 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax2)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 1 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnTax3)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 2 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    if (GlobalFunctions.blnVAT)
                    {
                        obj = new SlabClass();
                        obj = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.VAT)
                                    .Select(x => new SlabClass { Id = x.id, Name = x.Name, DispPosition = 3 }).Single();
                        m_mvAnoterSlab.Add(obj);
                    }
                    objLib.fnFillCombo(ref cmbCalculationOn, m_mvAnoterSlab, "Name", "id");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnbaleInclusiveBasedOnCalculationBase()
        {
            try
            {
                if (cmbCalculationBase.SelectedValue.ToString2().ToInt32() == (int)ENMVMTBase.TaxableAmount)
                {
                    grpInclusive.Visible = true;
                    return;
                }
                else
                {
                    grpInclusive.Visible = false;
                    return;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowCalculationFormula()
        {
            try
            {
                //**GrossFormula**//
                if (cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.Gross))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgGrossAmount + "= " + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate));
                }
                //**TaxableAmountFormula**//
                else if (cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.TaxableAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgTaxableAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount);
                    return;
                }

                //**NetAmountFormula**//
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + " + " + MessageKeys.MsgExciseDuty);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + " + " + MessageKeys.MsgExciseDuty + " + " + MessageKeys.MsgTax1);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + " + " + MessageKeys.MsgExciseDuty + " + " + MessageKeys.MsgTax1 + " + " + MessageKeys.MsgTax2);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.AdditionalTax && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + "+" + MessageKeys.MsgExciseDuty + "+" + MessageKeys.MsgTax1 + "+" + MessageKeys.MsgTax2 + "+" + MessageKeys.MsgTax3);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + " + " + MessageKeys.MsgExciseDuty + " + " + MessageKeys.MsgTax1);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.NetAmount))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgNetAmount + "= " + "(" + (MessageKeys.MsgQuantity) + " * " + (MessageKeys.MsgRate) + ")" + " - " + MessageKeys.MsgDiscount + " + " + MessageKeys.MsgExciseDuty + " + " + MessageKeys.MsgTax1);
                }

                //**AnotherSlabFormat**//
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue))
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgTax2Value + " + " + MessageKeys.MsgTax1Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                  && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgTax3Value + " + " + MessageKeys.MsgTax1Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3 && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgTax3Value + " + " + MessageKeys.MsgTax2Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.AdditionalTax && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgAdditionalTaxValue + " + " + MessageKeys.MsgTax1Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.AdditionalTax && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgAdditionalTaxValue + " + " + MessageKeys.MsgTax2Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.AdditionalTax && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgAdditionalTaxValue + " + " + MessageKeys.MsgTax3Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgVATValue + " + " + MessageKeys.MsgTax1Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgVATValue + " + " + MessageKeys.MsgTax2Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgVATValue + " + " + MessageKeys.MsgTax3Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX1)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgGSTValue + " + " + MessageKeys.MsgTax1Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX2)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgGSTValue + " + " + MessageKeys.MsgTax2Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.TAX3)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgGSTValue + " + " + MessageKeys.MsgTax3Percentage);
                }
                else if (cmbSlabType.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.GST && cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue)
                 && cmbCalculationOn.SelectedValue.ToString2().ToInt32() == (int)ENMVMTSlabType.VAT)
                {
                    pnlFormat.Visible = true;
                    lblFormula.Text = string.Concat(MessageKeys.MsgGSTValue + " + " + MessageKeys.MsgVATPercentage);
                }
                else
                {
                    pnlFormat.Visible = false;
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
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtRangeFrom.Format = m_NumberFormat;
                txtRangeTo.Format = m_NumberFormat;
                txtValue.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(cmbSlabType, MessageKeys.MsgSlabType);
                tooltip.SetToolTip(chkRangeApplicable, MessageKeys.MsgIsRangeApplicable);
                tooltip.SetToolTip(txtRangeFrom, MessageKeys.MsgRangeFrom);
                tooltip.SetToolTip(txtRangeTo, MessageKeys.MsgRangeTo);
                tooltip.SetToolTip(dtStartDate, MessageKeys.MsgChooseStartingDate);
                tooltip.SetToolTip(dtEndDate, MessageKeys.MsgChooseEndingDate);
                tooltip.SetToolTip(cmbValueType, MessageKeys.MsgChoose+" "+MessageKeys.MsgValueType);
                tooltip.SetToolTip(txtValue, MessageKeys.MsgValue);
                tooltip.SetToolTip(chkInclusive, MessageKeys.MsgEnableIsInclusiveSlab);
                tooltip.SetToolTip(cmbCalculationBase, MessageKeys.MsgCalulationBase);
                tooltip.SetToolTip(cmbCalculationOn,MessageKeys.MsgSelect+" "+MessageKeys.MsgCalculationOn);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void cmbSlabType_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateCalculationBaseAccordingToSlabType();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkRangeApplicable_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkRangeApplicable.Checked == true)
                {
                    txtRangeFrom.Enabled = true;
                    txtRangeTo.Enabled = true;
                    lblRangeFrom.Enabled = true;
                    lblRangeTo.Enabled = true;
                }
                else
                {
                    txtRangeFrom.Enabled = false;
                    txtRangeTo.Enabled = false;
                    lblRangeFrom.Enabled = false;
                    lblRangeTo.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkRangeApplicable_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (chkRangeApplicable.Checked == true)
                {
                    if (e.Shift == false && e.KeyCode == Keys.Return)
                    {
                        txtRangeFrom.Focus();
                    }
                }
                else
                {
                    if (e.Shift == false && e.KeyCode == Keys.Return)
                    {
                        dtStartDate.Focus();
                    }
                    else if (e.Shift == true && e.KeyCode == Keys.Enter)
                    {
                        e.Handled = true;
                        cmbSlabType.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtStartDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    dtEndDate.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dtEndDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    cmbValueType.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAdd_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (grpInclusive.Visible)
                {
                    e.Handled = true;
                    chkInclusive.Focus();
                }
                else if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    cmbCalculationBase.Focus();
                }
                else if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    txtValue.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radLess_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    chkInclusive.Focus();
                }
                else if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    txtValue.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCalculationBase_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                EnbaleInclusiveBasedOnCalculationBase();
                ShowCalculationFormula();
                if (cmbCalculationBase.SelectedValue.ToString2().ToInt32() == ((int)ENMVMTBase.AnotherSlabValue))
                {
                    cmbCalculationOn.Visible = true;
                    lblCalculationOn.Visible = true;
                    PopulateAnotherSlabs();
                }

                else
                {
                    cmbCalculationOn.Visible = false;
                    lblCalculationOn.Visible = false;
                    cmbCalculationOn.SelectedIndex = -1;
                    cmbCalculationOn.DataSource = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCalculationOn_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                ShowCalculationFormula();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCalculationBase_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (cmbCalculationOn.Visible == true && e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    cmbCalculationOn.Focus();
                }
                else if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCalculationOn_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void SlabView_atInitialise()
        {
            try
            {
                objLib = new CommonLibClasses();
                db = atContext.CreateContext();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void SlabView_atAfterInitialise()
        {
            try
            {
                radAdd.Checked = true;
                ShowToolTip();
                LoadSettings();
                PopulateSlabs();
                PopulateSlabTypes();
                txtCode.Focus();
                EnableInclusiveOption();
                EnableRangeBasedonSettings();
                dtStartDate.Value = GlobalFunctions.dtFinancialFromDate;
                dtEndDate.Value = GlobalFunctions.dtFinancialToDate;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            } 
        }
        private void SlabView_atNewClick(object source)
        {
            try
            {
                m_Slab = new Slab();
                db = atContext.CreateContext();
                txtCode.Focus();
                radAdd.Checked = true;
                cmbCalculationOn.Visible = false;
                lblCalculationOn.Visible = false;
                PopulateSlabs();
                PopulateSlabTypes();
                PopulateValueType();
                EnableInclusiveOption();
                EnableRangeBasedonSettings();
                dtStartDate.Value = GlobalFunctions.dtFinancialFromDate;
                dtEndDate.Value = GlobalFunctions.dtFinancialToDate;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool SlabView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cmbSlabType.SelectedValue == null)
                {
                    errProvider.SetError(cmbSlabType, MessageKeys.MsgSlabTypeShouldBeSpecified);
                    cmbSlabType.Focus();
                    return false;
                }
                if (chkRangeApplicable.Checked)
                {
                    if (txtRangeFrom.Text.Trim() == "") { errProvider.SetError(txtRangeFrom, MessageKeys.MsgRangeFrom + " " + MessageKeys.MsgMustBeEntered); txtRangeFrom.Focus(); return false; }
                    if (txtRangeTo.Text.Trim() == "") { errProvider.SetError(txtRangeTo, MessageKeys.MsgRangeTo + " " + MessageKeys.MsgMustBeEntered); txtRangeTo.Focus(); return false; }
                }
                if (cmbValueType.SelectedValue == null)
                {
                    errProvider.SetError(cmbValueType, MessageKeys.MsgValueTypeMustBeSpecified + "  " + MessageKeys.MsgMustBeEntered);
                    cmbValueType.Focus();
                    return false;
                }
                if (txtValue.Text.Trim() == "")
                {
                    errProvider.SetError(txtValue, MessageKeys.MsgValue.GetMsg() + "  " + MessageKeys.MsgMustBeEntered);
                    txtValue.Focus();
                    return false;
                }
                if (cmbCalculationBase.SelectedValue == null)
                {
                    errProvider.SetError(cmbCalculationBase, MessageKeys.MsgChooseTheCalculationBase + "  " + MessageKeys.MsgMustBeEntered);
                    cmbCalculationBase.Focus();
                    return false;
                }
                if (cmbCalculationBase.SelectedValue.ToInt32() == (int)ENMVMTBase.AnotherSlabValue && cmbCalculationOn.SelectedValue == null)
                {
                    errProvider.SetError(cmbCalculationOn, MessageKeys.MsgCalculationOn + " " + MessageKeys.MsgMustBeEntered);
                    cmbCalculationOn.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool SlabView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Slab = new Slab();
                }
                m_Slab.ContextID = iContextID;
                m_Slab.LocationID = GlobalFunctions.LoginLocationID;
                m_Slab.LoginUserID = GlobalFunctions.LoginUserID;
                m_Slab.Code = txtCode.Text;
                m_Slab.Name = txtName.Text;
                if (cmbSlabType.SelectedValue != null)
                {
                    m_Slab.FK_MasterValueSlabType = cmbSlabType.SelectedValue.ToString2().ToInt32();
                }
                m_Slab.isRangeApplicable = chkRangeApplicable.Checked ? 1 : 0;
                m_Slab.RangeFrom = txtRangeFrom.Text.ToDecimal();
                m_Slab.RangeTo = txtRangeTo.Text.ToDecimal();
                m_Slab.StartDate = dtStartDate.Value;
                m_Slab.EndDate = dtEndDate.Value;
                if (cmbValueType.SelectedValue != null)
                {
                    m_Slab.FK_MasterValueValueType = cmbValueType.SelectedValue.ToString().ToInt32();
                }
                m_Slab.Value = txtValue.Text.ToDecimal();
                m_Slab.AddorLess = radAdd.Checked ? 1 : 0;
                m_Slab.isInclusive = chkInclusive.Checked ? 1 : 0;
                if (cmbCalculationBase.SelectedValue != null)
                {
                    m_Slab.FK_MasterValueBase = cmbCalculationBase.SelectedValue.ToString2().ToInt32();
                }
                if (cmbCalculationOn.SelectedValue != null)
                {
                    m_Slab.FK_AnotherSlab = cmbCalculationOn.SelectedValue.ToString2().ToInt32();
                }
                else
                {
                    m_Slab.FK_AnotherSlab = null;
                }
                if (NewRecord)
                {
                    db.Slabs.AddObject(m_Slab);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Slab, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_SlabCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgSlab + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_SlabName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgSlab + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool SlabView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void SlabView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mSlab = m_Slabs.Select(x => new { id = x.id, Code = x.Code, SlabName = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = mSlab;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                m_Slab = db.Slabs.Where(x => x.id == ID).SingleOrDefault();
                if (m_Slab != null)
                {
                    txtCode.Text = m_Slab.Code;
                    txtName.Text = m_Slab.Name;
                    cmbSlabType.SelectedValue = m_Slab.FK_MasterValueSlabType.ToString2().ToInt32();
                    chkRangeApplicable.Checked = m_Slab.isRangeApplicable == 1 ? true : false;
                    txtRangeFrom.Value = m_Slab.RangeFrom.Value;
                    txtRangeTo.Value = m_Slab.RangeTo.Value;
                    dtStartDate.Value = (DateTime)m_Slab.StartDate;
                    dtEndDate.Value = (DateTime)m_Slab.EndDate;
                    cmbValueType.SelectedValue = m_Slab.FK_MasterValueValueType;
                    txtValue.Value = m_Slab.Value.Value;
                    radAdd.Checked = m_Slab.AddorLess == 1 ? true : false;
                    radLess.Checked = m_Slab.AddorLess == 1 ? false : true;
                    chkInclusive.Checked = m_Slab.isInclusive == 1 ? true : false;
                    
                    
                    cmbCalculationBase.SelectedValue = m_Slab.FK_MasterValueBase.ToString2().ToInt32();
                    cmbCalculationOn.SelectedValue = m_Slab.FK_AnotherSlab.ToString2().ToInt32();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool SlabView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mSlab = new { id = 0, Code = "", SlabName = ""};
                    ReLoadData(e.GetSelectedEntity().Cast(mSlab).id);
                    if (cmbCalculationOn.SelectedValue != null)
                    {
                        cmbCalculationOn.Visible = true;
                        lblCalculationOn.Visible = true;
                        return true;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private void SlabView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
                EnableRangeBasedonSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool SlabView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_Slab);
                db.SaveChanges();
                m_Slabs = db.Slabs.ToList();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void SlabView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion

        private void cmbSlabType_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateValueType();
        }
    }
}
