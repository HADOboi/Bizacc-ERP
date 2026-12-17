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
    internal class TransferSalesEstimation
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
                transType = ENMVMTTransactionType.SalesEstimation;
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

                List<string> sClientVouchers = dbClient.SalesEstimationHDRs.Select(x => x.VoucherNo).ToList();
                List<string> sServerVouchers = dbServer.SalesEstimationHDRs.Select(x => x.VoucherNo).ToList();
                List<string> sMissing = sClientVouchers.Except(sServerVouchers).ToList();

                foreach (string s in sMissing)
                {
                    SalesEstimationHDR SalesEstimationHdrClient = dbClient.SalesEstimationHDRs.Where(x => x.VoucherNo == s).FirstOrDefault();
                    if (SaveData(SalesEstimationHdrClient))
                    {
                        //SalesEstimationHdrClient.RecordStatus = true;
                        //dbClient.SaveChanges();
                    }
                }
            }
            catch { }
        }
        public void Verify()
        {

            transType = ENMVMTTransactionType.SalesEstimation;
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

            List<string> sClientVouchers = dbClient.SalesEstimationHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sServerVouchers = dbServer.SalesEstimationHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sMissing = sClientVouchers.Except(sServerVouchers).ToList();
            foreach (string item in sMissing)
            {
                SalesEstimationHDR hdr = dbClient.SalesEstimationHDRs.Where(x => x.VoucherNo == item).FirstOrDefault();
                if (hdr != null)
                {
                    //hdr.RecordStatus = false;
                }
            }
            dbClient.SaveChanges();
        }
        
        private void DeleteInvoice(SalesEstimationHDR entSalesEstimationHdrClient)
        {
            SalesEstimationHDR entSalesEstimationHdr = dbServer.SalesEstimationHDRs.Where(x => x.VoucherNo == entSalesEstimationHdrClient.VoucherNo && x.FinancialPeriodID == entSalesEstimationHdrClient.FinancialPeriodID).FirstOrDefault();
            if (entSalesEstimationHdr != null)
            {
                SerialHelper.DeleteSerialNos(ref dbServer, transType, entSalesEstimationHdr.id);
                aniHelper.DeleteBarcodeTrans(ref dbServer, entSalesEstimationHdr.ContextID.ToInt32(), entSalesEstimationHdr.id, transType);

                List<SalesEstimationDTL> entSalesEstimationDtls = dbServer.SalesEstimationDTLs.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHdr.id).ToList();
                foreach (SalesEstimationDTL salesEstimationDTL in entSalesEstimationDtls)
                {
                    if (salesEstimationDTL.FK_ProductID != null)
                    {
                        dbServer.SalesEstimationDTLs.DeleteObject(salesEstimationDTL);
                        aniHelper.DeleteInventory(ref dbServer, transType, entSalesEstimationHdr, salesEstimationDTL);
                    }
                }

                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTLs = dbServer.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHdr.id).ToList();
                foreach (SalesEstimationAnalysisDTL salesEstimationAnalysis in entSalesEstimationAnalysisDTLs)
                {
                    dbServer.SalesEstimationAnalysisDTLs.DeleteObject(salesEstimationAnalysis);
                }
                aniHelper.DeleteVoucher(entSalesEstimationHdr.FK_VoucherHdrID, ref dbServer);
                dbServer.SalesEstimationHDRs.DeleteObject(entSalesEstimationHdr);
            }
        }
        private bool SaveData(SalesEstimationHDR entSalesEstimationHdrClient)
        {

            try
            {
                //dbServer = atContext.CreateContext();

                DeleteInvoice(entSalesEstimationHdrClient);

                SalesEstimationHDR entSalesEstimationHdr = new SalesEstimationHDR();
                List<SalesEstimationDTL> entSalesEstimationDtls;
                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTLs;

                List<SalesEstimationDTL> entSalesEstimationDtlsClient = dbClient.SalesEstimationDTLs.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHdrClient.id).ToList();
                
                List<SalesEstimationAnalysisDTL> entSalesEstimationAnalysisDTLsClient = dbClient.SalesEstimationAnalysisDTLs.Where(x => x.FK_SalesEstimationHDRID == entSalesEstimationHdrClient.id).ToList();

                entSalesEstimationHdrClient.CopyTo(entSalesEstimationHdr);
                entSalesEstimationDtls = new List<SalesEstimationDTL>();

                entSalesEstimationAnalysisDTLs = new List<SalesEstimationAnalysisDTL>();

                //HDR
                #region Adding SalesEstimation HDR

                dbServer.SalesEstimationHDRs.AddObject(entSalesEstimationHdr);
                #endregion

                //DTL
                #region Adding SalesEstimation DTL

                foreach (SalesEstimationDTL salesEstimationDTL in entSalesEstimationDtlsClient)
                {
                    SalesEstimationDTL newSalesEstimationDtl = new SalesEstimationDTL();
                    salesEstimationDTL.CopyTo(newSalesEstimationDtl);
                    newSalesEstimationDtl.FK_SalesEstimationHDRID = entSalesEstimationHdr.id;
                    entSalesEstimationDtls.Add(newSalesEstimationDtl);
                    dbServer.SalesEstimationDTLs.AddObject(newSalesEstimationDtl);
                    aniHelper.SaveInventory(ref dbServer, transType, entSalesEstimationHdr, newSalesEstimationDtl);
                }
                #endregion



                #region Adding Analysis
                foreach (SalesEstimationAnalysisDTL anlysisdtl in entSalesEstimationAnalysisDTLsClient)
                {
                    SalesEstimationAnalysisDTL newAnalysisDtl = new SalesEstimationAnalysisDTL();
                    anlysisdtl.CopyTo(newAnalysisDtl);
                    newAnalysisDtl.FK_SalesEstimationHDRID = entSalesEstimationHdr.id;
                    dbServer.SalesEstimationAnalysisDTLs.AddObject(newAnalysisDtl);
                }
                #endregion

                dbServer.SaveChanges();

                #region Add To Product Rates
                int i = 1;
                foreach (SalesEstimationDTL salesEstimationDTL in entSalesEstimationDtls)
                {
                    aniHelper.CreateNewBarcode(i, ref dbServer, entSalesEstimationHdr, salesEstimationDTL, transType);
                    i++;
                }
                dbServer.SaveChanges();
                #endregion
                return true;
            }
            catch (UpdateException updEx)
            {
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
