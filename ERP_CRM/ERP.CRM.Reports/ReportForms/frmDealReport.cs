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
using atACC.CRM.Masters;

namespace atACC.CRM.Reports
{
    public partial class frmDealReport : atReportFormBase
    {

        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmDealReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entDealHDR = dbCRM.DealHDRs.Select(x => new { VoucherNo = x.VoucherNo, Name = x.DealName, Customer = x.DealOwner }).ToList();
            var entDealAddlHDR = dbCRM.DealAdditionalHDRs.Select(x => new {Mobile = x.MobileNumber, Email = x.Email, Remarks = x.Remarks }).ToList();

            txtVoucherNumber.LoadSuggest(entDealHDR, "VoucherNo");
            txtName.LoadSuggest(entDealHDR, "Name");
            txtPartyOrCustomer.LoadSuggest(entDealHDR.Where(x => x.Customer != null).ToList(), "Customer");
            txtMobile.LoadSuggest(entDealAddlHDR.Where(x => x.Mobile != null).ToList(), "Mobile");
            txtEmail.LoadSuggest(entDealAddlHDR.Where(x => x.Email != null).ToList(), "Email");
            txtRemarks.LoadSuggest(entDealAddlHDR.Where(x=>x.Remarks != null).ToList(), "Remarks"); 

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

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

            #region Purpose of Deal
            List<CRMMasterValue> entPurposeOfDeals = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.PurposeOfLead).ToList();
            CRMMasterValue entPurposeOfDeal = new CRMMasterValue();
            entPurposeOfDeal.id = 0;
            entPurposeOfDeal.EnglishCaption = MessageKeys.MsgAll;
            entPurposeOfDeal.ArabicCaption = MessageKeys.MsgAll;
            entPurposeOfDeals.Add(entPurposeOfDeal);
            cmbPurposeOfDeal.DataSource = entPurposeOfDeals.OrderBy(x => x.id).ToList();
            cmbPurposeOfDeal.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbPurposeOfDeal.ValueMember = "id";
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
            cmbHandledBy.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbHandledBy.DisplayMember = "Name";
            cmbHandledBy.ValueMember = "id";
            #endregion

            #region Deal Status
            List<CRMMasterValue> entDealStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.DealStatus).ToList();
            CRMMasterValue entDealStatus = new CRMMasterValue();
            entDealStatus.id = 0;
            entDealStatus.EnglishCaption = MessageKeys.MsgAll;
            entDealStatus.ArabicCaption = MessageKeys.MsgAll;
            entDealStatuses.Add(entDealStatus);
            cmbStatus.DataSource = entDealStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbStatus.ValueMember = "id";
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
            sFilterCriteria = (txtLeadVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadVoucher + " = " + txtLeadVoucher.Text) : sFilterCriteria;
            sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
            sFilterCriteria = (txtName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgName + " = " + txtName.Text) : sFilterCriteria;
            sFilterCriteria = (txtPartyOrCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " / " + MessageKeys.MsgCustomerName + " = " + txtPartyOrCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtMobile.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtMobile.Text) : sFilterCriteria;
            sFilterCriteria = (txtEmail.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmail + " = " + txtEmail.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealSource + " = " + cmbDealSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealMode + " = " + cmbDealMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbIndustryType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgIndustryType + " = " + cmbIndustryType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPurposeOfDeal.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurposeOfDeal + " = " + cmbPurposeOfDeal.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (txtReferenceParty.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceParty + " = " + txtReferenceParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgReportTo + " = " + cmbHandledBy.Text) : sFilterCriteria;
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
        private void frmDealReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtAllCustomers.Checked = radAllReference.Checked = rbtSummary.Checked = true;
            txtProduct.Enabled = txtService.Enabled = lblProductName.Enabled = lblService.Enabled = false;
            cmbProductGroup.Enabled = cmbServiceGroup.Enabled = lblProductGroup.Enabled = lblServiceGroup.Enabled = false;
        }
        private void txtLeadVoucher_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchLeadView frm = new SearchLeadView(txtLeadVoucher.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVLeadStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtLeadVoucher.Tag = frm.SelectedLeadID;
                    txtLeadVoucher.Clear();
                    txtLeadVoucher.Text = frm.SelectedVoucherNo;
                    e.Handled = true;
                }
                else
                {
                    txtLeadVoucher.Text = string.Empty;
                    txtLeadVoucher.Clear();
                    txtLeadVoucher.Tag = null;
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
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
                cmbAgent.Enabled = true;
                txtReferenceParty.Enabled = false;
                txtReferenceParty.Text = string.Empty;
                txtReferenceParty.Tag = 0;
            }
        }
        private void rbtParty_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtParty.Checked)
            {
                cmbAgent.Enabled = false;
                cmbAgent.SelectedValue = 0;
                txtReferenceParty.Enabled = true;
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
        private void frmDealReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptNewDealReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgNewDeal + " " + MessageKeys.MsgReport;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgReport + " " + MessageKeys.MsgNewDeal + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    sqlParameters.Add(new SqlParameter("LeadVoucherID", txtLeadVoucher.Text != string.Empty ? txtLeadVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("DealName", txtName.Text));
                    sqlParameters.Add(new SqlParameter("CustomerName", txtPartyOrCustomer.Text));
                    sqlParameters.Add(new SqlParameter("Mobile", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Email", txtEmail.Text));
                    sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.SelectedValue));
                    sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.SelectedValue));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurposeOfLead", cmbPurposeOfDeal.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ReferenceParty", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("Rating", lblRating.Text));
                    sqlParameters.Add(new SqlParameter("NewOrExistingCustomer", rbtAllCustomers.Checked ? 0 : (rbtNewCustomer.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("AgentOrParty", radAllReference.Checked ? 0 : (rbtAgent.Checked ? 1 : 2)));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_DealReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsDealReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtDetail.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptNewDealReportDeatil.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgDeal;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgDeal + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                    sqlParameters.Add(new SqlParameter("LeadVoucherID", txtLeadVoucher.Text != string.Empty ? txtLeadVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("DealName", txtName.Text));
                    sqlParameters.Add(new SqlParameter("CustomerName", txtPartyOrCustomer.Text));
                    sqlParameters.Add(new SqlParameter("Mobile", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Email", txtEmail.Text));
                    sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.SelectedValue));
                    sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.SelectedValue));
                    sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurposeOfDeal", cmbPurposeOfDeal.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ReferenceParty", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                    sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledBy.SelectedValue));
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
                    ds = sqlh.ExecuteProcedure("SPCRM_DealReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsDealReportDetail";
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
        private void frmDealReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmNewDeal, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmDealReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealReportDeatil.rdlc";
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
