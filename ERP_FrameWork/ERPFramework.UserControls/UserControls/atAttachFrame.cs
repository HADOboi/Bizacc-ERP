using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Imaging;
using Emgu.CV;
using atACC.CommonMessages;
using System.IO;
using System.Runtime.InteropServices;
using System.Diagnostics;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public partial class atAttachFrame : UserControl
    {
        #region Constructor
        public atAttachFrame()
        {
            InitializeComponent();
        }
        #endregion

        #region private variable
        ToolTip tooltip;
        public static int MimeSampleSize = 256;
        public List<string> ImageExtensions = new List<string> { ".JPG", ".JPE", ".BMP", ".GIF", ".PNG" };
        public static string DefaultMimeType = "application/octet-stream";

        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static uint FindMimeFromData(
            uint pBC,
            [MarshalAs(UnmanagedType.LPStr)] string pwzUrl,
            [MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
            uint cbSize,
            [MarshalAs(UnmanagedType.LPStr)] string pwzMimeProposed,
            uint dwMimeFlags,
            out uint ppwzMimeOut,
            uint dwReserverd
        );


        #endregion

        #region Public Properties
        public Image CurrentImage
        {
            get { return picbox.Image; }
            set { picbox.Image = value; }
        }
        public byte[] ImageData
        {
            get {

                if (picbox.Image != null)
                {
                    return GlobalFunctions2.imageToByteArray(picbox.Image);
                }
                else if (picbox.Tag != null)
                {
                    return (byte[])picbox.Tag;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                //string sExtension = getExtensionFromByteArray(value);
                //if (ImageExtensions.Where(x=>x.ToUpper().Contains(sExtension.ToUpper())).Any())
                {
                    Image img = GlobalFunctions2.byteArrayToImage(value);
                    if (img != null)
                    {
                        picbox.Image = img;
                    }
                    else
                    {
                        picbox.Image = null;
                        picbox.Tag = value;
                    }
                }
                //else
                //{
                //    picbox.Image = null;
                //    picbox.Tag = value;
                //}
            }
        }
    #endregion
        #region public methods
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(btnBrowse, MessageKeys.MsgChooseFile);
                tooltip.SetToolTip(btnStart, MessageKeys.MsgWebCamera);
                tooltip.SetToolTip(btnScanner, MessageKeys.MsgScanner);
                tooltip.SetToolTip(btnClear, MessageKeys.MsgClear);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool isImageFile(string filename)
        {
           
          return  ImageExtensions.Contains(Path.GetExtension(filename).ToUpperInvariant());
        }
        private static string GetMimeFromBytes(byte[] data)
        {
            try
            {
                uint mimeType;
                FindMimeFromData(0, null, data, (uint)MimeSampleSize, null, 0, out mimeType, 0);

                var mimePointer = new IntPtr(mimeType);
                var mime = Marshal.PtrToStringUni(mimePointer);
                Marshal.FreeCoTaskMem(mimePointer);

                return mime ?? DefaultMimeType;
            }
            catch
            {
                return DefaultMimeType;
            }
        }
        //private string getExtensionFromByteArray(byte[] filebytes)
        //{
        //    string sExtension = GetMimeFromBytes(filebytes);
        //    if (sExtension != "")
        //    {
        //        sExtension = sExtension.Substring(sExtension.IndexOf(@"/") + 1);
        //    }
        //    return sExtension;
        //}
        public static string getExtensionFromByteArray(byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length < 4)
                return ".bin";

            // JPEG
            if (fileBytes[0] == 0xFF && fileBytes[1] == 0xD8)
                return ".jpg";

            // PNG
            if (fileBytes[0] == 0x89 && fileBytes[1] == 0x50 &&
                fileBytes[2] == 0x4E && fileBytes[3] == 0x47)
                return ".png";

            // GIF87a / GIF89a
            if (fileBytes[0] == 0x47 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x38)
                return ".gif";

            // PDF
            if (fileBytes[0] == 0x25 && fileBytes[1] == 0x50 &&
                fileBytes[2] == 0x44 && fileBytes[3] == 0x46)
                return ".pdf";

            // ZIP / DOCX / XLSX / PPTX (OOXML files)
            if (fileBytes[0] == 0x50 && fileBytes[1] == 0x4B &&
                fileBytes[2] == 0x03 && fileBytes[3] == 0x04)
                return ".zip";

            // RAR
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x61 &&
                fileBytes[2] == 0x72 && fileBytes[3] == 0x21)
                return ".rar";

            // 7-Zip
            if (fileBytes[0] == 0x37 && fileBytes[1] == 0x7A &&
                fileBytes[2] == 0xBC && fileBytes[3] == 0xAF)
                return ".7z";

            // MP3
            if (fileBytes[0] == 0x49 && fileBytes[1] == 0x44 &&
                fileBytes[2] == 0x33)
                return ".mp3";

            // MP4
            if (fileBytes.Length > 11 &&
                fileBytes[4] == 0x66 && fileBytes[5] == 0x74 &&
                fileBytes[6] == 0x79 && fileBytes[7] == 0x70)
                return ".mp4";

            // WAV
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x46 &&
                fileBytes[8] == 0x57 && fileBytes[9] == 0x41 &&
                fileBytes[10] == 0x56 && fileBytes[11] == 0x45)
                return ".wav";

            // AVI
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x46 &&
                fileBytes[8] == 0x41 && fileBytes[9] == 0x56 &&
                fileBytes[10] == 0x49)
                return ".avi";

            // BMP
            if (fileBytes[0] == 0x42 && fileBytes[1] == 0x4D)
                return ".bmp";

            // TIFF (little endian)
            if (fileBytes[0] == 0x49 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x2A && fileBytes[3] == 0x00)
                return ".tif";

            // TIFF (big endian)
            if (fileBytes[0] == 0x4D && fileBytes[1] == 0x4D &&
                fileBytes[2] == 0x00 && fileBytes[3] == 0x2A)
                return ".tif";

            // ICO
            if (fileBytes[0] == 0x00 && fileBytes[1] == 0x00 &&
                fileBytes[2] == 0x01 && fileBytes[3] == 0x00)
                return ".ico";

            // EXE / DLL
            if (fileBytes[0] == 0x4D && fileBytes[1] == 0x5A)
                return ".exe";

            // XML (very basic check)
            if (fileBytes[0] == 0x3C && fileBytes[1] == 0x3F &&
                fileBytes[2] == 0x78 && fileBytes[3] == 0x6D)
                return ".xml";

            return ".bin"; // Unknown default
        }

        #endregion

        #region Public Events
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog opnFile = new OpenFileDialog();
                var codecs = ImageCodecInfo.GetImageEncoders();
                var codecFilter = "All Files|*.*|Image Files|";
                foreach (var codec in codecs)
                {
                    codecFilter += codec.FilenameExtension + ";";
                }
                opnFile.Filter = codecFilter;
                if (opnFile.ShowDialog() == DialogResult.OK)
                {
                    if (isImageFile(opnFile.FileName))
                    {
                        picbox.ImageLocation = opnFile.FileName;
                        picbox.Tag = null;
                    }
                    else
                    {
                        picbox.Image = null;
                        byte[] fileBytes = File.ReadAllBytes(opnFile.FileName);
                        picbox.Tag = fileBytes;
                        picbox.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            picbox.Image = null;
            picbox.Tag = null;
        }

        private void atImageFrame_Load(object sender, EventArgs e)
        {
            picbox.AllowDrop = true;
            ShowToolTip();
        }
        private void picbox_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = DragDropEffects.Move;
        }
        private void picbox_DragDrop(object sender, DragEventArgs e)
        {
            try
            {
                var Data = e.Data.GetData(DataFormats.FileDrop);
                if (Data != null)
                {
                    var fileNames = Data as string[];
                    if (fileNames.Length > 0)
                    {
                        picbox.Image = Image.FromFile(fileNames[0]);
                        picbox.Tag = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                WebCamView _webcam = new WebCamView();
                if (_webcam.ShowDialog() == DialogResult.OK)
                {
                    picbox.Image = _webcam.CapturedImage;
                    picbox.Tag = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void btnScanner_Click(object sender, EventArgs e)
        {
            try
            {
                ScannerView _scanner = new ScannerView();
                if (_scanner.ShowDialog() == DialogResult.OK)
                {
                    picbox.Image = _scanner.ScannedImage;
                    picbox.Tag = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void picbox_MouseDoubleClick(object sender, MouseEventArgs e)
        {

            if (this.picbox.Image != null)
            {
                ImageViewer frm = new ImageViewer();
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.picImage.BackgroundImage = this.picbox.Image;
                frm.ShowDialog();
            }
            else if (this.picbox.Tag != null)
            {
                try
                {
                    byte[] filebytes = (byte[])picbox.Tag;
                    string sExtension = getExtensionFromByteArray(filebytes);
                    string sTemFile = Application.StartupPath + "\\Attachment." + sExtension;
                    File.WriteAllBytes(sTemFile, filebytes);
                    Process.Start(sTemFile);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            
        }
        #endregion

        private void picbox_Paint(object sender, PaintEventArgs e)
        {
            if (picbox.Tag != null)
            {
                using (Font myFont = new Font("Arial", 14))
                {
                    e.Graphics.DrawString("File Attached!", myFont, Brushes.Green, new Point(2, 2));
                }

            }
        }
    }
}
