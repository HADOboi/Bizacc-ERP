using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;
using atACC.Common;

namespace atACC.CRM.ORM
{
    public class atContext3
    {
        public static atACCContextEntities3 CreateContext()
        {
            try
            {
                if (GlobalFunctions.CRMEntityConnectionString == "" || GlobalFunctions.CRMEntityConnectionString == null) { throw new Exception("Connection Not Initialized!"); }
                return new atACCContextEntities3(GlobalFunctions.CRMEntityConnectionString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
