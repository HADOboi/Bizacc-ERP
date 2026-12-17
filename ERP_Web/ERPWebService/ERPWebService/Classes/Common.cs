
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Data.Objects;

using ERPWebAPI.Models;
using static System.Collections.Specialized.BitVector32;
using System.Data.SqlClient;
using System.Data.Entity;

namespace ERPWebAPI
{
    public static class  Common
    {
        public static Employee LogInEmployee { get; set; }
        public static int LoginUserID { get; set; }
        public static int LoginSessionID { get; set; }
        public static int CurrentFiscalPeriodID { get; set; }
        public static int LoginLocationID { get; set; }
        public static int CompanyCurrencyID { get; set; }
        public static bool blnUnitWiseRate { get; set; }
        public static bool blnInclusiveRateInSales { get; set; }
        public static bool blnInclusiveRateInPurchase { get; set; }
        public static string entityConnectionString { get; set; }
        public static int GetLocationFromDepo(int iDepoID)
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.FillData(@" select b1.id, b1.[FK_BranchType] from [TB_ADM_Branch] b1 join [TB_ADM_Branch] b2 on b1.id = b2.FK_Under where b2.id = " + iDepoID);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["FK_BranchType"].ToInt32() != (int)ENBranchType.Depot)
                    return dt.Rows[0]["id"].ToInt32();
                else
                    return GetLocationFromDepo(dt.Rows[0]["id"].ToInt32());
            }
            else
            {
                return 3; //Main Branch
            }
        }
        public static int GetDepoFromBranch(int iBranch)
        {
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dt = sqlHelper.FillData(@" select id, FK_BranchType from TB_ADM_Branch where FK_Under = " + iBranch);
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["FK_BranchType"].ToInt32() == (int)ENBranchType.Depot)
                    return dt.Rows[0]["id"].ToInt32();
                else
                    return GetDepoFromBranch(dt.Rows[0]["id"].ToInt32());
            }
            else
            {
                return 8; //Main Branch
            }
        }
        public static int GetMaxFiscalPeriod()
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.ExecuteScalar(@" select max(id) as id from TB_ADM_FinanPeriod ").ToInt32();
        }

        public static string GetSeqNo(string svno, int iSalesType, int iDepoID, int iFiscalPeriodID, ENTransactionType transType)
        {
            try
            {                
                DataTable dtSeq = new DataTable();

                SqlHelper sqlHelper = new SqlHelper();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", (int)transType);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", iSalesType);
                SqlParameter paramDepoID = new SqlParameter("DepoID", iDepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", svno);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFiscalPeriodID);
                SqlParameter paramLocationID = new SqlParameter("LocationID", LoginLocationID);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramTransactionTypeID);
                sqlParameters.Add(paramSalesOrPurchaseTypeID);
                sqlParameters.Add(paramDepoID);
                sqlParameters.Add(paramInputVNo);
                sqlParameters.Add(paramFiscalPeriodID);
                sqlParameters.Add(paramLocationID);

                dtSeq = sqlHelper.ExecuteProcedure("sp_GetSequenceNumber", sqlParameters).Tables[0];
                if (dtSeq.Rows.Count > 0)
                {
                    return dtSeq.Rows[0][0].ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void SaveInventory(ref ERPEntities db, ENTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            if (IsInventoryAlreadyPosted(transType, invtDTL)) { return; }
            
            decimal dcStock = (invtDTL.Qty ?? 0) + (invtDTL.FreeQty ?? 0);
            if (dcStock != 0)
            {
                int iSign = transType.ToInOrOut();
                ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == invtDTL.FK_ProductID && x.id == invtDTL.FK_UnitID).SingleOrDefault();
                decimal dcCF = productUnit == null ? 1 : productUnit.CF.ToDecimal();
                Inventory inventory = GetInventoryMatched(ref db, transType, invtHDR, invtDTL);
                if (inventory != null)
                {
                    inventory.Stock += dcStock * dcCF * iSign;
                }
                else
                {
                    int? iSuppAccID = null;
                    inventory = new Inventory()
                    {
                        LocationID = invtHDR.LocationID,
                        InvDate = invtHDR.VoucherDate.ToDateTime().Date,
                        FK_DepoID = invtHDR.FK_DepoBranchID,
                        FK_ProductID = invtDTL.FK_ProductID,
                        FK_BatchID = (invtDTL.FK_BatchID ?? null),
                        UserType1 = (invtDTL.UserType1 ?? null),
                        UserType2 = (invtDTL.UserType2 ?? null),
                        UserType3 = (invtDTL.UserType3 ?? null),
                        UserType4 = (invtDTL.UserType4 ?? null),
                        FK_TransactionTypeID = (int)transType,
                        FK_SupplierAccountID = (iSuppAccID ?? null),
                        Stock = dcStock * dcCF * iSign
                    };
                    db.Inventories.Add(inventory);
                }
            }



        }
        private static Inventory GetInventoryMatched(ref ERPEntities db, ENTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            int? iSuppAccID = null;
            Inventory inventory = db.Inventories.Where(x =>
                        x.InvDate == DbFunctions.TruncateTime(invtHDR.VoucherDate) &&
                        x.FK_DepoID == invtHDR.FK_DepoBranchID &&
                        x.FK_ProductID == invtDTL.FK_ProductID &&
                        x.FK_TransactionTypeID == (int)transType &&
                        ((x.LocationID == invtHDR.LocationID) || (x.LocationID == null && invtHDR.LocationID == null)) &&
                        ((x.FK_BatchID == invtDTL.FK_BatchID) || (x.FK_BatchID == null && invtDTL.FK_BatchID == null)) &&
                        ((x.UserType1 == invtDTL.UserType1) || (x.UserType1 == null && invtDTL.UserType1 == null)) &&
                        ((x.UserType2 == invtDTL.UserType2) || (x.UserType2 == null && invtDTL.UserType2 == null)) &&
                        ((x.UserType3 == invtDTL.UserType3) || (x.UserType3 == null && invtDTL.UserType3 == null)) &&
                        ((x.UserType4 == invtDTL.UserType4) || (x.UserType4 == null && invtDTL.UserType4 == null)) &&
                        ((x.FK_SupplierAccountID == iSuppAccID) || ((x.FK_SupplierAccountID == null || x.FK_SupplierAccountID == 0) && iSuppAccID == null))
                        ).FirstOrDefault();
            return inventory;
        }
        private static void GetOldInventory(ENTransactionType transType, int iTransID, int iTransDtlID, out IInventoryHDR invtHDR, out IInventoryDTL2 invtDTL)
        {
            int iHdrId, iDtlId;
            ERPEntities oldDb = new ERPEntities();
            switch (transType)
            {
                
                case ENTransactionType.Sales:
                    invtHDR = oldDb.SalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
                    invtDTL = oldDb.SalesDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
                    if (invtHDR == null) { return; }
                    //#region Filling Delivery Note Sales Mapping DTL
                    //iHdrId = invtHDR.id;
                    //iDtlId = invtDTL.id;
                    //DeliveryNoteSalesMapping deliveryNoteSalesMapp = oldDb.DeliveryNoteSalesMappings
                    //            .Where(x => x.FK_SalesHDRID == iHdrId && x.FK_SalesDTLID == iDtlId).SingleOrDefault();
                    //if (deliveryNoteSalesMapp != null)
                    //{
                    //    ((SalesDTL)invtDTL).DeliveryNoteHDRID = deliveryNoteSalesMapp.FK_DeliveryNoteHDRID;
                    //    ((SalesDTL)invtDTL).DeliveryNoteDTLID = deliveryNoteSalesMapp.FK_DeliveryNoteDTLID;
                    //}
                    //#endregion
                    break;
                
                default:
                    invtHDR = null;
                    invtDTL = null;
                    break;
            }
        }
        private static bool IsInventoryAlreadyPosted(ENTransactionType transType, IInventoryDTL2 invtDTL)
        {
            if (transType == ENTransactionType.Sales)
            {
                SalesDTL dtl = (SalesDTL)invtDTL;
                return dtl.DeliveryNoteDTLID != null;
            }
            //else if (transType == ENMVMTTransactionType.DeliveryNote)
            //{
            //    DeliveryNoteDTL dtl = (DeliveryNoteDTL)invtDTL;
            //    return dtl.SalesDTLID != null;
            //}
            //else if (transType == ENMVMTTransactionType.Purchase)
            //{
            //    PurchaseDTL dtl = (PurchaseDTL)invtDTL;
            //    return dtl.MaterialReceiptDTLID != null;
            //}
            //else if (transType == ENMVMTTransactionType.MaterialReceipt)
            //{
            //    MaterialReceiptDTL dtl = (MaterialReceiptDTL)invtDTL;
            //    return dtl.PurchaseDTLID != null;
            //}
            else { return false; }
        }
        public static void DeleteInventory(ref ERPEntities db, ENTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            IInventoryHDR oldInventHdr;
            IInventoryDTL2 oldInventDtl;
            GetOldInventory(transType, invtHDR.id, invtDTL.id, out oldInventHdr, out oldInventDtl);
            if (oldInventHdr == null || oldInventDtl == null) { return; }
            if (IsInventoryAlreadyPosted(transType, oldInventDtl)) { return; }

            decimal dcStock = (oldInventDtl.Qty ?? 0) + (oldInventDtl.FreeQty ?? 0);
            if (dcStock != 0)
            {
                int iSign = transType.ToInOrOut();
                decimal dcCF = GetUnitCF(db, oldInventDtl.FK_ProductID, oldInventDtl.FK_UnitID);
                Inventory inventory = GetInventoryMatched(ref db, transType, oldInventHdr, oldInventDtl);
                if (inventory != null)
                {
                    inventory.Stock -= dcStock * dcCF * iSign;
                }

            }

        }
        public static void UpdateInventory(ref ERPEntities db, ENTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            DeleteInventory(ref db, transType, invtHDR, invtDTL);
            SaveInventory(ref db, transType, invtHDR, invtDTL);
        }
        public static bool isUnderCashInHand(int iAccountID)
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", (int)ENAccountGroups.CashinHand));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);

            DataView dv = ds.Tables[0].DefaultView;
            dv.RowFilter = "id = " + iAccountID;
            if (dv.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public static void LoadGlobalVariables(ERPEntities db, int  iUserID, int iBranchID)
        {
            Company company = db.Companies.SingleOrDefault();
            LogInEmployee = (from e in db.Employees
                             join lu in db.LoginUsers on e.id equals lu.FK_EmployeeID
                             where lu.id == iUserID
                             select e).SingleOrDefault();
            if (LogInEmployee == null)
            {
                throw new Exception("Salesman is not set for the user");
            }
            Common.LoginUserID = iUserID;
            Common.LoginSessionID = GetSessionID(db, iUserID);
            Common.CurrentFiscalPeriodID = Common.GetMaxFiscalPeriod();
            Common.LoginLocationID = iBranchID;
            Common.CompanyCurrencyID = company.FK_Currency ?? 0;
        }
        public static int GetSessionID(ERPEntities db, int _userID)
        {
            int iSessionID;
            {
                List<Session> sessions = db.Sessions.Where(x => x.FK_LoginUserID == _userID
                && x.FK_MVStatus == (int)ENSessionStatus.Open).ToList();
                if (sessions.Any()) // Check for Any Open Session
                {
                    iSessionID = sessions.FirstOrDefault().id;
                }
                else // Create New Session
                {
                    decimal dcmOpeningCashBalance = 0;
                    
                    Session _session = new Session();
                    _session.FK_LoginUserID = _userID;
                    _session.LocationID = Common.LoginLocationID;
                    _session.DateFrom = DateTime.Now;
                    _session.FK_MVStatus = (int)ENSessionStatus.Open;
                    _session.OpeningCash = dcmOpeningCashBalance;
                    db.Sessions.Add(_session);                    
                    db.SaveChanges();
                    iSessionID = _session.id;
                }
            }
            return iSessionID;
        }
        
        public static Slab GetVATSlabFromProduct(ERPEntities db, int iProductID, ENTransactionType transType)
        {
            Slab _slab;
            _slab = (from slab in db.Slabs
                     join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                     where prdSlab.FK_ProductID == iProductID
                     && prdSlab.FK_MasterValueTransactionType == (int)transType
                     && prdSlab.FK_MasterValueSlabTypeID == (int)ENSlabType.VAT
                     select slab).FirstOrDefault();
            return _slab;
        }
        
        public static string GetUnitName(ERPEntities db, int iUnitID)
        {
            ProductUnit unit = db.ProductUnits.SingleOrDefault(x => x.id == iUnitID);
            return unit == null ? "Default" : unit.Name;
            
        }
        public static Int32 ToInt32(this object obj)
        {
            try
            {
                if (obj == null || obj.ToString().Trim() == "")
                    return 0;
                else
                    return Convert.ToInt32(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static int ToInOrOut(this ENTransactionType enm)
        {
            return  -1;
        }

        public static decimal GetUnitCF(ERPEntities db, int? iProductID, int? iUnitID)
        {
            if (iUnitID == null) { return 1; }
            ProductUnit productUnit = db.ProductUnits.Where(x => x.id == iUnitID && x.FK_ProductID == iProductID).SingleOrDefault();
            return productUnit != null ? productUnit.CF.ToDecimal() : 1;
        }
        public static Decimal ToDecimal(this decimal? obj)
        {
            return Convert.ToDecimal(obj);
        }
        public static Decimal ToDecimal(this string obj)
        {
            return Convert.ToDecimal(obj);
        }
        public static DateTime ToDateTime(this DateTime? Obj)
        {
            if (Obj == null) { return DateTime.Now; }
            return (DateTime)Obj;
        }
        public static ProductRates GetDefaultRate(ERPEntities db, int iProductID)
        {
            ProductRates productRate = db.ProductRates.Where(x =>
                    x.FK_ProductID == iProductID &&
                    x.FK_BatchID == null &&
                    x.FK_RateID == null &&
                    x.FK_UnitID == null &&
                    x.isDefault == true
                    ).SingleOrDefault();
            return productRate == null ? new ProductRates() : productRate;
        }
        public static ProductRates GetDefaultRate(ERPEntities db, int iProductID, int? iBatchID, int? iUnitID, int? iRateID)
        {
            List<ProductRates> productRates = db.ProductRates.Where(x =>
                    x.FK_ProductID == iProductID &&
                    x.isDefault == true
                    ).ToList();
            if (iBatchID != null && productRates.Any(x => x.FK_BatchID == iBatchID))
            {
                productRates = productRates.Where(x => x.FK_BatchID == iBatchID).ToList();
            }
            else
            {
                productRates = productRates.Where(x => x.FK_BatchID == null).ToList();
            }

            if (iRateID != null && productRates.Any(x => x.FK_RateID == iRateID))
            {
                productRates = productRates.Where(x => x.FK_RateID == iRateID).ToList();
            }
            else
            {
                productRates = productRates.Where(x => x.FK_RateID == null).ToList();
            }

            ProductRates productRate;
            if (iUnitID != null && productRates.Any(x => x.FK_UnitID == iUnitID))
            {
                productRate = productRates.Where(x => x.FK_UnitID == iUnitID).FirstOrDefault();
            }
            else
            {
                productRate = productRates.Where(x => x.FK_UnitID == null).FirstOrDefault();
                if (productRate != null && iUnitID != null)
                {
                    decimal dcCF = GetUnitCF(db, iProductID, iUnitID);
                    productRate.PurchaseRate = productRate.PurchaseRate * dcCF;
                    productRate.SalesRate = productRate.SalesRate * dcCF;
                    productRate.MRPRate = productRate.MRPRate * dcCF;
                    productRate.MinimumSalesRate = productRate.MinimumSalesRate * dcCF;
                }
            }

            if (productRate == null)
            {
                productRate = new ProductRates();
            }
            return productRate;
        }

        public static void UpdatePartyBalanceInTransactionHDR(ERPEntities db, ENTransactionType transType, int iTransID)
        {

            decimal PartyBalance = 0;
            int TransactionTypeID = 0;
            int TransactionID = 0;
            switch (transType)
            {

                case ENTransactionType.Sales:
                    {
                        SalesHDR hdr = db.SalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
                        if (hdr != null)
                        {
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 1; TransactionID = hdr.id;
                        }
                        break;
                    }

                default:
                    break;
            }
            DataSet ds = new DataSet();
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("PartyBalance", PartyBalance));
            sqlParameters.Add(new SqlParameter("TransactionID", TransactionID));
            sqlParameters.Add(new SqlParameter("TransactionTypeID", TransactionTypeID));
            sqlh.ExecuteProcedure("SPUpdatePartyBalance", sqlParameters);
            db.SaveChanges();
        }
        public static decimal getAccountBalance(int AccountID)
        {
            //string sql = @"select sum(isnull(dtl.HomeCurrencyAmount,0)) from TB_ANI_VoucherHDR hdr
            //	inner join TB_ANI_VoucherDTL dtl on hdr.id = dtl.FK_VoucherHDRID
            //	where dtl.FK_AccountID = '" + AccountID + "' ";
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>
            {
                new SqlParameter("@AccountID", AccountID)
            };
            DataSet ds = _sqlhelper.ExecuteProcedure("SPGetAccountBalance", sqlParameters);
            return ds.Tables[0].Rows[0][0].ToString2().ToDecimal();
        }
        public static string ToString2(this Object _obj)
        {

            if (_obj != null)
            {
                return _obj.ToString();
            }
            else
            {
                return "";
            }

        }

        public static void RevertPreviousQty(ref ERPEntities db, int iContextID, int iHdrID, ENTransactionType TransactionType)
        {
            

            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
            sqlParameters.Add(new SqlParameter("TransID", iHdrID));

            sqlh.ExecuteProcedure("sp_RevertPreviousQty", sqlParameters);
        }
        public static void DeleteCurrentBarcodeTrans(ref ERPEntities db, int iContextID, int HdrID, int dtlid, ENTransactionType TransactionType)
        {
            //List<BarcodeTransaction> entbarcodeTransactions = db.BarcodeTransactions.Where(
            //	x => x.FK_TransactionID == HdrID
            //	&& x.FK_TransactionDTLID == dtlid
            //	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
            //foreach (BarcodeTransaction barcodeTrans in entbarcodeTransactions)
            //{
            //	db.DeleteObject(barcodeTrans);
            //}

            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
            sqlParameters.Add(new SqlParameter("TransID", HdrID));
            sqlParameters.Add(new SqlParameter("TransDtlID", dtlid));

            sqlh.ExecuteProcedure("sp_DeleteCurrentBarcodeTransaction", sqlParameters);
        }
        public static void CreateNewBarcode(int RowCount, ref ERPEntities db, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL, ENTransactionType transType)
        {
            
            bool blnIsInventoryPosted = IsInventoryAlreadyPosted(transType, invtDTL);
            decimal dcmCost = 0;
            bool blnUpdateRate = false;
            
            
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
            sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));
            sqlParameters.Add(new SqlParameter("CashAccountID", invtHDR.FK_CashAccountID.ToInt32()));

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
            sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
            sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
            sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

            sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
            sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));
            sqlParameters.Add(new SqlParameter("RateID", invtDTL.FK_RateID.ToInt32()));
            sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

            sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
            sqlParameters.Add(new SqlParameter("Qty", invtDTL.Qty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("Free", invtDTL.FreeQty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("Rate", invtDTL.Rate.ToDecimal()));
            sqlParameters.Add(new SqlParameter("InclRate", invtDTL.InclusiveRate.ToDecimal()));

            sqlParameters.Add(new SqlParameter("Cost", dcmCost));
            sqlParameters.Add(new SqlParameter("SalesRate", invtDTL.SalesRate.ToDecimal()));
            sqlParameters.Add(new SqlParameter("Amount", invtDTL.Amount.ToDecimal()));
            sqlParameters.Add(new SqlParameter("TaxableAmt", invtDTL.TaxableAmount.ToDecimal()));
            sqlParameters.Add(new SqlParameter("ExRate", (invtHDR.ExRate.ToDecimal() == 0 ? 1 : invtHDR.ExRate.ToDecimal())));

            sqlParameters.Add(new SqlParameter("Barcode", invtDTL.iBarcode.ToInt32()));
            sqlParameters.Add(new SqlParameter("UnitwiseRate", blnUnitWiseRate));
            sqlParameters.Add(new SqlParameter("UpdateRate", blnUpdateRate));
            sqlParameters.Add(new SqlParameter("InclusiveRateinSales", blnInclusiveRateInSales));
            sqlParameters.Add(new SqlParameter("InclusiveRateinPurchase", blnInclusiveRateInPurchase));
            sqlParameters.Add(new SqlParameter("IsInventoryPosted", blnIsInventoryPosted));

            sqlh.ExecuteProcedure("sp_CreateBarcode", sqlParameters);

            
        }
        public static void DeleteBarcodeTrans(ref ERPEntities db, int iContextID, int HdrID, ENTransactionType TransactionType)
        {
            
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
            sqlParameters.Add(new SqlParameter("TransID", HdrID));

            sqlh.ExecuteProcedure("sp_DeleteBarcodeTransaction", sqlParameters);
        }
        public static void DeleteVoucher(int? _VoucherID, ref ERPEntities db)
        {
            if (_VoucherID == null) { return; }
            VoucherHDR entVoucherHdr = db.VoucherHDRs.Where(x => x.id == _VoucherID).SingleOrDefault();
            List<VoucherDTL> entVoucherDtls = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == _VoucherID).ToList();
            foreach (VoucherDTL vdtl in entVoucherDtls)
            {
                //List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == vdtl.id).ToList();

                //if (vaDtls != null)
                //{
                //    foreach (var dtls in vaDtls)
                //    {
                //        db.VoucherAnalysisDTLs.DeleteObject(dtls);
                //    }
                //}
                db.VoucherDTLs.Remove(vdtl);
            }
            if (entVoucherHdr != null)
            {
                db.VoucherHDRs.Remove(entVoucherHdr);
            }

        }
        public static int getAccountIDofVATSales(List<SlabAccountSetting> entSlabAccountSettings)
        {
            SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENTransactionType.Sales).SingleOrDefault();
            return sett.FK_AccountID.ToInt32();
        }
        public static int getAccountIDofDiscountSales(List<SlabAccountSetting> entSlabAccountSettings)
        {
            SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENTransactionType.Sales).SingleOrDefault();
            return sett.FK_AccountID.ToInt32();
        }
        public static void DecorateVoucherHdr(VoucherHDR entVoucherHdr, int _ContextID, string _VoucherNo, DateTime dtVoucherDate, int _TransactionCurrencyID, decimal _dcVoucherTotal, string _referenceNumber, string _TransactionType, int? iLocationID = null)
        {
            try
            {
                string sVoucherNo = "";
                entVoucherHdr.LoginUserID = LoginUserID;
                if (iLocationID != null)
                {
                    entVoucherHdr.LocationID = iLocationID;
                }
                else
                {
                    entVoucherHdr.LocationID = LoginLocationID;
                }

                entVoucherHdr.ContextID = _ContextID;
                if (_VoucherNo == "")
                {
                    sVoucherNo = "GL-" + _TransactionType + "-" + _referenceNumber;
                }
                else
                {
                    sVoucherNo = _VoucherNo;
                }
                entVoucherHdr.VoucherNo = sVoucherNo;
                entVoucherHdr.VoucherDate = dtVoucherDate;
                entVoucherHdr.FK_FiscalPeriodID = CurrentFiscalPeriodID;
                entVoucherHdr.FK_TransactionCurrencyID = _TransactionCurrencyID;
                entVoucherHdr.ReferenceNumber = _referenceNumber;
                entVoucherHdr.VoucherTotal = _dcVoucherTotal;
                entVoucherHdr.TransactionType = _TransactionType;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks, string sNarration = "", int? iSlNo = null)
        {
            try
            {
                VoucherDTL Vdtl = new VoucherDTL();

                Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
                Vdtl.FK_AccountID = _AccountID;
                Vdtl.Narration = _Narration; // = Particulars
                Vdtl.ExRate = (_exRate == 0 ? 1 : _exRate);
                Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
                Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
                Vdtl.Comments = sComments;
                Vdtl.Remarks = sRemarks;
                Vdtl.Narration2 = sNarration;
                Vdtl.SlNo = iSlNo;
                entVoucherDtls.Add(Vdtl);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref ERPEntities db)
        {
            try
            {
                //ValidateVoucher(entVoucherHdr, entVoucherDTLs);
                return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static VoucherHDR PostToDb(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref ERPEntities db)
        {
            try
            {
                #region Adding or Updating VoucherHdr
                if (newRecord)
                {
                    entVoucherHdr.FK_SessionID = LoginSessionID;
                    db.VoucherHDRs.Add(entVoucherHdr);
                }
                #endregion
                #region Delete Existing Voucher Dtls
                if (!newRecord)
                {
                    List<VoucherDTL> entOldVoucherDtl;
                    entOldVoucherDtl = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entVoucherHdr.id).ToList();
                    foreach (VoucherDTL dtlold in entOldVoucherDtl)
                    {
                        db.VoucherDTLs.Remove(dtlold);
                        //List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == dtlold.id).ToList();
                        //if (vaDtls != null)
                        //{
                        //    foreach (var dtls in vaDtls)
                        //    {
                        //        db.VoucherAnalysisDTLs.DeleteObject(dtls);
                        //    }
                        //}
                    }
                }
                #endregion
                #region Adding of VoucherDtls

                foreach (VoucherDTL dtl in entVoucherDTLs)
                {
                    //dtl.id = iAnalysisPostCounter;
                    dtl.FK_SessionID = LoginSessionID;
                    dtl.FK_VoucherHDRID = entVoucherHdr.id;
                    dtl.ContextID = entVoucherHdr.ContextID;
                    db.VoucherDTLs.Add(dtl);
                    
                }
                return entVoucherHdr;
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public static string getLedNameFromAccountID(ERPEntities db, int _AccountID)
        {
            AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == _AccountID).SingleOrDefault();
            if (accountLedger != null)
                return accountLedger.LedgerName;
            else
                return "";
        }
    }
}