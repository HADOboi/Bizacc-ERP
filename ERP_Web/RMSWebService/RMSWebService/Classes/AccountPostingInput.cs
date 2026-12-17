using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPWebService
{
    public class AccountPostingInput
    {
        public int decLedgerPostingID { get; set; }
        public DateTime dtDate { get; set; }
        public int decVoucherTypeID { get; set; }
        public string strVoucherNumber { get; set; }
        public int decLedgerID { get; set; }
        public decimal decDebit { get; set; }
        public decimal decCredit { get; set; }
        public int decDetailsID { get; set; }
        public int decYearID { get; set; }
        public string strInvoiceNumber { get; set; }
        public string strChequeNumber { get; set; }
        public int decCreatedBy { get; set; }
        public DateTime dtCreatedOn { get; set; }
        public bool boolIsModified { get; set; }
        public int decModifiedBy { get; set; }
        public DateTime dtModificationOn { get; set; }
        public bool boolIsCancelled { get; set; }
    }
    public class AccountPostingInputItem
    {
        public int IntegrationID { get; set; }
        public AccountPostingInput Data { get; set; }
    }
    public class AccountPostingInputs
    {
        public string Url { get; set; }
        public List<AccountPostingInputItem> Data { get; set; }
    }
}
