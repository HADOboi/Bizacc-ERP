using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class AccountPostingController : ControllerBase
    {
        [Route("api/AccountPostingSave")]
        public ActionResult PostSave([FromBody] AccountPostingInputs inputs)
        {
            try
            {
                string token = Request.Headers["token"];

                if (Common.ValidateToken(HttpContext.Session, token))
                {
                    ResultItem InsertedIds = new ResultItem() { IntegrationID = new List<int>() };
                    using (SqlHelper db = new SqlHelper())
                    {
                        foreach (var item in inputs.Data)
                        {
                            AccountPostingInput input = item.Data;
                            int iIntegrationID = item.IntegrationID;
                            int iCompanyCurrencyID = Convert.ToInt32(db.ExecuteScalar("select FK_Currency from TB_ADM_Company"));
                            db.BeginTrans();
                            try
                            {
                                #region AccountLedger
                                List<SqlParameter> sqlParameters = new List<SqlParameter>
                            {
                                new SqlParameter("ExternalID", input.decLedgerPostingID),
                                new SqlParameter("ContextID", 41),
                                new SqlParameter("LoginUserID", 3),
                                new SqlParameter("LocationID", 3),
                                new SqlParameter("VoucherDate", input.dtDate),
                                new SqlParameter("ExternalLedgerID", input.decLedgerID),
                                new SqlParameter("ExternalTransTypeID", input.decVoucherTypeID),
                                new SqlParameter("TransactionNumber", input.strVoucherNumber),
                                new SqlParameter("Narration", "Journal Entry"),
                                new SqlParameter("FK_CurrencyHDRID", iCompanyCurrencyID),
                                new SqlParameter("ExRate", 1),
                                new SqlParameter("Amount", input.decDebit > 0 ? input.decDebit : input.decCredit),
                                new SqlParameter("CrOrDr", input.decDebit > 0 ? "Dr" : "Cr"),
                                new SqlParameter("IsCancelled", input.boolIsCancelled)
                            };
                                db.ExecuteProcedure("spAPISaveAccountPosting", sqlParameters);
                                #endregion

                                db.CommitTrans();

                                InsertedIds.IntegrationID.Add(iIntegrationID);
                            }
                            catch (Exception)
                            {
                                db.RollbackTrans();
                            }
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
}
