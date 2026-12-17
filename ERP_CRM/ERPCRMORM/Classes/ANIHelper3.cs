using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using System.IO;
using System.Drawing;
using atACC.CRM.ORM.Classes;

namespace atACC.CRM.ORM
{
    public class ANIHelper3
    {
        #region Account Posting Voucher
        public static int iAnalysisPostCounter = -1;
        public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks)
        {
            try
            {
                VoucherDTL Vdtl = new VoucherDTL();

                Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
                Vdtl.FK_AccountID = _AccountID;
                Vdtl.Narration = _Narration;
                Vdtl.ExRate = (_exRate == 0 ? 1 : _exRate);
                Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
                Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
                Vdtl.Comments = sComments;
                Vdtl.Remarks = sRemarks;
                entVoucherDtls.Add(Vdtl);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _Amount, int _DebitCredit, string sComments, string sRemarks)
        {
            decimal _HomeCurrencyAmount = _Amount * _exRate * _DebitCredit;
            decimal _TransactionCurrencyAmount = _Amount * _DebitCredit;
            AddVoucherDtl(entVoucherDtls, _FK_VoucherHdrID, _AccountID, _Narration, _exRate, _HomeCurrencyAmount, _TransactionCurrencyAmount, sComments, sRemarks);
        }
        public void DecorateVoucherHdr(VoucherHDR entVoucherHdr, int _ContextID, string _VoucherNo, DateTime dtVoucherDate, int _TransactionCurrencyID, decimal _dcVoucherTotal, string _referenceNumber, string _TransactionType, int? iLocationID = null)
        {
            try
            {
                string sVoucherNo = "";
                entVoucherHdr.LoginUserID = GlobalFunctions.LoginUserID;
                if (iLocationID != null)
                {
                    entVoucherHdr.LocationID = iLocationID;
                }
                else
                {
                    entVoucherHdr.LocationID = GlobalFunctions.LoginLocationID;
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
                entVoucherHdr.FK_FiscalPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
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
        public void DeleteVoucher(int? _VoucherID, ref atACCContextEntities3 db)
        {
            if (_VoucherID == null) { return; }
            VoucherHDR entVoucherHdr = db.VoucherHDRs.Where(x => x.id == _VoucherID).SingleOrDefault();
            List<VoucherDTL> entVoucherDtls = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == _VoucherID).ToList();
            foreach (VoucherDTL vdtl in entVoucherDtls)
            {
                List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == vdtl.id).ToList();

                if (vaDtls != null)
                {
                    foreach (var dtls in vaDtls)
                    {
                        db.VoucherAnalysisDTLs.DeleteObject(dtls);
                    }
                }
                db.DeleteObject(vdtl);
            }
            if (entVoucherHdr != null)
            {
                db.DeleteObject(entVoucherHdr);
            }

        }
        public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, List<AnalysisDTL> entAnalysisDTLs)
        {
            try
            {
                ValidateVoucher(entVoucherHdr, entVoucherDTLs);
                return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs)
        {
            try
            {
                ValidateVoucher(entVoucherHdr, entVoucherDTLs);
                return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs, decimal ValidateAmount)
        {
            try
            {
                if (entVoucherHdr.VoucherNo.Trim() == "") { throw new Exception("Invalid Voucher No in VoucherHdr"); }
                if (entVoucherHdr.TransactionType.Trim() == "") { throw new Exception("Invalid Transaction Type in VoucherHdr"); }
                if (entVoucherDTLs != null)
                {
                    //foreach (VoucherDTL vdtl in entVoucherDTLs)
                    //{
                    //    //CheckBudget(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id);
                    //    //CheckCreditLimitAndDayLimit(vdtl.FK_AccountID.toInt32(), ValidateAmount, entVoucherHdr.id, entVoucherHdr.VoucherDate.ToDateTime());
                    //}
                }
                return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private VoucherHDR PostToDb(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, List<AnalysisDTL> entAnalysisDTLs)
        {
            try
            {
                #region Adding or Updating VoucherHdr
                if (newRecord)
                {
                    entVoucherHdr.FK_SessionID = GlobalFunctions.LoginSessionID;
                    db.VoucherHDRs.AddObject(entVoucherHdr);
                }
                #endregion

                #region Delete Existing Voucher Dtls
                if (!newRecord)
                {
                    List<VoucherDTL> entOldVoucherDtl;
                    entOldVoucherDtl = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entVoucherHdr.id).ToList();
                    foreach (VoucherDTL dtlold in entOldVoucherDtl)
                    {
                        db.VoucherDTLs.DeleteObject(dtlold);
                        List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == dtlold.id).ToList();
                        if (vaDtls != null)
                        {
                            foreach (var dtls in vaDtls)
                            {
                                db.VoucherAnalysisDTLs.DeleteObject(dtls);
                            }
                        }
                    }
                }
                #endregion

                #region Adding of VoucherDtls

                foreach (VoucherDTL dtl in entVoucherDTLs)
                {
                    dtl.id = iAnalysisPostCounter;
                    dtl.FK_SessionID = GlobalFunctions.LoginSessionID;
                    dtl.FK_VoucherHDRID = entVoucherHdr.id;
                    dtl.ContextID = entVoucherHdr.ContextID;
                    db.VoucherDTLs.AddObject(dtl);
                    if (entAnalysisDTLs != null)
                    {

                        foreach (var aDtls in entAnalysisDTLs)
                        {
                            VoucherAnalysisDTL vaDTLs = new VoucherAnalysisDTL();
                            vaDTLs.LoginUserID = GlobalFunctions.LoginUserID;
                            vaDTLs.LocationID = GlobalFunctions.LoginLocationID;
                            vaDTLs.FK_FiscalPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                            vaDTLs.FK_VoucherDTLID = dtl.id;
                            vaDTLs.VoucherDate = entVoucherHdr.VoucherDate;
                            vaDTLs.FK_AnalysisTypeID = aDtls.AnalysisType;
                            vaDTLs.FK_AnalysisID = aDtls.AnalysisValue;
                            vaDTLs.Percentage = aDtls.Percentage;
                            vaDTLs.FK_AccountID = dtl.FK_AccountID;
                            vaDTLs.Narration = dtl.Narration;
                            vaDTLs.ExRate = dtl.ExRate;
                            vaDTLs.HomeCurrencyAmount = dtl.HomeCurrencyAmount * (aDtls.Percentage / 100);
                            vaDTLs.TransactionCurrencyAmount = dtl.TransactionCurrencyAmount * (aDtls.Percentage / 100);
                            vaDTLs.FK_SessionID = dtl.FK_SessionID;
                            vaDTLs.Comments = dtl.Comments;
                            vaDTLs.Remarks = dtl.Remarks;
                            db.VoucherAnalysisDTLs.AddObject(vaDTLs);

                        }

                    }
                    iAnalysisPostCounter--;
                }
                return entVoucherHdr;
                #endregion
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void ValidateVoucher(VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDtl)
        {
            try
            {

                if (entVoucherHdr.VoucherNo.Trim() == "") { throw new Exception("Invalid Voucher No in VoucherHdr"); }
                if (entVoucherHdr.TransactionType.Trim() == "") { throw new Exception("Invalid Transaction Type in VoucherHdr"); }
                if (entVoucherDtl != null)
                {
                    foreach (VoucherDTL vdtl in entVoucherDtl)
                    {
                        
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Get Methods
        public bool isUnderCashInHand(int iAccountID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", (int)ENAccountGroups.CashinHand));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
            List<AccountLedger> entAccountLedgers = dbCRM.AccountLedgers.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<AccountLedger> entFilteredProducts = (from prd in entAccountLedgers
                                                       join row in drows on prd.id equals row["id"].ToString().ToInt32()
                                                       select prd).ToList();
            if (entFilteredProducts.Where(x => x.id == iAccountID).Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public string getLedNameFromAccountID(int _AccountID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            AccountLedger accountLedger = dbCRM.AccountLedgers.Where(x => x.id == _AccountID).SingleOrDefault();
            if (accountLedger != null)
                return accountLedger.LedgerName;
            else
                return "";
        }
        public List<AccountLedger> GetAccountLedgers(int iGrpID)
        {
            atACCContextEntities3 db = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
            List<AccountLedger> entAccountLedgers = db.AccountLedgers.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<AccountLedger> entFilteredProducts = (from prd in entAccountLedgers
                                                       join row in drows on prd.id equals row["id"].ToString().ToInt32()
                                                       select prd).OrderBy(x => x.LedgerName).ToList();
            return entFilteredProducts;
        }
        public List<Branch> GetBranchs(int iUnderID)
        {
            atACCContextEntities3 db = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("UnderID", iUnderID));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetBranchIDs", sqlParameters);
            List<Branch> entBranch = db.Branches.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<Branch> entFilteredBranchs = (from br in entBranch
                                               join row in drows on br.id equals row["id"].ToString().ToInt32()
                                               select br).ToList();
            return entFilteredBranchs;
        }
        public static List<Branch> GetLoginBranches()
        {
            atACCContextEntities3 db = atContext3.CreateContext();
            List<Branch> entBranches = new List<Branch>();
            entBranches = db.Branches
                        .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.id)))
                        .ToList()
                        .Where(x => (x.FK_BranchType == (int)ENMVBranchType.LocalBranch
                        || x.FK_BranchType == (int)ENMVBranchType.HeadOffice
                        ) || x.isLoginBranch == true

                        ).ToList();

            if (!GlobalFunctions.blnLockBranch)
            {

            }
            return entBranches;
        }
        public decimal? getExchangeRate(int iSourceCurrencyID, int iDestinationCurrencyID)
        {
            atACCContextEntities3 db = atContext3.CreateContext();
            var Currency = (from hdr in db.CurrencyHDRs
                            join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
                            where hdr.id == iSourceCurrencyID
                            && dtl.FK_DestinationCountryID == iDestinationCurrencyID
                            select new { hdr.Name, dtl.ExRate }).ToList();
            if (Currency.Count > 0)
            {
                return Currency.Single().ExRate;
            }
            else
            {
                return 1;
            }
        }
        public void UpdateExchangeRate(atACCContextEntities3 dbCRM, int iContextID, int iDestinationCurrencyID, decimal dcExRate)
        {
            int iCompCurrID = GlobalFunctions.CompanyCurrencyID;
            bool isNewExrate = false;
            CurrencyDTL currencyDtl = dbCRM.CurrencyDTLs.Where(x => x.FK_CurrencyHdrID == iCompCurrID
                                        && x.FK_DestinationCountryID == iDestinationCurrencyID).SingleOrDefault();
            if (currencyDtl == null)
            {
                isNewExrate = true;
                currencyDtl = new CurrencyDTL();
            }
            currencyDtl.ContextID = iContextID;
            currencyDtl.LocationID = GlobalFunctions.LoginLocationID;
            currencyDtl.LoginUserID = GlobalFunctions.LoginUserID;
            currencyDtl.FK_CurrencyHdrID = iCompCurrID;
            currencyDtl.FK_DestinationCountryID = iDestinationCurrencyID;
            currencyDtl.ExRate = dcExRate;
            if (isNewExrate)
            {
                dbCRM.CurrencyDTLs.AddObject(currencyDtl);
            }
            else
            {
                dbCRM.ObjectStateManager.ChangeObjectState(currencyDtl, EntityState.Modified);
            }
        }
        public List<MasterValue> GetMasterValues(atACCContextEntities3 db, ENMasterTypeT4 masterTypeID)
        {
            bool blnShowGSTType = GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India;
            bool blnShowVATType = GlobalFunctions.blnVATinReceiptAndPayment && masterTypeID == ENMasterTypeT4.MTReceiptType
                                || GlobalFunctions.blnVATinReceiptAndPayment && masterTypeID == ENMasterTypeT4.MTPaymentType
                                || GlobalFunctions.blnVATinService && masterTypeID == ENMasterTypeT4.MTSalesType
                                || GlobalFunctions.blnVATinService && masterTypeID == ENMasterTypeT4.MTPurchaseType
                                || GlobalFunctions.blnVAT && masterTypeID == ENMasterTypeT4.MTSalesType
                                || GlobalFunctions.blnVAT && masterTypeID == ENMasterTypeT4.MTPurchaseType;
            return db.MasterValues.Where(x =>
                x.FK_MasterTypeID == (int)masterTypeID &&
                (blnShowGSTType || !x.Name.Contains("GST")) &&
                (blnShowVATType || !x.Name.Contains("VAT"))
                ).ToList();
        }
        public List<AccountGroup> GetAccountGroups(int iGrpID)
        {
            atACCContextEntities3 db = atContext3.CreateContext();
            SqlHelper3 sqlh = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetGroups", sqlParameters);
            List<AccountGroup> entAccountGroup = db.AccountGroups.ToList();
            List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
            List<AccountGroup> entFilteredGroup = (from grp in entAccountGroup
                                                   join row in drows on grp.id equals row["id"].ToString().ToInt32()
                                                   select grp).ToList();

            if (GlobalFunctions.blnArabicAccountNameAndGroupName)
            {
                foreach (AccountGroup al in entFilteredGroup)
                {
                    if (al.GroupName2 != null && al.GroupName2 != "")
                    {
                        al.GroupName = al.GroupName2;
                    }
                }
            }
            entFilteredGroup.CRMApplyAccountGroupSecurity();
            return entFilteredGroup;
        }
        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null) { return null; }
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }
        #endregion

        #region Account Creation
        public AccountLedger CreateAccount(ref atACCContextEntities3 db, int contextID, string AccountCode, string AccountName, int ParentID, int CurrencyID, int Status, string accountName2 = "")
        {
            AccountLedger ledger = new AccountLedger();
            ledger.LedgerCode = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AccountLedger, 0, 0, "");
            ledger.LedgerName = AccountName;
            ledger.LedgerName2 = accountName2 == null ? "" : accountName2;
            ledger.FK_AccountGroupID = ParentID;
            ledger.FK_CurrencyHDRID = CurrencyID;
            ledger.ContextID = contextID;
            ledger.LoginUserID = GlobalFunctions.LoginUserID;
            ledger.LocationID = GlobalFunctions.LoginLocationID;
            ledger.Status = Status;

            int iloginCurrency = db.CRMCompanies.Single().TB_ADM_CurrencyHDR.id;
            var vexrates = from hdr in db.CurrencyHDRs
                           join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
                           where hdr.id == iloginCurrency && dtl.FK_DestinationCountryID == CurrencyID
                           select new { ExRate = dtl.ExRate };
            if (vexrates.ToList().Count > 0)
            {
                ledger.ExRate = vexrates.Single().ExRate;
            }
            else
            {
                ledger.ExRate = 1;
            }
            db.AccountLedgers.AddObject(ledger);
            return ledger;
        }
        public void UpdateAccount(ref atACCContextEntities3 db, int contextID, string AccountName, int ParentID, int CurrencyID, int Status, AccountLedger ledger, string accountName2 = "")
        {
            ledger.LedgerName = AccountName;
            ledger.FK_AccountGroupID = ParentID;
            ledger.FK_CurrencyHDRID = CurrencyID;
            ledger.ContextID = contextID;
            ledger.LoginUserID = GlobalFunctions.LoginUserID;
            ledger.LocationID = GlobalFunctions.LoginLocationID;
            ledger.LedgerName2 = accountName2 == null ? "" : accountName2;
            ledger.Status = Status;
            int iloginCurrency = db.CRMCompanies.Single().TB_ADM_CurrencyHDR.id;
            var vexrates = from hdr in db.CurrencyHDRs
                           join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
                           where hdr.id == iloginCurrency && dtl.FK_DestinationCountryID == CurrencyID
                           select new { ExRate = dtl.ExRate };
            if (vexrates.ToList().Count > 0)
            {
                ledger.ExRate = vexrates.Single().ExRate;
            }
            else
            {
                ledger.ExRate = 1;
            }
            db.ObjectStateManager.ChangeObjectState(ledger, System.Data.EntityState.Modified);

            return;
        }
        #endregion
    }
}
