using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.UserControls;
using atACC.CRM.ORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;
using atACC.CRM.UI;
using atACC.CRM.Masters.Forms;
using atACC.CRM.Masters;

namespace atACC.CRM.Reports
{
    public partial class frmSalesEstimationReport : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmSalesEstimationReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entSalesEstimationHDR = dbCRM.SalesEstimations.Select(x => new { VoucherNo = x.VoucherNo, Customer = x.TB_CRM_DealHDR.DealOwner, Comments = x.Comments }).ToList();

            txtVoucherNo.LoadSuggest(entSalesEstimationHDR, "VoucherNo");
            txtCustomer.LoadSuggest(entSalesEstimationHDR.Where(x => x.Customer != null).ToList(), "Customer");
            txtComments.LoadSuggest(entSalesEstimationHDR.Where(x => x.Comments != null).ToList(), "Comments");

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region ProductGroup
            List<ProductGroup> entProductGroups = dbCRM.ProductGroups.ToList();
            ProductGroup entProductGroup = new ProductGroup();
            entProductGroup.id = 0;
            entProductGroup.Name = MessageKeys.MsgAll;
            entProductGroups.Add(entProductGroup);
            cmbProductGroup.DataSource = entProductGroups.OrderBy(x => x.id).ToList();
            cmbProductGroup.DisplayMember = "Name";
            cmbProductGroup.ValueMember = "id";
            cmbProductGroup.SelectedIndex = -1;
            #endregion
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDeatil.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (txtDealVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealVoucher + " = " + txtDealVoucher.Text) : sFilterCriteria;
            sFilterCriteria = (txtVoucherNo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNo.Text) : sFilterCriteria;
            sFilterCriteria = (txtCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + txtCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtComments.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgComments + " = " + txtComments.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            if (rbtDeatil.Checked)
            {
                sFilterCriteria = (txtProduct.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
                sFilterCriteria = (cmbProductGroup.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria; 
            }
        }
        #endregion

        #region Form Events
        private void frmSalesEstimationReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtSummary.Checked = true;
            lblProductName.Enabled = lblProductGroup.Enabled = cmbProductGroup.Enabled = txtProduct.Enabled = false;
        }
        private void rbtSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtSummary.Checked)
            {
                lblProductName.Enabled = lblProductGroup.Enabled = cmbProductGroup.Enabled = txtProduct.Enabled = false;
                cmbProductGroup.SelectedIndex = -1;
            }
            else
            {
                lblProductName.Enabled = lblProductGroup.Enabled = cmbProductGroup.Enabled = txtProduct.Enabled = true;
                cmbProductGroup.SelectedValue = 0;
            }
        }
        private void txtDealVoucher_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucher.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucher.Tag = frm.SelectedDealID;
                    txtDealVoucher.Text = frm.SelectedVoucherNo;
                    e.Handled = true;
                }
                else
                {
                    txtDealVoucher.Text = string.Empty;
                    txtDealVoucher.Tag = null;
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProduct.Tag = frm.selectedProductID;
                    txtProduct.Text = frm.selectedProductName;
                    txtProduct.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtProduct.Text = string.Empty;
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmSalesEstimationReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptSalesEstimationReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgSalesEstimation;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgSalesEstimation + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text)); 
                    sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text));
                    sqlParameters.Add(new SqlParameter("Comments", txtComments.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_SalesEstimationReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesEstimationReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesEstimationReportDetail.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgSalesEstimation;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgSalesEstimation + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text));
                    sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text));
                    sqlParameters.Add(new SqlParameter("Comments", txtComments.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != string.Empty ? txtProduct.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_SalesEstimationReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesEstimationReportDetail";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmSalesEstimationReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesEstimation, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalesEstimationReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesEstimationReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesEstimationReportDetail.rdlc";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion
    }
}
