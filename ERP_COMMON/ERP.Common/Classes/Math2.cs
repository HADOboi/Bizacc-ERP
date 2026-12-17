using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.Common
{
    public class Math2
    {
        public static decimal Round(decimal dcmVal,int idecimals)
        {
            return Math.Round(dcmVal, idecimals, MidpointRounding.AwayFromZero);
        }
        public static double Round(double dcmVal, int idecimals)
        {
            return Math.Round(dcmVal, idecimals, MidpointRounding.AwayFromZero);
        }
    }
}
