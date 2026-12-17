using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;

namespace atACCFramework.UserControls
{
   public  class EventArguments
    {

    }
  
   public class POSItemClickEventArgs : EventArgs
   {
       public POSDTL CurrentItemClass { get; set; }
       public atPOSItem CurrentItem { get; set; }
       public POSItemClickEventArgs()
       {

       }

   }
   public class POSRemoveItemEventArgs : EventArgs
   {
       public POSDTL Currentposdtl { get; set; }
       public atPOSItem CurrentItem { get; set; }
       public POSRemoveItemEventArgs()
       {

       }

   }
}
