using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
namespace atACC.CommonExtensions
{
    public static class DateTimeExtensions
    {
            public static string ToMonthName(this DateTime dateTime)
            {
                CultureInfo ci = new CultureInfo("en-US");
                return ci.DateTimeFormat.GetMonthName(dateTime.Month);
            }

            public static string ToShortMonthName(this DateTime dateTime)
            {
                return CultureInfo.CurrentCulture.DateTimeFormat.GetAbbreviatedMonthName(dateTime.Month);
            }
        
    }
}
