using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class TransactionTypeController : ControllerBase
    {
        [Route("api/TransactionTypeSave")]
        public ActionResult PostSave([FromBody] TransactionTypeInput input)
        {
            try
            {
                string token = Request.Headers["token"];

                if (Common.ValidateToken(HttpContext.Session, token))
                {
                    ResultItem InsertedIds = new ResultItem() { IntegrationID = new List<int>() };
                    using (SqlHelper db = new SqlHelper())
                    {
                        db.BeginTrans();
                        try
                        {
                            string sql = "begin \nSET IDENTITY_INSERT [dbo].[TB_ADM_ExternalTransactionType] ON \n ";

                            sql += "insert into [TB_ADM_ExternalTransactionType] (id, Name) values (" + input.id + ", '" + input.Name + "') \n ";

                            sql += "SET IDENTITY_INSERT [dbo].[TB_ADM_ExternalTransactionType] OFF \nend\n";
                            db.ExecuteNonQuery(sql);

                            db.CommitTrans();

                            InsertedIds.IntegrationID.Add(input.id);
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
                else
                {
                    Result res = new Result()
                    {
                        Status = "UNAUTHORIZED",
                        Code = 400,
                        Data = new { Token = token }
                    };
                    return Unauthorized(res);
                }
            }
            catch (Exception ex)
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

        [Route("api/TransactionTypeDelete")]
        public ActionResult PostDelete([FromBody] TransactionTypeInput input)
        {
            try
            {
                string token = Request.Headers["token"];

                if (Common.ValidateToken(HttpContext.Session, token))
                {
                    ResultItem InsertedIds = new ResultItem() { IntegrationID = new List<int>() };
                    using (SqlHelper db = new SqlHelper())
                    {
                        db.BeginTrans();
                        try
                        {
                            string sql = "delete from [TB_ADM_ExternalTransactionType] where id = " + input.id;
                            db.ExecuteNonQuery(sql);

                            db.CommitTrans();

                            InsertedIds.IntegrationID.Add(input.id);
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
                else
                {
                    Result res = new Result()
                    {
                        Status = "UNAUTHORIZED",
                        Code = 400,
                        Data = new { Token = token }
                    };
                    return Unauthorized(res);
                }
            }
            catch (Exception ex)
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

    public class TransactionTypeInput
    {
        public int id { get; set; }
        public string Name { get; set; }
    }
}
