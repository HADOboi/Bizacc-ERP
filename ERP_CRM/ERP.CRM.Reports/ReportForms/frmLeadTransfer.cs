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
using atACC.CRM.UI;

namespace atACC.CRM.Reports
{
    public partial class frmLeadTransfer : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmLeadTransfer()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entLeadTransfer = dbCRM.LeadTransfers.Select(x => new { VoucherNo = x.VoucherNo, Customer = x.TB_CRM_LeadHDR.LeadOwner, Reason = x.TransferingReason }).ToList();

            txtVoucherNumber.LoadSuggest(entLeadTransfer, "VoucherNo");
            txtCustomer.LoadSuggest(entLeadTransfer.Where(x => x.Customer != null).ToList(), "Customer");
            txtTransferingReason.LoadSuggest(entLeadTransfer.Where(x => x.Reason != null).ToList(), "Reason");

            #region Employee -- Assigned By and Assigned To
            List<Employee> entEmployees = dbCRM.Employees.ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbTransferingFrom.DataSource = entEmployees;
            cmbTransferingFrom.DisplayMember = "Name";
            cmbTransferingFrom.ValueMember = "id";
            cmbTransferingTo.DataSource = entEmployees;
            cmbTransferingTo.DisplayMember = "Name";
            cmbTransferingTo.ValueMember = "id";
            #endregion

        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDeatil.Checked)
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
            sFilterCriteria = (txtLeadVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLeadVoucher + " = " + txtLeadVoucher.Text) : sFilterCriteria;
            sFilterCriteria = (txtCustomer.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + txtCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (cmbTransferingFrom.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgTransferingFrom + " = " + cmbTransferingFrom.Text) : sFilterCriteria;
            sFilterCriteria = (cmbTransferingTo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgTransferingTo + " = " + cmbTransferingTo.Text) : sFilterCriteria;
            sFilterCriteria = (txtTransferingReason.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgTransferingReason + " = " + txtTransferingReason.Text) : sFilterCriteria;

        }
        #endregion

        #region Form Events
        private void frmLeadTransfer_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtSummary.Checked = true;
        }
        #endregion

        private void frmLeadTransfer_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptLeadTransferSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgLeadTransfer + " " + MessageKeys.MsgReport;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgReport + " " + MessageKeys.MsgLeadTransfer + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;


                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("LeadVoucher", txtLeadVoucher.Text));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("Customer", txtCustomer.Text == MessageKeys.MsgAll ? "" : txtCustomer.Text));
                    sqlParameters.Add(new SqlParameter("TransferingFrom", cmbTransferingFrom.SelectedIndex));
                    sqlParameters.Add(new SqlParameter("TransferingTo", cmbTransferingTo.SelectedIndex));
                    sqlParameters.Add(new SqlParameter("TransferingReason", txtTransferingReason.Text));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_LeadTransferSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsLeadTransferSummary";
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
    }
}
