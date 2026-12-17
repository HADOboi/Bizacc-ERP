using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using System.Data.SqlClient;
using System.Media;

namespace RMS.Forms
{
    public partial class ProductNotFoundInfo : FormBase
    {
        public ProductNotFoundInfo()
        {
            InitializeComponent();
            lblProductNotFound.Text = "Product Not Found!";
            lblPressESC.Text = "ESC to Exit";
            try
            {
                SoundPlayer snd = new SoundPlayer(Properties.Resources.notfound);
                snd.Load();
                snd.Play();
            }
            catch (Exception ex)
            {

            }
        }
        private void btnESC_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ProductNotFoundInfo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }
        }
    }
}
