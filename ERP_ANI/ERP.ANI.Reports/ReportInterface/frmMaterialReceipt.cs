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
namespace atACC.ANI.Reports
{
    /// <summary>
    /// Pending Points
    /// *****/////*******
    /// 1.Provide Period Time set like today,Week,Month,YR,FY.
    /// 2.IMEI Population and Checking.
    /// 3.Check PartysVoucherDate
    /// 4.Product wise Detailed Report considering with party.
    /// 6.Commented Part in FrameworkEvent(atSubreport).
    /// </summary>
    public partial class frmMaterialReceiptReport : atReportFormBase
    {
        #region Constructor
        public frmMaterialReceiptReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch entBranch;
        AccountLedger entAccountLedger;
        #endregion

        #region Populate Events
        private void PopulatePartyCashandSupplier()
        {
            ChkSupplierGroup.Enabled = true;
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
            {
                lblSupplier.Visible = true;
                lblPartyandSupplier.Visible = false;
                List<Supplier> entSupplier = db.Suppliers.ToList();
                List<AccountLedger> entCachAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                var PartyandCashAccount = entSupplier.Select(x => new { Name = x.Name }).Union(entCachAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                txtSupplier.LoadSuggest(PartyandCashAccount, "Name");
            }
            else
            {
                lblSupplier.Visible = false;
                lblPartyandSupplier.Visible = true;
                List<Party> entParty = db.Parties.ToList();
                List<Supplier> entSupplier = db.Suppliers.ToList();
                List<AccountLedger> entCachAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                var PartyCashandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name }).Union(entCachAccount.Select(x => new { Name = x.LedgerName }))).OrderBy(x => x.Name).ToList();
                txtSupplier.LoadSuggest(PartyCashandSupplierNames, "Name");
            }
        }
        private void PopulateCommonSearchingValues()
        {
            //**Supplier Group**//
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
            {
                CmbSupplierGroup.DataSource = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                CmbSupplierGroup.DisplayMember = "PartyGroup";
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

            //**Remarks**//
            List<PurchaseHDR> Remarks = db.PurchaseHDRs.Where(x => x.Remarks != null).ToList();
            txtRemarks.LoadSuggest(Remarks, "Remarks");

            //**Branch**//
            List<Branch> entBranches = db.Branches.ToList();
            entBranch = new Branch();
            entBranch.id = 0;
            entBranch.Code = "0";
            entBranch.Name = MessageKeys.MsgAll;
            entBranches.Insert(0, entBranch);
            objLib.fnFillCombo(ref CmbBranchName, entBranches, "Name", "id");

            //**PurchaseAccount**//
            List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53).ToList();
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

            //**PurchaseType**//
            var entPurchaseTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPurchaseType).ToList();
            var entPurchaseType = new MasterValue();
            entPurchaseType.id = 0;
            entPurchaseType.Name = MessageKeys.MsgAll;
            entPurchaseTypes.Insert(0, entPurchaseType);
            objLib.fnFillCombo(ref CmbPurchaseType, entPurchaseTypes, "Name", "id");

            //**ProductGroup**//
            CmbProductGroup.DataSource = db.ProductGroups.ToList();
            CmbProductGroup.DisplayMember = "Name";
            CmbProductGroup.ValueMember = "id";
            CmbProductGroup.SelectedIndex = -1;

            //**VoucherNumger and Partys Voucher Number**//
            List<MaterialReceiptHDR> mvPurchaseMat = db.MaterialReceiptHDRs.ToList();
            txtVoucherNumber.LoadSuggest(mvPurchaseMat, "VoucherNo");
            txtPartysVoucherNumber.LoadSuggest(mvPurchaseMat, "PartysVno");

            //**UserTypeWise**//
            List<MaterialReceiptDTL> mvPurchMatDtl = db.MaterialReceiptDTLs.Where(x => x.UserType1 != null && x.UserType2 != null && x.UserType3 != null && x.UserType4 != null).ToList();
            txtUserType1.LoadSuggest(mvPurchMatDtl, "UserType1");
            txtUserType2.LoadSuggest(mvPurchMatDtl, "UserType2");
            txtUserType3.LoadSuggest(mvPurchMatDtl, "UserType3");
            txtUserType4.LoadSuggest(mvPurchMatDtl, "UserType4");
        }
        private void SetUserTypeCaptions()
        {
            lblUserType1.Text = Common.GlobalFunctions.UserType1Caption;
            lblUserType2.Text = Common.GlobalFunctions.UserType2Caption;
            lblUserType3.Text = Common.GlobalFunctions.UserType3Caption;
            lblUserType4.Text = Common.GlobalFunctions.UserType4Caption;
        }
        private void VisibilityPropertyBasedonSettings()
        {
            //**UserTypeVisiblity**//
            lblUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
            txtUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
            lblUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
            txtUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
            lblUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
            txtUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
            lblUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);
            txtUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);

            //**PanelSanctionRequired**//     
            pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseInvoice);

            //**Batch*//
            CmbBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
            lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);

            //**AnalysisType Visiblity will check in the rbtDetailed_Checked Changed Event.

            if (!GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
            {
                GrpUserTypewise.Visible = false;
            }
        }
        private void ClearAllFileds()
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
                    if (Combobox.SelectedValue != MessageKeys.MsgAll)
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
        private void SummaryReportFormStyle()
        {
            pnlForDetail.Enabled = false;
            pnlSearchByAdvanced.Visible = false;
            foreach (Control c in GrpUserTypewise.Controls)
            {
                TextBoxExt textbox = c as TextBoxExt;
                if (textbox != null)
                {
                    textbox.Text = "";
                }
            }
            txtVoucherNumber.Text = "";
            txtProductName.Text = "";
            CmbBatchName.SelectedValue = -1;
            chkProductGroup.Checked = false;
            ChkIMEI.Checked = false;
            lblAnalysisType.Visible = false;
            CmbAnalysisType.Visible = false;
          
        }
        private void DetailedReportFormStyle()
        {
            pnlForDetail.Enabled = true;
            pnlSearchByAdvanced.Visible = true;
            rbtProductwise.Checked = true;
            GrpVoucherNumberwise.Enabled = false;
            if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
            {
                lblAnalysisType.Visible = true;
                CmbAnalysisType.Visible = true;
            }
        }
        private void SetSubReportConditions()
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
            if (txtProductName.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" ProductName = '" + txtProductName.Text + "'And");
            }
            if (CmbBatchName.Visible == true && CmbBatchName.Text.Trim() != MessageKeys.MsgAll)
            {
                _ProductwiseCondition.Append(" BatchName = '" + CmbBatchName.Text + "'And");
            }
            if (txtIMEI.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" IMEI = '" + txtIMEI.Text + "'And");
            }
            if (txtUserType1.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" UserType1 = '" + txtUserType1.Text + "'And");
            }
            if (txtUserType2.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" UserType2 = '" + txtUserType2.Text + "'And");
            }
            if (txtUserType3.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" UserType3 = '" + txtUserType3.Text + "'And");
            }
            if (txtUserType4.Text.Trim() != string.Empty)
            {
                _ProductwiseCondition.Append(" UserType4 = '" + txtUserType4.Text + "'And");
            }
            

            if (_ProductwiseCondition.ToString() != string.Empty)
            {
                _ProductwiseCondition.Remove(_ProductwiseCondition.ToString().Length - 3, 3);
            }

        }
        #endregion

        #region FormEvents
        private void frmPurchaseReport_Load(object sender, EventArgs e)
        {
            rbtSummarised.Checked = true;
            SummaryReportFormStyle();
            PopulatePartyCashandSupplier();
            PopulateCommonSearchingValues();
            SetUserTypeCaptions();
            VisibilityPropertyBasedonSettings();
        }
        private void rbtSummarised_CheckedChanged(object sender, EventArgs e)
        {
            SummaryReportFormStyle();
        }
        private void rbtDetailed_CheckedChanged(object sender, EventArgs e)
        {
            DetailedReportFormStyle();
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            GrpProductwise.Enabled = true;
            GrpVoucherNumberwise.Enabled = false;
            txtVoucherNumber.Text = "";
        }
        private void rbtVoucherNowise_CheckedChanged(object sender, EventArgs e)
        {
            GrpProductwise.Enabled = false;
            GrpVoucherNumberwise.Enabled = true;
            ChkIMEI.Checked = false;
            chkProductGroup.Checked = false;
            txtProductName.Text = "";
            CmbBatchName.SelectedValue = -1;
        }
        private void ChkSupplierGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSupplierGroup.Checked == true)
            {
                CmbSupplierGroup.Enabled = true;
                lblSupplier.Enabled = false;
                lblPartyandSupplier.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplier.Text = "";
            }
            else
            {
                CmbSupplierGroup.Enabled = false;
                CmbSupplierGroup.SelectedIndex = -1;
                lblSupplier.Enabled = true;
                lblPartyandSupplier.Enabled = true;
                txtSupplier.Enabled = true;
            }
        }
        private void ChkPartysVoucherDate_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkPartysVoucherDate.Checked == true)
            {
                dtpPartysVoucherDate.Enabled = true;
            }
            else
            {
                dtpPartysVoucherDate.Enabled = false;
            }
        }
        private void ChkIMEI_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkIMEI.Checked == true)
            {
                txtIMEI.Enabled = true;
            }
            else
            {
                txtIMEI.Enabled = false;
                txtIMEI.Text = "";
            }
        }
        private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (chkProductGroup.Checked == true)
            {
                CmbProductGroup.Enabled = true;
                pnlProduct.Enabled = false;
                ChkIMEI.Checked = false;
                txtProductName.Text = "";
                CmbBatchName.SelectedIndex = -1;
            }
            else
            {
                CmbProductGroup.Enabled = false;
                CmbProductGroup.SelectedIndex = -1;
                pnlProduct.Enabled = true;
            }
        }
        private void txtProductName_KeyUp(object sender, KeyEventArgs e)
        {
            ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtProductName.Tag = frm.selectedProductID;
                Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                txtProductName.Text = p.Name;

                //**PopulateSelectedProductBatches**//
                if (GlobalFunctions.GetANISettings((int)ENANISettings.Batch))
                {
                    int SelectedProductID = txtProductName.Tag.ToString().ToInt32();
                    var entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == SelectedProductID && x.BatchName != "").ToList();
                    var entProductBatch = new ProductBatch();
                    entProductBatch.id = 0;
                    entProductBatch.BatchName = MessageKeys.MsgAll;
                    entProductBatches.Insert(0, entProductBatch);
                    objLib.fnFillCombo(ref CmbBatchName, entProductBatches, "BatchName", "id");
                }
            }
            else
            {
                CmbBatchName.DataSource = null;
                CmbBatchName.Items.Clear();
            }
        }
        private void rbtCreditPurchase_CheckedChanged(object sender, EventArgs e)
        {
            ChkSupplierGroup.Enabled = true;
            ClearAllFileds();
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
            {
                List<Supplier> entSupplier = db.Suppliers.ToList();
                txtSupplier.LoadSuggest(entSupplier, "Name");
            }
            else
            {
                lblPartyandSupplier.Visible = true;
                lblSupplier.Visible = false;
                List<Party> entParty = db.Parties.ToList();
                List<Supplier> entSupplier = db.Suppliers.ToList();
                var PartyandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).OrderBy(x => x.Name).ToList();
                txtSupplier.LoadSuggest(PartyandSupplierNames, "Name");
            }
        }
        private void rbtCashPurchase_CheckedChanged(object sender, EventArgs e)
        {
            ClearAllFileds();
            ChkSupplierGroup.Enabled = false;
            ChkSupplierGroup.Checked = false;
            List<AccountLedger> entCachAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
            txtSupplier.LoadSuggest(entCachAccounts, "LedgerName");
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            PopulatePartyCashandSupplier();
        }
        #endregion

        #region Framework Events
        private bool frmPurchaseReport_atValidate(object source)
        {
            if (ChkSupplierGroup.Checked == true && CmbSupplierGroup.SelectedValue == null)
            {
                errProvider.SetError(CmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
            }
            //if (dtToDate.Value.Date < dtFromDate.Value.Date)
            //{
            //    errProvider.SetError(dtToDate, MessageKeys.MsgToDateShouldBeGreaterThanFromDate); return false;
            //}
            //if (dtToDate.Value.Date > DateTime.Now)
            //{
            //    errProvider.SetError(dtToDate, MessageKeys.MsgFutureDateCannotBeUsed); return false;
            //}
            if (chkProductGroup.Checked == true && CmbProductGroup.SelectedValue == null)
            {
                errProvider.SetError(CmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
            }
            return true;
        }
        private void frmPurchaseReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptMaterialReceiptReportSummary.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPMaterialReceiptReportSummary", sqlParameters);
                ds.Tables[0].TableName = "dsMaterialReceiptReportSummary";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (rbtCreditPurchase.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Credit' And");
                }
                else if (rbtCashPurchase.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Cash' And");
                }
                if (rbtSanctioned.Checked)
                {
                    strCondition.Append(" Sanctioned = 'Sanctioned' And");
                }
                else if (rbtNonSactioned.Checked)
                {
                    strCondition.Append(" Sanctioned = 'NotSanctioned' And");
                }
                if (txtSupplier.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" SupplierName = '" + txtSupplier.Text + "'And");
                }
                if (CmbSupplierGroup.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartySupplierGroup = '" + CmbSupplierGroup.Text + "'And");
                }
                //pending
                if (ChkPartysVoucherDate.Checked == true)
                {
                    strCondition.Append(" PartyVoucherDate = '" + dtpPartysVoucherDate.Value.ToString("yyyy-MM-dd") + "'And");
                }
                if (txtPartysVoucherNumber.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartysVno = '" + txtPartysVoucherNumber.Text + "'And");
                }
                if (txtRemarks.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                }
                if (CmbBranchName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" BranchName = '" + CmbBranchName.Text + "'And");
                }
                if (CmbPurchaseAccount.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" LedgerName = '" + CmbPurchaseAccount.Text + "'And");
                }
                if (CmbPurchaseType.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" PurchaseType = '" + CmbPurchaseType.Text + "'And");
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
                    dt.TableName = "dsMaterialReceiptReportSummary";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
                else
                {
                    MessageBox.Show(MessageKeys.MsgRecordNotFound);
                }
            }
            else if (rbtDetailed.Checked == true)
            {
                SetSubReportConditions();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptMaterialReceiptReportDetail.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? -1 : txtProductName.Tag.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("BatchID", CmbBatchName.Text.Trim() == "" ? -1 : CmbBatchName.Tag.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("ProductGroupID", CmbProductGroup.Text.Trim() == "" ? 1 : CmbProductGroup.SelectedValue.ToString2().ToInt32())); //**If Select Non should select Master
                sqlParameters.Add(new SqlParameter("usertype1", txtUserType1.Text));
                sqlParameters.Add(new SqlParameter("usertype2", txtUserType2.Text));
                sqlParameters.Add(new SqlParameter("usertype3", txtUserType3.Text));
                sqlParameters.Add(new SqlParameter("usertype4", txtUserType4.Text));
                sqlParameters.Add(new SqlParameter("AnalysisType", CmbAnalysisType.Text.Trim() == MessageKeys.MsgAll ? -1 : CmbAnalysisType.SelectedValue.ToString2().ToInt32()));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPMaterialReceiptReportDetail", sqlParameters);
                ds.Tables[0].TableName = "dsMaterialReceiptReportDetail";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (rbtCreditPurchase.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Credit' And");
                }
                else if (rbtCashPurchase.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Cash' And");
                }
                if (rbtSanctioned.Checked)
                {
                    strCondition.Append(" Sanctioned = 'Sanctioned' And");
                }
                else if (rbtNonSactioned.Checked)
                {
                    strCondition.Append(" Sanctioned = 'NotSanctioned' And");
                }
                if (txtSupplier.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" SupplierName = '" + txtSupplier.Text + "'And");
                }
                if (CmbSupplierGroup.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartySupplierGroup = '" + CmbSupplierGroup.Text + "'And");
                }
                //pending
                if (ChkPartysVoucherDate.Checked == true)
                {
                    strCondition.Append(" PartyVoucherDate = '" + dtpPartysVoucherDate.Value.ToString("yyyy-MM-dd") + "'And");
                }
                if (txtPartysVoucherNumber.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartysVno = '" + txtPartysVoucherNumber.Text + "'And");
                }
                if (txtRemarks.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                }
                if (CmbBranchName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" BranchName = '" + CmbBranchName.Text + "'And");
                }
                if (CmbPurchaseAccount.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" LedgerName = '" + CmbPurchaseAccount.Text + "'And");
                }
                if (CmbPurchaseType.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" PurchaseType = '" + CmbPurchaseType.Text + "'And");
                }
                if (txtVoucherNumber.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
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
                    dt.TableName = "dsMaterialReceiptReportDetail";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
                else
                {
                    MessageBox.Show(MessageKeys.MsgRecordNotFound);
                }
            }
        }
        private void frmPurchaseReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters;
            SqlHelper sqlh;
            if (e.DataSourceNames[0] == "dsMaterialReceiptReportDetailSub")
            {
                string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPMaterialReceiptDetailSub", sqlParameters);
                StringBuilder strCondition = new StringBuilder();
                DataSet dsProductDetail = new DataSet();
                DataTable dtPrdDtl = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                if (rows.Length > 0)
                {
                    dtPrdDtl = rows.CopyToDataTable();
                    dtPrdDtl.TableName = "dsMaterialReceiptReportDetailSub";
                    dsProductDetail.Tables.Add(dtPrdDtl);
                    ReportDataSource rds = new ReportDataSource("dsMaterialReceiptReportDetailSub", dsProductDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }               
                //ds.Tables[0].TableName = "dsPurchaseReportDetailSub";
                //ReportDataSource rds = new ReportDataSource("dsPurchaseReportDetailSub", ds.Tables[0]);
                //e.DataSources.Add(rds);
            }
            if (e.DataSourceNames[0] == "dsMaterialReceiptReportAnalysisSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPMaterialReceiptAnalysisSub", sqlParameters);
                DataSet dsAnalysis = new DataSet();
                DataTable dtAnalysis = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(_AnalysisCondition.ToString());
                if (rows.Length > 0)
                {
                    dtAnalysis = rows.CopyToDataTable();
                    dtAnalysis.TableName = "dsMaterialReceiptReportAnalysisSub";
                    dsAnalysis.Tables.Add(dtAnalysis);
                    ReportDataSource rds = new ReportDataSource("dsMaterialReceiptReportAnalysisSub", dsAnalysis.Tables[0]);
                    e.DataSources.Add(rds);
                }
                //ds.Tables[0].TableName = "dsPurchaseReportAnalysisSub";
                //ReportDataSource rds = new ReportDataSource("dsPurchaseReportAnalysisSub", ds.Tables[0]);
                //e.DataSources.Add(rds);
            }
            if (e.DataSourceNames[0] == "dsMaterialReceiptReportAdjustmentSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPMaterialReceiptReportAdjustmentSub", sqlParameters);
                ds.Tables[0].TableName = "dsMaterialReceiptReportAdjustmentSub";
                ReportDataSource rds1 = new ReportDataSource("dsMaterialReceiptReportAdjustmentSub", ds.Tables[0]);
                e.DataSources.Add(rds1);
            }
        }
        private void frmPurchaseReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_MaterialReceipt, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void frmPurchaseReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptMaterialReceiptReportSummary.rdlc";
            }
            else if (rbtDetailed.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptMaterialReceiptReportDetail.rdlc";
            }
        }
        #endregion
    }
}
