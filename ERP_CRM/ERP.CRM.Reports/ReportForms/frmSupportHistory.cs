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

namespace atACC.CRM.Reports
{
    public partial class frmSupportHistory : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmSupportHistory()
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
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledOrClosedBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgHandledBy + " = " + cmbHandledOrClosedBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (rbtRegisteredDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriodType + " = " + rbtRegisteredDate.Text) : sFilterCriteria;
            sFilterCriteria = (rbtVoucherDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPeriodType + " = " + rbtVoucherDate.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmSupportHistory_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtRegisteredDate.Checked  = true;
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
        #endregion

        #region Framework Events
        private void frmSupportHistory_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptSupportHistoryReport.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSupportHistoryReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgSupportHistoryReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;

                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("DateType", rbtRegisteredDate.Checked ? 1 : 2));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("Party", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("TypeOfSupport", cmbTypeOfSupport.SelectedValue));
                sqlParameters.Add(new SqlParameter("SupportMode", cmbSupportMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("HandledOrClosedBy", cmbHandledOrClosedBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_SupportHistoryReport", sqlParameters);
                ds.Tables[0].TableName = "dsSupportHistoryReport";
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
        private void frmSupportHistory_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                        case "SUE":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportEntry, rowid.ToInt32());
                            break;
                        case "STR":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportTransfer, rowid.ToInt32());
                            break;
                        case "SSG":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportStageUpdate, rowid.ToInt32());
                            break;
                        case "SCL":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportEntry, rowid.ToInt32());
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
        private void frmSupportHistory_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptSupportHistoryReport.rdlc";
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
