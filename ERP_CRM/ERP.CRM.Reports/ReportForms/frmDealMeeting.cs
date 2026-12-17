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

namespace atACC.CRM.Reports
{
    public partial class frmDealMeeting : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmDealMeeting()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entDealMeeting = dbCRM.DealMeetings.Select(x => new { VoucherNo = x.VoucherNo, Customer = x.TB_CRM_DealHDR.DealOwner, Subject = x.MeetingSubject }).ToList();

            txtVoucherNumber.LoadSuggest(entDealMeeting, "VoucherNo");
            txtCustomer.LoadSuggest(entDealMeeting.Where(x => x.Customer != null).ToList(), "Customer");
            txtSubject.LoadSuggest(entDealMeeting.Where(x => x.Subject != null).ToList(), "Subject");

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Meeting Mode
            List<CRMMasterValue> entMeetingModes = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.MeetingMode).ToList();
            CRMMasterValue entMeetingMode = new CRMMasterValue();
            entMeetingMode.id = 0;
            entMeetingMode.EnglishCaption = MessageKeys.MsgAll;
            entMeetingMode.ArabicCaption = MessageKeys.MsgAll;
            entMeetingModes.Add(entMeetingMode);
            cmbMeetingMode.DataSource = entMeetingModes.OrderBy(x => x.id).ToList();
            cmbMeetingMode.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbMeetingMode.ValueMember = "id";
            #endregion

            #region Employee -- Assigned By and Assigned To
            List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbAssignedBy.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbAssignedBy.DisplayMember = "Name";
            cmbAssignedBy.ValueMember = "id";
            cmbAssignedTo.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbAssignedTo.DisplayMember = "Name";
            cmbAssignedTo.ValueMember = "id";
            #endregion

            #region Meeting Status
            List<CRMMasterValue> entDemoStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.ActivityStatus).ToList();
            CRMMasterValue entDealStatus = new CRMMasterValue();
            entDealStatus.id = 0;
            entDealStatus.EnglishCaption = MessageKeys.MsgAll;
            entDealStatus.ArabicCaption = MessageKeys.MsgAll;
            entDemoStatuses.Add(entDealStatus);
            cmbStatus.DataSource = entDemoStatuses.OrderBy(x => x.id).ToList();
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
            sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
            sFilterCriteria = (txtDealVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadVoucher + " = " + txtDealVoucher.Text) : sFilterCriteria;
            sFilterCriteria = (txtCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + txtCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtSubject.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSubject + " = " + txtSubject.Text) : sFilterCriteria;
            sFilterCriteria = (cmbMeetingMode.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMeetingMode + " = " + cmbMeetingMode.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAssignedBy.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAssignedBy + " = " + cmbAssignedBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAssignedTo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAssignedTo + " = " + cmbAssignedTo.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (rbtVoucherDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherDate) : (sFilterCriteria + "\n" + MessageKeys.MsgMeetingDate);
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmDealMeeting_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtVoucherDate.Checked = true;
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
        #endregion

        #region Framework Events
        private void frmDealMeeting_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealMeetingReport.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgDealMeeting;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgDealMeeting + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;


                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text == MessageKeys.MsgAll ? "" : txtCustomer.Text));
                sqlParameters.Add(new SqlParameter("Subject", txtSubject.Text));
                sqlParameters.Add(new SqlParameter("MeetingMode", cmbMeetingMode.SelectedValue));
                sqlParameters.Add(new SqlParameter("AssignedBy", cmbAssignedBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("AssignedTo", cmbAssignedTo.SelectedValue));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("VoucherOrMeetingDate", rbtVoucherDate.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_DealMeetingReport", sqlParameters);
                ds.Tables[0].TableName = "dsDealMeetingReport";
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
        private void frmDealMeeting_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealMeeting, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmDealMeeting_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptDealMeetingReport.rdlc";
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
