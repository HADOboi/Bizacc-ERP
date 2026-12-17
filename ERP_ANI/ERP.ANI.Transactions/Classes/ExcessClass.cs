using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Transactions
{
   public class ExcessClass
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
        private int? _FK_ExcessHDRID;
        public int? FK_ExcessHDRID
        {
            get { return _FK_ExcessHDRID; }
            set { _FK_ExcessHDRID = value; }
        }

        private int? _FK_ProductID;
        public int? FK_ProductID
        {
            get { return _FK_ProductID; }
            set { _FK_ProductID = value; }
        }
        
        private string _ItemNote;

        public string ItemNote
        {
            get { return _ItemNote; }
            set { _ItemNote = value; }
        }

        private int? _FK_BatchID;
        public int? FK_BatchID
        {
            get { return _FK_BatchID; }
            set { _FK_BatchID = value; }
        }

        private int? _FK_UnitID;
        public int? FK_UnitID
        {
            get { return _FK_UnitID; }
            set { _FK_UnitID = value; }
        }

        private int? _FK_RateID;
        public int? FK_RateID
        {
            get { return _FK_RateID; }
            set { _FK_RateID = value; }
        }

        private string _UserType1;
        public string UserType1
        {
            get { return _UserType1; }
            set { _UserType1 = value; }
        }

        private string _UserType2;
        public string UserType2
        {
            get { return _UserType2; }
            set { _UserType2 = value; }
        }

        private string _UserType3;
        public string UserType3
        {
            get { return _UserType3; }
            set { _UserType3 = value; }
        }

        private string _UserType4;
        public string UserType4
        {
            get { return _UserType4; }
            set { _UserType4 = value; }
        }

       private decimal? _Qty;
       public decimal? Qty
       {
           get { return _Qty; }
           set { _Qty = value; }
       
       }
       
        private decimal? _Rate;

        public decimal? Rate
        {
            get { return _Rate; }
            set { _Rate = value; }
        }
        private decimal? _Amount;

        public decimal? Amount
        {
            get { return _Amount; }
            set { _Amount = value; }
        }

        private string _Comments;
        public string Comments
        {
            get { return _Comments; }
            set { _Comments = value; }
        }


    }
}
