using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;


namespace atACC.ADM.Tools
{
  public class ApplyProductRate : ProductRates
  {
      public string ProductName { get; set; }
	  public string ProductCode { get; set; }
	  public decimal? NewPurchaseRate { get; set; }
	  public decimal? NewSalesRate { get; set; }
	  public decimal? NewMinimumSalesRate { get; set; }
	  public decimal? NewMRPRate { get; set; }
      public bool IsNotBaseUnit { get; set; }

    }
}
