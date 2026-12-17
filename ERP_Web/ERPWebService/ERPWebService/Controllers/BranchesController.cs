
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
    public class BranchesController: ApiController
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
	                                        Name ArabicName,
	                                        Name EnglishName,
	                                        '' ArabicAddress,
	                                        '' EnglishAddress,
	                                        '' ContactPhoneNo,
	                                        '' ContactEMailId,
	                                        '' OpeningHours
                                        from TB_ADM_Branch
                                        where FK_BranchType in (22)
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
