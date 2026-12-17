using atACC.Common;
using atACC.CommonExtensions;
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
using atACCFramework.BaseClasses;

namespace atACC.Common
{
    public partial class SecondDisplayView : FormBase
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImportAttribute("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImportAttribute("user32.dll")]
        public static extern bool ReleaseCapture();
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
            if (GlobalFunctions._oemData.POSLogo != null)
            {
                picLogo.Image = ANIHelper.byteArrayToImage(GlobalFunctions._oemData.POSLogo);
                picLogo.Visible = true;
            }
           
        }
        public void ApplyFormat()
        {
            if (GlobalFunctions.sSecondDispNumberFormat != "")
            {
                colFreeQty.DefaultCellStyle.Format = GlobalFunctions.sSecondDispQtyFormat;
                colQty.DefaultCellStyle.Format = GlobalFunctions.sSecondDispQtyFormat;
                colRate.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                colNetAmount.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                colCGST.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                colSGST.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                colIGST.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                colVAT.DefaultCellStyle.Format = GlobalFunctions.sSecondDispNumberFormat;
                lblBillAmount.Format = GlobalFunctions.sSecondDispNumberFormat;
                lblgrossamount.Format = GlobalFunctions.sSecondDispNumberFormat;
                lblTotalTax.Format = GlobalFunctions.sSecondDispNumberFormat;
                lbltotdiscount.Format = GlobalFunctions.sSecondDispNumberFormat;
                lbltotqty.Format = GlobalFunctions.sSecondDispQtyFormat;   
            }
            colFreeQty.Visible = GlobalFunctions.blnFreeIssues;
            colUnit.Visible = GlobalFunctions.blnUnit;
            pnlheader.BackColor = Color.FromArgb(29, 48, 65);
            colCGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colSGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colIGST.Visible = GlobalFunctions.blnCGSTColumnInPOS && GlobalFunctions.blnGST;
            colVAT.Visible = GlobalFunctions.blnVATColumnInPOS && GlobalFunctions.blnVAT;
        }
        public void BindGrid()
        {
            if (GlobalFunctions.entPOSDtls == null) { return; }
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = null;
            bindgrd.DataSource = null;
            bindgrd.DataSource = GlobalFunctions.entPOSDtls;
            dgItems.DataSource = bindgrd;
            dgItems.Refresh();
            lblgrossamount.Value = GlobalFunctions.entPOSDtls.Sum(x=>x.GrossAmount).ToDecimal();
            lblBillAmount.Value = GlobalFunctions.dcmCurrentBillAmount;
            lbltotqty.Value = GlobalFunctions.entPOSDtls.Sum(x => x.Qty ?? 0 + x.FreeQty ?? 0 );
            lbltotdiscount.Value = GlobalFunctions.entPOSDtls.Sum(X => X.AddnlDiscount ?? 0 + X.SpcialDiscount ?? 0 + X.SlabDiscount ?? 0);
            lblTotalTax.Value= GlobalFunctions.entPOSDtls.Sum(X => X.CGSTAmount ?? 0 + X.SGSTAmount ?? 0 + X.IGSTAmount ?? 0
            + X.VATAmount ?? 0
            );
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
            splitContainer1.SplitterDistance = Properties.Settings.Default.SplitterDistance;
        }
        private void SaveSettings()
        {
            Properties.Settings.Default.SplitterDistance = splitContainer1.SplitterDistance;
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
            ShowImages();
        }
        private void ShowImages()
        {
            if (!Directory.Exists(Application.StartupPath + "\\Images")) { return; }

            new Thread(() =>
            {
                Thread.CurrentThread.IsBackground = true;
                string spath = Application.StartupPath + "\\Images";
                while (true)
                {
                    string[] files = Directory.GetFiles(spath);
                    foreach (string s in files)
                    {
                        Image img = Image.FromFile(s);
                        picimage.BackgroundImage = img;
                        Thread.Sleep(3000);
                    }
                }

            }).Start();
           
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
    }
}
