using System;
using System.Collections.Generic;
using System.Data.EntityClient;
using System.Data.SqlClient;
namespace EwayBill
{
    public class GlobalFunction
    {
        public static string GenerateEntityConnection(string ServerName, string DatabaseName, string ServerUserName, string ServerPassword)
        {
            //string providerName = "System.Data.SqlClient";
            SqlConnectionStringBuilder sqlBuilder =
                new SqlConnectionStringBuilder();

            sqlBuilder.DataSource = ServerName;
            sqlBuilder.InitialCatalog = DatabaseName;
            sqlBuilder.IntegratedSecurity = false;
            sqlBuilder.UserID = ServerUserName;
            sqlBuilder.Password = ServerPassword;
            //EntityConnectionStringBuilder entityBuilder =
            //    new EntityConnectionStringBuilder();
            //entityBuilder.Provider = providerName;
            //entityBuilder.ProviderConnectionString = sqlBuilder.ToString(); 
            return sqlBuilder.ToString();
        }

    }
}
