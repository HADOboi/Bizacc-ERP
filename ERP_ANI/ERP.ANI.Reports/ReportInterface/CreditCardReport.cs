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

namespace atACC.ANI.Reports
{
    public partial class CreditCardReport : atReportFormBase
    {
        #region Constructor
        public CreditCardReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch mvBranch;
        AccountLedger LedgerName;
        MasterValue CardType;
        Employee Salesman;
        List<Branch> mvBranches;
        List<AccountLedger> AccountLedgers;
        List<AccountLedger> Banks;
        List<MasterValue> CardTypes;
        List<Employee> Salesmen;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateParty()
        {
            try
            {
                AccountLedgers = db.AccountLedgers.ToList();
                LedgerName = new AccountLedger();
                LedgerName.id = 0;
                LedgerName.LedgerName = MessageKeys.MsgAll;
                AccountLedgers.Insert(0, LedgerName);
                objLib.fnFillCombo(ref cmbLedger, AccountLedgers, "LedgerName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBank()
        {
            try
            {
                Banks = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26).ToList();
                LedgerName = new AccountLedger();
                LedgerName.id = 0;
                LedgerName.LedgerName = MessageKeys.MsgAll;
                Banks.Insert(0, LedgerName);
                objLib.fnFillCombo(ref cmbBank, Banks, "LedgerName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCardType()
        {
            try
            {
                CardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).ToList();
                CardType = new MasterValue();
                CardType.id = 0;
                CardType.Description = MessageKeys.MsgAll;
                CardTypes.Insert(0, CardType);
                objLib.fnFillCombo(ref cmbCardType, CardTypes, "Description", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSalesman()
        {
            try
            {
                Salesmen = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).ToList();
                Salesman = new Employee();
                Salesman.id = 0;
                Salesman.Name = MessageKeys.MsgAll;
                Salesmen.Insert(0, Salesman);
                objLib.fnFillCombo(ref cmbSalesman, Salesmen, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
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
            try
            {
                sFilterCriteria = ""; 
                sFilterCriteria = MessageKeys.MsgSearchBy;
                if (chkSales.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSales;
                }
                if (chkPOS.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPOS;
                }
                if (chkPurchase.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPurchase;
                }
                if (chkBankReceipt.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBankReceipt;
                }
                if (chkBankPayment.Checked)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBankPayment;
                }
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                sFilterCriteria = (cmbLedger.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbLedger.Text) : sFilterCriteria;
                sFilterCriteria = (cmbBank.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + cmbBank.Text) : sFilterCriteria;                
                sFilterCriteria = (cmbCardType.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgCardType + " = " + cmbCardType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbSalesman.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesman + " = " + cmbSalesman.Text) : sFilterCriteria;
                sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void CreditCardReport_Load(object sender, EventArgs e)
        {
            PopulateParty();
            PopulateBank();
            PopulateCardType();
            PopulateSalesman();
            PopulateBranch();
            ucrDatePicker.Initialise();
        }
        #endregion

        #region Framework Events
        private bool CreditCardReport_atValidate(object source)
        {
            try
            {
                if (!chkSales.Checked && !chkPOS.Checked && !chkPurchase.Checked && !chkBankReceipt.Checked && !chkBankPayment.Checked)
                {
                    errProvider.SetError(lblSearchBy, MessageKeys.MsgAtleastOneOptionMustBeSelected);
                    return false;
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
        private void CreditCardReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCreditCardReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCreditCardReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgCreditCardReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("fromdate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("todate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("cardtype", cmbCardType.SelectedValue));
                sqlParameters.Add(new SqlParameter("Party", cmbLedger.SelectedValue));
                sqlParameters.Add(new SqlParameter("bank", cmbBank.SelectedValue));
                sqlParameters.Add(new SqlParameter("salesmanid", cmbSalesman.SelectedValue));
                sqlParameters.Add(new SqlParameter("branchid", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("Sales", chkSales.Checked ? 1 :0));
                sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Purchase", chkPurchase.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Receipt", chkBankReceipt.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Payment", chkBankPayment.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCreditCardReport", sqlParameters);
                ds.Tables[0].TableName = "dsCreditCardReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CreditCardReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCreditCardReport.rdlc";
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
