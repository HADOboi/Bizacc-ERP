using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ERPWebAPI.Controllers
{
    public class ProductsController : ApiController
    {
     
        public DataTable Post([FromBody] SearchProductClass searchclass)
        {
            SqlHelper sqlHelper = new SqlHelper();
            //sqlHelper.SPName = "Sp_SearchProduct";
            //sqlHelper.SqlParameters = new List<System.Data.SqlClient.SqlParameter>();
            //sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("SearchString", ""));
            //sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("DescriptionSearch", "0"));
            //sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("PriceCodeInItemSearch", "0"));
            //sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("DepoID", "0"));
            //sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("LocationID", "0"));
            //return sqlHelper.ExecuteProcedure().Tables[0];
            if(searchclass == null  || searchclass.DepotId == null)
            {
                DataTable dt = new DataTable("Result");
                dt.Columns.Add("Message");
                dt.Rows.Add("Search string or DepotId is not provided");
                return dt;
            }
            return sqlHelper.FillData(@"select " + (searchclass.NoofRec > 0 ? "Top " + searchclass.NoofRec : "") + @" 
                        p.id,p.code,p.name,isnull(pu.Name,'') as BaseUnit,IIF(vrl.IsNonStock=1,0,isnull(inv.Stock,0)) as Stock,
                        isnull(pr.PurchaseRate,0) as PurchaseRate,isnull(pr.SalesRate,0) as SalesRate,Description ,'' as PriceCode ,p.InterNationalBarcode as InterBarcode
                        ,isnull(pr.WacCost,0) as WacCost, isnull(vats.Value,0) as VATPerc,vrl.ProductImage
                        ,pg.Name as GroupName,isnull(pus.Name,'') as DefaultSalesUnit,isnull(pup.Name,'') as DefaultPurchaseUnit
                        from tb_adm_product p 
                        inner join tb_adm_productgroup pg on p.FK_ProductGroupID = pg.id
                        left join tb_adm_productVrl vrl on vrl.FK_ProductID=p.id
                        left join tb_adm_productRates pr on pr.FK_ProductID=p.id and pr.isDefault=1 and pr.FK_UnitID is null 
                        and pr.FK_RateID is null and pr.FK_BatchID is null  LEFT JOIN vwENProductStockDepoWise inv on inv.FK_ProductID=p.id  and inv.FK_DepoID = " + searchclass.DepotId + @"  
                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id and pu.isBaseUnit = 1
                        left join TB_ADM_ProductUnits pus on pus.FK_ProductID = p.id and pus.id = vrl.FK_DefaultSalesUnit
                        left join TB_ADM_ProductUnits pup on pup.FK_ProductID = p.id and pup.id = vrl.FK_DefaultPurchaseUnit
                        left join TB_ADM_ProductSlab pvats on pvats.FK_ProductID = p.id and pvats.FK_MasterValueTransactionType = 20 and pvats.FK_MasterValueSlabTypeID = 13
                        left join TB_ADM_Slab vats ON pvats.FK_SlabID=vats.id
                        WHERE p.Status=1 and ( (p.Name like  N'%" + searchclass.Search + @"%')
                        or (p.InterNationalBarcode like N'" + searchclass.Search + @"%')
                        or (p.Code like N'" + searchclass.Search + @"%'))
                        and (pg.Name = N'"+ searchclass.GroupName + @"' or N'"+ searchclass.GroupName + @"' = 'All' )
                        ORDER BY 
                         CASE WHEN p.Name like '%[0-9]%' 
                         THEN Replicate('0', 100 - Len(p.Name)) + p.Name
                         ELSE p.Name  END");

        }

    }
    public class SearchProductClass
    {
        public string Search { get; set; }
        public string DepotId { get; set; }

        public int NoofRec { get; set; }
        public string GroupName { get; set; }
    }
}
