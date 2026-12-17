using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class TableClass
    {
        public int id { get; set; }
        public string Name { get; set; }
        public int iNoofChairs { get; set; }
        public int iTop { get; set; }
        public int iLeft { get; set; }
        public int iWidth { get; set; }
        public int iHeight { get; set; }
        public int iOrderedChairs { get; set; }
        public int iBalance { get; set; }
        public bool blnBooked { get; set; }
        public bool BilledStatus { get; set; }
        public bool isHolded { get; set; }
    }
    public class InvoiceList
    {
        public string id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string PartyName { get; set; }
        public decimal BillAmount { get; set; }
        public string KOTType { get; set; }

        public string TableName { get; set; }
        public string MobileNumber { get; set; }
        public string TockenNumber { get; set; }
        public string Paid { get; set; }
        public string Waiter { get; set; }

    }
    public class BookingList
    {
        public string id { get; set; }
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string CustomerName { get; set; }
        public DateTime BookingDate { get; set; }
        public string TableName { get; set; }
        public string Status { get; set; }
    }
}
