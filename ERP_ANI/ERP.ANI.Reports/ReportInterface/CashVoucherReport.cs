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
    public partial class CashVoucherReport : atReportFormBase
    {
        #region Constructor
        public CashVoucherReport()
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
        List<Employee> entCashiers;
        AccountLedger CashAccount;
        Employee cashier;
        Branch mvBranch;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCashAccount()
        {
            try
            {
                List<AccountLedger> CashAccounts = aniHelper.GetAllAccounts().Where(x => x.FK_AccountGroupID == 27).ToList();
                CashAccount = new AccountLedger();
                CashAccount.id = 0;
                CashAccount.LedgerCode = "0";
                CashAccount.LedgerName = MessageKeys.MsgAll;
                CashAccounts.Insert(0, CashAccount);
                objLib.fnFillCombo(ref cmbCashAccount, CashAccounts, "LedgerName", "id");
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
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTransactionType()
        {
            try
            {
                if (cmbTransactionType.Visible == true)
                {
                    if (rbtCashReceipt.Checked)
                    {
                        var mvReceiptTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTReceiptType);
                        var mvReceiptType = new MasterValue();
                        mvReceiptType.id = 0;
                        mvReceiptType.Description = MessageKeys.MsgAll;
                        mvReceiptTypes.Insert(0, mvReceiptType);
                        objLib.fnFillCombo(ref cmbTransactionType, mvReceiptTypes, "Description", "id");
                    }
                    else if (rbtCashPayment.Checked)
                    {
                        var mvPaymentTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPaymentType);
                        var mvPaymentType = new MasterValue();
                        mvPaymentType.id = 0;
                        mvPaymentType.Description = MessageKeys.MsgAll;
                        mvPaymentTypes.Insert(0, mvPaymentType);
                        objLib.fnFillCombo(ref cmbTransactionType, mvPaymentTypes, "Description", "id");
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateVouchers()
        {
            try
            {
                if (rbtCashReceipt.Checked == true)
                {
                    var mvCashReceipt = db.CashHDRs.Where(x => x.FK_MVMode == (int)ENMVMTVoucherMode.Receipt).Select(x => new { VoucherNo = x.VoucherNo}).ToList();
                    txtVoucherNumber.LoadSuggest(mvCashReceipt, "VoucherNo");
                }
                else if (rbtCashPayment.Checked == true)
                {
                    var mvCashPayment = db.CashHDRs.Where(x => x.FK_MVMode == (int)ENMVMTVoucherMode.Payment).Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                    txtVoucherNumber.LoadSuggest(mvCashPayment, "VoucherNo");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCashier()
        {
            try
            {
                if (GlobalFunctions.blnShowSalesmanAndServicemansInCashier)
                {
                    entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                                || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).Where(x => (GlobalFunctions.blnFilterBranchInMasters == false
                                || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                }
                else
                {
                    entCashiers = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier)
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .OrderBy(x => x.Name).ToList();

                }
                cashier = new Employee();
                cashier.id = 0;
                cashier.Code = "0";
                cashier.Name = MessageKeys.MsgAll;
                entCashiers.Insert(0, cashier);
                objLib.fnFillCombo(ref cmbCashier, entCashiers, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAnalysisType()
        {
            try
            {
                if (cmbAnalysisType.Visible == true)
                {
                    List<MasterValue> mvMasterValue = db.MasterValues.ToList();
                    var mvAnalysisTypes = mvMasterValue.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                    var mvAnalysisType = new MasterValue();
                    mvAnalysisType.id = 0;
                    mvAnalysisType.Description = MessageKeys.MsgAll;
                    mvAnalysisTypes.Insert(0, mvAnalysisType);
                    objLib.fnFillCombo(ref cmbAnalysisType, mvAnalysisTypes, "Description", "id");
                }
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
        private void PopulateAccountGroup()
        {
            try
            {
                mvAccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                cmbAccountGroup.DataSource = mvAccountGroups;
                cmbAccountGroup.DisplayMember = "GroupName";
                cmbAccountGroup.ValueMember = "id";
                cmbAccountGroup.SelectedValue = 0;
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
        private void EnableAccountGroup()
        {
            try
            {
                cmbAccountGroup.Enabled = true;
                lblAccountGroup.Enabled = true;
            }
            catch
            {
                throw;
            }
        }
        private void DisableAccountLedger()
        {
            try
            {
                cmbAccountLedger.Enabled = false;
                lblAccountLedger.Enabled = false;
            }
            catch
            {
                throw;
            }
        }
        private void DisableAccountGroup()
        {
            try
            {
                cmbAccountGroup.Enabled = false;
                lblAccountGroup.Enabled = false;
            }
            catch
            {
                throw;
            }
        }
        private void EnableBasedOnSettings()
        {
            try
            {
                //pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInCashVoucher);
                lblTransactionType.Visible = cmbTransactionType.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ShowReceiptType)
                                                                        || GlobalFunctions.GetANISettings((int)ENANISettings.ShowPaymentType);
                lblAnalysisType.Visible = cmbAnalysisType.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetSubReportConditions()
        {
            try
            {
                _AnalysisCondition.Clear();
                _LedgerCondition.Clear();
                if (cmbAnalysisType.Visible == true && cmbAnalysisType.Text.Trim() != MessageKeys.MsgAll)
                {
                    _AnalysisCondition.Append(" AnalysisType = '" + cmbAnalysisType.Text + "'And");
                }
                if (_AnalysisCondition.ToString() != string.Empty)
                {
                    _AnalysisCondition.Remove(_AnalysisCondition.ToString().Length - 3, 3);
                }
                if (cmbAccountLedger.Text.Trim() != string.Empty && rbtAccountLedger.Checked)
                {
                    _LedgerCondition.Append(" AccountName = '" + cmbAccountLedger.Text + "'And");
                }
                if (_LedgerCondition.ToString() != string.Empty)
                {
                    _LedgerCondition.Remove(_LedgerCondition.ToString().Length - 3, 3);
                }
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
                sFilterCriteria = (rbtCashReceipt.Checked) ? ("\n" + MessageKeys.MsgCashReceipt) : ("\n" + MessageKeys.MsgCashPayment);
                sFilterCriteria = (rbtSummarised.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSummary + " " + MessageKeys.MsgReport) : (sFilterCriteria + "\n" + MessageKeys.MsgDetail + " " + MessageKeys.MsgReport);
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
                sFilterCriteria = (cmbCashAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashAccount + " = " + cmbCashAccount.Text) : sFilterCriteria;
                sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;

                sFilterCriteria = (cmbCashier.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgCashier + " = " + cmbCashier.Text) : sFilterCriteria;
                sFilterCriteria = (cmbTransactionType.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgTransactionType + " = " + cmbTransactionType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + cmbAnalysisType.Text) : sFilterCriteria;
                sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAccountLedger.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbAccountLedger.Text) : sFilterCriteria;
                sFilterCriteria = (cmbAccountGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccountGroup.Text) : sFilterCriteria;
                if (rbtCompany.Visible)
                {
                    sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
                }
                if (atPanel2.Visible == true && rbtAllForSanctionedOrNot.Checked == false)
                {
                    sFilterCriteria = (rbtSanctioned.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSanctioned) : (sFilterCriteria + "\n" + MessageKeys.MsgNotSanctioned);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void CashVoucherReport_Load(object sender, EventArgs e)
        {
            try
            {
                EnableBasedOnSettings();
                PopulateCashAccount();
                PopulateBranch();
                PopulateTransactionType();
                PopulateVouchers();
                PopulateCashier();
                PopulateAccountLedger();
                PopulateAccountGroup();
                ucrDatePicker.Initialise();
                DisableAccountGroup();
                DisableAccountLedger();
                grpLedger.Enabled = pnlSearchCriteria.Enabled = false;
                lblAnalysisType.Enabled = cmbAnalysisType.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCashReceipt_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtVoucherNumber.Clear();
                PopulateTransactionType();
                PopulateVouchers();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtDetailed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateAnalysisType();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAccountLedger_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAccountLedger.Checked == true)
            {
                EnableAccountLedger();
            }
            else if (rbtAccountLedger.Checked == false)
            {
                cmbAccountLedger.SelectedIndex = -1;
                DisableAccountLedger();
            }
        }
        private void rbtAccountGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAccountGroup.Checked == true)
            {
                EnableAccountGroup();
            }
            else if (rbtAccountGroup.Checked == false)
            {
                cmbAccountGroup.SelectedIndex = -1;
                DisableAccountGroup();
            }
        }
        private void rbtSummarised_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                rbtAll.Checked = true;
                grpLedger.Enabled= pnlSearchCriteria.Enabled = false;
                lblAnalysisType.Enabled = cmbAnalysisType.Enabled = false;
            }
            else if (rbtDetailed.Checked == true)
            {
                PopulateAnalysisType();
                grpLedger.Enabled = pnlSearchCriteria.Enabled = true;
                lblAnalysisType.Enabled = cmbAnalysisType.Enabled = true;
            }
        }
        #endregion

        #region Framework Events
        private void CashVoucherReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        if (rbtCashReceipt.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgCashReceipt;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgCashPayment;
                        }
                    }
                    else
                    {
                        if (rbtCashReceipt.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgCashReceipt + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgCashPayment + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }

                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("CashReceipt", rbtCashReceipt.Checked == true ? 1 :0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text.Trim() == "" ? (object)DBNull.Value : txtVoucherNumber.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("CashAccountID", cmbCashAccount.Text == MessageKeys.MsgAll ? 0 : cmbCashAccount.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text == MessageKeys.MsgAll ? 0 : cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("TransactionTypeID", cmbTransactionType.Visible && cmbTransactionType.Text != MessageKeys.MsgAll ? cmbTransactionType.SelectedValue :0 ));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("Sanctioned",rbtSanctioned.Checked ? 1:0));
                    sqlParameters.Add(new SqlParameter("NotSanctioned", rbtNotSanctioned.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("CashierID", cmbCashier.Text == MessageKeys.MsgAll ? 0 : cmbCashier.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashVoucherSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsCashVoucherSummary";
                    if (ds.Tables[0].Rows.Count >= 1)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtDetailed.Checked == true || rbtDetailed_2.Checked == true)
                {
                    //SetSubReportConditions();
                    if(rbtDetailed.Checked)
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherDetail.rdlc";
                    else
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherDetail_2.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        if (rbtCashReceipt.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgCashReceipt;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgCashPayment;
                        }
                    }
                    else
                    {
                        if (rbtCashReceipt.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgCashReceipt + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgCashPayment + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }

                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("CashReceipt", rbtCashReceipt.Checked == true ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text.Trim() == "" ? (object)DBNull.Value : txtVoucherNumber.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("CashAccountID", cmbCashAccount.Text == MessageKeys.MsgAll ? 0 : cmbCashAccount.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text == MessageKeys.MsgAll ? 0 : cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("TransactionTypeID", cmbTransactionType.Visible && cmbTransactionType.Text != MessageKeys.MsgAll ? cmbTransactionType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("Sanctioned", rbtSanctioned.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("NotSanctioned", rbtNotSanctioned.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("LedgerID", cmbAccountLedger.Text == "" ? 0 : cmbAccountLedger.SelectedValue));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbAccountGroup.Text == "" ? 0 : cmbAccountGroup.SelectedValue));
                    sqlParameters.Add(new SqlParameter("AnalysisID", cmbAnalysisType.Visible && cmbAnalysisType.Text != MessageKeys.MsgAll ? cmbAnalysisType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("CashierID", cmbCashier.Text == MessageKeys.MsgAll ? 0 : cmbCashier.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    if(rbtDetailed.Checked)
                        ds = sqlh.ExecuteProcedure("SPCashVoucherDetail", sqlParameters);
                    else
                        ds = sqlh.ExecuteProcedure("SPCashVoucherDetail_2", sqlParameters);
                    ds.Tables[0].TableName = "dsCashVoucherDetail";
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
        private void CashVoucherReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {

            try
            {
                int sHDRID = e.Parameters["HDRID"].Values[0].ToInt32();
                int sComCur = e.Parameters["ComCur"].Values[0].ToInt32();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsCashVoucherDetailSub")
                {
                    int sLedgerID = e.Parameters["LedgerID"].Values[0].ToInt32();
                    int sGroupID = e.Parameters["GroupID"].Values[0].ToInt32();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("LedgerID", sLedgerID));
                    sqlParameters.Add(new SqlParameter("GroupID", sGroupID));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashVoucherDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsLedgerDetail = new DataSet();
                    DataTable dtLedgerDetail = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_LedgerCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtLedgerDetail = rows.CopyToDataTable();
                    }
                    dtLedgerDetail.TableName = "dsCashVoucherDetailSub";
                    dsLedgerDetail.Tables.Add(dtLedgerDetail);
                    ReportDataSource rds = new ReportDataSource("dsCashVoucherDetailSub", dsLedgerDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dsCashVoucherDetailAllocationSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashVoucherDetailAllocationSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCashVoucherDetailAllocationSub";
                    ReportDataSource rds1 = new ReportDataSource("dsCashVoucherDetailAllocationSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
                else if (e.DataSourceNames[0] == "dsCashVoucherDetailAnalysisSub")
                {
                    int sAnalysisID = e.Parameters["AnalysisID"].Values[0].ToInt32();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("AnalysisID", sAnalysisID));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCashVoucherDetailAnalysisSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCashVoucherDetailAnalysisSub";
                    ReportDataSource rds1 = new ReportDataSource("dsCashVoucherDetailAnalysisSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void CashVoucherReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    if (rbtCashReceipt.Checked)
                    {
                        aniHelper.DrillDownTransaction(EnContextID.ANI_CashReceiptView, rowid.ToInt32());
                    }
                    else if (rbtCashPayment.Checked)
                    {
                        aniHelper.DrillDownTransaction(EnContextID.ANI_CashPaymentView, rowid.ToInt32());
                    }
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_CashHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void CashVoucherReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherDetail.rdlc";
                }
                else
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCashVoucherDetail_2.rdlc";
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
