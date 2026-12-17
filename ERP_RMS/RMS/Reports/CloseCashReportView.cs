using RMS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Forms;
using Microsoft.Reporting.WinForms;

namespace RMS.Reports
{
    public partial class CloseCashReportView : Form
    {
        DataTable dtCloseCashHDR;
        public CloseCashReportView()
        {
            InitializeComponent();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if(txtbranch.Tag.ToString().Trim()=="")
            {
                AnimatedMsgBox.Show("Branch must be selected!");
                return;
            }
            using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "SP_RMSReport";
                    cmd.CommandTimeout = 0;
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlParameter paramDateFrom = new SqlParameter("DateFrom", SqlDbType.DateTime);
                    paramDateFrom.Value = dtfrom.Value;
                    SqlParameter paramDateTo = new SqlParameter("DateTo", SqlDbType.DateTime);
                    paramDateTo.Value = dtto.Value;
                    SqlParameter paramSalesMan = new SqlParameter("SalesMan", SqlDbType.Int);
                    paramSalesMan.Value = txtwaiter.Tag.ToString().Trim() == "" ? 0 : txtwaiter.Tag.ToString().ToInt32();
                    SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                    paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                    cmd.Parameters.Add(paramDateFrom);
                    cmd.Parameters.Add(paramDateTo);
                    cmd.Parameters.Add(paramSalesMan);
                    cmd.Parameters.Add(paramBranch);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    dtCloseCashHDR = new DataTable();
                    dad.Fill(dtCloseCashHDR);
                    dtCloseCashHDR.TableName = "dtCloseCashHDR";
                    string sReportPath = Application.StartupPath + "\\RMS.Reports\\RMSReport.rdlc";
                    frmreportRdl frm = new frmreportRdl();
                    frm.Show();
                    frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                    frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                    frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                    frm.reportViewer1.LocalReport.DataSources.Clear();
                    ReportDataSource rds = new ReportDataSource(dtCloseCashHDR.TableName, dtCloseCashHDR);
                    frm.reportViewer1.LocalReport.DataSources.Add(rds);
                    ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                    frm.reportViewer1.LocalReport.SetParameters(parCompany);
                    ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim()==""?"--":Common.sAddress1);
                    frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                    ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Close Cash Report");
                    frm.reportViewer1.LocalReport.SetParameters(parReportCaption);
                    ReportParameter parAmountFormat = new ReportParameter("AmountFormat", Common.ReportAmountFormat);
                    frm.reportViewer1.LocalReport.SetParameters(parAmountFormat);
                    ReportParameter parFromDate = new ReportParameter("DateFrom", dtfrom.Value.ToShortDateString());
                    frm.reportViewer1.LocalReport.SetParameters(parFromDate);
                    ReportParameter parToDate = new ReportParameter("DateTo", dtto.Value.ToShortDateString());
                    frm.reportViewer1.LocalReport.SetParameters(parToDate);
                    ReportParameter parQtyFormat = new ReportParameter("QtyFormat", Common.ReportQtyFormat);
                    frm.reportViewer1.LocalReport.SetParameters(parQtyFormat);
                    frm.reportViewer1.RefreshReport();

                }
                catch(Exception ex)
                {
                    AnimatedMsgBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btnFindWaiter_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Employee where FK_MVEmployeeTypeID=686 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtwaiter.Text = frm.sSelectedName;
                txtwaiter.Tag = frm.iSelectedID;
            }
        }

        private void btnbranchsearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name,Code from TB_ADM_Branch where FK_BranchType!=" + (int)ENMVBranchType.Depot + " order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("Code", "Branch Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtbranch.Text = frm.sSelectedName;
                txtbranch.Tag = frm.iSelectedID;
            }
        }

        private void btnclearwaiter_Click(object sender, EventArgs e)
        {
            txtwaiter.Text = "";
            txtwaiter.Tag = "";

        }

        private void btnclearbranch_Click(object sender, EventArgs e)
        {
            txtbranch.Text = "";
            txtbranch.Tag = "";
        }

        private void CloseCashReportView_Load(object sender, EventArgs e)
        {
            dtfrom.Value = DateTime.Today;
            dtto.Value = DateTime.Today.AddDays(1);
            dtto.Value = dtto.Value.AddMilliseconds(-001);
            txtwaiter.Text = "";
            txtwaiter.Tag = "";
            txtbranch.Text = "";
            txtbranch.Tag = "";
            //dtfrom.Value = DateTime.Now;
            //dtto.Value = DateTime.Now;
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
