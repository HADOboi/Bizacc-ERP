using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.CommonExtensions;
using atACC.Common;
using System.Windows.Forms;
using atACC.CommonMessages;

namespace atACC.CRM.ORM
{
    public static class CRMGlobalMethods
    {
        #region Public Methods
        public static void LoadUserSettings()
        {
            CRMGlobalProperties.PrintPreview = GetUserSetting(ENCRMDefaultUserSettings.PrintPreview);
            CRMGlobalProperties.ShowPrintDialogue = GetUserSetting(ENCRMDefaultUserSettings.ShowPrintDialogue);

            CRMGlobalProperties.PrintwhilesavinginLead = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginLead);
            CRMGlobalProperties.PrintwhilesavinginDeal = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginDeal);
            CRMGlobalProperties.PrintwhilesavinginSales = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginSales);
            CRMGlobalProperties.PrintwhilesavinginSupport = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginSupport);
            CRMGlobalProperties.PrintwhilesavinginWarranty = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginWarranty);
            CRMGlobalProperties.PrintwhilesavinginLeadActivity = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginLeadActivity);
            CRMGlobalProperties.PrintwhilesavinginDealActivity = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginDealActivity);
            CRMGlobalProperties.PrintwhilesavinginSupportActivity = GetUserSetting(ENCRMDefaultUserSettings.PrintwhilesavinginSupportActivity);

            CRMGlobalProperties.SendEmailwhilesavinginLead = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginLead);
            CRMGlobalProperties.SendEmailwhilesavinginDeal = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginDeal);
            CRMGlobalProperties.SendEmailwhilesavinginSales = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginSales);
            CRMGlobalProperties.SendEmailwhilesavinginSupport = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginSupport);
            CRMGlobalProperties.SendEmailwhilesavinginWarranty = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginWarranty);
            CRMGlobalProperties.SendEmailwhilesavinginLeadActivity = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginLeadActivity);
            CRMGlobalProperties.SendEmailwhilesavinginDealActivity = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginDealActivity);
            CRMGlobalProperties.SendEmailwhilesavinginSupportActivity = GetUserSetting(ENCRMDefaultUserSettings.SendEmailwhilesavinginSupportActivity);

            CRMGlobalProperties.SendSMSwhilesavinginLead = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginLead);
            CRMGlobalProperties.SendSMSwhilesavinginDeal = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginDeal);
            CRMGlobalProperties.SendSMSwhilesavinginSales = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginSales);
            CRMGlobalProperties.SendSMSwhilesavinginSupport = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginSupport);
            CRMGlobalProperties.SendSMSwhilesavinginWarranty = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginWarranty);
            CRMGlobalProperties.SendSMSwhilesavinginLeadActivity = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginLeadActivity);
            CRMGlobalProperties.SendSMSwhilesavinginDealActivity = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginDealActivity);
            CRMGlobalProperties.SendSMSwhilesavinginSupportActivity = GetUserSetting(ENCRMDefaultUserSettings.SendSMSwhilesavinginSupportActivity);
        }
        public static bool GetUserSetting(ENCRMDefaultUserSettings setting)
        {
            using (atACCContextEntities3 dbh = atContext3.CreateContext())
            {
                var userset = (from us in dbh.DefaultUserSettings
                               join usm in dbh.DefaultUserSettingMappings on us.id equals usm.FK_DefaultUserSettingsID
                               where usm.FK_LoginUserID == GlobalFunctions.LoginUserID && us.id == (int)setting
                               select usm).SingleOrDefault();
                return Convert.ToBoolean(userset != null ? userset.Value.ToInt32() : 0);
            }
        }
        public static bool CheckLeadIsClosed(int iLeadHDRID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == iLeadHDRID).SingleOrDefault();
            if (entLeadHDR.FK_LeadStatus == (int)ENMVLeadStatus.Close)
                return true;
            else
                return false;
        }
        public static bool CheckLeadIsReferenceWithDeal(int iLeadHDRID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.FK_LeadHDRID == iLeadHDRID).SingleOrDefault();
            if (entDealHDR != null)
                return true;
            else
                return false;
        }
        public static bool CheckDealIsClosed(int iDealHDRID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == iDealHDRID).SingleOrDefault();
            if (entDealHDR.FK_DealStatus == (int)ENMVDealStatus.Close)
                return true;
            else
                return false;
        }
        public static DateTime GetDeafultWarrantyDate(DateTime VoucherDate)
        {
            if (CRMGlobalProperties.DefaultPeriodType == 1)
            {
                return new DateTime(VoucherDate.Year, VoucherDate.Month, VoucherDate.Day + 1);
            }
            else if (CRMGlobalProperties.DefaultPeriodType == 2)
            {
                return new DateTime(VoucherDate.Year, VoucherDate.Month + 1, VoucherDate.Day);
            }
            else
            {
                return new DateTime(VoucherDate.Year + 1, VoucherDate.Month, VoucherDate.Day);
            }
        }
        public static bool CheckSupportIsClosed(int iSupportHDRID)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == iSupportHDRID).SingleOrDefault();
            if (entSupportHDR.FK_Status == (int)ENMVSupportStatus.Close)
                return true;
            else
                return false;
        }
        public static int GetTokenNumber(DateTime VoucherDate, DateTime StartDateTime)
        {
            atACCContextEntities3 dbCRM = atContext3.CreateContext();
            int TokenNumber = CRMGlobalProperties.DefaultStartTokeNumber;
            if (CRMGlobalProperties.DefaultResetOnAfterDays != 0)
            {
                DateTime StartDate = StartDateTime.AddDays(-CRMGlobalProperties.DefaultResetOnAfterDays);
                List<SupportHDR> entSupportHDRs = dbCRM.SupportHDRs.Where(x => x.VoucherDate >= StartDate && x.VoucherDate <= VoucherDate).ToList();
                if (entSupportHDRs.Count > 0)
                {
                    SupportHDR entSupportHDR = entSupportHDRs.Where(x => x.TokenNumber == CRMGlobalProperties.DefaultStartTokeNumber).FirstOrDefault();
                    if (entSupportHDR != null)
                    {
                        TokenNumber = CRMGlobalProperties.DefaultStartTokeNumber + entSupportHDRs.Count;
                    }
                    else
                    {
                        TokenNumber = CRMGlobalProperties.DefaultStartTokeNumber;
                    }
                }
                else
                {
                    TokenNumber = CRMGlobalProperties.DefaultStartTokeNumber;
                }
            }
            return TokenNumber;
        }
        public static void LoadDefaultSettings()
        {
            using (atACCContextEntities3 dbCRM = atContext3.CreateContext())
            {
                DefaultSettings defaultsettings = dbCRM.DefaultSettings.Where(x => x.id == 1).SingleOrDefault();

                CRMGlobalProperties.DefaultCashAccount = defaultsettings.CashAccount.ToInt32();
                CRMGlobalProperties.DefaultCardAccount = defaultsettings.CardAccount.ToInt32();
                CRMGlobalProperties.DefaultChequeAccount = defaultsettings.ChequeAccount.ToInt32();
                CRMGlobalProperties.DefaultDDAccount = defaultsettings.DD.ToInt32();
                CRMGlobalProperties.DefaultOnlineBankingAccount = defaultsettings.OnlineBanking.ToInt32();
                CRMGlobalProperties.DefaultEWalletAccount = defaultsettings.EWallet.ToInt32();
                CRMGlobalProperties.DefaultCardType = defaultsettings.CardType.ToInt32();
                CRMGlobalProperties.DefaultWarrantyPeriod = defaultsettings.WarrantyPeriod.ToInt32();
                CRMGlobalProperties.DefaultPeriodType = defaultsettings.PeriodType.ToInt32();
                CRMGlobalProperties.DefaultStartTokeNumber = defaultsettings.StartTokeNumber.ToInt32();
                CRMGlobalProperties.DefaultResetOnAfterDays = defaultsettings.ResetOnAfterDays.ToInt32();
            }
        }
        #endregion

        #region Account Posting
        public static VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, List<AnalysisDTL> entAnalysisDTLs)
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
        public static void DecorateVoucherHdr(VoucherHDR entVoucherHdr, int _ContextID, string _VoucherNo, DateTime dtVoucherDate, int _TransactionCurrencyID, decimal _dcVoucherTotal, string _referenceNumber, string _TransactionType, int? iLocationID = null)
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
        public static void DecorateVoucherDtl(VoucherDTL Vdtl, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks)
        {
            try
            {
                Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
                Vdtl.FK_AccountID = _AccountID;
                Vdtl.Narration = _Narration;
                Vdtl.ExRate = _exRate;
                Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
                Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
                Vdtl.Comments = sComments;
                Vdtl.Remarks = sRemarks;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _Amount, string sComments, string sRemarks)
        {
            decimal _HomeCurrencyAmount = _Amount * _exRate;
            decimal _TransactionCurrencyAmount = _Amount;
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
        #endregion

        #region Private Methods
        private static void ValidateVoucher(VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDtl)
        {
            try
            {

                if (entVoucherHdr.VoucherNo.Trim() == "") { throw new Exception("Invalid Voucher No in VoucherHdr"); }
                if (entVoucherHdr.TransactionType.Trim() == "") { throw new Exception("Invalid Transaction Type in VoucherHdr"); }

                if (entVoucherDtl != null)
                {
                    foreach (VoucherDTL vdtl in entVoucherDtl)
                    {
                        if (vdtl.FK_AccountID != 0 && entVoucherHdr.id != 0)
                        {
                            if (vdtl.FK_AccountID != 0 && entVoucherHdr.id != 0)
                            {
                                CheckBudget(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private static void CheckBudget(int iAccountID, decimal dcmAmount, int VoucherHdrID)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private static VoucherHDR PostToDb(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities3 db, List<AnalysisDTL> entAnalysisDTLs)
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
                    dtl.id = CRMGlobalProperties.iAnalysisPostCounter;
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
                    CRMGlobalProperties.iAnalysisPostCounter--;
                }
                return entVoucherHdr;
                #endregion

                return entVoucherHdr;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static void DeleteVoucher(int? _VoucherID, ref atACCContextEntities3 db)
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
        #endregion
    }
}
