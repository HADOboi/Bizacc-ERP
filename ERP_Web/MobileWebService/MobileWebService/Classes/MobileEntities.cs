using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ERPWebAPI
{
    public class User
    {
        public string GenerateInvoicePrivilege { get; set; }
        public string ID { get; set; }
        public string Name { get; set; }
        public string RatePrivilege { get; set; }
        public string ReceiptCalendarPrivilege { get; set; }
        public string ReceiptPortalPrivilege { get; set; }
        public string SalesReportPrivilege { get; set; }
        public string StockVisibiltyPrivilege { get; set; }
        public string VanNO { get; set; }
        public int RefID { get; set; }
        public string UserType { get; set; }
        public int empID { get; set; }
        public string HidePurchaseRate { get; set; }
        public string SalesManWiseParty { get; set; }
        public string ArabicPrint { get; set; }
        public string ImageSelection { get; set; }
        public string SalesRateLessThanPurchaseRate { get; set; }
        public string BlockNegativeStock { get; set; }
        public string BlockSalesRateLessThanMinimumSalesRate { get; set; }
        public string HideCashReceived { get; set; }
        public string HideCardReceived { get; set; }
        public string HideRoundoff { get; set; }
        public string HideTotalStock { get; set; }
    }
    public class GroupLedData
    {
        public string TotalBalance { get; set; }
        public Dictionary<string, Object> Data { get; set; }
    }
    public class PartyLedData
    {
        
        public string TotalBalance { get; set; }
        public Dictionary<string, Object> Data { get; set; }
    }
    public class DayLedData
    {
        public string ClosingBalance { get; set; }
        public string TotalBalance { get; set; }
        public Dictionary<string, LedgerData> Data { get; set; }
    }
    public class LedgerData
    {
        public string Date { get; set; }
        public string Voucher { get; set; }
        public string Debit { get; set; }
        public string Credit { get; set; }
        public string Balance { get; set; }
        public string Particulars { get; set; }
    }
    public class NewCustomer
    {
        public string CustomerName { get; set; }
        public string Description { get; set; }
        public string ID { get; set; }
        public string UserID { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string TRNNumber { get; set; }


    }
    public class Details
    {
        public string CompanyName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public string SubEndDate { get; set; }
        public string DecimalPoint { get; set; }
        public string CurrencyIcon { get; set; }
        public string LastUpdate { get; set; }
        public string GSTNO { get; set; }

        public string TRNNO { get; set; }
        public string ItemWiseDiscount { get; set; }

        public string PrinterType { get; set; }
         
        public string DisablePrinterButton { get; set; }
        public string CreateNewCustomer { get; set; }

        public string FreeIssue { get; set; }

        public string SalesReturn { get; set; }
        public string CodeBasedBarcode { get; set; }

    }
    public class SalesTypes
    {
        public string ID { get; set; }
        public string Name { get; set; }
    }
    public class Customers
    {
        public string CustomerID { get; set; }
        public string Name { get; set; }
        public string ArabicName { get; set; }
        public string VATNO { get; set; }
        public string GSTNO { get; set; }
        public string Balance { get; set; }
        public string MobileNumber { get; set; }
        public string Address { get; set; }

        public string TRNNO { get; set; }
        public string EmployeeMobile { get; set; }
        public string CustomerCode { get; set; }

    }
    public class Stocks
    {
        public string ItemName { get; set; }
        public string ItemID { get; set; }
        public string PurchaseRate { get; set; }
        public string SaleRate { get; set; }
        public Dictionary<string, string> Stock { get; set; }
        public string Category { get; set; }

    }
   
    public class SalesData
    {
        public string Date { get; set; }
        public string PartyName { get; set; }
        public string GrandAmount { get; set; }
        public string Paid { get; set; }
        public string Balance { get; set; }
    }
    public class Items
    {
        public string ItemName { get; set; }
        public string GST { get; set; }
        public string VAT { get; set; }
        public string AdditionalTax { get; set; }
        public Dictionary<string, Unit> RateAndStock { get; set; }
        public string ItemID { get; set; }
        public string TotalStock { get; set; }
        public string Description { get; set; }
        public string SaleUnit { get; set; }
        public string SalesStock { get; set; }
        public string GSTInclusive { get; set; }
        public string VATInclusive { get; set; }
        public string AdditionalTaxInclusive { get; set; }
        public string MinimumSalesRate { get; set; }
        public string Code { get; set; }
    }
    public class ItemImage
    {
        public string ImageUrl { get; set; }
    }
    public class Unit
    {
        public string Rate { get; set; }
        public Dictionary<string, string> Stock { get; set; }
        public string PurchaseRate { get; set; }
        public string MinimumSalesRate { get; set; }
    }
    public class AllOrders
    {

    }
    public class Bills
    {

    }
    public class ItemBarcode
    {
        public string ItemId { get; set; }
        public string Code { get; set; }
        public string Unit { get; set; }
    }
    public class OrderHDR
    {
        public decimal BillAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string DeliveryDate { get; set; }
        public List<OrderDTL> Items { get; set; }
        public string OrderID { get; set; }
        public string OrderingDate { get; set; }
        
        public string UpdatedTime { get; set; }
        
        public int SalesTypeID { get; set; }

        public string Remarks { get; set; }
        
        public int UserID { get; set; }
        
    }
    public class OrderDTL
    {
        public int SlNo { get; set; }
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public decimal Qty { get; set; }
        public decimal Rate { get; set; }
        
        public int UnitID { get; set; }
        public string UnitName { get; set; }
        public decimal Amount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal VATAmount { get; set; }
        public decimal CESSAmount { get; set; }
        public decimal DiscAmount { get; set; }
        public decimal DiscPercentage { get; set; }
        public decimal Total { get; set; }
    }
    
    public class InvoiceHDR
    {
        
        public decimal BillAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        public decimal CardReceived { get; set; }
        public decimal CashReceived { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }

        public string DeliveryDate { get; set; }
        public List<InvoiceDTL> Items { get; set; }
        public string InvoiceID { get; set; }
        public string OrderID { get; set; }
        public string InvoiceDate { get; set; }
        
        public decimal RoundOff { get; set; }
        public decimal AddnlRoundOff { get; set; }

        public string UpdatedTime { get; set; }
        

        public int SalesTypeID { get; set; }
        public string Remarks { get; set; }
        
        public int UserID { get; set; }

        public string Mode { get; set; }
        public decimal Amount { get; set; }
        public string InstDate { get; set; }
        public string InstNo { get; set; }
    }

    public class InvoiceDTL : OrderDTL
    {

    }
    public class ReturnHDR
    {

        public decimal BillAmount { get; set; }
        public decimal TotalDiscount { get; set; }
        public decimal TotalTax { get; set; }
        
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }

        public string DeliveryDate { get; set; }
        public List<ReturnDTL> Items { get; set; }
        public string ReturnID { get; set; }
        public string InvoiceDate { get; set; }

        public decimal RoundOff { get; set; }
        public decimal AddnlRoundOff { get; set; }

        public string UpdatedTime { get; set; }


        public int SalesTypeID { get; set; }
        public string Remarks { get; set; }

        public int UserID { get; set; }
    }

    public class ReturnDTL : OrderDTL { }

    public class ReceiptHDR
    {
        public string InvoiceID { get; set; }
        public decimal BillAmount { get; set; }
        public decimal OldBalance { get; set; }
        public int CustomerID { get; set; }
        public string CustomerName { get; set; }

        public string OrderID { get; set; }
        public string InvoiceDate { get; set; }


        public string UpdatedTime { get; set; }


        public string Remarks { get; set; }

        public int UserID { get; set; }

        public string Mode { get; set; }
        public decimal Amount { get; set; }
        public string InstDate { get; set; }
        public string InstNo { get; set; }
    }
}

