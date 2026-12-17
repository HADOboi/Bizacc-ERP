using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Globalization;

namespace RMS
{
    public partial class frmreportRdl : Form
    {
        public frmreportRdl()
        {
            InitializeComponent();
        }

        private void frmreport_Load(object sender, EventArgs e)
        {




            this.reportViewer1.RefreshReport();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {

               
                System.Drawing.Printing.PrinterSettings sett = new System.Drawing.Printing.PrinterSettings();
                sett.DefaultPageSettings.Landscape = false;
                try
                {
                    sett.PrinterName = "";
                }
                catch
                {

                }
                reportViewer1.PrintDialog(sett);
                //rptdoc.PrintToPrinter(sett, sett.DefaultPageSettings, false);
               // rptdoc.Close();
               // rptdoc.Dispose();
            }
            catch
            {

            }
        }
    }
}
