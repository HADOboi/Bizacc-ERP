using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
namespace RMS.Controls
{
    public partial class ImageViewer : Form
    {
        public ImageViewer()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOriginal_Click(object sender, EventArgs e)
        {
            picImage.BackgroundImageLayout = ImageLayout.None;
        }

        private void btnStretch_Click(object sender, EventArgs e)
        {
            picImage.BackgroundImageLayout = ImageLayout.Stretch;
        }

        private void btnTile_Click(object sender, EventArgs e)
        {
            picImage.BackgroundImageLayout = ImageLayout.Tile ;
        }

        private void btnCenter_Click(object sender, EventArgs e)
        {
            picImage.BackgroundImageLayout = ImageLayout.Center;
        }

        private void btnZoom_Click(object sender, EventArgs e)
        {
            picImage.BackgroundImageLayout = ImageLayout.Zoom;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog svDlg = new SaveFileDialog();
                svDlg.Filter = "Bitmap Image (*.bmp)|*.bmp|Gif Image (.gif)|*.gif|JPEG(.jpeg)|*.jpg|Png Image (.png)|*.png|Tiff Image (.tiff)|*.tiff|Wmf Image (.wmf)|*.wmf";
                if (svDlg.ShowDialog() == DialogResult.OK)
                {
                    picImage.BackgroundImage.Save(svDlg.FileName);
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}
