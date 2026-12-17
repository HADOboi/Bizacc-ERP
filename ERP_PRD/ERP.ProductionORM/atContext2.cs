using System;
using System.Collections.Generic;
using System.Data.Objects;
using System.Linq;
using System.Text;
using atACC.Common;

namespace atACC.ProductionORM
{
    public class atContext2
    {

        /// <summary>
        /// Create a new EF6 dynamic data context using the specified provider connection string.
        /// </summary>
        /// <param name="providerConnectionString">Provider connection string to use. Usually a standart ADO.NET connection string.</param>
        /// <returns></returns>
        public static atACCContextEntities2 CreateContext()
        {
            try
            {
                if (GlobalFunctions.productionEntityConnectionString == "" || GlobalFunctions.productionEntityConnectionString == null) { throw new Exception("Connection Not Initialized!"); }
                return new atACCContextEntities2(GlobalFunctions.productionEntityConnectionString);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        
    }    
}
