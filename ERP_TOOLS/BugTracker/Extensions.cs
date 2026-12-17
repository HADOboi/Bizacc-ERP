using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BugTracker
{
    public static class Extensions
    {
      public static Int32 ToInt32(this string obj)
      {
          try
          {
              return Convert.ToInt32(obj);
          }
          catch
          {
              return 0;
          }
      }
    }
}
