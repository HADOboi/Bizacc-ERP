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
using atACC.CRM.Masters.Forms;
using atACC.CRM.UI;

namespace atACC.CRM.Reports
{
    public partial class frmCustomerList : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmCustomerList()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entCompanyName = dbCRM.CRMPartyDTLs.Where(x => x.CompanyName != string.Empty && x.CompanyName != null).Select(x => new { CompanyName = x.CompanyName }).ToList();
            var entContactPerson = dbCRM.PartyDTLs.Where(x => x.ContactPerson != string.Empty && x.ContactPerson != null).Select(x => new { ContactPerson = x.ContactPerson }).ToList();
            var entContactPerson1 = dbCRM.CRMPartyDTLs.Where(x => x.ContactPerson1 != string.Empty && x.ContactPerson1 != null).Select(x => new { ContactPerson = x.ContactPerson1 }).ToList();
            var entContactPerson2 = dbCRM.CRMPartyDTLs.Where(x => x.ContactPerson2 != string.Empty && x.ContactPerson2 != null).Select(x => new { ContactPerson = x.ContactPerson2 }).ToList();
            var entContactPerson3 = dbCRM.CRMPartyDTLs.Where(x => x.ContactPerson3 != string.Empty && x.ContactPerson3 != null).Select(x => new { ContactPerson = x.ContactPerson3 }).ToList();
            var entContactPerson4 = dbCRM.CRMPartyDTLs.Where(x => x.ContactPerson4 != string.Empty && x.ContactPerson4 != null).Select(x => new { ContactPerson = x.ContactPerson4 }).ToList();
            var entContactPerson5 = dbCRM.CRMPartyDTLs.Where(x => x.ContactPerson5 != string.Empty && x.ContactPerson5 != null).Select(x => new { ContactPerson = x.ContactPerson5 }).ToList();
            var entContactPersonList = entContactPerson.Union(entContactPerson1).Union(entContactPerson2).Union(entContactPerson3).Union(entContactPerson4).Union(entContactPerson5);
            txtCompanyName.LoadSuggest(entCompanyName.Where(x => x.CompanyName != null).ToList(), "CompanyName");
            txtContactPerson.LoadSuggest(entContactPersonList.Where(x => x.ContactPerson != null).ToList(), "ContactPerson");

            #region Group Under
            List<AccountGroup> entGroupUnders = aniHelper.GetAccountGroups(25);
            AccountGroup entGroupUnder = new AccountGroup();
            entGroupUnder.id = 0;
            entGroupUnder.GroupName = MessageKeys.MsgAll;
            entGroupUnders.Add(entGroupUnder);
            cmbGroupUnder.DataSource = entGroupUnders.OrderBy(x => x.id).ToList();
            cmbGroupUnder.DisplayMember = "GroupName";
            cmbGroupUnder.ValueMember = "id";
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

            #region Customer Type
            List<CRMMasterValue> entCustomerTypes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.CustomerType).ToList();
            CRMMasterValue entCustomerType = new CRMMasterValue();
            entCustomerType.id = 0;
            entCustomerType.EnglishCaption = MessageKeys.MsgAll;
            entCustomerType.ArabicCaption = MessageKeys.MsgAll;
            entCustomerTypes.Add(entCustomerType);
            cmbCustomerType.DataSource = entCustomerTypes.OrderBy(x => x.id).ToList();
            cmbCustomerType.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbCustomerType.ValueMember = "id";
            #endregion

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbGroupUnder.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgGroupUnder + " = " + cmbGroupUnder.Text) : sFilterCriteria; 
            sFilterCriteria = (txtCompanyName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCompanyName + " = " + txtCompanyName.Text) : sFilterCriteria;
            sFilterCriteria = (txtContactPerson.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgContactPerson + " = " + txtContactPerson.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealSource + " = " + cmbDealSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDealMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealMode + " = " + cmbDealMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbIndustryType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgIndustryType + " = " + cmbIndustryType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCustomerType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerType + " = " + cmbCustomerType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCustomerList_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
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
                    txtParty.Tag = 0;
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
        private void frmCustomerList_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCustomerList.rdlc";
                string sReportCaption;
                sReportCaption = MessageKeys.MsgCustomerListReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("GroupUnder", cmbGroupUnder.SelectedValue));
                sqlParameters.Add(new SqlParameter("CompanyName", txtCompanyName.Text));
                sqlParameters.Add(new SqlParameter("ContactPerson", txtContactPerson.Text));
                sqlParameters.Add(new SqlParameter("DealSource", cmbDealSource.SelectedValue));
                sqlParameters.Add(new SqlParameter("DealMode", cmbDealMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("IndustryType", cmbIndustryType.SelectedValue));
                sqlParameters.Add(new SqlParameter("CustomerType", cmbCustomerType.SelectedValue));
                sqlParameters.Add(new SqlParameter("Agent", cmbAgent.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_CustomerList", sqlParameters);
                ds.Tables[0].TableName = "dsCustomerList";
                if (ds.Tables[0].Rows.Count > 0)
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
        private void frmCustomerList_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_PartyView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCustomerList_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptCustomerList.rdlc";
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
