using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPWebAPI.Models
{
    public interface IInventoryDTL2
    {
        System.Int32 id { get; set; }
        Nullable<global::System.Int32> FK_ProductID { get; set; }
        Nullable<global::System.Decimal> Rate { get; set; }
        Nullable<global::System.Decimal> Qty { get; set; }
        Nullable<global::System.Decimal> Amount { get; set; }
        Nullable<global::System.Decimal> NetAmount { get; set; }
        Nullable<global::System.Decimal> FreeQty { get; set; }
        Nullable<global::System.Int32> FK_BatchID { get; set; }
        Nullable<global::System.Int32> FK_RateID { get; set; }
        Nullable<global::System.Int32> FK_UnitID { get; set; }
        String UserType1 { get; set; }
        String UserType2 { get; set; }
        String UserType3 { get; set; }
        String UserType4 { get; set; }
        decimal? SalesRate { get; set; }
        decimal? InclusiveRate { get; set; }
        string ProductCode { get; set; }
        string ProductName { get; set; }
        int? iBarcode { get; set; }
        decimal? TaxableAmount { get; set; }

        string SerialNumbers { get; set; }
        string ItemNote { get; set; }


    }

    public partial class SalesDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? SalesOrderHDRID { get; set; }
        public int? SalesOrderDTLID { get; set; }
        public int? SalesEstimationHDRID { get; set; }
        public int? SalesEstimationDTLID { get; set; }
        public int? DeliveryNoteHDRID { get; set; }
        public int? DeliveryNoteDTLID { get; set; }
        public int? SalesHDRID { get; set; }
        public int? SalesDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? PurchaseSalesDataID { get; set; }
        public int? PurchaseHDRID { get; set; }
        public int? PurchaseDTLID { get; set; }
        public int? ProjectID { get; set; }
        public decimal? Profit { get; set; }
    }
}
