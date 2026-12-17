using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCORM
{
	public interface IInventoryDTL
	{
		 System.Int32 id { get;set; }
		 Nullable<global::System.Int32> FK_ProductID { get; set; }
		 Nullable<global::System.Decimal> Rate { get; set; }
		 Nullable<global::System.Decimal> Qty { get; set; }
		 Nullable<global::System.Decimal> Amount { get; set; }
		 Nullable<global::System.Decimal> SlabDiscountPerc {get;set;}
		 Nullable<global::System.Decimal> SlabDiscount { get; set; }
		 Nullable<global::System.Decimal> SpcialDiscount { get; set; }
		 Nullable<global::System.Decimal> AddnlDiscount { get; set; }
		 Nullable<global::System.Decimal> TaxableAmount { get; set; }
		 Nullable<global::System.Decimal> CGSTPerc { get; set; }
		 Nullable<global::System.Decimal> CGSTAmount { get; set; }
		 Nullable<global::System.Decimal> SGSTPerc { get; set; }
		 Nullable<global::System.Decimal> SGSTAmount { get; set; }
		 Nullable<global::System.Decimal> IGSTPerc { get; set; }
		 Nullable<global::System.Decimal> IGSTAmount { get; set; }
		 Nullable<global::System.Decimal> VATPerc { get; set; }
		 Nullable<global::System.Decimal> VATAmount { get; set; }
		 Nullable<global::System.Decimal> ExcisePerc { get; set; }
		 Nullable<global::System.Decimal> ExciseAmount { get; set; }
		 Nullable<global::System.Decimal> Tax1Perc { get; set; }
		 Nullable<global::System.Decimal> Tax1Amount { get; set; }
		 Nullable<global::System.Decimal> Tax2Perc { get; set; }
		 Nullable<global::System.Decimal> Tax2Amount { get; set; }
		 Nullable<global::System.Decimal> Tax3Perc { get; set; }
		 Nullable<global::System.Decimal> Tax3Amount { get; set; }
		 Nullable<global::System.Decimal> AddnlTaxPerc { get; set; }
		 Nullable<global::System.Decimal> AddnlTaxAmount { get; set; }
		 Nullable<global::System.Decimal> InclusiveRate { get; set; }
		 Nullable<global::System.Decimal> NetAmount { get; set; }
		 Nullable<global::System.Decimal> DiscountPerc { get; set; }
		 Nullable<global::System.Decimal> AddnlDiscPerc { get; set; }
		 Nullable<global::System.Decimal> FreeQty { get; set; }
		 Nullable<global::System.Int32> FK_TAX1SlabID { get; set; }
		 Nullable<global::System.Int32> FK_TAX2SlabID { get; set; }
		 Nullable<global::System.Int32> FK_TAX3SlabID { get; set; }
		 Nullable<global::System.Int32> FK_AddnlTaxSlabID { get; set; }
		 Nullable<global::System.Int32> FK_VATSlabID { get; set; }
		 Nullable<global::System.Int32> FK_DiscountSlabID { get; set; }
		 Nullable<global::System.Int32> FK_ExciseSlabID { get; set; }
		 Nullable<global::System.Int32> FK_GSTSlabID { get; set; }
		 Nullable<global::System.Int32> FK_BatchID { get; set; }
		 Nullable<global::System.Int32> FK_RateID { get; set; }
		 Nullable<global::System.Int32> FK_UnitID { get; set; }
		 String UserType1 { get; set; }
		 String UserType2 { get; set; }
		 String UserType3 { get; set; }
		 String UserType4 { get; set; }
		  decimal? SalesRate { get; set; }
		  decimal? GrossAmount { get; set; }
		  string ProductCode { get; set; }
		  string ProductName { get; set; }
          int? iBarcode { get; set; }
		  decimal? AddnlAmount { get; set; }
		  decimal? InclAddnlAmount { get; set; }

		Nullable<global::System.Decimal> Discount2 { get; set; }
		Nullable<global::System.Decimal> Discount2Perc { get; set; }
	}
}
