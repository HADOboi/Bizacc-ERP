using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCFramework.Common;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
   public class CopyPaste
    {
        public static SalesHDR entSalesHDR { get; set; }
        public static List<SalesDTL> entSalesDTL { get; set; }
        public static List<SalesAdjustment> entSalesAdjustment { get; set; }
        public static List<SalesPayment> entSalesPayment { get; set; }
        public static List<SalesAnalysisDTL> entSalesAnalysisDTL { get; set; }

        public static SalesEstimationHDR entSalesEstimationHDR { get; set; }
        public static List<SalesEstimationDTL> entSalesEstimationDTL { get; set; }
        public static List<SalesEstimationAdjustment> entSalesEstimationAdjustment { get; set; }
        public static List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTL { get; set; }

        public static bool blnCopied { get; set; }

        public static void ClearData()
        {
            entSalesHDR = null;
            entSalesEstimationHDR = null;
        }
    }
}
