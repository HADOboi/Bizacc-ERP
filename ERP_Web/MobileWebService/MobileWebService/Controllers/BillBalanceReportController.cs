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
    public class BillBalanceReportController : ApiController
    {
        public ResultBillBalanceReport Post([FromBody] SearchLedgerReport searchclass)
        {
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.SPName = "Sp_GetAllPendingBillsOfAccount";
            sqlHelper.SqlParameters = new List<System.Data.SqlClient.SqlParameter>();
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@FromDate", searchclass.FromDate.Value.ToString("yyyy-MM-dd")));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@ToDate", searchclass.ToDate.Value.ToString("yyyy-MM-dd")));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@FK_AccountID", searchclass.AccountID));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@IncludePDC", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@BranchID", "3"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@BranchUnder", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@VoucherOnly", "1"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@SalesmanID", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@AllorSalesorPurchase", "0"));
            
            ResultBillBalanceReport result = new ResultBillBalanceReport();
            result.Data = sqlHelper.ExecuteProcedure().Tables[0].DefaultView.ToTable(false,
                "VoucherNo", "VoucherDate", "Amount", "Balance","OverDue");
            result.TotalAmount = result.Data.Compute("Sum(Amount)", string.Empty).ToString().ToDecimal();
            result.TotalBalance = result.Data.Compute("Sum(Balance)", string.Empty).ToString().ToDecimal();
            return result;
        }
    }
    public class SearchBillBalanceReport
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int AccountID { get; set; }
    }
    public class ResultBillBalanceReport
    {
        public DataTable Data { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
