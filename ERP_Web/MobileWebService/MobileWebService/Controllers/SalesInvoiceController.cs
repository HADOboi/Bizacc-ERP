using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using atACCORM;
using atACC.CommonExtensions;
using atACC.Common;
using System.Data.Objects;

namespace ERPWebAPI.Controllers
{
    public class SalesInvoiceController : ApiController
    {
        public VoucherHDR entVoucherHdr;
        public VoucherHDR entVoucherHdrPayment;
        public List<SalesPayment> entSalesPayments;
        public bool blnPartyUnderCashInHand = false;
        int iContextID = (int)EnContextID.ANI_SalesInvoice;
        ENMVMTTransactionType transType = ENMVMTTransactionType.Sales;

        [Route("api/SalesInvoice/Save")]
        public HttpResponseMessage Post([FromBody] InvoiceHDR invoiceHdr)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                atACCContextEntities db = atContext.CreateContext();
                SalesHDR entSalesHDR;
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRec = false;

                Common.LoadGlobalVariables(db, invoiceHdr.UserID);

                entSalesHDR = db.SalesHDRs.Where(x => x.VANSalesVoucherNo == invoiceHdr.InvoiceID).SingleOrDefault();

                if (entSalesHDR == null) // NewInvoice
                {
                    blnNewRec = true;
                    entSalesHDR = new SalesHDR();
                    entSalesHDR.LocationID = GlobalFunctions.LoginLocationID;
                    entSalesHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entSalesHDR.LoginUserID = invoiceHdr.UserID;
                    if (invoiceHdr.SalesTypeID != 0)
                    {
                        entSalesHDR.FK_SalesType = invoiceHdr.SalesTypeID;
                    }
                    else
                    {
                        entSalesHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                    }
                    entSalesHDR.VoucherNo = Common.GetSeqNo("", entSalesHDR.FK_SalesType.ToInt32(), Common.LogInEmployee.FK_DepotID ?? 0, GlobalFunctions.CurrentFiscalPeriodID,transType);
                    entSalesHDR.VANSalesVoucherNo = invoiceHdr.InvoiceID;
                    entSalesHDR.FK_DepoBranchID = Common.LogInEmployee.FK_DepotID;
                    entSalesHDR.Sanctioned = true;
                    entSalesHDR.ContextID = (int)EnContextID.ANI_Sales;

                }
                else
                {
                    blnNewRec = false;
                    if (invoiceHdr.SalesTypeID != 0)
                    {
                        entSalesHDR.FK_SalesType = invoiceHdr.SalesTypeID;
                    }
                    else
                    {
                        entSalesHDR.FK_SalesType = (int)ENMVMTSalesType.None;
                    }
                }

                entSalesHDR.FK_SalesmanID = Common.LogInEmployee.id;
                SalesHDRDataAssigning(invoiceHdr, entSalesHDR, Common.LogInEmployee, GlobalFunctions.CompanyCurrencyID);
                blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(invoiceHdr.CustomerID.ToInt32());
                entSalesPayments = new List<SalesPayment>();
                if (invoiceHdr.CashReceived > 0 && !blnPartyUnderCashInHand)
                {
                    SalesPayment _cashPay = new SalesPayment();

                    _cashPay.FK_AccountID = (Common.LogInEmployee.FK_CashAccountID != 0 ? Common.LogInEmployee.FK_CashAccountID : (int)ENAccountLedgers.CashAccount_10);
                    _cashPay.FK_SalesHDRID = entSalesHDR.id;
                    _cashPay.LocationID = entSalesHDR.LocationID;
                    _cashPay.Payment = invoiceHdr.CashReceived;
                    _cashPay.isCash = true;
                    entSalesPayments.Add(_cashPay);
                }
                if (invoiceHdr.CardReceived > 0)
                {
                    SalesPayment _cardPay = new SalesPayment();
                    _cardPay.FK_AccountID = Common.LogInEmployee.FK_BankAccountID;
                    _cardPay.FK_SalesHDRID = entSalesHDR.id;
                    _cardPay.LocationID = entSalesHDR.LocationID;
                    _cardPay.isCash = false;
                    _cardPay.InstrumentNo = "111";
                    _cardPay.InstrumentStatus = null;
                    _cardPay.Payment = invoiceHdr.CardReceived;
                    _cardPay.FK_MVInstrumentTypeID = (int)ENMVInstrumentType.CreditCard;
                    _cardPay.FK_MVCardType = (int)ENMVCardTypes.MasterCard;
                    entSalesPayments.Add(_cardPay);
                }

