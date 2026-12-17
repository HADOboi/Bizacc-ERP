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
    public partial class SalesReportView : Form
    {
        #region Constructor
        public SalesReportView()
        {
            InitializeComponent();
        }
        #endregion

        #region Button Find Function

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
        private void btnFindDepot_Click(object sender, EventArgs e)
        {
            if (txtbranch.Tag == null || txtbranch.Tag.ToString().Trim() == "")
            {
                AnimatedMsgBox.Show("Branch must be selected!");
                return;
            }
            else
            {
                string sql = "select id,Name,Code from TB_ADM_Branch where FK_Under =" + txtbranch.Tag + " and FK_BranchType =" + (int)ENMVBranchType.Depot + " order by Name asc ";
                DataTable dt = new DataTable();
                dt = DbHelper.FillData(sql);
                CommonSearchView frm = new CommonSearchView("Code", "Branch Name", dt);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDepot.Text = frm.sSelectedName;
                    txtDepot.Tag = frm.iSelectedID;
                }
            }
        }
        private void btnFindDeliveryMan_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Employee where FK_MVEmployeeTypeID=693 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtDeliveryMan.Text = frm.sSelectedName;
                txtDeliveryMan.Tag = frm.iSelectedID;
            }
        }
        private void btnFindFloor_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_RMS_Floor order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtFloor.Text = frm.sSelectedName;
                txtFloor.Tag = frm.iSelectedID;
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
                txtServiceProvider.Text = frm.sSelectedName;
                txtServiceProvider.Tag = frm.iSelectedID;
            }
        }

        #endregion

        #region Button Clear Funtion
        private void btnclearwaiter_Click(object sender, EventArgs e)
        {
            txtwaiter.Text = "";
            txtwaiter.Tag = "";
        }
        private void btnclearbranch_Click(object sender, EventArgs e)
        {
            txtbranch.Text = "";
            txtbranch.Tag = "";
            txtDepot.Text = "";
            txtDepot.Tag = "";
        }        
        private void button1_Click(object sender, EventArgs e)
        {
            txtkottype.Text = "";
            txtkottype.Tag = "";
        }
        private void btnClearDepot_Click(object sender, EventArgs e)
        {
            txtDepot.Text = "";
            txtDepot.Tag = "";
        }
        private void btnClearDeliveryMan_Click(object sender, EventArgs e)
        {
            txtDeliveryMan.Text = "";
            txtDeliveryMan.Tag = "";
        }
        private void btnClearFloor_Click(object sender, EventArgs e)
        {
            txtFloor.Text = "";
            txtFloor.Tag = "";
        }
        private void btnClearServiceProvider_Click(object sender, EventArgs e)
        {
            txtServiceProvider.Text = "";
            txtServiceProvider.Tag = "";
        }
        #endregion

        #region Form Events
        private void SalesReportView_Load(object sender, EventArgs e)
        {
            dtfrom.Value = DateTime.Today;
            dtto.Value = DateTime.Today.AddDays(1);
            dtto.Value = dtto.Value.AddMilliseconds(-001);
            txtwaiter.Text = "";
            txtwaiter.Tag = "";
            txtbranch.Text = "";
            txtbranch.Tag = "";
            txtkottype.Text = "";
            txtkottype.Tag = "";
            txtDepot.Text = "";
            txtDepot.Tag = "";
            txtDeliveryMan.Text = "";
            txtDeliveryMan.Tag = "";
            txtFloor.Tag = "";
            txtServiceProvider.Tag = "";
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
                    if (radSummary.Checked)
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Sp_RMSSalesReportSummary";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        SqlParameter paramDateFrom = new SqlParameter("FromDate", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("ToDate", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;
                        SqlParameter paramSalesMan = new SqlParameter("Waiter", SqlDbType.Int);
                        paramSalesMan.Value = txtwaiter.Tag.ToString() == "" ? 0 : txtwaiter.Tag.ToString().ToInt32();
                        SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                        paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                        SqlParameter paramKOTType = new SqlParameter("KOTType", SqlDbType.Int);
                        paramKOTType.Value = txtkottype.Tag.ToString().ToInt32();
                        SqlParameter paramDepot = new SqlParameter("Depot", SqlDbType.Int);
                        paramDepot.Value = txtDepot.Tag.ToString().ToInt32();
                        SqlParameter paramisBilled = new SqlParameter("isBilled", SqlDbType.Int);
                        paramisBilled.Value = chkbilled.Checked ? 1 : 0;
                        SqlParameter paramDeliveryman = new SqlParameter("Deliveryman", SqlDbType.Int);
                        paramDeliveryman.Value = txtDeliveryMan.Tag.ToString().ToInt32();
                        SqlParameter paramFloor = new SqlParameter("Floor", SqlDbType.Int);
                        paramFloor.Value = txtFloor.Tag.ToString().ToInt32();
                        SqlParameter paramServiceProviders = new SqlParameter("ServiceProviders", SqlDbType.Int);
                        paramServiceProviders.Value = txtServiceProvider.Tag.ToString().ToInt32();
                        SqlParameter paramComplimentary = new SqlParameter("Complimentary", SqlDbType.Int);
                        paramComplimentary.Value = (chkcomplimentary.Checked?1:0);

                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramSalesMan);
                        cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramKOTType);
                        cmd.Parameters.Add(paramDepot);
                        cmd.Parameters.Add(paramisBilled);
                        cmd.Parameters.Add(paramDeliveryman);
                        cmd.Parameters.Add(paramFloor);
                        cmd.Parameters.Add(paramServiceProviders);
                        cmd.Parameters.Add(paramComplimentary);

                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtSalesReport = new DataTable();
                        dad.Fill(dtSalesReport);
                        dtSalesReport.TableName = "dtSalesReport";
                        string sReportPath = Application.StartupPath + "\\RMS.Reports\\SalesReportSummary.rdlc";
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
                        ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Sales Report Summary");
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
                    else if(radDetail.Checked)
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "Sp_RMSSalesReportDetail";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        SqlParameter paramDateFrom = new SqlParameter("FromDate", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("ToDate", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;
                        SqlParameter paramSalesMan = new SqlParameter("Waiter", SqlDbType.Int);
                        paramSalesMan.Value = txtwaiter.Tag.ToString() == "" ? 0 : txtwaiter.Tag.ToString().ToInt32();
                        SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                        paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                        SqlParameter paramKOTType = new SqlParameter("KOTType", SqlDbType.Int);
                        paramKOTType.Value = txtkottype.Tag.ToString().ToInt32();
                        SqlParameter paramDepot = new SqlParameter("Depot", SqlDbType.Int);
                        paramDepot.Value = txtDepot.Tag.ToString().ToInt32();
                        SqlParameter paramisBilled = new SqlParameter("isBilled", SqlDbType.Int);
                        paramisBilled.Value = chkbilled.Checked ? 1 : 0;
                        SqlParameter paramDeliveryman = new SqlParameter("Deliveryman", SqlDbType.Int);
                        paramDeliveryman.Value = txtDeliveryMan.Tag.ToString().ToInt32();
                        SqlParameter paramFloor = new SqlParameter("Floor", SqlDbType.Int);
                        paramFloor.Value = txtFloor.Tag.ToString().ToInt32();
                        SqlParameter paramServiceProviders = new SqlParameter("ServiceProviders", SqlDbType.Int);
                        paramServiceProviders.Value = txtServiceProvider.Tag.ToString().ToInt32();
                        SqlParameter paramComplimentary = new SqlParameter("Complimentary", SqlDbType.Int);
                        paramComplimentary.Value = (chkcomplimentary.Checked ? 1 : 0);
                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramSalesMan);
                        cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramKOTType);
                        cmd.Parameters.Add(paramDepot);
                        cmd.Parameters.Add(paramisBilled);
                        cmd.Parameters.Add(paramDeliveryman);
                        cmd.Parameters.Add(paramFloor);
                        cmd.Parameters.Add(paramServiceProviders);
                        cmd.Parameters.Add(paramComplimentary);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtSalesReportDetail = new DataTable();
                        dad.Fill(dtSalesReportDetail);
                        dtSalesReportDetail.TableName = "dtSalesReportDetail";
                        string sReportPath = Application.StartupPath + "\\RMS.Reports\\SalesReportDetail.rdlc";
                        frmreportRdl frm = new frmreportRdl();
                        frm.Show();
                        frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                        frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                        frm.reportViewer1.LocalReport.DataSources.Clear();
                        ReportDataSource rds = new ReportDataSource(dtSalesReportDetail.TableName, dtSalesReportDetail);
                        frm.reportViewer1.LocalReport.DataSources.Add(rds);
                        ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                        frm.reportViewer1.LocalReport.SetParameters(parCompany);
                        ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                        frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                        ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Sales Report Detail");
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
                    else if (rbtConsolidated.Checked)
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SPRMS_SalesConsolidatedReport";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        SqlParameter paramDateFrom = new SqlParameter("FromDate", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("ToDate", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;
                        SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                        paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                        SqlParameter paramDepot = new SqlParameter("Depot", SqlDbType.Int);
                        paramDepot.Value = txtDepot.Tag.ToString().ToInt32();
                        SqlParameter paramisBilled = new SqlParameter("isBilled", SqlDbType.Int);
                        paramisBilled.Value = chkbilled.Checked ? 1 : 0;
                        SqlParameter paramComplimentary = new SqlParameter("Complimentary", SqlDbType.Int);
                        paramComplimentary.Value = (chkcomplimentary.Checked ? 1 : 0);
                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramDepot);
                        cmd.Parameters.Add(paramisBilled);
                        cmd.Parameters.Add(paramComplimentary);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtSalesConsolidatedReport = new DataTable();
                        dad.Fill(dtSalesConsolidatedReport);
                        dtSalesConsolidatedReport.TableName = "dtSalesConsolidatedReport";
                        string sReportPath = Application.StartupPath + "\\RMS.Reports\\SalesConsolidatedReport.rdlc";
                        frmreportRdl frm = new frmreportRdl();
                        frm.Show();
                        frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                        frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                        frm.reportViewer1.LocalReport.DataSources.Clear();
                        ReportDataSource rds = new ReportDataSource(dtSalesConsolidatedReport.TableName, dtSalesConsolidatedReport);
                        frm.reportViewer1.LocalReport.DataSources.Add(rds);
                        ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                        frm.reportViewer1.LocalReport.SetParameters(parCompany);
                        ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                        frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                        ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Sales Consolidated Report");
                        frm.reportViewer1.LocalReport.SetParameters(parReportCaption);
                        ReportParameter parAmountFormat = new ReportParameter("AmountFormat", Common.ReportAmountFormat);
                        frm.reportViewer1.LocalReport.SetParameters(parAmountFormat);
                        ReportParameter parQtyFormat = new ReportParameter("QtyFormat", Common.ReportQtyFormat);
                        frm.reportViewer1.LocalReport.SetParameters(parQtyFormat);
                        frm.reportViewer1.RefreshReport();
                    }
                    else if (rbtHourly.Checked)
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandText = "SpRMS_SalesHourlyReport";
                        cmd.CommandTimeout = 0;
                        cmd.Connection = conn;
                        SqlParameter paramDateFrom = new SqlParameter("FromDate", SqlDbType.DateTime);
                        paramDateFrom.Value = dtfrom.Value;
                        SqlParameter paramDateTo = new SqlParameter("ToDate", SqlDbType.DateTime);
                        paramDateTo.Value = dtto.Value;
                        SqlParameter paramSalesMan = new SqlParameter("Waiter", SqlDbType.Int);
                        paramSalesMan.Value = txtwaiter.Tag.ToString() == "" ? 0 : txtwaiter.Tag.ToString().ToInt32();
                        SqlParameter paramBranch = new SqlParameter("Branch", SqlDbType.Int);
                        paramBranch.Value = txtbranch.Tag.ToString().ToInt32();
                        SqlParameter paramKOTType = new SqlParameter("KOTType", SqlDbType.Int);
                        paramKOTType.Value = txtkottype.Tag.ToString().ToInt32();
                        SqlParameter paramDepot = new SqlParameter("Depot", SqlDbType.Int);
                        paramDepot.Value = txtDepot.Tag.ToString().ToInt32();
                        SqlParameter paramisBilled = new SqlParameter("isBilled", SqlDbType.Int);
                        paramisBilled.Value = chkbilled.Checked ? 1 : 0;
                        SqlParameter paramDeliveryman = new SqlParameter("Deliveryman", SqlDbType.Int);
                        paramDeliveryman.Value = txtDeliveryMan.Tag.ToString().ToInt32();
                        SqlParameter paramFloor = new SqlParameter("Floor", SqlDbType.Int);
                        paramFloor.Value = txtFloor.Tag.ToString().ToInt32();
                        SqlParameter paramServiceProviders = new SqlParameter("ServiceProviders", SqlDbType.Int);
                        paramServiceProviders.Value = txtServiceProvider.Tag.ToString().ToInt32();
                        SqlParameter paramComplimentary = new SqlParameter("Complimentary", SqlDbType.Int);
                        paramComplimentary.Value = (chkcomplimentary.Checked ? 1 : 0);
                        cmd.Parameters.Add(paramDateFrom);
                        cmd.Parameters.Add(paramDateTo);
                        cmd.Parameters.Add(paramSalesMan);
                        cmd.Parameters.Add(paramBranch);
                        cmd.Parameters.Add(paramKOTType);
                        cmd.Parameters.Add(paramDepot);
                        cmd.Parameters.Add(paramisBilled);
                        cmd.Parameters.Add(paramDeliveryman);
                        cmd.Parameters.Add(paramFloor);
                        cmd.Parameters.Add(paramServiceProviders);
                        cmd.Parameters.Add(paramComplimentary);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        DataTable dtSalesReportDetail = new DataTable();
                        dad.Fill(dtSalesReportDetail);
                        dtSalesReportDetail.TableName = "dtSalesHourlyReport";
                        string sReportPath = Application.StartupPath + "\\RMS.Reports\\SalesHourlyReport.rdlc";
                        frmreportRdl frm = new frmreportRdl();
                        frm.Show();
                        frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                        frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                        frm.reportViewer1.LocalReport.EnableHyperlinks = true;
                        frm.reportViewer1.LocalReport.DataSources.Clear();
                        ReportDataSource rds = new ReportDataSource(dtSalesReportDetail.TableName, dtSalesReportDetail);
                        frm.reportViewer1.LocalReport.DataSources.Add(rds);
                        ReportParameter parCompany = new ReportParameter("Company", Common.sCompanyName);
                        frm.reportViewer1.LocalReport.SetParameters(parCompany);
                        ReportParameter parCompanyAddress = new ReportParameter("CompanyAddress", Common.sAddress1.Trim() == "" ? "--" : Common.sAddress1);
                        frm.reportViewer1.LocalReport.SetParameters(parCompanyAddress);
                        ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Sales Hourly Report");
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

        private void rbtConsolidated_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtConsolidated.Checked)
            {
                btnFindWaiter.Enabled = false;
                txtwaiter.Clear(); txtwaiter.Tag = "";
                btnKottype.Enabled = false;
                txtkottype.Clear(); txtkottype.Tag = "";
                txtDeliveryMan.Clear(); txtDeliveryMan.Tag = "";
                txtFloor.Clear(); txtFloor.Tag = "";
                txtServiceProvider.Clear(); txtServiceProvider.Tag = "";
                btnFindDeliveryMan.Enabled = false;
                btnFindFloor.Enabled = false;
                btnFindServiceProvider.Enabled = false;
            }
            else
            {
                btnFindWaiter.Enabled = true;
                btnKottype.Enabled = true;
                btnFindDeliveryMan.Enabled = true;
                btnFindFloor.Enabled = true;
                btnFindServiceProvider.Enabled = true;
            }
        }



        #endregion

        private void checkBoxTouch1_CheckedChanged(object sender, EventArgs e)
        {
            if(chktime.Checked)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
