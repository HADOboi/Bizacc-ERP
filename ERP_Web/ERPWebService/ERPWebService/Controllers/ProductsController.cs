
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
    public class ProductsController : ApiController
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
                        string sql = @"select P.id,
	                                    P.Description ArabicName,
	                                    P.Code,
	                                    P.Name EnglishName,
	                                    VRL.ProductImage [Image],
	                                    isnull(STK.Stock,0) Quantity,
	                                    PR.SalesRate Price,
	                                    PR.PurchaseRate Cost,
	                                    isnull(PU.Name,'Default') Unit,
	                                    isnull(PC.id,0) CategoryId,
	                                    isnull(PC.Name,'') CategoryName,
	                                    isnull(PB.id,0) BrandId,
	                                    isnull(PB.Name,'') BrandName,
	                                    'Product' Type,
	                                    isnull(SL.Value,0) TaxRate,
	                                    'Normal' TaxMethod
                                    from TB_ADM_Product P
                                    join TB_ADM_ProductVRL VRL on VRL.FK_ProductID = P.id
                                    left join TB_ADM_ProductGroup PG on PG.id = P.FK_ProductGroupID
                                    left join TB_ADM_ProductCategory PC on PC.id = P.FK_ProductCategoryID
                                    left join TB_ADM_MasterValue PB on PB.id = P.FK_ProductBrandID
                                    left join TB_ADM_ProductUnits PU on PU.FK_ProductID = P.id and PU.isBaseUnit = 1
                                    left join vwENProductStock STK on STK.FK_ProductID = P.id
                                    left join TB_ADM_ProductRates PR on PR.FK_ProductID = P.id
	                                    and PR.FK_BatchID is null
	                                    and PR.FK_RateID is null
	                                    and PR.FK_UnitID is null
	                                    and PR.isDefault = 1
                                    left join TB_ADM_ProductSlab PS on PS.FK_ProductID = P.id
	                                    and FK_MasterValueTransactionType = 20 -- Sales
	                                    and FK_MasterValueSlabTypeID = 13 -- VAT
                                    left join TB_ADM_Slab SL on SL.id = PS.FK_SlabID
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
