using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDTUpdate
{
    public static class StringExtention
    {
        public static bool ToBool(this String obj)
        {
            try
            {
                if (obj == "1")
                {
                    return true;
                }
                else
                {
                    return Convert.ToBoolean(obj);
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        public static Int32 ToInt32(this String obj)
        {
            try
            {
                return Convert.ToInt32(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static Int16 ToInt16(this String obj)
        {
            try
            {
                return Convert.ToInt16(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static Decimal ToDecimal(this String obj)
        {
            try
            {
                return Convert.ToDecimal(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static Double ToDouble(this String obj)
        {
            try
            {
                return Convert.ToDouble(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        //
        // Summary:
        //     Returns a System.String that represents the current System.Object.
        //
        // Returns:
        //     A System.String that represents the current System.Object.
        public static string NonNullString(this object obj)
        {
            return obj == null ? "" : obj.ToString();
        }
        public static string ToString(this object obj)
        {
            try
            {
                return obj.ToString();
            }
            catch (Exception)
            {
                return "";
            }
        }
        public static long ToLong(this String obj)
        {
            try
            {
                return Convert.ToInt64(obj);
            }
            catch (Exception)
            {
                return 0;
            }
        }
        public static bool isNullorEmpty(this Object obj)
        {
            try
            {
                return obj == null ? true : obj.ToString() == "" ? true : false;
            }
            catch (Exception)
            {
                return false;
            }

        }
        public static DateTime toDateTime(this Object obj)
        {
            try
            {
                return Convert.ToDateTime(obj.ToString());
            }
            catch (Exception)
            {
                return DateTime.Now;
            }
        }
        public static bool IsNumeric(this Object Expression)
        {
            double retNum;

            bool isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
            return isNum;
        }
    }
}
