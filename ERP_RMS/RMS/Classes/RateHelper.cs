using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace RMS
{
    public class RateHelper
    {
        public  void ApplyRates(DataRow newRow)
        {
            int iProductID = newRow["FK_ProductID"].ToString().ToInt32();
            int? iUnitID = newRow["FK_UnitID"] != DBNull.Value ? newRow["FK_UnitID"].ToString().ToInt32() : 0;
            int? iRateID = newRow["FK_RateID"] != DBNull.Value ? newRow["FK_RateID"].ToString().ToInt32() : 0;
            string sql = @"  select SalesRate,MRPRate,MinimumSalesRate from TB_ADM_ProductRates
            where FK_ProductID = " + iProductID;
            if (iUnitID != 0)
            {
                sql = sql + @" and FK_UnitID=" + iUnitID;
            }
            else
            {
                sql = sql + @" and FK_UnitID is null ";
            }
            if (iRateID != 0)
            {
                sql = sql + @" and FK_RateID=" + iRateID;
            }
            else
            {
                sql = sql + @" and FK_RateID is null ";
            }
            sql = sql + @" and FK_BatchID is null ";
            sql = sql + @" and isDefault = 1 ";
            DataTable dtRates = new DataTable();
            dtRates = DbHelper.FillData(sql);
            if (dtRates.Rows.Count > 0)
            {
                newRow["Rate"] = dtRates.Rows[0]["SalesRate"].ToString().ToDecimal();
            }
            else
            {
                newRow["Rate"] = 0;
            }
            newRow["InclusiveRate"] = newRow["Rate"].ToString().ToDecimal();
        }
        #region TaxCalculation
        public void TaxCalculations(DataRow _newRow, bool blnUpdateAddDiscAmount = true, bool blnFromRate = false)
        {
            _newRow["SlabDiscountPerc"] = 0;
            _newRow["SlabDiscount"] = 0;
            _newRow["CGSTPerc"] = 0;
            _newRow["CGSTAmount"] = 0;
            _newRow["SGSTPerc"] = 0;
            _newRow["SGSTAmount"] = 0;
            _newRow["IGSTPerc"] = 0;
            _newRow["IGSTAmount"] = 0;
            _newRow["VATPerc"] = 0;
            _newRow["VATAmount"] = 0;

            _newRow["Tax1Perc"] = 0;
            _newRow["Tax1Amount"] = 0;
            _newRow["FK_Tax1SlabID"] = DBNull.Value;
            
            _newRow["Tax2Perc"] = 0;
            _newRow["Tax2Amount"] = 0;
            _newRow["FK_Tax2SlabID"] = DBNull.Value;
            
            _newRow["Tax3Perc"] = 0;
            _newRow["Tax3Amount"] = 0;
            _newRow["FK_Tax3SlabID"] = DBNull.Value;
            
            _newRow["FK_DiscountSlabID"] = DBNull.Value;
            _newRow["FK_GSTSlabID"] = DBNull.Value;
            _newRow["FK_VatSlabID"] = DBNull.Value;

            string sql = @"select prd.id,slab.AddorLess,slab.FK_AnotherSlab,
            slab.FK_MasterValueBase,slab.FK_MasterValueSlabType
            ,slab.FK_MasterValueValueType,slab.isInclusive
            ,slab.Name,slab.Value from TB_ADM_Slab slab
             inner join TB_ADM_ProductSlab prd on prd.FK_SlabID=slab.id
             where Convert(date,getdate()) between Convert(date,slab.StartDate) and Convert(date,slab.EndDate)
             and prd.FK_ProductID=" + _newRow["FK_ProductID"].ToString().ToInt32() + @"
             and prd.FK_MasterValueTransactionType=" + (int)ENMVMTTransactionType.Sales;
            DataTable dtProductSlabs = new DataTable();
            dtProductSlabs = DbHelper.FillData(sql);
            if (_newRow != null)
            {
                DataRow drowGST = dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.GST)
                    .FirstOrDefault();
                DataRow drowVAT = dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.VAT)
                    .FirstOrDefault();
                DataRow drowDiscount = dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.Discount)
                    .FirstOrDefault();
                DataRow drowTax1= dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.TAX1)
                    .FirstOrDefault();
                DataRow drowTax2 = dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.TAX2)
                    .FirstOrDefault();
                DataRow drowTax3 = dtProductSlabs.AsEnumerable().Where(x => x["FK_MasterValueSlabType"].ToString().ToInt32() == (int)ENMVMTSlabType.TAX3)
                    .FirstOrDefault();

                if (drowGST != null && Common.blnEnableGST)
                {
                    _newRow["FK_GSTSlabID"] = drowGST["id"].ToString().ToInt32();
                }
                if (drowVAT != null && Common.blnEnableVAT) 
                {
                    _newRow["FK_VatSlabID"] = drowVAT["id"].ToString().ToInt32();
                }
                if (drowDiscount != null)
                {
                    _newRow["FK_DiscountSlabID"] = drowDiscount["id"].ToString().ToInt32();
                }
                if(drowTax1!=null && Common.blnEnableTax1)
                {
                    _newRow["FK_Tax1SlabID"] = drowTax1["id"].ToString().ToInt32();
                }
                if (drowTax2 != null && Common.blnEnableTax2)
                {
                    _newRow["FK_Tax2SlabID"] = drowTax2["id"].ToString().ToInt32();
                }
                if (drowTax3 != null && Common.blnEnableTax3)
                {
                    _newRow["FK_Tax3SlabID"] = drowTax3["id"].ToString().ToInt32();
                }
                decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(drowGST, drowVAT, drowDiscount,drowTax1,drowTax2,drowTax3);
                if (blnFromRate == false)
                {
                    if (Properties.Settings.Default.InclusiveRate)
                    {
                        _newRow["Rate"] = (_newRow["InclusiveRate"].ToString().ToDecimal() * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
                    }
                }
                decimal dcmQty = _newRow["Qty"].ToString().ToDecimal();
                decimal dcmRate = _newRow["Rate"].ToString().ToDecimal();
                _newRow["Amount"] = (dcmQty * dcmRate);
                _newRow["GrossAmount"] = (dcmQty * dcmRate);
                _newRow["NetAmount"] = (dcmQty * dcmRate);
                ApplyDiscount(drowDiscount, _newRow);
                ApplySpecialDiscount(_newRow);
                ApplyAdditionalDiscount(_newRow, blnUpdateAddDiscAmount);
                _newRow["TaxableAmount"] = _newRow["NetAmount"].ToString().ToDecimal();
                if (Properties.Settings.Default.DefaultSalesType == (int)ENMVMTSalesType.NonTax)
                {
                    ClearTaxPercentageAndAmount(_newRow);
                }
                else
                {
                    ApplyVAT(drowVAT, _newRow);
                    ApplyGST(drowGST, _newRow, Properties.Settings.Default.DefaultSalesType);
                    ApplyTax1(drowTax1, _newRow);
                    ApplyTax2(drowTax2, _newRow);
                    ApplyTax3(drowTax3, _newRow);
                }
                //#region Inclusive
                if (blnFromRate)
                {
                    if (Properties.Settings.Default.InclusiveRate)
                    {
                        _newRow["InclusiveRate"] = (_newRow["Rate"].ToDecimal() * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
                    }
                }
            }
        }
        private void ApplyGST(DataRow GSTSlab, DataRow purchaseDtl, int? PurchaseSalesType)
        {
            if (GSTSlab == null) { return; }
            if (PurchaseSalesType == null) { return; }
            if (GSTSlab["Value"].ToString().ToDecimal() == 0) { return; }
            if (GSTSlab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                bool? blnInterState = IsInterStateGST(PurchaseSalesType.Value);
                if (blnInterState != null)
                {
                    if (blnInterState.Value)
                    {
                        purchaseDtl["IGSTPerc"] = GSTSlab["Value"].ToString().ToDecimal();
                        ApplyIGST(GSTSlab, purchaseDtl);
                    }
                    else
                    {
                        purchaseDtl["CGSTPerc"] = GSTSlab["Value"].ToString().ToDecimal() / 2;
                        purchaseDtl["SGSTPerc"] = GSTSlab["Value"].ToString().ToDecimal() / 2;
                        ApplyCGSTAndSGST(GSTSlab, purchaseDtl);

                    }
                }
            }
        }
        private void ApplyCGSTAndSGST(DataRow GSTSlab, DataRow purchaseDtl)
        {
            decimal? dcanotherSlabAmount = 0;

            if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
            {
                purchaseDtl["CGSTAmount"] = (purchaseDtl["GrossAmount"].ToString().ToDecimal() * purchaseDtl["CGSTPerc"].ToString().ToDecimal() / 100);
                purchaseDtl["SGSTAmount"] = (purchaseDtl["GrossAmount"].ToString().ToDecimal() * purchaseDtl["SGSTPerc"].ToString().ToDecimal() / 100);
            }
            else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
            {
                purchaseDtl["CGSTAmount"] = (purchaseDtl["TaxableAmount"].ToString().ToDecimal() * purchaseDtl["CGSTPerc"].ToDecimal() / 100);
                purchaseDtl["SGSTAmount"] = (purchaseDtl["TaxableAmount"].ToString().ToDecimal() * purchaseDtl["SGSTPerc"].ToDecimal() / 100);
            }
            else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
            {
                purchaseDtl["CGSTAmount"] = ((purchaseDtl["TaxableAmount"].ToDecimal()) * purchaseDtl["CGSTPerc"].ToDecimal() / 100);
                purchaseDtl["SGSTAmount"] = ((purchaseDtl["TaxableAmount"].ToDecimal()) * purchaseDtl["SGSTPerc"].ToDecimal() / 100);
            }
            else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
            {
                dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab["FK_AnotherSlab"].ToString().ToInt32(), purchaseDtl);
                purchaseDtl["CGSTAmount"] = (dcanotherSlabAmount * purchaseDtl["CGSTPerc"].ToDecimal() / 100);
                purchaseDtl["SGSTAmount"] = (dcanotherSlabAmount * purchaseDtl["SGSTPerc"].ToDecimal() / 100);
            }
            if (GSTSlab["AddorLess"].ToString().ToInt32() == 1)
            {
                purchaseDtl["NetAmount"] = purchaseDtl["NetAmount"].ToDecimal() + (purchaseDtl["CGSTAmount"].ToDecimal() + purchaseDtl["SGSTAmount"].ToDecimal());
            }
            else
            {
                purchaseDtl["NetAmount"] = purchaseDtl["NetAmount"].ToDecimal() - (purchaseDtl["CGSTAmount"].ToDecimal() + purchaseDtl["SGSTAmount"].ToDecimal());
            }
        }
        private void ApplyIGST(DataRow GSTSlab, DataRow purchaseDtl)
        {
            decimal? dcanotherSlabAmount = 0;
            if (GSTSlab["Value"].ToDecimal() == 0) { return; }
            if (GSTSlab["FK_MasterValueValueType"].ToDecimal() == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl["IGSTPerc"] = GSTSlab["Value"].ToDecimal();
                if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl["IGSTAmount"] = (purchaseDtl["GrossAmount"].ToDecimal() * purchaseDtl["IGSTPerc"].ToDecimal() / 100);
                }
                else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl["IGSTAmount"] = (purchaseDtl["TaxableAmount"].ToDecimal() * purchaseDtl["IGSTPerc"].ToDecimal() / 100);
                }
                else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl["IGSTAmount"] = ((purchaseDtl["TaxableAmount"].ToDecimal()) * purchaseDtl["IGSTPerc"].ToDecimal() / 100);
                }
                else if (GSTSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab["FK_AnotherSlab"].ToString().ToInt32(), purchaseDtl);
                    purchaseDtl["IGSTAmount"] = (dcanotherSlabAmount * purchaseDtl["IGSTPerc"].ToDecimal() / 100);
                }
                if (GSTSlab["AddorLess"].ToString().ToInt32() == 1)
                {
                    purchaseDtl["NetAmount"] = purchaseDtl["NetAmount"].ToDecimal() + purchaseDtl["IGSTAmount"].ToDecimal();
                }
                else
                {
                    purchaseDtl["NetAmount"] = purchaseDtl["NetAmount"].ToDecimal() - purchaseDtl["IGSTAmount"].ToDecimal();
                }
            }
        }
        public bool? IsInterStateGST(int PurchaseSalesType)
        {
            if (PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C)
            {
                return true;
            }
            else if (PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C)
            {
                return false;
            }
            else
            {
                return null;
            }
        }
        private void ApplyVAT(DataRow VATSlab, DataRow newRow)
        {
            if (VATSlab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (VATSlab["Value"].ToString().ToDecimal() == 0) { return; }
            if (VATSlab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                newRow["VATPerc"] = VATSlab["Value"].ToString().ToDecimal();
                if (VATSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
                {
                    newRow["VATAmount"] = (newRow["GrossAmount"].ToString().ToDecimal() * newRow["VATPerc"].ToString().ToDecimal() / 100);
                }
                else if (VATSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    newRow["VATAmount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["VATPerc"].ToString().ToDecimal() / 100);
                }
                else if (VATSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    newRow["VATAmount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["VATPerc"].ToString().ToDecimal() / 100);
                }
                else if (VATSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(VATSlab["FK_AnotherSlab"].ToString().ToInt32(), newRow);
                    newRow["VATAmount"] = (dcanotherSlabAmount * newRow["VATPerc"].ToString().ToDecimal() / 100);
                }
                if (VATSlab["AddorLess"].ToString().ToInt32() == 1)
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() + newRow["VATAmount"].ToString().ToDecimal();
                }
                else
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() - newRow["VATAmount"].ToString().ToDecimal();
                }
            }
        }
        private void ApplyTax1(DataRow Tax1Slab, DataRow newRow)
        {
            if (Tax1Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax1Slab["Value"].ToString().ToDecimal() == 0) { return; }
            if (Tax1Slab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                newRow["Tax1Perc"] = Tax1Slab["Value"].ToString().ToDecimal();
                if (Tax1Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
                {
                    newRow["Tax1Amount"] = (newRow["GrossAmount"].ToString().ToDecimal() * newRow["Tax1Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax1Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    newRow["Tax1Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax1Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax1Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    newRow["Tax1Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax1Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax1Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax1Slab["FK_AnotherSlab"].ToString().ToInt32(), newRow);
                    newRow["Tax1Amount"] = (dcanotherSlabAmount * newRow["Tax1Perc"].ToString().ToDecimal() / 100);
                }
                if (Tax1Slab["AddorLess"].ToString().ToInt32() == 1)
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() + newRow["Tax1Amount"].ToString().ToDecimal();
                }
                else
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() - newRow["Tax1Amount"].ToString().ToDecimal();
                }
            }
        }
        private void ApplyTax2(DataRow Tax2Slab, DataRow newRow)
        {
            if (Tax2Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax2Slab["Value"].ToString().ToDecimal() == 0) { return; }
            if (Tax2Slab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                newRow["Tax2Perc"] = Tax2Slab["Value"].ToString().ToDecimal();
                if (Tax2Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
                {
                    newRow["Tax2Amount"] = (newRow["GrossAmount"].ToString().ToDecimal() * newRow["Tax2Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax2Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    newRow["Tax2Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax2Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax2Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    newRow["Tax2Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax2Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax2Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax2Slab["FK_AnotherSlab"].ToString().ToInt32(), newRow);
                    newRow["Tax2Amount"] = (dcanotherSlabAmount * newRow["Tax2Perc"].ToString().ToDecimal() / 100);
                }
                if (Tax2Slab["AddorLess"].ToString().ToInt32() == 1)
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() + newRow["Tax2Amount"].ToString().ToDecimal();
                }
                else
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() - newRow["Tax2Amount"].ToString().ToDecimal();
                }
            }
        }
        private void ApplyTax3(DataRow Tax3Slab, DataRow newRow)
        {
            if (Tax3Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax3Slab["Value"].ToString().ToDecimal() == 0) { return; }
            if (Tax3Slab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                newRow["Tax3Perc"] = Tax3Slab["Value"].ToString().ToDecimal();
                if (Tax3Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)  // Gross
                {
                    newRow["Tax3Amount"] = (newRow["GrossAmount"].ToString().ToDecimal() * newRow["Tax3Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax3Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    newRow["Tax3Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax3Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax3Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    newRow["Tax3Amount"] = (newRow["TaxableAmount"].ToString().ToDecimal() * newRow["Tax3Perc"].ToString().ToDecimal() / 100);
                }
                else if (Tax3Slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax3Slab["FK_AnotherSlab"].ToString().ToInt32(), newRow);
                    newRow["Tax3Amount"] = (dcanotherSlabAmount * newRow["Tax3Perc"].ToString().ToDecimal() / 100);
                }
                if (Tax3Slab["AddorLess"].ToString().ToInt32() == 1)
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() + newRow["Tax3Amount"].ToString().ToDecimal();
                }
                else
                {
                    newRow["NetAmount"] = newRow["NetAmount"].ToString().ToDecimal() - newRow["Tax3Amount"].ToString().ToDecimal();
                }
            }
        }
       
        private decimal? getAnotherSlabAmount(int? slabTypeID, DataRow _newRow)
        {
            decimal? dcAmount = 0;
            switch (slabTypeID)
            {
                case (int)ENMVMTSlabType.TAX1:
                    dcAmount = _newRow["Tax1Amount"].ToString().ToDecimal();
                    break;
                case (int)ENMVMTSlabType.TAX2:
                    dcAmount = _newRow["Tax2Amount"].ToString().ToDecimal();
                    break;
                case (int)ENMVMTSlabType.TAX3:
                    dcAmount = _newRow["Tax3Amount"].ToString().ToDecimal();
                    break;
                case (int)ENMVMTSlabType.VAT:
                    dcAmount = _newRow["VATAmount"].ToString().ToDecimal();
                    break;
            }

            return dcAmount;
        }
        private void ClearTaxPercentageAndAmount(DataRow _newRow)
        {
            _newRow["SlabDiscount"] = 0;
            _newRow["SlabDiscountPerc"] = 0;
          //  _newRow["ExciseAmount"] = 0;
          //  _newRow["ExcisePerc"] = 0;
            _newRow["Tax1Amount"] = 0;
            _newRow["Tax1Perc"] = 0;
            _newRow["Tax2Amount"] = 0;
            _newRow["Tax2Perc"] = 0;
            _newRow["Tax3Amount"] = 0;
            _newRow["Tax3Perc"] = 0;
          //  _newRow["AddnlTaxAmount"] = 0;
          //  _newRow["AddnlTaxPerc"] = 0;
            _newRow["VATAmount"] = 0;
            _newRow["VATPerc"] = 0;
            _newRow["CGSTAmount"] = 0;
            _newRow["CGSTPerc"] = 0;
            _newRow["SGSTAmount"] = 0;
            _newRow["SGSTPerc"] = 0;
            _newRow["IGSTAmount"] = 0;
            _newRow["IGSTPerc"] = 0;

            _newRow["Tax1Perc"] = 0;
            _newRow["Tax1Amount"] = 0;
            _newRow["Tax2Perc"] = 0;
            _newRow["Tax2Amount"] = 0;
            _newRow["Tax3Perc"] = 0;
            _newRow["Tax3Amount"] = 0;


        }
        private void ApplyDiscount(DataRow DiscountSlab, DataRow _newRow)
        {
            if (DiscountSlab == null) { return; }
            if (DiscountSlab["Value"].ToString().ToDecimal() == 0) { return; }
            if (DiscountSlab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.Percentage)
            {
                if (DiscountSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)
                {
                    _newRow["SlabDiscountPerc"] = DiscountSlab["Value"].ToString().ToDecimal();
                    _newRow["SlabDiscount"] = (_newRow["GrossAmount"].ToString().ToDecimal() * _newRow["SlabDiscountPerc"].ToString().ToDecimal() / 100);
                }
                _newRow["NetAmount"] = _newRow["GrossAmount"].ToString().ToDecimal() - _newRow["SlabDiscount"].ToString().ToDecimal();
            }
            else if (DiscountSlab["FK_MasterValueValueType"].ToString().ToInt32() == (int)ENMVMTValueType.FLAT)
            {
                if (DiscountSlab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.Gross)
                {
                    if (_newRow["GrossAmount"].ToString().ToDecimal() != 0)
                    {
                        _newRow["SlabDiscountPerc"] = (DiscountSlab["Value"].ToString().ToDecimal() * 100) / _newRow["GrossAmount"].ToString().ToDecimal();
                    }
                    _newRow["SlabDiscount"] = DiscountSlab["Value"].ToString().ToDecimal() * _newRow["Qty"].ToString().ToDecimal();
                }
                _newRow["NetAmount"] = _newRow["GrossAmount"].ToString().ToDecimal() - _newRow["SlabDiscount"].ToString().ToDecimal();
            }
        }
        private static void ApplySpecialDiscount(DataRow _newRow)
        {
            _newRow["NetAmount"] = _newRow["SpcialDiscount"] == DBNull.Value ? _newRow["NetAmount"].ToString().ToDecimal() :
                _newRow["NetAmount"].ToString().ToDecimal() - _newRow["SpcialDiscount"].ToString().ToDecimal();
        }
        private void ApplyAdditionalDiscount(DataRow _newRow, bool IsUpdateAddlDiscount)
        {
            if (IsUpdateAddlDiscount)
            {
                _newRow["AddnlDiscount"] = _newRow["NetAmount"].ToString().ToDecimal() * (_newRow["AddnlDiscPerc"] == DBNull.Value ? 0 : _newRow["AddnlDiscPerc"].ToString().ToDecimal()) / 100;
            }
            _newRow["NetAmount"] = _newRow["NetAmount"].ToString().ToDecimal() - (_newRow["AddnlDiscount"] == DBNull.Value ? 0 : _newRow["AddnlDiscount"].ToString().ToDecimal());
        }
        private decimal getTotalInclusiveTaxPercentage(params DataRow[] slabs)
        {
            decimal totalPerc = 0;
            foreach (DataRow slab in slabs)
            {
                if (slab != null && slab["isInclusive"].ToString().ToInt32() == 1 && slab["FK_MasterValueBase"].ToString().ToInt32() == (int)ENMVMTBase.TaxableAmount)
                {
                    totalPerc += slab["Value"].ToString().ToDecimal();
                }
            }
            return totalPerc;
        }
       
        #endregion
    }
}
