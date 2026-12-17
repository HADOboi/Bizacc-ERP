using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.Masters.Classes
{
    public class ServiceSearchClass
    {
        int _id;
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        string _Code;
        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

        string _Name;
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        string _ServiceGroup;
        public string ServiceGroup
        {
            get { return _ServiceGroup; }
            set { _ServiceGroup = value; }
        }
        
    }
}
