using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACCORM
{
   public class atInvalidConnectionException:Exception
    {
       public atInvalidConnectionException():base()
       {
           
       }
       public atInvalidConnectionException(string sMessage):base(sMessage)
       {

       }
    }
}
