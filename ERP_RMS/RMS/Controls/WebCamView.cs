using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
namespace RMS.Controls
{
    public partial class WebCamView : System.Windows.Forms.Form
    {
        #region Private Variable
        Emgu.CV.VideoCapture capture;
        #endregion
        #region Constructor
        public WebCamView()
        {
            InitializeComponent();
        }
        #endregion
        #region Public Properties
        public Image CapturedImage { get { return picBox.Image; } }
        #endregion
        #region Form Events
        private void btnStart_Click(object sender, EventArgs e)
        {
            try
            {
                if (capture == null)
                {
                    capture = new VideoCapture(0);
                }

                capture.ImageGrabbed += new EventHandler(capture_ImageGrabbed);
                capture.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Device Not Initialized try to browse image");
            }
        }
        void capture_ImageGrabbed(object sender, EventArgs e)
        {
            try
            {
                Mat m = new Mat();
                capture.Retrieve(m);
                
                picBox.Image = m.ToImage<Bgr, byte>().Bitmap;
            }
            catch { }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                capture.Stop();

                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Device Not Initialized");
            }
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            try
            {
                if (capture != null)
                {
                    capture.Pause();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Device Not Initialized");
            }
        }
        #endregion

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
