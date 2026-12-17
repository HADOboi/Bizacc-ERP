using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Masters
{
    public class BudgetClass
    {
        int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private int? slno;

        public int? Slno
        {
            get { return slno; }
            set { slno = value; }
        }
 
        string _TypeofAccount;


        public string TypeofAccount
        {
            get { return _TypeofAccount; }
            set { _TypeofAccount = value; }
        }
        int _AccountGroupSource;

        public int AccountGroupSource
        {
            get { return _AccountGroupSource; }
            set { _AccountGroupSource = value; }
        }

        
        int? _AccountID;

        public int? AccountID
        {
            get { return _AccountID; }
            set { _AccountID = value; }
        }
        int? _AccountGroupID;

        public int? AccountGroupID
        {
            get { return _AccountGroupID; }
            set { _AccountGroupID = value; }
        }
        string _AccountorGroupName;

        public string AccountorGroupName
        {
            get { return _AccountorGroupName; }
            set { _AccountorGroupName = value; }
        }
        decimal _dcmAmount;

        public decimal DcmAmount
        {
            get { return _dcmAmount; }
            set { _dcmAmount = value; }
        }
        bool? _fixedStatus;

        public bool? FixedStatus
        {
            get { return _fixedStatus; }
            set { _fixedStatus = value; }
        }


    }
}
