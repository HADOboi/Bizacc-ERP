using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.Common.Classes
{
  public class ProductSearchClass
    {
	    int _id;  
	    string _Name;
		string _Code;
		string _Description;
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
        

        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }

		public string Description
		{
			get { return _Description; }
			set { _Description = value; }
		}
        public string InterBarcode
        {
            get;
            set;
        }
        public string WacCost
        {
            get;
            set;
        }


    }
}
