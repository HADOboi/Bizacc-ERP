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
using atACC.Framework.NepaliDateConversion;

namespace atACC.ANI.Reports
{
    public partial class frmServiceSalesOrderReport : atReportFormBase
    {
        #region Constructor
        public frmServiceSalesOrderReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        public int selectedProductID;
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Employee entEmployee;
        AccountLedger entAccountLedger;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulatePartyCashandSupplier()
        {
            try
            {
                ChkPartyGroup.Enabled = true;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    List<Party> entParty = db.Parties.ToList();
                    List<AccountLedger> entCachAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                    var PartyandCashAccount = entParty.Select(x => new { Name = x.Name }).Union(entCachAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                    txtParty.LoadSuggest(PartyandCashAccount, "Name");
                }
                else
                {
                    lblParty.Text = MessageKeys.MsgPartyAndSupplier;
                    List<Party> entParty = db.Parties.ToList();
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    List<AccountLedger> entCashAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                    var PartyCashandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).Union(entCashAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                    txtParty.LoadSuggest(PartyCashandSupplierNames, "Name");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCommonSearchingValues()
        {
            try
            {
                //**Party Group**//
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    CmbPartyGroup.DataSource = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                    CmbPartyGroup.DisplayMember = "PartyGroup";
                    CmbPartyGroup.ValueMember = "id";
                    CmbPartyGroup.SelectedIndex = -1;
                }
                else
                {
                    ChkPartyGroup.Text = MessageKeys.MsgGroupWise;
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                    var PartyandSupplierGroups = SupplierGroup.Select(x => new { Name = x.SupplierGroup }).Union(PartyGroup.Select(x => new { Name = x.PartyGroup })).ToList();
                    CmbPartyGroup.DataSource = PartyandSupplierGroups;
                    CmbPartyGroup.DisplayMember = "Name";
                    CmbPartyGroup.SelectedIndex = -1;
                }
                //**Service**//
                List<Service> Service = db.Services.ToList();
                txtServiceName.LoadSuggest(Service, "ServiceName");

                //**Partys Name**//
                List<ServiceSalesOrderHDR> PartyName = db.ServiceSalesOrderHDRs.ToList();
                txtPartysName.LoadSuggest(PartyName, "PartysName");

                //**MobileNumber**//
                List<ServiceSalesOrderHDR> Mobile = db.ServiceSalesOrderHDRs.ToList();
                txtMobile.LoadSuggest(Mobile, "MobileNumber");

                //**Remarks*//
                List<ServiceSalesOrderHDR> Remarks = db.ServiceSalesOrderHDRs.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");

                //**ServiceSalesAccount**//
                List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 50).ToList();
                entAccountLedger = new AccountLedger();
                entAccountLedger.id = 0;
                entAccountLedger.LedgerCode = "0";
                entAccountLedger.LedgerName = MessageKeys.MsgAll;
                entAccountLedgers.Insert(0, entAccountLedger);
                objLib.fnFillCombo(ref CmbSalesAccount, entAccountLedgers, "LedgerName", "LedgerCode");

                //**Serviceman**//
                List<Employee> entEmployees = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
                entEmployee = new Employee();
                entEmployee.id = 0;
                entEmployee.Code = "0";
                entEmployee.Name = MessageKeys.MsgAll;
                entEmployees.Insert(0, entEmployee);
                objLib.fnFillCombo(ref CmbServiceman, entEmployees, "Name", "id");

                List<MasterValue> mvMasterValue = db.MasterValues.ToList();
                //**AnalysisType**//
                var entAnalysisTypes = mvMasterValue.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                var entAnalysisType = new MasterValue();
                entAnalysisType.id = 0;
                entAnalysisType.Name = MessageKeys.MsgAll;
                entAnalysisTypes.Insert(0, entAnalysisType);
                objLib.fnFillCombo(ref CmbAnalysisType, entAnalysisTypes, "Name", "id");

                //**ServiceType**//
                var entSalesTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType).ToList();
                var entSalesType = new MasterValue();
                entSalesType.id = 0;
                entSalesType.Name = MessageKeys.MsgAll;
                entSalesTypes.Insert(0, entSalesType);
                objLib.fnFillCombo(ref cmbServiceSalesType, entSalesTypes, "Name", "id");

                //**ServiceGroup**//
                cmbServiceGroup.DataSource = db.ServiceGroups.ToList();
                cmbServiceGroup.DisplayMember = "Name";
                cmbServiceGroup.ValueMember = "id";
                cmbServiceGroup.SelectedIndex = -1;

                //**VoucherNumber**//
                List<ServiceSalesOrderHDR> entServiceSales = db.ServiceSalesOrderHDRs.ToList();
                txtVoucherNo.LoadSuggest(entServiceSales, "VoucherNo");


            }
            catch (Exception)
            {
                throw;
            }
        }
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {

                //**PanelSanctionRequired**//     
                pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServiceSalesOrder);
                //**AnalysisType Visiblity will check in the rbtDetailed_Checked Changed Event.
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ClearAllFileds()
        {
            try
            {
                txtParty.Text = "";
                ChkPartyGroup.Checked = false;
                txtAmountFrom.Text = "";
                txtAmountTo.Text = "";
                foreach (Control c in pnlMain.Controls)
                {
                    if (c is TextBoxExt)
                    {
                        TextBoxExt textbox = c as TextBoxExt;
                        if (textbox != null)
                        {
                            textbox.Text = "";
                        }
                    }
                    else if (c is ComboBoxExt)
                    {
                        ComboBoxExt Combobox = c as ComboBoxExt;
                        if (Combobox.SelectedValue.ToString2().ToInt32() != 0)
                        {
                            Combobox.SelectedIndex = 0;
                        }
                    }
                    else if (c is atCheckBox)
                    {
                        atCheckBox CheckBox = c as atCheckBox;
                        if (CheckBox.Checked == true)
                        {
                            CheckBox.Checked = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SummaryReportFormStyle()
        {
            try
            {
                PnlForDetail.Enabled = false;
                pnlSearchByAdvanced.Visible = false;
                txtVoucherNo.Text = "";
                txtServiceName.Text = "";
                chkServiceGroup.Checked = false;
                lblAnalysisType.Visible = false;
                CmbAnalysisType.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void DetailedReportFormStyle()
        {
            try
            {
                PnlForDetail.Enabled = true;
                pnlSearchByAdvanced.Visible = true;
                rbtServiceWise.Checked = true;
                GrpVoucherNoWise.Enabled = false;
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    lblAnalysisType.Visible = true;
                    CmbAnalysisType.Visible = true;
                }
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
                _ProductwiseCondition.Clear();
                if (CmbAnalysisType.Visible == true && CmbAnalysisType.Text.Trim() != MessageKeys.MsgAll)
                {
                    _AnalysisCondition.Append(" AnalysisType = '" + CmbAnalysisType.Text + "'And");
                }
                if (_AnalysisCondition.ToString() != string.Empty)
                {
                    _AnalysisCondition.Remove(_AnalysisCondition.ToString().Length - 3, 3);
                }
                if (txtServiceName.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" ProductName = '" + txtServiceName.Text + "'And");
                }
                if (_ProductwiseCondition.ToString() != string.Empty)
                {
                    _ProductwiseCondition.Remove(_ProductwiseCondition.ToString().Length - 3, 3);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummarised.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetail.Checked)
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

            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (ChkPartyGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + CmbPartyGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtPartysName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartysName + " = " + txtPartysName.Text) : sFilterCriteria;
            sFilterCriteria = (txtMobile.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtMobile.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;

            sFilterCriteria = (CmbSalesAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesAccount + " = " + CmbSalesAccount.Text) : sFilterCriteria;
            sFilterCriteria = (CmbServiceman.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceMan + " = " + CmbServiceman.Text) : sFilterCriteria;
            sFilterCriteria = (cmbServiceSalesType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesType + " = " + cmbServiceSalesType.Text) : sFilterCriteria;

            sFilterCriteria = (CmbAnalysisType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysisType + " = " + CmbAnalysisType.Text) : sFilterCriteria;
            sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
            if (rbtDetail.Checked)
            {
                sFilterCriteria = (txtServiceName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgService + " = " + txtServiceName.Text) : sFilterCriteria;
                sFilterCriteria = (chkServiceGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup + " = " + cmbServiceGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtVoucherNo.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNo.Text) : sFilterCriteria;

            }
            if (pnlSearchByCommon.Visible == true && rbtAll.Checked == false)
            {
                sFilterCriteria = (rbtCredit.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCredit) : (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCash);
            }
            if (pnlSanctionStatus.Visible == true && rbtAllForSanctionedOrNot.Checked == false)
            {
                sFilterCriteria = (rbtSanctioned.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSanctioned) : (sFilterCriteria + "\n" + MessageKeys.MsgNotSanctioned);
            }

        }
        #endregion 

        #region Form events
        private void FrmServiceSalesOrderReport_Load(object sender, EventArgs e)
        {
            try
            {
                rbtSummarised.Checked = true;
                SummaryReportFormStyle();
                PopulatePartyCashandSupplier();
                PopulateCommonSearchingValues();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtSummarised_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SummaryReportFormStyle();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtDetail_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                DetailedReportFormStyle();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtServiceWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpServiceWise.Enabled = true;
                GrpVoucherNoWise.Enabled = false;
                txtVoucherNo.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtVoucherNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpServiceWise.Enabled = false;
                GrpVoucherNoWise.Enabled = true;
                chkServiceGroup.Checked = false;
                txtServiceName.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ChkPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkPartyGroup.Checked == true)
                {
                    CmbPartyGroup.Enabled = true;
                    lblParty.Enabled = false;
                    txtParty.Enabled = false;
                    txtParty.Text = "";
                }
                else
                {
                    CmbPartyGroup.Enabled = false;
                    CmbPartyGroup.SelectedIndex = -1;
                    lblParty.Enabled = true;
                    txtParty.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void chkServiceGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkServiceGroup.Checked == true)
                {
                    cmbServiceGroup.Enabled = true;
                    txtServiceName.Enabled = false;
                    txtServiceName.Text = "";
                }
                else
                {
                    cmbServiceGroup.Enabled = false;
                    cmbServiceGroup.SelectedIndex = -1;
                    txtServiceName.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtCredit_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChkPartyGroup.Enabled = true;
                ClearAllFileds();
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    List<Party> entParty = db.Parties.ToList();
                    txtParty.LoadSuggest(entParty, "Name");
                }
                else
                {
                    List<Party> entParty = db.Parties.ToList();
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    var PartyandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).OrderBy(x => x.Name).ToList();
                    txtParty.LoadSuggest(PartyandSupplierNames, "Name");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtCash_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ClearAllFileds();
                ChkPartyGroup.Enabled = false;
                ChkPartyGroup.Checked = false;
                List<AccountLedger> entCachAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                txtParty.LoadSuggest(entCachAccounts, "LedgerName");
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
                PopulatePartyCashandSupplier();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events

        private bool FrmServiceSalesOrderReport_atValidate(object source)
        {
            try
            {
                FilterCriteria();
                if (ChkPartyGroup.Checked == true && CmbPartyGroup.SelectedValue == null)
                {
                    errProvider.SetError(CmbPartyGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (chkServiceGroup.Checked == true && cmbServiceGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbServiceGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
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

        private void FrmServiceSalesOrderReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServiceSalesOrderReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgServiceSalesOrderReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgServiceSalesOrderReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceSalesOrderReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsServiceSalesOrderReportSummary";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (rbtCredit.Checked)
                    {
                        strCondition.Append(" CashOrCredit = 'Credit' And");
                    }
                    else if (rbtCash.Checked)
                    {
                        strCondition.Append(" CashOrCredit = 'Cash' And");
                    }
                    if (rbtSanctioned.Checked)
                    {
                        strCondition.Append(" Sanctioned = 'Sanctioned' And");
                    }
                    else if (rbtNotSanctioned.Checked)
                    {
                        strCondition.Append(" Sanctioned = 'NotSanctioned' And");
                    }
                    if (txtParty.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" Party = '" + txtParty.Text + "'And");
                    }
                    if (CmbPartyGroup.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" PartySupplierGroup = '" + CmbPartyGroup.Text + "'And");
                    }
                    if (txtParty.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" PartysName = '" + txtParty.Text + "'And");
                    }
                    if (txtMobile.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" Mobile = '" + txtMobile.Text + "'And");
                    }
                    if (txtRemarks.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                    }
                    if (CmbSalesAccount.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" LedgerName = '" + CmbSalesAccount.Text + "'And");
                    }
                    if (cmbServiceSalesType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" SalesType = '" + cmbServiceSalesType.Text + "'And");
                    }
                    if (CmbServiceman.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" Salesman ='" + CmbServiceman.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsServiceSalesOrderReportSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }

                }
                else if (rbtDetail.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServiceSalesOrderReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgServiceSalesOrderReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgServiceSalesOrderReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ProductID", txtServiceName.Text.Trim() == "" ? -1 : txtServiceName.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbServiceGroup.Text.Trim() == "" ? 1 : cmbServiceGroup.SelectedValue.ToString2().ToInt32())); //**If Select Non should select Master
                    sqlParameters.Add(new SqlParameter("AnalysisType", CmbAnalysisType.Text.Trim() == MessageKeys.MsgAll ? -1 : CmbAnalysisType.SelectedValue.ToInt32()));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceSalesOrderReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsServiceSalesOrderReportDetail";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (rbtCredit.Checked)
                    {
                        strCondition.Append(" CashOrCredit = 'Credit' And");
                    }
                    else if (rbtCash.Checked)
                    {
                        strCondition.Append(" CashOrCredit = 'Cash' And");
                    }
                    if (rbtSanctioned.Checked)
                    {
                        strCondition.Append(" Sanctioned = 'Sanctioned' And");
                    }
                    else if (rbtNotSanctioned.Checked)
                    {
                        strCondition.Append(" Sanctioned = 'NotSanctioned' And");
                    }
                    if (txtParty.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" PartyName = '" + txtParty.Text + "'And");
                    }
                    if (CmbPartyGroup.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" PartySupplierGroup = '" + CmbPartyGroup.Text + "'And");
                    }
                    if (txtParty.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" PartysName = '" + txtParty.Text + "'And");
                    }
                    if (txtMobile.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" Mobile = '" + txtMobile.Text + "'And");
                    }
                    if (txtRemarks.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                    }
                    if (CmbSalesAccount.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" LedgerName = '" + CmbSalesAccount.Text + "'And");
                    }
                    if (cmbServiceSalesType.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" SalesType = '" + cmbServiceSalesType.Text + "'And");
                    }
                    if (CmbServiceman.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" Salesman ='" + CmbServiceman.Text + "'And");
                    }
                    if (txtVoucherNo.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" VoucherNo = '" + txtVoucherNo.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsServiceSalesOrderReportDetail";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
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
        

        private void frmServiceSalesOrderReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsServiceSalesOrderReportDetailSub")
                {
                    string sServiceGroupID = e.Parameters["ServiceGroupID"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ServiceGroupID", sServiceGroupID));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceSalesOrderReportDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsServiceDetail = new DataSet();
                    DataTable dtSerDtl = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtSerDtl = rows.CopyToDataTable();
                    }
                    dtSerDtl.TableName = "dsServiceSalesOrderReportSub";
                    dsServiceDetail.Tables.Add(dtSerDtl);
                    ReportDataSource rds = new ReportDataSource("dsServiceSalesOrderReportSub", dsServiceDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dsServiceSalesOrderAnalysisSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceSalesOrderAnalysisSub", sqlParameters);
                    DataSet dsAnalysis = new DataSet();
                    DataTable dtAnalysis = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_AnalysisCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtAnalysis = rows.CopyToDataTable();
                    }
                    dtAnalysis.TableName = "dsServiceSalesOrderAnalysisSub";
                    dsAnalysis.Tables.Add(dtAnalysis);
                    ReportDataSource rds = new ReportDataSource("dsServiceSalesOrderAnalysisSub", dsAnalysis.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dsServiceSalesOrderAdjustmentSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceSalesOrderAdjustmentSub", sqlParameters);
                    ds.Tables[0].TableName = "dsServiceSalesOrderAdjustmentSub";
                    ReportDataSource rds1 = new ReportDataSource("dsServiceSalesOrderAdjustmentSub", ds.Tables[0]);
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

        private void frmServiceSalesOrderReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_ServiceSalesOrderView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_ServiceSalesOrderHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }

        private void frmServiceSalesOrderReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServiceSalesOrderSummary.rdlc";
                }
                else if (rbtDetail.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServiceSalesOrderReportDetail.rdlc";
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
