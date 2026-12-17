using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.HTL.Reports.Classes
{
    public class SessionClass
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        private string _UserName;

        public string UserName
        {
            get { return _UserName; }
            set { _UserName = value; }
        }
        private DateTime? _dtDateFrom;

        public DateTime? DtDateFrom
        {
            get { return _dtDateFrom; }
            set { _dtDateFrom = value; }
        }
        private DateTime? _dtDateTo;

        public DateTime? DtDateTo
        {
            get { return _dtDateTo; }
            set { _dtDateTo = value; }
        }
        private string _sStatus;

        public string SStatus
        {
            get { return _sStatus; }
            set { _sStatus = value; }
        }
        private string _ClosedBy;

        public string ClosedBy
        {
            get { return _ClosedBy; }
            set { _ClosedBy = value; }
        }
        private int _UserID;

        public int UserID
        {
            get { return _UserID; }
            set { _UserID = value; }
        }
    }
}
