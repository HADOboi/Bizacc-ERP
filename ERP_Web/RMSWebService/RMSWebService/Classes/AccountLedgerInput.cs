using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPWebService
{
    public class AccountLedgerInput
    {
        public int decLedgerID { get; set; }
        public int decAccountGroupID { get; set; }
        public int decCategoryID { get; set; }
        public string strLedgerName { get; set; }
        public decimal decOpeningBalance { get; set; }
        public bool boolIsDefault { get; set; }
        public string strCrOrDr { get; set; }
        public string strNarration { get; set; }
        public string strMailingName { get; set; }
        public string strAddress { get; set; }
        public string strPhone { get; set; }
        public int decMobileCodeID { get; set; }
        public string strMobile { get; set; }
        public string strEmailId { get; set; }
        public int intCreditedPeriod { get; set; }
        public decimal decCreditLimit { get; set; }
        public int decPricingLevelId { get; set; }
        public bool boolBillByBill { get; set; }
        public string strTin { get; set; }
        public string strCst { get; set; }
        public string strPan { get; set; }
        public int decRouteId { get; set; }
        public string strBankAccountNumber { get; set; }
        public string strBranchName { get; set; }
        public string strBranchCode { get; set; }
        public int decAreaId { get; set; }
        public string strImagePath { get; set; }
        public byte[] byteImage { get; set; }
        public int decCreatedBy { get; set; }
        public DateTime dtCreatedOn { get; set; }
        public bool boolIsModified { get; set; }
        public int decModifiedBy { get; set; }
        public DateTime dtModificationOn { get; set; }
        public bool boolIsCancelled { get; set; }
    }
    public class AccountLedgerInputItem
    {
        public int IntegrationID { get; set; }
        public AccountLedgerInput Data { get; set; }
    }
    public class AccountLedgerInputs
    {
        public string Url { get; set; }
        public List<AccountLedgerInputItem> Data { get; set; }
    }
}
