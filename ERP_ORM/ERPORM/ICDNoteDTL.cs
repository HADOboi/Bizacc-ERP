using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCORM
{
	public interface ICDNoteDTL
	{
		Nullable<global::System.Int32> FK_ProductID { get; set; }
		Nullable<global::System.Decimal> Amount { get; set; }
		Nullable<global::System.Decimal> CGSTPerc { get; set; }
		Nullable<global::System.Decimal> CGSTAmount { get; set; }
		Nullable<global::System.Decimal> SGSTPerc { get; set; }
		Nullable<global::System.Decimal> SGSTAmount { get; set; }
		Nullable<global::System.Decimal> IGSTPerc { get; set; }
		Nullable<global::System.Decimal> IGSTAmount { get; set; }
		Nullable<global::System.Decimal> VATPerc { get; set; }
		Nullable<global::System.Decimal> VATAmount { get; set; }
		Nullable<global::System.Decimal> Tax1Perc { get; set; }
		Nullable<global::System.Decimal> Tax1Amount { get; set; }
		Nullable<global::System.Decimal> Tax2Perc { get; set; }
		Nullable<global::System.Decimal> Tax2Amount { get; set; }
		Nullable<global::System.Decimal> Tax3Perc { get; set; }
		Nullable<global::System.Decimal> Tax3Amount { get; set; }
		Nullable<global::System.Decimal> InclusiveAmount { get; set; }
		Nullable<global::System.Decimal> NetAmount { get; set; }
		Nullable<global::System.Int32> FK_TAX1SlabID { get; set; }
		Nullable<global::System.Int32> FK_TAX2SlabID { get; set; }
		Nullable<global::System.Int32> FK_TAX3SlabID { get; set; }
		Nullable<global::System.Int32> FK_VATSlabID { get; set; }
		Nullable<global::System.Int32> FK_GSTSlabID { get; set; }
	}
}
