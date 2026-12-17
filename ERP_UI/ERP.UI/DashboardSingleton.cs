using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.UI
{
   public sealed class DashboardSingleton
    {
       private DashboardSingleton()
       {

       }
       private static frmDashboard instance = null;
       
      
       public static frmDashboard Instance
       {
           get
           {
               if (instance == null)
               {
                   instance = new frmDashboard();
               }
               return instance;
           }
           set
           {
               instance = value;
           }
       }
    }
}
