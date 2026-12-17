using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;

using System.Data.Objects;

namespace ERPWebAPI.Controllers
{
    //public class SalesReturnController : ApiController
    //{
    //    public VoucherHDR entVoucherHdr;
    //    public VoucherHDR entVoucherHdrPayment;
    //    public List<SalesPayment> entSalesPayments;
    //    public bool blnPartyUnderCashInHand = false;
    //    int iContextID = (int)EnContextID.ANI_SalesReturn;
    //    ENTransactionType transType = ENTransactionType.SalesReturn;
    //    ANIHelper aniHelper = new ANIHelper();
    //    [Route("api/SalesReturn/Save")]
    //    public HttpResponseMessage Post([FromBody] ReturnHDR returnHdr)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            atACCContextEntities db = atContext.CreateContext();
    //            SalesReturnHDR entSalesReturnHDR;
    //            ANIHelper aniHelper = new ANIHelper();
    //            bool blnNewRec = false;

    //            Company company = db.Companies.SingleOrDefault();
    //            Employee employee = (from e in db.Employees
    //                                 join lu in db.LoginUsers on e.id equals lu.FK_EmployeeID
    //                                 where lu.id == returnHdr.UserID
    //                                 select e).SingleOrDefault();
    //            if (employee == null)
    //            {
    //                throw new Exception("Salesman is not set for the user");
    //            }
    //            if (employee.FK_DepotID == null)
    //            {
    //                throw new Exception("Depo is not set for the user");
    //            }
    //            GlobalFunctions.LoginSessionID = aniHelper.GetSessionID(returnHdr.UserID);
    //            GlobalFunctions.CurrentFiscalPeriodID = Common.GetMaxFiscalPeriod();
    //            GlobalFunctions.LoginLocationID = Common.GetLocationFromDepo(employee.FK_DepotID ?? 0);

    //            entSalesReturnHDR = db.SalesReturnHDRs.Where(x => x.VANSalesVoucherNo == returnHdr.ReturnID).SingleOrDefault();

    //            if (entSalesReturnHDR == null) // NewReturn
    //            {
    //                blnNewRec = true;
    //                entSalesReturnHDR = new SalesReturnHDR();
    //                entSalesReturnHDR.LocationID = GlobalFunctions.LoginLocationID;
    //                entSalesReturnHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
    //                entSalesReturnHDR.LoginUserID = returnHdr.UserID;
    //                if (returnHdr.SalesTypeID != 0)
    //                {
    //                    entSalesReturnHDR.FK_SalesType = returnHdr.SalesTypeID;
    //                }
    //                else
    //                {
    //                    entSalesReturnHDR.FK_SalesType = (int)ENMVMTSalesType.None;
    //                }
    //                entSalesReturnHDR.VoucherNo = Common.GetSeqNo("", entSalesReturnHDR.FK_SalesType.ToInt32(), employee.FK_DepotID ?? 0, GlobalFunctions.CurrentFiscalPeriodID, transType);
    //                entSalesReturnHDR.VANSalesVoucherNo = returnHdr.ReturnID;
    //                entSalesReturnHDR.FK_DepoBranchID = employee.FK_DepotID;
    //                entSalesReturnHDR.Sanctioned = true;
    //                entSalesReturnHDR.ContextID = iContextID;

    //            }
    //            else
    //            {
    //                blnNewRec = false;
    //                if (returnHdr.SalesTypeID != 0)
    //                {
    //                    entSalesReturnHDR.FK_SalesType = returnHdr.SalesTypeID;
    //                }
    //                else
    //                {
    //                    entSalesReturnHDR.FK_SalesType = (int)ENMVMTSalesType.None;
    //                }
    //            }

    //            entSalesReturnHDR.FK_SalesmanID = employee.id;
    //            SalesReturnHDRDataAssigning(returnHdr, entSalesReturnHDR, employee, company.FK_Currency ?? 0);
    //            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(returnHdr.CustomerID.ToInt32());

                

