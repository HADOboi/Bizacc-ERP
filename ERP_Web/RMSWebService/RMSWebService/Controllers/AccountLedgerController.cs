using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class AccountLedgerController : ControllerBase
    {
        [Route("api/AccountLedgerSave")]
        public ActionResult PostSave([FromBody] AccountLedgerInputs inputs)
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
                            AccountLedgerInput input = item.Data;
                            int iIntegrationID = item.IntegrationID;
                            string sCode = Common.GetSequenceNo((int)Common.ENTransactionType.AccountLedger, 0, 0, "");
                            int iCompanyCurrencyID = Convert.ToInt32(db.ExecuteScalar("select FK_Currency from TB_ADM_Company"));
                            db.BeginTrans();
                            try
                            {

                                #region AccountLedger
                                List<SqlParameter> sqlParameters = new List<SqlParameter>
                            {
                                new SqlParameter("ExternalID", input.decLedgerID),
                                new SqlParameter("ContextID", 41),
                                new SqlParameter("LoginUserID", 3),
                                new SqlParameter("LocationID", 3),
                                new SqlParameter("LedgerCode", sCode),
                                new SqlParameter("LedgerName", input.strLedgerName),
                                new SqlParameter("Status", input.boolIsCancelled ? 0 : 1),
                                new SqlParameter("AccountGroupExternalID", input.decAccountGroupID),
                                new SqlParameter("BuiltIn", input.boolIsDefault ? 1 : 0),
                                new SqlParameter("FK_CurrencyHDRID", iCompanyCurrencyID),
                                new SqlParameter("ExRate", 1),
                                new SqlParameter("DisplayPosition", DBNull.Value),
                                new SqlParameter("TaxAccount", DBNull.Value),
                                new SqlParameter("TaxableAccount", DBNull.Value),
                                new SqlParameter("TaxRate", DBNull.Value),
                                new SqlParameter("LedgerName2", ""),
                                new SqlParameter("OpeningBalance", input.decOpeningBalance),
                                new SqlParameter("CrOrDr", input.strCrOrDr)
                            };
                                db.ExecuteProcedure("spAPISaveAccountLedger", sqlParameters);
                                #endregion

                                db.CommitTrans();

                                InsertedIds.IntegrationID.Add(iIntegrationID);
                            }
                            catch (Exception ex)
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
