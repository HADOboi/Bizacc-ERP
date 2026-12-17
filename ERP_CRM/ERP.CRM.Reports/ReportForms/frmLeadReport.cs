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
    public partial class frmLeadReport : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmLeadReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entLeadHDR = dbCRM.LeadHDRs.Select(x => new { VoucherNo = x.VoucherNo, Name = x.LeadName ,Customer = x.LeadOwner}).ToList();
            var entLeadAddlHDR = dbCRM.LeadAdditionalHDRs.Select(x => new {CompanyName = x.CompanyName, Mobile = x.MobileNumber, Email = x.Email, Remarks = x.Remarks }).ToList();

            txtVoucherNumber.LoadSuggest(entLeadHDR, "VoucherNo");
            txtName.LoadSuggest(entLeadHDR.Where(x => x.Name != null).ToList(), "Name");
            txtPartyOrCustomer.LoadSuggest(entLeadHDR.Where(x => x.Customer != null).ToList(), "Customer");
            txtCompanyName.LoadSuggest(entLeadAddlHDR.Where(x => x.CompanyName != null).ToList(), "CompanyName");
            txtMobile.LoadSuggest(entLeadAddlHDR.Where(x => x.Mobile != null).ToList(), "Mobile");
            txtEmail.LoadSuggest(entLeadAddlHDR.Where(x => x.Email != null).ToList(), "Email");
            txtRemarks.LoadSuggest(entLeadAddlHDR.Where(x => x.Remarks != null).ToList(), "Remarks");

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Lead Source
            List<CRMMasterValue> entLeadSources = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource).ToList();
            CRMMasterValue entLeadSource = new CRMMasterValue();
            entLeadSource.id = 0;
            entLeadSource.EnglishCaption = MessageKeys.MsgAll;
            entLeadSource.ArabicCaption = MessageKeys.MsgAll;
            entLeadSources.Add(entLeadSource);
            cmbLeadSource.DataSource = entLeadSources.OrderBy(x => x.id).ToList();
            cmbLeadSource.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbLeadSource.ValueMember = "id";
            #endregion

            #region Lead Mode
            List<CRMMasterValue> entLeadModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode).ToList();
            CRMMasterValue entLeadMode = new CRMMasterValue();
            entLeadMode.id = 0;
            entLeadMode.EnglishCaption = MessageKeys.MsgAll;
            entLeadMode.ArabicCaption = MessageKeys.MsgAll;
            entLeadModes.Add(entLeadMode);
            cmbLeadMode.DataSource = entLeadModes.OrderBy(x => x.id).ToList();
            cmbLeadMode.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbLeadMode.ValueMember = "id";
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

            #region Purpose of Lead
            List<CRMMasterValue> entPurposeOfLeads = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.PurposeOfLead).ToList();
            CRMMasterValue entPurposeOfLead = new CRMMasterValue();
            entPurposeOfLead.id = 0;
            entPurposeOfLead.EnglishCaption = MessageKeys.MsgAll;
            entPurposeOfLead.ArabicCaption = MessageKeys.MsgAll;
            entPurposeOfLeads.Add(entPurposeOfLead);
            cmbPurposeOfLead.DataSource = entPurposeOfLeads.OrderBy(x => x.id).ToList();
            cmbPurposeOfLead.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbPurposeOfLead.ValueMember = "id";
            #endregion

            #region Agent
            List<Agent> entAgents = dbCRM.Agents.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Agent entAgent = new Agent();
            entAgent.id = 0;
            entAgent.Name = MessageKeys.MsgAll;
            entAgents.Add(entAgent);
            cmbAgent.DataSource = entAgents.OrderBy(x => x.id).ToList();
            cmbAgent.DisplayMember = "Name";
            cmbAgent.ValueMember = "id";
            cmbAgent.SelectedIndex = 0;
            #endregion

            #region Employee -- Registered By and Report To
            List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbRegisteredBy.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbRegisteredBy.DisplayMember = "Name";
            cmbRegisteredBy.ValueMember = "id";
            cmbHandledOrClosedBy.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbHandledOrClosedBy.DisplayMember = "Name";
            cmbHandledOrClosedBy.ValueMember = "id";
            #endregion

            #region Lead Status
            List<CRMMasterValue> entLeadStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadStatus).ToList();
            CRMMasterValue entLeadStatus = new CRMMasterValue();
            entLeadStatus.id = 0;
            entLeadStatus.EnglishCaption = MessageKeys.MsgAll;
            entLeadStatus.ArabicCaption = MessageKeys.MsgAll;
            entLeadStatuses.Add(entLeadStatus);
            cmbStatus.DataSource = entLeadStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbStatus.ValueMember = "id";
            #endregion

            #region ProductGroup
            List<ProductGroup> entProductGroups = dbCRM.ProductGroups.ToList();
            ProductGroup entProductGroup = new ProductGroup();
            entProductGroup.id = 0;
            entProductGroup.Name = MessageKeys.MsgAll;
            entProductGroups.Add(entProductGroup);
            cmbProductGroup.DataSource = entProductGroups.OrderBy(x=>x.id).ToList();
            cmbProductGroup.DisplayMember = "Name";
            cmbProductGroup.ValueMember = "id";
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
            sFilterCriteria = (txtName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgName + " = " + txtName.Text) : sFilterCriteria;
            sFilterCriteria = (txtPartyOrCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " / " + MessageKeys.MsgCustomerName + " = " + txtPartyOrCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtCompanyName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCompanyName + " = " + txtCompanyName.Text) : sFilterCriteria;
            sFilterCriteria = (txtMobile.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtMobile.Text) : sFilterCriteria;
            sFilterCriteria = (txtEmail.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmail + " = " + txtEmail.Text) : sFilterCriteria;
            sFilterCriteria = (cmbLeadSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadSource + " = " + cmbLeadSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbLeadMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadMode + " = " + cmbLeadMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbIndustryType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgIndustryType + " = " + cmbIndustryType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPurposeOfLead.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurposeOfLead + " = " + cmbPurposeOfLead.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (txtReferenceParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceParty + " = " + txtReferenceParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledOrClosedBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgReportTo + " = " + cmbHandledOrClosedBy.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = (lblRating.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRating + " = " + lblRating.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            if (rbtDetail.Checked) 
            {
                sFilterCriteria = (txtProduct.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
                sFilterCriteria = (cmbProductGroup.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtService.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgService + " = " + txtService.Text) : sFilterCriteria;
                sFilterCriteria = (cmbServiceGroup.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup + " = " + cmbServiceGroup.Text) : sFilterCriteria; 
            }
        }
        #endregion

        #region Form Events
        private void frmLeadReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtAllCustomers.Checked = radAllReference.Checked = rbtSummary.Checked = true;
            txtProduct.Enabled = txtService.Enabled = lblProductName.Enabled = lblService.Enabled = false;
            cmbProductGroup.Enabled = cmbServiceGroup.Enabled = lblProductGroup.Enabled = lblServiceGroup.Enabled = false;
        }
        private void rbtSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtSummary.Checked)
            {
                txtProduct.Text = txtService.Text = string.Empty;
                txtProduct.Tag = txtService.Tag = null;
                cmbProductGroup.SelectedValue = cmbServiceGroup.SelectedValue = 0;
                txtProduct.Enabled = txtService.Enabled = lblProductName.Enabled = lblService.Enabled = false;
                cmbProductGroup.Enabled = cmbServiceGroup.Enabled = lblProductGroup.Enabled = lblServiceGroup.Enabled = false;
            }
            else
            {
                txtProduct.Enabled = txtService.Enabled = lblProductName.Enabled = lblService.Enabled = true;
                cmbProductGroup.Enabled = cmbServiceGroup.Enabled = lblProductGroup.Enabled = lblServiceGroup.Enabled = true;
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
        private void btnRatingPlus_Click(object sender, EventArgs e)
        {
            int x = lblRating.Text.ToInt32();
            x += 1;
            lblRating.Text = x.ToString();
            btnRatingMinus.Enabled = true;
            if (x == 5)
            {
                btnRatingPlus.Enabled = false;
            }
        }
        private void btnRatingMinus_Click(object sender, EventArgs e)
        {
            int x = lblRating.Text.ToInt32();
            x -= 1;
            lblRating.Text = x.ToString();
            btnRatingPlus.Enabled = true;
            if (x == 0)
            {
                btnRatingMinus.Enabled = false;
            }
        }
        private void txtPartyOrCustomer_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (rbtExistingCustomer.Checked)
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtPartyOrCustomer.Text = frm.SelectedPartyName;
                    txtPartyOrCustomer.Tag = frm.SelectedPartyID;
                    txtPartyOrCustomer.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtPartyOrCustomer.Text = "";
                    e.Handled = true;
                }
            }
        }
        private void rbtAllCustomers_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAllCustomers.Checked)
            {
                txtPartyOrCustomer.Clear();
                txtPartyOrCustomer.Enabled = false;
            }
        }
        private void rbtNewCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtNewCustomer.Checked)
            {
                txtPartyOrCustomer.Clear();
                txtPartyOrCustomer.Enabled = true;
            }
        }
        private void rbtExistingCustomer_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtExistingCustomer.Checked)
            {
                txtPartyOrCustomer.Clear();
                txtPartyOrCustomer.Enabled = true;
            }
        }
        private void radAllReference_CheckedChanged(object sender, EventArgs e)
        {
            if (radAllReference.Checked)
            {
                lblAgent.Enabled = cmbAgent.Enabled = true;
                lblReferenceParty.Enabled = txtReferenceParty.Enabled = true;
                cmbAgent.SelectedValue = 0;
            }
        }
        private void rbtAgent_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAgent.Checked)
            {
                lblAgent.Enabled = cmbAgent.Enabled = true;
                lblReferenceParty.Enabled = txtReferenceParty.Enabled = false;
                txtReferenceParty.Text = string.Empty;
                txtReferenceParty.Tag = 0;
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
        #endregion

        #region Framework Events
        private void frmLeadReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgLead;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgLead + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("LeadName", txtName.Text));
                    sqlParameters.Add(new SqlParameter("CustomerName", txtPartyOrCustomer.Text));
                    sqlParameters.Add(new SqlParameter("CompanyName", txtCompanyName.Text));
                    sqlParameters.Add(new SqlParameter("Mobile", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Email", txtEmail.Text));
                    sqlParameters.Add(new SqlParameter("LeadSource", cmbLeadSource.SelectedValue));
                    sqlParameters.Add(new SqlParameter("LeadMode", cmbLeadMode.SelectedValue));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurposeOfLead", cmbPurposeOfLead.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ReferenceParty", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledOrClosedBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("Rating", lblRating.Text));
                    sqlParameters.Add(new SqlParameter("NewOrExistingCustomer", rbtAllCustomers.Checked ? 0 : (rbtNewCustomer.Checked ? 1 :2)));
                    sqlParameters.Add(new SqlParameter("AgentOrParty", radAllReference.Checked ? 0 : (rbtAgent.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_LeadReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsLeadReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtDetail.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadReportDeatil.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgLead;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgLead + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("LeadName", txtName.Text));
                    sqlParameters.Add(new SqlParameter("CustomerName", txtPartyOrCustomer.Text));
                    sqlParameters.Add(new SqlParameter("CompanyName", txtCompanyName.Text));
                    sqlParameters.Add(new SqlParameter("Mobile", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Email", txtEmail.Text));
                    sqlParameters.Add(new SqlParameter("LeadSource", cmbLeadSource.SelectedValue));
                    sqlParameters.Add(new SqlParameter("LeadMode", cmbLeadMode.SelectedValue));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurposeOfLead", cmbPurposeOfLead.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ReferenceParty", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledOrClosedBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("Rating", lblRating.Text));
                    sqlParameters.Add(new SqlParameter("NewOrExistingCustomer", rbtAllCustomers.Checked ? 0 : (rbtNewCustomer.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("AgentOrParty", radAllReference.Checked ? 0 : (rbtAgent.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != string.Empty ? txtProduct.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("ServiceID", txtService.Text != string.Empty ? txtService.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ServiceGroupID", cmbServiceGroup.Text != string.Empty ? cmbServiceGroup.SelectedValue : 0));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_LeadReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsLeadReportDetail";
                    if (ds.Tables[0].Rows.Count >= 1)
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
        private void frmLeadReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            
        }
        private void frmLeadReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmNewLead, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmLeadReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadReportDetail.rdlc";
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
