using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data;
using atACC.CommonExtensions;

namespace ERPWebAPI.Controllers
{
    public class DayTotalController : ApiController
    {
        public DataTable Post([FromBody] SearchDayTotalClass search)
        {
            SqlHelper sqlHelper = new SqlHelper();
            int iEmployeeID = sqlHelper.ExecuteScalar(@"select FK_EmployeeID from TB_ADM_LoginUser LU where LU.id = " + search.User_Id ).ToInt32();

            string sCashAmount = sqlHelper.ExecuteScalar(@"select isnull(Sum(DTL.HomeCurrencyAmount),0) 
                                from TB_ANI_VoucherHDR HDR 
                                join TB_ANI_VoucherDTL DTL on DTL.FK_VoucherHDRID = HDR.id 
                                join TB_ADM_Employee E on E.FK_CashAccountID = DTL.FK_AccountID 
                                join TB_ADM_LoginUser LU on LU.FK_EmployeeID = E.id AND LU.id = HDR.LoginUserID
                                where LU.id = " + search.User_Id + " and CONVERT(date, VoucherDate) = '" + search.Day_Date.Value.ToString("yyyy-MM-dd") + "' " );
            return sqlHelper.FillData(@"select 
	                    (select isnull(Sum(GrandTotal),0)  from TB_ANI_SalesHDR where CONVERT(date, VoucherDate) = '" + search.Day_Date.Value.ToString("yyyy-MM-dd") + "' and FK_SalesmanID = " + iEmployeeID + " and FK_DepoBranchID = " + search.Depot_Id + @") as SalesInvoiceAmount,
                        (select Count(id)  from TB_ANI_SalesOrderHDR where CONVERT(date, VoucherDate) = '" + search.Day_Date.Value.ToString("yyyy-MM-dd") + "' and FK_SalesmanID = " + iEmployeeID + " and FK_DepoBranchID = " + search.Depot_Id + @") as SalesOrderCount,
	                    (select Count(id)  from TB_ANI_SalesOrderHDR where CONVERT(date, VoucherDate) = '" + search.Day_Date.Value.ToString("yyyy-MM-dd") + "' and FK_SalesmanID = " + iEmployeeID + " and FK_DepoBranchID = " + search.Depot_Id + @" and id not in (select distinct FK_SalesOrderHDRID from TB_ANI_OrderSalesMapping)) as PendingSalesOrderCount,
	                    (select isnull(sum(Stock),0) from [vwENProductStockDepoWise] where FK_DepoID = " + search.Depot_Id + @") as Stock,
                        (select "+ sCashAmount + ") CashAmount");

        }

    }
    public class SearchDayTotalClass
    {
        public string Depot_Id { get; set; }
        public DateTime? Day_Date { get; set; }
        public string User_Id { get; set; }
    }
}
