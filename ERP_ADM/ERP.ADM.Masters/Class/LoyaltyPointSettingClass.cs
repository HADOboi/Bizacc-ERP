using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ADM.Masters
{
    public class LoyaltyPointSettingClass
    {
        int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        int? _StartPoint;

        public int? StartPoint
        {
            get { return _StartPoint; }
            set { _StartPoint = value; }
        }
        int? _EndPoint;

        public int? EndPoint
        {
            get { return _EndPoint; }
            set { _EndPoint = value; }
        }
        decimal? _Value;

        public decimal? Value
        {
            get { return _Value; }
            set { _Value = value; }
        }
    }
}
