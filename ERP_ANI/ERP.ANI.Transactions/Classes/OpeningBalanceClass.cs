using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
namespace atACC.ANI.Transactions
{
    public class OpeningBalanceClass 
    {
        private int? _SlNo;
        
        public int? SlNo
        {
            get { return _SlNo; }
            set { _SlNo = value; }
        }
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private int? _FK_AccountID;

        public int? FK_AccountID
        {
            get { return _FK_AccountID; }
            set { _FK_AccountID = value; }
        }
        private decimal? _Debit;

        public decimal? Debit
        {
            get { return _Debit; }
            set { _Debit = value; }
        }
        private decimal? _Credit;

        public decimal? Credit
        {
            get { return _Credit; }
            set { _Credit = value; }
        }
        private string _Comments;

        public string Comments
        {
            get { return _Comments; }
            set { _Comments = value; }
        }
        private string _currency;

        public string Currency
        {
            get { return _currency; }
            set { _currency = value; }
        }
        private decimal? _ExRate;

        public decimal? ExRate
        {
            get { return _ExRate; }
            set { _ExRate = value; }
        }
        private int? _FK_CurrencyID;

        public int? FK_CurrencyID
        {
            get { return _FK_CurrencyID; }
            set { _FK_CurrencyID = value; }
        }
    }
    //public class OpeningBalanceEqualComparer : IEqualityComparer<OpeningBalanceDTL>
    //{
    //    public  bool Equals(OpeningBalanceDTL x,OpeningBalanceDTL y)
    //    {
    //        if (Object.ReferenceEquals(x, y)) return true;
    //        if (x.id == y.id) return true;
    //        return false;
    //    }
    //    public  int GetHashCode(OpeningBalanceDTL obdtl)
    //    {
    //        int hashid = obdtl.id.GetHashCode();
    //        return hashid;
    //    }
    //}
}
