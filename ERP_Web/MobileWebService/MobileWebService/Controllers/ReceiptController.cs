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
using System.Security.Policy;

namespace ERPWebAPI.Controllers
{
    public class ReceiptController : ApiController
    {
        public VoucherHDR entVoucherHdr;
        public VoucherHDR entVoucherHdrPayment;
        public bool blnPartyUnderCashInHand = false;

        //ENMVMTTransactionType transType = ENMVMTTransactionType.Receipt;

        [Route("api/Receipt/Save")]
        public HttpResponseMessage Post([FromBody] ReceiptHDR invoiceHdr)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                atACCContextEntities db = atContext.CreateContext();
                Common.LoadGlobalVariables(db, invoiceHdr.UserID);
                SearchInoice search = new SearchInoice() { InvoiceID = invoiceHdr.OrderID };
                if (db.CashHDRs.Where(x => x.MobileVNo == search.InvoiceID).Any())
                {
                    if (invoiceHdr.Mode != "Cash") 
                        db = DeleteCashReceipt(search, db);
                }
                else if (db.BankVoucherHDRs.Where(x => x.MobileVNo == search.InvoiceID).Any())
                {
                    if (invoiceHdr.Mode == "Cash") //Mode changed from Bank to Cash , delete old Bank voucher 
                        db = DeleteBankReceipt(search, db);
                }
                if (invoiceHdr.Mode =="Cash")
                {
                    AddorUpdateCashReceipt(invoiceHdr, db);
                }
                else
                {
                    AddorUpdateBankReceipt(invoiceHdr, db);
                }

                return Request.CreateResponse(HttpStatusCode.OK, "Saved Successfully");
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }

