using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RMS
{
    public class ProductSearchClass
    {
        string _Name;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        string _Code;

        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }
        int _id;
        string _Stock;

        public string Stock
        {
            get { return _Stock; }
            set { _Stock = value; }
        }
        string _PurchaseRate;

        public string PurchaseRate
        {
            get { return _PurchaseRate; }
            set { _PurchaseRate = value; }
        }
        string _SalesRate;

        public string SalesRate
        {
            get { return _SalesRate; }
            set { _SalesRate = value; }
        }
        string _Description;

        public string Description
        {
            get { return _Description; }
            set { _Description = value; }
        }
        string _PriceCode;

        public string PriceCode
        {
            get { return _PriceCode; }
            set { _PriceCode = value; }
        }

        public string InterBarcode
        {
            get;
            set;
        }
        public string UserField1 { get; set; }
        public string UserField2 { get; set; }
        public string UserField3 { get; set; }
        public string UserField4 { get; set; }
        public string UserField5 { get; set; }
        public string UserField6 { get; set; }
        public string UserField7 { get; set; }
        public string UserField8 { get; set; }
        public string UserField9 { get; set; }
        public string UserField10 { get; set; }
        public string WacCost { get; set; }

    }
}
