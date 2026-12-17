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
using System.Reflection;
using LocalORM;
using System.IO;
using System.Net.Mail;
using atACC.ANI.Transactions.WAC.SubForms;
namespace atACC.ANI.Transactions
{
    public partial class WeightedAverageCosting : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib;
        WacHDR entWacHdr;
        VoucherHDR entVoucherHdr;
        List<WacDTL> entWacDtls;
        List<WacDTL> entOldWacDtls;
        List<PurchaseAdjustment> entPurchaseAdjustments;
        List<ProductBatch> entProductBatches;
        List<ProductUnit> entProductUnits;
        List<UserType1> entUserType1;
        List<UserType2> entUserType2;
        List<UserType3> entUserType3;
        List<UserType4> entUserType4;
        List<MultiRate> entMultirates;
        List<MaterialReceiptAdjustment> entMaterialReceiptAdjustments;
        List<AccountLedger> entAdjustmentAccounts;
        List<MasterValue> entAddorLess;
        List<WacAdjustment> entWacAdjustment;
        List<WacAdjustment> entOldWacAdjustment;
        string NumberFormat, sQtyFormat;
        bool isPurchase;
        string _strPurchaseID;
        DataTable dtOldPurchaseMappDTL;
        DataTable dtOldPurchaseMappHDR;
        DataTable dtOldMRMappDTL;
        DataTable dtOldMRMappHDR;
        #endregion

        #region Public Properties
        public string strPurchaseID { get; set; }
        #endregion

