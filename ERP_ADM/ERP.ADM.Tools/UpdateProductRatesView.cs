using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using atACC.Common.SubForms;
using atACCORM;
using System.Data.SqlClient;
using System.Data.Objects;

namespace atACC.UI
{
    public partial class UpdateProductRatesView : FormBase
    {
        SqlHelper sqlh1 = new SqlHelper();
        public UpdateProductRatesView()
        {
            InitializeComponent();
            aniHelper = new ANIHelper();
            aniHelper2 = new ProductionORM.ANIHelper2();
            sqlHelper = new atACCORM.SqlHelper();
            pbSub = new ProgressBar();
            lblDate.Text = "";
            lblPercentage.Text = "";
            lblMsg.Text = "";
        }
        atACCContextEntities db ;
        atACC.ProductionORM.atACCContextEntities2 db2;
        ANIHelper aniHelper ;
        atACC.ProductionORM.ANIHelper2 aniHelper2;
        SqlHelper sqlHelper;
        DateTime dt;
        ProgressBar pbSub;
        private void UpdateProductrates()
        {
            if (atMessageBox.Show("Are you sure to update productrates", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.No) { return ; }

            DateTime dtTransStart = Convert.ToDateTime(sqlh1.ExecuteScalar("SELECT min([VoucherDate]) FROM [dbo].[vwInventoryTrans]")).Date;

            pbMain.Minimum = 0;
            pbMain.Maximum = (DateTime.Now.Date - dtTransStart).TotalDays.ToInt32() + 1;
            pbMain.Value = 0;

            DeleteBarcodeTrans();
            db = atContext.CreateContext();
            db2 = atACC.ProductionORM.atContext2.CreateContext();
            DateTime dtToDate =  DateTime.Now.Date;
            DateTime dtStart = DateTime.Now;
            for (dt = dtTransStart; dt <= dtToDate; dt = dt.AddDays(1))
            {
                pbMain.Value++;
                pbMain.Refresh();
                lblDate.Text = "Voucher Date :    " + dt.ToShortDateString();
                lblDate.Refresh();
                lblPercentage.Text = Math.Round((decimal)pbMain.Value * 100 / pbMain.Maximum, 0).ToString() + "%";
                lblMsg.Text = "Elapsed Time : " + (DateTime.Now - dtStart).TotalMinutes.ToString("0") + " Min";
                lblMsg.Text += Environment.NewLine + "Remaining Time : " + ((DateTime.Now - dtStart).TotalMinutes * (pbMain.Maximum - pbMain.Value) / pbMain.Value).ToString("0") + " Min";
                lblMsg.Refresh();
                Application.DoEvents();

                UpdateOpeningStockTrans(dt.Date);
                UpdateProductOpeningStockTrans(dt.Date);
                UpdateMaterialReceiptTrans(dt.Date);
                UpdatePurchaseTrans(dt.Date);
                UpdatePurchaseReturnTrans(dt.Date);
                UpdateBundlingTrans(dt.Date);
                UpdateProductionReceiptTrans(dt.Date);
                UpdateSalesTrans(dt.Date);
                UpdateSalesReturnTrans(dt.Date);
                UpdateExcessTrans(dt.Date);
                UpdateStockTransferTrans(dt.Date);
                UpdateStockReceiveTrans(dt.Date);
                UpdateDeliveryNoteTrans(dt.Date);
                UpdateShortageTrans(dt.Date);
                UpdateDamageTrans(dt.Date);
                UpdateMaterialIssueTrans(dt.Date);
                UpdateCounterSalesTrans(dt.Date);
                UpdatePOSTrans(dt.Date);
                UpdateWACrans(dt.Date);
            }

            lblStatus.Text = lblCount.Text = "";
            atMessageBox.Show("Updated Successfully");
        }
        private void UpdateInventory()
        {
            if (atMessageBox.Show("Are you sure to update inventory", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.No) { return; }

            DateTime dtTransStart = Convert.ToDateTime(sqlh1.ExecuteScalar("SELECT min([VoucherDate]) FROM [dbo].[vwInventoryTrans]")).Date;

            pbMain.Minimum = 0;
            pbMain.Maximum = (DateTime.Now.Date - dtTransStart).TotalDays.ToInt32() + 1;
            pbMain.Value = 0;

            DeleteInventoty();
            db = atContext.CreateContext();
            db2 = atACC.ProductionORM.atContext2.CreateContext();

            for (dt = dtTransStart; dt <= DateTime.Now.Date; dt = dt.AddDays(1))
            {
                pbMain.Value++;
                pbMain.Refresh();
                lblDate.Text = "Voucher Date :    " + dt.ToShortDateString();
                lblDate.Refresh();
                lblPercentage.Text = Math.Round((decimal)pbMain.Value * 100 / pbMain.Maximum, 0).ToString() + "%";
                Application.DoEvents();

                UpdateOpeningStockTrans(dt.Date, true); 
                UpdateProductOpeningStockTrans(dt.Date, true); 
                UpdateMaterialReceiptTrans(dt.Date, true); 
                UpdatePurchaseTrans(dt.Date, true); 
                UpdatePurchaseReturnTrans(dt.Date, true); 
                UpdateBundlingTrans(dt.Date, true);
                UpdateProductionReceiptTrans(dt.Date, true);
                UpdateSalesTrans(dt.Date, true); 
                UpdateSalesReturnTrans(dt.Date, true); 
                UpdateExcessTrans(dt.Date, true); 
                UpdateStockTransferTrans(dt.Date, true); 
                UpdateStockReceiveTrans(dt.Date, true); 
                UpdateDeliveryNoteTrans(dt.Date, true); 
                UpdateShortageTrans(dt.Date, true); 
                UpdateDamageTrans(dt.Date, true);
                UpdateMaterialIssueTrans(dt.Date, true);
                UpdateCounterSalesTrans(dt.Date, true); 
                UpdatePOSTrans(dt.Date, true);
                
            }

            lblStatus.Text = lblCount.Text = "";
            atMessageBox.Show("Updated Successfully");
        }
        private bool UpdateProductRatesView_atOkClick(object source, OKClickEventArgs e)
        {
            
            return true;
        }
        private void UpdateSubProgressBar()
        {
            pbSub.Value++;
            if (pbSub.Value % 10 == 0)
            {
                lblCount.Text = pbSub.Value + " / " + pbSub.Maximum;
                lblCount.Refresh();
            }
            //this.Refresh();
        }
        private void UpdateMainProgressBar(string sStatus)
        {

            lblStatus.Text = sStatus;
            lblStatus.Refresh();
            lblCount.Text = "";
            lblCount.Refresh();
            this.Refresh();
        }
        private void DeleteBarcodeTrans()
        {
            UpdateMainProgressBar("Deleting Productrates");

            pbSub.Maximum = 3;
            pbSub.Value = 0;

            using (SqlConnection conn = new SqlConnection(sqlHelper.getConnectionString()))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete from [TB_ADM_BarcodeTransaction]", conn);
                cmd.ExecuteNonQuery();
                cmd.CommandText = "DBCC CHECKIDENT ('TB_ADM_BarcodeTransaction', RESEED, 0)";
                cmd.ExecuteNonQuery();
                UpdateSubProgressBar();

                cmd.CommandText = "Delete from [TB_ADM_ProductRateSupplierMapping] ";
                cmd.ExecuteNonQuery();
                cmd.CommandText = "DBCC CHECKIDENT ('TB_ADM_ProductRateSupplierMapping', RESEED, 0)";
                cmd.ExecuteNonQuery();
                UpdateSubProgressBar();

                cmd.CommandText = "Delete from [TB_ADM_ProductRates] where isnull(isdefault,0)=0";
                cmd.ExecuteNonQuery();
                cmd.CommandText = "Select isnull(Max(id),0)+1 from [TB_ADM_ProductRates] ";
                string sMaxID =  cmd.ExecuteScalar().ToString2();
                if (sMaxID.ToInt32() > 0)
                {
                    cmd.CommandText = "DBCC CHECKIDENT ('TB_ADM_ProductRates', RESEED, " + sMaxID.ToInt32() + ")";
                    cmd.ExecuteNonQuery();
                }
                UpdateSubProgressBar();

                conn.Close();
            }
        }
        private void DeleteInventoty()
        {
            UpdateMainProgressBar("Deleting Inventory");

            pbSub.Maximum = 1;
            pbSub.Value = 0;

            using (SqlConnection conn = new SqlConnection(sqlHelper.getConnectionString()))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("Delete from [TB_ANI_Inventory]", conn);
                cmd.ExecuteNonQuery();
                cmd.CommandText = "DBCC CHECKIDENT ('TB_ANI_Inventory', RESEED, 0)";
                cmd.ExecuteNonQuery();
                UpdateSubProgressBar();
                conn.Close();
            }
        }
        private void UpdatePurchaseTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Purchase");

