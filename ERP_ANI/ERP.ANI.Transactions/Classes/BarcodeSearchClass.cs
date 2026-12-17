using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
   public class BarcodeSearchClass
    {
        private int _Barcode;

        public int Barcode
        {
            get { return _Barcode; }
            set { _Barcode = value; }
        }
        private string _Code;

        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }
        private string _ProductName;

        public string ProductName
        {
            get { return _ProductName; }
            set { _ProductName = value; }
        }
        private string _BatchName;

        public string BatchName
        {
            get { return _BatchName; }
            set { _BatchName = value; }
        }
        private string _Unit;

        public string Unit
        {
            get { return _Unit; }
            set { _Unit = value; }
        }
        private string _MultiRate;

        public string MultiRate
        {
            get { return _MultiRate; }
            set { _MultiRate = value; }
        }
        private decimal? _PurchaseRate;

        public decimal? PurchaseRate
        {
            get { return _PurchaseRate; }
            set { _PurchaseRate = value; }
        }
        private decimal? _SalesRate;

        public decimal? SalesRate
        {
            get { return _SalesRate; }
            set { _SalesRate = value; }
        }
        private decimal _Stock;

        public decimal Stock
        {
            get { return _Stock; }
            set { _Stock = value; }
        }
       


    }
}
