using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ADM.Tools
{
  public class CurrencyClass
    {
        private string _Code;

        public string Code
        {
            get { return _Code; }
            set { _Code = value; }
        }
        private string _Name;

        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        private decimal? _FractionalUnits;

        public decimal? FractionalUnits
        {
            get { return _FractionalUnits; }
            set { _FractionalUnits = value; }
        }


    }
}
