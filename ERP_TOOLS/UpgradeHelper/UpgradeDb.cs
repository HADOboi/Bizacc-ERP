using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using System.Xml.Serialization;
using System.IO;
namespace atACC.Tools
{
    public partial class UpgradeDb : FormBase
    {
        #region Constructor
        string ApplicationName;
        public UpgradeDb()
        {
            InitializeComponent();
            GlobalFunctions._oemData = ReadOEMData();
            if (GlobalFunctions._oemData != null)
            {
                this.Icon = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.IConData).ToIcon();
            }
            ApplicationName = GlobalFunctions._oemData.ProductName;
        }
        #endregion

        #region Control Evennts
        private static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath + @"\\OEMData"+ UpgradeHelper.sOEMFileName + ".dll";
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

        #region Form Events
        private void UpgradeDb_Load(object sender, EventArgs e)
        {  
        }
        private void UpgradeDb_Shown(object sender, EventArgs e)
        {
            UpgradeHelper.windowsAuthenticationMode = UpgradeCommon.windowsAuthenticationMode;
            UpgradeHelper.UpgradeDatabase(this);
            //MessageBox.Show(MessageKeys.MsgDatabaseUpgraded, ApplicationName);
            this.Close();
        }
        #endregion
    }
}
