using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Windows.Forms;
using atACCORM;
using System.IO;
using System.Drawing;
using System.Drawing.Design;
using atACC.Common;
using atACC.CommonExtensions;
using LocalORM;
using atACC.CommonMessages;
using atACCFramework.Common;
using System.Diagnostics;
using System.Data.SqlClient;
using System.Data;
using System.Xml.Serialization;
namespace MobileSync
{
    public class UICommon 
    {
        
        #region Public Methods
        public static bool ValidateDemo()
        {

            using (SettingsDbEntities setDb = new SettingsDbEntities())
            {
                if (setDb.Installations.ToList().Count <= 0) // New Installation
                {
                    Installation Newinst = new Installation();
                    Newinst.InstallationDate = DateTime.Now;
                    setDb.Installations.AddObject(Newinst);
                    setDb.SaveChanges();
                }
                else
                {
                    Installation existingInst = setDb.Installations.SingleOrDefault();
                    if ((DateTime.Now.Date - existingInst.InstallationDate.ToDateTime().Date).Days > 30)
                    {
                        MessageBox.Show(MessageKeys.MsgEvaluationPeriodIsOver, MessageKeys.MsgApplicationName);
                        return false;
                    }
                }
            }
            return true;
        }
        public static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath + @"\\OEMData.dll";
            if (!File.Exists(sFileName))
            {

                MessageBox.Show("Sensitive file missing!");
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(OEM));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            OEM _oem;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _oem = (OEM)serializer.Deserialize(fs);
                fs.Close();
            }
            return _oem;
        }

        static void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {

        }

        static void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {

        }
       
        
        #endregion
    }

}