    //            #region Voucher Posting
    //            //if (!blnSanctioningRequiredSales)
    //            {
    //                entSalesReturnHDR.Sanctioned = true;
    //                PostVoucher(blnNewRec, ref db, entSalesReturnHDR, returnHdr, employee);
    //                entSalesReturnHDR.FK_VoucherHdrID = entVoucherHdr.id;
                    
    //            }
    //            //else
    //            //{
    //            //    entSalesReturnHDR.Sanctioned = false;
    //            //}
    //            #endregion
    //            if (blnNewRec)
    //            {
    //                db.SalesReturnHDRs.AddObject(entSalesReturnHDR);
    //            }
    //            else
    //            {
    //                db.ObjectStateManager.ChangeObjectState(entSalesReturnHDR, System.Data.EntityState.Modified);
    //            }
                
                
    //            // Delete Old Bill Item
    //            #region Removing Deleted Items
    //            List<SalesReturnDTL> entDeletedItems = new List<SalesReturnDTL>();
    //            List<SalesReturnDTL> entOldSalesReturnDTLs = db.SalesReturnDTLs.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHDR.id).ToList();
    //            foreach (var deletedItem in entOldSalesReturnDTLs)
    //            {
    //                db.SalesReturnDTLs.DeleteObject(deletedItem);
    //                entDeletedItems.Add(deletedItem);
    //                aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, deletedItem);
    //            }
    //            #endregion
    //            //---------
    //            List<SalesReturnDTL> entSalesReturnDTLS = new List<SalesReturnDTL>();
    //            List<int> iProductIDs = new List<int>();
    //            int iSlNo = 0;
    //            foreach (var dtl in returnHdr.Items)
    //            {
    //                bool blnNewItem = true;
    //                SalesReturnDTL entSalesReturnDTL = new SalesReturnDTL();
                    
    //                entSalesReturnDTL.LocationID = entSalesReturnHDR.LocationID;
    //                entSalesReturnDTL.FK_SalesReturnHDRID = entSalesReturnHDR.id;
    //                entSalesReturnDTL.SlNo = dtl.SlNo;
    //                entSalesReturnDTL.FK_ProductID = dtl.ItemID.ToInt32();
    //                entSalesReturnDTL.FK_UnitID = dtl.UnitID == 0 ? null : (int?)dtl.UnitID;
    //                if (dtl.Rate == 0)
    //                {
    //                    ANIHelper _anihelper = new ANIHelper();
    //                    ProductRates _prate = _anihelper.GetDefaultRate(db, entSalesReturnDTL.FK_ProductID.ToInt32(), null, entSalesReturnDTL.FK_UnitID, null);
    //                    if (_prate != null)
    //                    {
    //                        entSalesReturnDTL.Rate = _prate.SalesRate;
    //                    }
    //                    entSalesReturnDTL.FreeQty = dtl.Qty;
    //                    entSalesReturnDTL.Qty = 0;
    //                    entSalesReturnDTL.Amount = 0;

    //                }
    //                else
    //                {
    //                    entSalesReturnDTL.Rate = dtl.Rate;
    //                    entSalesReturnDTL.Qty = dtl.Qty;
    //                    entSalesReturnDTL.FreeQty = 0;
    //                    entSalesReturnDTL.Amount = entSalesReturnDTL.Rate * entSalesReturnDTL.Qty;
    //                }
    //                entSalesReturnDTL.SlabDiscountPerc = 0;
    //                entSalesReturnDTL.SlabDiscount = 0;
    //                entSalesReturnDTL.AddnlDiscount = 0;
    //                entSalesReturnDTL.SpcialDiscount = dtl.DiscAmount;
    //                entSalesReturnDTL.DiscountPerc = dtl.DiscPercentage;
    //                entSalesReturnDTL.TaxableAmount = entSalesReturnDTL.Amount - entSalesReturnDTL.SpcialDiscount;
    //                //if (dtl.InclusiveRate != 0)
    //                //{
    //                //    entSalesReturnDTL.InclusiveRate = dtl.InclusiveRate;
    //                //}
    //                //else
    //                {
    //                    entSalesReturnDTL.InclusiveRate = dtl.Rate;
    //                }

