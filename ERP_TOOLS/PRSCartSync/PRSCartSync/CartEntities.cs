using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRSCartSync
{
    public class OUTLETS
    {
        public string OutletName { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string StockEdit { get; set; }
        public string ID { get; set; }
    }
    public class ITEMS
    {
        public string AddedFrom { get; set; } // Admin
        public string BulkItem { get; set; }
        public string Category { get; set; }
        public string Discount { get; set; }
        public string Group { get; set; }
        public string HSNCode { get; set; }
        public string ItemDescription { get; set; }
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string ItemPrice { get; set; }
        public string OfferPrice { get; set; } // after dicount %
        public string Quantity { get; set; } // 1
        public string Unit { get; set; } // Unit
        public string WeightBased { get; set; }
        public string SIunit { get; set; }
        public string Factor { get; set; }
        public string Family { get; set; }
        public string SubCategory { get; set; }
        public string UserField7 { get; set; }
        public string UserField8 { get; set; }
        public string UserField9 { get; set; }
        public string UserField10 { get; set; }




    }
    public class ITEMSWithImage: ITEMS
    {
        public string ItemImage { get; set; }
    }
    public class FULLITEMS : ITEMSWithImage
    {
        public string CreatedCompany { get; set; }
        public string MaximumOrder { get; set; } // 0
        public int Point { get; set; }
        public string SpecialOffer { get; set; } // NO
        public string Status { get; set; } // Active
    }
    public class CompanyClass
    {
        public string CompanyName { get; set; }
        public string CompanyID { get; set; }
        public string CompanyAddress { get; set; }
    }
    public class OrderHDR
    {
        public string CreatedTime { get; set; }
        public string DeliveryDate { get; set; }
        public string OrderBy { get; set; }
        public string OrderID { get; set; }
        public string OutletID { get; set; }
        public Dictionary<string, OrderDTL> Items { get; set; }
        public string UpdatedTime { get; set; }
        public string OutletName { get; set; }

    }
    public class OrderDTL
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; }
        public string UpdatedTime { get; set; }
        public int? UnitID { get; set; }
        public decimal dcmRate { get; set; }
        public decimal dcmTotal { get; set; }
    }
    public class BILLHDR
    {
        public string CompanyID { get; set; }
        public string VoucherID { get; set; }
        public string VoucherNo { get; set; }
        public string VoucherDate { get; set; }
        public string GrandTotal { get; set; }
        public string Remarks { get; set; }
        public Dictionary<string, BILLDTL> Items { get; set; }
        public Dictionary<string,string> PurchaseOrderIDs { get; set; }
    }
    public class BILLDTL
    {
        public string DtlId { get; set; }
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Qty { get; set; }
        public string Unit { get; set; }
        public string SalesRate { get; set; }
        public string Amount { get; set; }
        public string Discount { get; set; }
        public string NetAmount { get; set; }
    }

}