                #region Voucher Posting
                //if (!blnSanctioningRequiredSales)
                {
                    entSalesHDR.Sanctioned = true;
                    PostVoucher(blnNewRec, ref db, entSalesHDR, invoiceHdr, Common.LogInEmployee);
                    entSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    if (entSalesPayments.Count() > 0)
                    {
                        entSalesHDR.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                    }
                }
                //else
                //{
                //    entSalesHDR.Sanctioned = false;
                //}
                #endregion
                if (blnNewRec)
                {
                    db.SalesHDRs.AddObject(entSalesHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entSalesHDR, System.Data.EntityState.Modified);
                }
                // Delete all Payments
                #region Removing Deleted Items
                List<SalesPayment> entOldPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                foreach (var deletePay in entOldPayments)
                {
                    db.SalesPayments.DeleteObject(deletePay);
                }
                #endregion
                #region Adding or Updating Payments
                foreach (SalesPayment salesPayment in entSalesPayments)
                {
                    if (salesPayment.Payment != 0)
                    {
                        salesPayment.FK_SalesHDRID = entSalesHDR.id;
                        if (salesPayment.FK_MVInstrumentTypeID == 0)
                        {
                            salesPayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.SalesPayments.Where(x => x.id == salesPayment.id).ToList().Count == 0)
                        {
                            db.SalesPayments.AddObject(salesPayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(salesPayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                // Delete Old Bill Item
                #region Removing Deleted Items
                List<SalesDTL> entDeletedItems = new List<SalesDTL>();
                List<SalesDTL> entOldSalesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHDR.id).ToList();
                foreach (var deletedItem in entOldSalesDTLs)
                {
                    db.SalesDTLs.DeleteObject(deletedItem);
                    entDeletedItems.Add(deletedItem);
                    aniHelper.DeleteInventory(ref db, ENMVMTTransactionType.Sales, entSalesHDR, deletedItem);
                }
                #endregion
                //---------
                List<SalesDTL> entSalesDTLS = new List<SalesDTL>();
                List<int> iProductIDs = new List<int>();
                int iSlNo = 0;
                foreach (var dtl in invoiceHdr.Items)
                {
                    bool blnNewItem = true;
                    SalesDTL entSalesDTL = new SalesDTL();

                    entSalesDTL.LocationID = entSalesHDR.LocationID;
                    entSalesDTL.FK_SalesHDRID = entSalesHDR.id;
                    entSalesDTL.SlNo = dtl.SlNo;
                    entSalesDTL.FK_ProductID = dtl.ItemID.ToInt32();
                    entSalesDTL.FK_UnitID = dtl.UnitID == 0 ? null : (int?)dtl.UnitID;
                    if (dtl.Rate == 0)
                    {
                        ANIHelper _anihelper = new ANIHelper();
                        ProductRates _prate = _anihelper.GetDefaultRate(db, entSalesDTL.FK_ProductID.ToInt32(), null, entSalesDTL.FK_UnitID, null);
                        if (_prate != null)
                        {
                            entSalesDTL.Rate = _prate.SalesRate;
                        }
                        entSalesDTL.FreeQty = dtl.Qty;
                        entSalesDTL.Qty = 0;
                        entSalesDTL.Amount = 0;

                    }
                    else
                    {
                        entSalesDTL.Rate = dtl.Rate;
                        entSalesDTL.Qty = dtl.Qty;
                        entSalesDTL.FreeQty = 0;
                        entSalesDTL.Amount = entSalesDTL.Rate * entSalesDTL.Qty;
                    }
                    entSalesDTL.SlabDiscountPerc = 0;
                    entSalesDTL.SlabDiscount = 0;
                    entSalesDTL.AddnlDiscount = 0;
                    entSalesDTL.SpcialDiscount = dtl.DiscAmount;
                    entSalesDTL.DiscountPerc = dtl.DiscPercentage;
                    entSalesDTL.TaxableAmount = entSalesDTL.Amount - entSalesDTL.SpcialDiscount;
                    //if (dtl.InclusiveRate != 0)
                    //{
                    //    entSalesDTL.InclusiveRate = dtl.InclusiveRate;
                    //}
                    //else
                    {
                        entSalesDTL.InclusiveRate = dtl.Rate;
                    }

                    Slab _gstslab, _vatSlab, _cessSlab;
                    if (entSalesHDR.FK_SalesType == (int)ENMVMTSalesType.NonTax)
                    {
                        _gstslab = null;
                        _vatSlab = null;
                        _cessSlab = null;
                    }
                    else
                    {
                        _gstslab = Common.GetGSTSlabFromProduct(entSalesDTL.FK_ProductID.Value, ENMVMTTransactionType.Sales);
                        _vatSlab = Common.GetVATSlabFromProduct(entSalesDTL.FK_ProductID.Value, ENMVMTTransactionType.Sales);
                        _cessSlab = Common.GetAdditionalTaxFromProduct(entSalesDTL.FK_ProductID.Value, ENMVMTTransactionType.Sales);
                    }
                    if (_cessSlab != null && dtl.CESSAmount != 0)
                    {
                        entSalesDTL.AddnlTaxAmount = dtl.CESSAmount;
                        entSalesDTL.AddnlTaxPerc = _cessSlab.Value;
                        entSalesDTL.FK_AddnlTaxSlabID = _cessSlab.id;
                    }
                    else
                    {
                        entSalesDTL.AddnlTaxAmount = 0;
                        entSalesDTL.AddnlTaxPerc = 0;
                    }
                    if (_gstslab != null && dtl.GSTAmount != 0)
                    {
                        entSalesDTL.CGSTPerc = _gstslab.Value / 2;
                        entSalesDTL.CGSTAmount = (dtl.GSTAmount / 2);
                        entSalesDTL.SGSTPerc = _gstslab.Value / 2;
                        entSalesDTL.SGSTAmount = entSalesDTL.CGSTAmount;
                        entSalesDTL.FK_GSTSlabID = _gstslab.id;
                    }
                    else
                    {
                        entSalesDTL.CGSTPerc = 0;
                        entSalesDTL.CGSTAmount = 0;
                        entSalesDTL.SGSTPerc = 0;
                        entSalesDTL.SGSTAmount = 0;
                        entSalesDTL.IGSTPerc = 0;
                        entSalesDTL.IGSTAmount = 0;
                    }
                    if (_vatSlab != null && dtl.VATAmount != 0)
                    {
                        entSalesDTL.VATPerc = _vatSlab.Value;
                        entSalesDTL.VATAmount = dtl.VATAmount;
                        entSalesDTL.FK_VATSlabID = _vatSlab.id;
                    }
                    else if (_vatSlab == null && dtl.VATAmount != 0)
                    {
                        throw new Exception("VAT Slab not found for " + dtl.ItemName);
                    }
                    else
                    {
                        entSalesDTL.VATPerc = 0;
                        entSalesDTL.VATAmount = 0;
                    }
                    entSalesDTL.ExcisePerc = 0;
                    entSalesDTL.ExciseAmount = 0;
                    entSalesDTL.Tax1Perc = 0;
                    entSalesDTL.Tax1Amount = 0;
                    entSalesDTL.Tax2Perc = 0;
                    entSalesDTL.Tax2Amount = 0;
                    entSalesDTL.Tax3Perc = 0;
                    entSalesDTL.Tax3Amount = 0;
                    entSalesDTL.NetAmount = entSalesDTL.TaxableAmount + entSalesDTL.AddnlTaxAmount
                            + entSalesDTL.CGSTAmount + entSalesDTL.SGSTAmount + entSalesDTL.VATAmount;
                    entSalesDTL.AddnlDiscPerc = 0;
                    if (blnNewItem)
                    {
                        entSalesDTL.id = int.MinValue + iSlNo++;
                        db.SalesDTLs.AddObject(entSalesDTL);
                        aniHelper.SaveInventory(ref db, ENMVMTTransactionType.Sales, entSalesHDR, entSalesDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entSalesDTL, System.Data.EntityState.Modified);
                        aniHelper.UpdateInventory(ref db, ENMVMTTransactionType.Sales, entSalesHDR, entSalesDTL);
                    }
                    entSalesDTLS.Add(entSalesDTL);
                    iProductIDs.Add(entSalesDTL.FK_ProductID.ToInt32());
                }


                #region Adding or Updating Sales Order Mapping
                //Updating reference
                SalesOrderHDR entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == invoiceHdr.OrderID).SingleOrDefault();
                if (entSalesOrderHDR != null)
                {
                    List<SalesOrderDTL> entSalesOrderDTLs = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
                    var mappDtls = (from od in entSalesOrderDTLs
                                    join id in entSalesDTLS on new { od.SlNo, od.FK_ProductID } equals new { id.SlNo, id.FK_ProductID }
                                    select new { od, id }).ToList();
                    mappDtls.ForEach(x =>
                    {
                        x.id.SalesOrderHDRID = x.od.FK_SalesOrderHDRID;
                        x.id.SalesOrderDTLID = x.od.id;
                    });
                }

                List<OrderSalesMapping> entOrderSalesMappingsOld = db.OrderSalesMappings
                 .Where(x => x.FK_SalesInvoiceHDRID == entSalesHDR.id).ToList();
                // Deleting Old Mappings
                foreach (OrderSalesMapping mapp in entOrderSalesMappingsOld)
                {
                    db.DeleteObject(mapp);
                }
                // Insert New Mappings
                foreach (SalesDTL salesDTL in entSalesDTLS)
                {
                    if (salesDTL.FK_ProductID != null && (salesDTL.SalesOrderDTLID ?? 0) != 0)
                    {
                        OrderSalesMapping NewMapp = new OrderSalesMapping();
                        NewMapp.FK_SalesOrderHDRID = salesDTL.SalesOrderHDRID;
                        NewMapp.FK_SalesOrderDTLID = salesDTL.SalesOrderDTLID;
                        NewMapp.FK_SalesInvoiceHDRID = entSalesHDR.id;
                        NewMapp.FK_SalesInvoiceDTLID = salesDTL.id;
                        NewMapp.LocationID = GlobalFunctions.LoginLocationID;
                        NewMapp.LoginUserID = GlobalFunctions.LoginUserID;
                        db.OrderSalesMappings.AddObject(NewMapp);
                    }
                }
                #endregion
                db.SaveChanges();
                aniHelper.UpdatePartyBalanceInTransactionHDR(ENMVMTTransactionType.Sales, entSalesHDR.id);
                #region Add To Product Rates
                db = atContext.CreateContext();
                if (!blnNewRec)
                {
                    aniHelper.RevertPreviousQty(ref db, (int)EnContextID.ANI_Sales, entSalesHDR.id, ENMVMTTransactionType.Sales);
                    foreach (var deletedItem in entDeletedItems)
                    {
                        aniHelper.DeleteCurrentBarcodeTrans(ref db, (int)EnContextID.ANI_Sales, entSalesHDR.id, deletedItem.id, ENMVMTTransactionType.Sales);
                    }
                }
                int i = 1;
                foreach (SalesDTL SalesDTL in entSalesDTLS)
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
                return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [Route("api/SalesInvoice/Delete")]
        public HttpResponseMessage PostDelete([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                atACCContextEntities db = atContext.CreateContext();
                SalesHDR entSalesHDR = db.SalesHDRs.Where(x => x.VANSalesVoucherNo == search.InvoiceID).SingleOrDefault();
                if (entSalesHDR != null)
                {
                    int hdrid = entSalesHDR.id;
                    
                    ANIHelper aniHelper = new ANIHelper();
                    SerialHelper.DeleteSerialNos(ref db, ENMVMTTransactionType.Sales, entSalesHDR.id);
                    aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.Sales);
                    #region Deleting Order Sales Mapping
                    List<OrderSalesMapping> entOrderSalesMappingsOld = db.OrderSalesMappings
                     .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
                    // Deleting Old Mappings
                    foreach (OrderSalesMapping mapp in entOrderSalesMappingsOld)
                    {
                        db.DeleteObject(mapp);
                    }
                    #endregion
                    #region Deleting Estimation Sales Mapping
                    List<EstimationSalesMapping> entEstimationSalesMappingsOld = db.EstimationSalesMappings
                     .Where(x => x.FK_SalesInvoiceHDRID == hdrid).ToList();
                    // Deleting Old Mappings
                    foreach (EstimationSalesMapping mapp in entEstimationSalesMappingsOld)
                    {
                        db.DeleteObject(mapp);
                    }
                    #endregion
                    #region Deleting DeliveryNote Mapping
                    List<DeliveryNoteSalesMapping> entDeliveryNoteSalesMappingOld = db.DeliveryNoteSalesMappings
                     .Where(x => x.FK_SalesHDRID == hdrid).ToList();
                    // Deleting Old Mappings
                    foreach (DeliveryNoteSalesMapping mapp in entDeliveryNoteSalesMappingOld)
                    {
                        db.DeleteObject(mapp);
                    }
                    #endregion
                    #region Deleting Purchase Mapping
                    List<PurchaseSalesProjectMapping> entPurchaseSalesProjectMappingOld = db.PurchaseSalesProjectMappings
                     .Where(x => x.FK_SalesHDRID == hdrid).ToList();
                    // Deleting Old Mappings
                    foreach (PurchaseSalesProjectMapping mapp in entPurchaseSalesProjectMappingOld)
                    {
                        db.DeleteObject(mapp);
                    }
                    #endregion
                    List<SalesDTL> entSalesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == hdrid).ToList();
                    foreach (SalesDTL SalesDTL in entSalesDTLs)
                    {
                        if (SalesDTL.FK_ProductID != null)
                        {
                            //UpdatePurchaseSalesDataMapping(SalesDTL);
                            db.SalesDTLs.DeleteObject(SalesDTL);
                            aniHelper.DeleteInventory(ref db, transType, entSalesHDR, SalesDTL);
                            //if (GlobalFunctions.blnAutoBundleCreation)
                            //{
                            //    bundlingClass.DeleteBundle(db, ENMVMTTransactionType.Sales, entSalesHDR, SalesDTL);
                            //}
                        }
                    }
                    //if (GlobalFunctions.blnAutoBundleCreation)
                    //{
                    //    foreach (BundlingTransaction bt in bundlingClass.bundlingTransactions)
                    //    {
                    //        if (bt.IsDelete)
                    //        {
                    //            bundlingClass.DeleteProductRates(db, bt.entBundlingHDR, bt.entBundlingDTLs);
                    //        }
                    //    }
                    //}
                    List<SalesAdjustment> entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == hdrid).ToList();
                    foreach (SalesAdjustment salesAdj in entSalesAdjustments)
                    {
                        db.SalesAdjustments.DeleteObject(salesAdj);
                    }
                    //foreach (SalesAnalysisDTL salesAnalysis in entSalesAnalysisDTLs)
                    //{
                    //    db.SalesAnalysisDTLs.DeleteObject(salesAnalysis);
                    //}
                    entSalesPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == hdrid).ToList();
                    foreach (SalesPayment salesPayment in entSalesPayments)
                    {
                        db.SalesPayments.DeleteObject(salesPayment);
                    }
                    aniHelper.DeleteVoucher(entSalesHDR.FK_VoucherHdrID, ref db);
                    aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
                    aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionVoucherHDRID, ref db);
                    aniHelper.DeleteVoucher(entSalesHDR.FK_AgentCommissionPaymentHDRID, ref db);
                    aniHelper.DeleteVoucher(entSalesHDR.FK_SalesmanCommissionVoucherHDRID, ref db);
                    //if (entLoyaltyTransaction != null)
                    //{
                    //    db.LoyaltyTransactions.DeleteObject(entLoyaltyTransaction);
                    //}
                    #region Discount Voucher
                    //if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
                    //{
                    //    db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
                    //}
                    #endregion
                    db.SalesHDRs.DeleteObject(entSalesHDR);

                    db.SaveChanges();
                    db.Dispose();

                    return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully");
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Invoice Not Found");
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [Route("api/SalesInvoice/Show")]
        public HttpResponseMessage PostShowInvoice([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    SalesHDR salesInvoice = db.SalesHDRs.Where(x => x.VANSalesVoucherNo == search.InvoiceID).SingleOrDefault();
                    if (salesInvoice != null)
                    {
                        var dtls = (from dtl in db.SalesDTLs
                                    join p in db.Products on dtl.FK_ProductID equals p.id
                                    where dtl.FK_SalesHDRID == salesInvoice.id
                                    select new { dtl, p }).ToList();
                        dtls.ForEach(x =>
                        {
                            x.dtl.ProductCode = x.p.Code;
                            x.dtl.ProductName = x.p.Name;
                        });
                        List<SalesDTL> salesInvoiceDTLs = dtls.Select(x => x.dtl).ToList();
                        List<Product> products = dtls.Select(x => x.p).ToList();
                        List<InvoiceDTL> invoiceDTLs = salesInvoiceDTLs.Select(x => new InvoiceDTL()
                        {
                            SlNo = x.SlNo.GetValueOrDefault(),
                            ItemID = x.FK_ProductID.Value,
                            Code = x.ProductCode,
                            ItemName = x.ProductName,
                            Description = products.FirstOrDefault(y => y.id == x.FK_ProductID.Value).Description,
                            Qty = (x.FreeQty.GetValueOrDefault() == 0 ? x.Qty.GetValueOrDefault() : x.FreeQty.GetValueOrDefault()),
                            Rate = (x.FreeQty.GetValueOrDefault() == 0 ? x.Rate.GetValueOrDefault() : 0),
                            Amount = x.Amount.GetValueOrDefault(),
                            UnitID = (x.FK_UnitID ?? 0),
                            UnitName = Common.GetUnitName(db, x.FK_UnitID ?? 0),
                            CESSAmount = x.AddnlTaxAmount ?? 0,
                            DiscAmount = x.SpcialDiscount ?? 0,
                            DiscPercentage = x.DiscountPerc ?? 0,
                            GSTAmount = x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0,
                            VATAmount = x.VATAmount ?? 0,
                            Total = (x.Amount ?? 0) - (x.SpcialDiscount ?? 0) + (x.VATAmount ?? 0) + (x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0) + (x.AddnlTaxAmount ?? 0)
                        }).ToList();
                        
                        ANIHelper aniHelper = new ANIHelper();
                        Employee employee = db.Employees.Where(x => x.id == salesInvoice.FK_SalesmanID).SingleOrDefault();
                        if(employee == null)
                        {
                            return Request.CreateResponse(HttpStatusCode.NotFound, "Salesman not selected");
                        }
                        entSalesPayments = db.SalesPayments.Where(x=> x.FK_SalesHDRID == salesInvoice.id).ToList();
                        SalesPayment cashRec = entSalesPayments?.Where(x => x.isCash == true).FirstOrDefault();
                        SalesPayment cardRec = entSalesPayments?.Where(x => x.isCash == false).FirstOrDefault();
                        decimal dcCashRec = cashRec != null ? cashRec.Payment.GetValueOrDefault() : 0;
                        decimal dcCardRec = cardRec != null ? cardRec.Payment.GetValueOrDefault() : 0;
                        string sOrderID = (from osm in db.OrderSalesMappings
                                          join ord in db.SalesOrderHDRs on osm.FK_SalesOrderHDRID equals ord.id
                                          join sales in db.SalesHDRs on osm.FK_SalesInvoiceHDRID equals sales.id
                                          where sales.id == salesInvoice.id
                                          select ord.VANSalesVoucherNo).FirstOrDefault();

                        List<SalesAdjustment> entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == salesInvoice.id).ToList();
                        decimal dblAdd = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
                        decimal dblLess = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
                        decimal dcmAdjustment = (dblAdd - dblLess);
                        decimal dcmNetAmout = salesInvoiceDTLs.Sum(x=> x.NetAmount).ToDecimal();
                        InvoiceHDR invoiceHDR = new InvoiceHDR()
                        {
                            InvoiceID = salesInvoice.VANSalesVoucherNo,
                            OrderID = sOrderID,
                            BillAmount = salesInvoice.GrandTotal.GetValueOrDefault(),
                            CustomerID = (salesInvoice.FK_CashAccountID ?? 0),
                            CustomerName = aniHelper.getLedNameFromAccountID(salesInvoice.FK_CashAccountID ?? 0),
                            UserID = salesInvoice.LoginUserID.GetValueOrDefault(),
                            DeliveryDate = (salesInvoice.DeliveryDate ?? salesInvoice.VoucherDate).Value.ToString("yyyy-MM-dd hh:mm:ss"),
                            InvoiceDate = salesInvoice.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                            
                            Remarks = salesInvoice.Remarks ?? "",
                            SalesTypeID = salesInvoice.FK_SalesType.GetValueOrDefault(),
                            Items = invoiceDTLs,
                            UpdatedTime = salesInvoice.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                            RoundOff = salesInvoice.GrandTotal.GetValueOrDefault() - dcmAdjustment - dcmNetAmout,
                            AddnlRoundOff = salesInvoice.AddnlRoundoff.GetValueOrDefault() * -1,
                            CashReceived = dcCashRec,
                            CardReceived = dcCardRec,
                            TotalDiscount = invoiceDTLs.Sum(x=> x.DiscAmount),
                            TotalTax = invoiceDTLs.Sum(x=> x.VATAmount + x.GSTAmount + x.CESSAmount)
                        };
                        return Request.CreateResponse(HttpStatusCode.OK, invoiceHDR);
                        
                    }
                    else
                    {
                        return Request.CreateResponse(HttpStatusCode.NotFound, "Invoice with Invoice ID " + search.InvoiceID + " not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }
        [Route("api/SalesInvoice/ShowAll")]
        public HttpResponseMessage PostShowAllInvoice([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as InvoiceID,VoucherNo, VoucherDate as InvoiceDate,isnull(DeliveryDate,VoucherDate) DeliveryDate,GrandTotal, AL.LedgerName as CustomerName , Br.Name as Depot
                                from TB_ANI_SalesHDR Hdr 
                                join TB_ANI_AccountLedger AL on Hdr.FK_CashAccountID = AL.id
                                join TB_ADM_Branch Br on Hdr.FK_DepoBranchID = Br.id
                                where Hdr.VANSalesVoucherNo is not null and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" + search.ToDate.Value.ToString("yyyy-MM-dd") + "' and AL.LedgerName like '%" + search.CustomerName + "%'");
                ResultSummary result = new ResultSummary
                {
                    Data = rs,
                    TotalGrandTotal = rs.Compute("Sum(GrandTotal)", "").ToString().ToDecimal()
                };

                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [Route("api/SalesInvoice/ShowDetail")]
        public HttpResponseMessage PostShowDetail([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as InvoiceID,VoucherNo, VoucherDate as InvoiceDate, isnull(Dtl.SlNo,0) SlNo,P.Code,P.Name as Product,PG.Name as ProductGroup, Dtl.Qty,ISNULL(Dtl.FreeQty,0) as Free, isnull(PU.Name,'Default') Unit, Dtl.Rate,(Dtl.SpcialDiscount + Dtl.SlabDiscount + Dtl.AddnlDiscount) Discount, Dtl.VATAmount VAT, Dtl.NetAmount 
                                    from TB_ANI_SalesHDR Hdr
                                    join TB_ANI_SalesDTL Dtl on Hdr.id = Dtl.FK_SalesHDRID
                                    join TB_ADM_Product P on Dtl.FK_ProductID = P.id
                                    join TB_ADM_ProductGroup PG on P.FK_ProductGroupID = PG.id
                                    left join TB_ADM_ProductUnits PU on Dtl.FK_UnitID = PU.id      
                                    where Hdr.VANSalesVoucherNo is not null and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" + search.ToDate.Value.ToString("yyyy-MM-dd") + @"' 
                                    and P.Name like '%"+ search.Product + @"%'
                                    and PG.Name like '%" + (search.ProductGroup == "All"? "": search.ProductGroup) + @"%'
                                    order by Hdr.id, Dtl.SlNo");
                ResultDetail result = new ResultDetail
                {
                    Data = rs,
                    TotalQty = rs.Compute("Sum(Qty)", "").ToString().ToDecimal() + rs.Compute("Sum(Free)", "").ToString().ToDecimal(),
                    TotalNetAmount = rs.Compute("Sum(NetAmount)", "").ToString().ToDecimal()
                };
                return Request.CreateResponse(HttpStatusCode.OK, result);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [Route("api/SalesInvoice/ShowAllDetails")]
        public HttpResponseMessage PostShowAllDetails([FromBody] SearchInoice search)
        {
            string sql="";
            try
            {
                List<InvoiceHDR> hdrs = new List<InvoiceHDR>();
                SqlHelper sqlHelper = new SqlHelper();
                ANIHelper aniHelper = new ANIHelper();

                SqlHelper.InitEntityConnectionString();
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    sql = @"select Hdr.VANSalesVoucherNo as InvoiceID
                                from TB_ANI_SalesHDR Hdr 
                                join TB_ANI_AccountLedger AL on Hdr.FK_CashAccountID = AL.id
                                join TB_ADM_Branch Br on Hdr.FK_DepoBranchID = Br.id
                                where Hdr.VANSalesVoucherNo is not null and Hdr.FK_SalesmanID = " + search.Employee_Id +" and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" + search.ToDate.Value.ToString("yyyy-MM-dd") + "' and AL.LedgerName like '%" + search.CustomerName + "%'";
                    DataTable rs = sqlHelper.FillData(sql);
                    foreach (DataRow dr in rs.Rows)
                    {
                        string sInvoiceID = dr["InvoiceID"].ToString();

                        SalesHDR salesInvoice = db.SalesHDRs.Where(x => x.VANSalesVoucherNo == sInvoiceID).SingleOrDefault();
                        if (salesInvoice != null)
                        {
                            var dtls = (from dtl in db.SalesDTLs
                                        join p in db.Products on dtl.FK_ProductID equals p.id
                                        where dtl.FK_SalesHDRID == salesInvoice.id
                                        select new { dtl, p }).ToList();
                            dtls.ForEach(x =>
                            {
                                x.dtl.ProductCode = x.p.Code;
                                x.dtl.ProductName = x.p.Name;
                            });
                            List<SalesDTL> salesInvoiceDTLs = dtls.Select(x => x.dtl).ToList();
                            List<InvoiceDTL> invoiceDTLs = salesInvoiceDTLs.Select(x => new InvoiceDTL()
                            {
                                SlNo = x.SlNo.GetValueOrDefault(),
                                ItemID = x.FK_ProductID.Value,
                                ItemName = x.ProductName,
                                Qty = (x.FreeQty.GetValueOrDefault() == 0 ? x.Qty.GetValueOrDefault() : x.FreeQty.GetValueOrDefault()),
                                Rate = (x.FreeQty.GetValueOrDefault() == 0 ? x.Rate.GetValueOrDefault() : 0),
                                Amount = x.Amount.GetValueOrDefault(),
                                UnitID = (x.FK_UnitID ?? 0),
                                UnitName = Common.GetUnitName(db, x.FK_UnitID ?? 0),
                                CESSAmount = x.AddnlTaxAmount ?? 0,
                                DiscAmount = x.SpcialDiscount ?? 0,
                                DiscPercentage = x.DiscountPerc ?? 0,
                                GSTAmount = x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0,
                                VATAmount = x.VATAmount ?? 0,
                                Total = (x.Amount ?? 0) - (x.SpcialDiscount ?? 0) + (x.VATAmount ?? 0) + (x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0) + (x.AddnlTaxAmount ?? 0)
                            }).ToList();

                            
                            Employee employee = db.Employees.Where(x => x.id == salesInvoice.FK_SalesmanID).SingleOrDefault();
                            if (employee == null)
                            {
                                return Request.CreateResponse(HttpStatusCode.NotFound, "Salesman not selected");
                            }
                            entSalesPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == salesInvoice.id).ToList();
                            SalesPayment cashRec = entSalesPayments?.Where(x => x.isCash == true).FirstOrDefault();
                            SalesPayment cardRec = entSalesPayments?.Where(x => x.isCash == false).FirstOrDefault();
                            decimal dcCashRec = cashRec != null ? cashRec.Payment.GetValueOrDefault() : 0;
                            decimal dcCardRec = cardRec != null ? cardRec.Payment.GetValueOrDefault() : 0;
                            string sOrderID = (from osm in db.OrderSalesMappings
                                               join ord in db.SalesOrderHDRs on osm.FK_SalesOrderHDRID equals ord.id
                                               join sales in db.SalesHDRs on osm.FK_SalesInvoiceHDRID equals sales.id
                                               where sales.id == salesInvoice.id
                                               select ord.VANSalesVoucherNo).FirstOrDefault();

                            List<SalesAdjustment> entSalesAdjustments = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == salesInvoice.id).ToList();
                            decimal dblAdd = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
                            decimal dblLess = entSalesAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
                            decimal dcmAdjustment = (dblAdd - dblLess);
                            decimal dcmNetAmout = salesInvoiceDTLs.Sum(x => x.NetAmount).ToDecimal();
                            InvoiceHDR invoiceHDR = new InvoiceHDR()
                            {
                                InvoiceID = salesInvoice.VANSalesVoucherNo,
                                OrderID = sOrderID,
                                BillAmount = salesInvoice.GrandTotal.GetValueOrDefault(),
                                CustomerID = (salesInvoice.FK_CashAccountID ?? 0),
                                CustomerName = aniHelper.getLedNameFromAccountID(salesInvoice.FK_CashAccountID ?? 0),
                                UserID = salesInvoice.LoginUserID.GetValueOrDefault(),
                                DeliveryDate = (salesInvoice.DeliveryDate ?? salesInvoice.VoucherDate).Value.ToString("yyyy-MM-dd hh:mm:ss"),
                                InvoiceDate = salesInvoice.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

                                Remarks = salesInvoice.Remarks ?? "",
                                SalesTypeID = salesInvoice.FK_SalesType.GetValueOrDefault(),
                                Items = invoiceDTLs,
                                UpdatedTime = salesInvoice.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                                RoundOff = salesInvoice.GrandTotal.GetValueOrDefault() - dcmAdjustment - dcmNetAmout,
                                AddnlRoundOff = salesInvoice.AddnlRoundoff.GetValueOrDefault() * -1,
                                CashReceived = dcCashRec,
                                CardReceived = dcCardRec,
                                TotalDiscount = invoiceDTLs.Sum(x => x.DiscAmount),
                                TotalTax = invoiceDTLs.Sum(x => x.VATAmount + x.GSTAmount + x.CESSAmount)
                            };
                            hdrs.Add(invoiceHDR);

                        }

                    }


                }

                return Request.CreateResponse(HttpStatusCode.OK, hdrs);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        #region Methods

        private void SalesHDRDataAssigning(InvoiceHDR _billHdr, SalesHDR entSalesHDR, Employee employee, int iCurrencyID)
        {
            try
            {
                // entSalesHDR.VoucherNo = GetSeqNoSales("", sVANNo, entSalesHDR.FK_SalesType.ToInt32());
                if (_billHdr.InvoiceDate == null || _billHdr.InvoiceDate.Trim() == "")
                {
                    entSalesHDR.VoucherDate = DateTime.Now;
                }
                else
                {
                    entSalesHDR.VoucherDate = Convert.ToDateTime(_billHdr.InvoiceDate);
                }
                entSalesHDR.DeliveryDate = Convert.ToDateTime(_billHdr.DeliveryDate);
                entSalesHDR.FK_DepoBranchID = employee.FK_DepotID;
                entSalesHDR.GrandTotal = _billHdr.BillAmount;
                entSalesHDR.AddnlRoundoff = _billHdr.AddnlRoundOff * -1;
                entSalesHDR.FK_CashAccountID = _billHdr.CustomerID.ToInt32();

                entSalesHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                entSalesHDR.FK_CurrencyHdrID = iCurrencyID;
                entSalesHDR.ExRate = 1;
                entSalesHDR.DueDays = 0;
                entSalesHDR.PartysName = "";
                entSalesHDR.AddnlDiscount = 0;
                entSalesHDR.AddnlDiscountPerc = 0;
                entSalesHDR.MobileNumber = "";
                entSalesHDR.CardNumber = "";
                entSalesHDR.Remarks = _billHdr.Remarks == null ? "" : _billHdr.Remarks;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PostVoucher(bool NewRecord, ref atACCContextEntities db, SalesHDR entSalesHDR, InvoiceHDR _billHdr, Employee employee)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();

                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                bool blnNewRecord;
                if (NewRecord)
                {
                    entVoucherHdr = new VoucherHDR();
                    entVoucherHdrPayment = new VoucherHDR();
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
                int iCashorPartyAccountID = _billHdr.CustomerID.ToInt32();
                int iSalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
                //int iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
                //int iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
                //int iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
                int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
                int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
                int iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
                int iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
                //int iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
                int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
                //int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
                int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
                AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
                AccountLedger entPartyAccount = db.AccountLedgers.Where(x => x.id == iCashorPartyAccountID).SingleOrDefault();
                if(entPartyAccount == null)
                {
                    throw new Exception("Party not found");
                }
                decimal dcTotalRoundoff = _billHdr.RoundOff + _billHdr.AddnlRoundOff;
                decimal dcmGrandTotal = _billHdr.BillAmount ;
                decimal dcExRate = 1;
                bool isOtherPaymentFound = entSalesPayments.Where(x => x.isCash == false).Any();
                decimal dcmPartyAmount, dcmOtherPaymentSum;
                if (blnPartyUnderCashInHand && isOtherPaymentFound)
                {
                    dcmOtherPaymentSum = entSalesPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                    dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
                }
                else
                {
                    dcmPartyAmount = dcmGrandTotal;
                }

                decimal dcmTotalDiscount = _billHdr.Items.Sum(x => x.DiscAmount);
                decimal dcmTotalGST = 0, dcmCGST = 0, dcmSGST = 0;
                decimal dcmVAT = 0, dcmAdditionalTax = 0;
                dcmVAT = _billHdr.Items.Sum(x => x.VATAmount);
                dcmTotalGST = _billHdr.Items.Sum(x => x.GSTAmount);
                dcmAdditionalTax = _billHdr.Items.Sum(x => x.CESSAmount);
                dcmCGST = dcmTotalGST / 2;
                dcmSGST = dcmTotalGST / 2;


                int iContextID = (int)EnContextID.ANI_Sales;
                decimal dcmGrossAmount = dcmGrandTotal + dcTotalRoundoff + dcmTotalDiscount - (dcmCGST + dcmSGST + dcmVAT);
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entSalesHDR.VoucherDate.ToDateTime()
                    , entSalesHDR.FK_CurrencyHdrID ?? 0, dcmGrandTotal, entSalesHDR.VoucherNo, "SI");
                // Debit Bill Amount to Party or Cash Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate), dcmPartyAmount, "", "");
                //Credit Gross Amount to Sales Account
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, entPartyAccount.LedgerName, dcExRate, (dcmGrossAmount * dcExRate) * (-1), dcmGrossAmount * (-1), "", "");
                //Debit CGST
                if (dcmCGST != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, entPartyAccount.LedgerName, dcExRate, (dcmCGST * dcExRate) * (-1), dcmCGST * (-1), "", "");
                //Debit SGST
                if (dcmSGST != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, entPartyAccount.LedgerName, dcExRate, (dcmSGST * dcExRate) * (-1), dcmSGST * (-1), "", "");
                if (dcmVAT != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, entPartyAccount.LedgerName, dcExRate, (dcmVAT * dcExRate) * (-1), dcmVAT * (-1), "", "");
                if (dcmAdditionalTax != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, entPartyAccount.LedgerName, dcExRate, (dcmAdditionalTax * dcExRate) * (-1), dcmAdditionalTax * (-1), "", "");
                // Credit Total Discount 
                if (dcmTotalDiscount != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, entPartyAccount.LedgerName, dcExRate, (dcmTotalDiscount * dcExRate), dcmTotalDiscount, "", "");
                // Round off Posting
                if (dcTotalRoundoff != 0)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, entPartyAccount.LedgerName, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff, "", "");

                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, null);

                #region Payment Posting
                if (entSalesHDR.FK_PaymentVoucherHDRID != null && entSalesHDR.FK_PaymentVoucherHDRID != 0)
                {
                    aniHelper.DeleteVoucher(entSalesHDR.FK_PaymentVoucherHDRID, ref db);
                }
                entVoucherHdrPayment = new VoucherHDR();
                List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
                if (entSalesPayments.Count() > 0) // Payment Found
                {
                    if (entVoucherHdrPayment.id == 0)
                    {
                        entVoucherHdrPayment.id = -1;
                    }
                    //Voucher Hdr Entry
                    aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", entSalesHDR.VoucherDate.ToDateTime()
                        , entSalesHDR.FK_CurrencyHdrID ?? 0, dcmGrandTotal, entSalesHDR.VoucherNo, "SI-PAY");

                }

                foreach (SalesPayment payment in entSalesPayments)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, entPartyAccount.LedgerName, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }
                    }
                    #endregion
                    #region Non Cash
                    else if (employee.FK_BankAccountID != 0)
                    {
                        int iSelectedBankAccount = payment.FK_AccountID == null ? (int)employee.FK_BankAccountID : (int)payment.FK_AccountID;
                        string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                        if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            // Debit to Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                            }

                            //Debit to Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                            //Credit From Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }

                    }
                    #endregion
                }
                if (entVoucherDtlsPayment.Count > 0)
                {
                    aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, null);
                }
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
        #endregion


    }
    public class SearchInoice
    {
        public string InvoiceID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string CustomerName { get; set; }
        public string Product { get; set; }
        public string ProductGroup { get; set; }
        public int Employee_Id { get; set; }
    }
    public class ResultDetail
    {
        public DataTable Data { get; set; }
        public decimal TotalQty { get; set; }
        public decimal TotalNetAmount { get; set; }
    }
    public class ResultSummary
    {
        public DataTable Data { get; set; }
        public decimal TotalGrandTotal { get; set; }
    }
}