    //                Slab _gstslab, _vatSlab, _cessSlab;
    //                if (entSalesReturnHDR.FK_SalesType == (int)ENMVMTSalesType.NonTax)
    //                {
    //                    _gstslab = null;
    //                    _vatSlab = null;
    //                    _cessSlab = null;
    //                }
    //                else
    //                {
    //                    _gstslab = Common.GetGSTSlabFromProduct(entSalesReturnDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                    _vatSlab = Common.GetVATSlabFromProduct(entSalesReturnDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                    _cessSlab = Common.GetAdditionalTaxFromProduct(entSalesReturnDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                }
    //                if (_cessSlab != null && dtl.CESSAmount != 0)
    //                {
    //                    entSalesReturnDTL.AddnlTaxAmount = dtl.CESSAmount;
    //                    entSalesReturnDTL.AddnlTaxPerc = _cessSlab.Value;
    //                    entSalesReturnDTL.FK_AddnlTaxSlabID = _cessSlab.id;
    //                }
    //                else
    //                {
    //                    entSalesReturnDTL.AddnlTaxAmount = 0;
    //                    entSalesReturnDTL.AddnlTaxPerc = 0;
    //                }
    //                if (_gstslab != null && dtl.GSTAmount != 0)
    //                {
    //                    entSalesReturnDTL.CGSTPerc = _gstslab.Value / 2;
    //                    entSalesReturnDTL.CGSTAmount = (dtl.GSTAmount / 2);
    //                    entSalesReturnDTL.SGSTPerc = _gstslab.Value / 2;
    //                    entSalesReturnDTL.SGSTAmount = entSalesReturnDTL.CGSTAmount;
    //                    entSalesReturnDTL.FK_GSTSlabID = _gstslab.id;
    //                }
    //                else
    //                {
    //                    entSalesReturnDTL.CGSTPerc = 0;
    //                    entSalesReturnDTL.CGSTAmount = 0;
    //                    entSalesReturnDTL.SGSTPerc = 0;
    //                    entSalesReturnDTL.SGSTAmount = 0;
    //                    entSalesReturnDTL.IGSTPerc = 0;
    //                    entSalesReturnDTL.IGSTAmount = 0;
    //                }
    //                if (_vatSlab != null && dtl.VATAmount != 0)
    //                {
    //                    entSalesReturnDTL.VATPerc = _vatSlab.Value;
    //                    entSalesReturnDTL.VATAmount = dtl.VATAmount;
    //                    entSalesReturnDTL.FK_VATSlabID = _vatSlab.id;
    //                }
    //                else
    //                {
    //                    entSalesReturnDTL.VATPerc = 0;
    //                    entSalesReturnDTL.VATAmount = 0;
    //                }
    //                entSalesReturnDTL.ExcisePerc = 0;
    //                entSalesReturnDTL.ExciseAmount = 0;
    //                entSalesReturnDTL.Tax1Perc = 0;
    //                entSalesReturnDTL.Tax1Amount = 0;
    //                entSalesReturnDTL.Tax2Perc = 0;
    //                entSalesReturnDTL.Tax2Amount = 0;
    //                entSalesReturnDTL.Tax3Perc = 0;
    //                entSalesReturnDTL.Tax3Amount = 0;
    //                entSalesReturnDTL.NetAmount = entSalesReturnDTL.TaxableAmount + entSalesReturnDTL.AddnlTaxAmount
    //                        + entSalesReturnDTL.CGSTAmount + entSalesReturnDTL.SGSTAmount + entSalesReturnDTL.VATAmount;
    //                entSalesReturnDTL.AddnlDiscPerc = 0;
    //                if (blnNewItem)
    //                {
    //                    entSalesReturnDTL.id = int.MinValue + iSlNo++;
    //                    db.SalesReturnDTLs.AddObject(entSalesReturnDTL);
    //                    aniHelper.SaveInventory(ref db, transType, entSalesReturnHDR, entSalesReturnDTL);
    //                }
    //                else
    //                {
    //                    db.ObjectStateManager.ChangeObjectState(entSalesReturnDTL, System.Data.EntityState.Modified);
    //                    aniHelper.UpdateInventory(ref db, transType, entSalesReturnHDR, entSalesReturnDTL);
    //                }
    //                entSalesReturnDTLS.Add(entSalesReturnDTL);
    //                iProductIDs.Add(entSalesReturnDTL.FK_ProductID.ToInt32());
    //            }


                
    //            db.SaveChanges();
    //            aniHelper.UpdatePartyBalanceInTransactionHDR(transType, entSalesReturnHDR.id);
    //            #region Add To Product Rates
    //            db = atContext.CreateContext();
    //            if (!blnNewRec)
    //            {
    //                aniHelper.RevertPreviousQty(ref db, iContextID, entSalesReturnHDR.id, transType);
    //                foreach (var deletedItem in entDeletedItems)
    //                {
    //                    aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entSalesReturnHDR.id, deletedItem.id, transType);
    //                }
    //            }
    //            int i = 1;
    //            foreach (SalesReturnDTL SalesReturnDTL in entSalesReturnDTLS)
    //            {
    //                if (SalesReturnDTL.FK_ProductID != null)
    //                {
    //                    IInventoryDTL2 inventoryDtl = (IInventoryDTL2)SalesReturnDTL;
    //                    aniHelper.CreateNewBarcode(i, ref db, entSalesReturnHDR, inventoryDtl, transType);
    //                }
    //                i++;
    //            }
    //            db.SaveChanges();

