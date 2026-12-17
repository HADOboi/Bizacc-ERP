using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.ANI.Reports
{
    public class ReportGeneralFunctions
    {
        public static void StockLedgerDrillDown(HyperlinkEventArgs e)
        {
            Uri link = new Uri(e.Hyperlink);
            
            e.Cancel = true;
            char[] sep = new char[] { '=' };
            var param = link.Query.Split(sep);
            string result = param[1];
            var param2 = result.Split('Z');
            string rowid = param2[0];
            int irowid = rowid.ToInt32();
            string transtype = param2[1];
            ANIHelper aniHelper = new ANIHelper();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                switch (transtype)
                {
                    case "Purchase":
                        PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (PurchaseHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                        }
                        break;
                    case "Purchase%20Return":
                        PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (PurchaseReturnHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
                        }
                        break;
                    case "Sales":
                        SalesHDR SalesHDR = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (SalesHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, SalesHDR.id);
                        }
                        break;
                    case "Sales%20Return":
                        SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (salesReturnHdr != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
                        }
                        break;
                    case "Floor%20Sales":
                        FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (FloorSalesHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
                        }
                        break;
                    case "Counter%20Sales":
                        CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (CounterSalesHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
                        }
                        break;
                    //case "POS":
                    //    POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                    //    if (POSHDR != null)
                    //    {
                    //        aniHelper.DrillDownTransaction(EnContextID.ANI_POS, POSHDR.id);
                    //    }
                    //    break;
                    case "Opening%20Stock":
                        OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (OpeningStockHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_OpeningStockView, OpeningStockHDR.id);
                        }
                        break;
                    case "Excess":
                        ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (ExcessHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_ExcessView, ExcessHDR.id);
                        }
                        break;
                    case "Shortage":
                        ShortageHDR ShortageHDR = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (ShortageHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_ShortageView, ShortageHDR.id);
                        }
                        break;
                    case "Damage":
                        DamageHDR DamageHDR = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (DamageHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_DamageView, DamageHDR.id);
                        }
                        break;
                    case "Material%20Receipt":
                        MaterialReceiptHDR MaterialReceiptHDR = db.MaterialReceiptHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (MaterialReceiptHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_MaterialReceipt, MaterialReceiptHDR.id);
                        }
                        break;
                    case "Delivery%20Note":
                        DeliveryNoteHDR DeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (DeliveryNoteHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_DeliveryNote, DeliveryNoteHDR.id);
                        }
                        break;
                    case "Stock%20Receipt":
                        StockReceiveHDR StockReceiveHDR = db.StockReceiveHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (StockReceiveHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_StockReceiveView, StockReceiveHDR.id);
                        }
                        break;
                    case "Stock%20Transfer":
                        StockTransferHDR StockTransferHDR = db.StockTransferHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (StockTransferHDR != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_StockTransferView, StockTransferHDR.id);
                        }
                        break;
                    case "Bundle%20Receipt":
                        BundlingHDR BundlingReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (BundlingReceipt != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, BundlingReceipt.id);
                        }
                        break;
                    case "Bundle%20Issue":
                        BundlingHDR BundlingIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (BundlingIssue != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, BundlingIssue.id);
                        }
                        break;
                    case "UnBundle%20Receipt":
                        BundlingHDR UnBundleReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (UnBundleReceipt != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, UnBundleReceipt.id);
                        }
                        break;
                    case "UnBundle%20Issue":
                        BundlingHDR UnBundleIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (UnBundleIssue != null)
                        {
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BundlingView, UnBundleIssue.id);
                        }
                        break;
                }
            }
        }
        public static void StockLedgerHistory(HyperlinkEventArgs e)
        {
            e.Cancel = true;
            Uri link = new Uri(e.Hyperlink);
            char[] sep = new char[] { '=' };
            var param = link.Query.Split(sep);
            string result = param[1];
            var param2 = result.Split('Z');
            string rowid = param2[0];
            int irowid = rowid.ToInt32();
            string History = param2[1];
            ANIHelper aniHelper = new ANIHelper();
            using (atACCContextEntities db = atContext.CreateContext())
            {
                switch (History)
                {
                    case "Purchase":
                        PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (PurchaseHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", PurchaseHDR.id);
                        }
                        break;
                    case "Purchase%20Return":
                        PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (PurchaseReturnHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_PurchaseReturnHDR_Log", PurchaseReturnHDR.id);
                        }
                        break;
                    case "Sales":
                        SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (salesHdr != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", salesHdr.id);
                        }
                        break;
                    case "Sales%20Return":
                        SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (salesReturnHdr != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_SalesReturnHDR_Log", salesReturnHdr.id);
                        }
                        break;
                    case "Floor%20Sales":
                        FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (FloorSalesHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_FloorSalesHDR_Log", FloorSalesHDR.id);
                        }
                        break;
                    case "Counter%20Sales":
                        CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (CounterSalesHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_CounterSalesHDR_Log", CounterSalesHDR.id);
                        }
                        break;
                    case "POS":
                        POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (POSHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_POSHDR_Log", POSHDR.id);
                        }
                        break;
                    case "Opening%20Stock":
                        OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (OpeningStockHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_OpeningStockHDR_Log", OpeningStockHDR.id);
                        }
                        break;
                    case "Excess":
                        ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (ExcessHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_ExcessHDR_Log", ExcessHDR.id);
                        }
                        break;
                    case "Shortage":
                        ShortageHDR ShortageHDR = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (ShortageHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_ShortageHDR_Log", ShortageHDR.id);
                        }
                        break;
                    case "Damage":
                        DamageHDR DamageHDR = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (DamageHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_DamageHDR_Log", DamageHDR.id);
                        }
                        break;
                    case "Material%20Receipt":
                        MaterialReceiptHDR MaterialReceiptHDR = db.MaterialReceiptHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (MaterialReceiptHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_MaterialReceiptHDR_Log", MaterialReceiptHDR.id);
                        }
                        break;
                    case "Delivery%20Note":
                        DeliveryNoteHDR DeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (DeliveryNoteHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_DeliveryNoteHDR_Log", DeliveryNoteHDR.id);
                        }
                        break;
                    case "Stock%20Receipt":
                        StockReceiveHDR StockReceiveHDR = db.StockReceiveHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (StockReceiveHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_StockReceiveHDR_Log", StockReceiveHDR.id);
                        }
                        break;
                    case "Stock%20Transfer":
                        StockTransferHDR StockTransferHDR = db.StockTransferHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (StockTransferHDR != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_StockTransferHDR_Log", StockTransferHDR.id);
                        }
                        break;
                    case "Bundle%20Receipt":
                        BundlingHDR BundlingReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (BundlingReceipt != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", BundlingReceipt.id);
                        }
                        break;
                    case "Bundle%20Issue":
                        BundlingHDR BundlingIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (BundlingIssue != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", BundlingIssue.id);
                        }
                        break;
                    case "UnBundle%20Receipt":
                        BundlingHDR UnBundleReceipt = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (UnBundleReceipt != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", UnBundleReceipt.id);
                        }
                        break;
                    case "UnBundle%20Issue":
                        BundlingHDR UnBundleIssue = db.BundlingHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        if (UnBundleIssue != null)
                        {
                            aniHelper.ShowHistory("TB_ANI_BundlingHDR_Log", UnBundleIssue.id);
                        }
                        break;
                }
            }
        }
    }
}
