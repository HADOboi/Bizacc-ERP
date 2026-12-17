using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Http;
using System.Data;
using System.Dynamic;
using System.Text;

namespace MagentoECom.Controllers
{
    public class StockController : ApiController
    {
        public dynamic Get(StockRequest stockRequest)
        {
            try
            {
                StringBuilder productCodes = new StringBuilder();
                foreach (var item in stockRequest.SKU)
                {
                    productCodes.Append("'" + item + "',");
                }
                productCodes.Append("''");
                string sql = @"SELECT prd.Code ,[Stock]
                          FROM [vwENProductStockDepoWise] stk
                          join tb_adm_product prd on prd.id = stk.FK_ProductID
                          join TB_ADM_Branch br on br.id = stk.FK_DepoID
                          where br.Code = '" + stockRequest.Store + "' and prd.code in (" + productCodes.ToString() + ")";
                SqlHelper sqlHelper = new SqlHelper();
                DataTable dt = sqlHelper.FillData(sql);

                Dictionary<string, int> res = new Dictionary<string, int>();
                foreach (DataRow item in dt.Rows)
                {
                    res.Add(Convert.ToString(item["Code"]), Convert.ToInt32(item["Stock"]));
                }
                return res;
            }
            catch (Exception ex)
            {
                dynamic dynObject = new ExpandoObject();
                dynObject.Message = ex.Message;
                return dynObject;
            }

        }
        public dynamic Post(StockRequest stockRequest)
        {
            return Get(stockRequest);
        }
    }
}