    //            return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
    //            #endregion
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesReturn/Delete")]
    //    public HttpResponseMessage PostDelete([FromBody] SearchReturn search)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            atACCContextEntities db = atContext.CreateContext();
    //            SalesReturnHDR entSalesReturnHDR = db.SalesReturnHDRs.Where(x => x.VANSalesVoucherNo == search.ReturnID).SingleOrDefault();
    //            if (entSalesReturnHDR != null)
    //            {
    //                int hdrid = entSalesReturnHDR.id;
                    
    //                ANIHelper aniHelper = new ANIHelper();
    //                SerialHelper.DeleteSerialNos(ref db, transType, entSalesReturnHDR.id);
    //                aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, transType);
                    
                    
    //                List<SalesReturnDTL> entSalesReturnDTLs = db.SalesReturnDTLs.Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
    //                foreach (SalesReturnDTL SalesReturnDTL in entSalesReturnDTLs)
    //                {
    //                    if (SalesReturnDTL.FK_ProductID != null)
    //                    {
    //                        //UpdatePurchaseSalesDataMapping(SalesReturnDTL);
    //                        db.SalesReturnDTLs.DeleteObject(SalesReturnDTL);
    //                        aniHelper.DeleteInventory(ref db, transType, entSalesReturnHDR, SalesReturnDTL);
    //                        //if (GlobalFunctions.blnAutoBundleCreation)
    //                        //{
    //                        //    bundlingClass.DeleteBundle(db, transType, entSalesReturnHDR, SalesReturnDTL);
    //                        //}
    //                    }
    //                }
    //                //if (GlobalFunctions.blnAutoBundleCreation)
    //                //{
    //                //    foreach (BundlingTransaction bt in bundlingClass.bundlingTransactions)
    //                //    {
    //                //        if (bt.IsDelete)
    //                //        {
    //                //            bundlingClass.DeleteProductRates(db, bt.entBundlingHDR, bt.entBundlingDTLs);
    //                //        }
    //                //    }
    //                //}
    //                List<SalesReturnAdjustment> entSalesReturnAdjustments = db.SalesReturnAdjustments.Where(x => x.FK_SalesReturnHDRID == hdrid).ToList();
    //                foreach (SalesReturnAdjustment salesAdj in entSalesReturnAdjustments)
    //                {
    //                    db.SalesReturnAdjustments.DeleteObject(salesAdj);
    //                }
    //                //foreach (SalesAnalysisDTL salesAnalysis in entSalesAnalysisDTLs)
    //                //{
    //                //    db.SalesAnalysisDTLs.DeleteObject(salesAnalysis);
    //                //}
                    
    //                aniHelper.DeleteVoucher(entSalesReturnHDR.FK_VoucherHdrID, ref db);
    //                aniHelper.DeleteVoucher(entSalesReturnHDR.FK_PaymentVoucherHDRID, ref db);
    //                aniHelper.DeleteVoucher(entSalesReturnHDR.FK_AgentCommissionVoucherHDRID, ref db);

