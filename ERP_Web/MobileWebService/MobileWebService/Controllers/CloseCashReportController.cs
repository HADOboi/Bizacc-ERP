using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace ERPWebAPI.Controllers
{
    public class CloseCashReportController : ApiController
    {
        public HttpResponseMessage Post([FromBody] SearchCloseCashReportClass search)
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                sqlHelper.SPName = "SP_POSReport";
                sqlHelper.SqlParameters = new List<System.Data.SqlClient.SqlParameter>();
                sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@DateFrom", search.From_Date.Value.ToString("yyyy-MM-dd") + " 00:00:00"));
                sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@DateTo", search.To_Date.Value.ToString("yyyy-MM-dd") + " 23:59:59.997"));
                sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@SalesMan", search.Salesman_Id));
                sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@Branch", "3"));
                return Request.CreateResponse(HttpStatusCode.OK, sqlHelper.ExecuteProcedure().Tables[0]);
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
        }
    }
    public class SearchCloseCashReportClass
    {
        public DateTime? From_Date { get; set; }
        public DateTime? To_Date { get; set; }
        public int Salesman_Id { get; set; }
}
}