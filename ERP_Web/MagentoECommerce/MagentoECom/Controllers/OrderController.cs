using DbModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Data;
namespace MagentoECom.Controllers
{
    public class OrderController : ApiController
    {
        public OrderResponse Get(OrderRequest req)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                DbEntities db = DbContext.NewContext(sqlHelper.getConnectionString());
                Company company = db.Companies.FirstOrDefault();
                Common.LoadLogInSettings(db, 1112);
                Party party = Common.GetParty(db, req);
                bool NewRecord = true;
                int iSalesOrderTransType = 381;
                int iSalesTypeNone = 487;
                int iDepoID = Convert.ToInt32(sqlHelper.ExecuteScalar("select id  from TB_ADM_Branch where code = '" + req.Store + "'"));
                int iCurrencyID = Convert.ToInt32(sqlHelper.ExecuteScalar("select FK_Currency from TB_ADM_Company"));
                decimal dcGrandTotal = Convert.ToDecimal(req.items.Sum(x => x.itemQty * x.itemPrice - x.itemDiscountAmount + x.vatAmount));
                int iCashAccID = party.FK_Account ?? 0;
                int iSalesAccID = 30;
                SalesOrderHDR entSalesOrderHDR = new SalesOrderHDR();
                List<SalesOrderDTL> entSalesOrderDTLs = new List<SalesOrderDTL>();
                List<SalesOrderDTL> entOldSalesOrderDTLs = new List<SalesOrderDTL>();
                try
                {

                    #region Saving Sales Order  Hdr Entity
                    entSalesOrderHDR.ContextID = Common.iContextID;
                    entSalesOrderHDR.LocationID = Common.LoginLocationID;
                    entSalesOrderHDR.LoginUserID = Common.LoginUserID;
                    entSalesOrderHDR.FinancialPeriodID = Common.FiscalPeriodID;
                    entSalesOrderHDR.VoucherNo = Common.getSequenceNo(iSalesOrderTransType, iSalesTypeNone, iDepoID,"", Common.FiscalPeriodID);
                    entSalesOrderHDR.VoucherDate = req.OrderDateTime;

                    entSalesOrderHDR.FK_DepoBranchID = iDepoID;
                    entSalesOrderHDR.GrandTotal = dcGrandTotal;
                    entSalesOrderHDR.AddnlRoundoff = 0;
                    entSalesOrderHDR.FK_CashAccountID = iCashAccID;

                    entSalesOrderHDR.FK_SalesType = iSalesTypeNone;
                    entSalesOrderHDR.FK_SalesAccountID = iSalesAccID;
                    entSalesOrderHDR.FK_CurrencyHdrID = iCurrencyID;
                    entSalesOrderHDR.ExRate = 1;
                    entSalesOrderHDR.DueDays = 0;
                    entSalesOrderHDR.PartysName = "";
                    entSalesOrderHDR.AddnlDiscount = 0;
                    entSalesOrderHDR.AddnlDiscountPerc = 0;
                    entSalesOrderHDR.FK_SalesmanID = null;
                    entSalesOrderHDR.FK_AgentID = null;
                    entSalesOrderHDR.FK_DoctorID = null;
                    entSalesOrderHDR.MobileNumber = "";
                    entSalesOrderHDR.CardNumber = "";
                    entSalesOrderHDR.CashReceivedAmount = 0;
                    entSalesOrderHDR.Sanctioned = true;
                    entSalesOrderHDR.VANSalesVoucherNo =  req.OrderId;
                    entSalesOrderHDR.Remarks = req.comment;

                    entSalesOrderHDR.ShippingContactPerson = req.shippingAddress.firstName + " " + req.shippingAddress.lastName;
                    entSalesOrderHDR.ShippingAddress1 = req.shippingAddress.Address1;
                    entSalesOrderHDR.ShippingAddress2 = req.shippingAddress.Address2;
                    entSalesOrderHDR.ShippingAddress3 = req.shippingAddress.City;
                    entSalesOrderHDR.Note1 = req.shippingAddress.State;
                    entSalesOrderHDR.Note2 = req.shippingAddress.postcode.ToString();
                    entSalesOrderHDR.Note3 = req.shippingAddress.emailAddress;
                    entSalesOrderHDR.Note4 = req.shippingAddress.phoneNumber.ToString();
                    entSalesOrderHDR.Note5 = req.shippingAddress.latitude.ToString() + " " + req.shippingAddress.Longitude.ToString();
                    
                    if (NewRecord)
                    {
                        db.SalesOrderHDRs.AddObject(entSalesOrderHDR);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entSalesOrderHDR, System.Data.EntityState.Modified);
                    }
                    #endregion
                    #region Removing Deleted Grid Items
                    var a1 = entOldSalesOrderDTLs.Select(x => new { id = x.id });
                    var a2 = entSalesOrderDTLs.Select(y => new { id = y.id });
                    var deletedItems = a1.Except(a2);
                    foreach (var deletedItem in deletedItems)
                    {
                        SalesOrderDTL delItem = entOldSalesOrderDTLs.Where(x => x.id == deletedItem.id).First();
                        db.SalesOrderDTLs.DeleteObject(delItem);
                        entSalesOrderDTLs.Remove(delItem);
                    }
                    #endregion

