using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BugTracker
{
   public  class BugClass
    {
        int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        string _TesterName;

        public string TesterName
        {
            get { return _TesterName; }
            set { _TesterName = value; }
        }
        string _DeveloperName;

        public string DeveloperName
        {
            get { return _DeveloperName; }
            set { _DeveloperName = value; }
        }
        string _BugDescription;

        public string BugDescription
        {
            get { return _BugDescription; }
            set { _BugDescription = value; }
        }
        DateTime? _bugdate;

        public DateTime? Bugdate
        {
            get { return _bugdate; }
            set { _bugdate = value; }
        }
        string _bugStatus;

        public string BugStatus
        {
            get { return _bugStatus; }
            set { _bugStatus = value; }
        }
        string _remarks;

        public string Remarks
        {
            get { return _remarks; }
            set { _remarks = value; }
        }
     

    }
}
