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
using atACCFramework.BaseClasses;
using atACCFramework.Common;
namespace atACCFramework.UserControls
{
    public partial class WebCamView : FormBase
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
                MessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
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
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
            
            this.DialogResult = DialogResult.OK;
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
                MessageBox.Show(ex.Message); 
                ExceptionManager.Publish(ex);
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
