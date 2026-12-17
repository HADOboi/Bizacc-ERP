using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.HTL.Transactions.Classes
{
    class EnquiryCallingSearchClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        string _VoucherNo;
        public string VoucherNo
        {
            get { return _VoucherNo; }
            set { _VoucherNo = value; }
        }

        string _VoucherDate;
        public string VoucherDate
        {
            get { return _VoucherDate; }
            set { _VoucherDate = value; }
        }

        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _ContactPerson;
        public string ContactPerson
        {
            get { return _ContactPerson; }
            set { _ContactPerson = value; }
        }

        string _City;
        public string City
        {
            get { return _City; }
            set { _City = value; }
        }

        string _Telephone;
        public string Telephone
        {
            get { return _Telephone; }
            set { _Telephone = value; }
        }

        string _Mobile;
        public string Mobile
        {
            get { return _Mobile; }
            set { _Mobile = value; }
        }

        string _RoomType;
        public string RoomType
        {
            get { return _RoomType; }
            set { _RoomType = value; }
        }

        int _FK_GuestID;
        public int FK_GuestID
        {
            get { return _FK_GuestID; }
            set { _FK_GuestID = value; }
        }

        string _NoofDays;
        public string NoofDays
        {
            get { return _NoofDays; }
            set { _NoofDays = value; }
        }

        string _NoofRooms;
        public string NoofRooms
        {
            get { return _NoofRooms; }
            set { _NoofRooms = value; }
        }
    }
}
