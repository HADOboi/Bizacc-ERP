using System;
using System.Collections.Generic;

using System.Text;


namespace ZatcaEaseOnboard.Invoice
{
    public class Item
    {
        public string ItemName;
        public double UnitPrice;
        public double Quantity;
        public double Discount;
        public double ZeroTaxDiscount;
        public double GrossPrice;
        public double NetPrice;//Taxable amt
        public double ZeroTaxNetPrice;// Zero Tax  - Taxable amt
        public double TaxAmount;
        public double PayableAmount;

        public Item(string itemName, double unitPrice, double quantity, double discount, double vat, double net)
        {
            ItemName = itemName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            Discount = discount;            
            GrossPrice = Math.Round(unitPrice * quantity, 2, MidpointRounding.AwayFromZero);
            NetPrice = GrossPrice - Discount;
            TaxAmount = vat;
            PayableAmount = net;
            //if(vat == 0)
            //{
            //    ZeroTaxDiscount = Discount;
            //    Discount = 0;

            //    ZeroTaxNetPrice = NetPrice;
            //    NetPrice = 0;
            //}
        }
    }
}
