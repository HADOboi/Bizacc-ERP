using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ProductionORM
{
    public partial class BillofMaterialProductDTL : IInventoryDTL2
    {
        public decimal? Rate { get; set; }
        public decimal? Cost { get; set; }
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? Amount { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }

    public partial class BillofMaterialComponentDTL : IInventoryDTL2
    {
        public decimal? Rate { get; set; }
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? Amount { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }
    public partial class ProductionOrderProductDTL : IInventoryDTL2
    {
        public decimal? Cost { get; set; }
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }
    public partial class SalesDTL : IInventoryDTL2
    {
        public decimal? Cost { get; set; }
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
    }

    public partial class ProductionOrderComponentDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }
    public partial class ProductionReceiptHDR : IInventoryHDR
    {
        public int? FK_DepoBranchID { get; set; }
        public int? FK_CashAccountID { get; set; }
        public decimal? ExRate { get; set; }
    }
    public partial class ProductionReceiptProductDTL : IInventoryDTL2
    {
        public decimal? Cost { get; set; }
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }

    public partial class ProductionReceiptComponentDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? FreeQty { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
    }


}
