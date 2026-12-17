using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using RMS.Controls;
using RMS.Forms;
namespace RMS.Reports
{
    public partial class frmFastMovingItemReport : Form
    {
        public frmFastMovingItemReport()
        {
            InitializeComponent();
        }

        #region Button Find Function
        private void btnFindGroup_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_ProductGroup order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtGroup.Text = frm.sSelectedName;
                txtGroup.Tag = frm.iSelectedID;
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
        private void btnKottype_Click(object sender, EventArgs e)
        {
            string sql = " select id, Name from TB_ADM_MasterValue where FK_MasterTypeID =" + (int)ENMasterTypeT4.KOTType;
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtkottype.Text = frm.sSelectedName;
                txtkottype.Tag = frm.iSelectedID;
            }
        }        
        private void btnFindServiceProvider_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Party where ServiceProvider = 1 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnClearServiceProvider.Text = frm.sSelectedName;
                btnClearServiceProvider.Tag = frm.iSelectedID;
            }
        }
        #endregion

        #region Button Clear Funtion        
        private void btnClearGroup_Click(object sender, EventArgs e)
        {
            txtGroup.Clear();
            txtGroup.Tag = 0;
        }        
        private void btnclearbranch_Click(object sender, EventArgs e)
        {
            txtbranch.Text = "";
            txtbranch.Tag = "";
        }        
        private void button1_Click(object sender, EventArgs e)
        {
            txtkottype.Text = "";
            txtkottype.Tag = "";
        }                
        #endregion


        private void SalesReportView_Load(object sender, EventArgs e)
        {
            dtfrom.Value = DateTime.Today;
            dtto.Value = DateTime.Today.AddDays(1);
            dtto.Value = dtto.Value.AddMilliseconds(-001);
            txtbranch.Text = "";
            txtbranch.Tag = "";
            txtkottype.Text = "";
            txtkottype.Tag = "";
            txtServiceProvider.Tag = "";
            txtGroup.Tag = "";

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (txtbranch.Tag==null || txtbranch.Tag.ToString().Trim() == "")
            {
                AnimatedMsgBox.Show("Branch must be selected!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "SpRMS_FastMovingItemReport";
                    cmd.CommandTimeout = 0;
                    cmd.Connection = conn;
                    SqlParameter paramDateFrom = new SqlParameter("FromDate", SqlDbType.DateTime);
                    paramDateFrom.Value = dtfrom.Value;
                    SqlParameter paramDateTo = new SqlParameter("ToDate", SqlDbType.DateTime);
                    paramDateTo.Value = dtto.Value;
                    SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                    paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                    SqlParameter paramKOTType = new SqlParameter("KOTType", SqlDbType.Int);
                    paramKOTType.Value = txtkottype.Tag.ToString().ToInt32();
                    //SqlParameter paramServiceProviders = new SqlParameter("ServiceProviders", SqlDbType.Int);
                    //paramServiceProviders.Value = txtServiceProvider.Tag.ToString().ToInt32();
                    SqlParameter paramGroupID = new SqlParameter("GroupID", SqlDbType.Int);
                    paramGroupID.Value = txtGroup.Tag.ToString().ToInt32();
                    cmd.Parameters.Add(paramDateFrom);
                    cmd.Parameters.Add(paramDateTo);
                    cmd.Parameters.Add(paramBranch);
                    cmd.Parameters.Add(paramKOTType);
                    //cmd.Parameters.Add(paramServiceProviders);
                    cmd.Parameters.Add(paramGroupID);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    DataTable dtSalesReport = new DataTable();
                    dad.Fill(dtSalesReport);
                    dtSalesReport.TableName = "dtFastMovingItemReport";
                    string sReportPath = Application.StartupPath + "\\RMS.Reports\\FastMovingItemReport.rdlc";
                    frmreportRdl frm = new frmreportRdl();
                    frm.Show();
                    frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                    frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                    frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                    frm.reportViewer1.LocalReport.DataSources.Clear();
                    ReportDataSource rds = new ReportDataSource(dtSalesReport.TableName, dtSalesReport);
                    frm.reportViewer1.LocalReport.DataSources.Add(rds);
                    ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                    frm.reportViewer1.LocalReport.SetParameters(parCompany);
                    ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                    frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                    ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Fast Moving Item Report");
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
                catch (Exception ex)
                {
                    AnimatedMsgBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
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
