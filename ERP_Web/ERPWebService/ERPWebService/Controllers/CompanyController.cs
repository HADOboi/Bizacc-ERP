using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
namespace ERPWebAPI.Controllers
{
    public class CompanyController : ApiController
    {
        public HttpResponseMessage Get()
        {
            try
            {
                SqlHelper sqlHelper = new SqlHelper();
                return Request.CreateResponse(sqlHelper.FillData(@"SELECT [CompanyName]
                                              ,[Address1]
                                              ,[Address2]
                                              ,[Address3]
                                              ,[City]
                                              ,[State]
                                              ,[FK_Country]
                                              ,MV1.Name as Country
                                              ,[PostalCode]
                                              ,[Telephone]
                                              ,[Mobile]
                                              ,[Fax]
                                              ,[Email]
                                              ,[WebSite]
	                                          ,C.Code as  CurrencyCode
                                              ,C.Name as  CurrencyName
	                                          ,C.Change as  CurrencyChange
	                                          ,C.Symbol as  CurrencySymbol
                                              ,[NoofDecimals]
                                              ,[Tax1Number]
                                              ,[Tax2Number]
                                              ,[Tax3Number]
                                              ,[GSTNumber]
                                              ,[VATNumber]
                                              ,[AccountNumber]
                                              ,[NoofDecimalinQty]
                                              ,[CompanyLogo]
                                              ,[ArabicCompanyName]
                                              ,[ArabicAddress1]
                                              ,[ArabicAddress2]
                                              ,[ArabicAddress3]
                                              ,[ArabicCity]
                                          FROM [TB_ADM_Company] 
                                          JOIN TB_ADM_MasterValue MV1 on MV1.id = [FK_Country]
                                          JOIN TB_ADM_CurrencyHDR C on C.id = [FK_Currency]"));
            }
            catch (Exception ex)
            {
                return Request.CreateResponse(ex);
            }
        }
    }
}
