using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
    public class BatchListClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private decimal _dcmPurchaseRate;

        public decimal PurchaseRate
        {
            get { return _dcmPurchaseRate; }
            set { _dcmPurchaseRate = value; }
        }
        private decimal _dcmSalesRate;

        public decimal SalesRate
        {
            get { return _dcmSalesRate; }
            set { _dcmSalesRate = value; }
        }
        private decimal _dcmStock;

        public decimal Stock
        {
            get { return _dcmStock; }
            set { _dcmStock = value; }
        }

        
    }
}
