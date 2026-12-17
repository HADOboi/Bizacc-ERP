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
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class PurchaseSalesPostingView : FormBase
    {

        #region Private Variable
        string NumberFormat;
        ANIHelper aniHelper;
        List<PurchaseSalesPostClass> entPurchaseSalesPosts;
        atACCContextEntities db;
        SalesHDR entSalesHDR;
        VoucherHDR entVoucherHdr;
        bool NewRecord;
        bool blnSanctioningRequired;
        int iCurrencyID, iDefaultCash, iDefaultDepo;
        int iDefaultSalesAccount, iDefaultSalesType;
        ENMVMTTransactionType transType;
        int iContextID;
        int iSalesType;
        #endregion
        #region Constructor
        public PurchaseSalesPostingView()
        {
            InitializeComponent();
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            InitGrid();
            PopulateCombo();
            GetSeqNo("");
            LoadDefaultSettings();
            NewRecord = true;
            blnSanctioningRequired = false;
            transType = ENMVMTTransactionType.Sales;
            iContextID = (int)EnContextID.ANI_Purchase;
            iSalesType = 487;
            lblStatus.Text = "";
        }
        #endregion

        #region Private Methods
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
            
        }
        private void PopulateCombo()
        {
            cmbParty.DataSource = aniHelper.GetPartyAccounts(db);
            cmbParty.DisplayMember = "LedgerName";
            cmbParty.ValueMember = "id";
        }
        private bool ValidateData()
        {
            if(iDefaultSalesAccount == 0)
            {
                atMessageBox.Show("Default Sales Account must be set.");
                return false;
            }
            if (iDefaultDepo == 0)
            {
                atMessageBox.Show("Default Depot must be set.");
                return false;
            }
            return true;
        }
        private void PopulateVouchers()
        {
            this.Cursor = Cursors.WaitCursor;
            int iPartyID = 0;
            if (!chkallparty.Checked)
            {
                if (cmbParty.SelectedValue == null)
                {
                    atMessageBox.Show( MessageKeys.MsgPartyMustBeSelected);
                    return;
                }
                iPartyID = cmbParty.SelectedValue.ToString().ToInt32();
            }
            else
            {
                iPartyID = 0;
            }
            db = atContext.CreateContext();
            entPurchaseSalesPosts = (from psd in db.PurchaseSalesDataMappings
                                     join pd in db.PurchaseDTLs on psd.FK_PurchaseDTLID equals pd.id
                                     join ph in db.PurchaseHDRs on psd.FK_PurchaseHDRID equals ph.id
                                     join p in db.Products on pd.FK_ProductID equals p.id
                                     join a in db.AccountLedgers on psd.FK_AccountID equals a.id
                                     join s in db.AccountLedgers on ph.FK_CashAccountID equals s.id
                                     where (iPartyID != 0 ? (psd.FK_AccountID == iPartyID) : true)
                                     && psd.FK_SalesHDRID == null
                                     orderby ph.id, pd.SlNo
                                     select new PurchaseSalesPostClass()
                                     {
                                         id = psd.id,
                                         AccountName = a.LedgerName,
                                         FK_AccountID = a.id,
                                         ProductName = p.Name,
                                         Qty = psd.Qty,
                                         MultiQty = psd.MultiQty,
                                         Rate = psd.Rate,
                                         Amount = psd.Amount,
                                         Supplier = s.LedgerName,
                                         VoucherNo = ph.VoucherNo,
                                         VoucherDate = ph.VoucherDate
                                     }).ToList();
            BindGrid();
            lblTotal.Value = entPurchaseSalesPosts.Sum(x => x.Amount).ToDecimal();
            this.Cursor = Cursors.Arrow;
            if(entPurchaseSalesPosts.Count == 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
            }
        }
        private void GetSeqNo(string sVno)
        {
            int iSalesTypeID = 0;
            int iDepoID = iDefaultDepo;
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Sales, iSalesTypeID, iDepoID, sVno, GlobalFunctions.CurrentFiscalPeriodID);

        }
        private void SalesHDRDataAssigning(int iPartyID, DateTime dtVoucherDate, decimal dcGrandTotal)
        {
            entSalesHDR.ContextID = (int)EnContextID.ANI_Purchase;
            entSalesHDR.LocationID = GlobalFunctions.LoginLocationID;
            entSalesHDR.LoginUserID = GlobalFunctions.LoginUserID;
            entSalesHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entSalesHDR.VoucherNo = txtVoucherNo.Text;
            entSalesHDR.VoucherDate = dtVoucherDate;
            entSalesHDR.RecordStatus = false;

            entSalesHDR.FK_DepoBranchID = iDefaultDepo;
            entSalesHDR.GrandTotal = dcGrandTotal;
            entSalesHDR.AddnlRoundoff = 0;
            entSalesHDR.FK_CashAccountID = iPartyID;

            entSalesHDR.FK_SalesType = iSalesType;
            entSalesHDR.FK_SalesAccountID = iDefaultSalesAccount;
            entSalesHDR.FK_CurrencyHdrID = iCurrencyID;
            entSalesHDR.ExRate = 1;
            entSalesHDR.DueDays = 0;
            entSalesHDR.PartysName = "";
            entSalesHDR.AddnlDiscount = 0;
            entSalesHDR.AddnlDiscountPerc = 0;
            entSalesHDR.CashOrCredit =  true;
            entSalesHDR.FK_SalesmanID = null;
            entSalesHDR.FK_AgentID = null;
            entSalesHDR.FK_DoctorID = null;
            entSalesHDR.MobileNumber = "";
            entSalesHDR.CardNumber = "";
        }
        private void PostVoucher(int iPartyID, DateTime dtVoucherDate, decimal dcGrandTotal, List<SalesDTL> salesDTLs)
        {
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            int iPartyAccountID = iPartyID;
            bool blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            bool blnNewRecord;
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entSalesHDR.FK_VoucherHdrID != null && entSalesHDR.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalesHDR.FK_VoucherHdrID).SingleOrDefault();
                    blnNewRecord = false;
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }

            }
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = iPartyID;
            int iSalesAccountID = iDefaultSalesAccount;
            int iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
            int iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
            int iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
            int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
            int iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
            int iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
            int iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);

            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = 0;
            decimal dcmGrandTotal = dcGrandTotal;
            decimal dcExRate = 1;
            decimal dcmPartyAmount;
            dcmPartyAmount = dcGrandTotal;
            string sPartyName = aniHelper.getLedNameFromAccountID(iPartyID);
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate
                , iCurrencyID, dcGrandTotal, txtVoucherNo.Text, "SI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate), dcmPartyAmount, "", entSalesHDR.Remarks);
            //Debit Gross Amount to Sales Account
            decimal dcGrossAmt = salesDTLs.Sum(x => x.Amount).ToDecimal();
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, sPartyName, dcExRate, (dcGrossAmt * dcExRate) * (-1), dcGrossAmt * (-1), "", entSalesHDR.Remarks);
            // Round off Posting
            if (dcTotalRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, sPartyName, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff, "", entSalesHDR.Remarks);
            //Debit Vat
            decimal dcVATAmt = salesDTLs.Sum(x => x.VATAmount).ToDecimal();
            if (dcVATAmt != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sPartyName, dcExRate, (dcVATAmt * dcExRate) * (-1), dcVATAmt * (-1), "", entSalesHDR.Remarks);
            
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            

            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTLs);

            
        }
        private bool PostSale(int iPartyID,DateTime dtVoucherDate, List<SalesDTL> salesDTLs)
        {
            try
            {
                entSalesHDR = db.SalesHDRs.Where(x => x.FK_CashAccountID == iPartyID
                    && EntityFunctions.TruncateTime(x.VoucherDate) == dtVoucherDate).FirstOrDefault();
                
                if (entSalesHDR == null)
                {
                    NewRecord = true;
                    GetSeqNo(txtVoucherNo.Text);
                    entSalesHDR = new SalesHDR();
                }
                else
                {
                    NewRecord = false;
                    txtVoucherNo.Text = entSalesHDR.VoucherNo;
                    List<SalesDTL> entOldSalesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                    int iSlNo = entOldSalesDTLs.Count();
                    salesDTLs.ForEach(x =>
                    {
                        x.SlNo = ++iSlNo;
                        entOldSalesDTLs.Add(x);
                    });
                    salesDTLs = entOldSalesDTLs;
                }
                decimal dcGrandTotal = salesDTLs.Sum(x => x.NetAmount).ToDecimal();
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entSalesHDR.Sanctioned = true;
                    PostVoucher(iPartyID, dtVoucherDate, dcGrandTotal, salesDTLs);
                    entSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entSalesHDR.Sanctioned = false;
                    if (entSalesHDR.FK_VoucherHdrID != null && entSalesHDR.FK_VoucherHdrID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_VoucherHdrID, ref db);
                        entSalesHDR.FK_VoucherHdrID = null;
                    }
                    if (entSalesHDR.FK_PaymentVoucherHDRID != null && entSalesHDR.FK_PaymentVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
                        entSalesHDR.FK_PaymentVoucherHDRID = null;
                    }
                    if (entSalesHDR.FK_AgentCommissionVoucherHDRID != null && entSalesHDR.FK_AgentCommissionVoucherHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
                        entSalesHDR.FK_AgentCommissionVoucherHDRID = null;
                    }
                    if (entSalesHDR.FK_AgentCommissionPaymentHDRID != null && entSalesHDR.FK_AgentCommissionPaymentHDRID != 0)
                    {
                        aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
                        entSalesHDR.FK_AgentCommissionPaymentHDRID = null;
                    }
                }
                #endregion
                #region Saving Sales Invoice  Hdr Entity
                SalesHDRDataAssigning(iPartyID, dtVoucherDate, dcGrandTotal);
                if (NewRecord)
                {
                    db.SalesHDRs.AddObject(entSalesHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesHDR, System.Data.EntityState.Modified);
                }
                #endregion

                #region Removing Deleted Grid Items
                //var a1 = entOldSalesDTLs.Select(x => new { id = x.id });
                //var a2 = entSalesDTLs.Select(y => new { id = y.id });
                //var deletedItems = a1.Except(a2);
                //foreach (var deletedItem in deletedItems)
                //{
                //    SalesDTL delItem = entOldSalesDTLs.Where(x => x.id == deletedItem.id).First();
                //    db.SalesDTLs.DeleteObject(delItem);
                //    entSalesDTLs.Remove(delItem);
                //    aniHelper.DeleteInventory(ref db, transType, entSalesHDR, delItem);
                //    if (GlobalFunctions.blnAutoBundleCreation)
                //    {
                //        bundlingClass.DeleteBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, delItem);
                //    }
                //}
                #endregion
                #region Removing Grid Items of Adjustment
                //var ad1 = entOldSalesAdjustments.Select(x => new { id = x.id });
                //var ad2 = entSalesAdjustments.Select(y => new { id = y.id });
                //var adjdeletedItems = ad1.Except(ad2);
                //foreach (var addeletedItem in adjdeletedItems)
                //{
                //    SalesAdjustment addelItem = entOldSalesAdjustments.Where(x => x.id == addeletedItem.id).First();
                //    db.SalesAdjustments.DeleteObject(addelItem);
                //    entSalesAdjustments.Remove(addelItem);
                //}
                #endregion
                #region Removing Grid Items of Analysis
                //var an1 = entOldSalesAnalysisDTLs.Select(x => new { id = x.id });
                //var an2 = entSalesAnalysisDTLs.Select(y => new { id = y.id });
                //var andeletedItems = an1.Except(an2);
                //foreach (var andeletedItem in andeletedItems)
                //{
                //    SalesAnalysisDTL andelItem = entOldSalesAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
                //    db.SalesAnalysisDTLs.DeleteObject(andelItem);
                //    entSalesAnalysisDTLs.Remove(andelItem);
                //}
                #endregion
                #region Removing Deleted Payments
                //var p1 = entOldSalesPayments.Select(x => new { id = x.id });
                //var p2 = entSalesPayments.Select(y => new { id = y.id });
                //var deletedpayments = p1.Except(p2);
                //foreach (var deletedItem in deletedpayments)
                //{
                //    SalesPayment delItPay = entOldSalesPayments.Where(x => x.id == deletedItem.id).First();
                //    db.SalesPayments.DeleteObject(delItPay);
                //}
                #endregion
                #region Adding or Updating SalesDTLs
                int iID = 0;
                foreach (SalesDTL salesDTL in salesDTLs)
                {
                    if (salesDTL.FK_ProductID != null)
                    {

                        salesDTL.FK_SalesHDRID = entSalesHDR.id;
                        salesDTL.ContextID = (int)EnContextID.ANI_Purchase;
                        salesDTL.LocationID = GlobalFunctions.LoginLocationID;
                        salesDTL.LoginUserID = GlobalFunctions.LoginUserID;
                        if (salesDTL.FK_RateID == 0)
                        {
                            salesDTL.FK_RateID = null;
                        }
                        if (salesDTL.FK_BatchID == 0)
                        {
                            salesDTL.FK_BatchID = null;
                        }

                        if (db.SalesDTLs.Where(x => x.id == salesDTL.id).ToList().Count == 0)
                        {

                            db.SalesDTLs.AddObject(salesDTL);
                            aniHelper.SaveInventory(ref db, transType, entSalesHDR, salesDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(salesDTL, System.Data.EntityState.Modified);
                            aniHelper.UpdateInventory(ref db, transType, entSalesHDR, salesDTL);
                        }

                        PurchaseSalesDataMapping purchaseSalesDataMapping = db.PurchaseSalesDataMappings
                            .Where(x => x.id == salesDTL.PurchaseSalesDataID).FirstOrDefault();
                        if(purchaseSalesDataMapping != null)
                        {
                            if (salesDTL.id == 0) salesDTL.id = int.MinValue + iID++;
                            purchaseSalesDataMapping.FK_SalesHDRID = entSalesHDR.id;
                            purchaseSalesDataMapping.FK_SalesDTLID = salesDTL.id;
                            db.ObjectStateManager.ChangeObjectState(purchaseSalesDataMapping, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                #region Serial Number Validation
                //if (GlobalFunctions.blnSerialNumberTracking)
                //{
                //    List<GridData> _griddata = entSalesDTLs.Select(x => new GridData
                //    {
                //        FK_ProductID = x.FK_ProductID,
                //        SlNo = x.SlNo,
                //        ProductName = x.ProductName,
                //        SerialNumbers = x.SerialNumbers,
                //        TransactionID = entSalesHDR.id,
                //        TransactionDTLID = x.id,
                //        Qty = x.Qty,
                //        FQty = x.FreeQty
                //    }
                //    ).ToList();
                //    foreach (SalesDTL salesDTL in bindSalesDTL.List)
                //    {
                //        if (salesDTL.FK_ProductID != null && salesDTL.DeliveryNoteDTLID == null)
                //        {
                //            SerialHelper.isDuplicateSerialNumberInCurrentVoucher(_griddata, ENMVMTTransactionType.Sales);
                //        }
                //    }
                //}
                #endregion
                #region Adding or Updating of Adjustment
                //foreach (SalesAdjustment adjustmentDtl in entSalesAdjustments)
                //{
                //    adjustmentDtl.FK_SalesHDRID = entSalesHDR.id;
                //    adjustmentDtl.ContextID = iContextID;
                //    adjustmentDtl.LocationID = GlobalFunctions.LoginLocationID;
                //    adjustmentDtl.LoginUserID = GlobalFunctions.LoginUserID;
                //    if (db.SalesAdjustments.Where(x => x.id == adjustmentDtl.id).ToList().Count == 0)
                //    {
                //        db.SalesAdjustments.AddObject(adjustmentDtl);
                //    }
                //    else
                //    {
                //        db.ObjectStateManager.ChangeObjectState(adjustmentDtl, System.Data.EntityState.Modified);
                //    }
                //}
                #endregion
                #region Adding or Updating of Analysis
                //foreach (SalesAnalysisDTL anlysisdtl in entSalesAnalysisDTLs)
                //{
                //    anlysisdtl.FK_SalesHDRID = entSalesHDR.id;
                //    anlysisdtl.ContextID = iContextID;
                //    anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
                //    anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
                //    if (db.SalesAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
                //    {
                //        db.SalesAnalysisDTLs.AddObject(anlysisdtl);
                //    }
                //    else
                //    {
                //        db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
                //    }
                //}
                #endregion
                #region Adding or Updating Payments
                //foreach (SalesPayment salesPayment in entSalesPayments)
                //{
                //    if (salesPayment.Payment != 0)
                //    {
                //        salesPayment.FK_SalesHDRID = entSalesHDR.id;
                //        if (salesPayment.FK_MVInstrumentTypeID == 0)
                //        {
                //            salesPayment.FK_MVInstrumentTypeID = null;
                //        }
                //        if (db.SalesPayments.Where(x => x.id == salesPayment.id).ToList().Count == 0)
                //        {
                //            db.SalesPayments.AddObject(salesPayment);
                //        }
                //        else
                //        {
                //            db.ObjectStateManager.ChangeObjectState(salesPayment, System.Data.EntityState.Modified);
                //        }
                //    }
                //}
                #endregion
                #region LoyaltyTransactions
                //if (entLoyaltyTransaction != null && GlobalFunctions.blnEnableLoyaltyCard)
                //{
                //    if (db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text && x.VType == "SI"
                //    && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                //    ).Any())
                //    {
                //        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_SalesInvoice;
                //        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                //        db.ObjectStateManager.ChangeObjectState(entLoyaltyTransaction, System.Data.EntityState.Modified);
                //    }
                //    else
                //    {
                //        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                //        entLoyaltyTransaction.VNo = txtVoucherNo.Text;
                //        entLoyaltyTransaction.VType = "SI";
                //        entLoyaltyTransaction.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                //        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_SalesInvoice;
                //        entLoyaltyTransaction.LocationID = GlobalFunctions.LoginLocationID;
                //        entLoyaltyTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                //        db.LoyaltyTransactions.AddObject(entLoyaltyTransaction);
                //    }
                //}
                #endregion
                #region Discount Voucher
                //if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && ctrlDiscountVoucher.DiscountVoucherID != null)
                //{
                //    entDiscountVoucherTransaction.ContextID = iContextID;
                //    entDiscountVoucherTransaction.LocationID = GlobalFunctions.LoginLocationID;
                //    entDiscountVoucherTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                //    entDiscountVoucherTransaction.FK_TransactionTypeID = (int)ENMVMTTransactionType.Sales;
                //    entDiscountVoucherTransaction.VoucherNo = entSalesHDR.VoucherNo;
                //    entDiscountVoucherTransaction.FK_DiscountVoucherID = ctrlDiscountVoucher.DiscountVoucherID;
                //    entDiscountVoucherTransaction.Value = ctrlDiscountVoucher.Discount * -1;

                //    if (NewRecord || !db.DiscountVoucherTransactions.Any(x => x.id == entDiscountVoucherTransaction.id))
                //    {
                //        db.DiscountVoucherTransactions.AddObject(entDiscountVoucherTransaction);
                //    }
                //    else
                //    {
                //        db.ObjectStateManager.ChangeObjectState(entDiscountVoucherTransaction, System.Data.EntityState.Modified);
                //    }
                //}
                #endregion
                #region Edit Unlock
                //if (!NewRecord)
                //{
                //    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.Sales, entSalesHDR.id);
                //}
                #endregion
                db.SaveChanges();
                aniHelper.UpdatePartyBalanceInTransactionHDR(transType, entSalesHDR.id);
                
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!NewRecord)
                {
                    aniHelper.RevertPreviousQty(ref db, iContextID, entSalesHDR.id, ENMVMTTransactionType.Sales);
                    //foreach (var deletedItem in deletedItems)
                    //{
                    //    aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entSalesHDR.id, deletedItem.id, ENMVMTTransactionType.Sales);
                    //}
                }
                SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Sales, entSalesHDR.id);
                int i = 1;
                foreach (SalesDTL SalesDTL in salesDTLs)
                {
                    if (SalesDTL.FK_ProductID != null)
                    {
                        IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesDTL;
                        aniHelper.CreateNewBarcode(i, ref db, entSalesHDR, inventoryDtl, ENMVMTTransactionType.Sales);
                    }
                    i++;
                }
                db.SaveChanges();
                #endregion

                
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_SalesVoucherNo"))
                    {
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.TypeWiseVoucherSeries) || !GlobalFunctions.GetANISettings((int)ENANISettings.DisableSequenceConfiguration))
                        {
                            int _Type = 0;
                            SalesHDR _sales = db.SalesHDRs.Where(x => x.VoucherNo == txtVoucherNo.Text && x.FK_SalesType != _Type && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
                            if (_sales != null)
                            {
                                atMessageBox.Show(MessageKeys.MsgVoucherNumberAlreadyExistsInAnotherType);
                                return false;
                            }
                        }
                        return PostSale(iPartyID, dtVoucherDate, salesDTLs);
                    }
                    
                }
                throw updEx;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                throw ex;
            }
        }
        private void InitGrid()
        {
            col_Qty.DefaultCellStyle.Format = NumberFormat;
            col_MultiQty.DefaultCellStyle.Format = "N2";
            col_Rate.DefaultCellStyle.Format = NumberFormat;

            col_Amount.DefaultCellStyle.Format = NumberFormat;
            
        }
        
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            bindHdr.DataSource = null;
            bindHdr.DataSource = entPurchaseSalesPosts;
            dgDetails.DataSource = bindHdr;
        }
        
        
        #endregion
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateData()) { return; }

                this.Cursor = Cursors.WaitCursor;
                List<int> IDs = entPurchaseSalesPosts.Select(x => x.id).ToList();
                var partyIDs = (from psd in db.PurchaseSalesDataMappings
                                join pd in db.PurchaseDTLs on psd.FK_PurchaseDTLID equals pd.id
                                join ph in db.PurchaseHDRs on psd.FK_PurchaseHDRID equals ph.id
                                where IDs.Contains(psd.id)
                                group new { psd, pd, ph } by new { psd.FK_AccountID, VoucherDate = EntityFunctions.TruncateTime(ph.VoucherDate) } into g
                                select new { g.Key.FK_AccountID, g.Key.VoucherDate, Vouchers = g }).ToList();
                
                int iCount = 0;
                foreach (var partyID in partyIDs)
                {
                    lblStatus.Text = (++iCount).ToString() + " / " + partyIDs.Count();
                    lblStatus.Refresh();

                    db = atContext.CreateContext();
                    List<SalesDTL> salesDTLs = new List<SalesDTL>();
                    var dtls = partyID.Vouchers;
                    int iSlNo = 1;
                    foreach (var dtl in dtls)
                    {
                        SalesDTL salesDtl = new SalesDTL()
                        {
                            SlNo = iSlNo++,
                            FK_ProductID = dtl.pd.FK_ProductID,
                            ItemNote = dtl.pd.ItemNote,
                            FK_BatchID = dtl.pd.FK_BatchID,
                            FK_RateID = dtl.pd.FK_RateID,
                            FK_UnitID = dtl.pd.FK_UnitID,
                            Rate = dtl.psd.Rate,
                            Qty = dtl.psd.Qty,
                            MultiQty = dtl.psd.MultiQty,
                            Amount = dtl.psd.Amount,
                            FK_VATSlabID = dtl.pd.FK_VATSlabID,
                            InclusiveRate = (dtl.psd.Rate * (100 + dtl.pd.VATPerc) / 100),
                            PurchaseSalesDataID = dtl.psd.id
                        };
                        aniHelper.TaxCalculations(salesDtl, partyID.VoucherDate.GetValueOrDefault(), db, ENMVMTTransactionType.Sales, null, iSalesType, true);
                        salesDTLs.Add(salesDtl);
                    }
                    PostSale(partyID.FK_AccountID.Value, partyID.VoucherDate.GetValueOrDefault(), salesDTLs);
                }
                this.Cursor = Cursors.Default;
                lblStatus.Text = "";
                atMessageBox.Show(MessageKeys.MsgSavedSucessfully);

                entPurchaseSalesPosts.Clear();
                BindGrid();
            }
            catch(Exception ex)
            {
                this.Cursor = Cursors.Default;
                lblStatus.Text = "";
                ExceptionManager.Process(ex);
            }

            this.DialogResult = DialogResult.OK;
        }
        
        #region Control Events
        
       

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateVouchers();
        }
        #endregion


    }
}
