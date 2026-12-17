using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace DataTransfer
{
   
    static class Program
    {
        private static System.Threading.Mutex mutex = null;
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] sArgs)
        {

            if (sArgs.Length == 0)
            {
                const string appName = "DataTransfer";
                bool createdNew;

                mutex = new System.Threading.Mutex(true, appName, out createdNew);

                if (!createdNew)
                {
                    MessageBox.Show(" is already running! Exiting the application.");
                    return;
                }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new DataTransferView());
            }
            else
            {
                DataTransferHelper.initConnectionString();
                string sTransaction = sArgs[0];
                switch(sTransaction.ToUpper())
                {
                    case "SALES":
                        TransferSalesInvoice transferSI = new TransferSalesInvoice();
                        transferSI.Transfer();
                        TransferSalesEstimation transferSE = new TransferSalesEstimation();
                        transferSE.Transfer();
                        //DataTransferHelper.TransferData(ENTransactions.SalesInvoice);
                        break;
                    case "SRETURN":
                        DataTransferHelper.TransferData(ENTransactions.SalesReturn);
                        break;
                    case "PURCHASE":
                        DataTransferHelper.TransferData(ENTransactions.PurchaseInvoice);
                        break;
                    case "PRETURN":
                        DataTransferHelper.TransferData(ENTransactions.PurchaseReturn);
                        break;
                    case "STOCKRECEIVE":
                        DataTransferHelper.TransferData(ENTransactions.StockReceive);
                        break;
                    case "STOCKTRANSFER":
                        DataTransferHelper.TransferData(ENTransactions.StockTransfer);
                        break;
                    case "POS":
                        TransferPOS transferPOS = new TransferPOS();
                        transferPOS.Transfer();
                        //DataTransferHelper.TransferData(ENTransactions.POS);
                        break;
                    case "DN":
                        DataTransferHelper.TransferData(ENTransactions.DeliveryNote);
                        break;
                    case "CR":
                        DataTransferHelper.TransferData(ENTransactions.CashReceipt);
                        break;
                    case "CP":
                        DataTransferHelper.TransferData(ENTransactions.CashPayment);
                        break;
                }
            }

            
        }
    }
}
