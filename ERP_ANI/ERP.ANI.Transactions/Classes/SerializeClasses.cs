using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
using System.Reflection;
using LocalORM;
using System.Xml;
using System.Xml.Serialization;
namespace atACC.ANI.Transactions
{
    [XmlRootAttribute("Sales", Namespace = "atACC.ANI.Transactions",
   IsNullable = false)]
    public class SalesSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public SalesHDR entSalesHDR;
        public List<SalesAnalysisDTL> entSalesAnalysisDTLs;
        public List<SalesPayment> entSalesPayments;
        public List<SalesAdjustment> entSalesAdjustments;
        public List<SalesDTL> entSalesDTLs;
    }


    [XmlRootAttribute("Purchase", Namespace = "atACC.ANI.Transactions",
   IsNullable = false)]
    public class PurchaseSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public PurchaseHDR entPurchaseHDR;
        public List<PurchaseAnalysisDTL> entPurchaseAnalysisDTLs;
        public List<PurchasePayment> entPurchasePayments;
        public List<PurchaseAdjustment> entPurchaseAdjustments;
        public List<PurchaseDTL> entPurchaseDTLs;
    }
    [XmlRootAttribute("PurchaseReturn", Namespace = "atACC.ANI.Transactions",
  IsNullable = false)]
    public class PurchaseReturnSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public PurchaseReturnHDR entPurchaseReturnHDR;
        public List<PurchaseReturnAnalysisDTL> entPurchaseReturnAnalysisDTLs;
        public List<PurchaseReturnAdjustment> entPurchaseReturnAdjustments;
        public List<PurchaseReturnDTL> entPurchaseReturnDTLs;
    }
    [XmlRootAttribute("SalesOrder", Namespace = "atACC.ANI.Transactions",
  IsNullable = false)]
    public class SalesOrderSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public SalesOrderHDR entSalesOrderHDR;
        public List<SalesOrderAnalysisDTL> entSalesOrderAnalysisDTLs;
        public List<SalesOrderAdjustment> entSalesOrderAdjustments;
        public List<SalesOrderDTL> entSalesOrderDTLs;
    }
    [XmlRootAttribute("PurchaseOrder", Namespace = "atACC.ANI.Transactions",
IsNullable = false)]
    public class PurchaseOrderSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public PurchaseOrderHDR entPurchaseOrderHDR;
        public List<PurchaseOrderAnalysisDTL> entPurchaseOrderAnalysisDTLs;
        public List<PurchaseOrderAdjustment> entPurchaseOrderAdjustments;
        public List<PurchaseOrderDTL> entPurchaseOrderDTLs;
    }
    [XmlRootAttribute("SalesEstimation", Namespace = "atACC.ANI.Transactions",
IsNullable = false)]
    public class SalesEstimationSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public SalesEstimationHDR entSalesEstimationHDR;
        public List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTLs;
        public List<SalesEstimationAdjustment> entSalesEstimationAdjustments;
        public List<SalesEstimationDTL> entSalesEstimationDTLs;
    }
    [XmlRootAttribute("PurchaseEstimation", Namespace = "atACC.ANI.Transactions",
IsNullable = false)]
    public class PurchaseEstimationSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public PurchaseEstimationHDR entPurchaseEstimationHDR;
        public List<PurchaseEstimationAnalysisDTL> entPurchaseEstimationAnalysisDTLs;
        public List<PurchaseEstimationAdjustment> entPurchaseEstimationAdjustments;
        public List<PurchaseEstimationDTL> entPurchaseEstimationDTLs;
    }
    [XmlRootAttribute("StockTransfer", Namespace = "atACC.ANI.Transactions",
  IsNullable = false)]
    public class StockTransferSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public StockTransferHDR entStockTransferHDR;
        public List<StockTransferAnalysisDTL> entStockTransferAnalysisDTLs;
        public List<StockTransferDTL> entStockTransferDTLs;
    }
    [XmlRootAttribute("StockReceive", Namespace = "atACC.ANI.Transactions",
IsNullable = false)]
    public class StockReceiveSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public StockReceiveHDR entStockReceiveHDR;
        public List<StockReceiveAnalysisDTL> entStockReceiveAnalysisDTLs;
        public List<StockReceiveDTL> entStockReceiveDTLs;
    }
    [XmlRootAttribute("MaterialReceipt", Namespace = "atACC.ANI.Transactions",
  IsNullable = false)]
    public class MaterialReceiptSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public MaterialReceiptHDR entMaterialReceiptHDR;
        public List<MaterialReceiptAnalysisDTL> entMaterialReceiptAnalysisDTLs;
        public List<MaterialReceiptAdjustment> entMaterialReceiptAdjustments;
        public List<MaterialReceiptDTL> entMaterialReceiptDTLs;
    }

    [XmlRootAttribute("StockUpdation", Namespace = "atACC.ANI.Transactions",
IsNullable = false)]
    public class StockUpdationSerialize
    {
        public string VoucherNo { get; set; }
        public DateTime VoucherDate { get; set; }
        public string Party { get; set; }
        public StockUpdationHDR entStockUpdationHDR;
        public List<StockUpdationClass> entStockUpdations;
    }

}
