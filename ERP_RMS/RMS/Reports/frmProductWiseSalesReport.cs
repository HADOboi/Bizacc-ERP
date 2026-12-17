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
    public partial class frmProductWiseSalesReport : Form
    {
        #region Constructor
        public frmProductWiseSalesReport()
        {
            InitializeComponent();
        }
        #endregion

        #region Button Find Function

        private void btnFindProduct_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Product where MenuItem = 1 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtProduct.Text = frm.sSelectedName;
                txtProduct.Tag = frm.iSelectedID;
            }
        }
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
                btnClearServiceProvider.Text = frm.sSelectedName;
                btnClearServiceProvider.Tag = frm.iSelectedID;
            }
        }

        #endregion

        #region Button Clear Funtion
        private void btnClearProduct_Click(object sender, EventArgs e)
        {
            txtProduct.Clear();
            txtProduct.Tag = 0;
        }
        private void btnClearGroup_Click(object sender, EventArgs e)
        {
            txtGroup.Clear();
            txtGroup.Tag = 0;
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
            txtDeliveryMan.Tag = "";
            txtFloor.Tag = "";
            txtServiceProvider.Tag = "";
            txtProduct.Tag = "";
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
            if (!chkbilled.Checked && !chkPendingOrder.Checked && !chkCancelled.Checked)
            {
                AnimatedMsgBox.Show("Atleast one option must be selected!");
                return;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = "SpRMS_ProductWiseSalesReport";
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
                    SqlParameter paramIsPending = new SqlParameter("IsPending", SqlDbType.Int);
                    paramIsPending.Value = chkPendingOrder.Checked ? 1 : 0;
                    SqlParameter paramIsCancelled = new SqlParameter("IsCancelled", SqlDbType.Int);
                    paramIsCancelled.Value = chkCancelled.Checked ? 1 : 0; 
                    SqlParameter paramDeliveryman = new SqlParameter("Deliveryman", SqlDbType.Int);
                    paramDeliveryman.Value = txtDeliveryMan.Tag.ToString().ToInt32();
                    SqlParameter paramFloor = new SqlParameter("Floor", SqlDbType.Int);
                    paramFloor.Value = txtFloor.Tag.ToString().ToInt32();
                    SqlParameter paramServiceProviders = new SqlParameter("ServiceProviders", SqlDbType.Int);
                    paramServiceProviders.Value = txtServiceProvider.Tag.ToString().ToInt32();
                    SqlParameter paramProductId = new SqlParameter("ProductId", SqlDbType.Int);
                    paramProductId.Value = txtProduct.Tag.ToString().ToInt32();
                    SqlParameter paramGroupID = new SqlParameter("GroupID", SqlDbType.Int);
                    paramGroupID.Value = txtGroup.Tag.ToString().ToInt32();
                    cmd.Parameters.Add(paramDateFrom);
                    cmd.Parameters.Add(paramDateTo);
                    cmd.Parameters.Add(paramSalesMan);
                    cmd.Parameters.Add(paramBranch);
                    cmd.Parameters.Add(paramKOTType);
                    cmd.Parameters.Add(paramDepot);
                    cmd.Parameters.Add(paramisBilled);
                    cmd.Parameters.Add(paramIsPending);
                    cmd.Parameters.Add(paramIsCancelled);
                    cmd.Parameters.Add(paramDeliveryman);
                    cmd.Parameters.Add(paramFloor);
                    cmd.Parameters.Add(paramServiceProviders);
                    cmd.Parameters.Add(paramProductId);
                    cmd.Parameters.Add(paramGroupID);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    DataTable dtSalesReport = new DataTable();
                    dad.Fill(dtSalesReport);
                    dtSalesReport.TableName = "dtProductWiseSalesReport";
                    string sReportPath = Application.StartupPath + "\\RMS.Reports\\ProductWiseSalesReport.rdlc";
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
                    ReportParameter parReportCaption = new ReportParameter("ReportCaption", "RMS Product Wise Sales Report");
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
        #endregion
    }
}
