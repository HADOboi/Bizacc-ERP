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
using Microsoft.Reporting.WinForms;

namespace atACC.ANI.Reports
{
    public partial class BankReconciliationReport : atReportFormBase
    {
        #region Constructor
        public BankReconciliationReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _LedgerCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        List<AccountGroup> mvAccountGroups;
        List<AccountLedger> mvAccountLedger;
        AccountLedger BankAccount;
        Branch mvBranch;
        MasterValue mvInstrumentType;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBankAccount()
        {
            try
            {
                List<AccountLedger> BankAccounts = aniHelper.GetAllAccounts().Where(x => x.FK_AccountGroupID == 26).ToList();
                BankAccount = new AccountLedger();
                BankAccount.id = 0;
                BankAccount.LedgerCode = "0";
                BankAccount.LedgerName = MessageKeys.MsgAll;
                BankAccounts.Insert(0, BankAccount);
                objLib.fnFillCombo(ref cmbBankAccount, BankAccounts, "LedgerName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccountLedger()
        {
            try
            {
                mvAccountLedger = aniHelper.GetAllAccounts().OrderBy(x => x.LedgerName).ToList();
                cmbAccountLedger.DataSource = mvAccountLedger;
                cmbAccountLedger.DisplayMember = "LedgerName";
                cmbAccountLedger.ValueMember = "id";
                cmbAccountLedger.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableAccountLedger()
        {
            try
            {
                cmbAccountLedger.Enabled = true;
                lblAccountLedger.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DisableAccountLedger()
        {
            try
            {
                cmbAccountLedger.SelectedIndex = -1;
                cmbAccountLedger.Enabled = false;
                lblAccountLedger.Enabled = false;
            }
            catch
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            try
            {
                sFilterCriteria = "";                
                sFilterCriteria = (rbtTransactionDate.Checked)? (MessageKeys.MsgTransaction + " "):(MessageKeys.MsgChequeDate + " ");
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                sFilterCriteria = (cmbBankAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBankAccount+ " = " + cmbBankAccount.Text) : sFilterCriteria;
                sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + " " + txtAmountFrom.Text + " " + MessageKeys.MsgAnd + " " + txtAmountTo.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAccountLedger.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbAccountLedger.Text) : sFilterCriteria;
                if (rbtAllTransactionType.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgTransactionType + " = " + MessageKeys.MsgAll;
                }
                if (rbtReceipt.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgTransactionType + " = " + MessageKeys.MsgReceipt;
                }
                if (rbtPayment.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgTransactionType + " = " + MessageKeys.MsgPayments;
                }
            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void BankReconciliationReport_Load(object sender, EventArgs e)
        {
            try
            {                
                PopulateBankAccount();                            
                PopulateAccountLedger();                
                DisableAccountLedger();                
                ucrDatePicker.Initialise();
                rbtAllAccountLedger.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtAccountLedger_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAccountLedger.Checked == true)
                {
                    EnableAccountLedger();
                }
                else if (rbtAccountLedger.Checked == false)
                {
                    DisableAccountLedger();
                    cmbAccountLedger.SelectedValue = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events
        private void BankReconciliationReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (chkIsStatement.Checked)
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankReconciliationStatement.rdlc";
                else
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankReconciliation.rdlc";
                string sReportCaption;
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgReport;
                }
                else
                {
                    sReportCaption = MessageKeys.MsgReport + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                }
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();                
                sqlParameters.Add(new SqlParameter("BankID", cmbBankAccount.Text == MessageKeys.MsgAll ? 0 : cmbBankAccount.SelectedValue));
                sqlParameters.Add(new SqlParameter("AccountLedgerID", cmbAccountLedger.Text == "" ? 0 : cmbAccountLedger.SelectedValue));
                if (rbtAllTransactionType.Checked == true)
                {
                    sqlParameters.Add(new SqlParameter("RecieptOrPayment", "0"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("RecieptOrPayment", rbtReceipt.Checked ? 392 : 391));
                }
                sqlParameters.Add(new SqlParameter("TransactionOrChequeDate", rbtChequeDate.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
                sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                sqlParameters.Add(new SqlParameter("IsStatement", chkIsStatement.Checked));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPBankReconciliation", sqlParameters);
                if (chkIsStatement.Checked)
                {
                    ds.Tables[0].TableName = "dsBankReconciliation1";
                    ds.Tables[1].TableName = "dsBankReconciliation2";
                }
                else
                {
                    ds.Tables[0].TableName = "dsBankReconciliation";
                }
                e.DataSource = ds;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }

        }
        #endregion

        private void BankReconciliationReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            if (chkIsStatement.Checked)
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankReconciliationStatement.rdlc";
            else
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBankReconciliation.rdlc";

        }
    }
}