        #region Constructor
        public WeightedAverageCosting()
        {
            InitializeComponent();
            dgDetails.sGridID = "8648377B-2688-4E93-8EB7-A90DF475AE9A";
            dgDetails.Columns[col_isFixed.Name].Width = 50;
            dgDetails.Columns[col_NewSalesRate.Name].Width = 120;
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            bindWACPurchaseDtl.AddingNew += new AddingNewEventHandler(bindPurchaseDtl_AddingNew);
            ReloadSettings();
            
        }
        void bindPurchaseDtl_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgDetails.Rows.Count == bindWACPurchaseDtl.Count)
            {
                bindWACPurchaseDtl.RemoveAt(bindWACPurchaseDtl.Count - 1);
            }
        }
        #endregion 

        #region Public Methods        
        void LoadPurchase(DataTable dtDTL, DataTable dtHdr, bool _isPurchase)
        {
            int iPdtlID, iHdrID, iSlNo;
            List<DataRow> purchaseHdrList = dtHdr.Select("Selected=1").ToList();
            List<DataRow> purchaseDtlList = dtDTL.Select("Selected=1").ToList();
            int iDtlCount = purchaseDtlList.Count;
            int iPICount = purchaseHdrList.Count;
            if (iDtlCount == 0) { return; }


            isPurchase = _isPurchase;
            if (iPICount == 1)
            {
                iHdrID = purchaseDtlList[0]["hdrid"].ToString().ToInt32();
                LoadHeader(iHdrID, isPurchase);
            }
            else
            {
                ClearHeader();
            }
            

            //Purchase DTLs
            entWacDtls.Clear();
            iSlNo = 0;
            foreach (DataRow drow in purchaseDtlList)
            {
                decimal currQty = drow["CurrentQty"].ToString().ToDecimal();
                decimal currFreeQty = drow["CurrentFreeQty"].ToString().ToDecimal();
                iPdtlID = drow["dtlid"].ToString().ToInt32();

                if (currQty == 0 && currFreeQty == 0)
                {
                    continue;
                }
                iSlNo++;
                WacDTL wacpurdtl = new WacDTL();
                SetWacDTL(wacpurdtl, currQty, currFreeQty, isPurchase, iPdtlID, iSlNo);

                entWacDtls.Add(wacpurdtl);
            }

            #region Adjustments
            List<int> HDRIds = new List<int>();
            foreach (DataRow drow in purchaseHdrList)
            {
                HDRIds.Add(drow["id"].ToString().ToInt32());
            }
            LoadPurchaseAdjustments(isPurchase, HDRIds);
            #endregion

            BindGrid();
            entWacAdjustment = db.WacAdjustments.Where(x => x.FK_WacHDRID == entWacHdr.id).OrderByDescending(x => x.id).ToList();
            entOldWacAdjustment = new List<WacAdjustment>(entWacAdjustment);
            CalcTotalWACAdjustments();
            ReloadGridCombos();
            CalcNetTotal();
            CalcGrandTotal();
        }
        
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            btnLoadPI.Enabled = isPurchase;
            btnLoadMR.Enabled = !isPurchase;
            
            pnlProduct.Enabled = true;
            dgDetails.Enabled = true;

        }
        private void LoadPurchaseAdjustments(bool blnPurchase, List<int> HDRs)
        {
            #region Adjustments
            if (blnPurchase)
            {
                //Puchase Adjustments
                entPurchaseAdjustments.Clear();
                foreach (int iHdrID in HDRs)
                {
                    decimal currentTaxableAmt = entWacDtls.Where(x => x.FK_PurchaseHDRID == iHdrID).Sum(x => x.TaxableAmount).ToDecimal();
                    decimal totalTaxableAmt = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == iHdrID).Sum(x => x.TaxableAmount).ToDecimal();
                    var adj = (from pi in db.PurchaseHDRs
                               join a in db.PurchaseAdjustments on pi.id equals a.FK_PurchaseHDRID
                               where pi.id == iHdrID
                               select new { pi.ExRate, a }).ToList();
                    adj.ForEach(x =>
                    {
                        PurchaseAdjustment adjustment = new PurchaseAdjustment()
                        {
                            FK_MVAddorLess = x.a.FK_MVAddorLess,
                            Value = x.a.Value * x.ExRate * currentTaxableAmt / (totalTaxableAmt * x.ExRate) //Convert to company currency
                        };
                        entPurchaseAdjustments.Add(adjustment);
                    });
                }
                CalcTotalAdjustments();
            }
            else
            {
                //MR Adjustments
                entMaterialReceiptAdjustments.Clear();
                foreach (int iHdrID in HDRs)
                {
                    decimal currentTaxableAmt = entWacDtls.Where(x => x.FK_MaterialReceiptHDRID == iHdrID).Sum(x => x.TaxableAmount).ToDecimal();
                    decimal totalTaxableAmt = db.MaterialReceiptDTLs.Where(x => x.FK_MaterialReceiptHdrID == iHdrID).Sum(x => x.TaxableAmount).ToDecimal();
                    var adj = (from pi in db.MaterialReceiptHDRs
                               join a in db.MaterialReceiptAdjustments on pi.id equals a.FK_MaterialReceiptHDRID
                               where pi.id == iHdrID
                               select new { pi.ExRate, a }).ToList();
                    adj.ForEach(x =>
                    {
                        MaterialReceiptAdjustment adjustment = new MaterialReceiptAdjustment()
                        {
                            FK_MVAddorLess = x.a.FK_MVAddorLess,
                            Value = x.a.Value * x.ExRate * currentTaxableAmt / (totalTaxableAmt * x.ExRate) //Convert to company currency
                        };
                        entMaterialReceiptAdjustments.Add(adjustment);
                    });
                }
                CalcTotalAdjustmentsMR();
            }
            #endregion
        }
        private void SetWacDTL(WacDTL wacDTL,decimal currQty, decimal currFreeQty, bool blnPurchase, int iPdtlID, int iSlNo)
        {
            WACPurchaseMRDTL currDtl;
            if (blnPurchase)
            {
                currDtl = (from pdtl in db.PurchaseDTLs
                           join phdr in db.PurchaseHDRs on pdtl.FK_PurchaseHDRID equals phdr.id
                           join prd in db.Products on pdtl.FK_ProductID equals prd.id
                           where pdtl.id == iPdtlID
                           select new WACPurchaseMRDTL() { pdtl = pdtl, phdr = phdr, prd = prd }).FirstOrDefault();
            }
            else
            {
                currDtl = (from pdtl in db.MaterialReceiptDTLs
                           join phdr in db.MaterialReceiptHDRs on pdtl.FK_MaterialReceiptHdrID equals phdr.id
                           join prd in db.Products on pdtl.FK_ProductID equals prd.id
                           where pdtl.id == iPdtlID
                           select new WACPurchaseMRDTL() { pdtl = pdtl, phdr = phdr, prd = prd }).FirstOrDefault();
            }

            wacDTL.SlNo = iSlNo;
            wacDTL.FK_ProductID = currDtl.pdtl.FK_ProductID;
            wacDTL.ProductCode = currDtl.prd.Code;
            wacDTL.ProductName = currDtl.prd.Name;
            wacDTL.Qty = currQty;
            wacDTL.FreeQty = currFreeQty;
            wacDTL.Rate = currDtl.pdtl.Rate * currDtl.phdr.ExRate;
            wacDTL.MRP = aniHelper.GetDefaultRate(db, currDtl.pdtl.FK_ProductID ?? 0).MRPRate;
            wacDTL.InvoiceAmount = currDtl.pdtl.NetAmount * (currDtl.pdtl.Qty > 0 ? currQty / currDtl.pdtl.Qty : 0) * currDtl.phdr.ExRate;
            wacDTL.FK_BatchID = currDtl.pdtl.FK_BatchID;
            wacDTL.FK_UnitID = currDtl.pdtl.FK_UnitID;
            wacDTL.FK_RateID = currDtl.pdtl.FK_RateID;
            wacDTL.UserType1 = currDtl.pdtl.UserType1;
            wacDTL.UserType2 = currDtl.pdtl.UserType2;
            wacDTL.UserType3 = currDtl.pdtl.UserType3;
            wacDTL.UserType4 = currDtl.pdtl.UserType4;
            wacDTL.FK_PurchaseDTLID = blnPurchase ? currDtl.pdtl.id : wacDTL.FK_PurchaseDTLID;
            wacDTL.FK_PurchaseHDRID = blnPurchase ? currDtl.phdr.id : wacDTL.FK_PurchaseHDRID;
            wacDTL.FK_MaterialReceiptDTLID = !blnPurchase ? currDtl.pdtl.id : wacDTL.FK_MaterialReceiptDTLID;
            wacDTL.FK_MaterialReceiptHDRID = !blnPurchase ? currDtl.phdr.id : wacDTL.FK_MaterialReceiptHDRID;
            wacDTL.TaxableAmount = currDtl.pdtl.TaxableAmount * (currDtl.pdtl.Qty > 0 ? currQty / currDtl.pdtl.Qty : 0) * currDtl.phdr.ExRate;
            wacDTL.TotalDiscount = (currDtl.pdtl.SlabDiscount ?? 0 + currDtl.pdtl.AddnlDiscount ?? 0 + currDtl.pdtl.SpcialDiscount ?? 0) * currDtl.phdr.ExRate;
            wacDTL.TotalTax = (currDtl.pdtl.SGSTAmount + currDtl.pdtl.CGSTAmount + currDtl.pdtl.IGSTAmount + currDtl.pdtl.VATAmount + currDtl.pdtl.ExciseAmount + currDtl.pdtl.Tax1Amount + currDtl.pdtl.Tax2Amount + currDtl.pdtl.Tax3Amount + currDtl.pdtl.AddnlTaxAmount) * currDtl.phdr.ExRate;
            wacDTL.ExRate = currDtl.phdr.ExRate;
            wacDTL.isFixedExpense = wacDTL.isFixedExpense ?? false;
            wacDTL.Amount = currDtl.pdtl.Amount;
        }

        private void LoadHeader(int iHdrID, bool blnIsPurchase)
        {
            string currency = string.Empty;
            string Cuntry = string.Empty;
            string CurShort = string.Empty;
            if (blnIsPurchase)
            {
                PurchaseHDR entPurchaseHdr = db.PurchaseHDRs.Where(x => x.id == iHdrID).SingleOrDefault();
                txtDepo.Text = db.Branches.Where(x => x.id == entPurchaseHdr.FK_DepoBranchID).Select(x => x.Name).FirstOrDefault();
                txtParty.Text = db.AccountLedgers.Where(x => x.id == entPurchaseHdr.FK_CashAccountID).Select(x => x.LedgerName).FirstOrDefault();
                txtPurchaseAccount.Text = db.AccountLedgers.Where(x => x.id == entPurchaseHdr.FK_PurchaseAccountID).Select(x => x.LedgerName).FirstOrDefault();
                CurShort = db.CurrencyHDRs.Where(x => x.id == entPurchaseHdr.FK_CurrencyHdrID).Select(x => x.Code).FirstOrDefault();
                Cuntry = db.CurrencyHDRs.Where(x => x.id == entPurchaseHdr.FK_CurrencyHdrID).Select(x => x.Description).FirstOrDefault();
                currency = Cuntry + "(" + CurShort + ")";
                txtCurrency.Text = currency;
                txtPurchaseType.Text = db.MasterValues.Where(x => x.id == entPurchaseHdr.FK_PurchaseType).Select(x => x.Name).FirstOrDefault();
                txtPurchaseType.Tag = (int)entPurchaseHdr.FK_PurchaseType;
                txtPVoucherNo.Text = entPurchaseHdr.VoucherNo;
                dtPVoucherDate.Value = entPurchaseHdr.VoucherDate.Value;
                txtRemarks.Text = entPurchaseHdr.Remarks;
                dtPartyVoucherDate.Value = entPurchaseHdr.PartyVoucherDate.ToDateTime();
                txtExRate.Value2 = entPurchaseHdr.ExRate.ToDecimal();
                txtDueDays.Value = entPurchaseHdr.DueDays.ToDecimal();
                txtPartyName.Text = entPurchaseHdr.PartysName;
                txtPartyVno.Text = entPurchaseHdr.PartysVno;
                lblAddDiscAmount.Value = entPurchaseHdr.AddnlDiscount.ToDecimal();
                lblAddDiscPerc.Value = entPurchaseHdr.AddnlDiscountPerc.ToDecimal();
            }
            else
            {
                MaterialReceiptHDR entMaterialReceiptHdr = db.MaterialReceiptHDRs.Where(x => x.id == iHdrID).SingleOrDefault();
                txtDepo.Text = db.Branches.Where(x => x.id == entMaterialReceiptHdr.FK_DepoBranchID).Select(x => x.Name).FirstOrDefault();
                txtParty.Text = db.AccountLedgers.Where(x => x.id == entMaterialReceiptHdr.FK_CashAccountID).Select(x => x.LedgerName).FirstOrDefault();
                txtPurchaseAccount.Text = db.AccountLedgers.Where(x => x.id == entMaterialReceiptHdr.FK_PurchaseAccountID).Select(x => x.LedgerName).FirstOrDefault();
                CurShort = db.CurrencyHDRs.Where(x => x.id == entMaterialReceiptHdr.FK_CurrencyHdrID).Select(x => x.Code).FirstOrDefault();
                Cuntry = db.CurrencyHDRs.Where(x => x.id == entMaterialReceiptHdr.FK_CurrencyHdrID).Select(x => x.Description).FirstOrDefault();
                currency = Cuntry + "(" + CurShort + ")";
                txtCurrency.Text = currency;
                txtPurchaseType.Text = db.MasterValues.Where(x => x.id == entMaterialReceiptHdr.FK_PurchaseType).Select(x => x.Name).FirstOrDefault();
                txtPurchaseType.Tag = (int)entMaterialReceiptHdr.FK_PurchaseType;
                txtPVoucherNo.Text = entMaterialReceiptHdr.VoucherNo;
                dtPVoucherDate.Value = entMaterialReceiptHdr.VoucherDate.Value;
                txtRemarks.Text = entMaterialReceiptHdr.Remarks;
                dtPartyVoucherDate.Value = entMaterialReceiptHdr.PartyVoucherDate.ToDateTime();
                txtExRate.Value2 = entMaterialReceiptHdr.ExRate.ToDecimal();
                txtDueDays.Value = entMaterialReceiptHdr.DueDays.ToDecimal();
                txtPartyName.Text = entMaterialReceiptHdr.PartysName;
                txtPartyVno.Text = entMaterialReceiptHdr.PartysVno;
                lblAddDiscAmount.Value = entMaterialReceiptHdr.AddnlDiscount.ToDecimal();
                lblAddDiscPerc.Value = entMaterialReceiptHdr.AddnlDiscountPerc.ToDecimal();
            }
        }

        private void ClearHeader()
        {
            foreach (Control item in pnlHeader3.Controls)
            {
                if (item is TextAreaExt textAreaExt)
                {
                    textAreaExt.Clear();
                }
                if (item is atDateTimePicker dt)
                {
                    dt.Value = DateTime.Now;
                }
            }
        }

        private void CalcProfitMarginTotal()
        {
            if (entWacDtls != null && txtProfitMargin.Value>0)
            {
                txtTotalProfitMargin.Value = entWacDtls.Sum(x => x.ProfitAmount * x.Qty).ToDecimal();
            }
            else
            {
                txtTotalProfitMargin.Value = 0;
            }
        }
        private void UpdateRowwaseAdjustment()
        {

            decimal dmlWacBal = 0M;
            decimal dmlAdjBal = 0M;
            decimal dmlBalAmount = 0M;
            decimal dmlBalQty = 0M;

            CalcFixedBalances(out dmlWacBal, out dmlAdjBal, out dmlBalAmount, out dmlBalQty);

            entWacDtls.ForEach(x =>
            {
                if (!x.isFixedExpense ?? false)
                {
                    UpdateRow(x, dmlWacBal, dmlAdjBal, dmlBalAmount, dmlBalQty);
                }
                CalcRowTotal(x);
            });
            dgDetails.Refresh();
        }

        private void CalcFixedBalances(out decimal dmlWacBal, out decimal dmlAdjBal, out decimal dmlBalAmount, out decimal dmlBalQty)
        {
            decimal dmlWacEdited = 0M;
            decimal dmlAdjEdited = 0M;
            decimal dmlAmount = 0M;
            decimal dmlQty = 0M;
            entWacDtls.ForEach(x =>
            {
                if (x.isFixedExpense ?? false)
                {
                    dmlWacEdited = dmlWacEdited + x.ProAdjustment.ToDecimal();
                    dmlAdjEdited = dmlAdjEdited + x.Adjustment.ToDecimal();
                    dmlAmount = dmlAmount + x.TaxableAmount.ToDecimal();
                    dmlQty = dmlQty + x.Qty.ToDecimal();
                }
            });
            dmlWacBal = txtWACAdjGrossTotal.Value - dmlWacEdited;
            dmlAdjBal = txtAdjustment.Value - dmlAdjEdited;
            dmlBalAmount = entWacDtls.Sum(x => x.TaxableAmount).ToDecimal() - dmlAmount;
            dmlBalQty = entWacDtls.Sum(x => x.Qty).ToDecimal() - dmlQty;
        }

        private void UpdateRow(WacDTL x, decimal dmlWacBal, decimal dmlAdjBal, decimal dmlBalAmount, decimal dmlBalQty)
        {
            if (dmlBalQty != 0 && dmlBalAmount != 0)
            {
                if (rbtQuantity.Checked)
                {
                    x.Adjustment = ((dmlAdjBal / dmlBalQty) * x.Qty);
                    x.ProAdjustment = ((dmlWacBal / dmlBalQty) * x.Qty);
                }
                else
                {
                    x.Adjustment = ((dmlAdjBal / dmlBalAmount) * x.TaxableAmount);
                    x.ProAdjustment = ((dmlWacBal / dmlBalAmount) * x.TaxableAmount);
                }
            }
        }

        private void CalcRowTotal(WacDTL x)
        {
            x.TotalAdjustment = x.Adjustment + x.ProAdjustment;
            x.TotalAmountLC = (x.TaxableAmount) + x.TotalAdjustment;
            x.WAC = x.TotalAmountLC / x.Qty;
            x.ProfitPercentage = txtProfitMargin.Value;
            x.ProfitAmount = x.WAC * x.ProfitPercentage / 100;
            if (x.CurrSalesRate == 0)
            {
                int _ProductID = x.FK_ProductID.ToInt32();
                decimal _CurrentSalesRate = aniHelper.GetDefaultRate(db, _ProductID, x.FK_BatchID, x.FK_UnitID, x.FK_RateID).SalesRate.ToDecimal();
                x.CurrSalesRate = _CurrentSalesRate;
            }
            x.NewSalesRate = x.WAC + x.ProfitAmount;
        }

        private void CalcTotalAdjustments()
        {
            decimal dblAdd = entPurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entPurchaseAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
            lblAdjustmentAmountLC.Value = (dblAdd - dblLess);
        }
        private void CalcTotalWACAdjustments()
        {
            decimal dblAdd = entWacAdjustment.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value * x.ExRate).ToDecimal();
            decimal dblLess = entWacAdjustment.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value * x.ExRate).ToDecimal();
            txtWACAdjGrossTotal.Value = (dblAdd - dblLess);

            decimal dblNetAdd = (entWacAdjustment.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => (x.NetAmount ?? x.Value) * x.ExRate).ToDecimal());
            decimal dblNetLess = entWacAdjustment.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => (x.NetAmount ?? x.Value) * x.ExRate).ToDecimal();
            txtWACAdjustment.Value = dblNetAdd - dblNetLess;
        }
        private void CalcTotalAdjustmentsMR()
        {
            decimal dblAdd = entMaterialReceiptAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dblLess = entMaterialReceiptAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            txtAdjustment.Value = (dblAdd - dblLess);
            lblAdjustmentAmountLC.Value = (dblAdd - dblLess) ;
        }
        private void BindGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                dgDetails.EndEdit();
                bindWACPurchaseDtl.DataSource = null;
                bindWACPurchaseDtl.DataSource = entWacDtls;
                dgDetails.DataSource = bindWACPurchaseDtl;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entWacDtls.Count > 0)
            {
                lblGross.Value = entWacDtls.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entWacDtls.Sum(x => x.Qty).ToDecimal();

                //if (blnUpdateAddDiscAmount)
                //{
                //    lblAddDiscAmount.Value = entWacDtls.Sum(X => X.AddnlDiscount).ToDecimal();
                //}
                lblTotDiscount.Value = (entWacDtls.Sum(x => x.TotalDiscount).ToDecimal());
                //lblTotalTax.lblTax1 = entWacDtls.Sum(x => x.Tax1Amount).ToDecimal();
                //lblTotalTax.lblTax2 = entWacDtls.Sum(x => x.Tax2Amount).ToDecimal();
                //lblTotalTax.lblTax3 = entWacDtls.Sum(x => x.Tax3Amount).ToDecimal();
                //lblTotalTax.lblAddnlTax = entWacDtls.Sum(x => x.AddnlTaxAmount).ToDecimal();
                //lblTotalTax.lblExciseDuty = entWacDtls.Sum(x => x.ExciseAmount).ToDecimal();
                //lblTotalTax.lblVAT = entWacDtls.Sum(x => x.VATAmount).ToDecimal();
                //lblTotalTax.lblCGST = entWacDtls.Sum(x => x.CGSTAmount).ToDecimal();
                //lblTotalTax.lblSGST = entWacDtls.Sum(x => x.SGSTAmount).ToDecimal();
                //lblTotalTax.lblIGST = entWacDtls.Sum(x => x.IGSTAmount).ToDecimal();
                //lblNetTot.Value = entWacDtls.Sum(x => x.NetAmount).ToDecimal();
                lblNetTotalAmountLC.Value = entWacDtls.Sum(x => x.InvoiceAmount).ToDecimal();
                txtTotalTax.Value = (entWacDtls.Sum(x => x.TotalTax).ToDecimal());

            }
        }
        
        private void CalcGrandTotal()
        {
            lblGrandTotal.Value = lblNetTotalAmountLC.Value + lblAdjustmentAmountLC.Value + txtWACAdjustment.Value;
        }
        private void ReloadGridCombos()
        {
            foreach (DataGridViewRow dvRow in dgDetails.Rows)
            {
                WacDTL invDTL = (WacDTL)dvRow.DataBoundItem;
                if (invDTL != null && invDTL.FK_ProductID != null)
                {
                    LoadGridCombosRowWise(dvRow, invDTL.FK_ProductID.toInt32());
                }
            }
        }
        private void LoadGridCombosRowWise(DataGridViewRow _CurrentRow, int _ProductID)
        {
            LoadBatches(_CurrentRow, _ProductID);
            LoadUnits(_CurrentRow, _ProductID);
            LoadUserType1(_CurrentRow, _ProductID);
            LoadUserType2(_CurrentRow, _ProductID);
            LoadUserType3(_CurrentRow, _ProductID);
            LoadUserType4(_CurrentRow, _ProductID);
        }
        private void LoadBatches(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == _ProductID).ToList();
            ProductBatch pbatch = new ProductBatch();
            pbatch.BatchCode = "";
            pbatch.id = 0;
            pbatch.BatchName = GlobalFunctions.strDefaultCaption;
            pbatch.FK_ProductID = _ProductID;
            entProductBatches.Add(pbatch);
            DataGridViewComboBoxCell _Batchcell = (_CurrentRow.Cells[col_Batch.Index] as DataGridViewComboBoxCell);
            _Batchcell.DataSource = entProductBatches; _Batchcell.DisplayMember = "BatchName"; _Batchcell.ValueMember = "id";
        }
        private void LoadUnits(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entProductUnits = db.ProductUnits.Where(x => x.FK_ProductID == _ProductID).ToList();
            DataGridViewComboBoxCell _UnitCell = (_CurrentRow.Cells[col_Unit.Index] as DataGridViewComboBoxCell);
            _UnitCell.DataSource = entProductUnits; _UnitCell.DisplayMember = "Name"; _UnitCell.ValueMember = "id";
        }
        private void LoadUserType1(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entUserType1 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType1).Distinct().Select(x => new UserType1 { Name = x }).ToList();
            DataGridViewComboBoxCell _UserType1Cell = (_CurrentRow.Cells[col_UserType1.Index] as DataGridViewComboBoxCell);
            _UserType1Cell.DataSource = entUserType1; _UserType1Cell.DisplayMember = "Name"; _UserType1Cell.ValueMember = "Name";
        }
        private void LoadUserType2(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entUserType2 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 != null).Select(x => x.UserType2).Distinct().Select(x => new UserType2 { Name = x }).ToList();
            DataGridViewComboBoxCell _UserType2Cell = (_CurrentRow.Cells[col_UserType2.Index] as DataGridViewComboBoxCell);
            _UserType2Cell.DataSource = entUserType2; _UserType2Cell.DisplayMember = "Name"; _UserType2Cell.ValueMember = "Name";
        }
        private void LoadUserType3(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entUserType3 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType3 != null).Select(x => x.UserType3).Distinct().Select(x => new UserType3 { Name = x }).ToList();
            DataGridViewComboBoxCell _UserType3Cell = (_CurrentRow.Cells[col_UserType3.Index] as DataGridViewComboBoxCell);
            _UserType3Cell.DataSource = entUserType3; _UserType3Cell.DisplayMember = "Name"; _UserType3Cell.ValueMember = "Name";

        }
        private void LoadUserType4(DataGridViewRow _CurrentRow, int _ProductID)
        {
            entUserType4 = db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 != null).Select(x => x.UserType4).Distinct().Select(x => new UserType4 { Name = x }).ToList();
            DataGridViewComboBoxCell _UserType4Cell = (_CurrentRow.Cells[col_UserType4.Index] as DataGridViewComboBoxCell);
            _UserType4Cell.DataSource = entUserType4; _UserType4Cell.DisplayMember = "Name"; _UserType4Cell.ValueMember = "Name";
        }
        private void initEntities()
        {
            entWacHdr = new WacHDR();
            entWacDtls = new List<WacDTL>();
            entOldWacDtls = new List<WacDTL>();
            entWacAdjustment = new List<WacAdjustment>();
            entOldWacAdjustment = new List<WacAdjustment>();
            entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entPurchaseAdjustments = new List<PurchaseAdjustment>();
            entMaterialReceiptAdjustments = new List<MaterialReceiptAdjustment>();
            entUserType1 = new List<UserType1>();
            entUserType2 = new List<UserType2>();
            entUserType3 = new List<UserType3>();
            entUserType4 = new List<UserType4>();
            entVoucherHdr = new VoucherHDR();
            lblStatus.Visible = false;
            dtOldPurchaseMappDTL = new DataTable();
            dtOldPurchaseMappHDR = new DataTable();
            dtOldMRMappDTL = new DataTable();
            dtOldMRMappHDR = new DataTable();
            //SaveButton.Visible = EditButton.Visible = true;
        }
        private void ApplyGridStyles()
        {
            try
            {
                col_BCode.DefaultCellStyle.Format = GlobalFunctions.getANIVariable("BarcodeFormat");
                col_Amount.DefaultCellStyle.Format = NumberFormat;
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
                col_FreeQty.DefaultCellStyle.Format = sQtyFormat;
                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_AddnlDiscount.DefaultCellStyle.Format = NumberFormat;
                col_AddnlTaxAmount.DefaultCellStyle.Format = NumberFormat;
                col_CGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_ExciseAmount.DefaultCellStyle.Format = NumberFormat;
                col_IGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclusiveRate.DefaultCellStyle.Format = NumberFormat;
                col_NetAmount.DefaultCellStyle.Format = NumberFormat;
                col_SGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscount.DefaultCellStyle.Format = NumberFormat;
                col_SpcialDiscount.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format = NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format = NumberFormat;
                col_VATAmount.DefaultCellStyle.Format = NumberFormat;
                col_SpcialDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_CGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_IGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_SGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_ExcisePerc.DefaultCellStyle.Format = NumberFormat;
                col_VATPerc.DefaultCellStyle.Format = NumberFormat;
                col_AddnlDiscPerc.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Perc.DefaultCellStyle.Format = NumberFormat;
                col_TotalDiscount.DefaultCellStyle.Format = NumberFormat;
                col_TotalTax.DefaultCellStyle.Format = NumberFormat;
                col_NetAmount_LC.DefaultCellStyle.Format = NumberFormat;
                col_Adjustment.DefaultCellStyle.Format = NumberFormat;
                col_GrandTotal_FC.DefaultCellStyle.Format = NumberFormat;
                col_GrandTotal_LC.DefaultCellStyle.Format = NumberFormat;
                col_WacAdjustment.DefaultCellStyle.Format = NumberFormat;
                col_TotalAdjustment.DefaultCellStyle.Format = NumberFormat;
                col_Wac.DefaultCellStyle.Format = NumberFormat;
                col_ProfitMargin.DefaultCellStyle.Format = NumberFormat;
                col_ProfitAmount.DefaultCellStyle.Format = NumberFormat;
                col_CurrentSalesRate.DefaultCellStyle.Format = NumberFormat;
                col_NewSalesRate.DefaultCellStyle.Format = NumberFormat;
                lblNetTot.Format = NumberFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;
                txtWACAdjustment.Format = NumberFormat;
                txtWACAdjGrossTotal.Format = NumberFormat;
                txtTotalProfitMargin.Format = NumberFormat;
               
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.WAC, 0, 0, svno);
        }
        private void WACHeaderDataAssigning()
        {
            entWacHdr.ContextID = iContextID;
            entWacHdr.LoginUserID=GlobalFunctions.LoginUserID;
            entWacHdr.LocationID = GlobalFunctions.LoginLocationID;
            entWacHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entWacHdr.VoucherNo = txtVoucherNo.Text;
            entWacHdr.WacDate = dtPVoucherDate.Value;
            entWacHdr.ProfitPercentage = txtProfitMargin.Value;
            entWacHdr.TotalProfitAmount = txtTotalProfitMargin.Value;
            entWacHdr.QtyOrAmount = rbtQuantity.Checked ? (int)ENMVWACOn.Qty : (int)ENMVWACOn.Amount;
            entWacHdr.IsPurchase = isPurchase;
        }
        private void ClearEntities()
        {
            entWacHdr = new WacHDR();
            entWacDtls = new List<WacDTL>();
            entOldWacDtls = new List<WacDTL>();
        }
        public override void ReLoadData(string sVNo)
        {
            int _id = db.WacHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        public override void ReLoadData(int WacHeaderID)
        {
            db = atContext.CreateContext();
            entWacHdr = db.WacHDRs.Where(x => x.id == WacHeaderID).SingleOrDefault();
            if (entWacHdr != null)
            {
                NewRecord = false;
                txtVoucherNo.Text = entWacHdr.VoucherNo;
                dtVoucherDate.Value = entWacHdr.WacDate.Value;
                txtProfitMargin.Format = NumberFormat;
                txtProfitMargin.Value = entWacHdr.ProfitPercentage.ToDecimal();
                txtTotalProfitMargin.Value = entWacHdr.TotalProfitAmount.ToDecimal();
                rbtQuantity.Checked = entWacHdr.QtyOrAmount == (int)ENMVWACOn.Qty ? true : false;
                rbtAmount.Checked = entWacHdr.QtyOrAmount == (int)ENMVWACOn.Amount ? true : false;
                isPurchase = entWacHdr.IsPurchase ?? true;

                #region WACDTL
                entWacDtls = db.WacDTLs.Where(x => x.FK_WacHDRID == WacHeaderID).OrderBy(x=> x.SlNo).ToList();
                entOldWacDtls = new List<WacDTL>(entWacDtls);

                int iPICount = isPurchase ?
                    entWacDtls.Select(x => x.FK_PurchaseHDRID).Distinct().Count() :
                    entWacDtls.Select(x => x.FK_MaterialReceiptHDRID).Distinct().Count();
                int? iHdrID = isPurchase ?
                    entWacDtls.Select(x => x.FK_PurchaseHDRID).FirstOrDefault() :
                    entWacDtls.Select(x => x.FK_MaterialReceiptHDRID).FirstOrDefault();
                if (iPICount == 1)
                {
                    LoadHeader(iHdrID ?? 0, isPurchase);
                }
                else
                {
                    ClearHeader();
                }

                //Update PI /MR DTLs
                int iSlNo = 0;
                foreach (WacDTL dtl in entWacDtls)
                {
                    decimal currQty = dtl.Qty.ToDecimal();
                    decimal currFreeQty = dtl.FreeQty.ToDecimal();
                    int iPdtlID = isPurchase? dtl.FK_PurchaseDTLID.Value : dtl.FK_MaterialReceiptDTLID.Value; ; 

                    if (currQty == 0 && currFreeQty == 0)
                    {
                        continue;
                    }

                    iSlNo++;
                    SetWacDTL(dtl, currQty, currFreeQty, isPurchase, iPdtlID, dtl.SlNo ?? iSlNo);
                }

                #endregion
                BindGrid();

                #region Adjustments
                List<int> HDRIds = isPurchase ?
                    entWacDtls.Select(x =>  (x.FK_PurchaseHDRID ?? 0)).Distinct().ToList():
                    entWacDtls.Select(x => (x.FK_MaterialReceiptHDRID ?? 0)).Distinct().ToList();
                LoadPurchaseAdjustments(isPurchase, HDRIds);

                entWacAdjustment = db.WacAdjustments.Where(x => x.FK_WacHDRID == entWacHdr.id).OrderByDescending(x => x.id).ToList();
                entOldWacAdjustment = new List<WacAdjustment>(entWacAdjustment);
                #endregion
                CalcTotalWACAdjustments();
                UpdateRowwaseAdjustment();
                ReloadGridCombos();
                CalcNetTotal();
                CalcGrandTotal();
            }
            else
            {
                NewClick();
            }
                
            
        }
        
        
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.WacHDRs.OrderByDescending(x => x.id)
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        private WacDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    WacDTL purchaseDtl = (WacDTL)dgDetails.CurrentRow.DataBoundItem;
                    return purchaseDtl;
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
        private void ReloadSettings()
        {
            chkUpdateSalesRate.Checked = GlobalFunctions.blnUpdateSalesRateFromWAC;
            chkUpdateWACCost.Checked = GlobalFunctions.blnUpdateWACCostFromWAC;
        }
        public void Clear()
        {
            try
            {
                txtDepo.Text = "";
                lblNetTot.Value = 0;
                lblTotQty.Value = 0;
                lblStatus.Visible = false;
                lblGross.Value = 0;
                lblTotQty.Value = 0;
                lblTotDiscount.Value = 0;
                txtTotalTax.Value = 0;
                lblNetTotalAmountLC.Value = 0;
                lblGrandTotal.Value = 0;
                dtVoucherDate.Value = DateTime.Now;
                entVoucherHdr = new VoucherHDR();
                dtPVoucherDate.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void UpdateSalesRate(WacDTL purchaseDtl)
        {
            try
            {
                int iProductID = purchaseDtl.FK_ProductID.ToInt32();
                decimal dcmCF = 1;
                bool blnIsBaseUnit = true;
                decimal dcmSalesRate = 0 ;
                ProductUnit _productUnit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == purchaseDtl.FK_UnitID).SingleOrDefault();
                if (_productUnit != null)
                {
                    dcmCF = _productUnit.CF.ToDecimal();
                    blnIsBaseUnit = _productUnit.isBaseUnit.toInt32() == 1 ? true : false;
                }
                // Base Rates
                dcmSalesRate = purchaseDtl.NewSalesRate.ToDecimal() / dcmCF;
              
                if (_productUnit != null)
                {
                    // Update Current Unit
                    ProductRates _prateCurrent = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == _productUnit.id && x.FK_RateID == null
                           && x.isDefault == true).SingleOrDefault();
                    if (_prateCurrent != null)
                    {
                        _prateCurrent.SalesRate = purchaseDtl.NewSalesRate;
                        db.ObjectStateManager.ChangeObjectState(_prateCurrent, System.Data.EntityState.Modified);
                    }
                }
                if (blnIsBaseUnit)
                {
                    ProductRates _prate = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == null
                      && x.isDefault == true).SingleOrDefault();
                    if (_prate != null)
                    {
                        _prate.SalesRate = dcmSalesRate;
                        db.ObjectStateManager.ChangeObjectState(_prate, System.Data.EntityState.Modified);
                    }
                }
                if ((!GlobalFunctions.blnUnitWiseRate) || (GlobalFunctions.blnUnitWiseRate && blnIsBaseUnit))
                {
                    ProductRates defaultRate = aniHelper.GetDefaultRate(db, iProductID);
                    if (defaultRate != null)
                    {
                        defaultRate.SalesRate = dcmSalesRate;
                        db.ObjectStateManager.ChangeObjectState(defaultRate, System.Data.EntityState.Modified);
                    }
                }
                if (!GlobalFunctions.blnUnitWiseRate && _productUnit != null)
                {
                    List<ProductRates> entProductRates = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_RateID == null
                      && x.FK_UnitID != null && x.FK_UnitID != _productUnit.id && x.isDefault == true).ToList();
                    if (entProductRates != null)
                    {
                        foreach (ProductRates _rate in entProductRates)
                        {
                            ProductUnit _punit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == _rate.FK_UnitID).SingleOrDefault();
                            if (_punit != null)
                            {
                                decimal dcmUnitRate = dcmSalesRate * _punit.CF.ToDecimal();
                                _rate.SalesRate = dcmUnitRate;
                                db.ObjectStateManager.ChangeObjectState(_rate, System.Data.EntityState.Modified);
                            }
                        }
                    }
                }
                if (GlobalFunctions.blnBatch)
                {
                    ProductRates _pbatch = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == null
                     && x.FK_BatchID == purchaseDtl.FK_BatchID && x.isDefault == true).SingleOrDefault();
                    if (_pbatch != null)
                    {
                        _pbatch.SalesRate = dcmSalesRate;
                        db.ObjectStateManager.ChangeObjectState(_pbatch, System.Data.EntityState.Modified);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Salesrate Updation failed!");
                throw;
            }
        }
        private void UpdateWACCost(WacDTL purchaseDtl)
        {
            try
            {
                int iProductID = purchaseDtl.FK_ProductID.ToInt32();
                decimal dcmCF = 1;
                bool blnIsBaseUnit = true;
                decimal dcmWACCost = 0;
                ProductUnit _productUnit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == purchaseDtl.FK_UnitID).SingleOrDefault();
                if (_productUnit != null)
                {
                    dcmCF = _productUnit.CF.ToDecimal();
                    blnIsBaseUnit = _productUnit.isBaseUnit.toInt32() == 1 ? true : false;
                }
                // Base Rates
                dcmWACCost = purchaseDtl.WAC.ToDecimal() / dcmCF;
                if (_productUnit != null)
                {
                    // Update Current Unit
                    ProductRates _prateCurrent = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == _productUnit.id && x.FK_RateID == null && x.FK_BatchID == null
                           && x.isDefault == true).SingleOrDefault();
                    if (_prateCurrent != null)
                    {
                        _prateCurrent.WACCost = purchaseDtl.WAC;
                        db.ObjectStateManager.ChangeObjectState(_prateCurrent, System.Data.EntityState.Modified);
                    }
                }
                if (blnIsBaseUnit)
                {
                    ProductRates _prate = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == null && x.FK_BatchID == null
                      && x.isDefault == true).SingleOrDefault();
                    if (_prate != null)
                    {
                        _prate.WACCost = dcmWACCost;
                        db.ObjectStateManager.ChangeObjectState(_prate, System.Data.EntityState.Modified);
                    }
                }
                //Update cost to all unit without setting
                //if ((!GlobalFunctions.blnUnitWiseRate) || (GlobalFunctions.blnUnitWiseRate && blnIsBaseUnit))
                {
                    ProductRates defaultRate = aniHelper.GetDefaultRate(db, iProductID);
                    if (defaultRate != null)
                    {
                        defaultRate.WACCost = dcmWACCost;
                        db.ObjectStateManager.ChangeObjectState(defaultRate, System.Data.EntityState.Modified);
                    }
                }
                //Update cost to all unit without setting
                //if (!GlobalFunctions.blnUnitWiseRate && _productUnit != null)
                if (_productUnit != null)
                { 
                    List<ProductRates> entProductRates = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_RateID == null && x.FK_BatchID == null
                      && x.FK_UnitID != null && x.FK_UnitID != _productUnit.id && x.isDefault == true).ToList();
                    if (entProductRates != null)
                    {
                        foreach (ProductRates _rate in entProductRates)
                        {
                            ProductUnit _punit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID && x.id == _rate.FK_UnitID).SingleOrDefault();
                            if (_punit != null)
                            {
                                decimal dcmUnitRate = dcmWACCost * _punit.CF.ToDecimal();
                                _rate.WACCost = dcmUnitRate;
                                db.ObjectStateManager.ChangeObjectState(_rate, System.Data.EntityState.Modified);
                            }
                        }
                    }
                }
                if (GlobalFunctions.blnBatch)
                {
                    ProductRates _pbatch = db.ProductRates.Where(x => x.FK_ProductID == iProductID && x.FK_UnitID == null && x.FK_RateID == null
                     && x.FK_BatchID == purchaseDtl.FK_BatchID && x.isDefault == true).SingleOrDefault();
                    if (_pbatch != null)
                    {
                        _pbatch.SalesRate = dcmWACCost;
                        db.ObjectStateManager.ChangeObjectState(_pbatch, System.Data.EntityState.Modified);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show("WAC Updation failed!");
                throw;
            }
        }
        #endregion

        #region Control Events
        private void btnLoadPI_Click(object sender, EventArgs e)
        {
            atACC.ANI.Transactions.WAC.WACMappingView frm = new WAC.WACMappingView(NumberFormat, ENMVMTTransactionType.Purchase, entWacHdr, dtOldPurchaseMappHDR, dtOldPurchaseMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadPurchase(frm.dtMappDTL, frm.dtMappHDR, true);
                dtOldPurchaseMappHDR = frm.dtMappHDR;
                dtOldPurchaseMappDTL = frm.dtMappDTL;
                UpdateRowwaseAdjustment();
                CalcProfitMarginTotal();
            }
        }
        private void WeightedAverageCosting_atInitialise()
        {
            db = atContext.CreateContext();
            entAdjustmentAccounts = db.AccountLedgers.OrderBy(x => x.LedgerName).ToList();
            entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
            LoadSettings();
            errProvider.Clear();
            lblAddDiscAmount.Format = NumberFormat;
            lblAddDiscPerc.Format = NumberFormat;
            txtDueDays.Format = NumberFormat;
            txtExRate.Format = ANICommon.ExRateFormat;
            txtAdjustment.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            txtTotalTax.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblNetTot.Format = NumberFormat;
            lblNetTotalAmountLC.Format = NumberFormat;
            txtParty.Enabled = false;
            txtDepo.Enabled = false;
            txtPurchaseAccount.Enabled = false;
            txtCurrency.Enabled = false;
            txtPartyVno.Enabled = false;
            dtPartyVoucherDate.Enabled = false;
            txtPartyName.Enabled = false;
            txtExRate.Enabled = false;
            txtDueDays.Enabled = false;
            dtPVoucherDate.Enabled = false;
            txtRemarks.Enabled = false;
            txtPurchaseType.Enabled = false;
            txtAdjustment.Enabled = false;
            txtPVoucherNo.Enabled = false;
            ReloadSettings();
            initEntities();
            ApplyGridStyles();
            GetSeqNo("");
            ShareButton.Visible = true;

            ToolStripMenuItem mnuAutoEditAll = new ToolStripMenuItem();
            mnuAutoEditAll.BackColor = Color.White;
            mnuAutoEditAll.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuAutoEditAll.Text = "Auto Edit All";
            mnuAutoEditAll.Image = Properties.Resources.Import;
            mnuAutoEditAll.Click += (s,e) =>
            {
                if(atMessageBox.Show("Are you sure?", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    Cursor = Cursors.WaitCursor;
                    List<WacHDR> hDRs = db.WacHDRs.ToList();
                    progressBar.Maximum = hDRs.Count;
                    progressBar.Value = 0;
                    progressBar.Left = 5;
                    progressBar.Width = 600;
                    progressBar.Visible = true;
                    foreach (WacHDR item in hDRs)
                    {
                        NewClick();
                        ReLoadData(item.id);
                        WeightedAverageCosting_atSaveClick(null, null);
                        progressBar.Value++;
                        progressBar.Refresh();
                    }
                    Cursor = Cursors.Default;
                    progressBar.Visible = false;
                    atMessageBox.Show("Done");
                    NewClick();
                }
            };
            ShareMenu.Items.Add(mnuAutoEditAll);

        }
        private void btnLoadMR_Click(object sender, EventArgs e)
        {
            atACC.ANI.Transactions.WAC.WACMappingView frm = new WAC.WACMappingView(NumberFormat, ENMVMTTransactionType.MaterialReceipt, entWacHdr, dtOldMRMappHDR, dtOldMRMappDTL);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadPurchase(frm.dtMappDTL, frm.dtMappHDR, false);
                dtOldMRMappHDR = frm.dtMappHDR;
                dtOldMRMappDTL = frm.dtMappDTL;
                UpdateRowwaseAdjustment();
                CalcProfitMarginTotal();
            }
        }
        private void txtProfitMargin_TextChanged(object sender, EventArgs e)
        {
            if (entWacDtls != null)
            {
                entWacDtls.ForEach(x =>
                {
                    x.ProfitPercentage = txtProfitMargin.Value;
                    if (x.ProfitPercentage > 0)
                    {
                        x.ProfitAmount = x.WAC * (x.ProfitPercentage / 100);
                    }
                    else
                    {
                        x.ProfitAmount = 0;
                    }
                    //x.NewSalesRate = x.CurrSalesRate + x.ProfitAmount+ (x.TotalAdjustment/x.Qty);
                    x.NewSalesRate = x.WAC + x.ProfitAmount;
                });
            }
            dgDetails.Refresh();
            CalcProfitMarginTotal();
            CalcGrandTotal();
        }
       
        #endregion      

        #region Form Event
        private void lblAdjustment_Click(object sender, EventArgs e)
        {
            PurchaseAdjustmentView frm = new PurchaseAdjustmentView(entPurchaseAdjustments, NumberFormat, entAdjustmentAccounts, entAddorLess);
            frm.dgAdjustment.Enabled = false;
            frm.btnCancel.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CalcTotalAdjustments();
                CalcProfitMarginTotal();
                CalcGrandTotal();
            }
        }
        private void rbtAmount_CheckedChanged(object sender, EventArgs e)
        {
            if (entWacDtls != null && entWacDtls.Count != 0)
            {
                UpdateRowwaseAdjustment();
            }
        }
        private void WeightedAverageCosting_atAfterInitialise()
        {
            NewClick();
            rbtQuantity.Checked = true;
            ReloadSettings();
            _strPurchaseID = this.strPurchaseID;
            if (GlobalFunctions.blnShowWacAfterPurchase && _strPurchaseID != null)
            {
                int iPurchaseID = _strPurchaseID.ToInt32();
                DataTable dtDTL, dtHdr;
                dtDTL = new DataTable();
                dtHdr = new DataTable();
                
                dtHdr.Columns.Add("id");
                dtHdr.Columns.Add("Selected");
                dtHdr.Rows.Add(iPurchaseID, 1);

                dtDTL.Columns.Add("hdrid");
                dtDTL.Columns.Add("dtlid");
                dtDTL.Columns.Add("CurrentQty");
                dtDTL.Columns.Add("CurrentFreeQty");
                dtDTL.Columns.Add("Selected");
                List<PurchaseDTL> dTLs = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == iPurchaseID).ToList();
                foreach (PurchaseDTL dtl in dTLs)
                {
                    dtDTL.Rows.Add(iPurchaseID, dtl.id, dtl.Qty, dtl.FreeQty, 1);
                }

                LoadPurchase(dtDTL, dtHdr, true);
                UpdateRowwaseAdjustment();
                CalcProfitMarginTotal();
            }
            
        }
        private void btnWACAdjustment_Click(object sender, EventArgs e)
        {
            if (dgDetails.RowCount > 0)
            {
                WAC.SubForms.WACAdjustment frm = new WAC.SubForms.WACAdjustment(entWacAdjustment, NumberFormat, entAdjustmentAccounts, entAddorLess);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    CalcTotalWACAdjustments();                    
                    UpdateRowwaseAdjustment();
                    CalcProfitMarginTotal();
                    CalcGrandTotal();
                }
            }
        }
		private void chkUpdateSalesRate_Click(object sender, EventArgs e)
		{
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.UpdateSalesRateWhileSavingWAC, chkUpdateSalesRate.Checked);
			GlobalFunctions.fnLoadANILocalSettings();
		}

		private void chkUpdateWACCost_Click(object sender, EventArgs e)
		{
			GlobalFunctions.SetLocalSettings((int)ENLocalSettings.UpdateWACCostWhileSaving, chkUpdateWACCost.Checked);
			GlobalFunctions.fnLoadANILocalSettings();
		}
        #endregion

        #region Framework Events
        private void WeightedAverageCosting_atNewClick(object source)
        {
            initEntities();
            entWacDtls = new List<WacDTL>();
            bindWACPurchaseDtl.DataSource = entWacDtls;
            GetSeqNo("");
            rbtQuantity.Checked = true;
            pnlHeader3.Enabled = false;
            ReloadSettings();
            
        }
        private bool WeightedAverageCosting_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                db = atContext.CreateContext();
                GetSeqNo(txtVoucherNo.Text);
            }
            #region SaveandUpdate WacHdr
            WACHeaderDataAssigning();
            if (NewRecord)
            {
                db.WacHDRs.AddObject(entWacHdr);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entWacHdr, System.Data.EntityState.Modified);
            }
            #endregion
            #region SaveAndUpdate WAC Dtls
            var a1 = entOldWacDtls.Select(x => new { id = x.id });
            var a2 = entWacDtls.Select(y => new { id = y.id });
            var deletedItems = a1.Except(a2);
            foreach (var deletedItem in deletedItems)
            {
                WacDTL deltItem = entOldWacDtls.Where(x => x.id == deletedItem.id).First();
                db.WacDTLs.DeleteObject(deltItem);
                entWacDtls.Remove(deltItem);
            }
           
            foreach (WacDTL item in entWacDtls)
            {
                if (item.FK_ProductID != null)
                {
                    item.ContextID = iContextID;
                    item.LoginUserID = GlobalFunctions.LoginUserID;
                    item.LocationID = GlobalFunctions.LoginLocationID;
                    item.FK_WacHDRID = entWacHdr.id;

                    if (chkUpdateSalesRate.Checked)
                    {
                        UpdateSalesRate(item);
                    }
                    if (chkUpdateWACCost.Checked)
                    {
                        UpdateWACCost(item);
                    }

                    //Update WAC Cost of Purchase/Materialreceipt Dtl
                    UpdateWACCostofReference(item);
                    //----

                    if (db.WacDTLs.Where(x => x.id == item.id).ToList().Count == 0)
                    {

                        item.FK_WacHDRID = entWacHdr.id;
                        db.WacDTLs.AddObject(item);

                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                    }
                }
            }
            #endregion
            #region SaveAndUpdate WAC Adjustment
            var b1 = entOldWacAdjustment.Select(x => new { id = x.id });
            var b2 = entWacAdjustment.Select(y => new { id = y.id });
            var dltdAdjItem = b1.Except(b2);
            foreach (var dltditem in dltdAdjItem)
            {
                WacAdjustment wAdjustment = entOldWacAdjustment.Where(x => x.id == dltditem.id).First();
				aniHelper.DeleteVoucher(wAdjustment.FK_VoucherHdrID, ref db);
                db.WacAdjustments.DeleteObject(wAdjustment);				
                entWacAdjustment.Remove(wAdjustment);
            }
            int i = 1;
            foreach (WacAdjustment item in entWacAdjustment)
            {
              
                if (item.FK_AccountID != null)
                {
                    bool blnNewRecord;
                    if (NewRecord)
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                        entVoucherHdr.id = i * -1;
                    }
                    else
                    {
						if(item.FK_VoucherHdrID != null && item.FK_VoucherHdrID != 0)
                        {
							entVoucherHdr = db.VoucherHDRs.Where(x => x.id == item.FK_VoucherHdrID).SingleOrDefault();
                            blnNewRecord = false;
                        }
                        else
                        {
                            entVoucherHdr = new VoucherHDR();
                            entVoucherHdr.id = i * -1;
                            blnNewRecord = true;
                        }
                    }
                    i++;
                    List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
					if(item.FK_CurrencyHDRID == null || item.ExRate == null)
					{
						item.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID; 
						item.ExRate = 1;
					}
                    List<SlabAccountSetting> entSlabAccountSettings = db.SlabAccountSettings.ToList();
                    int iVatAccountID = aniHelper.getAccountIDofVATPurchase(entSlabAccountSettings);

                    aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", item.VoucherDate.Value, (int)item.FK_CurrencyHDRID , item.Value.ToDecimal(), entWacHdr.VoucherNo, "WAC");
                    int iAddOrLessExp = item.FK_MVAddorLess == (int)ENMVAddorLess.Add ? 1:-1;
                    int iAddOrLessParty = item.FK_MVAddorLess == (int)ENMVAddorLess.Add ? -1 : 1;
                    if(item.VATAmount.ToDecimal() > 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iVatAccountID, db.AccountLedgers.Where(x => x.id == item.FK_CashorPartyID).Select(x => x.LedgerName).FirstOrDefault(), item.ExRate.ToDecimal(), (item.VATAmount.ToDecimal() * iAddOrLessExp * item.ExRate.ToDecimal()), item.VATAmount.ToDecimal() * iAddOrLessExp, "", "");
                    aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, item.FK_AccountID.toInt32(), db.AccountLedgers.Where(x => x.id == item.FK_CashorPartyID).Select(x => x.LedgerName).FirstOrDefault(), item.ExRate.ToDecimal(), (item.Value.ToDecimal() * iAddOrLessExp * item.ExRate.ToDecimal()), item.Value.ToDecimal() * iAddOrLessExp,"","");
                    aniHelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, item.FK_CashorPartyID.toInt32(), db.AccountLedgers.Where(x => x.id == item.FK_AccountID).Select(x => x.LedgerName).FirstOrDefault(), item.ExRate.ToDecimal(), ((item.NetAmount ?? item.Value).ToDecimal() * iAddOrLessParty * item.ExRate.ToDecimal()), (item.NetAmount ?? item.Value).ToDecimal() * iAddOrLessParty,"","");
                    List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
                    if (entWacDtls.Count > 0)
                    {
                        int? iPurchaseHDRID = entWacDtls.FirstOrDefault().FK_PurchaseHDRID;
                        if (iPurchaseHDRID != null)
                        {
                            List<PurchaseAnalysisDTL> entPurAnalysisDTL = db.PurchaseAnalysisDTLs.Where(x => x.FK_PurchaseHDRID == iPurchaseHDRID).ToList();
                            entAnalysisDTL = entPurAnalysisDTL.Select(x => new AnalysisDTL
                            {
                                AnalysisType = x.FK_MTAnalysisType,
                                AnalysisValue = x.FK_MVAnalysisValue,
                                Percentage = x.Percentage,
                                Value = x.Value

                            }).ToList();
                        }
                        else
                        {
                            int? iMRHDRID = entWacDtls.FirstOrDefault().FK_MaterialReceiptHDRID;
                            List<MaterialReceiptAnalysisDTL> entMRAnalysisDTL = db.MaterialReceiptAnalysisDTLs.Where(x => x.FK_MaterialReceiptHDRID == iMRHDRID).ToList();
                            entAnalysisDTL = entMRAnalysisDTL.Select(x => new AnalysisDTL
                            {
                                AnalysisType = x.FK_MTAnalysisType,
                                AnalysisValue = x.FK_MVAnalysisValue,
                                Percentage = x.Percentage,
                                Value = x.Value

                            }).ToList();

                        }
                    }
                    aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTL);

					item.FK_WacHDRID = entWacHdr.id;
					item.ContextID = iContextID;
					item.LoginUserID = GlobalFunctions.LoginUserID;
					item.LocationID = GlobalFunctions.LoginLocationID;
					item.FK_VoucherHdrID = entVoucherHdr.id;
					if (db.WacAdjustments.Where(x => x.id == item.id).ToList().Count == 0)
                    {                        
                        db.WacAdjustments.AddObject(item);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                    }

                }
            }
            #endregion
            db.SaveChanges();
            if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
            return true;
        }

        private void UpdateWACCostofReference(WacDTL item)
        {
            BarcodeTransaction barcodeTrans = null;
            if (isPurchase)
            {
                barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.Purchase, item.FK_PurchaseHDRID, item.FK_PurchaseDTLID).SingleOrDefault();
                if (barcodeTrans == null)
                {
                    //Get Called Transaction
                    MaterialReceiptPurchaseMapping mapp = (from mrpimapp in db.MaterialReceiptPurchaseMappings
                                                           where mrpimapp.FK_PurchaseHDRID == item.FK_PurchaseHDRID
                                                           && mrpimapp.FK_PurchaseDTLID == item.FK_PurchaseDTLID
                                                           select mrpimapp).FirstOrDefault();
                    if (mapp != null)
                    {
                        barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.MaterialReceipt, mapp.FK_MaterialReceiptHDRID, mapp.FK_MaterialReceiptDTLID).SingleOrDefault();
                    }
                }
            }
            else
            {
                barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.MaterialReceipt, item.FK_MaterialReceiptHDRID, item.FK_MaterialReceiptDTLID).SingleOrDefault();
                if (barcodeTrans == null)
                {
                    //Get Called Transaction
                    PurchaseMaterialReceiptMapping mapp = (from mrpimapp in db.PurchaseMaterialReceiptMappings
                                                           where mrpimapp.FK_MaterialReceiptHDRID == item.FK_MaterialReceiptHDRID
                                                           && mrpimapp.FK_MaterialReceiptDTLID == item.FK_MaterialReceiptDTLID
                                                           select mrpimapp).FirstOrDefault();
                    if (mapp != null)
                    {
                        barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.Purchase, mapp.FK_PurchaseHDRID, mapp.FK_PurchaseDTLID).SingleOrDefault();
                    }
                }
            }
            if (barcodeTrans != null)
            {
                ProductRates purchaseProdRate = db.ProductRates.Where(x => x.id == barcodeTrans.FK_ProductRateID).SingleOrDefault();
                if (purchaseProdRate != null)
                {
                    purchaseProdRate.WACCost = item.WAC / aniHelper.GetUnitCF(db, purchaseProdRate.FK_ProductID, purchaseProdRate.FK_UnitID);
                    db.ObjectStateManager.ChangeObjectState(purchaseProdRate, System.Data.EntityState.Modified);

                    //Update Stock Receipt Reference Barcode
                    ProductRates refProdRate = (from bt in db.BarcodeTransactions
                                                join pr in db.ProductRates on bt.FK_ProductRateID equals pr.id
                                                where bt.FK_FromProductRateID == purchaseProdRate.id
                                                select pr).FirstOrDefault();
                    if (refProdRate != null)
                    {
                        refProdRate.WACCost = purchaseProdRate.WACCost;
                        db.ObjectStateManager.ChangeObjectState(refProdRate, System.Data.EntityState.Modified);
                    }
                }

            }
        }

        private bool WeightedAverageCosting_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                #region Delete Wac Details
                foreach (WacDTL item in db.WacDTLs.Where(x => x.FK_WacHDRID == entWacHdr.id).ToList())
                {
                    //Update WAC Cost of Purchase/Materialreceipt Dtl
                    BarcodeTransaction barcodeTrans = null;
                    if (isPurchase)
                    {
                        barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.Purchase, item.FK_PurchaseHDRID, item.FK_PurchaseDTLID).SingleOrDefault();
                        if (barcodeTrans == null)
                        {
                            //Get Called Transaction
                            MaterialReceiptPurchaseMapping mapp = (from mrpimapp in db.MaterialReceiptPurchaseMappings
                                                                   where mrpimapp.FK_PurchaseHDRID == item.FK_PurchaseHDRID
                                                                   && mrpimapp.FK_PurchaseDTLID == item.FK_PurchaseDTLID
                                                                   select mrpimapp).FirstOrDefault();
                            if (mapp != null)
                            {
                                barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.MaterialReceipt, mapp.FK_MaterialReceiptHDRID, mapp.FK_MaterialReceiptDTLID).SingleOrDefault();
                            }
                        }
                    }
                    else
                    {
                        barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.MaterialReceipt, item.FK_MaterialReceiptHDRID, item.FK_MaterialReceiptDTLID).SingleOrDefault();
                        if (barcodeTrans == null)
                        {
                            //Get Called Transaction
                            PurchaseMaterialReceiptMapping mapp = (from mrpimapp in db.PurchaseMaterialReceiptMappings
                                                                   where mrpimapp.FK_MaterialReceiptHDRID == item.FK_MaterialReceiptHDRID
                                                                   && mrpimapp.FK_MaterialReceiptDTLID == item.FK_MaterialReceiptDTLID
                                                                   select mrpimapp).FirstOrDefault();
                            if (mapp != null)
                            {
                                barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.Purchase, mapp.FK_PurchaseHDRID, mapp.FK_PurchaseDTLID).SingleOrDefault();
                            }
                        }
                    }
                    if (barcodeTrans != null)
                    {
                        ProductRates purchaseProdRate = db.ProductRates.Where(x => x.id == barcodeTrans.FK_ProductRateID).SingleOrDefault();
                        if (purchaseProdRate != null)
                        {
                            purchaseProdRate.WACCost = null;
                            db.ObjectStateManager.ChangeObjectState(purchaseProdRate, System.Data.EntityState.Modified);
                        }

                    }
                    db.WacDTLs.DeleteObject(item);
                    //----
                }
                #endregion
                #region Delete Wac Header
                db.DeleteObject(entWacHdr);
                #endregion
                #region Delete WAC Adjustment
                foreach (WacAdjustment item in db.WacAdjustments.Where(x=>x.FK_WacHDRID==entWacHdr.id).ToList())
                {
					aniHelper.DeleteVoucher(item.FK_VoucherHdrID, ref db);
                    db.WacAdjustments.DeleteObject(item);					
                }
                 #endregion
				
                db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
               ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
      

        private void WeightedAverageCosting_atAfterDelete(object source)
        {
            NewClick();
        }

        private bool WeightedAverageCosting_atAfterSave(object source)
        {
            initEntities();
            return default(bool);
        }

        private bool WeightedAverageCosting_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                Clear();

                WACSearch entWACSearch = new WACSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entWACSearch).Id);
                AfterOnPopulate();

            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.AfterSearch);
            }
            return true;
        }

        private void WeightedAverageCosting_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.WAC;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.BeforeSearch);
            }
        }
        private bool WeightedAverageCosting_atValidate(object source)
        {
            try
            {
                if (dgDetails.RowCount == 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Validate);
                return false;
            }

        }
        private bool WeightedAverageCosting_atPrint(object source)
        {

            if (entWacHdr.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("WAC", entWacHdr.id, (int)txtPurchaseType.Tag, GlobalFunctions.blnPrintPreview);
            return true;
        }
        #endregion

        #region  Gridview Events
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if(getCurrent() == null) { return; }
            if (dgDetails.CurrentCell.Value == null) { return; }

            if (dgDetails.CurrentCell.OwningColumn.Name == col_WacAdjustment.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Adjustment.Name)
            {
                UpdateRowwaseAdjustment();
                CalcProfitMarginTotal();
                CalcGrandTotal();
            }
        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            //e.Cancel = true;
        }
        #endregion

        private bool WeightedAverageCosting_atEditClick(object source, EditClickEventArgs e)
        {
            if (entWacHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            return true;
        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == col_WacAdjustment.Index || e.ColumnIndex == col_Adjustment.Index)
            {
                WacDTL wacDTL = getCurrent();
                if (wacDTL != null && (wacDTL.isFixedExpense ?? false) == false)
                    e.Cancel = true;
            }
        }

        private void WeightedAverageCosting_Load(object sender, EventArgs e)
        {
            ReloadSettings();
        }
				
       
    }
}
