using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        [HttpPost]
        public ActionResult Post([FromForm]UserLogin user)
        {
            try
            {
                using (var db = new SqlHelper())
                {
                    DataTable dt = db.FillData("select username, '' as token from TB_ADM_LoginUser where username = '" + user.UserName + "' and password ='" + user.Password + "'");
                    if (dt.Rows.Count > 0)
                    {
                        dt.Rows[0]["token"] = CreateToken();
                        HttpContext.Session.SetString("token", dt.Rows[0]["token"].ToString());
                        db.ExecuteNonQuery("Insert into [TB_API_Token] ([IssueDate],[Token]) values (getdate(),'" + dt.Rows[0]["token"] + "')");
                        Result res = new Result()
                        {
                            Status = "SUCCESS",
                            Code = 404,
                            Data = new UserResult()
                            {
                                UserName = dt.Rows[0]["username"].ToString(),
                                Token = dt.Rows[0]["token"].ToString()
                            }
                        };
                        return Ok(res);
                    }
                    else
                    {
                        Result res = new Result()
                        {
                            Status = "NOTFOUND",
                            Code = 401,
                            Data = null
                        };
                        return NotFound(res);
                    }
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ex);
            }

        }

        private string CreateToken()
        {
            var allChar = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            var resultToken = new string(
               Enumerable.Repeat(allChar, 64)
               .Select(token => token[random.Next(token.Length)]).ToArray());

            return resultToken.ToString();
        }
    }

    public class UserLogin
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }
    public class UserResult
    {
        [Newtonsoft.Json.JsonProperty("username")]
        public string UserName { get; set; }
        public string Token { get; set; }
    }
}
