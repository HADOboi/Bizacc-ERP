using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCORM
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
        Nullable<global::System.Int32> FK_DepoBranchID { get; set; }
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
        string TextilesBarcode { get; set; }
        decimal? SalesQty { get; set; }
        decimal? SalesAmount { get; set; }
    }
}
