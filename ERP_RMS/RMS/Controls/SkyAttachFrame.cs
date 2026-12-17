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
namespace RMS.Controls
{
    public partial class SkyAttachFrame : UserControl
    {
        #region private variable
       
        #endregion
        #region Constructor
        public SkyAttachFrame()
        {
            InitializeComponent();
        }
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
                    return Common.imageToByteArray(picbox.Image);
                }
                else
                {
                    return null;
                }
            }
            set
            {
                picbox.Image = Common.byteArrayToImage(value);
            }
        }
        #endregion
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog opnFile = new OpenFileDialog();
                var codecs = ImageCodecInfo.GetImageEncoders();
                var codecFilter = "Image Files|";
                foreach (var codec in codecs)
                {
                    codecFilter += codec.FilenameExtension + ";";
                }
                opnFile.Filter = codecFilter;
                if (opnFile.ShowDialog() == DialogResult.OK)
                {
                    picbox.ImageLocation = opnFile.FileName;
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
        }

        private void atImageFrame_Load(object sender, EventArgs e)
        {
            picbox.AllowDrop = true;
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
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void picbox_MouseMove(object sender, MouseEventArgs e)
        {
            

        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                WebCamView _webcam = new WebCamView();
                if (_webcam.ShowDialog() == DialogResult.OK)
                {
                    picbox.Image = _webcam.CapturedImage;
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
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void picbox_MouseDoubleClick(object sender, MouseEventArgs e)
        {if (this.picbox.Image == null) { return; }
            ImageViewer frm = new ImageViewer();
            frm.ShowDialog();
            
        }
    }
}
