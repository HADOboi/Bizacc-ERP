using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EwayBill
{
    public class BillList
    {
        public string userGstin { get; set; }
        public string supplyType { get; set; }
        public int subSupplyType { get; set; }
        public string docType { get; set; }
        public string docNo { get; set; }
        public string docDate { get; set; }
        public int transType { get; set; }
        public string fromTrdName { get; set; }
        public string fromGstin { get; set; }
        public string fromAddr1 { get; set; }
        public string fromAddr2 { get; set; }
        public string fromPlace { get; set; }
        public string fromPincode { get; set; }
        public int fromStateCode { get; set; }
        public int actualFromStateCode { get; set; }
        public string toTrdName { get; set; }
        public string toGstin { get; set; }
        public string toAddr1 { get; set; }
        public string toAddr2 { get; set; }
        public string toPlace { get; set; }
        public string toPincode { get; set; }
        public int toStateCode { get; set; }
        public int actualToStateCode { get; set; }
        public decimal totalValue { get; set; }
        public decimal cgstValue { get; set; }
        public decimal sgstValue { get; set; }
        public decimal igstValue { get; set; }
        public decimal cessValue { get; set; }
        public decimal TotNonAdvolVal { get; set; }
        public decimal OthValue { get; set; }
        public int mainHsnCode { get; set; }
        public decimal totInvValue { get; set; }
        public int transMode { get; set; }
        public int transDistance { get; set; }
        public string transporterName { get; set; }
        public string transPorterId { get; set; }
        public string transDocNo { get; set; }
        public string transDocDate { get; set; }
        public string vehicleNo { get; set; }
        public string vehicleType { get; set; }
        public List<ItemList> itemList { get; set; }
    }
}
