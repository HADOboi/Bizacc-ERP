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
    internal class TransferPOS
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
                transType = ENMVMTTransactionType.POS;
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

                foreach (POSHDR POSHdrClient in dbClient.POSHDRs.Where(x => x.RecordStatus == false).Take(10).ToList())
                {
                    if (SaveData(POSHdrClient))
                    {
                        POSHdrClient.RecordStatus = true;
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

            transType = ENMVMTTransactionType.POS;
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

            List<string> sClientVouchers = dbClient.POSHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sServerVouchers = dbServer.POSHDRs.Select(x => x.VoucherNo).ToList();
            List<string> sMissing = sClientVouchers.Except(sServerVouchers).ToList();
            foreach (string item in sMissing)
            {
                POSHDR hdr = dbClient.POSHDRs.Where(x => x.VoucherNo == item).FirstOrDefault();
                if(hdr != null)
                {
                    hdr.RecordStatus = false;                      
                }
            }
            dbClient.SaveChanges();
        }
        private void PostVoucher(POSHDR posHDRClient)
        {            
            //VoucherHDR
            entVoucherHdr = new VoucherHDR();
            VoucherHDR entClientVoucherHdr = dbClient.VoucherHDRs.Where(x=> x.id == posHDRClient.FK_VoucherHdrID).SingleOrDefault();
            entClientVoucherHdr.CopyTo(entVoucherHdr);
            entVoucherHdr.FK_SessionID = DataTransferHelper.GetSessionID(entVoucherHdr.LoginUserID, entVoucherHdr.LocationID, dbServer);
            dbServer.VoucherHDRs.AddObject(entVoucherHdr);

            //VoucherDTL
            List<VoucherDTL> entClientVoucherDtls = dbClient.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entClientVoucherHdr.id).ToList();
            //List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();

            if (entClientVoucherDtls != null)
            {
                foreach (VoucherDTL dtl in entClientVoucherDtls)
                {
                    VoucherDTL newDtl = new VoucherDTL();
                    dtl.CopyTo(newDtl);
                    newDtl.FK_VoucherHDRID = entVoucherHdr.id;
                    newDtl.FK_SessionID = entVoucherHdr.FK_SessionID;
                    dbServer.VoucherDTLs.AddObject(newDtl);
                }
            }
            //VoucherHDRPayment
            entVoucherHdrPayment = new VoucherHDR() { id = -1 };
            VoucherHDR entClientVoucherHdrPayment = dbClient.VoucherHDRs.Where(x => x.id == posHDRClient.FK_PaymentHDRID).SingleOrDefault();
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
        private void DeleteInvoice(POSHDR entPOSHdrClient)
        {
            POSHDR entPOSHdr = dbServer.POSHDRs.Where(x => x.VoucherNo == entPOSHdrClient.VoucherNo && x.FinancialPeriodID == entPOSHdrClient.FinancialPeriodID).FirstOrDefault();
            if (entPOSHdr != null)
            {
                SerialHelper.DeleteSerialNos(ref dbServer, transType, entPOSHdr.id);
                aniHelper.DeleteBarcodeTrans(ref dbServer, entPOSHdr.ContextID.ToInt32(), entPOSHdr.id, transType);

                List<POSDTL> entPOSDtls = dbServer.POSDTLs.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                foreach (POSDTL posDTL in entPOSDtls)
                {
                    if (posDTL.FK_ProductID != null)
                    {
                        dbServer.POSDTLs.DeleteObject(posDTL);
                        aniHelper.DeleteInventory(ref dbServer, transType, entPOSHdr, posDTL);                        
                    }
                }
                
                List<POSPayment> entPOSPayments = dbServer.POSPayments.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                foreach (POSPayment posPayment in entPOSPayments)
                {
                    dbServer.POSPayments.DeleteObject(posPayment);
                }
                List<POSAnalysisDTL> entPOSAnalysisDTLs = dbServer.POSAnalysisDTLs.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                foreach (POSAnalysisDTL posAnalysis in entPOSAnalysisDTLs)
                {
                    dbServer.POSAnalysisDTLs.DeleteObject(posAnalysis);
                }
                aniHelper.DeleteVoucher(entPOSHdr.FK_VoucherHdrID, ref dbServer);
                aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref dbServer);
                aniHelper.DeleteVoucher(entPOSHdr.FK_SalesmanCommissionVoucherHDRID, ref dbServer);                                
                dbServer.POSHDRs.DeleteObject(entPOSHdr);                
            }
        }
        private bool SaveData(POSHDR entPOSHdrClient)
        {
            
            try
            {
                //dbServer = atContext.CreateContext();
                
                DeleteInvoice(entPOSHdrClient);

                POSHDR entPOSHdr = new POSHDR();                
                List<POSDTL> entPOSDtls;                
                List<POSPayment> entPOSPayments;                
                List<POSAnalysisDTL> entPOSAnalysisDTLs;                

                List<POSDTL> entPOSDtlsClient = dbClient.POSDTLs.Where(x => x.FK_POSHDRID == entPOSHdrClient.id).ToList();
                List<POSPayment> entPOSPaymentsClient = dbClient.POSPayments.Where(x => x.FK_POSHDRID == entPOSHdrClient.id).ToList();
                List<POSAnalysisDTL> entPOSAnalysisDTLsClient = dbClient.POSAnalysisDTLs.Where(x => x.FK_POSHDRID == entPOSHdrClient.id).ToList();

                entPOSHdrClient.CopyTo(entPOSHdr);
                entPOSDtls = new List<POSDTL>();
                entPOSPayments = new List<POSPayment>();
                entPOSAnalysisDTLs = new List<POSAnalysisDTL>();

                //HDR
                #region Adding POS HDR
                if (entPOSHdrClient.HoldStatus == false)
                {
                    PostVoucher(entPOSHdrClient);
                    entPOSHdr.FK_VoucherHdrID = entVoucherHdr.id;
                    if ((entPOSHdr.FK_PaymentHDRID ?? 0) > 0)
                    {
                        entPOSHdr.FK_PaymentHDRID = entVoucherHdrPayment.id;
                    }
                }
                dbServer.POSHDRs.AddObject(entPOSHdr);
                #endregion

                //DTL
                #region Adding POS DTL
                
                foreach (POSDTL posDTL in entPOSDtlsClient)
                {
                    POSDTL newPOSDtl = new POSDTL();
                    posDTL.CopyTo(newPOSDtl);
                    newPOSDtl.FK_POSHDRID = entPOSHdr.id;
                    entPOSDtls.Add(newPOSDtl);
                    dbServer.POSDTLs.AddObject(newPOSDtl);
                    aniHelper.SaveInventory(ref dbServer, transType, entPOSHdr, newPOSDtl);
                }
                #endregion
                
                #region Adding Payments
                foreach (POSPayment posPayment in entPOSPaymentsClient)
                {
                    POSPayment newPosPayment = new POSPayment();
                    posPayment.CopyTo(newPosPayment);
                    newPosPayment.FK_POSHDRID = entPOSHdr.id;
                    dbServer.POSPayments.AddObject(newPosPayment);
                }
                #endregion
                
                #region Adding Analysis
                foreach (POSAnalysisDTL anlysisdtl in entPOSAnalysisDTLsClient)
                {
                    POSAnalysisDTL newAnalysisDtl = new POSAnalysisDTL();
                    anlysisdtl.CopyTo(newAnalysisDtl);
                    newAnalysisDtl.FK_POSHDRID = entPOSHdr.id;
                    dbServer.POSAnalysisDTLs.AddObject(newAnalysisDtl);
                }
                #endregion
                
                dbServer.SaveChanges();                

                #region Add To Product Rates
                if (entPOSHdr.HoldStatus == false)
                {
                    int i = 1;
                    foreach (POSDTL posDTL in entPOSDtls)
                    {
                        aniHelper.CreateNewBarcode(i, ref dbServer, entPOSHdr, posDTL, transType);
                        i++;
                    }
                    dbServer.SaveChanges();
                }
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
