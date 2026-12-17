using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.Payroll.Classes
{
    public class EmployeeSearchClass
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

        string _MobileNumber;
        public string MobileNumber
        {
            get { return _MobileNumber; }
            set { _MobileNumber = value; }
        }

        string _EmployeeType;
        public string EmployeeType
        {
            get { return _EmployeeType; }
            set { _EmployeeType = value; }
        }

        string _UserRole;
        public string UserRole
        {
            get { return _UserRole; }
            set { _UserRole = value; }
        }

        string _Branch;
        public string Branch
        {
            get { return _Branch; }
            set { _Branch = value; }
        }
    }
}
