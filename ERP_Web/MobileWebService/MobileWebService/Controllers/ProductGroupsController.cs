using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ERPWebAPI.Controllers
{
    public class ProductGroupsController : ApiController
    {
        public DataTable Post([FromBody] SearchProductClass searchclass)
        {
            SqlHelper sqlHelper = new SqlHelper();
            
            return sqlHelper.FillData(@"select Name from tb_adm_productgroup 
                        WHERE Name like  N'%" + searchclass.Search + @"%'
                        ORDER BY 
                         CASE WHEN Name like '%[0-9]%' 
                         THEN Replicate('0', 100 - Len(Name)) + Name
                         ELSE Name  END");

        }
    }
}
