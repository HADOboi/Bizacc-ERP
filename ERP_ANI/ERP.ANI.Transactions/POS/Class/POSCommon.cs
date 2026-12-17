using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using atACC.Common;
using atACCORM;
using System.Data.SqlClient;
using System.Data;
using atACC.CommonExtensions;
using CrystalDecisions.Shared;

namespace atACC.ANI.Transactions
{
   public class POSCommon
    {
       public static Color getColor(int id)
       {
           Color currentColor = Color.Red;
           switch (id)
           {
               case 0:
                   currentColor = Color.FromArgb(244, 67, 54); // Red    
                   //currentColor = Color.FromArgb(242, 122, 36); // Orange
                   break;
               case 1:
                   currentColor = Color.FromArgb(89, 178, 16); // Green
                   break;
               case 2:
                   currentColor = Color.FromArgb(33, 150, 243); // Blue
                   // currentColor = Color.FromArgb(253, 216, 53); // Yellow
                   break;

           }
           return currentColor;
       }
        public static List<BatchClass> GetBatchClass(int productID, int iDepoID)
        {
            DataTable dtProductBatch = new DataTable();
            SqlHelper sqlHelper = new SqlHelper();
            string NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals.ToString();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("ProductID", productID));
            sqlHelper.SqlParameters.Add(new SqlParameter("DepoID", iDepoID));
            sqlHelper.SqlParameters.Add(new SqlParameter("DefaultName", GlobalFunctions.strDefaultCaption));
            sqlHelper.SPName = "spBatchWiseStock";
            dtProductBatch = sqlHelper.ExecuteProcedure().Tables[0];
            List<BatchClass> _entProductBatch = new List<BatchClass>();
            _entProductBatch = dtProductBatch.AsEnumerable().Select(x => new BatchClass
            {
                id = x["id"].ToString().ToInt32(),
                BatchName = x["BatchName"].ToString(),
                ManufDate = (x["ManufDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(x["ManufDate"])),
                ExpiryDate = (x["ExpiryDate"] == DBNull.Value ? null : (DateTime?)Convert.ToDateTime(x["ExpiryDate"])),
                ManufDatePart = (x["ManufDate"] == DBNull.Value ? "" : Convert.ToDateTime(x["ManufDate"]).ToShortDateString()),
                ExpiryDatePart = (x["ExpiryDate"] == DBNull.Value ? "" : Convert.ToDateTime(x["ExpiryDate"]).ToShortDateString()),
                PurchaseRate = x["PurchaseRate"].ToString().ToDecimal().ToString(NumberFormat),
                SalesRate = x["SalesRate"].ToString().ToDecimal().ToString(NumberFormat),
                Stock = x["Stock"].ToString().ToDecimal().ToString("0.00"),
            }).ToList();
            return _entProductBatch;
        }
    }
}
