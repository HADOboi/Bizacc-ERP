using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing.Imaging;
using atACCFramework.Common;
using atACC.CommonMessages;
using atACCFramework.UserControls.UserControls;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public partial class atImageFrame : UserControl
    {
        #region Constructor
        public atImageFrame()
        {
            InitializeComponent();
        }
        #endregion

        #region private variable
        ToolTip tooltip;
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
                else
                {
                    return null;
                }
            }
            set
            {
                picbox.Image = GlobalFunctions2.byteArrayToImage(value);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(btnBrowse, MessageKeys.MsgChooseFile);
                tooltip.SetToolTip(btnClear, MessageKeys.MsgClear);
                tooltip.SetToolTip(btnStart, MessageKeys.MsgWebCamera);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Public Events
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
                codecFilter += ";*.ico";
                opnFile.Filter = codecFilter;
                if (opnFile.ShowDialog() == DialogResult.OK)
                {
                    picbox.ImageLocation = opnFile.FileName;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            picbox.Image = null;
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
                ExceptionManager.Publish(ex);
            }
        }
        #endregion
    }
}
