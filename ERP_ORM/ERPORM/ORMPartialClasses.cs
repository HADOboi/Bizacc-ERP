using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Data.SqlClient;
using System.ComponentModel;
namespace atACCORM
{
    public partial class ControlProperti
    {
        public bool EditStatus { get; set; }
    }
    public partial class BundleComponentDTL:IInventoryDTL2
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? Amount { get ; set ; }
        public decimal? NetAmount { get ; set ; }
        public decimal? FreeQty { get ; set ; }
        public int? FK_BatchID { get ; set ; }
        public int? FK_RateID { get ; set ; }
        public string UserType1 { get ; set ; }
        public string UserType2 { get ; set ; }
        public string UserType3 { get ; set ; }
        public string UserType4 { get ; set ; }
        public decimal? SalesRate { get ; set ; }
        public decimal? InclusiveRate { get ; set ; }
        public int? iBarcode { get ; set ; }
        public decimal? TaxableAmount { get ; set ; }
        public string SerialNumbers { get ; set ; }
        public string ItemNote { get ; set ; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class BundleComponentHDR : IInventoryDTL2
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? Rate { get ; set ; }
        public decimal? Amount { get ; set ; }
        public decimal? NetAmount { get ; set ; }
        public decimal? FreeQty { get ; set ; }
        public int? FK_BatchID { get ; set ; }
        public int? FK_RateID { get ; set ; }
        public string UserType1 { get ; set ; }
        public string UserType2 { get ; set ; }
        public string UserType3 { get ; set ; }
        public string UserType4 { get ; set ; }
        public decimal? SalesRate { get ; set ; }
        public decimal? InclusiveRate { get ; set ; }
        public int? iBarcode { get ; set ; }
        public decimal? TaxableAmount { get ; set ; }
        public string SerialNumbers { get ; set ; }
        public string ItemNote { get ; set ; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }

    public partial class WacDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? TaxableAmount { get; set; }
        public decimal? ExRate { get; set; }
        public decimal? TotalAdjustment { get; set; }
        public decimal? TotalAmountLC { get; set; }
        public int? FK_RateID { get; set; }
        public decimal? TotalDiscount { get; set; }
        public decimal? TotalTax { get; set; }
        public decimal? Amount { get; set; }
    }
    public partial class OpeningStockDTL :IInventoryDTL2
    {
        public decimal? SalesRate {get;set;}
		public decimal? InclusiveRate { get; set; }
        public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class ItemwiseInsurance
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal Amount { get; set; }
        public decimal NetAmount { get; set; }
    }
    public partial class ExcessDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
        public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class ServiceDepartmentSalesInvoiceDTL
    {
        public string VoucherNo { get; set; }
    }
    public partial class ServiceDepartmentServiceInvoiceDTL
    {
        public string VoucherNo { get; set; }
    }
    public partial class ShortageDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
        public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class DamageDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
        public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class MaterialIssueDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? InclusiveRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class PurchaseDTL : IInventoryDTL, IInventoryDTL2, IInventoryDTL3
    {
        public decimal? SalesRate { get; set; }
        public decimal? SalesRateLC { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? PurchaseOrderHDRID { get; set; }
        public int? PurchaseOrderDTLID { get; set; }
        public int? PurchaseEstimationHDRID { get; set; }
        public int? PurchaseEstimationDTLID { get; set; }
        public int? MaterialReceiptHDRID { get; set; }
        public int? MaterialReceiptDTLID { get; set; }
        public int? iBarcode { get; set; }
        public decimal? SalesRate1 { get; set; }
        public decimal? SalesRate2 { get; set; }
        public decimal? SalesRate3 { get; set; }
        public decimal? SalesRate4 { get; set; }

        public string SerialNumbers { get; set; }

        public decimal? MRPRate { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class ServicePurchaseDTL : IServiceDTL
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public int? ServicePurchaseOrderHDRID { get; set; }
        public int? ServicePurchaseOrderDTLID { get; set; }
		public int? iBarcode { get; set; }
		public decimal? FreeQty { get; set; }
    }
	public partial class ServicePurchaseOrderDTL : IServiceDTL
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
		public int? iBarcode { get; set; }
		public decimal? FreeQty { get; set; }
    }
	public partial class ServiceSalesDTL : IServiceDTL
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
        public int? ServiceSalesOrderHDRID { get; set; }
        public int? ServiceSalesOrderDTLID { get; set; }
		public int? iBarcode { get; set; }
		public decimal? FreeQty { get; set; }
    }
	public partial class ServiceSalesOrderDTL : IServiceDTL
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ServiceCode { get; set; }
        public string ServiceName { get; set; }
		public int? iBarcode { get; set; }
		public decimal? FreeQty { get; set; }
    }
    public partial class SalesDTL : IInventoryDTL,IInventoryDTL2, IUserTypeDTL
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
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class POSDTL : IInventoryDTL, IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string UnitName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public decimal? SalesmanCommision { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class CounterSalesDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class FloorSalesDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class SalesOrderDTL : IInventoryDTL, IInventoryDTL2, IUserTypeDTL
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? SalesEstimationHDRID { get; set; }
        public int? SalesEstimationDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class SalesEstimationDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? SalesCostingHDRID { get; set; }
        public int? SalesCostingDTLID { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class SalesCostingDTL : IInventoryDTL, IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class SalesPackingProductDTL : IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public decimal? Rate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? NetAmount { get; set; }


        public decimal? InclusiveRate { get; set; }
        public decimal? TaxableAmount { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }

    }
    public partial class DeliveryNoteDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? SalesOrderHDRID { get; set; }
        public int? SalesOrderDTLID { get; set; }
        public int? SalesEstimationHDRID { get; set; }
        public int? SalesEstimationDTLID { get; set; }
        public int? SalesHDRID { get; set; }
        public int? SalesDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class PurchaseReturnDTL : IInventoryDTL, IInventoryDTL2
    {
        public decimal? SalesRate { get; set; }
        public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? PurchaseHDRID { get; set; }
        public int? PurchaseDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class SalesReturnDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? SalesHDRID { get; set; }
        public int? SalesDTLID { get; set; }
        public int? iBarcode { get; set; }
        public int? POSHDRID { get; set; }
        public int? POSDTLID { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public List<ExpressionValueDTL> ExpressionValues { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class PurchaseOrderDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? PurchaseEstimationHDRID { get; set; }
        public int? PurchaseEstimationDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class PurchaseEstimationDTL : IInventoryDTL, IInventoryDTL2
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class MaterialReceiptDTL : IInventoryDTL, IInventoryDTL2, IInventoryDTL3
    {
		public decimal? SalesRate { get; set; }
		public decimal? GrossAmount { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int? PurchaseOrderHDRID { get; set; }
        public int? PurchaseOrderDTLID { get; set; }
        public int? PurchaseEstimationHDRID { get; set; }
        public int? PurchaseEstimationDTLID { get; set; }
        public int? PurchaseHDRID { get; set; }
        public int? PurchaseDTLID { get; set; }
        public int? iBarcode { get; set; }
        public string SerialNumbers { get; set; }
        public decimal? AddnlAmount { get; set; }
        public decimal? InclAddnlAmount { get; set; }
        public decimal? Discount2 { get; set; }
        public decimal? Discount2Perc { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class StockTransferDTL : IInventoryDTL2
	{
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public decimal? FreeQty { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class StockReceiveDTL : IInventoryDTL2
	{
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public decimal? FreeQty { get; set; }
        public string SerialNumbers { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class BundlingHDR : IInventoryDTL2
	{
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public decimal? FreeQty { get; set; }
        public string SerialNumbers { get; set; }
        public string ItemNote { get; set; }
        public string OtherUnit { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class BundlingDTL : IInventoryDTL2
	{
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public decimal? FreeQty { get; set; }
        public string SerialNumbers { get; set; }
        public string ItemNote { get; set; }
        public string OtherUnit { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
	public partial class ProductOpeningStock : IInventoryDTL2, IInventoryHDR
	{
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public decimal? GrossAmount { get; set; }
		public decimal? NetAmount { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public int? FK_CashAccountID { get; set; }
		public decimal? ExRate { get; set; }
        public string SerialNumbers { get; set; }
        public string VoucherNo { get; set; }
        public string ItemNote { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
 

    public partial class InventoryDTL2 : IInventoryDTL2
	{
		public int id { get; set; }
		public int? FK_ProductID { get; set; }
		public decimal? Rate { get; set; }
		public decimal? Qty { get; set; }
		public decimal? Amount { get; set; }
		public decimal? NetAmount { get; set; }
		public decimal? FreeQty { get; set; }
		public int? FK_BatchID { get; set; }
		public int? FK_RateID { get; set; }
		public int? FK_UnitID { get; set; }
		public String UserType1 { get; set; }
		public String UserType2 { get; set; }
		public String UserType3 { get; set; }
		public String UserType4 { get; set; }
		public decimal? SalesRate { get; set; }
		public decimal? InclusiveRate { get; set; }
		public string ProductCode { get; set; }
		public string ProductName { get; set; }
		public int? iBarcode { get; set; }
        public decimal? TaxableAmount { get; set; }
		public int? SlNo { get; set; }
        public string SerialNumbers { get; set; }
        public string ItemNote { get; set; }
        public DateTime? ManufDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public decimal? StickerQty { get; set; }
        public int? FK_DepoBranchID { get; set; }
        public string TextilesBarcode { get; set; }
        public decimal? SalesQty { get; set; }
        public decimal? SalesAmount { get; set; }
    }
    public partial class PurchaseOrderHDR :IInventoryHDR
    {

    }
    public partial class PurchaseEstimationHDR : IInventoryHDR
    {

    }
    public partial class SalesOrderHDR:IInventoryHDR
    {

    }
    public partial class SalesEstimationHDR:IInventoryHDR
    {

    }
    public partial class SalesCostingHDR : IInventoryHDR
    {

    }
    public partial class PurchaseHDR : IInventoryHDR
	{ 
	
	}
	public partial class PurchaseReturnHDR : IInventoryHDR
	{

	}
	public partial class MaterialReceiptHDR : IInventoryHDR
	{

	}
	public partial class SalesHDR : IInventoryHDR
	{

	}
	public partial class SalesReturnHDR : IInventoryHDR
	{

	}
	public partial class CounterSalesHDR : IInventoryHDR
	{

	}
	public partial class DeliveryNoteHDR : IInventoryHDR
	{

	}
	public partial class FloorSalesHDR : IInventoryHDR
	{

	}
	public partial class POSHDR : IInventoryHDR
	{

	}
	public partial class DamageHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get ; set ; }
		public decimal? ExRate { get; set; }
	}
    public partial class MaterialIssueHDR : IInventoryHDR
    {
        public int? FK_CashAccountID { get; set; }
        public decimal? ExRate { get; set; }
    }
    public partial class ExcessHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class OpeningStockHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class ShortageHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class StockTransferHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public int? FK_DepoBranchID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class StockReceiveHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public int? FK_DepoBranchID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class BundlingHDR : IInventoryHDR
	{
		public int? FK_CashAccountID { get; set; }
		public decimal? ExRate { get; set; }
	}
	public partial class CurrencyDTL
	{
		public string Change { get; set; }
		public string Code { get; set; }
		public string Name { get; set; }
	}
    public partial class CashAllocationDTL
    {
       public string PartyVNo { get; set; }
        public Boolean Selected { get; set; }
        public int? FK_AccountID { get; set; }
        public string AccountName { get; set; }
    }
    
    public partial class BankVoucherAllocationDTL
    {
        public string PartyVNo { get; set; }
        public Boolean Selected { get; set; }
        public int? FK_AccountID { get; set; }
        public string AccountName { get; set; }
    }
    public partial class MenuDetail
    {
        public bool? EnableSave;
        public bool? EnableEdit;
        public bool? EnableDelete;
        public bool? EnablePrint;
        public bool? MenuVisible;
    }
	public partial class CreditNoteDTL : ICDNoteDTL
	{
		public string ProductName { get; set; }
	}
	public partial class DebitNoteDTL : ICDNoteDTL
	{
		public string ProductName { get; set; }
	}
    public partial class SalaryProcessingEmployeeDTL
    {
        public string EmployeeName { get; set; }
        public decimal TotalEarning { get; set; }
        public decimal TotalDeduction { get; set; }
    }
    public partial class SalaryProcessingComponentDTL
    {
        public string ComponentName { get; set; }
        public int ComponentTypeID { get; set; }
        public int EmployeeID { get; set; }
    }
    public partial class SalaryPaymentEmployeeDTL
    {
        public string EmployeeName { get; set; }
        public decimal TotalEarning { get; set; }
        public decimal TotalDeduction { get; set; }
        public decimal NetAmount { get; set; }
    }
    public partial class BillWiseOpening
    {
        public string DebitCredit { get; set; }
        
    }
    public partial class PromotionProductDTL
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal? SalesRate { get; set; }
    }
    public partial class ProductUnit
    {
        public int? SlNo { get; set; }
        public string UnitBarcode { get; set; }
        public decimal? PurchaseRate { get; set; }
        public decimal? SalesRate { get; set; }
    }
    public partial class AccountLedger
    {
        public string Mobile { get; set; }
    }
    public  class atContext
    {
       
        /// <summary>
        /// Create a new EF6 dynamic data context using the specified provider connection string.
        /// </summary>
        /// <param name="providerConnectionString">Provider connection string to use. Usually a standart ADO.NET connection string.</param>
        /// <returns></returns>
        public static atACCContextEntities CreateContext()
        {
            try
            {
                if (ORMProperties.ConnectionString == "" || ORMProperties.ConnectionString == null) { throw new atInvalidConnectionException("Connection Not Initialized!"); }
                atACCContextEntities db = new atACCContextEntities(ORMProperties.ConnectionString);
                db.CommandTimeout = 300;
                return db;
            }
            catch (atInvalidConnectionException) { return null; }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
   

}
