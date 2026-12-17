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
using atACC.CRM.Masters;
using atACC.CRM.UI;

namespace atACC.CRM.Reports
{
    public partial class frmSalesInvoiceReport : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmSalesInvoiceReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entSalesHDR = dbCRM.SalesTransactionHDRs.Select(x => new { VoucherNo = x.VoucherNo, DealName = x.TB_CRM_DealHDR.DealName }).ToList();
            txtVoucherNumber.LoadSuggest(entSalesHDR, "VoucherNo");
            txtDealName.LoadSuggest(entSalesHDR.Where(x => x.DealName != null).ToList(), "DealName");
          
            #region Deal Source
            List<CRMMasterValue> entDealSources = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource).ToList();
            CRMMasterValue entDealSource = new CRMMasterValue();
            entDealSource.id = 0;
            entDealSource.EnglishCaption = MessageKeys.MsgAll;
            entDealSource.ArabicCaption = MessageKeys.MsgAll;
            entDealSources.Add(entDealSource);
            cmbDealSource.DataSource = entDealSources.OrderBy(x => x.id).ToList();
            cmbDealSource.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbDealSource.ValueMember = "id";
            #endregion

            #region Deal Mode
            List<CRMMasterValue> entDealModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode).ToList();
            CRMMasterValue entDealMode = new CRMMasterValue();
            entDealMode.id = 0;
            entDealMode.EnglishCaption = MessageKeys.MsgAll;
            entDealMode.ArabicCaption = MessageKeys.MsgAll;
            entDealModes.Add(entDealMode);
            cmbDealMode.DataSource = entDealModes.OrderBy(x => x.id).ToList();
            cmbDealMode.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbDealMode.ValueMember = "id";
            #endregion

            #region Industry Type
            List<CRMMasterValue> entIndustryTypes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.IndustryType).ToList();
            CRMMasterValue entIndustryType = new CRMMasterValue();
            entIndustryType.id = 0;
            entIndustryType.EnglishCaption = MessageKeys.MsgAll;
            entIndustryType.ArabicCaption = MessageKeys.MsgAll;
            entIndustryTypes.Add(entIndustryType);
            cmbIndustryType.DataSource = entIndustryTypes.OrderBy(x => x.id).ToList();
            cmbIndustryType.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbIndustryType.ValueMember = "id";
            #endregion

            #region Agent
            List<Agent> entAgents = dbCRM.Agents.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Agent entAgent = new Agent();
            entAgent.id = 0;
            entAgent.Name = MessageKeys.MsgAll;
            entAgents.Add(entAgent);
            //entAgents.Insert(0, MessageKeys.MsgAll);
            cmbAgent.DataSource = entAgents.OrderBy(x => x.id).ToList();
            cmbAgent.DisplayMember = "Name";
            cmbAgent.ValueMember = "id";
            cmbAgent.SelectedIndex = 0;
            #endregion

            #region Employee -- Sales By
            List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbEmployee.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbEmployee.DisplayMember = "Name";
            cmbEmployee.ValueMember = "id";
            #endregion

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

            #region Service Group
            List<ServiceGroup> entServiceGroups = dbCRM.ServiceGroups.ToList();
            ServiceGroup entServiceGroup = new ServiceGroup();
            entServiceGroup.id = 0;
            entServiceGroup.ServiceName = MessageKeys.MsgAll;
            entServiceGroups.Add(entServiceGroup);
            cmbServiceGroup.DataSource = entServiceGroups.OrderBy(x => x.id).ToList();
            cmbServiceGroup.DisplayMember = "ServiceName";
            cmbServiceGroup.ValueMember = "id";
            cmbServiceGroup.SelectedIndex = -1;
            #endregion

        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetail.Checked)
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
            sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
            sFilterCriteria = (txtDealName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgDeal + " = " + txtDealName.Text) : sFilterCriteria;
            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealSource + " = " + cmbDealSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealMode + " = " + cmbDealMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbIndustryType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgIndustryType + " = " + cmbIndustryType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (txtReferenceParty.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceParty + " = " + txtReferenceParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbEmployee.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesmanOrServiceman + " = " + cmbEmployee.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            if (rbtDetail.Checked)
            {
                sFilterCriteria = (txtProduct.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
                sFilterCriteria = (cmbProductGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtService.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgService + " = " + txtService.Text) : sFilterCriteria;
                sFilterCriteria = (cmbServiceGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup + " = " + cmbServiceGroup.Text) : sFilterCriteria; 
            }

            
        }
        #endregion

        #region Form Events
        private void frmSalesInvoiceReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtAllCustomers.Checked = rbtAllReference.Checked = rbtSummary.Checked = true;
            pnlDetailSection.Enabled = false;
            cmbAgent.Enabled = false;
            txtReferenceParty.Enabled = false;
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedPartyID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtReferenceParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtReferenceParty.Text = frm.SelectedPartyName;
                    txtReferenceParty.Tag = frm.SelectedPartyID;
                    txtReferenceParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtReferenceParty.Text = "";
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
        private void txtService_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ServiceSearchView frm = new ServiceSearchView(txtService.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtService.Tag = frm.selectedServiceID;
                    txtService.Name = frm.selectedServiceName;
                    txtService.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtService.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        private void rbtAllCustomers_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAllCustomers.Checked)
            {
                txtParty.Clear();
                txtParty.Enabled = false;
            }
        }
        private void rbtNewCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtNewCustomer.Checked)
            {
                txtParty.Clear();
                txtParty.Enabled = true;
            }
        }
        private void rbtExistingCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtExistingCustomer.Checked)
            {
                txtParty.Clear();
                txtParty.Enabled = true;
            }
        }
        private void rbtAllType_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAllType.Checked && rbtDetail.Checked)
            {
                cmbProductGroup.Enabled = txtProduct.Enabled = true;
                cmbServiceGroup.Enabled = txtService.Enabled = true;
            }
        }
        private void rbtSales_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtSales.Checked && rbtDetail.Checked)
            {
                cmbProductGroup.Enabled = txtProduct.Enabled = true;
                cmbServiceGroup.Enabled = txtService.Enabled = false;
                cmbServiceGroup.SelectedValue = 0;
                txtService.Text = string.Empty;
            }
        }
        private void rbtServiceSales_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtServiceSales.Checked && rbtDetail.Checked)
            {
                cmbServiceGroup.Enabled = txtService.Enabled = true;
                cmbProductGroup.Enabled = txtProduct.Enabled = false;
                cmbProductGroup.SelectedValue = 0;
                txtProduct.Text = string.Empty;
            }
        }
        private void radAllReference_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAllReference.Checked)
            {
                lblAgent.Enabled = cmbAgent.Enabled = true;
                lblReferenceParty.Enabled = txtReferenceParty.Enabled = true;
            }
        }
        private void rbtAgent_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAgent.Checked)
            {
                lblAgent.Enabled = cmbAgent.Enabled = true;
                lblReferenceParty.Enabled = txtReferenceParty.Enabled = false; 
                txtReferenceParty.Text = string.Empty;
            }
        }
        private void rbtParty_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtParty.Checked)
            {
                lblAgent.Enabled = cmbAgent.Enabled = false;
                cmbAgent.SelectedValue = 0;
                lblReferenceParty.Enabled = txtReferenceParty.Enabled = true;
            }
        }
        private void rbtSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtDetail.Checked)
            {
                pnlDetailSection.Enabled = true;
            }
            else
            {
                pnlDetailSection.Enabled = false;
                cmbProductGroup.SelectedIndex = cmbServiceGroup.SelectedIndex = -1;
                txtProduct.Text = txtService.Text = string.Empty;
            }
        }
        #endregion

        #region Framework Events
        private void frmSalesInvoiceReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCRMSalesReportSummary;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgCRMSalesReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("DealName", txtDealName.Text));
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.Text != MessageKeys.MsgAll ? cmbDealSource.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.Text != MessageKeys.MsgAll ? cmbDealMode.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.Text != MessageKeys.MsgAll ? cmbIndustryType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("AgentID", cmbAgent.Text != MessageKeys.MsgAll ? cmbAgent.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("ReferencePartyID", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.Text != MessageKeys.MsgAll ? cmbEmployee.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("NewOrExistingCustomer", rbtAllCustomers.Checked ? 0 : (rbtNewCustomer.Checked ? 1 : 2 )));
                    sqlParameters.Add(new SqlParameter("SalesOrService", rbtAllType.Checked ? 0 : (rbtSales.Checked ? 1 : 2))); 
                    sqlParameters.Add(new SqlParameter("AgentOrPartyRef", rbtAllReference.Checked ? 0 : (rbtAgent.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_SalesReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtDetail.Checked == true) 
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesReportDeatil.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCRMSalesReportDetail;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgCRMSalesReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;


                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("DealName", txtDealName.Text));
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.Text != MessageKeys.MsgAll ? cmbDealSource.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.Text != MessageKeys.MsgAll ? cmbDealMode.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.Text != MessageKeys.MsgAll ? cmbIndustryType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("AgentID", cmbAgent.Text != MessageKeys.MsgAll ? cmbAgent.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("ReferencePartyID", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.Text != MessageKeys.MsgAll ? cmbEmployee.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("NewOrExistingCustomer", rbtAllCustomers.Checked ? 0 : (rbtNewCustomer.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("SalesOrService", rbtAllType.Checked ? 0 : (rbtSales.Checked ? 1 : 2))); 
                    sqlParameters.Add(new SqlParameter("AgentOrPartyRef", rbtAllReference.Checked ? 0 : (rbtAgent.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != string.Empty ? txtProduct.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("ServiceID", txtService.Text != string.Empty ? txtService.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ServiceGroupID", cmbServiceGroup.Text != string.Empty ? cmbServiceGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_SalesReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportDetail";
                    if (ds.Tables[0].Rows.Count >0)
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
        private void frmSalesInvoiceReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sSalesHDRID = e.Parameters["SalesHDRID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper3 sqlh;
                if (e.DataSourceNames[0] == "dsSalesReportDetailSub")
                {
                    string sProductID = e.Parameters["ProductID"].Values[0].ToString();
                    string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                    string sServiceID = e.Parameters["ServiceID"].Values[0].ToString();
                    string sServiceGroupID = e.Parameters["ServiceGroupID"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("SalesHDRID", sSalesHDRID));
                    sqlParameters.Add(new SqlParameter("ProductID", sProductID));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                    sqlParameters.Add(new SqlParameter("ServiceID", sServiceID));
                    sqlParameters.Add(new SqlParameter("ServiceGroupID", sServiceGroupID));
                    sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_SalesReportDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportDetailSub";
                    ReportDataSource rds1 = new ReportDataSource("dsSalesReportDetailSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmSalesInvoiceReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesInvoice, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalesInvoiceReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCRMSalesReportDetail.rdlc";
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
