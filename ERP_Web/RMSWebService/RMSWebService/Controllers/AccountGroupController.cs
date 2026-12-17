using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class AccountGroupController : ControllerBase
    {
        [Route("api/AccountGroupSave")]
        public ActionResult PostSave([FromBody] AccountGroupInputs inputs)
        {
            try
            {
                string token = Request.Headers["token"];

                if (Common.ValidateToken(HttpContext.Session, token))
                {
                    ResultItem InsertedIds = new ResultItem() {  IntegrationID = new List<int>()};
                    using (SqlHelper db = new SqlHelper())
                    {
                        foreach (var item in inputs.Data)
                        {
                            AccountGroupInput input = item.Data;
                            int iIntegrationID = item.IntegrationID;
                            string sCode = Common.GetSequenceNo((int)Common.ENTransactionType.AccountGroup, 0, 0, "");
                            db.BeginTrans();
                            try
                            {
                                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                                sqlParameters.Add(new SqlParameter("ExternalID", input.decAccountGroupID));
                                sqlParameters.Add(new SqlParameter("ContextID", 41));
                                sqlParameters.Add(new SqlParameter("LoginUserID", 3));
                                sqlParameters.Add(new SqlParameter("LocationID", 3));
                                sqlParameters.Add(new SqlParameter("Code", sCode));
                                sqlParameters.Add(new SqlParameter("GroupName", input.strAccountGroupName));
                                sqlParameters.Add(new SqlParameter("ExternalUnder", input.decGroupUnder));
                                sqlParameters.Add(new SqlParameter("Status", input.boolIsCancelled ? 0 : 1));
                                sqlParameters.Add(new SqlParameter("BuiltIn", input.boolIsDefault ? 1 : 0));
                                sqlParameters.Add(new SqlParameter("GroupName2", input.strNarration));
                                db.ExecuteProcedure("spAPISaveAccountGroup", sqlParameters);
                                db.CommitTrans();

                                InsertedIds.IntegrationID.Add(iIntegrationID);
                            }
                            catch (Exception)
                            {
                                db.RollbackTrans();
                            }
                        }
                        Result res = new Result()
                        {
                            Status = "SUCCESS",
                            Code = 104,
                            Data = InsertedIds
                        };
                        return Ok(res);
                    }
                }
                else
                {
                    Result res = new Result()
                    {
                        Status = "UNAUTHORIZED",
                        Code = 400,
                        Data = new { TokenSent = token ,
                        TokenInSession = HttpContext.Session.GetString("token")
                        }
                    };
                    return Unauthorized(res);
                }
            }
            catch(Exception ex)
            {
                Result res = new Result()
                {
                    Status = "ERROR",
                    Code = 400,
                    Data = ex
                };
                return BadRequest(res);
            }
        }

    }
}