        [Route("api/Receipt/Delete")]
        public HttpResponseMessage PostDelete([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                atACCContextEntities db = atContext.CreateContext();
                
                if (db.CashHDRs.Where(x => x.MobileVNo == search.InvoiceID).Any())
                {
                    db = DeleteCashReceipt(search, db);
                    db.SaveChanges();
                    return Request.CreateResponse(HttpStatusCode.OK, "Deleted Successfully");
                }
                else if (db.BankVoucherHDRs.Where(x => x.MobileVNo == search.InvoiceID).Any())
                {
                    db = DeleteBankReceipt(search, db);
                    db.SaveChanges();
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

        private static atACCContextEntities DeleteBankReceipt(SearchInoice search, atACCContextEntities db)
        {
            BankVoucherHDR entReceiptHDR = db.BankVoucherHDRs.Where(x => x.MobileVNo == search.InvoiceID).SingleOrDefault();
            List<BankVoucherDTL> entBankVoucherDTLs = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == entReceiptHDR.id).ToList();
            foreach (BankVoucherDTL bankVoucherDTL in entBankVoucherDTLs)
            {
                if (bankVoucherDTL.FK_AccountID != null)
                    db.BankVoucherDTLs.DeleteObject(bankVoucherDTL);
            }

            List<BankVoucherAllocationDTL> entBankVoucherAllocationDTLs = (from bankVoucheralloc in db.BankVoucherAllocationDTLs
                                                                           join bankVoucherdtl in db.BankVoucherDTLs on bankVoucheralloc.FK_BankVoucherDTLID equals bankVoucherdtl.id
                                                                           where bankVoucherdtl.FK_BankVoucherHDRID == entReceiptHDR.id
                                                                           select bankVoucheralloc).ToList();
            foreach (BankVoucherAllocationDTL bankVoucherAlloc in entBankVoucherAllocationDTLs)
            {
                db.BankVoucherAllocationDTLs.DeleteObject(bankVoucherAlloc);
            }
            List<BankVoucherAnalysisDTL> entBankVoucherAnalysisDTLs = db.BankVoucherAnalysisDTLs.Where(x => x.FK_BankVoucherHDRID == entReceiptHDR.id).ToList();
            foreach (BankVoucherAnalysisDTL bankVoucherAnalysis in entBankVoucherAnalysisDTLs)
            {
                db.BankVoucherAnalysisDTLs.DeleteObject(bankVoucherAnalysis);
            }
            ANIHelper aniHelper = new ANIHelper();
            aniHelper.DeleteVoucher(entReceiptHDR.FK_VoucherHdrID, ref db);
            db.BankVoucherHDRs.DeleteObject(entReceiptHDR);
            
            return db;
        }

        private static atACCContextEntities DeleteCashReceipt(SearchInoice search, atACCContextEntities db)
        {
            CashHDR entReceiptHDR = db.CashHDRs.Where(x => x.MobileVNo == search.InvoiceID).SingleOrDefault();
            List<CashDTL> entCashDTLs = db.CashDTLs.Where(x => x.FK_CashHDRID == entReceiptHDR.id).ToList();
            foreach (CashDTL cashDTL in entCashDTLs)
            {
                if (cashDTL.FK_AccountID != null)
                    db.CashDTLs.DeleteObject(cashDTL);
            }

            List<CashAllocationDTL> entCashAllocationDTLs = (from cashalloc in db.CashAllocationDTLs
                                                             join cashdtl in db.CashDTLs on cashalloc.FK_CashDTLID equals cashdtl.id
                                                             where cashdtl.FK_CashHDRID == entReceiptHDR.id
                                                             select cashalloc).ToList();
            foreach (CashAllocationDTL cashAlloc in entCashAllocationDTLs)
            {
                db.CashAllocationDTLs.DeleteObject(cashAlloc);
            }
            List<CashAnalysisDTL> entCashAnalysisDTLs = db.CashAnalysisDTLs.Where(x => x.FK_CashHDRID == entReceiptHDR.id).ToList();
            foreach (CashAnalysisDTL cashAnalysis in entCashAnalysisDTLs)
            {
                db.CashAnalysisDTLs.DeleteObject(cashAnalysis);
            }
            ANIHelper aniHelper = new ANIHelper();
            aniHelper.DeleteVoucher(entReceiptHDR.FK_VoucherHdrID, ref db);
            db.CashHDRs.DeleteObject(entReceiptHDR);
            
            return db;
        }

        [Route("api/ReceiptInvoice/Show")]
        public HttpResponseMessage PostShowInvoice([FromBody] SearchInoice search)
        {
            try
            {
                SqlHelper.InitEntityConnectionString();
                using (atACCContextEntities db = atContext.CreateContext())
                {

                    if (db.CashHDRs.Any(x => x.MobileVNo == search.InvoiceID))
                    {
                        CashHDR ReceiptInvoice = db.CashHDRs.Where(x => x.MobileVNo == search.InvoiceID).SingleOrDefault();
                        CashDTL ReceiptInvoiceDTL = db.CashDTLs.Where(x => x.FK_CashHDRID == ReceiptInvoice.id).FirstOrDefault();


                        ANIHelper aniHelper = new ANIHelper();

                        decimal dcmNetAmout = ReceiptInvoiceDTL.NetAmount.ToDecimal();
                        ReceiptHDR invoiceHDR = new ReceiptHDR()
                        {
                            InvoiceID = ReceiptInvoice.MobileVNo,
                            OrderID = ReceiptInvoice.MobileVNo,
                            BillAmount = ReceiptInvoice.GrandTotal.GetValueOrDefault(),
                            CustomerID = (ReceiptInvoiceDTL.FK_AccountID ?? 0),
                            CustomerName = aniHelper.getLedNameFromAccountID(ReceiptInvoiceDTL.FK_AccountID ?? 0),
                            UserID = ReceiptInvoice.LoginUserID.GetValueOrDefault(),

                            InvoiceDate = ReceiptInvoice.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

                            Remarks = ReceiptInvoice.Comments ?? "",

                            UpdatedTime = ReceiptInvoice.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                            Amount = ReceiptInvoiceDTL.Amount ?? 0,
                            Mode = "Cash",
                            OldBalance = (ReceiptInvoiceDTL.OldBalance ?? 0)
                        };
                        return Request.CreateResponse(HttpStatusCode.OK, invoiceHDR);

                    }
                    else if (db.BankVoucherHDRs.Any(x => x.MobileVNo == search.InvoiceID))
                    {
                        BankVoucherHDR bankHdr = db.BankVoucherHDRs.Where(x => x.MobileVNo == search.InvoiceID).SingleOrDefault();
                        BankVoucherDTL bankHdrDTL = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == bankHdr.id).FirstOrDefault();


                        ANIHelper aniHelper = new ANIHelper();
                        decimal dcmNetAmout = bankHdrDTL.NetAmount.ToDecimal();
                        ReceiptHDR invoiceHDR = new ReceiptHDR()
                        {
                            InvoiceID = bankHdr.MobileVNo,
                            OrderID = bankHdr.MobileVNo,
                            BillAmount = bankHdr.GrandTotal.GetValueOrDefault(),
                            CustomerID = (bankHdrDTL.FK_AccountID ?? 0),
                            CustomerName = aniHelper.getLedNameFromAccountID(bankHdrDTL.FK_AccountID ?? 0),
                            UserID = bankHdr.LoginUserID.GetValueOrDefault(),

                            InvoiceDate = bankHdr.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

                            Remarks = bankHdr.Comments ?? "",

                            UpdatedTime = bankHdr.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                            Amount = bankHdrDTL.Amount ?? 0,
                            Mode = GetInstrumentTypeName((ENMVInstrumentType)bankHdrDTL.FK_MVInstrumentType),
                            InstDate = bankHdrDTL.InstrumentDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                            InstNo = bankHdrDTL.InstrumentNo,
                            OldBalance = (bankHdrDTL.OldBalance ?? 0)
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
        [Route("api/Receipt/ShowAll")]
        public HttpResponseMessage PostShowAllInvoice([FromBody] SearchReceipt search)
        {
            string sql="";
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                DataTable rs;
                sql = @"select Hdr.MobileVNo as InvoiceID,VoucherNo, VoucherDate as InvoiceDate,GrandTotal, AL.LedgerName as CustomerName 
                                from TB_ANI_CashHDR Hdr 
                                join TB_ANI_CashDTL Dtl on Hdr.id = Dtl.FK_CashHdrID
                                join TB_ANI_AccountLedger AL on Dtl.FK_AccountID = AL.id
                                where Hdr.MobileVNo is not null and CONVERT(date, Hdr.VoucherDate) between '" + search.From_Date.Value.ToString("yyyy-MM-dd") + "' and '" + search.To_Date.Value.ToString("yyyy-MM-dd") + "'" +
                                @" Union All select Hdr.MobileVNo as InvoiceID,VoucherNo, VoucherDate as InvoiceDate,GrandTotal, AL.LedgerName as CustomerName 
                                from TB_ANI_BankVoucherHDR Hdr 
                                join TB_ANI_BankVoucherDTL Dtl on Hdr.id = Dtl.FK_BankVoucherHDRID
                                join TB_ANI_AccountLedger AL on Dtl.FK_AccountID = AL.id
                                where Hdr.MobileVNo is not null and CONVERT(date, Hdr.VoucherDate) between '" + search.From_Date.Value.ToString("yyyy-MM-dd") + "' and '" + search.To_Date.Value.ToString("yyyy-MM-dd") + "'";
                rs = sqlHelper.FillData(sql);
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
        [Route("api/Receipt/ShowAllDetails")]
        public HttpResponseMessage PostShowAllInvoiceDetails([FromBody] SearchReceipt search)
        {

            try
            {
                List<ReceiptHDR> hdrs = new List<ReceiptHDR>();
                SqlHelper sqlHelper = new SqlHelper();
                ANIHelper aniHelper = new ANIHelper();
                DataTable rs;

                SqlHelper.InitEntityConnectionString();
                using (atACCContextEntities db = atContext.CreateContext())
                {                                       
                    string sql = @"select Hdr.MobileVNo as InvoiceID 
                                from TB_ANI_CashHDR Hdr 
                                join TB_ANI_CashDTL Dtl on Hdr.id = Dtl.FK_CashHdrID
                                join TB_ANI_AccountLedger AL on Dtl.FK_AccountID = AL.id
                                where Hdr.MobileVNo is not null and Hdr.FK_CashierID = "+ search.Employee_Id +" and CONVERT(date, Hdr.VoucherDate) between '" + search.From_Date.Value.ToString("yyyy-MM-dd") + "' and '" + search.To_Date.Value.ToString("yyyy-MM-dd") + "'" +
                                    @" Union All select Hdr.MobileVNo as InvoiceID  
                                from TB_ANI_BankVoucherHDR Hdr 
                                join TB_ANI_BankVoucherDTL Dtl on Hdr.id = Dtl.FK_BankVoucherHDRID
                                join TB_ANI_AccountLedger AL on Dtl.FK_AccountID = AL.id
                                where Hdr.MobileVNo is not null and Hdr.FK_CashierID = "+ search.Employee_Id +" and CONVERT(date, Hdr.VoucherDate) between '" + search.From_Date.Value.ToString("yyyy-MM-dd") + "' and '" + search.To_Date.Value.ToString("yyyy-MM-dd") + "'";
                    rs = sqlHelper.FillData(sql);
                    foreach (DataRow dr in rs.Rows)
                    {
                        string sInvoiceId = dr["InvoiceID"].ToString();

                        if (db.CashHDRs.Any(x => x.MobileVNo == sInvoiceId))
                        {
                            CashHDR ReceiptInvoice = db.CashHDRs.Where(x => x.MobileVNo == sInvoiceId).SingleOrDefault();
                            CashDTL ReceiptInvoiceDTL = db.CashDTLs.Where(x => x.FK_CashHDRID == ReceiptInvoice.id).FirstOrDefault();

                            decimal dcmNetAmout = ReceiptInvoiceDTL.NetAmount.ToDecimal();
                            ReceiptHDR invoiceHDR = new ReceiptHDR()
                            {
                                InvoiceID = ReceiptInvoice.MobileVNo,
                                OrderID = ReceiptInvoice.MobileVNo,
                                BillAmount = ReceiptInvoice.GrandTotal.GetValueOrDefault(),
                                CustomerID = (ReceiptInvoiceDTL.FK_AccountID ?? 0),
                                CustomerName = aniHelper.getLedNameFromAccountID(ReceiptInvoiceDTL.FK_AccountID ?? 0),
                                UserID = ReceiptInvoice.LoginUserID.GetValueOrDefault(),

                                InvoiceDate = ReceiptInvoice.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

                                Remarks = ReceiptInvoice.Comments ?? "",

                                UpdatedTime = ReceiptInvoice.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                                Amount = ReceiptInvoiceDTL.Amount ?? 0,
                                Mode = "Cash"
                            };
                            hdrs.Add(invoiceHDR);

                        }
                        else if (db.BankVoucherHDRs.Any(x => x.MobileVNo == sInvoiceId))
                        {
                            BankVoucherHDR bankHdr = db.BankVoucherHDRs.Where(x => x.MobileVNo == sInvoiceId).SingleOrDefault();
                            BankVoucherDTL bankHdrDTL = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == bankHdr.id).FirstOrDefault();


                            decimal dcmNetAmout = bankHdrDTL.NetAmount.ToDecimal();
                            ReceiptHDR invoiceHDR = new ReceiptHDR()
                            {
                                InvoiceID = bankHdr.MobileVNo,
                                OrderID = bankHdr.MobileVNo,
                                BillAmount = bankHdr.GrandTotal.GetValueOrDefault(),
                                CustomerID = (bankHdrDTL.FK_AccountID ?? 0),
                                CustomerName = aniHelper.getLedNameFromAccountID(bankHdrDTL.FK_AccountID ?? 0),
                                UserID = bankHdr.LoginUserID.GetValueOrDefault(),

                                InvoiceDate = bankHdr.VoucherDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),

                                Remarks = bankHdr.Comments ?? "",

                                UpdatedTime = bankHdr.ModifiedDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                                Amount = bankHdrDTL.Amount ?? 0,
                                Mode = GetInstrumentTypeName((ENMVInstrumentType)bankHdrDTL.FK_MVInstrumentType),
                                InstDate = bankHdrDTL.InstrumentDate.GetValueOrDefault().ToString("yyyy-MM-dd hh:mm:ss"),
                                InstNo = bankHdrDTL.InstrumentNo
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
        public void AddorUpdateCashReceipt(ReceiptHDR _billHdr, atACCContextEntities db)
        {
            try
            {
                CashHDR entcashHDR;
                ANIHelper aniHelper = new ANIHelper();
                
                bool blnNewRec = false;
                entcashHDR = db.CashHDRs.Where(x => x.MobileVNo == _billHdr.OrderID).SingleOrDefault();
                if (entcashHDR == null) // NewOrder
                {
                    blnNewRec = true;
                    entcashHDR = new CashHDR();
                    entcashHDR.LocationID = GlobalFunctions.LoginLocationID;
                    entcashHDR.LoginUserID = _billHdr.UserID;
                    entcashHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entcashHDR.VoucherNo = GetSeqNoCashReceipt("");
                    entcashHDR.MobileVNo = _billHdr.OrderID;
                    entcashHDR.Comments = "";
                    entcashHDR.Sanctioned = true;
                    entcashHDR.ContextID = (int)EnContextID.ANI_CashReceiptView;
                    
                }
                else
                {
                    blnNewRec = false;
                }
                entcashHDR.Comments = _billHdr.Remarks == null ? "" : _billHdr.Remarks;
                entcashHDR.FK_CashierID = Common.LogInEmployee.id;
                entcashHDR.FK_CashAccountID = Common.LogInEmployee.FK_CashAccountID;
                entcashHDR.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                entcashHDR.ExRate = 1;
                entcashHDR.FK_MVMode = (int)ENMVMTVoucherMode.Receipt;
                entcashHDR.FK_MVReceiptType = (int)ENMVMTReceiptType.None;
                entcashHDR.VoucherDate = Convert.ToDateTime(_billHdr.InvoiceDate);
                entcashHDR.GrandTotal = _billHdr.Amount;
                #region Voucher Posting
                if (!false)
                {
                    entcashHDR.Sanctioned = true;
                    PostVoucherReceipt(blnNewRec, _billHdr, entcashHDR, ref db);
                    entcashHDR.FK_VoucherHdrID = entVoucherHdr.id;
                }
                else
                {
                    entcashHDR.Sanctioned = false;
                }
                #endregion
                if (blnNewRec)
                {
                    db.CashHDRs.AddObject(entcashHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entcashHDR, System.Data.EntityState.Modified);
                }
                CashDTL entCashDTL;
                if (blnNewRec)
                {
                    entCashDTL = new CashDTL();
                }
                else
                {
                    entCashDTL = db.CashDTLs.Where(x => x.FK_CashHDRID == entcashHDR.id).FirstOrDefault();
                }
                if (entCashDTL != null)
                {
                    entCashDTL.LocationID = GlobalFunctions.LoginLocationID;
                    entCashDTL.FK_CashHDRID = entcashHDR.id;
                    entCashDTL.Amount = _billHdr.Amount;
                    entCashDTL.CGSTAmount = 0;
                    entCashDTL.CGSTPercentage = 0;
                    entCashDTL.Discount = 0;
                    entCashDTL.FK_AccountID = _billHdr.CustomerID.ToString().ToInt32();
                    entCashDTL.InclusiveAmount = entCashDTL.Amount;
                    entCashDTL.FK_CashHDRID = entcashHDR.id;
                    entCashDTL.IGSTAmount = 0;
                    entCashDTL.IGSTPercentage = 0;
                    entCashDTL.NetAmount = entCashDTL.Amount;
                    entCashDTL.SGSTAmount = 0;
                    entCashDTL.SGSTPercentage = 0;
                    entCashDTL.ContextID = (int)EnContextID.ANI_CashReceiptView;
                    entCashDTL.TAX1Amount = 0;
                    entCashDTL.TAX1Percentage = 0;
                    entCashDTL.TAX2Amount = 0;
                    entCashDTL.TAX2Percentage = 0;
                    entCashDTL.TAX3Amount = 0;
                    entCashDTL.TAX3Percentage = 0;
                    entCashDTL.VATAmount = 0;
                    entCashDTL.VATPercentage = 0;
                    entCashDTL.OldBalance = _billHdr.OldBalance;
                    if (blnNewRec)
                    {
                        db.CashDTLs.AddObject(entCashDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entCashDTL, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void AddorUpdateBankReceipt(ReceiptHDR _billHdr, atACCContextEntities db)
        {
            try
            {
                BankVoucherHDR entbankHDR;
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRec = false;
                entbankHDR = db.BankVoucherHDRs.Where(x => x.MobileVNo == _billHdr.OrderID).SingleOrDefault();
                if (entbankHDR == null) // NewOrder
                {
                    blnNewRec = true;
                    entbankHDR = new BankVoucherHDR();
                    entbankHDR.LocationID = GlobalFunctions.LoginLocationID;
                    entbankHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                    entbankHDR.VoucherNo = GetSeqNoBankReceipt("");
                    entbankHDR.MobileVNo = _billHdr.OrderID;
                    entbankHDR.Comments = "";
                    entbankHDR.Sanctioned = true;
                    entbankHDR.ContextID = (int)EnContextID.ANI_BankReceiptView;
                }
                else
                {
                    blnNewRec = false;
                }
                entbankHDR.Comments = _billHdr.Remarks == null ? "" : _billHdr.Remarks;
                entbankHDR.FK_CashierID = Common.LogInEmployee.id;
                entbankHDR.FK_BankAccountID = Common.LogInEmployee.FK_BankAccountID;
                entbankHDR.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                entbankHDR.ExRate = 1;
                entbankHDR.FK_MVMode = (int)ENMVMTVoucherMode.Receipt;
                entbankHDR.FK_MVReceiptType = (int)ENMVMTReceiptType.None;
                entbankHDR.VoucherDate = Convert.ToDateTime(_billHdr.InvoiceDate);
                entbankHDR.GrandTotal = _billHdr.Amount;
                entbankHDR.Sanctioned = true;

                if (blnNewRec)
                {
                    db.BankVoucherHDRs.AddObject(entbankHDR);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entbankHDR, System.Data.EntityState.Modified);
                }
                BankVoucherDTL entBankDTL;
                if (blnNewRec)
                {
                    entBankDTL = new BankVoucherDTL();
                }
                else
                {
                    entBankDTL = db.BankVoucherDTLs.Where(x => x.FK_BankVoucherHDRID == entbankHDR.id).FirstOrDefault();
                }
                if (entBankDTL != null)
                {                    
                    entBankDTL.LocationID = GlobalFunctions.LoginLocationID;
                    entBankDTL.FK_BankVoucherHDRID = entbankHDR.id;
                    entBankDTL.Amount = _billHdr.Amount;
                    entBankDTL.FK_MVInstrumentType = GetInstrumentType(_billHdr.Mode) ;
                    entBankDTL.FK_MVCardType = entBankDTL.FK_MVInstrumentType == (int)ENMVInstrumentType.CreditCard 
                        ?(int?)ENMVCardTypes.MasterCard
                        : null;
                    entBankDTL.InstrumentNo = _billHdr.InstNo;
                    entBankDTL.InstrumentStatus = (int)(_billHdr.Mode != "Cheque" ? ENMVInstrumentStatus.Submitted : ENMVInstrumentStatus.None);
                    entBankDTL.InstrumentDate = Convert.ToDateTime(_billHdr.InstDate);
                    entBankDTL.CGSTAmount = 0;
                    entBankDTL.CGSTPercentage = 0;
                    entBankDTL.Discount = 0;
                    entBankDTL.FK_AccountID = _billHdr.CustomerID.ToString().ToInt32();
                    entBankDTL.InclusiveAmount = entBankDTL.Amount;
                    entBankDTL.IGSTAmount = 0;
                    entBankDTL.IGSTPercentage = 0;
                    entBankDTL.NetAmount = entBankDTL.Amount;
                    entBankDTL.SGSTAmount = 0;
                    entBankDTL.SGSTPercentage = 0;
                    entBankDTL.ContextID = (int)EnContextID.ANI_BankReceiptView;
                    entBankDTL.TAX1Amount = 0;
                    entBankDTL.TAX1Percentage = 0;
                    entBankDTL.TAX2Amount = 0;
                    entBankDTL.TAX2Percentage = 0;
                    entBankDTL.TAX3Amount = 0;
                    entBankDTL.TAX3Percentage = 0;
                    entBankDTL.VATAmount = 0;
                    entBankDTL.VATPercentage = 0;
                    entBankDTL.OldBalance = _billHdr.OldBalance;

                    PostVoucherBankReceipt(blnNewRec, _billHdr, entbankHDR, entBankDTL, ref db);

                    if (blnNewRec)
                    {
                        db.BankVoucherDTLs.AddObject(entBankDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(entBankDTL, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private int GetInstrumentType(string sMode)
        {
            switch (sMode)
            {
                case "Cheque":
                    return (int)ENMVInstrumentType.Cheque;
                case "Credit Card":
                    return (int)ENMVInstrumentType.CreditCard;
                case "EWallet":
                    return (int)ENMVInstrumentType.EWallet;
                case "Online Banking":
                    return (int)ENMVInstrumentType.OnlineBanking;
                default:
                    return 0;
            }
        }
        private string GetInstrumentTypeName(ENMVInstrumentType sMode)
        {
            switch (sMode)
            {
                case ENMVInstrumentType.Cheque:
                    return "Cheque";
                case ENMVInstrumentType.CreditCard:
                    return "Credit Card";
                case ENMVInstrumentType.EWallet:
                    return "EWallet";
                case ENMVInstrumentType.OnlineBanking:
                    return "Online Banking";
                default:
                    return "";
            }
        }
        private static string GetSeqNoCashReceipt(string svno)
        {
            try
            {
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CashReceipt, (int)ENMVMTReceiptType.None, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static string GetSeqNoBankReceipt(string svno)
        {
            try
            {
                return GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.BankReceipt, (int)ENMVMTReceiptType.None, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void PostVoucherReceipt(bool NewRecord, ReceiptHDR _billHdr, CashHDR entCashHdr, ref atACCContextEntities db)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRecord;
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                if (NewRecord)
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;
                }
                else
                {
                    if (entCashHdr.FK_VoucherHdrID != null && entCashHdr.FK_VoucherHdrID != 0)
                    {
                        entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entCashHdr.FK_VoucherHdrID).SingleOrDefault();
                        blnNewRecord = false;
                    }
                    else
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                    }
                }
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                int iCashAccountID = entCashHdr.FK_CashAccountID.ToInt32();
                decimal dcmGrandTotal = entCashHdr.GrandTotal.ToDecimal();
                decimal dcExRate = 1;
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ANI_CashReceiptView, "", entCashHdr.VoucherDate.ToDateTime()
                    , GlobalFunctions.CompanyCurrencyID, entCashHdr.GrandTotal.ToDecimal(), entCashHdr.VoucherNo, "CR");
                if (_billHdr.CustomerID != 0)
                {
                    string sNarration = aniHelper.getLedNameFromAccountID(_billHdr.CustomerID);
                    // Debit Amount to Cash Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashAccountID, sNarration, dcExRate, (_billHdr.Amount* dcExRate), _billHdr.Amount, "", "");
                    sNarration = aniHelper.getLedNameFromAccountID(iCashAccountID);
                    //Credit Gross Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, _billHdr.CustomerID.ToInt32(), sNarration, dcExRate, (_billHdr.Amount * dcExRate) * (-1), _billHdr.Amount * (-1), "", "");
                }
                aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, null);
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void PostVoucherBankReceipt(bool NewRecord, ReceiptHDR _billHdr, BankVoucherHDR entBankVoucherHdr, BankVoucherDTL entBankVoucherDtl, ref atACCContextEntities db)
        {
            try
            {
                ANIHelper aniHelper = new ANIHelper();
                bool blnNewRecord;
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                List<int> postStatus = new List<int>();
                postStatus.Add((int)ENMVInstrumentStatus.Submitted);
                postStatus.Add((int)ENMVInstrumentStatus.Cleared);
                if (entBankVoucherDtl.InstrumentStatus == (int)ENMVInstrumentStatus.None && entBankVoucherDtl.FK_MVInstrumentType == (int)ENMVInstrumentType.Cheque)
                {
                    aniHelper.DeleteVoucher(entBankVoucherDtl.FK_VoucherHDRID, ref db);
                }
                if (postStatus.Contains(entBankVoucherDtl.InstrumentStatus.toInt32()) || entBankVoucherDtl.FK_MVInstrumentType != (int)ENMVInstrumentType.Cheque)
                {
                    if (NewRecord)
                    {
                        entVoucherHdr = new VoucherHDR();
                        blnNewRecord = true;
                    }
                    else
                    {
                        if (entBankVoucherDtl.FK_VoucherHDRID != null && entBankVoucherDtl.FK_VoucherHDRID != 0)
                        {
                            entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entBankVoucherDtl.FK_VoucherHDRID).SingleOrDefault();
                            blnNewRecord = false;
                        }
                        else
                        {
                            entVoucherHdr = new VoucherHDR();
                            blnNewRecord = true;
                        }
                    }
                    List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                    int iBankAccountID = entBankVoucherHdr.FK_BankAccountID.ToInt32();
                    decimal dcmGrandTotal = entBankVoucherHdr.GrandTotal.ToDecimal();
                    decimal dcExRate = 1;
                    //Voucher Hdr Entry
                    aniHelper.DecorateVoucherHdr(entVoucherHdr, (int)EnContextID.ANI_BankReceiptView, "", entBankVoucherHdr.VoucherDate.ToDateTime()
                        , GlobalFunctions.CompanyCurrencyID, entBankVoucherHdr.GrandTotal.ToDecimal(), entBankVoucherHdr.VoucherNo, "BR");
                    if (_billHdr.CustomerID != 0)
                    {
                        string sNarration = aniHelper.getLedNameFromAccountID(_billHdr.CustomerID);
                        // Debit Amount to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iBankAccountID, sNarration, dcExRate, (_billHdr.Amount * dcExRate), _billHdr.Amount, "", "");
                        sNarration = aniHelper.getLedNameFromAccountID(iBankAccountID);
                        //Credit Gross Amount to Grid Account (Party Account)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, _billHdr.CustomerID.ToInt32(), sNarration, dcExRate, (_billHdr.Amount * dcExRate) * (-1), _billHdr.Amount * (-1), "", "");
                    }
                    aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, null);
                    entBankVoucherDtl.FK_VoucherHDRID = entVoucherHdr.id;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion


    }
    public class SearchReceipt
    {
        public string Invoice_ID { get; set; }
        public DateTime? From_Date { get; set; }
        public DateTime? To_Date { get; set; }
        public int CashCard { get; set; }
        public int Employee_Id { get; set; }
    }
    
}
