using atACC.CommonExtensions;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ERPWebAPI.Controllers
{
    public class LoginController : ApiController
    {
        
        public async System.Threading.Tasks.Task<HttpResponseMessage> PostAsync([FromBody] UserLogin user)
        {
            try
            {
                //WebAccess webAccess = new WebAccess();
                //string baseURL = "http://185.188.127.100/ERPWeb";
                ////string baseURL = "http://localhost/ERPWebAPI";
                //string source = await webAccess.GetTokenAsync(user.name, user.pass, baseURL);
                //dynamic data = JObject.Parse(source);
                //string token = data.access_token;
                //if (token == null)
                //{
                //    return Request.CreateResponse(HttpStatusCode.NotFound, "Invalid User");
                //}
                //else
                //{
                    SqlHelper sqlHelper = new SqlHelper();
                    DataTable dtResult = sqlHelper.FillData(@"select LU.id,E.Name UserName, '' as Token, FK_EmployeeID as EmployeeID, 
                                                        FK_Account as AccountID,
                                                        RateEdit, DateEdit, Receipt, SalesReport, StockVisiblity,
                                                        HidePurchaseRate, SalesManWiseCustomers, ArabicPrint, ImageSelection, 
                                                        SalesRateLessThanPurchaseRate, blockNegativeStock,
                                                        BlockSalesRateLessThanMinimumSalesRate,
                                                        HideCashReceived, HideCardReceived, HideRoundoff, HideTotalStock,
                                                        isnull(FK_CashAccountID,0) as CashAccountID, isnull(AL1.LedgerName,'') as CashAccountName,
                                                        isnull(FK_BankAccountID,0) as BankAccountID, isnull(AL2.LedgerName,'') as BankAccountName,
                                                        MV1.Name as MobilePrevilage, isnull(FK_DepotID,0) as DepotID, isnull(B.Name,'') as DepotName,
                                                        isnull(rvar.Value,-1) RoundOff
                                                        from TB_ADM_LoginUser LU 
                                                        join TB_ADM_Employee E on LU.FK_EmployeeID = E.id
                                                        join TB_ADM_MasterValue MV1 on E.FK_MobilePrevilage = MV1.id
                                                        left join TB_ANI_AccountLedger AL1 on E.FK_CashAccountID = AL1.id
                                                        left join TB_ANI_AccountLedger AL2 on E.FK_BankAccountID = AL2.id
                                                        left join TB_ADM_Branch B on E.FK_DepotID = B.id 
                                                        join TB_ANI_ANIVariables rvar on rvar.id = 1006
                                                        where username = '" + user.name
                                                            + "' and password = '" + user.pass +"' and E.Status = 1 and mobileLogin = 1 ");
                if (dtResult.Rows.Count > 0)
                {
                    //dtResult.Rows[0]["Token"] = token;
                    return Request.CreateResponse(HttpStatusCode.OK, dtResult);
                }
                else
                {
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Provided username and password is incorrect");
                }
                //}
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(HttpStatusCode.BadRequest, ex);
            }
            
        }
        
       
        
    }
}