            List<PurchaseHDR> objPurchases = db.PurchaseHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate ).ToList();
            pbSub.Maximum = objPurchases.Count;
            pbSub.Value = 0;
            foreach (PurchaseHDR hdr in objPurchases)
            {
                int i = 1;
                foreach (PurchaseDTL dtl in db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == hdr.id).ToList())
                {
                    #region Filling Material Receipt Mapping DTL
                    MaterialReceiptPurchaseMapping MrMapp = db.MaterialReceiptPurchaseMappings
                        .Where(x => x.FK_PurchaseHDRID == hdr.id && x.FK_PurchaseDTLID == dtl.id).SingleOrDefault();
                    if (MrMapp != null)
                    {
                        dtl.MaterialReceiptHDRID = MrMapp.FK_MaterialReceiptHDRID;
                        dtl.MaterialReceiptDTLID = MrMapp.FK_MaterialReceiptDTLID;                        
                    }
                    #endregion
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.Purchase, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.Purchase);                                       
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateSalesTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Sales");

            List<SalesHDR> objSaless = db.SalesHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objSaless.Count;
            pbSub.Value = 0;
            List<int> Ids = objSaless.Select(x => x.id).ToList();
            List<SalesDTL> dtls = db.SalesDTLs.Where(x => x.FK_ProductID != null && Ids.Contains(x.FK_SalesHDRID.Value)).ToList();
            foreach (SalesHDR hdr in objSaless)
            {
                int i = 1;
                foreach (SalesDTL dtl in dtls.Where(x => x.FK_SalesHDRID == hdr.id).ToList())
                {
                    #region Filling DeliveryNote Mapping DTL
                    DeliveryNoteSalesMapping dnMapp = db.DeliveryNoteSalesMappings
                        .Where(x => x.FK_SalesHDRID == hdr.id && x.FK_SalesDTLID == dtl.id).SingleOrDefault();
                    if (dnMapp != null)
                    {
                        dtl.DeliveryNoteHDRID = dnMapp.FK_DeliveryNoteHDRID;
                        dtl.DeliveryNoteDTLID = dnMapp.FK_DeliveryNoteDTLID;                        
                    }
                    #endregion
                    //if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.Sales, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.Sales);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdatePurchaseReturnTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Purchase Return");

            List<PurchaseReturnHDR> objPurchaseReturns = db.PurchaseReturnHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objPurchaseReturns.Count;
            pbSub.Value = 0;
            foreach (PurchaseReturnHDR hdr in objPurchaseReturns)
            {
                int i = 1;
                foreach (PurchaseReturnDTL dtl in db.PurchaseReturnDTLs.Where(x => x.FK_PurchaseReturnHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.PurchaseReturn, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.PurchaseReturn);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateSalesReturnTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Sales Return");

            List<SalesReturnHDR> objSalesReturns = db.SalesReturnHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objSalesReturns.Count;
            pbSub.Value = 0;
            foreach (SalesReturnHDR hdr in objSalesReturns)
            {
                int i = 1;
                foreach (SalesReturnDTL dtl in db.SalesReturnDTLs.Where(x => x.FK_SalesReturnHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.SalesReturn, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.SalesReturn);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateOpeningStockTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Opening Stock");

            List<OpeningStockHDR> objOpeningStocks = db.OpeningStockHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objOpeningStocks.Count;
            pbSub.Value = 0;
            foreach (OpeningStockHDR hdr in objOpeningStocks)
            {
                int i = 1;
                foreach (OpeningStockDTL dtl in db.OpeningStockDTLs.Where(x => x.FK_OpeningStockHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if(isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.OpeningStock, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.OpeningStock);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateMaterialReceiptTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Material Receipt");

            List<MaterialReceiptHDR> objMaterialReceipts = db.MaterialReceiptHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objMaterialReceipts.Count;
            pbSub.Value = 0;
            foreach (MaterialReceiptHDR hdr in objMaterialReceipts)
            {
                int i = 1;
                foreach (MaterialReceiptDTL dtl in db.MaterialReceiptDTLs.Where(x => x.FK_MaterialReceiptHdrID == hdr.id).ToList())
                {
                    #region Filling Purchase Material Receipt Mapping DTL
                    PurchaseMaterialReceiptMapping piMaterialReceiptMapp = db.PurchaseMaterialReceiptMappings
                        .Where(x => x.FK_MaterialReceiptHDRID == hdr.id && x.FK_MaterialReceiptDTLID == dtl.id).SingleOrDefault();
                    if (piMaterialReceiptMapp != null)
                    {
                        dtl.PurchaseHDRID = piMaterialReceiptMapp.FK_PurchaseHDRID;
                        dtl.PurchaseDTLID = piMaterialReceiptMapp.FK_PurchaseDTLID;                        
                    }
                    #endregion
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.MaterialReceipt, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.MaterialReceipt);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();                
            }
        }
        private void UpdateBundlingTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Bundling");

            List<BundlingHDR> objBundlings = db.BundlingHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objBundlings.Count;
            pbSub.Value = 0;
            foreach (BundlingHDR hdr in objBundlings)
            {
                int i = 1;
                ENMVMTTransactionType transTypeHdr, transTypeDtl;
                transTypeHdr = hdr.UnBundling.toBool() ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
                transTypeDtl = hdr.UnBundling.toBool() ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;

                foreach (BundlingDTL dtl in db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, transTypeDtl, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, transTypeDtl);
                    i++;
                }
                if (isInv)
                    SaveInventorySP(ref db, transTypeHdr, hdr, hdr);
                else
                    aniHelper.CreateNewBarcode(i, ref db, hdr, hdr, transTypeHdr);
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateProductOpeningStockTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Product Opening Stock");

            List<ProductOpeningStock> objProductOpeningStocks = db.ProductOpeningStocks.Where(x => EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objProductOpeningStocks.Count;
            pbSub.Value = 0;
            foreach (ProductOpeningStock hdr in objProductOpeningStocks)
            {
                if (isInv)
                    SaveInventorySP(ref db, ENMVMTTransactionType.ProductOpeningStock, hdr, hdr);
                else
                    aniHelper.CreateNewBarcode(1, ref db, hdr, hdr, ENMVMTTransactionType.ProductOpeningStock);
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateProductionReceiptTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Production Receipt");

            List<atACC.ProductionORM.ProductionReceiptHDR> objProductionReceipts = db2.ProductionReceiptHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objProductionReceipts.Count;
            pbSub.Value = 0;
            foreach (atACC.ProductionORM.ProductionReceiptHDR hdr in objProductionReceipts)
            {
                int i = 1;
                foreach (atACC.ProductionORM.ProductionReceiptProductDTL dtl in db2.ProductionReceiptProductDTLs.Where(x => x.FK_ProductionReceiptHDRID == hdr.id).ToList())
                {
                    hdr.FK_DepoBranchID = dtl.FK_DepoBranchID;
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db2, ENMVMTTransactionType.ProductionReceiptProduct, hdr, dtl);
                        else
                            aniHelper2.CreateNewBarcode(i, ref db2, hdr, dtl, ENMVMTTransactionType.ProductionReceiptProduct,false, false);
                    i++;
                }

                i = 1;
                foreach (atACC.ProductionORM.ProductionReceiptComponentDTL dtl in db2.ProductionReceiptComponentDTLs.Where(x => x.FK_ProductionReceiptHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_MVType == (int)ENMVBOMComponentType.Product)
                    {
                        hdr.FK_DepoBranchID = dtl.FK_DepoBranchID;
                        dtl.FreeQty = dtl.AddnlQty;
                    }
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db2, ENMVMTTransactionType.ProductionReceiptComponent, hdr, dtl);
                        else
                            aniHelper2.CreateNewBarcode(i, ref db2, hdr, dtl, ENMVMTTransactionType.ProductionReceiptComponent, false, false);
                    i++;
                }

                UpdateSubProgressBar();
            }

            
        }
        private void UpdateExcessTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Excess");

            List<ExcessHDR> objExcesss = db.ExcessHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objExcesss.Count;
            pbSub.Value = 0;
            foreach (ExcessHDR hdr in objExcesss)
            {
                int i = 1;
                foreach (ExcessDTL dtl in db.ExcessDTLs.Where(x => x.FK_ExcessHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.Excess, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.Excess);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateStockReceiveTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Stock Receive");

            List<StockReceiveHDR> objStockReceives = db.StockReceiveHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objStockReceives.Count;
            pbSub.Value = 0;
            foreach (StockReceiveHDR hdr in objStockReceives)
            {
                int i = 1;
                hdr.FK_DepoBranchID = hdr.FK_ToDepoID;
                foreach (StockReceiveDTL dtl in db.StockReceiveDTLs.Where(x => x.FK_StockReceiveHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.StockReceive, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.StockReceive);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateDeliveryNoteTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Delivery Note");

            List<DeliveryNoteHDR> objDeliveryNotes = db.DeliveryNoteHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objDeliveryNotes.Count;
            pbSub.Value = 0;
            foreach (DeliveryNoteHDR hdr in objDeliveryNotes)
            {
                int i = 1;
                foreach (DeliveryNoteDTL dtl in db.DeliveryNoteDTLs.Where(x => x.FK_DeliveryNoteHDRID == hdr.id).ToList())
                {
                    #region Filling Sales Delivery Note Mapping DTL
                    SalesDeliveryNoteMapping siDeliveryNoteMapp = db.SalesDeliveryNoteMappings
                        .Where(x => x.FK_DeliveryNoteHDRID == hdr.id && x.FK_DeliveryNoteDTLID == dtl.id).SingleOrDefault();
                    if (siDeliveryNoteMapp != null)
                    {
                        dtl.SalesHDRID = siDeliveryNoteMapp.FK_SalesHDRID;
                        dtl.SalesDTLID = siDeliveryNoteMapp.FK_SalesDTLID;                        
                    }
                    #endregion
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.DeliveryNote, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.DeliveryNote);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateShortageTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Shortage");

            List<ShortageHDR> objShortages = db.ShortageHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objShortages.Count;
            pbSub.Value = 0;
            foreach (ShortageHDR hdr in objShortages)
            {
                int i = 1;
                foreach (ShortageDTL dtl in db.ShortageDTLs.Where(x => x.FK_ShortageHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.Shortage, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.Shortage);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateDamageTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Damage");

            List<DamageHDR> objDamages = db.DamageHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objDamages.Count;
            pbSub.Value = 0;
            foreach (DamageHDR hdr in objDamages)
            {
                int i = 1;
                foreach (DamageDTL dtl in db.DamageDTLs.Where(x => x.FK_DamageHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.Damage, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.Damage);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateMaterialIssueTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Material Issue");

            List<MaterialIssueHDR> objMaterialIssues = db.MaterialIssueHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objMaterialIssues.Count;
            pbSub.Value = 0;
            foreach (MaterialIssueHDR hdr in objMaterialIssues)
            {
                int i = 1;
                foreach (MaterialIssueDTL dtl in db.MaterialIssueDTLs.Where(x => x.FK_MaterialIssueHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.MaterialIssue, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.MaterialIssue);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateCounterSalesTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Counter Sales");

            List<CounterSalesHDR> objCounterSaless = db.CounterSalesHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objCounterSaless.Count;
            pbSub.Value = 0;
            foreach (CounterSalesHDR hdr in objCounterSaless)
            {
                int i = 1;
                foreach (CounterSalesDTL dtl in db.CounterSalesDTLs.Where(x => x.FK_CounterSalesHdRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.CounterSales, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.CounterSales);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdatePOSTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating POS");

            List<POSHDR> objPOSs = db.POSHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objPOSs.Count;
            pbSub.Value = 0;
            List<int> Ids = objPOSs.Select(x => x.id).ToList();
            List<POSDTL> dtls = db.POSDTLs.Where(x => x.FK_ProductID != null && Ids.Contains(x.FK_POSHDRID.Value)).ToList();
            foreach (POSHDR hdr in objPOSs)
            {
                int i = 1;
                foreach (POSDTL dtl in dtls.Where(x => x.FK_POSHDRID == hdr.id).ToList())
                {
                    if (isInv)
                        SaveInventorySP(ref db, ENMVMTTransactionType.POS, hdr, dtl);
                    else
                        aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.POS);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateWACrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating WAC");

            List<WacHDR> objWACs = db.WacHDRs.Where(x =>  EntityFunctions.TruncateTime(x.WacDate) == dtDate).ToList();
            pbSub.Maximum = objWACs.Count;
            pbSub.Value = 0;
            foreach (WacHDR hdr in objWACs)
            {
                int i = 1;
                foreach (WacDTL dtl in db.WacDTLs.Where(x => x.FK_WacHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                    {
                        BarcodeTransaction barcodeTrans = null;
                        if ((dtl.FK_PurchaseHDRID ?? 0) > 0)
                        {
                            barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.Purchase, dtl.FK_PurchaseHDRID, dtl.FK_PurchaseDTLID).SingleOrDefault();

                        }
                        else
                        {
                            barcodeTrans = aniHelper.GetBarcodes(db, ENMVMTTransactionType.MaterialReceipt, dtl.FK_MaterialReceiptHDRID, dtl.FK_MaterialReceiptDTLID).SingleOrDefault();

                        }
                        if (barcodeTrans != null)
                        {
                            ProductRates purchaseProdRate = db.ProductRates.Where(x => x.id == barcodeTrans.FK_ProductRateID).SingleOrDefault();
                            if (purchaseProdRate != null)
                            {
                                purchaseProdRate.WACCost = dtl.WAC / aniHelper.GetUnitCF(db, purchaseProdRate.FK_ProductID, purchaseProdRate.FK_UnitID);
                                db.ObjectStateManager.ChangeObjectState(purchaseProdRate, System.Data.EntityState.Modified);
                            }

                        }
                    }
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }
        private void UpdateStockTransferTrans(DateTime dtDate, bool isInv = false)
        {
            UpdateMainProgressBar("Updating Stock Transfer");

            List<StockTransferHDR> objStockTransfers = db.StockTransferHDRs.Where(x => (x.Cancelled ?? false) == false && EntityFunctions.TruncateTime(x.VoucherDate) == dtDate).ToList();
            pbSub.Maximum = objStockTransfers.Count;
            pbSub.Value = 0;
            foreach (StockTransferHDR hdr in objStockTransfers)
            {
                int i = 1;
                hdr.FK_DepoBranchID = hdr.FK_FromDepoID;
                foreach (StockTransferDTL dtl in db.StockTransferDTLs.Where(x => x.FK_StockTransferHDRID == hdr.id).ToList())
                {
                    if (dtl.FK_ProductID != null)
                        if (isInv)
                            SaveInventorySP(ref db, ENMVMTTransactionType.StockTransfer, hdr, dtl);
                        else
                            aniHelper.CreateNewBarcode(i, ref db, hdr, dtl, ENMVMTTransactionType.StockTransfer);
                    i++;
                }
                //db.SaveChanges();
                //db = atContext.CreateContext();
                UpdateSubProgressBar();
            }
        }

        private void UpdateProductRatesView_Load(object sender, EventArgs e)
        {
            lblStatus.Text = lblCount.Text = "";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBarcode_Click(object sender, EventArgs e)
        {
            UpdateProductrates();
        }

        private void btnInvenory_Click(object sender, EventArgs e)
        {
            UpdateInventory();
        }

        public void SaveInventorySP(ref atACCContextEntities db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
            sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
            sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
            sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
            sqlParameters.Add(new SqlParameter("InvDate", invtHDR.VoucherDate.ToDateTime().Date));
            sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

            sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
            sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));

            sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

            sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
            sqlParameters.Add(new SqlParameter("SupplierID", GetSupplierAccID(transType, invtHDR, invtDTL).ToInt32()));
            sqlParameters.Add(new SqlParameter("Qty", invtDTL.Qty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("Free", invtDTL.FreeQty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("InOut", transType.ToInOrOut()));

            sqlh1.ExecuteProcedure("sp_SaveInventory", sqlParameters);

        }
        public void SaveInventorySP(ref atACC.ProductionORM.atACCContextEntities2 db, ENMVMTTransactionType transType, atACC.ProductionORM.IInventoryHDR invtHDR, atACC.ProductionORM.IInventoryDTL2 invtDTL)
        {

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
            sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
            sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));

            sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
            sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
            sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
            sqlParameters.Add(new SqlParameter("InvDate", invtHDR.VoucherDate.ToDateTime().Date));
            sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

            sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
            sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));

            sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

            sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
            sqlParameters.Add(new SqlParameter("SupplierID", "0"));
            sqlParameters.Add(new SqlParameter("Qty", invtDTL.Qty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("Free", invtDTL.FreeQty.ToDecimal()));
            sqlParameters.Add(new SqlParameter("InOut", transType.ToInOrOut()));

            sqlh1.ExecuteProcedure("sp_SaveInventory", sqlParameters);

        }
        private int? GetSupplierAccID(ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
        {
            if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.PurchaseReturn)
            {
                return invtHDR.FK_CashAccountID;
            }
            else { return null; }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            //UpdateDBView frm = new UpdateDBView();
            //frm.Show();
        }

        
    }
}
