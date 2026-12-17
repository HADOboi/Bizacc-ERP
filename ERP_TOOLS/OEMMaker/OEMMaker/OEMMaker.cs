using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using System.Xml.Serialization;
using System.IO;
using System.Drawing.Imaging;
using atACC.CommonExtensions;

namespace OEMMaker
{
    public partial class OEMMaker : Form
    {
        #region Private Variables
        OEM _oem;
        #endregion

        #region Constructor
        public OEMMaker()
        {
            InitializeComponent();
            _oem = new OEM();
        }
        #endregion

        #region private Methods
        private void GenerateOEMFile()
        {
            try
            {
                SaveFileDialog saveDlg = new SaveFileDialog();
                saveDlg.Filter = "OEM files (*.dll)|*.dll";
                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    string sFileName = saveDlg.FileName;
                    if (File.Exists(sFileName))
                    {
                        File.Delete(sFileName);
                    }

                    _oem.ProductName = txtProductName.Text;
                    _oem.CompanyName = txtCompanyName.Text;
                    _oem.WebSite = txtWebSite.Text;
                    _oem.SupportUrl = txtSupporturl.Text;
                    _oem.Title = txtTitle.Text;
                    _oem.MDIBasic = imgmdibasic.ImageData;
                    _oem.MDIDemo = imgmdidemo.ImageData;
                    _oem.MDIStandard = imgmdistandard.ImageData;
                    _oem.MDIPremium = imgmdiPremium.ImageData;
                    _oem.Splash = imgsplash.ImageData;
                    _oem.AboutUs = imgAboutus.ImageData;

                    _oem.HotelMDIDemo = imgHTLDemo.ImageData;
                    _oem.HotelMDIPremium = imgHTLPremium.ImageData;
                    _oem.HotelAboutUs = imgHTLAboutUs.ImageData;
                    XmlSerializer serializer = new XmlSerializer(typeof(OEM));
                    using (TextWriter writer = new StreamWriter(sFileName))
                    {
                        serializer.Serialize(writer, _oem);
                        writer.Close();
                    }
                    MessageBox.Show("OEM File Generated!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ReadOEMFile()
        {
            string sFileName = "";
            _oem = new OEM();
            OpenFileDialog openDlg = new OpenFileDialog();
            openDlg.Filter = "OEM files (*.dll)|*.dll";
            if (openDlg.ShowDialog() == DialogResult.OK)
            {
                sFileName = openDlg.FileName;
                if (!File.Exists(sFileName))
                {
                    return;
                }
                XmlSerializer serializer = new XmlSerializer(typeof(OEM));
                serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
                serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
                // Declare an object variable of the type to be deserialized.
                // A FileStream is needed to read the XML document.
                using (FileStream fs = new FileStream(sFileName, FileMode.Open))
                {
                    /* Use the Deserialize method to restore the object's state with
                    data from the XML document. */
                    _oem = (OEM)serializer.Deserialize(fs);
                    fs.Close();
                }
                if (_oem != null)
                {
                    pcOEMLogo.Image = ANIHelper.byteArrayToImage(_oem.OEMLogo);

                    txtProductName.Text = _oem.ProductName;
                    txtCompanyName.Text = _oem.CompanyName;
                    txtWebSite.Text = _oem.WebSite;
                    txtSupporturl.Text = _oem.SupportUrl;
                    txtTitle.Text = _oem.Title;
                    imgmdibasic.ImageData = _oem.MDIBasic;
                    imgmdidemo.ImageData = _oem.MDIDemo;
                    imgmdistandard.ImageData = _oem.MDIStandard;
                    imgmdiPremium.ImageData = _oem.MDIPremium;
                    picIcon.Image = ANIHelper.byteArrayToImage(_oem.IConData);
                    imgsplash.ImageData = _oem.Splash;
                    imgAboutus.ImageData = _oem.AboutUs;
                    lblCertificate1.Text = _oem.Certificate1Path;
                    lblCertificate2.Text = _oem.Certificate2Path;
                    picPOSlogo.Image = ANIHelper.byteArrayToImage(_oem.POSLogo);
                    picRMSlogo.Image = ANIHelper.byteArrayToImage(_oem.RMSLogo);

                    imgHTLDemo.ImageData = _oem.HotelMDIDemo;
                    imgHTLPremium.ImageData = _oem.HotelMDIPremium;
                    imgHTLAboutUs.ImageData = _oem.HotelAboutUs;
                    pcHTLLogo.Image = ANIHelper.byteArrayToImage(_oem.HotelLogo);
                    pcHTLIcon.Image = ANIHelper.byteArrayToImage(_oem.HotelIConData);
                    pcHTLSplash.Image = ANIHelper.byteArrayToImage(_oem.HotelSplash);
                }
            }
        }
        #endregion

        #region Events
        private void btnGenerateOEM_Click(object sender, EventArgs e)
        {
            GenerateOEMFile();   
        }
        private void btnReloadOEM_Click(object sender, EventArgs e)
        {
            ReadOEMFile();
        }
        void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {
            throw new NotImplementedException();
        }
        void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {
            throw new NotImplementedException();
        }
        public byte[] GifToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }
        public byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            MemoryStream ms = new MemoryStream();
            imageIn.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            return ms.ToArray();
        }
        private byte[] GetBinaryFile(string filename)
        {
            byte[] bytes;
            using (FileStream file = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                bytes = new byte[file.Length];
                file.Read(bytes, 0, (int)file.Length);
            }
            return bytes;
        }
        private void btnBrowseOEMLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.png)|*.png";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                pcOEMLogo.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                pcOEMLogo.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image2 = (Bitmap)Image.FromStream(ms);
                _oem.OEMLogo = null;
                _oem.OEMLogo = imageToByteArray(image2);
            }
        }
        private void btnPOSLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.png)|*.png";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                picPOSlogo.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                picPOSlogo.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image2 = (Bitmap)Image.FromStream(ms);
                _oem.POSLogo = null;
                _oem.POSLogo = imageToByteArray(image2);
            }
        }
        private void btnRMSLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.png)|*.png";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                picRMSlogo.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                picRMSlogo.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image2 = (Bitmap)Image.FromStream(ms);
                _oem.RMSLogo = null;
                _oem.RMSLogo = imageToByteArray(image2);
            }
        }
        private void btnIcon_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "ICon files (*.ico)|*.ico";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                picIcon.Image =Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                picIcon.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image2 = (Bitmap)Image.FromStream(ms);
                _oem.IConData = null;
                _oem.IConData = imageToByteArray(image2);
            }
        }
        private void btnCertificate1_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "RDL Files (*.rdlc)|*.rdlc";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                lblCertificate1.Text = opn.FileName;
                _oem.Certificate1Path = lblCertificate1.Text;
                _oem.Certificate1Data= GetBinaryFile(opn.FileName);
            }
        }
        private void btnCertificate2_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "RDL Files (*.rdlc)|*.rdlc";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                lblCertificate2.Text = opn.FileName;
                _oem.Certificate2Path = lblCertificate2.Text;
                _oem.Certificate2Data = GetBinaryFile(opn.FileName);
            }
        }
        private void btnBrowseSplash_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.gif)|*.gif";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                pcHTLSplash.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                pcHTLSplash.Image.Save(ms, ImageFormat.Gif);        // PNG for transparency
                ms.Position = 0;
                var image3 = (Bitmap)Image.FromStream(ms);
                _oem.HotelSplash = null;
                _oem.HotelSplash = GifToByteArray(image3);
            }
        }
        private void btnBrowseHTLLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.png)|*.png";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                pcHTLLogo.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                pcHTLLogo.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image4 = (Bitmap)Image.FromStream(ms);
                _oem.HotelLogo = null;
                _oem.HotelLogo = imageToByteArray(image4);
            }
        }
        private void btnBrowseHTLIcon_Click(object sender, EventArgs e)
        {
            OpenFileDialog opn = new OpenFileDialog();
            opn.Filter = "Image files (*.png)|*.png";
            if (opn.ShowDialog() == DialogResult.OK)
            {
                pcHTLIcon.Image = Image.FromFile(opn.FileName);
            }
            using (var ms = new MemoryStream())
            {
                pcHTLIcon.Image.Save(ms, ImageFormat.Png);        // PNG for transparency
                ms.Position = 0;
                var image5 = (Bitmap)Image.FromStream(ms);
                _oem.HotelIConData = null;
                _oem.HotelIConData = imageToByteArray(image5);
            }
        }
        #endregion
    }
}