    //                //if (entLoyaltyTransaction != null)
    //                //{
    //                //    db.LoyaltyTransactions.DeleteObject(entLoyaltyTransaction);
    //                //}
    //                #region Discount Voucher
    //                //if (GlobalFunctions.blnDiscountVoucherInSalesTransactions && entDiscountVoucherTransaction.id != 0)
    //                //{
    //                //    db.DiscountVoucherTransactions.DeleteObject(entDiscountVoucherTransaction);
    //                //}
    //                #endregion
    //                db.SalesReturnHDRs.DeleteObject(entSalesReturnHDR);

    //                db.SaveChanges();
    //                db.Dispose();

    //                return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully");
    //            }
    //            else
    //            {
    //                return Request.CreateResponse(HttpStatusCode.NotFound, "Return Not Found");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesReturn/Show")]
    //    public HttpResponseMessage PostShowReturn([FromBody] SearchReturn search)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            using (atACCContextEntities db = atContext.CreateContext())
    //            {
    //                SalesReturnHDR salesReturn = db.SalesReturnHDRs.Where(x => x.VANSalesVoucherNo == search.ReturnID).SingleOrDefault();
    //                if (salesReturn != null)
    //                {
    //                    var dtls = (from dtl in db.SalesReturnDTLs
    //                                join p in db.Products on dtl.FK_ProductID equals p.id 
    //                                where dtl.FK_SalesReturnHDRID == salesReturn.id
    //                                select new { dtl, p }).ToList();
    //                    dtls.ForEach(x =>
    //                    {
    //                        x.dtl.ProductCode = x.p.Code;
    //                        x.dtl.ProductName = x.p.Name;
    //                    });

    //                    List<SalesReturnDTL> salesReturnDTLs = dtls.Select(x => x.dtl).ToList();
    //                    List<Product> products = dtls.Select(x => x.p).ToList();
    //                    List<ReturnDTL> returnDTLs = salesReturnDTLs.Select(x => new ReturnDTL()
    //                    {
    //                        SlNo = x.SlNo.GetValueOrDefault(),
    //                        ItemID = x.FK_ProductID.Value,
    //                        Code = x.ProductCode,
    //                        ItemName = x.ProductName,
    //                        Description = products.FirstOrDefault(y => y.id == x.FK_ProductID.Value).Description,
    //                        Qty = (x.FreeQty.GetValueOrDefault() == 0 ? x.Qty.GetValueOrDefault() : x.FreeQty.GetValueOrDefault()),
    //                        Rate = (x.FreeQty.GetValueOrDefault() == 0 ? x.Rate.GetValueOrDefault() : 0),
    //                        Amount = x.Amount.GetValueOrDefault(),
    //                        UnitID = (x.FK_UnitID ?? 0),
    //                        UnitName = Common.GetUnitName(db, (x.FK_UnitID ?? 0)),
    //                        CESSAmount = x.AddnlTaxAmount ?? 0,
    //                        DiscAmount = x.SpcialDiscount ?? 0,
    //                        DiscPercentage = x.DiscountPerc ?? 0,
    //                        GSTAmount = x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0,
    //                        VATAmount = x.VATAmount ?? 0,
    //                        Total = (x.Amount ?? 0) - (x.SpcialDiscount ?? 0) + (x.VATAmount ?? 0) + (x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0) + (x.AddnlTaxAmount ?? 0)
    //                    }).ToList();
                        
                        
    //                    Employee employee = db.Employees.Where(x => x.id == salesReturn.FK_SalesmanID).SingleOrDefault();
    //                    if (employee == null)
    //                    {
    //                        return Request.CreateResponse(HttpStatusCode.NotFound, "Salesman not selected");
    //                    }
                        

