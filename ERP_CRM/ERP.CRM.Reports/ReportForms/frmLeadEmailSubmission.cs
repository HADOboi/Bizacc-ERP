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
    public partial class frmLeadEmailSubmission : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmLeadEmailSubmission()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entLeadEmail = dbCRM.LeadEmailSubmissions.Select(x => new { VoucherNo = x.VoucherNo, Customer = x.TB_CRM_LeadHDR.LeadOwner ,Receipent = x.Recipient, Email = x.Email, CC = x.CC, BCC = x.BCC, Subject = x.Subject}).ToList();
            txtVoucherNumber.LoadSuggest(entLeadEmail, "VoucherNo");
            txtCustomer.LoadSuggest(entLeadEmail.Where(x => x.Customer != null).ToList(), "Customer");
            txtReceipent.LoadSuggest(entLeadEmail.Where(x => x.Receipent != null).ToList(), "Receipent");
            txtEmail.LoadSuggest(entLeadEmail.Where(x => x.Email != null).ToList(), "Email");
            txtCC.LoadSuggest(entLeadEmail.Where(x => x.CC != null).ToList(), "CC");
            txtBCC.LoadSuggest(entLeadEmail.Where(x => x.BCC != null).ToList(), "BCC");
            txtSubject.LoadSuggest(entLeadEmail.Where(x => x.Subject != null).ToList(), "Subject");
            
            #region Employee -- Send By
            List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbSendBy.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbSendBy.DisplayMember = "Name";
            cmbSendBy.ValueMember = "id";
            #endregion

            #region Email Status
            List<CRMMasterValue> entDemoStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.MailStatus).ToList();
            CRMMasterValue entLeadStatus = new CRMMasterValue();
            
            entLeadStatus.id = 0;
            entLeadStatus.EnglishCaption = MessageKeys.MsgAll;
            entLeadStatus.ArabicCaption = MessageKeys.MsgAll;
            entDemoStatuses.Add(entLeadStatus);
            cmbStatus.DataSource = entDemoStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "en-US" ? "EnglishCaption" : "ArabicCaption";
            cmbStatus.ValueMember = "id";
            #endregion

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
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
            sFilterCriteria = (txtLead.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadVoucher + " = " + txtLead.Text) : sFilterCriteria;
            sFilterCriteria = (txtCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + txtCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtReceipent.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgReceipent + " = " + txtReceipent.Text) : sFilterCriteria;
            sFilterCriteria = (txtEmail.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmail + " = " + txtEmail.Text) : sFilterCriteria;
            sFilterCriteria = (txtCC.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCC + " = " + txtCC.Text) : sFilterCriteria;
            sFilterCriteria = (txtBCC.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBCC + " = " + txtBCC.Text) : sFilterCriteria;
            sFilterCriteria = (txtSubject.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSubject + " = " + txtSubject.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSendBy.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSendBy + " = " + cmbSendBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (rbtVoucherDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherDate) : (sFilterCriteria + "\n" + MessageKeys.MsgSendDate);
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmLeadEmailSubmission_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtVoucherDate.Checked = true;
        }
        private void txtLead_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchLeadView frm = new SearchLeadView(txtLead.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVLeadStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtLead.Tag = frm.SelectedLeadID;
                    txtLead.Text = frm.SelectedVoucherNo;
                    e.Handled = true;
                }
                else
                {
                    txtLead.Text = string.Empty;
                    txtLead.Tag = null;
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
        private void frmLeadEmailSubmission_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadEmailSubmission.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgLeadEmailSubmissionReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgLeadEmailSubmissionReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
                sqlParameters.Add(new SqlParameter("LeadVoucherID", txtLead.Text != string.Empty ? txtLead.Tag : 0));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text == MessageKeys.MsgAll ? "" : txtCustomer.Text));
                sqlParameters.Add(new SqlParameter("Receipent", txtReceipent.Text));
                sqlParameters.Add(new SqlParameter("Email", txtEmail.Text));
                sqlParameters.Add(new SqlParameter("CC", txtCC.Text));
                sqlParameters.Add(new SqlParameter("BCC", txtBCC.Text));
                sqlParameters.Add(new SqlParameter("Subject", txtSubject.Text));
                sqlParameters.Add(new SqlParameter("SendBy", cmbSendBy.SelectedValue));
                sqlParameters.Add(new SqlParameter("VoucherOrSendDate", rbtVoucherDate.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_LeadEmailSubmission", sqlParameters);
                ds.Tables[0].TableName = "dsLeadEmailSubmission";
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
        private void frmLeadEmailSubmission_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmLeadEmailSubmission, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmLeadEmailSubmission_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadEmailSubmission.rdlc";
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