                    #region Adding or Updating SalesOrderDTLs
                    int iSlNo = 1;
                    foreach (OrderItem item in req.items)
                    {
                        int iProductID = Convert.ToInt32(sqlHelper.ExecuteScalar("select id from TB_ADM_Product where code = '"+ item.itemSku +"' "));
                        int iUnitID = Convert.ToInt32(sqlHelper.ExecuteScalar("select id from TB_ADM_ProductUnits where isBaseUnit = 1 and FK_ProductID = " + iProductID));
                        int iVATSlabID = Convert.ToInt32(sqlHelper.ExecuteScalar("select top 1 id from TB_ADM_Slab where Value = " + item.vatValue));
                        if (iProductID != 0)
                        {
                            SalesOrderDTL dtl = new SalesOrderDTL
                            {
                                FK_SalesOrderHDRID = entSalesOrderHDR.id,
                                ContextID = Common.iContextID,
                                LocationID = Common.LoginLocationID,
                                LoginUserID = Common.LoginUserID,
                                SlNo = iSlNo++,
                                FK_ProductID = iProductID,
                                FK_RateID = null,
                                FK_BatchID = null,
                                FK_UnitID = iUnitID == 0 ? null : (int?)iUnitID,
                                Rate = item.itemPrice,
                                Qty = item.itemQty,
                                ItemNote = item.itemComment,
                                DiscountPerc = item.itemDiscountPercentage,
                                SpcialDiscount = item.itemDiscountAmount,
                                VATPerc = item.vatValue,
                                VATAmount = item.vatAmount,
                                FK_VATSlabID = iVATSlabID == 0 ? null : (int?)iVATSlabID
                            };

                            dtl.SlabDiscountPerc = dtl.SlabDiscount = dtl.AddnlDiscPerc = dtl.AddnlDiscount = 0;                            
                            dtl.Amount = dtl.Rate * dtl.Qty;                            
                            dtl.TaxableAmount = dtl.Amount - dtl.SpcialDiscount;
                            dtl.CGSTPerc = dtl.SGSTPerc = dtl.IGSTPerc = 0;
                            dtl.CGSTAmount = dtl.SGSTAmount = dtl.IGSTAmount = 0;                            
                            dtl.ExcisePerc = dtl.Tax1Perc = dtl.Tax2Perc = dtl.Tax3Perc = dtl.AddnlTaxPerc  = 0;
                            dtl.ExciseAmount = dtl.Tax1Amount = dtl.Tax2Amount = dtl.Tax3Amount = dtl.AddnlTaxAmount = 0;
                            dtl.InclusiveRate = dtl.Rate;
                            dtl.NetAmount = dtl.TaxableAmount + dtl.VATAmount;
                            
                            db.SalesOrderDTLs.AddObject(dtl);
                        }
                    }
                    #endregion
                    
                    db.SaveChanges();

                    OrderResponse orderResponse = new OrderResponse { OrderId = req.OrderId, Status = true };
                    return orderResponse;
                }

                catch (UpdateException updEx)
                {
                    db.DetachAllEntities();
                    if (updEx.InnerException != null)
                    {
                        if (updEx.InnerException.Message.Contains("UC_SalesOrderVoucherNo"))
                        {
                            
                            return Get(req);
                        }
                    }

                    OrderResponse orderResponse = new OrderResponse { OrderId = req.OrderId, Status = false };
                    return orderResponse;

                }
                catch (Exception ex)
                {
                    OrderResponse orderResponse = new OrderResponse { OrderId = req.OrderId, Status = false };
                    return orderResponse;

                }

            }
            catch (Exception ex)
            {
                OrderResponse res = new OrderResponse { OrderId = req.OrderId, Status = false };
                return res;
            }

        }
        public OrderResponse Post(OrderRequest req)
        {
            return Get(req);
        }
    }
}