    //                    List<SalesReturnAdjustment> entSalesReturnAdjustments = db.SalesReturnAdjustments.Where(x => x.FK_SalesReturnHDRID == salesReturn.id).ToList();
    //                    decimal dblAdd = entSalesReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
    //                    decimal dblLess = entSalesReturnAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
    //                    decimal dcmAdjustment = (dblAdd - dblLess);
    //                    decimal dcmNetAmout = salesReturnDTLs.Sum(x => x.NetAmount).ToDecimal();
    //                    ReturnHDR returnHDR = new ReturnHDR()
    //                    {
    //                        ReturnID = salesReturn.VANSalesVoucherNo,
    //                        BillAmount = salesReturn.GrandTotal.GetValueOrDefault(),
    //                        CustomerID = (salesReturn.FK_CashAccountID ?? 0),
    //                        CustomerName = aniHelper.getLedNameFromAccountID((salesReturn.FK_CashAccountID ?? 0)),
    //                        UserID = salesReturn.LoginUserID.GetValueOrDefault(),
    //                        DeliveryDate = (salesReturn.DeliveryDate ?? salesReturn.VoucherDate).Value.ToString("yyyy-MM-dd hh:mm:ss"),
    //                        InvoiceDate = salesReturn.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

    //                        Remarks = salesReturn.Remarks ?? "",
    //                        SalesTypeID = salesReturn.FK_SalesType.GetValueOrDefault(),
    //                        Items = returnDTLs,
    //                        UpdatedTime = salesReturn.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
    //                        RoundOff = salesReturn.GrandTotal.GetValueOrDefault() - dcmAdjustment - dcmNetAmout,
    //                        AddnlRoundOff = salesReturn.AddnlRoundoff.GetValueOrDefault() * -1,
    //                        TotalDiscount = returnDTLs.Sum(x => x.DiscAmount),
    //                        TotalTax = returnDTLs.Sum(x => x.VATAmount + x.GSTAmount + x.CESSAmount)
    //                    };
    //                    return Request.CreateResponse(HttpStatusCode.OK, returnHDR);

