using atACCORM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACC.Common;
using System.Data;
using atACCFramework.Common;
using System.Drawing.Printing;

namespace DataTransfer
{
    internal class TransferSalesInvoice
    {
        VoucherHDR entVoucherHdr;
        VoucherHDR entVoucherHdrPayment;
        ENMVMTTransactionType transType;
        ANIHelper aniHelper;

        atACCContextEntities dbServer;
        atACCContextEntities dbClient;
        public void Transfer()
        {
            try
            {

                transType = ENMVMTTransactionType.Sales;
                aniHelper = new ANIHelper();

                //GlobalFunctions.ServerName = Properties.Settings.Default.ClientHost;
                //GlobalFunctions.DatabaseName = Properties.Settings.Default.ClientDatabase;
                //GlobalFunctions.sSqlAuthenticationConnectionString = Common.sClientConnectionString;
                DataTransferHelper.GenerateEntityConnection(Common.sClientConnectionString);
                dbClient = atContext.CreateContext();

                //GlobalFunctions.ServerName = Properties.Settings.Default.ServerHost;
                //GlobalFunctions.DatabaseName = Properties.Settings.Default.ServerDatabase;
                //GlobalFunctions.sSqlAuthenticationConnectionString = Common.sServerConnectionString;
                DataTransferHelper.GenerateEntityConnection(Common.sServerConnectionString);
                dbServer = atContext.CreateContext();

                foreach (SalesHDR SalesHdrClient in dbClient.SalesHDRs.Where(x => x.RecordStatus == false).Take(5).ToList())
                {
                    if (SaveData(SalesHdrClient))
                    {
                        SalesHdrClient.RecordStatus = true;
                        dbClient.SaveChanges();
                    }
                }
            }
            catch
            {

            }
        }
        public void Verify()
        {

            transType = ENMVMTTransactionType.Sales;
            aniHelper = new ANIHelper();

            //GlobalFunctions.ServerName = Properties.Settings.Default.ClientHost;
            //GlobalFunctions.DatabaseName = Properties.Settings.Default.ClientDatabase;
            //GlobalFunctions.sSqlAuthenticationConnectionString = Common.sClientConnectionString;
            DataTransferHelper.GenerateEntityConnection(Common.sClientConnectionString);
            dbClient = atContext.CreateContext();

            //GlobalFunctions.ServerName = Properties.Settings.Default.ServerHost;
            //GlobalFunctions.DatabaseName = Properties.Settings.Default.ServerDatabase;
            //GlobalFunctions.sSqlAuthenticationConnectionString = Common.sServerConnectionString;
            DataTransferHelper.GenerateEntityConnection(Common.sServerConnectionString);
            dbServer = atContext.CreateContext();

            List<string> sClientVouchers = dbClient.SalesHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sServerVouchers = dbServer.SalesHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sMissing = sClientVouchers.Except(sServerVouchers).ToList();
            foreach (string item in sMissing)
            {
                SalesHDR hdr = dbClient.SalesHDRs.Where(x => x.VoucherNo == item).FirstOrDefault();
                if (hdr != null)
                {
                    hdr.RecordStatus = false;
                }
            }
            dbClient.SaveChanges();
        }
        private void PostVoucher(SalesHDR salesHDRClient)
        {
            //VoucherHDR
            entVoucherHdr = new VoucherHDR();
            VoucherHDR entClientVoucherHdr = dbClient.VoucherHDRs.Where(x => x.id == salesHDRClient.FK_VoucherHdrID).SingleOrDefault();
            entClientVoucherHdr.CopyTo(entVoucherHdr);
            entVoucherHdr.FK_SessionID = DataTransferHelper.GetSessionID(entVoucherHdr.LoginUserID, entVoucherHdr.LocationID, dbServer);
            dbServer.VoucherHDRs.AddObject(entVoucherHdr);

            //VoucherDTL
            List<VoucherDTL> entClientVoucherDtls = dbClient.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entClientVoucherHdr.id).ToList();
            //List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            foreach (VoucherDTL dtl in entClientVoucherDtls)
            {
                VoucherDTL newDtl = new VoucherDTL();
                dtl.CopyTo(newDtl);
                newDtl.FK_VoucherHDRID = entVoucherHdr.id;
                newDtl.FK_SessionID = entVoucherHdr.FK_SessionID;
                dbServer.VoucherDTLs.AddObject(newDtl);
            }

