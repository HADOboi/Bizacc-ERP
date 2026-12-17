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
    public partial class frmAdvancePayment : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmAdvancePayment()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            var entAdvancePaymentHDR = dbCRM.AdvancePaymentHDRs.Select(x => new { VoucherNo = x.VoucherNo, Comments = x.Comments}).ToList();
            txtVoucher.LoadSuggest(entAdvancePaymentHDR, "VoucherNo");
            txtComments.LoadSuggest(entAdvancePaymentHDR.Where(x => x.Comments != null).ToList(), "Comments");  
     
            #region Cashier
            List<Employee> entEmployees = dbCRM.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier).Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Add(entEmployee);
            cmbCashier.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbCashier.DisplayMember = "Name";
            cmbCashier.ValueMember = "id";
            #endregion

            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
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
            sFilterCriteria = (txtDealVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgDealVoucher + " = " + txtDealVoucher.Text) : sFilterCriteria;
            sFilterCriteria = (txtVoucher.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucher.Text) : sFilterCriteria; 
            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCashier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashier + " = " + cmbCashier.Text) : sFilterCriteria;
            sFilterCriteria = (txtComments.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgComments + " = " + txtComments.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmAdvancePayment_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            ucrDatePicker.Initialise();
            rbtSummary.Checked = true;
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
        private void frmAdvancePayment_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptAdvancePaymentReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgAdvancePayment;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgAdvancePayment + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucher.Text));
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("Cashier", cmbCashier.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Comments", txtComments.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_AdvancePaymentReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsAdvancePaymentReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptAdvancePaymentReportDetail.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgAdvancePayment;
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgAdvancePayment + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("DealVoucherID", txtDealVoucher.Text != string.Empty ? txtDealVoucher.Tag : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucher.Text));
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                    sqlParameters.Add(new SqlParameter("Cashier", cmbCashier.SelectedValue));
                    sqlParameters.Add(new SqlParameter("Comments", txtComments.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper3 sqlh = new SqlHelper3();
                    ds = sqlh.ExecuteProcedure("SPCRM_AdvancePaymentReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsAdvancePaymentReportDetail";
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
        private void frmAdvancePayment_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.CRM_frmAdvancePayment, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmAdvancePayment_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummary.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptAdvancePaymentReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptAdvancePaymentReportDetail.rdlc";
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
