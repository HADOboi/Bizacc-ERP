using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataTransfer
{
    public enum ENTransactions
    {
        SalesInvoice=0,
        POS=1,
        SalesReturn=2,
        PurchaseInvoice=3,
        PurchaseReturn=4,
        StockTransfer=5,
        StockReceive=6,
        DeliveryNote=7,
        CashReceipt=8,
        CashPayment=9,
        BankReceipt=10,
        BankPayment=11

    }
    public  class Common
    {
        public static string sClientConnectionString;
        public static string sServerConnectionString;
    }
}
