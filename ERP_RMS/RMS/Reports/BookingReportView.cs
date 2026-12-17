using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RMS.Forms;

namespace RMS.Reports
{
    public partial class BookingReportView : Form
    {
        public BookingReportView()
        {
            InitializeComponent();
        }

        private void BookingReportView_Load(object sender, EventArgs e)
        {
            lbltablename.Tag = "";
            lbltablename.Text = "";
            //dtfrom.Value = DateTime.Now;
            //dtto.Value = DateTime.Now;
            dtfrom.Value = DateTime.Today;
            dtto.Value = DateTime.Today.AddDays(1);
            dtto.Value = dtto.Value.AddMilliseconds(-001);
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            string sql = @"select bk.id,bk.VoucherNo,bk.VoucherDate,bk.CustomerName,bk.Mobile,bk.Email,bk.BookingDate,bk.NoofGuests,bk.Status
                , tb.Name as TableName from TB_RMS_Booking bk
                 inner join TB_RMS_Table tb on bk.FK_TableID = tb.id";
            sql += " where convert(date,bk.VoucherDate) between '" + dtfrom.Value.ToString("yyyyMMdd") + "' and '" + dtto.Value.ToString("yyyyMMdd") + "'";
            if(radActive.Checked)
            {
                sql += " and bk.Status=1";
            }
            else if(radInActive.Checked)
            {
                sql += " and bk.Status=0";
            }
            if(lbltablename.Text!="")
            {
                sql += " and bk.FK_TableID=" + lbltablename.Tag.ToString().ToInt32();
            }
            DataTable dtBooking = new DataTable();
            dtBooking= DbHelper.FillData(sql);
            dtBooking.TableName = "dtbooking";
            string sReportPath = Application.StartupPath + "\\RMS.Reports\\BookingReport.rdlc";
            frmreportRdl frm = new frmreportRdl();
            frm.Show();
            frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
            frm.reportViewer1.LocalReport.ReportPath = sReportPath;
            frm.reportViewer1.LocalReport.EnableHyperlinks = true;
            frm.reportViewer1.LocalReport.DataSources.Clear();
            ReportDataSource rds = new ReportDataSource(dtBooking.TableName, dtBooking);
            frm.reportViewer1.LocalReport.DataSources.Add(rds);
            ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
            frm.reportViewer1.LocalReport.SetParameters(parCompany);
            ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
            frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
            ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Booking Report");
            frm.reportViewer1.LocalReport.SetParameters(parReportCaption);
            ReportParameter parFromDate = new ReportParameter("DateFrom", dtfrom.Value.ToShortDateString());
            frm.reportViewer1.LocalReport.SetParameters(parFromDate);
            ReportParameter parToDate = new ReportParameter("DateTo", dtto.Value.ToShortDateString());
            frm.reportViewer1.LocalReport.SetParameters(parToDate);
            frm.reportViewer1.RefreshReport();

        }

        private void skyPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btncleartable_Click(object sender, EventArgs e)
        {
            lbltablename.Tag = "";
            lbltablename.Text = "";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_RMS_Table order by id asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lbltablename.Text = frm.sSelectedName;
                lbltablename.Tag = frm.iSelectedID;
            }
        }

        private void chktime_CheckedChanged(object sender, EventArgs e)
        {
            if (chktime.Checked)
            {
                dtfrom.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
                dtto.CustomFormat = "dd/MMM/yyyy hh:mm:ss tt";
            }
            else
            {
                dtfrom.CustomFormat = "dd/MMM/yyyy";
                dtto.CustomFormat = "dd/MMM/yyyy";
            }
        }
    }
}
