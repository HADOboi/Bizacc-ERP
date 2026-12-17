using System;
using System.Collections.Generic;

namespace MagentoECom
{
    public class StockRequest
    {
        public string Store { get; set; }
        public List<string> SKU { get; set; }
    }
    public class OrderRequest
    {
        public string Store { get; set; }
        public string OrderId { get; set; }
        public DateTime OrderDateTime { get; set; }
        public string comment { get; set; }
        public List<OrderItem> items { get; set; }
        public CustomerDetails customerDetails { get; set; }
        public Address billingAddress { get; set; }
        public Address shippingAddress { get; set; }
    }
    public class OrderResponse
    {
        public bool Status { get; set; }
        public string OrderId { get; set; }
        
    }
    public class OrderItem
    {
        public string itemSku { get; set; }
        public int itemQty { get; set; }
        public decimal itemPrice { get; set; }
        public decimal itemDiscountAmount { get; set; }
        public int itemDiscountPercentage { get; set; }
        public string itemComment { get; set; }
        public decimal vatAmount { get; set; }
        public int vatValue { get; set; }
    }
    public class CustomerDetails
    {
        public int customerId { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string emailAddress { get; set; }
        public int phoneNumber { get; set; }
    }

    public class Address
    {
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public int postcode { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string emailAddress { get; set; }
        public int phoneNumber { get; set; }
        public double latitude { get; set; }
        public double Longitude { get; set; }
    }
}
