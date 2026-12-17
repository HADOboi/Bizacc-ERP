using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Serialization;
using System.IO;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.Common;
namespace atACC.ANI.Transactions
{
    public class SerializationHelper
    {
        public void DeleteAllTemp(string sextension)
        {
            try
            {
                DirectoryInfo ld = new DirectoryInfo(Application.StartupPath + "\\Temp");
                List<FileInfo> TempFiles = ld.GetFiles("*." + sextension).ToList();
                foreach (FileInfo _fileinfo in TempFiles)
                {
                    if (File.Exists(_fileinfo.FullName))
                    {
                        File.Delete(_fileinfo.FullName);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        #region Purchase
        public void CreatePurchase(PurchaseSerialize _purchaseSerialize)
        {
            string sFileName = Application.StartupPath + "\\Temp\\PI_" + _purchaseSerialize.VoucherNo.Replace("\\", "").Replace("//", "").Replace(":", "") + ".pur";
            if (File.Exists(sFileName))
            {
                File.Delete(sFileName);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseSerialize));
            using (TextWriter writer = new StreamWriter(sFileName))
            {
                serializer.Serialize(writer, _purchaseSerialize);
                writer.Close();
            }
        }
        public PurchaseSerialize ReadPurchases(string VoucherNo)
        {
            string sFileName = Application.StartupPath + "\\Temp\\PI_" + VoucherNo.Replace("\\", "").Replace("//", "").Replace(":", "") + ".pur";
            if (!File.Exists(sFileName))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            PurchaseSerialize _purchaseSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _purchaseSerialize = (PurchaseSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _purchaseSerialize;
        }
        public List<PurchaseSerialize> ReadAllMissingPurchase()
        {
            List<PurchaseSerialize> entpurchaseSerializes = new List<PurchaseSerialize>();
            DirectoryInfo ld = new DirectoryInfo(Application.StartupPath + "\\Temp");
            List<FileInfo> TempFiles = ld.GetFiles("*.pur").ToList();
            foreach (FileInfo _fileinfo in TempFiles)
            {
                PurchaseSerialize _objSer = new PurchaseSerialize();
                string sVNo = _fileinfo.Name.Substring(3, _fileinfo.Name.Length - 7);
                _objSer = ReadPurchases(sVNo);
                entpurchaseSerializes.Add(_objSer);
            }
            return entpurchaseSerializes;
        }
        public void ExportPurchase(PurchaseSerialize _purchaseSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _purchaseSerialize);
                writer.Close();
            }
        }
        public void ExportMaterialReceipt(MaterialReceiptSerialize _purchaseSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(MaterialReceiptSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _purchaseSerialize);
                writer.Close();
            }
        }
        public MaterialReceiptSerialize ImportMaterialReceipt(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(MaterialReceiptSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            MaterialReceiptSerialize _purchaseSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _purchaseSerialize = (MaterialReceiptSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _purchaseSerialize;
        }
        public PurchaseSerialize ImportPurchase(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            PurchaseSerialize _purchaseSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _purchaseSerialize = (PurchaseSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _purchaseSerialize;
        }
        public void ExportPurchaseOrder(PurchaseOrderSerialize _salesSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseOrderSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public PurchaseOrderSerialize ImportPurchaseOrder(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseOrderSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            PurchaseOrderSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (PurchaseOrderSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public void ExportPurchaseEstimation(PurchaseEstimationSerialize _salesSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseEstimationSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public PurchaseEstimationSerialize ImportPurchaseEstimation(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(PurchaseEstimationSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            PurchaseEstimationSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (PurchaseEstimationSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        #endregion
        #region Sales

        public  void CreateSales(SalesSerialize _salesSerialize)
        {
            if (!Directory.Exists(Application.StartupPath + "\\Temp"))
            {
                Directory.CreateDirectory(Application.StartupPath + "\\Temp");
            }
            string sFileName = Application.StartupPath + "\\Temp\\SI_" + _salesSerialize.VoucherNo.Replace("\\","").Replace("//","").Replace(":","") + ".sls";
            if (File.Exists(sFileName))
            {
                File.Delete(sFileName);
            }
            XmlSerializer serializer =new XmlSerializer(typeof(SalesSerialize));
            using (TextWriter writer = new StreamWriter(sFileName))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public  SalesSerialize ReadSales(string VoucherNo)
        {
            string sFileName = Application.StartupPath + "\\Temp\\SI_" + VoucherNo.Replace("\\","").Replace("//","").Replace(":","") + ".sls";
            if (!File.Exists(sFileName))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            SalesSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (SalesSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public List<SalesSerialize> ReadAllMissingSales()
        {
            List<SalesSerialize> entSalesSerializes = new List<SalesSerialize>();
            if (!Directory.Exists(Application.StartupPath + "\\Temp"))
            {
                return entSalesSerializes;
            }
            DirectoryInfo ld = new DirectoryInfo(Application.StartupPath + "\\Temp");
            List<FileInfo> TempFiles = ld.GetFiles("*.sls").ToList();
            foreach (FileInfo _fileinfo in TempFiles)
            {
                SalesSerialize _objSer = new SalesSerialize();
                string sVNo=_fileinfo.Name.Substring(3,_fileinfo.Name.Length-7);
                _objSer=ReadSales(sVNo);
                entSalesSerializes.Add(_objSer);
            }
            return entSalesSerializes;
        }
        public void ExportSales(SalesSerialize _salesSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public void ExportStockTransfer(StockTransferSerialize _stockSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockTransferSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _stockSerialize);
                writer.Close();
            }
        }
        public void ExportStockReceive(StockReceiveSerialize _stockSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockReceiveSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _stockSerialize);
                writer.Close();
            }
        }
        public SalesSerialize ImportSales(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            SalesSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (SalesSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public void ExportSalesOrder(SalesOrderSerialize _salesSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesOrderSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public SalesOrderSerialize ImportSalesOrder(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesOrderSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            SalesOrderSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (SalesOrderSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public void ExportSalesEstimation(SalesEstimationSerialize _salesSerialize, string sPatch)
        {
            if (File.Exists(sPatch))
            {
                File.Delete(sPatch);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesEstimationSerialize));
            using (TextWriter writer = new StreamWriter(sPatch))
            {
                serializer.Serialize(writer, _salesSerialize);
                writer.Close();
            }
        }
        public SalesEstimationSerialize ImportSalesEstimation(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(SalesEstimationSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            SalesEstimationSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (SalesEstimationSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public StockTransferSerialize ImportStockTransfer(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockTransferSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            StockTransferSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (StockTransferSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public StockReceiveSerialize ImportStockReceive(string sPatch)
        {
            if (!File.Exists(sPatch))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockReceiveSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            StockReceiveSerialize _salesSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sPatch, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _salesSerialize = (StockReceiveSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _salesSerialize;
        }
        public void CreateStockUpdation(StockUpdationSerialize _StockUpdationSerialize)
        {
            if (!Directory.Exists(Application.StartupPath + "\\Temp"))
            {
                Directory.CreateDirectory(Application.StartupPath + "\\Temp");
            }
            string sFileName = Application.StartupPath + "\\Temp\\SU_" + _StockUpdationSerialize.VoucherNo.Replace("\\", "").Replace("//", "").Replace(":", "") + " " + DateTime.Now.ToString("HH-mm-ss") + ".sup";
            if (File.Exists(sFileName))
            {
                File.Delete(sFileName);
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockUpdationSerialize));
            using (TextWriter writer = new StreamWriter(sFileName))
            {
                serializer.Serialize(writer, _StockUpdationSerialize);
                writer.Close();
            }
        }
        public List<StockUpdationSerialize> ReadAllMissingStockUpdation()
        {
            List<StockUpdationSerialize> entStockUpdationSerializes = new List<StockUpdationSerialize>();
            if (!Directory.Exists(Application.StartupPath + "\\Temp"))
            {
                return entStockUpdationSerializes;
            }
            DirectoryInfo ld = new DirectoryInfo(Application.StartupPath + "\\Temp");
            List<FileInfo> TempFiles = ld.GetFiles("*.sup").ToList();
            foreach (FileInfo _fileinfo in TempFiles)
            {
                StockUpdationSerialize _objSer = new StockUpdationSerialize();
                string sVNo = _fileinfo.Name.Substring(3, _fileinfo.Name.Length - 7);
                _objSer = ReadStockUpdation(sVNo);
                entStockUpdationSerializes.Add(_objSer);
            }
            return entStockUpdationSerializes;
        }
        public StockUpdationSerialize ReadStockUpdation(string VoucherNo)
        {
            string sFileName = Application.StartupPath + "\\Temp\\SU_" + VoucherNo.Replace("\\", "").Replace("//", "").Replace(":", "") + ".sup";
            if (!File.Exists(sFileName))
            {
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(StockUpdationSerialize));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            StockUpdationSerialize _StockUpdationSerialize;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _StockUpdationSerialize = (StockUpdationSerialize)serializer.Deserialize(fs);
                fs.Close();
            }
            return _StockUpdationSerialize;
        }
        #endregion

        private void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {
            MessageBox.Show("Unknown Node:" + e.Name + "\t" + e.Text);
        }
        private void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {
            System.Xml.XmlAttribute attr = e.Attr;
            MessageBox.Show("Unknown attribute " + attr.Name + "='" + attr.Value + "'");
        }


    }
}
