using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;

namespace ERPWebAPI.Controllers
{
    public class UnitsController : ApiController
    {
        public DataTable Get()
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.FillData(@"Select  distinct p.id as ProductID,
                                        p.Name as ProductName,  
                                        isnull(pu.id,0) as UnitID, 
                                        isnull(pu.Name,'Default') as UnitName,
                                        isnull(pu.CF,1) as UnitCF,
                                        pr.SalesRate

                                        from TB_ADM_Product p  
                                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id   
                                        left join TB_ADM_ProductRates pr on pr.FK_ProductID = p.id and pr.isDefault = 1 and pr.FK_RateID is null and pr.FK_BatchID is null  
                                         and ( (pu.id is null and pr.FK_UnitID is null) or (pu.id is not null and pr.FK_UnitID=pu.id))  
                                        where  pr.isDefault = 1 and pr.FK_RateID is null and pr.FK_BatchID is null ");
        }
        public DataTable Post([FromBody] SearchUnit search)
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.FillData(@"Select  distinct p.id as ProductID,
                                        p.Name as ProductName,  
                                        isnull(pu.id,0) as UnitID, 
                                        isnull(pu.Name,'Default') as UnitName,
                                        isnull(pu.CF,1) as UnitCF,
                                        pr.SalesRate

                                        from TB_ADM_Product p  
                                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id   
                                        left join TB_ADM_ProductRates pr on pr.FK_ProductID = p.id and pr.isDefault = 1 and pr.FK_RateID is null and pr.FK_BatchID is null  
                                         and ( (pu.id is null and pr.FK_UnitID is null) or (pu.id is not null and pr.FK_UnitID=pu.id))  
                                        where  pr.isDefault = 1 and pr.FK_RateID is null and pr.FK_BatchID is null "
                                        + (search.Product_Id > 0 ? "and p.id = " + search.Product_Id  : " "));
        }

    }
    public class SearchUnit
    {
        public int Product_Id { get; set; }
    }

}
