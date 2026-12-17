using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace MobileSync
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
        public string  VehicleNo { get; set; }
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
        public string Amount { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string DeliveryDate { get; set; }
        public Dictionary<string, OrderDTL> Items { get; set; }
        public string OrderID { get; set; }
        public string OrderingDate { get; set; }
        public string Qty { get; set; }
        public string TaxAmount { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedTime { get; set; }
        public string TotalVAT { get; set; }
        public string TotalGST { get; set; }
        public string TotalCESS { get; set; }
        public string SalesType { get; set; }

        public string Status { get; set; }

        public string RefNo { get; set; }
    }
    public class OrderDTL
    {
        public string ItemID { get; set; }
        public string ItemName { get; set; }
        public string Qty { get; set; }
        public string Rate { get; set; }
        public string TaxAmount { get; set; }
        public string Total { get; set; }
        public string Unit { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedTime { get; set; }
        public string GSTAmount { get; set; }
        public string VATAmount { get; set; }
        public string CESSAmount { get; set; }
        public string InclusiveRate { get; set; }
        public string DiscAmount { get; set; }
        public string DiscPercentage { get; set; }
    }
    
    public class BillHDR
    {
        public string AgainstVoucherNo { get; set; }

        public string Amount { get; set; }
        public string Balance { get; set; }
        public string BillAmount { get; set; }
        public string CardReceived { get; set; }
        public string CashReceived { get; set; }
        public string CustomerID { get; set; }
        public string CustomerName { get; set; }
        public string Discount { get; set; }
        public string DeliveryDate { get; set; }
        public Dictionary<string, OrderDTL> Items { get; set; }
        public string OrderID { get; set; }
        public string OrderingDate { get; set; }
        public string Qty { get; set; }
        public string RoundOff { get; set; }
        public string SettledBy { get; set; }
        public string SettledTime { get; set; }
        public string TaxAmount { get; set; }
        public string TotalReceived { get; set; }
        public string UpdatedBy { get; set; }
        public string UpdatedTime { get; set; }
        public string VoucherDate { get; set; }
        public string TotalVAT { get; set; }
        public string TotalGST { get; set; }
        public string TotalCESS { get; set; }

        public string SalesType { get; set; }
        public string RefNo { get; set; }
    }

}