            //VoucherHDRPayment
            entVoucherHdrPayment = new VoucherHDR() { id = -1 };
            VoucherHDR entClientVoucherHdrPayment = dbClient.VoucherHDRs.Where(x => x.id == salesHDRClient.FK_PaymentVoucherHDRID).SingleOrDefault();
            if (entClientVoucherHdrPayment != null)
            {
                entClientVoucherHdrPayment.CopyTo(entVoucherHdrPayment);
                entVoucherHdrPayment.FK_SessionID = entVoucherHdr.FK_SessionID;
                dbServer.VoucherHDRs.AddObject(entVoucherHdrPayment);

                //VoucherDTLPayment
                List<VoucherDTL> entClientVoucherDtlsPayment = dbClient.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entClientVoucherHdrPayment.id).ToList();
                //List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
                entClientVoucherDtlsPayment.ForEach(x =>
                {
                    VoucherDTL newDtl = new VoucherDTL();
                    x.CopyTo(newDtl);
                    newDtl.FK_VoucherHDRID = entVoucherHdrPayment.id;
                    newDtl.FK_SessionID = entVoucherHdr.FK_SessionID;
                    dbServer.VoucherDTLs.AddObject(newDtl);
                });
            }
        }
        private void DeleteInvoice(SalesHDR entSalesHdrClient)
        {
            SalesHDR entSalesHdr = dbServer.SalesHDRs.Where(x => x.VoucherNo == entSalesHdrClient.VoucherNo && x.FinancialPeriodID == entSalesHdrClient.FinancialPeriodID).FirstOrDefault();
            if (entSalesHdr != null)
            {
                SalesReturnHDR returnHDR = (from ret in dbServer.SalesReturnHDRs
                                            join mapp in dbServer.SalesReturnMappings on ret.id equals mapp.FK_SalesReturnHDRID
                                            where mapp.FK_SalesInvoiceHDRID == entSalesHdr.id
                                            select ret).FirstOrDefault();
                if(returnHDR != null)
                {                    
                    throw new Exception("Sales Return (" + returnHDR.VoucherNo + ") reference found for Sales Invoice (" + entSalesHdr.VoucherNo + "), cannot be updated.");
                }
                SerialHelper.DeleteSerialNos(ref dbServer, transType, entSalesHdr.id);
                aniHelper.DeleteBarcodeTrans(ref dbServer, entSalesHdr.ContextID.ToInt32(), entSalesHdr.id, transType);
                foreach (EstimationSalesMapping item in dbServer.EstimationSalesMappings.Where(x=> x.FK_SalesInvoiceHDRID == entSalesHdr.id).ToList())
                {
                    dbServer.EstimationSalesMappings.DeleteObject(item);
                }
      
                List<SalesDTL> entSalesDtls = dbServer.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
                foreach (SalesDTL salesDTL in entSalesDtls)
                {
                    if (salesDTL.FK_ProductID != null)
                    {
                        dbServer.SalesDTLs.DeleteObject(salesDTL);
                        aniHelper.DeleteInventory(ref dbServer, transType, entSalesHdr, salesDTL);
                    }
                }

                List<SalesPayment> entSalesPayments = dbServer.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
                foreach (SalesPayment salesPayment in entSalesPayments)
                {
                    dbServer.SalesPayments.DeleteObject(salesPayment);
                }

                List<SalesAdjustment> entSalesAdjustments = dbServer.SalesAdjustments.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
                foreach (SalesAdjustment salesAdj in entSalesAdjustments)
                {
                    dbServer.SalesAdjustments.DeleteObject(salesAdj);
                }
                List<SalesAnalysisDTL> entSalesAnalysisDTLs = dbServer.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
                foreach (SalesAnalysisDTL salesAnalysis in entSalesAnalysisDTLs)
                {
                    dbServer.SalesAnalysisDTLs.DeleteObject(salesAnalysis);
                }
                aniHelper.DeleteVoucher(entSalesHdr.FK_VoucherHdrID, ref dbServer);
                aniHelper.DeleteVoucher(entSalesHdr.FK_PaymentVoucherHDRID, ref dbServer);
                aniHelper.DeleteVoucher(entSalesHdr.FK_SalesmanCommissionVoucherHDRID, ref dbServer);
                dbServer.SalesHDRs.DeleteObject(entSalesHdr);
            }
        }
        private bool SaveData(SalesHDR entSalesHdrClient)
        {

            try
            {
                //dbServer = atContext.CreateContext();
                DeleteInvoice(entSalesHdrClient);

                SalesHDR entSalesHdr = new SalesHDR();
                List<SalesDTL> entSalesDtls;
                List<SalesPayment> entSalesPayments;
                List<SalesAnalysisDTL> entSalesAnalysisDTLs;

                List<SalesDTL> entSalesDtlsClient = dbClient.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHdrClient.id).ToList();
                List<SalesPayment> entSalesPaymentsClient = dbClient.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHdrClient.id).ToList();
                List<SalesAnalysisDTL> entSalesAnalysisDTLsClient = dbClient.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == entSalesHdrClient.id).ToList();

                entSalesHdrClient.CopyTo(entSalesHdr);
                entSalesDtls = new List<SalesDTL>();
                entSalesPayments = new List<SalesPayment>();
                entSalesAnalysisDTLs = new List<SalesAnalysisDTL>();

                //HDR
                #region Adding Sales HDR
                PostVoucher(entSalesHdrClient);
                entSalesHdr.FK_VoucherHdrID = entVoucherHdr.id;
                if ((entSalesHdr.FK_PaymentVoucherHDRID ?? 0) > 0)
                {
                    entSalesHdr.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
                }
                dbServer.SalesHDRs.AddObject(entSalesHdr);
                #endregion

                //DTL
                #region Adding Sales DTL

                foreach (SalesDTL salesDTL in entSalesDtlsClient)
                {
                    SalesDTL newSalesDtl = new SalesDTL();
                    salesDTL.CopyTo(newSalesDtl);
                    newSalesDtl.FK_SalesHDRID = entSalesHdr.id;
                    entSalesDtls.Add(newSalesDtl);
                    dbServer.SalesDTLs.AddObject(newSalesDtl);
                    aniHelper.SaveInventory(ref dbServer, transType, entSalesHdr, newSalesDtl);
                }
                #endregion

                #region Adding Payments
                foreach (SalesPayment salesPayment in entSalesPaymentsClient)
                {
                    SalesPayment newSalesPayment = new SalesPayment();
                    salesPayment.CopyTo(newSalesPayment);
                    newSalesPayment.FK_SalesHDRID = entSalesHdr.id;
                    dbServer.SalesPayments.AddObject(newSalesPayment);
                }
                #endregion

                #region Adding Analysis
                foreach (SalesAnalysisDTL anlysisdtl in entSalesAnalysisDTLsClient)
                {
                    SalesAnalysisDTL newAnalysisDtl = new SalesAnalysisDTL();
                    anlysisdtl.CopyTo(newAnalysisDtl);
                    newAnalysisDtl.FK_SalesHDRID = entSalesHdr.id;
                    dbServer.SalesAnalysisDTLs.AddObject(newAnalysisDtl);
                }
                #endregion

                dbServer.SaveChanges();

                #region Add To Product Rates
                int i = 1;
                foreach (SalesDTL salesDTL in entSalesDtls)
                {
                    aniHelper.CreateNewBarcode(i, ref dbServer, entSalesHdr, salesDTL, transType);
                    i++;
                }
                dbServer.SaveChanges();
                #endregion
                return true;
            }
            catch (UpdateException updEx)
            {
                MessageBox.Show(updEx.Message, "Error while saving voucher no : " + entSalesHdrClient.VoucherNo);
                if (updEx.InnerException !=null) MessageBox.Show(updEx.InnerException.Message, "Error while saving voucher no : " + entSalesHdrClient.VoucherNo);
                try
                {
                    dbServer.DetachAllEntities();
                    ExceptionManager.Process(updEx);
                    return false;
                }
                catch (Exception ex2)
                {
                    ExceptionManager.Process(ex2);
                    return false;
                }

            }
            catch (Exception ex)
            {
                //MessageBox.Show("Error while saving voucher no : " + entSalesHdrClient.VoucherNo, "Error");
                try
                {
                    dbServer.DetachAllEntities();
                    ExceptionManager.Process(ex);
                    return false;
                }
                catch (Exception ex2)
                {
                    ExceptionManager.Process(ex2);
                    return false;
                }
            }


        }
    }
}
