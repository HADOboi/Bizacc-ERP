using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ERPORM;
namespace ERPWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompanyController : ControllerBase
    {
        public ActionResult Post()
        {
            string token = Request.Headers["token"];
            if(Common.ValidateToken(HttpContext.Session, token))
            {
                using (var db = new SqlHelper())
                {
                    var dr = db.FillData("select * from TB_ADM_Company").Rows[0];
                    Result res = new Result()
                    {
                        Status = "SUCCESS",
                        Code = 404,
                        Data = new
                        {
                            id = dr["id"].ToString(),
                            CompanyName = dr["CompanyName"].ToString(),
                            Address1 = dr["Address1"].ToString(),
                            Address2 = dr["Address2"].ToString(),
                            Address3 = dr["Address3"].ToString(),
                            Email = dr["Email"].ToString(),
                            City = dr["City"].ToString(),
                            State = dr["State"].ToString(),
                            Country = db.ExecuteScalar("select Name from TB_ADM_MasterValue where id = " + dr["FK_Country"].ToString()),
                            NoofDecimals = dr["NoofDecimals"].ToString(),
                            NoofDecimalinQty = dr["NoofDecimalinQty"].ToString(),
                            VatNumber = dr["VatNumber"].ToString()
                        }
                    };
                    return Ok(res);
                }
            }
            else
            {
                //Result res = new Result()
                //{
                //    Status = "UNAUTHORIZED",
                //    Code = 400
                //};
                Result res = new Result()
                {
                    Status = "UNAUTHORIZED",
                    Code = 400,
                    Data = new
                    {
                        TokenSent = token,
                        TokenInSession = HttpContext.Session.GetString("token")
                    }
                };
                return Unauthorized(res);
                //return Unauthorized(res);
            }
        }
    }
    
}
