
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;
using ERPWebAPI.Classes;
using System.Web.Mvc;

namespace ERPWebAPI.Controllers
{
    public class UnitsController : ApiController
    {
        public HttpResponseMessage Get()
        {
            string token = "";// Request.Headers["token"];
            if (true)
            {
                try
                {
                    using (var db = new SqlHelper())
                    {
                        string sql = @"select PU.id,
	                                        PU.FK_ProductID,
	                                        PU.Name EnglishName,
	                                        PU.Name ArabicName,
	                                        BU.id BaseUnitId,
	                                        PU.CF
                                        from TB_ADM_ProductUnits PU
                                        join TB_ADM_ProductUnits BU on BU.FK_ProductID = PU.FK_ProductID 
                                        and BU.isBaseUnit = 1
                                        ";
                        var dt = db.FillData(sql);
                        Result res = new Result()
                        {
                            Status = "SUCCESS",
                            Data = dt
                        };
                        return Request.CreateResponse(HttpStatusCode.OK, res);
                    }
                }
                catch (Exception ex)
                {
                    Result res = new Result()
                    {
                        Status = "ERROR",
                        Data = ex
                    };
                    return Request.CreateResponse(HttpStatusCode.BadRequest, res);
                }

            }
            else
            {
                Result res = new Result()
                {
                    Status = "UNAUTHORIZED",
                    Data = new
                    {
                        TokenSent = token,
                    }
                };
                return Request.CreateResponse(HttpStatusCode.Unauthorized, res);
            }
        }
    }


}
