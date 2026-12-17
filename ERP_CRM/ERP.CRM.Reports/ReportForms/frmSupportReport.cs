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
    public partial class frmSupportReport : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmSupportReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entSupportHDR = dbCRM.SupportHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();

            txtVoucherNumber.LoadSuggest(entSupportHDR, "VoucherNo");

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Type of Support
            List<CRMMasterValue> entTypeOfSupports = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.TypeOfSupport).ToList();
            CRMMasterValue entTypeOfSupport = new CRMMasterValue();
            entTypeOfSupport.id = 0;
            entTypeOfSupport.EnglishCaption = MessageKeys.MsgAll;
            entTypeOfSupport.ArabicCaption = MessageKeys.MsgAll;
            entTypeOfSupports.Add(entTypeOfSupport);
            cmbTypeOfSupport.DataSource = entTypeOfSupports.OrderBy(x => x.id).ToList();
            cmbTypeOfSupport.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbTypeOfSupport.ValueMember = "id";
            #endregion

            #region Support Mode
            List<CRMMasterValue> entSupportModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportMode).ToList();
            CRMMasterValue entSupportMode = new CRMMasterValue();
            entSupportMode.id = 0;
            entSupportMode.EnglishCaption = MessageKeys.MsgAll;
            entSupportMode.ArabicCaption = MessageKeys.MsgAll;
            entSupportModes.Add(entSupportMode);
            cmbSupportMode.DataSource = entSupportModes.OrderBy(x => x.id).ToList();
            cmbSupportMode.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbSupportMode.ValueMember = "id";
            #endregion

            #region Support Stage
            List<CRMMasterValue> entSupportStages = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStage).ToList();
            CRMMasterValue entSupportStage = new CRMMasterValue();
            entSupportStage.id = 0;
            entSupportStage.EnglishCaption = MessageKeys.MsgAll;
            entSupportStage.ArabicCaption = MessageKeys.MsgAll;
            entSupportStages.Add(entSupportStage);
            cmbSupportStage.DataSource = entSupportStages.OrderBy(x => x.id).ToList();
            cmbSupportStage.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbSupportStage.ValueMember = "id";
            #endregion

            #region Response
            List<CRMMasterValue> entResponses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportResponse).ToList();
            CRMMasterValue entResponse = new CRMMasterValue();
            entResponse.id = 0;
            entResponse.EnglishCaption = MessageKeys.MsgAll;
            entResponse.ArabicCaption = MessageKeys.MsgAll;
            entResponses.Add(entResponse);
            cmbResponse.DataSource = entResponses.OrderBy(x => x.id).ToList();
            cmbResponse.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbResponse.ValueMember = "id";
            #endregion

            #region Potential
            List<CRMMasterValue> entPotentials = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportPotential).ToList();
            CRMMasterValue entPotential = new CRMMasterValue();
            entPotential.id = 0;
            entPotential.EnglishCaption = MessageKeys.MsgAll;
            entPotential.ArabicCaption = MessageKeys.MsgAll;
            entPotentials.Add(entPotential);
            cmbPotential.DataSource = entPotentials.OrderBy(x => x.id).ToList();
            cmbPotential.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbPotential.ValueMember = "id";
            #endregion

            #region Support Status
            List<CRMMasterValue> entSupportStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStatus).ToList();
            CRMMasterValue entSupportStatus = new CRMMasterValue();
            entSupportStatus.id = 0;
            entSupportStatus.EnglishCaption = MessageKeys.MsgAll;
            entSupportStatus.ArabicCaption = MessageKeys.MsgAll;
            entSupportStatuses.Add(entSupportStatus);
            cmbStatus.DataSource = entSupportStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbStatus.ValueMember = "id";
            #endregion

            #region Employee -- Registered By and HandledOrClosedBy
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
            sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbTypeOfSupport.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgTypeOfSupport + " = " + cmbTypeOfSupport.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSupportMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupportMode + " = " + cmbSupportMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbResponse.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupportResponse + " = " + cmbResponse.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPotential.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupportPotential + " = " + cmbPotential.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledOrClosedBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgHandledBy + " = " + cmbHandledOrClosedBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (rbtRegisteredDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriodType + " = " + rbtRegisteredDate.Text) : sFilterCriteria;
            sFilterCriteria = (rbtVoucherDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriodType + " = " + rbtVoucherDate.Text) : sFilterCriteria;
            sFilterCriteria = (txtFrom.Value > 0 || txtTo.Value > 0) ? (sFilterCriteria + "\n" + MessageKeys.MsgDaysTaken + " = " + txtFrom.Value + " -" + txtTo.Value) : sFilterCriteria;
            sFilterCriteria = (txtProduct.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
            sFilterCriteria = (cmbProductGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmSupportReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise(); 
            rbtRegisteredDate.Checked = rbtAllPayType.Checked = true;
            txtFrom.Value = txtTo.Value = 0;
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
        private void frmSupportReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptSupportReport.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSupportReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgSupportReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;

                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("DateType", rbtRegisteredDate.Checked ? 1 : 2));
                sqlParameters.Add(new SqlParameter("PaymentType", rbtAllPayType.Checked ? 0 : (rbtPayment.Checked ? 1 : 2)));
                sqlParameters.Add(new SqlParameter("DaysTakenFrom", txtFrom.Value));
                sqlParameters.Add(new SqlParameter("DaysTakenTo", txtTo.Value));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("Party", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("TypeOfSupport", cmbTypeOfSupport.SelectedValue));
                sqlParameters.Add(new SqlParameter("SupportMode", cmbSupportMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("SupportStage", cmbSupportStage.SelectedValue));
                sqlParameters.Add(new SqlParameter("Response", cmbResponse.SelectedValue));
                sqlParameters.Add(new SqlParameter("Potential", cmbPotential.SelectedValue));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue)); 
                sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledOrClosedBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != string.Empty ? txtProduct.Tag : 0));
                sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_SupportReport", sqlParameters);
                ds.Tables[0].TableName = "dsSupportReport";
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
        private void frmSupportReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportEntry, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSupportReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptSupportReport.rdlc";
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
