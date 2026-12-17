using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CommonMessages
{
    public class ReportFunctions
    {
        public static decimal? GetMultiQty(decimal? dcQty)
        {
            decimal? dcFractPart = dcQty % 1;
            decimal? dcWholePart = dcQty - dcFractPart;
            return dcWholePart + dcFractPart * 16 / 100;
        }
    }
}
