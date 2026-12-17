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
    public class LedgerReportController : ApiController
    {
        public ResultLedgerReport Post([FromBody] SearchLedgerReport searchclass)
        {
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.SPName = "SPLedgerReport";
            sqlHelper.SqlParameters = new List<System.Data.SqlClient.SqlParameter>();
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@TransactionFrom", searchclass.FromDate.Value.ToString("yyyy-MM-dd")));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@TransactionTo", searchclass.ToDate.Value.ToString("yyyy-MM-dd")));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@AccountID", searchclass.AccountID));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@ManualOB", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@ManualOBAmount", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@LedgerCurrency", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@StrOBCaption", "Opening Balance"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@PDC", "0"));
            sqlHelper.SqlParameters.Add(new System.Data.SqlClient.SqlParameter("@BranchID", "3"));
            ResultLedgerReport result = new ResultLedgerReport
            {
                Data = sqlHelper.ExecuteProcedure().Tables[0].DefaultView.ToTable(false,
                "VoucherNo", "VoucherDate", "Particulars", "Debit", "Credit", "Balance")
            };
            result.TotalDebit = result.Data.Compute("Sum(Debit)", string.Empty).ToString().ToDecimal();
            result.TotalCredit = result.Data.Compute("Sum(Credit)", string.Empty).ToString().ToDecimal();
            result.TotalBalance = result.TotalDebit - result.TotalCredit;
            return result;
        }
    }
    public class SearchLedgerReport
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int AccountID { get; set; }
    }
    public class ResultLedgerReport
    {
        public DataTable Data { get; set; }
        public decimal TotalDebit { get; set; }
        public decimal TotalCredit { get; set; }
        public decimal TotalBalance { get; set; }
    }
}
