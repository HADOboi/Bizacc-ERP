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
    /// 3.Drill down facility.
    /// 4.ShippingCountry on Detail Report.
    /// 5.Product wise Detailed Report considering with party.
    /// 6.Commented Part in FrameworkEvent(atSubreport).
    /// 7.AnalysisType include in HDR SP
    /// </summary>
    public partial class frmDeliveryNoteReport : atReportFormBase
    {
		
        #region Constructor
        public frmDeliveryNoteReport()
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
        Branch entBranch;
        Employee entEmployee;
        AccountLedger entAccountLedger;
        Agent entAgent;
        ProductBatch entBatch;
        List<ProductBatch> entBatches;
        #endregion

        #region Populate Events
        private void PopulatePartyCashandSupplier()
        {
			
			ChkPartyGroup.Enabled = true;
            if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
            {
                lblParty.Visible = true;
                lblPartyandSupplier.Visible = false;
                List<Party> entParty = db.Parties.ToList();
                List<AccountLedger> entCachAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                var PartyandCashAccount = entParty.Select(x => new { Name = x.Name }).Union(entCachAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                txtParty.LoadSuggest(PartyandCashAccount, "Name");
            }
            else
            {
                lblParty.Visible = false;
                lblPartyandSupplier.Visible = true;
                List<Party> entParty = db.Parties.ToList();
                List<Supplier> entSupplier = db.Suppliers.ToList();
                List<AccountLedger> entCashAccount = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
                var PartyCashandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).Union(entCashAccount.Select(x => new { Name = x.LedgerName })).OrderBy(x => x.Name).ToList();
                txtParty.LoadSuggest(PartyCashandSupplierNames, "Name");
            }
        }
        private void PopulateCommonSearchingValues()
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

            //**Partys Name**//
            List<DeliveryNoteHDR> PartyName = db.DeliveryNoteHDRs.ToList();
            txtPartyName.LoadSuggest(PartyName, "PartysName");

            //**MobileNumber**//
            List<DeliveryNoteHDR> Mobile = db.DeliveryNoteHDRs.ToList();
            txtMobile.LoadSuggest(Mobile, "MobileNumber");

            //**Remarks*//
            List<DeliveryNoteHDR> Remarks = db.DeliveryNoteHDRs.Where(x => x.Remarks != null).ToList();
            txtRemarks.LoadSuggest(Remarks, "Remarks");

            //**Branch**//
            List<Branch> entBranches = db.Branches.ToList();
            entBranch = new Branch();
            entBranch.id = 0;
            entBranch.Code = "0";
            entBranch.Name = MessageKeys.MsgAll;
            entBranches.Insert(0, entBranch);
            objLib.fnFillCombo(ref CmbBranchName, entBranches, "Name", "id");

            //**SalesAccount**//
            List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45).ToList();
            entAccountLedger = new AccountLedger();
            entAccountLedger.id = 0;
            entAccountLedger.LedgerCode = "0";
            entAccountLedger.LedgerName = MessageKeys.MsgAll;
            entAccountLedgers.Insert(0, entAccountLedger);
            objLib.fnFillCombo(ref CmbSalesAccount, entAccountLedgers, "LedgerName", "LedgerCode");

            //**Salesman**//
            List<Employee> entEmployees = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).ToList();
            entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Code = "0";
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Insert(0, entEmployee);
            objLib.fnFillCombo(ref CmbSalesman, entEmployees, "Name", "id");

            //**AgentName**//
            List<Agent> entAgents = db.Agents.ToList();
            entAgent = new Agent();
            entAgent.id = 0;
            entAgent.Code = "0";
            entAgent.Name = MessageKeys.MsgAll;
            entAgents.Insert(0, entAgent);
            objLib.fnFillCombo(ref CmbAgentName, entAgents, "Name", "Code");

            List<MasterValue> mvMasterValue = db.MasterValues.ToList();
            //**AnalysisType**//
            var entAnalysisTypes = mvMasterValue.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
            var entAnalysisType = new MasterValue();
            entAnalysisType.id = 0;
            entAnalysisType.Name = MessageKeys.MsgAll;
            entAnalysisTypes.Insert(0, entAnalysisType);
            objLib.fnFillCombo(ref CmbAnalysisType, entAnalysisTypes, "Name", "id");

            //**SalesType**//
            var entSalesTypes = mvMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType).ToList();
            var entSalesType = new MasterValue();
            entSalesType.id = 0;
            entSalesType.Name = MessageKeys.MsgAll;
            entSalesTypes.Insert(0, entSalesType);
            objLib.fnFillCombo(ref CmbSalesType, entSalesTypes, "Name", "id");

            //**ProductGrouup**//
            CmbProductGroup.DataSource = db.ProductGroups.ToList();
            CmbProductGroup.DisplayMember = "Name";
            CmbProductGroup.ValueMember = "id";
            CmbProductGroup.SelectedIndex = -1;

            //List<PurchaseDTL> IMEI = db.PurchaseDTLs.ToList();
            //txtIMEI.LoadSuggest(IMEI, "");

            //**VoucherNumber**//
            List<DeliveryNoteHDR> entSalesDel = db.DeliveryNoteHDRs.ToList();
            txtVoucherNumber.LoadSuggest(entSalesDel, "VoucherNo");

            //**UserTypeWise**//
            List<DeliveryNoteDTL> entSalesDelDtl = db.DeliveryNoteDTLs.Where(x => x.UserType1 != null && x.UserType2 != null && x.UserType3 != null && x.UserType4 != null).ToList();
            txtUserType1.LoadSuggest(entSalesDelDtl, "UserType1");
            txtUserType2.LoadSuggest(entSalesDelDtl, "UserType2");
            txtUserType3.LoadSuggest(entSalesDelDtl, "UserType3");
            txtUserType4.LoadSuggest(entSalesDelDtl, "UserType4");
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
            pnlSanctionStatus.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice);
            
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

        #region Form Events
        private void frmSalesReport_Load(object sender, EventArgs e)
        {
            rbtSummarised.Checked = true;
            SummaryReportFormStyle();
            PopulatePartyCashandSupplier();
            PopulateCommonSearchingValues();
            SetUserTypeCaptions();
            VisibilityPropertyBasedonSettings();
        }
        private void radSum_CheckedChanged(object sender, EventArgs e)
        {
            SummaryReportFormStyle();
        }
        private void radDet_CheckedChanged(object sender, EventArgs e)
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
        private void ChkPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkPartyGroup.Checked == true)
            {
                CmbPartyGroup.Enabled = true;
                lblParty.Enabled = false;
                lblPartyandSupplier.Enabled = false;
                txtParty.Enabled = false;
                txtParty.Text = "";
            }
            else
            {
                CmbPartyGroup.Enabled = false;
                CmbPartyGroup.SelectedIndex = -1;
                lblParty.Enabled = true;
                lblPartyandSupplier.Enabled = true;
                txtParty.Enabled = true;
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
        private void rbtCreditSales_CheckedChanged(object sender, EventArgs e)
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
              lblPartyandSupplier.Visible = true;
              lblParty.Visible = false;
              List<Party> entParty = db.Parties.ToList();
              List<Supplier> entSupplier = db.Suppliers.ToList();
              var PartyandSupplierNames = entParty.Select(x => new { Name = x.Name }).Union(entSupplier.Select(x => new { Name = x.Name })).OrderBy(x => x.Name).ToList();
              txtParty.LoadSuggest(PartyandSupplierNames, "Name");
            }
        }

        private void rbtCashSales_CheckedChanged(object sender, EventArgs e)
        {
            ClearAllFileds();
            ChkPartyGroup.Enabled = false;
            ChkPartyGroup.Checked = false;
            List<AccountLedger> entCachAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27).ToList();
            txtParty.LoadSuggest(entCachAccounts, "LedgerName");
        }

        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
          PopulatePartyCashandSupplier();
        }

        #endregion

        #region Framework Events
        private bool frmSalesReport_atValidate(object source)
        {
            if (ChkPartyGroup.Checked == true && CmbPartyGroup.SelectedValue == null)
            {
                errProvider.SetError(CmbPartyGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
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
        private void frmSalesReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDeliveryNoteReportSummary.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDeliveryNoteReportSummary", sqlParameters);
                ds.Tables[0].TableName = "dsDeliveryNoteReportSummary";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (rbtCreditSales.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Credit' And");
                }
                else if (rbtCashSales.Checked)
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
                if (txtParty.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Party = '" + txtParty.Text + "'And");
                }
                if (CmbPartyGroup.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartySupplierGroup = '" + CmbPartyGroup.Text + "'And");
                }
                if (txtPartyName.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartyName = '" + txtPartyName.Text + "'And");
                }
                if (txtMobile.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Mobile = '" + txtMobile.Text + "'And");
                }
                if (txtRemarks.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                }
                if (CmbBranchName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Branch = '" + CmbBranchName.Text + "'And");
                }
                if (CmbSalesAccount.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" LedgerName = '" + CmbSalesAccount.Text + "'And");
                }
                if (CmbSalesType.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" SalesType = '" + CmbSalesType.Text + "'And");
                }
                if (CmbSalesman.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Salesman ='" + CmbSalesman.Text + "'And");
                }
                if (CmbAgentName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" AgentName ='" + CmbAgentName.Text + "'And");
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
                    dt.TableName = "dsDeliveryNoteReportSummary";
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
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDeliveryNoteReportDetail.rdlc";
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
                sqlParameters.Add(new SqlParameter("AnalysisType", CmbAnalysisType.Text.Trim() == MessageKeys.MsgAll ? -1 : CmbAnalysisType.Tag.ToString2().ToInt32()));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDeliveryNoteReportDetail", sqlParameters);
                ds.Tables[0].TableName = "dsDeliveryNoteReportDetail";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (rbtCreditSales.Checked)
                {
                    strCondition.Append(" CashOrCredit = 'Credit' And");
                }
                else if (rbtCashSales.Checked)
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
                if (txtParty.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartyName = '" + txtParty.Text + "'And");
                }
                if (CmbPartyGroup.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartySupplierGroup = '" + CmbPartyGroup.Text + "'And");
                }
                if (txtPartyName.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" PartysName = '" + txtPartyName.Text + "'And");
                }
                if (txtMobile.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Mobile = '" + txtMobile.Text + "'And");
                }
                if (txtRemarks.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" Remarks = '" + txtRemarks.Text + "'And");
                }
                if (CmbBranchName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Branch = '" + CmbBranchName.Text + "'And");
                }
                if (CmbSalesAccount.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" LedgerName = '" + CmbSalesAccount.Text + "'And");
                }
                if (CmbSalesType.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" SalesType = '" + CmbSalesType.Text + "'And");
                }
                if (CmbSalesman.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Salesman ='" + CmbSalesman.Text + "'And");
                }
                if (CmbAgentName.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" AgentName ='" + CmbAgentName.Text + "'And");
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
                    dt.TableName = "dsDeliveryNoteReportDetail";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
                else
                {
                    MessageBox.Show(MessageKeys.MsgRecordNotFound);
                }
            }
        }
        private void frmSalesReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters;
            SqlHelper sqlh;
            if (e.DataSourceNames[0] == "dsDeliveryNoteReportDetailSub")
            {
                string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDeliveryNoteReportDetailSub", sqlParameters);
                StringBuilder strCondition = new StringBuilder();
                DataSet dsProductDetail = new DataSet();
                DataTable dtPrdDtl = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                if (rows.Length > 0)
                {
                    dtPrdDtl = rows.CopyToDataTable();
                    dtPrdDtl.TableName = "dsDeliveryNoteReportDetailSub";
                    dsProductDetail.Tables.Add(dtPrdDtl);
                    ReportDataSource rds = new ReportDataSource("dsDeliveryNoteReportDetailSub", dsProductDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            else if (e.DataSourceNames[0] == "dsDeliveryNoteReportAnalysisSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDeliveryNoteReportAnalysisSub", sqlParameters);
                DataSet dsAnalysis = new DataSet();
                DataTable dtAnalysis = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(_AnalysisCondition.ToString());
                if (rows.Length > 0)
                {
                    dtAnalysis = rows.CopyToDataTable();
                    dtAnalysis.TableName = "dsDeliveryNoteReportAnalysisSub";
                    dsAnalysis.Tables.Add(dtAnalysis);
                    ReportDataSource rds = new ReportDataSource("dsDeliveryNoteReportAnalysisSub", dsAnalysis.Tables[0]);
                    e.DataSources.Add(rds);
                }
                //ds.Tables[0].TableName = "dsSalesReportAnalysisSub";
                //ReportDataSource rds = new ReportDataSource("dsSalesReportAnalysisSub", ds.Tables[0]);
                //e.DataSources.Add(rds);
            }
            else if (e.DataSourceNames[0] == "dsDeliveryNoteReportAdjustmentSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPDeliveryNoteReportAdjustmentSub", sqlParameters);
                ds.Tables[0].TableName = "dsDeliveryNoteReportAdjustmentSub";
                ReportDataSource rds1 = new ReportDataSource("dsDeliveryNoteReportAdjustmentSub", ds.Tables[0]);
                e.DataSources.Add(rds1);
            }
        }
        private void frmSalesReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_DebitNoteView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {

            }
        }
        private void frmSalesReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDeliveryNoteReportSummary.rdlc";
            }
            else if (rbtDetailed.Checked == true)
            {
                SetSubReportConditions();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptDeliveryNoteReportDetail.rdlc";
            }
        }
        #endregion
    }
}
