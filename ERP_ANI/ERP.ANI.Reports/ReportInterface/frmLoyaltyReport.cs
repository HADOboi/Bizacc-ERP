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
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
using atACC.ANI.Transactions.SubForms;

namespace atACC.ANI.Reports
{
    public partial class frmLoyaltyReport : atReportFormBase
    {
        #region Constructor
        public frmLoyaltyReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        string chCurrentMobileNoKey;
        List<AccountLedger> entCashOrParty;
        List<Branch> mvBranches;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                mvBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (txtPartyName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtPartyName.Text) : sFilterCriteria;
            sFilterCriteria = (txtMobileNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobile + " = " + txtMobileNumber.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            
        }
        #endregion

        #region User Defined Functions
        private void PartyEnabled()
        {
            try
            {
                grpPartyWise.Enabled = true;
                txtMobileNumber.Clear();
                grpMobileNumberwise.Enabled = false;
            }
            catch (Exception)
            {                
                throw;
            }
        }

        private void MobileNumberEnabled()
        {
            try
            {
                grpMobileNumberwise.Enabled = true;
                txtPartyName.Clear();
                grpPartyWise.Enabled = false;
            }
            catch (Exception)
            {
                
                throw;
            }

        }

        private void AllEnabled()
        {
            try
            {
                txtMobileNumber.Clear();
                txtPartyName.Clear();
                grpPartyWise.Enabled = false;
                grpMobileNumberwise.Enabled = false;
            }
            catch (Exception)
            {
                
                throw;
            }

        }

        #endregion

        #region Form Events
        private void txtMobileNumber_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                if (chCurrentMobileNoKey == "") { return; }
                e.Handled = true;
                LoyaltyCustomerSearchView frm = new LoyaltyCustomerSearchView(chCurrentMobileNoKey, true, txtMobileNumber.Text.ToInt32());
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtMobileNumber.Text = frm.SelectedMobileNo;
                    txtMobileNumber.Tag = frm.SelectedCustomerID;
                    SendKeys.Send("{Tab}");
                    SendKeys.Send("{Tab}");
                }
                chCurrentMobileNoKey = "";

            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPartyName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 1, 1, 1);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtPartyName.Text = frm.SelectedPartyName;
                    txtPartyName.Tag = frm.SelectedAccountID;
                    txtPartyName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtPartyName.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtMobileNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            chCurrentMobileNoKey = e.KeyChar.ToString();
        }        
        private void frmLoyaltyReport_Load(object sender, EventArgs e)
        {
            txtPartyName.Focus();
            grpMobileNumberwise.Enabled = false;
            PopulateBranch();
            ucrDatePicker.Initialise();
        }
        private void rbtPartyWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtPartyWise.Checked == true)
                {
                    PartyEnabled();
                }
            }
            catch (Exception)
            {                
                throw;
            }
        }
        private void rbtMobileNumberWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtMobileNumberWise.Checked == true)
                {
                    MobileNumberEnabled();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAll.Checked == true)
                {
                    AllEnabled();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmLoyaltyReport_atValidate(object source)
        {
            try
            {
                if (rbtPartyWise.Checked == true && txtPartyName.Text.Trim() == "")
                {
                    errProvider.SetError(txtPartyName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtMobileNumberWise.Checked == true && txtMobileNumber.Text.Trim() == "")
                {
                    errProvider.SetError(txtMobileNumber, MessageKeys.MsgMustBeEntered); return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }

        private void frmLoyaltyReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptLoyaltyReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + "تقرير الولاء";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = "Loyalty Report" + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("PartyID", rbtPartyWise.Checked ? txtPartyName.Tag : "0"));
                sqlParameters.Add(new SqlParameter("CustomerID", rbtMobileNumberWise.Checked ? txtMobileNumber.Tag : "0"));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("FinancialPeriodID", GlobalFunctions.CurrentFiscalPeriodID));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SpLoyaltyReport", sqlParameters);
                ds.Tables[0].TableName = "dsLoyaltyReport";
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
        #endregion
    }
}
