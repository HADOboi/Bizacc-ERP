using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonMessages;
using CrystalDecisions.CrystalReports.Engine;
using System.Drawing.Printing;
using atACCFramework.BaseClasses;
namespace atACC.Common
{
    public partial class frmreport : BFormBase
    {
        public ReportDocument rptdoc { get; set; }
        public frmreport()
        {
            InitializeComponent();
        }
        
        private void frmreport_Load(object sender, EventArgs e)
        {
          
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                ReportDocument rptdoc = crystalReportViewer1.ReportSource as ReportDocument;
                System.Drawing.Printing.PrinterSettings sett = new System.Drawing.Printing.PrinterSettings();
                sett.DefaultPageSettings.Landscape = false;
                try
                {
                    sett.PrinterName = rptdoc.PrintOptions.PrinterName;
                }
                catch
                {

                }

                rptdoc.PrintToPrinter(sett, sett.DefaultPageSettings, false);
               // rptdoc.Close();
               // rptdoc.Dispose();
            }
            catch
            {

            }
        }

        private void frmreport_Shown(object sender, EventArgs e)
        {
            crystalReportViewer1.ReportSource = rptdoc;
            crystalReportViewer1.Refresh();
            crystalReportViewer1.Show();
        }
    }
}
