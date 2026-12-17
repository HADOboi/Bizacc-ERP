using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class SecondDisplayView : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();
        int counter = 0;
        string[] images;
        public SecondDisplayView()
        {
            InitializeComponent();
            Screen[] _screens = Screen.AllScreens;
            if (_screens.Length > 1)
            {
                this.WindowState = FormWindowState.Normal;
                this.Location = _screens[1].WorkingArea.Location;
                this.WindowState = FormWindowState.Maximized;
            }
        }
        public void BindGrid()
        {
            if (Common.dtItems == null) { return; }
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = null;
            bindgrd.DataSource = null;
            bindgrd.DataSource = Common.dtItems;
            dgItems.DataSource = bindgrd;
            dgItems.Refresh();
            lblgrossamount.Text = Common.dtItems.AsEnumerable()
                .Where(x=>x.RowState!=DataRowState.Deleted)
                .Sum(x => x["Qty"].ToString().ToDecimal() * x["Rate"].ToString().ToDecimal()).ToString("0.00");
            lblBillAmount.Text = Common.dcmCurrentBillAmount.ToString("0.00");
            lbltotqty.Text = Common.dtItems.AsEnumerable()
                .Where(x => x.RowState != DataRowState.Deleted)
                .Sum(x => x["Qty"].ToString().ToDecimal()).ToString("0.00");
            lbltotdiscount.Text = Common.dtItems.AsEnumerable()
                .Where(x => x.RowState != DataRowState.Deleted)
                .Sum(x => x["AddnlDiscount"].ToString().ToDecimal()
                + x["SlabDiscount"].ToString().ToDecimal()).ToString("0.00");

            //lblPaymentAmount.Text = Common.dcmCurrentPaymentAmount.ToString("0.00");
            //lblBalanceAmount.Text = Common.dcmCurrentPaymentAmount.ToString("0.00");
        }
        private void ReloadSettings()
        {
            colpcode.Width = Properties.Settings.Default.DispCodeWidth;
            colpname.Width = Properties.Settings.Default.DispNameWidth;
            colQty.Width = Properties.Settings.Default.DispQtyWidth;
            colRate.Width = Properties.Settings.Default.DispRateWidth;
            colNetAmount.Width = Properties.Settings.Default.DispAmountWidth;
            colUnit.Width = Properties.Settings.Default.DispUnitWidth;
            colFreeQty.Width = Properties.Settings.Default.DispFqtyWidth;
            splitContainer1.SplitterDistance = Properties.Settings.Default.SplitterDistanceSecond;
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.SplitterDistanceSecond = splitContainer1.SplitterDistance;
            Properties.Settings.Default.DispCodeWidth = colpcode.Width;
            Properties.Settings.Default.DispNameWidth = colpname.Width;
            Properties.Settings.Default.DispQtyWidth = colQty.Width;
            Properties.Settings.Default.DispRateWidth = colRate.Width;
            Properties.Settings.Default.DispAmountWidth = colNetAmount.Width;
            Properties.Settings.Default.DispUnitWidth = colUnit.Width;
            Properties.Settings.Default.DispFqtyWidth = colFreeQty.Width;
            Properties.Settings.Default.Save();
        }
        private void SecondDisplayView_Load(object sender, EventArgs e)
        {
            ReloadSettings();
            counter = 0;
            string spath = Application.StartupPath + "\\Images";
            if(!Directory.Exists(spath))
            {
                Directory.CreateDirectory(spath);
            }
            images = Directory.GetFiles(spath);
            timer1.Enabled = true;
            timer2.Enabled = true;
        }
        private void ShowImages()
        {
            //if (!Directory.Exists(Application.StartupPath + "\\Images")) { return; }

            //new Thread(() =>
            //{
            //    Thread.CurrentThread.IsBackground = true;
            //    string spath = Application.StartupPath + "\\Images";
            //    while (true)
            //    {
            //        string[] files = Directory.GetFiles(spath);
            //        foreach (string s in files)
            //        {
            //            picimage.Load(s);
            //            Thread.Sleep(3000);
                        
            //        }
            //    }

            //}).Start();
           
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblcurrentdatetime.Text = DateTime.Now.ToString();
            BindGrid();
           
        }

        private void skyPanel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void skyPanel1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SecondDisplayView_FormClosing(object sender, FormClosingEventArgs e)
        {
             SaveSettings();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (images == null) { return; }
            counter++;
            if (images.Length > 0)
            {
                if (counter > images.Length - 1)
                {
                    counter = 0;
                }
                // picimage.BackgroundImage = images[counter];
                 picimage.Load(images[counter]);
            }
        }
    }
}
