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
    public partial class frmPurchaseReport : atReportFormBase
    {
        #region Constructor
        public frmPurchaseReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entDepot;
        AccountLedger entAccountLedger;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;
        #endregion

        #region Populate Events
        private void PopulateUserFields()
        {
            try
            {
                lblUserField1.Text = GlobalFunctions.UserField1Caption + " :";
                lblUserField2.Text = GlobalFunctions.UserField2Caption + " :";
                lblUserField3.Text = GlobalFunctions.UserField3Caption + " :";
                lblUserField4.Text = GlobalFunctions.UserField4Caption + " :";
                lblUserField5.Text = GlobalFunctions.UserField5Caption + " :";
                lblUserField6.Text = GlobalFunctions.UserField6Caption + " :";
                lblUserField7.Text = GlobalFunctions.UserField7Caption + " :";
                lblUserField8.Text = GlobalFunctions.UserField8Caption + " :";
                lblUserField9.Text = GlobalFunctions.UserField9Caption + " :";
                lblUserField10.Text = GlobalFunctions.UserField10Caption + " :";

                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlHelper = new SqlHelper();
                DataSet dsUserFields = sqlHelper.ExecuteProcedure("sp_GetUserFields", sqlParameters);
                if (dsUserFields.Tables.Count == 0) return;
                DataView dv = dsUserFields.Tables[0].DefaultView;

                dv.RowFilter = "id = 1";
                var entUserField1 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField1.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1;
                    cmbUserField1.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField1.SelectedIndex = -1;
                }
                else { lblUserField1.Enabled = cmbUserField1.Enabled = false; }

                dv.RowFilter = "id = 2";
                var entUserField2 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField2.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2;
                    cmbUserField2.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField2.SelectedIndex = -1;
                }
                else { lblUserField2.Enabled = cmbUserField2.Enabled = false; }

                dv.RowFilter = "id = 3";
                var entUserField3 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField3.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3;
                    cmbUserField3.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField3.SelectedIndex = -1;
                }
                else { lblUserField3.Enabled = cmbUserField3.Enabled = false; }

                dv.RowFilter = "id = 4";
                var entUserField4 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField4.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4;
                    cmbUserField4.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField4.SelectedIndex = -1;
                }
                else { lblUserField4.Enabled = cmbUserField4.Enabled = false; }

                dv.RowFilter = "id = 5";
                var entUserField5 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField5.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5;
                    cmbUserField5.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField5.SelectedIndex = -1;
                }
                else { lblUserField5.Enabled = cmbUserField5.Enabled = false; }

                dv.RowFilter = "id = 6";
                var entUserField6 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField6.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6;
                    cmbUserField6.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField6.SelectedIndex = -1;
                }
                else { lblUserField6.Enabled = cmbUserField6.Enabled = false; }

                dv.RowFilter = "id = 7";
                var entUserField7 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField7.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7;
                    cmbUserField7.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField7.SelectedIndex = -1;
                }
                else { lblUserField7.Enabled = cmbUserField7.Enabled = false; }

                dv.RowFilter = "id = 8";
                var entUserField8 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField8.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8;
                    cmbUserField8.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField8.SelectedIndex = -1;
                }
                else { lblUserField8.Enabled = cmbUserField8.Enabled = false; }

                dv.RowFilter = "id = 9";
                var entUserField9 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField9.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9;
                    cmbUserField9.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField9.SelectedIndex = -1;
                }
                else { lblUserField9.Enabled = cmbUserField9.Enabled = false; }

                dv.RowFilter = "id = 10";
                var entUserField10 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField10.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10;
                    cmbUserField10.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField10.SelectedIndex = -1;
                }
                else { lblUserField10.Enabled = cmbUserField10.Enabled = false; }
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
                var entPurchaseHDR = db.PurchaseHDRs.Select(x => new { VoucherNo = x.VoucherNo, PartysVno = x.PartysVno, Remarks = x.Remarks }).ToList();

                #region Supplier Group
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                    cmbSupplierGroup.DataSource = SupplierGroups;
                    cmbSupplierGroup.DisplayMember = "SupplierGroup";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    ChkSupplierGroup.Text = GlobalFunctions.LanguageCulture == "ar-QA" ? ": "+MessageKeys.MsgGroupWise : ChkSupplierGroup.Text = MessageKeys.MsgGroupWise + " :";

                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    cmbSupplierGroup.DataSource = PartyandSupplierGroups;
                    cmbSupplierGroup.DisplayMember = "Name";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
                #endregion

                #region Reference Voucher Number & Voucher Number
                var VoucherNumber = entPurchaseHDR.ToList();
                txtReferenceVoucherNo.LoadSuggest(VoucherNumber, "PartysVno");
                txtVoucherNumber.LoadSuggest(VoucherNumber, "VoucherNo");
                #endregion

                #region Remarks
                var Remarks = entPurchaseHDR.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
                #endregion

                #region Depot
                List<Branch> entDepots = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref cmbDepotName, entDepots, "Name", "id");
                #endregion

                #region Purchase Account
                List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53).ToList();
                entAccountLedger = new AccountLedger();
                entAccountLedger.id = 0;
                entAccountLedger.LedgerCode = "0";
                entAccountLedger.LedgerName = MessageKeys.MsgAll;
                entAccountLedgers.Insert(0, entAccountLedger);
                objLib.fnFillCombo(ref cmbPurchaseAccount, entAccountLedgers, "LedgerName", "id");
                #endregion

                #region PurchaseType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.ShowPurchaseType))
                {
                    var entPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
                    var entPurchaseType = new MasterValue();
                    entPurchaseType.id = 0;
                    entPurchaseType.Description = MessageKeys.MsgAll;
                    entPurchaseTypes.Insert(0, entPurchaseType);
                    objLib.fnFillCombo(ref cmbPurchaseType, entPurchaseTypes, "Description", "id");
                }
                #endregion

                #region Analysis Type
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    var entAnalysisTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                    var entAnalysisType = new MasterValue();
                    entAnalysisType.id = 0;
                    entAnalysisType.Description = MessageKeys.MsgAll;
                    entAnalysisTypes.Insert(0, entAnalysisType);
                    objLib.fnFillCombo(ref cmbAnalysisType, entAnalysisTypes, "Description", "id");
                }
                #endregion

                #region ProductGroup
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
                #endregion

                #region UserType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    || GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    var mvPurchaseDtl = db.PurchaseDTLs.Where(x => x.UserType1 != null && x.UserType2 != null && x.UserType3 != null && x.UserType4 != null).
                    Select(x => new { UserType1 = x.UserType1, UserType2 = x.UserType2, UserType3 = x.UserType3, UserType4 = x.UserType4 }).ToList();
                    txtUserType1.LoadSuggest(mvPurchaseDtl, "UserType1");
                    txtUserType2.LoadSuggest(mvPurchaseDtl, "UserType2");
                    txtUserType3.LoadSuggest(mvPurchaseDtl, "UserType3");
                    txtUserType4.LoadSuggest(mvPurchaseDtl, "UserType4");
                }
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetUserTypeCaptions()
        {
            try
            {
                lblUserType1.Text = Common.GlobalFunctions.UserType1Caption;
                lblUserType2.Text = Common.GlobalFunctions.UserType2Caption;
                lblUserType3.Text = Common.GlobalFunctions.UserType3Caption;
                lblUserType4.Text = Common.GlobalFunctions.UserType4Caption;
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
                pnlSanctionStatus.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseInvoice);

                //**PanelCurrencyOption
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                if (pnlSanctionStatus.Visible == false && pnlCurrencyCriteria.Visible)
                {
                    pnlCurrencyCriteria.Location = pnlSanctionStatus.Location;
                }

                //**Batch*//
                cmbBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);

                //**AnalysisType Visiblity will check in the rbtDetailed_Checked Changed Event.

                //**UserTypeVisiblity**//
                lblUserType1.Visible = txtUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
                lblUserType2.Visible = txtUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
                lblUserType3.Visible = txtUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
                lblUserType4.Visible = txtUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);
                
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    GrpUserTypewise.Visible = false;
                }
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
                cmbSupplierGroup.SelectedIndex = -1;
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
                pnlForDetail.Enabled = false;
                pnlSearchByAdvanced.Enabled = false;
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
                cmbBatchName.SelectedValue = -1;
                chkProductGroup.Checked = false;
                ChkIMEI.Checked = false;
                lblAnalysisType.Visible = false;
                cmbAnalysisType.Visible = false;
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
                pnlForDetail.Enabled = true;
                pnlSearchByAdvanced.Enabled = true;
                rbtProductwise.Checked = true;
                GrpVoucherNumberwise.Enabled = false;
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    lblAnalysisType.Visible = true;
                    cmbAnalysisType.Visible = true;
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
                if (cmbAnalysisType.Visible == true && cmbAnalysisType.Text.Trim() != MessageKeys.MsgAll)
                {
                    _AnalysisCondition.Append(" AnalysisType = '" + cmbAnalysisType.Text + "'And");
                }
                if (_AnalysisCondition.ToString() != string.Empty)
                {
                    _AnalysisCondition.Remove(_AnalysisCondition.ToString().Length - 3, 3);
                }
                if (txtProductName.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" ProductName = '" + txtProductName.Text + "'And");
                }
                if (cmbBatchName.Visible == true && cmbBatchName.Text.Trim() != MessageKeys.MsgAll && cmbBatchName.Text.Trim() != "")
                {
                    _ProductwiseCondition.Append(" BatchName = '" + cmbBatchName.Text + "'And");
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
                

                //UserFields
                if (cmbUserField1.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField1 = '" + cmbUserField1.Text + "'And");
                }
                if (cmbUserField2.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField2 = '" + cmbUserField2.Text + "'And");
                }
                if (cmbUserField3.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField3 = '" + cmbUserField3.Text + "'And");
                }
                if (cmbUserField4.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField4 = '" + cmbUserField4.Text + "'And");
                }
                if (cmbUserField5.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField5 = '" + cmbUserField5.Text + "'And");
                }
                if (cmbUserField6.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField6 = '" + cmbUserField6.Text + "'And");
                }
                if (cmbUserField7.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField7 = '" + cmbUserField7.Text + "'And");
                }
                if (cmbUserField8.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField8 = '" + cmbUserField8.Text + "'And");
                }
                if (cmbUserField9.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField9 = '" + cmbUserField9.Text + "'And");
                }
                if (cmbUserField10.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField10 = '" + cmbUserField10.Text + "'And");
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
            if (rbtDetailed.Checked)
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
            sFilterCriteria = (cmbSupplierGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + cmbSupplierGroup.Text) : sFilterCriteria;
            sFilterCriteria = (chkReferenceBillDate.Checked)?(sFilterCriteria + "\n" + MessageKeys.MsgReferenceBillDate + " = " +dtpReferenceVoucherDate.Text):sFilterCriteria;

            sFilterCriteria = (txtReferenceVoucherNo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceVoucherNo + " = " + txtReferenceVoucherNo.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;
            sFilterCriteria = (cmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepotName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPurchaseAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseAccount + " = " + cmbPurchaseAccount.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPurchaseType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseType + " = " + cmbPurchaseType.Text) : sFilterCriteria;

            sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysis + " = " + cmbAnalysisType.Text) : sFilterCriteria;
            sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
           if (rbtDetailed.Checked)
           {
               sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
               sFilterCriteria = (cmbBatchName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch + " = " + cmbBatchName.Text) : sFilterCriteria;
               sFilterCriteria = (txtIMEI.Text.Trim() != "") ? (sFilterCriteria + "\n" + "IMEI = " + txtIMEI.Text) : sFilterCriteria;
               sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
               sFilterCriteria = (txtVoucherNumber.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
               sFilterCriteria = (txtUserType1.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType1 + " = " + txtUserType1.Text) : sFilterCriteria;
               sFilterCriteria = (txtUserType2.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType2 + " = " + txtUserType2.Text) : sFilterCriteria;
               sFilterCriteria = (txtUserType3.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType3 + " = " + txtUserType3.Text) : sFilterCriteria;
               sFilterCriteria = (txtUserType4.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType4 + " = " + txtUserType4.Text) : sFilterCriteria;

                //UserFields
                sFilterCriteria = (cmbUserField1.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField1 + " = " + cmbUserField1.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField2.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField2 + " = " + cmbUserField2.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField3.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField3 + " = " + cmbUserField3.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField4.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField4 + " = " + cmbUserField4.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField5.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField5 + " = " + cmbUserField5.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField6.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField6 + " = " + cmbUserField6.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField7.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField7 + " = " + cmbUserField7.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField8.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField8 + " = " + cmbUserField8.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField9.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField9 + " = " + cmbUserField9.Text) : sFilterCriteria;
                sFilterCriteria = (cmbUserField10.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField10 + " = " + cmbUserField10.Text) : sFilterCriteria;

            }
            if (rbtCompany.Visible)
           {
               sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
           }
           if (pnlSearchByCommon.Visible == true && rbtAll.Checked == false)
           {
               sFilterCriteria = (rbtCreditPurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCreditPurchase) : (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCashPurchase);
           }
           if (pnlSanctionStatus.Visible == true && rbtAllForSanctionedOrNot.Checked == false)
           {
               sFilterCriteria = (rbtSanctioned.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSanctioned) : (sFilterCriteria + "\n" + MessageKeys.MsgNotSanctioned);
           }

           }
        
        #endregion

        #region Form Events
        private void frmPurchaseReport_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;
                ChkSupplierGroup.Enabled = true;
                rbtSummarised.Checked = true;
                SummaryReportFormStyle();
                PopulateCommonSearchingValues();
                PopulateUserFields();
                SetUserTypeCaptions();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), CashList, PartyList, SupplierList);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupplier.Text = frm.SelectedSupplierName;
                    txtSupplier.Tag = frm.SelectedAccountID;
                    txtSupplier.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtSupplier.Text = "";
                    e.Handled = true;
                }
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
        private void rbtDetailed_CheckedChanged(object sender, EventArgs e)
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
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChkSupplierGroup.Enabled = true;
                CashList = PartyList = SupplierList = 1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCreditPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChkSupplierGroup.Enabled = true;
                CashList = 0;
                PartyList = SupplierList = 1;
                ClearAllFileds();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCashPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ClearAllFileds();
                ChkSupplierGroup.Enabled = false;
                ChkSupplierGroup.Checked = false;
                CashList = 1;
                PartyList = SupplierList = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpProductwise.Enabled = true;
                GrpVoucherNumberwise.Enabled = false;
                txtVoucherNumber.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtVoucherNowise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpProductwise.Enabled = false;
                GrpVoucherNumberwise.Enabled = true;
                ChkIMEI.Checked = false;
                chkProductGroup.Checked = false;
                txtProductName.Text = "";
                cmbBatchName.SelectedValue = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkSupplierGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true)
                {
                    cmbSupplierGroup.Enabled = true;
                    lblSupplier.Enabled = false;
                    txtSupplier.Enabled = false;
                    txtSupplier.Text = "";
                }
                else
                {
                    cmbSupplierGroup.Enabled = false;
                    cmbSupplierGroup.SelectedIndex = -1;
                    lblSupplier.Enabled = true;
                    txtSupplier.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkPartysVoucherDate_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                if (chkReferenceBillDate.Checked == true)
                {
                    dtpReferenceVoucherDate.Enabled = true;
                }
                else
                {
                    dtpReferenceVoucherDate.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkIMEI_CheckedChanged(object sender, EventArgs e)
        {
            try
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
            catch (Exception)
            {
                throw;
            }
        }
        private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkProductGroup.Checked == true)
                {
                    cmbProductGroup.Enabled = true;
                    pnlProduct.Enabled = false;
                    ChkIMEI.Checked = false;
                    txtProductName.Text = "";
                    cmbBatchName.SelectedIndex = -1;
                }
                else
                {
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                    pnlProduct.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                    //**PopulateSelectedProductBatches**//
                    if (GlobalFunctions.GetANISettings((int)ENANISettings.Batch))
                    {
                        int SelectedProductID = txtProductName.Tag.ToString().ToInt32();
                        var entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == SelectedProductID && x.BatchName != "").ToList();
                        var entProductBatch = new ProductBatch();
                        entProductBatch.id = 0;
                        entProductBatch.BatchName = MessageKeys.MsgAll;
                        entProductBatches.Insert(0, entProductBatch);
                        objLib.fnFillCombo(ref cmbBatchName, entProductBatches, "BatchName", "id");
                    }
                }
                else
                {
                    cmbBatchName.DataSource = null;
                    cmbBatchName.Items.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmPurchaseReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F10)
            {
                if (!GlobalFunctions.blnSerialNumberTracking) { return; }
                SearchSerialNumberView frm = new SearchSerialNumberView("");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    txtProductName.Text = frm.selectedProductName;
                }
            }
        }
        #endregion

        #region Framework Events
        private bool frmPurchaseReport_atValidate(object source)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true && cmbSupplierGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (chkProductGroup.Checked == true && cmbProductGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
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
        private void frmPurchaseReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPurchaseReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                    if (rbtCashPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "1"));
                    }
                    else if (rbtCreditPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "0"));
                    }
                    if (rbtSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "1"));
                    }
                    else if (rbtNonSactioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "0"));
                    }
                    sqlParameters.Add(new SqlParameter("SupplierID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag));
                    sqlParameters.Add(new SqlParameter("ReferenceBillNo", txtReferenceVoucherNo.Text));
                    sqlParameters.Add(new SqlParameter("ReferenceBillDate", chkReferenceBillDate.Checked ? dtpReferenceVoucherDate.Value.ToString2() : ""));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepotName.Text != string.Empty ? cmbDepotName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseAccount", cmbPurchaseAccount.Text != string.Empty ? cmbPurchaseAccount.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseType", cmbPurchaseType.Text != string.Empty ? cmbPurchaseType.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbSupplierGroup.Text.Trim() == string.Empty ? "" : cmbSupplierGroup.Text));
                    sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsPurchaseReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {

                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPurchaseReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                    if (rbtCashPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "1"));
                    }
                    else if (rbtCreditPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "0"));
                    }
                    if (rbtSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "1"));
                    }
                    else if (rbtNonSactioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "0"));
                    }
                    sqlParameters.Add(new SqlParameter("SupplierID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag));
                    sqlParameters.Add(new SqlParameter("ReferenceBillNo", txtReferenceVoucherNo.Text));
                    sqlParameters.Add(new SqlParameter("ReferenceBillDate", chkReferenceBillDate.Checked ? dtpReferenceVoucherDate.Value.ToString2() : ""));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepotName.Text != string.Empty ? cmbDepotName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseAccount", cmbPurchaseAccount.Text != string.Empty ? cmbPurchaseAccount.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseType", cmbPurchaseType.Text != string.Empty ? cmbPurchaseType.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? -1 : txtProductName.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("BatchID", cmbBatchName.Text.Trim() == "" || cmbBatchName.Text.Trim() == MessageKeys.MsgAll ? -1 : cmbBatchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text.Trim() == "" ? 1 : cmbProductGroup.SelectedValue.ToString2().ToInt32())); //**If Select Non should select Master
                    sqlParameters.Add(new SqlParameter("usertype1", txtUserType1.Text));
                    sqlParameters.Add(new SqlParameter("usertype2", txtUserType2.Text));
                    sqlParameters.Add(new SqlParameter("usertype3", txtUserType3.Text));
                    sqlParameters.Add(new SqlParameter("usertype4", txtUserType4.Text));
                    sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysisType.Text.Trim() == "" || cmbAnalysisType.Text.Trim() == MessageKeys.MsgAll ? -1 : cmbAnalysisType.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbSupplierGroup.Text.Trim() == string.Empty ? "" : cmbSupplierGroup.Text));
                    sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    sqlParameters.Add(new SqlParameter("UserField1", cmbUserField1.Text));
                    sqlParameters.Add(new SqlParameter("UserField2", cmbUserField2.Text));
                    sqlParameters.Add(new SqlParameter("UserField3", cmbUserField3.Text));
                    sqlParameters.Add(new SqlParameter("UserField4", cmbUserField4.Text));
                    sqlParameters.Add(new SqlParameter("UserField5", cmbUserField5.Text));
                    sqlParameters.Add(new SqlParameter("UserField6", cmbUserField6.Text));
                    sqlParameters.Add(new SqlParameter("UserField7", cmbUserField7.Text));
                    sqlParameters.Add(new SqlParameter("UserField8", cmbUserField8.Text));
                    sqlParameters.Add(new SqlParameter("UserField9", cmbUserField9.Text));
                    sqlParameters.Add(new SqlParameter("UserField10", cmbUserField10.Text));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsPurchaseReportDetail";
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
        private void frmPurchaseReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                string sComCur = e.Parameters["ComCur"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsPurchaseReportDetailSub")
                {
                    string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlParameters.Add(new SqlParameter("MultiQty", GlobalFunctions.blnMultiQtyColumnInTransactions));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseReportDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsProductDetail = new DataSet();
                    DataTable dtPrdDtl = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtPrdDtl = rows.CopyToDataTable();
                    }
                    dtPrdDtl.TableName = "dsPurchaseReportDetailSub";
                    dsProductDetail.Tables.Add(dtPrdDtl);
                    ReportDataSource rds = new ReportDataSource("dsPurchaseReportDetailSub", dsProductDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsPurchaseReportAnalysisSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseReportAnalysisSub", sqlParameters);
                    DataSet dsAnalysis = new DataSet();
                    DataTable dtAnalysis = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_AnalysisCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtAnalysis = rows.CopyToDataTable();
                    }
                    dtAnalysis.TableName = "dsPurchaseReportAnalysisSub";
                    dsAnalysis.Tables.Add(dtAnalysis);
                    ReportDataSource rds = new ReportDataSource("dsPurchaseReportAnalysisSub", dsAnalysis.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsPurchaseReportAdjustmentSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseReportAdjustmentSub", sqlParameters);
                    ds.Tables[0].TableName = "dsPurchaseReportAdjustmentSub";
                    ReportDataSource rds1 = new ReportDataSource("dsPurchaseReportAdjustmentSub", ds.Tables[0]);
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmPurchaseReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseReportSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseReportDetail.rdlc";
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
