using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERPWebService
{
    public class AccountGroupInput
    {
        public int decAccountGroupID { get; set; }
        public string strAccountGroupName { get; set; }
        public int decGroupUnder { get; set; }
        public string strNarration { get; set; }
        public bool boolIsDefault { get; set; }
        public string strNature { get; set; }
        public string strAffectGrossProfit { get; set; }
        public int decCreatedBy { get; set; }
        public DateTime dtCreatedOn { get; set; }
        public bool boolIsModified { get; set; }
        public int decModifiedBy { get; set; }
        public DateTime dtModificationOn { get; set; }
        public bool boolIsCancelled { get; set; }
    }
    public class AccountGroupInputItem
    {
        public int IntegrationID { get; set; }
        public AccountGroupInput Data { get; set; }
    }
    public class AccountGroupInputs
    {
        public string Url { get; set; }
        public List<AccountGroupInputItem> Data { get; set; }
    }
}
