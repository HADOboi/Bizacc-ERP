using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;

namespace ERPWebAPI.Controllers
{
    public class SalesTypesController : ApiController
    {
        public DataTable Get()
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.FillData(@"select id, Name from TB_ADM_MasterValue where FK_MasterTypeID = 1035");

        }
    }
}
