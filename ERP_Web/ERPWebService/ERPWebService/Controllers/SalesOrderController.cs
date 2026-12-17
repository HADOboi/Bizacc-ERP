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
    //public class SalesOrderController : ApiController
    //{
    //    ENTransactionType transType = ENTransactionType.SalesOrder;

    //    [Route("api/SalesOrder/Save")]
    //    public HttpResponseMessage Post([FromBody] OrderHDR _OrderHDR)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            SalesOrderHDR entSalesOrderHDR;
    //            using (atACCContextEntities db = atContext.CreateContext())
    //            {
    //                ANIHelper aniHelper = new ANIHelper();
    //                bool blnNewRec = false;
    //                if (db == null)
    //                    throw new Exception("Database is null");

    //                Company company = db.Companies.SingleOrDefault();
    //                Employee employee = (from e in db.Employees
    //                                     join lu in db.LoginUsers on e.id equals lu.FK_EmployeeID
    //                                     where lu.id == _OrderHDR.UserID
    //                                     select e).SingleOrDefault();
    //                if (employee == null)
    //                {
    //                    throw new Exception("Salesman is not set for the user");
    //                }
    //                if (employee.FK_DepotID == null)
    //                {
    //                    throw new Exception("Depo is not set for the user");
    //                }

    //                GlobalFunctions.LoginSessionID = aniHelper.GetSessionID(_OrderHDR.UserID);
    //                GlobalFunctions.CurrentFiscalPeriodID = Common.GetMaxFiscalPeriod();
    //                GlobalFunctions.LoginLocationID = Common.GetLocationFromDepo(employee.FK_DepotID ?? 0);

    //                entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == _OrderHDR.OrderID).SingleOrDefault();
    //                if (entSalesOrderHDR == null) // NewOrder
    //                {
    //                    blnNewRec = true;
    //                    entSalesOrderHDR = new SalesOrderHDR();
    //                    entSalesOrderHDR.LoginUserID = _OrderHDR.UserID;
    //                    entSalesOrderHDR.LocationID = GlobalFunctions.LoginLocationID;
    //                    entSalesOrderHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
    //                    if (_OrderHDR.SalesTypeID != 0)
    //                    {
    //                        entSalesOrderHDR.FK_SalesType = _OrderHDR.SalesTypeID;
    //                    }
    //                    else
    //                    {
    //                        entSalesOrderHDR.FK_SalesType = (int)ENMVMTSalesType.None;
    //                    }
    //                    entSalesOrderHDR.VoucherNo = Common.GetSeqNo("", entSalesOrderHDR.FK_SalesType.ToInt32(), employee.FK_DepotID ?? 0, GlobalFunctions.CurrentFiscalPeriodID, transType);
    //                    entSalesOrderHDR.VANSalesVoucherNo = _OrderHDR.OrderID;
    //                    entSalesOrderHDR.FK_DepoBranchID = employee.FK_DepotID;

    //                }
    //                else
    //                {
    //                    blnNewRec = false;
    //                    if (_OrderHDR.SalesTypeID != 0)
    //                    {
    //                        entSalesOrderHDR.FK_SalesType = _OrderHDR.SalesTypeID;
    //                    }
    //                    else
    //                    {
    //                        entSalesOrderHDR.FK_SalesType = (int)ENMVMTSalesType.None;
    //                    }
    //                }

    //                entSalesOrderHDR.FK_CashAccountID = _OrderHDR.CustomerID.ToInt32();
    //                entSalesOrderHDR.FK_SalesmanID = employee.id;

    //                entSalesOrderHDR.VoucherDate = Convert.ToDateTime(_OrderHDR.OrderingDate);
    //                entSalesOrderHDR.DeliveryDate = Convert.ToDateTime(_OrderHDR.DeliveryDate);
    //                entSalesOrderHDR.FK_SalesAccountID = (int)ENAccountLedgers.SalesAccount_30;
    //                entSalesOrderHDR.FK_CurrencyHdrID = company.FK_Currency;
    //                entSalesOrderHDR.ExRate = 1;
    //                entSalesOrderHDR.DueDays = 0;
    //                entSalesOrderHDR.PartysName = "";
    //                entSalesOrderHDR.Remarks = _OrderHDR.Remarks == null ? "" : _OrderHDR.Remarks;

    //                entSalesOrderHDR.Sanctioned = true;
    //                entSalesOrderHDR.AddnlDiscountPerc = 0;
    //                entSalesOrderHDR.AddnlDiscount = 0;
    //                entSalesOrderHDR.GrandTotal = _OrderHDR.BillAmount;
    //                entSalesOrderHDR.AddnlRoundoff = 0;
    //                entSalesOrderHDR.MobileNumber = "";
    //                entSalesOrderHDR.CardNumber = "";
    //                entSalesOrderHDR.CashReceivedAmount = 0;
    //                if (blnNewRec)
    //                {
    //                    db.SalesOrderHDRs.AddObject(entSalesOrderHDR);
    //                }
    //                else
    //                {
    //                    db.ObjectStateManager.ChangeObjectState(entSalesOrderHDR, System.Data.EntityState.Modified);
    //                }
    //                // Delete Old Orders
    //                #region Removing Deleted Items
    //                List<SalesOrderDTL> entOldSalesOrderDTLs = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
    //                foreach (var deletedItem in entOldSalesOrderDTLs)
    //                {
    //                    db.SalesOrderDTLs.DeleteObject(deletedItem);
    //                }
    //                #endregion
    //                //---------
    //                if (_OrderHDR.Items == null)
    //                    throw new Exception("items null");
    //                foreach (var dtl in _OrderHDR.Items)
    //                {
    //                    bool blnNewItem = true;
    //                    SalesOrderDTL entSalesOrderDTL = new SalesOrderDTL();
    //                    entSalesOrderDTL.LocationID = entSalesOrderHDR.LocationID;
    //                    entSalesOrderDTL.FK_SalesOrderHDRID = entSalesOrderHDR.id;
    //                    entSalesOrderDTL.SlNo = dtl.SlNo;
    //                    entSalesOrderDTL.FK_ProductID = dtl.ItemID.ToInt32();
    //                    entSalesOrderDTL.FK_UnitID = dtl.UnitID == 0 ? null : (int?)dtl.UnitID;
    //                    if (dtl.Rate == 0)
    //                    {
    //                        ANIHelper _anihelper = new ANIHelper();
    //                        ProductRates _prate = _anihelper.GetDefaultRate(db, entSalesOrderDTL.FK_ProductID.ToInt32(), null, entSalesOrderDTL.FK_UnitID, null);
    //                        if (_prate != null)
    //                        {
    //                            entSalesOrderDTL.Rate = _prate.SalesRate;
    //                        }
    //                        entSalesOrderDTL.FreeQty = dtl.Qty;
    //                        entSalesOrderDTL.Qty = 0;
    //                        entSalesOrderDTL.Amount = 0;

    //                    }
    //                    else
    //                    {
    //                        entSalesOrderDTL.Rate = dtl.Rate;
    //                        entSalesOrderDTL.Qty = dtl.Qty;
    //                        entSalesOrderDTL.FreeQty = 0;
    //                        entSalesOrderDTL.Amount = dtl.Rate * dtl.Qty;
    //                    }

    //                    entSalesOrderDTL.SpcialDiscount = dtl.DiscAmount;
    //                    entSalesOrderDTL.DiscountPerc = dtl.DiscPercentage;
    //                    entSalesOrderDTL.SlabDiscountPerc = 0;
    //                    entSalesOrderDTL.SlabDiscount = 0;
    //                    entSalesOrderDTL.AddnlDiscount = 0;
    //                    entSalesOrderDTL.TaxableAmount = entSalesOrderDTL.Amount - entSalesOrderDTL.SpcialDiscount;
    //                    //if (dtl.InclusiveRate != 0)
    //                    //{
    //                    //    entSalesOrderDTL.InclusiveRate = dtl.InclusiveRate;
    //                    //}
    //                    //else
    //                    {
    //                        entSalesOrderDTL.InclusiveRate = dtl.Rate;
    //                    }
    //                    Slab _gstslab = Common.GetGSTSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                    Slab _vatSlab = Common.GetVATSlabFromProduct(entSalesOrderDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                    Slab _cessSlab = Common.GetAdditionalTaxFromProduct(entSalesOrderDTL.FK_ProductID.Value, ENTransactionType.Sales);
    //                    if (_cessSlab != null && dtl.CESSAmount != 0)
    //                    {
    //                        entSalesOrderDTL.AddnlTaxAmount = dtl.CESSAmount;
    //                        entSalesOrderDTL.AddnlTaxPerc = _cessSlab.Value;
    //                        entSalesOrderDTL.FK_AddnlTaxSlabID = _cessSlab.id;
    //                    }
    //                    else
    //                    {
    //                        entSalesOrderDTL.AddnlTaxAmount = 0;
    //                        entSalesOrderDTL.AddnlTaxPerc = 0;
    //                    }
    //                    if (_gstslab != null && dtl.GSTAmount != 0)
    //                    {
    //                        entSalesOrderDTL.CGSTPerc = _gstslab.Value / 2;
    //                        entSalesOrderDTL.CGSTAmount = (dtl.GSTAmount / 2);
    //                        entSalesOrderDTL.SGSTPerc = _gstslab.Value / 2;
    //                        entSalesOrderDTL.SGSTAmount = entSalesOrderDTL.CGSTAmount;
    //                        entSalesOrderDTL.FK_GSTSlabID = _gstslab.id;
    //                    }
    //                    else
    //                    {
    //                        entSalesOrderDTL.CGSTPerc = 0;
    //                        entSalesOrderDTL.CGSTAmount = 0;
    //                        entSalesOrderDTL.SGSTPerc = 0;
    //                        entSalesOrderDTL.SGSTAmount = 0;
    //                        entSalesOrderDTL.IGSTPerc = 0;
    //                        entSalesOrderDTL.IGSTAmount = 0;
    //                    }
    //                    if (_vatSlab != null && dtl.VATAmount != 0)
    //                    {
    //                        entSalesOrderDTL.VATPerc = _vatSlab.Value;
    //                        entSalesOrderDTL.VATAmount = dtl.VATAmount;
    //                        entSalesOrderDTL.FK_VATSlabID = _vatSlab.id;
    //                    }
    //                    else
    //                    {
    //                        entSalesOrderDTL.VATPerc = 0;
    //                        entSalesOrderDTL.VATAmount = 0;
    //                    }

    //                    entSalesOrderDTL.ExcisePerc = 0;
    //                    entSalesOrderDTL.ExciseAmount = 0;
    //                    entSalesOrderDTL.Tax1Perc = 0;
    //                    entSalesOrderDTL.Tax1Amount = 0;
    //                    entSalesOrderDTL.Tax2Perc = 0;
    //                    entSalesOrderDTL.Tax2Amount = 0;
    //                    entSalesOrderDTL.Tax3Perc = 0;
    //                    entSalesOrderDTL.Tax3Amount = 0;

    //                    entSalesOrderDTL.AddnlDiscPerc = 0;

    //                    entSalesOrderDTL.NetAmount = entSalesOrderDTL.TaxableAmount + entSalesOrderDTL.AddnlTaxAmount
    //                        + entSalesOrderDTL.CGSTAmount + entSalesOrderDTL.SGSTAmount + entSalesOrderDTL.VATAmount;
    //                    if (blnNewItem)
    //                    {
    //                        db.SalesOrderDTLs.AddObject(entSalesOrderDTL);
    //                    }
    //                    else
    //                    {
    //                        db.ObjectStateManager.ChangeObjectState(entSalesOrderDTL, System.Data.EntityState.Modified);
    //                    }

    //                }
    //                db.SaveChanges();
    //            }
    //            return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
    //        }
    //        catch(Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesOrder/Delete")]
    //    public HttpResponseMessage PostDelete([FromBody] SearchOrder search)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            atACCContextEntities db = atContext.CreateContext();
    //            SalesOrderHDR entSalesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == search.OrderID).SingleOrDefault();
    //            if (entSalesOrderHDR != null)
    //            {
    //                int hdrid = entSalesOrderHDR.id;
    //                // Deleting Old Mappings
    //                List<SalesOrderDTL> entSalesOrderDTLs = db.SalesOrderDTLs.Where(x => x.FK_SalesOrderHDRID == entSalesOrderHDR.id).ToList();
    //                foreach (SalesOrderDTL SalesOrderDTL in entSalesOrderDTLs)
    //                {
    //                    if (SalesOrderDTL.FK_ProductID != null)
    //                        db.SalesOrderDTLs.DeleteObject(SalesOrderDTL);
    //                }
    //                //foreach (SalesOrderAdjustment salesAdj in entSalesOrderAdjustments)
    //                //{
    //                //    db.SalesOrderAdjustments.DeleteObject(salesAdj);
    //                //}
    //                //foreach (SalesOrderAnalysisDTL salesAnalysis in entSalesOrderAnalysisDTLs)
    //                //{
    //                //    db.SalesOrderAnalysisDTLs.DeleteObject(salesAnalysis);
    //                //}
    //                ANIHelper aniHelper = new ANIHelper();
    //                aniHelper.DeleteVoucher(entSalesOrderHDR.FK_VoucherHdrID, ref db);

    //                db.SalesOrderHDRs.DeleteObject(entSalesOrderHDR);
    //                db.SaveChanges();
    //                db.Dispose();

    //                return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully");
    //            }
    //            else
    //            {
    //                return Request.CreateResponse(HttpStatusCode.NotFound, "Order Not Found");
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }
    //    [Route("api/SalesOrder/Show")]
    //    public HttpResponseMessage PostShowOrder([FromBody] SearchOrder search)
    //    {
    //        try
    //        {
    //            SqlHelper.InitEntityConnectionString();
    //            using (atACCContextEntities db = atContext.CreateContext())
    //            {
    //                if (db == null)
    //                    return Request.CreateResponse(HttpStatusCode.NotFound, "db null");
    //                SalesOrderHDR salesOrderHDR = db.SalesOrderHDRs.Where(x => x.VANSalesVoucherNo == search.OrderID).SingleOrDefault();
    //                if (salesOrderHDR != null)
    //                {
    //                    var dtls = (from dtl in db.SalesOrderDTLs
    //                                join p in db.Products on dtl.FK_ProductID equals p.id
    //                                where dtl.FK_SalesOrderHDRID == salesOrderHDR.id
    //                                select new { dtl, p }).ToList();
    //                    dtls.ForEach(x =>
    //                    {
    //                        x.dtl.ProductCode = x.p.Code;
    //                        x.dtl.ProductName = x.p.Name;
    //                    });
    //                    List<SalesOrderDTL> salesOrderDTLs = dtls.Select(x => x.dtl).ToList();
    //                    List<Product> products = dtls.Select(x => x.p).ToList();
    //                    List<OrderDTL> orderDTLs = salesOrderDTLs.Select(x => new OrderDTL()
    //                    {
    //                        SlNo = x.SlNo.GetValueOrDefault(),
    //                        ItemID = x.FK_ProductID.Value,
    //                        Code = x.ProductCode,
    //                        ItemName = x.ProductName,
    //                        Description = products.FirstOrDefault(y=> y.id == x.FK_ProductID.Value).Description,
    //                        Qty = (x.FreeQty.GetValueOrDefault() == 0 ? x.Qty.GetValueOrDefault() : x.FreeQty.GetValueOrDefault()),
    //                        Rate = (x.FreeQty.GetValueOrDefault() == 0 ? x.Rate.GetValueOrDefault() : 0),
    //                        Amount = x.Amount.GetValueOrDefault(),
    //                        UnitID = (x.FK_UnitID ?? 0),
    //                        UnitName = Common.GetUnitName(db, x.FK_UnitID ?? 0),
    //                        CESSAmount = x.AddnlTaxAmount ?? 0,
    //                        DiscAmount = x.SpcialDiscount ?? 0,
    //                        DiscPercentage = x.DiscountPerc ?? 0,
    //                        GSTAmount = x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0,
    //                        VATAmount = x.VATAmount ?? 0,
    //                        Total = (x.Amount ?? 0) - (x.SpcialDiscount ?? 0) + (x.VATAmount ?? 0) + (x.CGSTAmount ?? 0 + x.SGSTAmount ?? 0 + x.IGSTAmount ?? 0) + (x.AddnlTaxAmount ?? 0)
    //                    }).ToList();
    //                    ANIHelper aniHelper = new ANIHelper();
    //                    OrderHDR orderHDR = new OrderHDR()
    //                    {
    //                        OrderID = salesOrderHDR.VANSalesVoucherNo,
    //                        BillAmount = salesOrderHDR.GrandTotal.GetValueOrDefault(),
    //                        CustomerID = (salesOrderHDR.FK_CashAccountID ?? 0),
    //                        CustomerName = aniHelper.getLedNameFromAccountID(salesOrderHDR.FK_CashAccountID ?? 0),
    //                        UserID = salesOrderHDR.LoginUserID.GetValueOrDefault(),
    //                        DeliveryDate = (salesOrderHDR.DeliveryDate ?? salesOrderHDR.VoucherDate).Value.ToString("yyyy-MM-dd hh:mm:ss"),
    //                        OrderingDate = salesOrderHDR.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
    //                        Remarks = salesOrderHDR.Remarks ?? "",
    //                        SalesTypeID = salesOrderHDR.FK_SalesType.GetValueOrDefault(),
    //                        Items = orderDTLs,
    //                        UpdatedTime = salesOrderHDR.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
    //                        TotalDiscount = orderDTLs.Sum(x => x.DiscAmount),
    //                        TotalTax = orderDTLs.Sum(x => x.VATAmount + x.GSTAmount + x.CESSAmount)
    //                    };

    //                    return Request.CreateResponse(HttpStatusCode.OK, orderHDR);
    //                }
    //                else
    //                {
    //                    return Request.CreateResponse(HttpStatusCode.NotFound, "Order with OrderID " + search.OrderID + " not found.");
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesOrder/ShowAll")]
    //    public HttpResponseMessage PostShowAllOrder([FromBody] SearchOrder search)
    //    {
    //        try
    //        {
    //            SqlHelper sqlHelper = new SqlHelper();
    //            DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as OrderID,VoucherNo, VoucherDate as OrderDate,isnull(DeliveryDate,VoucherDate) DeliveryDate ,GrandTotal, AL.LedgerName as CustomerName , Br.Name as Depot
    //                            from TB_ANI_SalesOrderHDR Hdr 
    //                            join TB_ANI_AccountLedger AL on Hdr.FK_CashAccountID = AL.id
    //                            join TB_ADM_Branch Br on Hdr.FK_DepoBranchID = Br.id
    //                            left join (select distinct FK_SalesOrderHDRID from TB_ANI_OrderSalesMapping ) Billed on Billed.FK_SalesOrderHDRID = Hdr.id
    //                            where Hdr.VANSalesVoucherNo is not null and Hdr.FK_SalesmanID = " + search.Employee_Id +" and CONVERT(date, Hdr.VoucherDate) between '" + search.FromDate.Value.ToString("yyyy-MM-dd") + "' and '" 
    //                            + search.ToDate.Value.ToString("yyyy-MM-dd") + "' and Billed.FK_SalesOrderHDRID is " + (search.Billed == 1 ? "not": "") + @" null 
    //                            and  AL.LedgerName like '%" + search.CustomerName + "%'");
    //            ResultSummary result = new ResultSummary
    //            {
    //                Data = rs,
    //                TotalGrandTotal = rs.Compute("Sum(GrandTotal)", "").ToString().ToDecimal()
    //            };

    //            return Request.CreateResponse(HttpStatusCode.OK, result);
    //        }
    //        catch(Exception ex)
    //        {
    //            return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
    //        }
    //    }

    //    [Route("api/SalesOrder/ShowDetail")]
    //    public HttpResponseMessage PostShowDetail([FromBody] SearchInoice search)
    //    {
    //        try
    //        {
    //            SqlHelper sqlHelper = new SqlHelper();
    //            DataTable rs = sqlHelper.FillData(@"select Hdr.VANSalesVoucherNo as OrderID,Hdr.VoucherNo, Hdr.VoucherDate as OrderDate, isnull(Dtl.SlNo,0) SlNo,P.Code,P.Name as Product,PG.Name as ProductGroup, Dtl.Qty,ISNULL(Dtl.FreeQty,0) as Free, isnull(PU.Name,'Default') Unit, Dtl.Rate,(Dtl.SpcialDiscount + Dtl.SlabDiscount + Dtl.AddnlDiscount) Discount, Dtl.VATAmount VAT, Dtl.NetAmount 
    //                                from TB_ANI_SalesOrderHDR Hdr
    //                                join TB_ANI_SalesOrderDTL Dtl on Hdr.id = Dtl.FK_SalesOrderHDRID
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



    //}
    public class SearchOrder
    {
        public string OrderID { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Billed { get; set; }
        public string CustomerName { get; set; }
        public int Employee_Id { get; set; }
    }
}
