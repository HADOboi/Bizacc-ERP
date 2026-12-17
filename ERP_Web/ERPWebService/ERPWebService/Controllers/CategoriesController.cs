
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
    public class CategoriesController : ApiController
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
                        string sql = @"select id,
	                                    Name EnglishName,
	                                    isnull(ArabicName, Name)  ArabicName,
	                                    isnull(Code,'') Code,
	                                    FK_Under ParentId
                                    from TB_ADM_ProductCategory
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