    //                }
    //                else
    //                {
    //                    return Request.CreateResponse(HttpStatusCode.NotFound, "Return with Return ID " + search.ReturnID + " not found.");
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }
    //    [Route("api/SalesReturn/ShowAll")]
    //    public HttpResponseMessage PostShowAllReturn([FromBody] SearchInoice search)
    //    {
    //        try
    //        {
    //            SqlHelper sqlHelper = new SqlHelper();
    //            DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as ReturnID,VoucherNo, VoucherDate as ReturnDate,isnull(DeliveryDate,VoucherDate) DeliveryDate,GrandTotal, AL.LedgerName as CustomerName , Br.Name as Depot
    //                            from TB_ANI_SalesReturnHDR Hdr 
    //                            join TB_ANI_AccountLedger AL on Hdr.FK_CashAccountID = AL.id
    //                            join TB_ADM_Branch Br on Hdr.FK_DepoBranchID = Br.id
    //                            where Hdr.VANSalesVoucherNo is not null and Hdr.FK_SalesmanID = " + search.Employee_Id +" and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" + search.ToDate.Value.ToString("yyyy-MM-dd") + "' and  AL.LedgerName like '%" + search.CustomerName + "%'");
    //            ResultSummary result = new ResultSummary
    //            {
    //                Data = rs,
    //                TotalGrandTotal = rs.Compute("Sum(GrandTotal)", "").ToString().ToDecimal()
    //            };

    //            return Request.CreateResponse(HttpStatusCode.OK, result);
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesReturn/ShowDetail")]
    //    public HttpResponseMessage PostShowDetail([FromBody] SearchInoice search)
    //    {
    //        try
    //        {
    //            SqlHelper sqlHelper = new SqlHelper();
    //            DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as ReturnID,VoucherNo, VoucherDate as ReturnDate, isnull(Dtl.SlNo,0) SlNo,P.Code,P.Name as Product,PG.Name as ProductGroup, Dtl.Qty,ISNULL(Dtl.FreeQty,0) as Free, isnull(PU.Name,'Default') Unit, Dtl.Rate,(Dtl.SpcialDiscount + Dtl.SlabDiscount + Dtl.AddnlDiscount) Discount, Dtl.VATAmount VAT, Dtl.NetAmount 
    //                                from TB_ANI_SalesReturnHDR Hdr
    //                                join TB_ANI_SalesReturnDTL Dtl on Hdr.id = Dtl.FK_SalesReturnHDRID
    //                                join TB_ADM_Product P on Dtl.FK_ProductID = P.id
    //                                join TB_ADM_ProductGroup PG on P.FK_ProductGroupID = PG.id
    //                                left join TB_ADM_ProductUnits PU on Dtl.FK_UnitID = PU.id      
    //                                where Hdr.VANSalesVoucherNo is not null and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" + search.ToDate.Value.ToString("yyyy-MM-dd") + @"' 
    //                                and P.Name like '%" + search.Product + @"%'
    //                                and PG.Name like '%" + (search.ProductGroup == "All" ? "" : search.ProductGroup) + @"%'
    //                                order by Hdr.id, Dtl.SlNo");
    //            ResultDetail result = new ResultDetail
    //            {
    //                Data = rs,
    //                TotalQty = rs.Compute("Sum(Qty)", "").ToString().ToDecimal() + rs.Compute("Sum(Free)", "").ToString().ToDecimal(),
    //                TotalNetAmount = rs.Compute("Sum(NetAmount)", "").ToString().ToDecimal()
    //            };
    //            return Request.CreateResponse(HttpStatusCode.OK, result);
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }
    //    #region Methods

    //    private void SalesReturnHDRDataAssigning(ReturnHDR _billHdr, SalesReturnHDR entSalesReturnHDR, Employee employee, int iCurrencyID)
    //    {
    //        try
    //        {
    //            // entSalesReturnHDR.VoucherNo = GetSeqNoSales("", sVANNo, entSalesReturnHDR.FK_SalesType.ToInt32());
    //            if (_billHdr.InvoiceDate == null || _billHdr.InvoiceDate.Trim() == "")
    //            {
    //                entSalesReturnHDR.VoucherDate = DateTime.Now;
    //            }
    //            else
    //            {
    //                entSalesReturnHDR.VoucherDate = Convert.ToDateTime(_billHdr.InvoiceDate);
    //            }
    //            entSalesReturnHDR.DeliveryDate = Convert.ToDateTime(_billHdr.DeliveryDate);
    //            entSalesReturnHDR.FK_DepoBranchID = employee.FK_DepotID;
    //            entSalesReturnHDR.GrandTotal = _billHdr.BillAmount;
    //            entSalesReturnHDR.AddnlRoundoff = _billHdr.AddnlRoundOff * -1;
    //            entSalesReturnHDR.FK_CashAccountID = _billHdr.CustomerID.ToInt32();

    //            entSalesReturnHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesReturnAccount_31;
    //            entSalesReturnHDR.FK_CurrencyHdrID = iCurrencyID;
    //            entSalesReturnHDR.ExRate = 1;
    //            entSalesReturnHDR.DueDays = 0;
    //            entSalesReturnHDR.PartysName = "";
    //            entSalesReturnHDR.AddnlDiscount = 0;
    //            entSalesReturnHDR.AddnlDiscountPerc = 0;
    //            entSalesReturnHDR.MobileNumber = "";
    //            entSalesReturnHDR.CardNumber = "";
    //            entSalesReturnHDR.Remarks = _billHdr.Remarks == null ? "" : _billHdr.Remarks;
    //            entSalesReturnHDR.CashReceivedAmount = 0;
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
    //    private void PostVoucher(bool NewRecord, ref atACCContextEntities db, SalesReturnHDR entSalesReturnHDR, ReturnHDR _billHdr, Employee employee)
    //    {
    //        try
    //        {
    //            ANIHelper aniHelper = new ANIHelper();

    //            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
    //            entSlabAccountSettings = db.SlabAccountSettings.ToList();
    //            bool blnNewRecord;
    //            if (NewRecord)
    //            {
    //                entVoucherHdr = new VoucherHDR();
    //                entVoucherHdrPayment = new VoucherHDR();
    //                blnNewRecord = true;
    //            }
    //            else
    //            {
    //                if (entSalesReturnHDR.FK_VoucherHdrID != null && entSalesReturnHDR.FK_VoucherHdrID != 0)
    //                {
    //                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entSalesReturnHDR.FK_VoucherHdrID).SingleOrDefault();
    //                    blnNewRecord = false;
    //                }
    //                else
    //                {
    //                    entVoucherHdr = new VoucherHDR();
    //                    blnNewRecord = true;
    //                }

    //            }


    //            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
    //            int iCashorPartyAccountID = _billHdr.CustomerID.ToInt32();
    //            int iSalesAccountID = (int)ENAccountLedgers.SalesReturnAccount_31;
    //            //int iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
    //            //int iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
    //            //int iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
    //            int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
    //            int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
    //            int iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
    //            int iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
    //            //int iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
    //            int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
    //            //int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
    //            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
    //            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
    //            AccountLedger entPartyAccount = db.AccountLedgers.Where(x => x.id == iCashorPartyAccountID).SingleOrDefault();
    //            if (entPartyAccount == null)
    //            {
    //                throw new Exception("Party not found");
    //            }
    //            decimal dcTotalRoundoff = _billHdr.RoundOff + _billHdr.AddnlRoundOff;
    //            decimal dcmGrandTotal = _billHdr.BillAmount;
    //            decimal dcExRate = 1;
                

    //            decimal dcmTotalDiscount = _billHdr.Items.Sum(x => x.DiscAmount);
    //            decimal dcmTotalGST = 0, dcmCGST = 0, dcmSGST = 0;
    //            decimal dcmVAT = 0, dcmAdditionalTax = 0;
    //            dcmVAT = _billHdr.Items.Sum(x => x.VATAmount);
    //            dcmTotalGST = _billHdr.Items.Sum(x => x.GSTAmount);
    //            dcmAdditionalTax = _billHdr.Items.Sum(x => x.CESSAmount);
    //            dcmCGST = dcmTotalGST / 2;
    //            dcmSGST = dcmTotalGST / 2;


                
    //            decimal dcmGrossAmount = dcmGrandTotal + dcTotalRoundoff + dcmTotalDiscount - (dcmCGST + dcmSGST + dcmVAT);
    //            //Voucher Hdr Entry
    //            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entSalesReturnHDR.VoucherDate.ToDateTime()
    //                , entSalesReturnHDR.FK_CurrencyHdrID ?? 0, dcmGrandTotal, entSalesReturnHDR.VoucherNo, "SR");
    //            // Credit Bill Amount to Party or Cash Account
    //            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) * (-1), dcmGrandTotal * (-1), "", "");
    //            //Debit Gross Amount to Sales Account
    //            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, entPartyAccount.LedgerName, dcExRate, (dcmGrossAmount * dcExRate) , dcmGrossAmount , "", "");
    //            //Debit CGST
    //            if (dcmCGST != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, entPartyAccount.LedgerName, dcExRate, (dcmCGST * dcExRate) , dcmCGST , "", "");
    //            //Debit SGST
    //            if (dcmSGST != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, entPartyAccount.LedgerName, dcExRate, (dcmSGST * dcExRate), dcmSGST , "", "");
    //            if (dcmVAT != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, entPartyAccount.LedgerName, dcExRate, (dcmVAT * dcExRate), dcmVAT , "", "");
    //            if (dcmAdditionalTax != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, entPartyAccount.LedgerName, dcExRate, (dcmAdditionalTax * dcExRate) , dcmAdditionalTax , "", "");
    //            // Credit Total Discount 
    //            if (dcmTotalDiscount != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, entPartyAccount.LedgerName, dcExRate, (dcmTotalDiscount * dcExRate) * (-1), dcmTotalDiscount * (-1), "", "");
    //            // Round off Posting
    //            if (dcTotalRoundoff != 0)
    //                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, entPartyAccount.LedgerName, dcExRate, (dcTotalRoundoff * dcExRate) * (-1), dcTotalRoundoff * (-1), "", "");

    //            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, false, null);

                
    //        }
    //        catch (Exception ex)
    //        {
    //            throw ex;
    //        }
    //    }
        
    //    #endregion


    //}
    public class SearchReturn
    {
        public string ReturnID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Employee_Id { get; set; }
    }
}
