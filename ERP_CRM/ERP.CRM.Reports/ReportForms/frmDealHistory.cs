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
using atACC.CRM.Masters.Forms;

namespace atACC.CRM.Reports
{
    public partial class frmDealHistory : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmDealHistory()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Deal Source
            List<CRMMasterValue> entLeadSources = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadSource).ToList();
            CRMMasterValue entLeadSource = new CRMMasterValue();
            entLeadSource.id = 0;
            entLeadSource.EnglishCaption = MessageKeys.MsgAll;
            entLeadSource.ArabicCaption = MessageKeys.MsgAll;
            entLeadSources.Add(entLeadSource);
            cmbDealSource.DataSource = entLeadSources.OrderBy(x => x.id).ToList();
            cmbDealSource.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbDealSource.ValueMember = "id";
            #endregion

            #region Deal Mode
            List<CRMMasterValue> entLeadModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadMode).ToList();
            CRMMasterValue entLeadMode = new CRMMasterValue();
            entLeadMode.id = 0;
            entLeadMode.EnglishCaption = MessageKeys.MsgAll;
            entLeadMode.ArabicCaption = MessageKeys.MsgAll;
            entLeadModes.Add(entLeadMode);
            cmbDealMode.DataSource = entLeadModes.OrderBy(x => x.id).ToList();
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

            #region Employee -- Registered By and HandledBy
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

        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }

            sFilterCriteria = (cmbDealSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadSource + " = " + cmbDealSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadMode + " = " + cmbDealMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbIndustryType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgIndustryType + " = " + cmbIndustryType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPurposeOfLead.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurposeOfLead + " = " + cmbPurposeOfLead.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (txtReferenceParty.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceParty + " = " + txtReferenceParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgReportTo + " = " + cmbHandledBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmDealHistory_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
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
                    txtReferenceParty.Tag = null;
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
        private void frmDealHistory_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealHistoryReport.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgDealHistoryReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgDealHistoryReport + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;

                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.SelectedValue));
                sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                sqlParameters.Add(new SqlParameter("PurposeOfDeal", cmbPurposeOfLead.SelectedValue));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                sqlParameters.Add(new SqlParameter("ReferenceParty", txtReferenceParty.Text != string.Empty ? txtReferenceParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_DealHistoryReport", sqlParameters);
                ds.Tables[0].TableName = "dsDealHistoryReport";
                if (ds.Tables[0].Rows.Count >= 1)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmDealHistory_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities3 dbCRM = atContext3.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (transtype)
                    {
                        case "DREG":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmNewDeal, rowid.ToInt32());
                            break;
                        case "DDEM":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealDemo, rowid.ToInt32());
                            break;
                        case "DMET":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealMeeting, rowid.ToInt32());
                            break;
                        case "DTRN":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealTransfer, rowid.ToInt32());
                            break;
                        case "DSTRN":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmStageUpdate, rowid.ToInt32());
                            break;
                        case "DEST":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesEstimation, rowid.ToInt32());
                            break;
                        case "DADV":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmAdvancePayment, rowid.ToInt32());
                            break;
                        case "DCL":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmNewDeal, rowid.ToInt32());
                            break;
                        case "DSI":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesInvoice, rowid.ToInt32());
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmDealHistory_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealHistoryReport.rdlc";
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
