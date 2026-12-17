using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCFramework.UserControls.Controls
{
    public static class StringExtentionControl
    {
      public static bool toBool(this Boolean? obj)
      { 
          try
          {
              return Convert.ToBoolean(obj);
          }
          catch (Exception)
          {
              return false;
          }
      }
      public static bool ToBool(this String obj)
      {
          try
          {
              return Convert.ToBoolean(obj);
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
          catch(Exception)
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
      public static DateTime toDateTime(this String Obj)
      {
          try
          {
              return Convert.ToDateTime(Obj);
          }
          catch (Exception ex)
          {
              throw ex;
          }
      }


    }
    
}
