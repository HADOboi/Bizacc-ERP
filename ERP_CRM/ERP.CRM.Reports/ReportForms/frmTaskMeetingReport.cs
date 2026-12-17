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
    public partial class frmTaskMeetingReport : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmTaskMeetingReport()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entTaskMeeting = dbCRM.TaskMeetings.Select(x => new { VoucherNo = x.VoucherNo, Name = x.MeetingName, Customer = x.Customer }).ToList();

            txtVoucherNumber.LoadSuggest(entTaskMeeting, "VoucherNo");
            txtName.LoadSuggest(entTaskMeeting.Where(x => x.Name != null).ToList(), "Name");
            txtCustomer.LoadSuggest(entTaskMeeting.Where(x => x.Customer != null).ToList(), "Customer");

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Meeting Mode
            List<CRMMasterValue> entModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.MeetingMode).ToList();
            CRMMasterValue entMode = new CRMMasterValue();
            entMode.id = 0;
            entMode.EnglishCaption = MessageKeys.MsgAll;
            entMode.ArabicCaption = MessageKeys.MsgAll;
            entModes.Add(entMode);
            cmbMeetingMode.DataSource = entModes.OrderBy(x => x.id).ToList();
            cmbMeetingMode.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbMeetingMode.ValueMember = "id";
            #endregion

            #region Status
            List<CRMMasterValue> entStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.TaskStatus).ToList();
            CRMMasterValue entStatus = new CRMMasterValue();
            entStatus.id = 0;
            entStatus.EnglishCaption = MessageKeys.MsgAll;
            entStatus.ArabicCaption = MessageKeys.MsgAll;
            entStatuses.Add(entStatus);
            cmbStatus.DataSource = entStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbStatus.ValueMember = "id";
            #endregion

            #region Employee -- Registered By and Assigned To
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
            sFilterCriteria = (txtCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomer + " = " + txtCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (cmbMeetingMode.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgMeetingMode + " = " + cmbMeetingMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRegisteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRegisteredBy + " = " + cmbRegisteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbHandledBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgHandledBy + " = " + cmbHandledBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmTaskMeetingReport_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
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
        private void frmTaskMeetingReport_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptTaskMeetingReport.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgTaskMeetingReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgTaskMeetingReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;

                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("MeetingName", txtName.Text));
                sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text));
                sqlParameters.Add(new SqlParameter("MeetingMode", cmbMeetingMode.SelectedValue)); 
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("RegisteredBy", cmbRegisteredBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("HandledBy", cmbHandledBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_TaskMeetingReport", sqlParameters);
                ds.Tables[0].TableName = "dsTaskMeetingReport";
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
        private void frmTaskMeetingReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmMeeting, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmTaskMeetingReport_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptTaskMeetingReport.rdlc";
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
