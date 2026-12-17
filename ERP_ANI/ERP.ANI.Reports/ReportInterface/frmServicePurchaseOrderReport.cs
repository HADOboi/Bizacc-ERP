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
    public partial class frmServicePurchaseOrderReport : atReportFormBase
    {
        #region constructor
        public frmServicePurchaseOrderReport()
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
        AccountLedger entAccountLedger;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulatePartyCashandSupplier()
        {
            try
            {
                ChkSupplierGroup.Enabled = true;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    List<AccountLedger> entCachAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                    var PartyandCashAccount = entSupplier.Select(x => new { Name = x.Name }).Union(entCachAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                    txtSupplier.LoadSuggest(PartyandCashAccount, "Name");
                }
                else
                {
                    lblSupplier.Text = MessageKeys.MsgPartyAndSupplier;
                    List<Party> entParty = db.Parties.ToList();
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    List<AccountLedger> entCashAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                    var PartyCashandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).Union(entCashAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                    txtSupplier.LoadSuggest(PartyCashandSupplierNames, "Name");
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
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    CmbSupplierGroup.DataSource = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                    CmbSupplierGroup.DisplayMember = "SupplierGroup";
                    CmbSupplierGroup.ValueMember = "id";
                    CmbSupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    ChkSupplierGroup.Text = MessageKeys.MsgGroupWise;
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                    var PartyandSupplierGroups = SupplierGroup.Select(x => new { Name = x.SupplierGroup }).Union(PartyGroup.Select(x => new { Name = x.PartyGroup })).ToList();
                    CmbSupplierGroup.DataSource = PartyandSupplierGroups;
                    CmbSupplierGroup.DisplayMember = "Name";
                    CmbSupplierGroup.SelectedIndex = -1;
                }
                //**Service**//
                List<Service> Service = db.Services.ToList();
                txtServiceName.LoadSuggest(Service, "ServiceName");

                //**Partys Name**//
                List<ServicePurchaseOrderHDR> PartyName = db.ServicePurchaseOrderHDRs.ToList();
                txtPartysName.LoadSuggest(PartyName, "PartysName");


                //**Remarks*//
                List<ServicePurchaseOrderHDR> Remarks = db.ServicePurchaseOrderHDRs.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");

                //**ServicePurchaseAccount**//
                List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 97).ToList();
                entAccountLedger = new AccountLedger();
                entAccountLedger.id = 0;
                entAccountLedger.LedgerCode = "0";
                entAccountLedger.LedgerName = MessageKeys.MsgAll;
                entAccountLedgers.Insert(0, entAccountLedger);
                objLib.fnFillCombo(ref CmbPurchaseAccount, entAccountLedgers, "LedgerName", "LedgerCode");

                List<MasterValue> mvMasterValue = db.MasterValues.ToList();
                //**AnalysisType**//
                var entAnalysisTypes = mvMasterValue.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                var entAnalysisType = new MasterValue();
                entAnalysisType.id = 0;
                entAnalysisType.Name = MessageKeys.MsgAll;
                entAnalysisTypes.Insert(0, entAnalysisType);
                objLib.fnFillCombo(ref CmbAnalysisType, entAnalysisTypes, "Name", "id");

                //**ServiceType**//
                var entPurchaseTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPurchaseType).ToList();
                var entPurchaseType = new MasterValue();
                entPurchaseType.id = 0;
                entPurchaseType.Name = MessageKeys.MsgAll;
                entPurchaseTypes.Insert(0, entPurchaseType);
                objLib.fnFillCombo(ref cmbServicePurchaseType, entPurchaseTypes, "Name", "id");

                //**ServiceGroup**//
                cmbServiceGroup.DataSource = db.ServiceGroups.ToList();
                cmbServiceGroup.DisplayMember = "Name";
                cmbServiceGroup.ValueMember = "id";
                cmbServiceGroup.SelectedIndex = -1;

                //**VoucherNumber**//
                List<ServicePurchaseOrderHDR> entServicePurchase = db.ServicePurchaseOrderHDRs.ToList();
                txtVoucherNo.LoadSuggest(entServicePurchase, "VoucherNo");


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
                pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseOrder);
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
                txtSupplier.Text = "";
                ChkSupplierGroup.Checked = false;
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

            sFilterCriteria = (txtSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + txtSupplier.Text) : sFilterCriteria;
            sFilterCriteria = (ChkSupplierGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + CmbSupplierGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtPartysName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartysName + " = " + txtPartysName.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;

            sFilterCriteria = (CmbPurchaseAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseAccount + " = " + CmbPurchaseAccount.Text) : sFilterCriteria;
            sFilterCriteria = (cmbServicePurchaseType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseType + " = " + cmbServicePurchaseType.Text) : sFilterCriteria;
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

        #region Form Events

        private void frmServicePurchaseReport_Load(object sender, EventArgs e)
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
        //----------
        private void ChkPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true)
                {
                    CmbSupplierGroup.Enabled = true;
                    lblSupplier.Enabled = false;
                    txtSupplier.Enabled = false;
                    txtSupplier.Text = "";
                }
                else
                {
                    CmbSupplierGroup.Enabled = false;
                    CmbSupplierGroup.SelectedIndex = -1;
                    lblSupplier.Enabled = true;
                    txtSupplier.Enabled = true;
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
        //---------
        private void rbtCredit_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChkSupplierGroup.Enabled = true;
                ClearAllFileds();
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    txtSupplier.LoadSuggest(entSupplier, "Name");
                }
                else
                {
                    List<Party> entParty = db.Parties.ToList();
                    List<Supplier> entSupplier = db.Suppliers.ToList();
                    var PartyandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).OrderBy(x => x.Name).ToList();
                    txtSupplier.LoadSuggest(PartyandSupplierNames, "Name");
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
                ChkSupplierGroup.Enabled = false;
                ChkSupplierGroup.Checked = false;
                List<AccountLedger> entCachAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                txtSupplier.LoadSuggest(entCachAccounts, "LedgerName");
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {

        }
        #endregion

        #region Framework Events

        private bool frmServicePurchaseOrderReport_atValidate(object source)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true && CmbSupplierGroup.SelectedValue == null)
                {
                    errProvider.SetError(CmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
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

        private void frmServicePurchaseOrderReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
                {
                    FilterCriteria();
                    if (rbtSummarised.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServicePurchaseOrderSummary.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgServicePurchaseOrderReportSummary;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgServicePurchaseOrderReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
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
                        ds = sqlh.ExecuteProcedure("SPServicePurchaseOrderReportSummary", sqlParameters);
                        ds.Tables[0].TableName = "dsServicePurchaseOrderReportSummary";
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
                        if (txtSupplier.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" Party = '" + txtSupplier.Text + "'And");
                        }
                        if (CmbSupplierGroup.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" PartySupplierGroup = '" + CmbSupplierGroup.Text + "'And");
                        }
                        if (txtSupplier.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" PartysName = '" + txtSupplier.Text + "'And");
                        }

                 
                        if (txtRemarks.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                        }
                        if (CmbPurchaseAccount.Text.Trim() != MessageKeys.MsgAll)
                        {
                            strCondition.Append(" LedgerName = '" + CmbPurchaseAccount.Text + "'And");
                        }
                        if (cmbServicePurchaseType.Text.Trim() != MessageKeys.MsgAll)
                        {
                            strCondition.Append(" ServiceType = '" + cmbServicePurchaseType.Text + "'And");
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
                            dt.TableName = "dsServicePurchaseOrderReportSummary";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }

                    }
                    else if (rbtDetail.Checked == true)
                    {
                        SetSubReportConditions();
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptServicePurchaseOrderReportDetail.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgServicePurchaseOrderReportDetail;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgServicePurchaseOrderReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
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
                        ds = sqlh.ExecuteProcedure("SPServicePurchaseOrderReportDetail", sqlParameters);
                        ds.Tables[0].TableName = "dsServicePurchaseOrderReportDetail";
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
                        if (txtSupplier.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" PartyName = '" + txtSupplier.Text + "'And");
                        }
                        if (CmbSupplierGroup.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" PartySupplierGroup = '" + CmbSupplierGroup.Text + "'And");
                        }
                        if (txtSupplier.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" PartysName = '" + txtSupplier.Text + "'And");
                        }
                        if (txtRemarks.Text.Trim() != string.Empty)
                        {
                            strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                        }
                        if (CmbPurchaseAccount.Text.Trim() != MessageKeys.MsgAll)
                        {
                            strCondition.Append(" LedgerName = '" + CmbPurchaseAccount.Text + "'And");
                        }
                        if (cmbServicePurchaseType.Text.Trim() != MessageKeys.MsgAll)
                        {
                            strCondition.Append(" ServiceType = '" + cmbServicePurchaseType.Text + "'And");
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
                            dt.TableName = "dsPurchaseOrderReportDetail";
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
            #endregion
    }
}
