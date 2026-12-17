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
    public partial class PurchaseIntegratedReport : atReportFormBase
    {
        #region Constructor
        public PurchaseIntegratedReport()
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
        Branch entBranch;
        Branch entDepot;
        AccountLedger entAccountLedger;
        List <AccountLedger> entCashOrSupplier;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;
        #endregion

        #region Populate Events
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
                    ChkSupplierGroup.Text = GlobalFunctions.LanguageCulture == "ar-QA" ? ": " + MessageKeys.MsgGroupWise : ChkSupplierGroup.Text = MessageKeys.MsgGroupWise + " :";

                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    cmbSupplierGroup.DataSource = PartyandSupplierGroups;
                    cmbSupplierGroup.DisplayMember = "Name";
                    cmbSupplierGroup.SelectedIndex = -1;
                }
                #endregion

                #region Remarks
                var Remarks = entPurchaseHDR.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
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
                objLib.fnFillCombo(ref cmbDepot, entDepots, "Name", "id");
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

                #region Currency
                List<CurrencyHDR> entCurrencys = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                CurrencyHDR entCurrency = new CurrencyHDR();
                entCurrency.id = 0;
                entCurrency.Description = MessageKeys.MsgAll;
                entCurrencys.Insert(0, entCurrency);
                objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "Description", "id");
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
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

                var entUserField1 = db.ProductVRLs.Where(x => x.UserField1 != "").Select(x => new { UserField1 = x.UserField1 }).GroupBy(x => x.UserField1).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField1.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1;
                    cmbUserField1.DisplayMember = "UserField1";
                    cmbUserField1.SelectedIndex = -1;
                }
                else { lblUserField1.Enabled = cmbUserField1.Enabled = false; }

                var entUserField2 = db.ProductVRLs.Where(x => x.UserField2 != "").Select(x => new { UserField2 = x.UserField2 }).GroupBy(x => x.UserField2).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField2.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2;
                    cmbUserField2.DisplayMember = "UserField2";
                    cmbUserField2.SelectedIndex = -1;
                }
                else { lblUserField2.Enabled = cmbUserField2.Enabled = false; }

                var entUserField3 = db.ProductVRLs.Where(x => x.UserField3 != "").Select(x => new { UserField3 = x.UserField3 }).GroupBy(x => x.UserField3).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField3.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3;
                    cmbUserField3.DisplayMember = "UserField3";
                    cmbUserField3.SelectedIndex = -1;
                }
                else { lblUserField3.Enabled = cmbUserField3.Enabled = false; }

                var entUserField4 = db.ProductVRLs.Where(x => x.UserField4 != "").Select(x => new { UserField4 = x.UserField4 }).GroupBy(x => x.UserField4).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField4.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4;
                    cmbUserField4.DisplayMember = "UserField4";
                    cmbUserField4.SelectedIndex = -1;
                }
                else { lblUserField4.Enabled = cmbUserField4.Enabled = false; }

                var entUserField5 = db.ProductVRLs.Where(x => x.UserField5 != "").Select(x => new { UserField5 = x.UserField5 }).GroupBy(x => x.UserField5).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField5.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5;
                    cmbUserField5.DisplayMember = "UserField5";
                    cmbUserField5.SelectedIndex = -1;
                }
                else { lblUserField5.Enabled = cmbUserField5.Enabled = false; }

                var entUserField6 = db.ProductVRLs.Where(x => x.UserField6 != "").Select(x => new { UserField6 = x.UserField6 }).GroupBy(x => x.UserField6).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField6.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6;
                    cmbUserField6.DisplayMember = "UserField6";
                    cmbUserField6.SelectedIndex = -1;
                }
                else { lblUserField6.Enabled = cmbUserField6.Enabled = false; }

                var entUserField7 = db.ProductVRLs.Where(x => x.UserField7 != "").Select(x => new { UserField7 = x.UserField7 }).GroupBy(x => x.UserField7).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField7.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7;
                    cmbUserField7.DisplayMember = "UserField7";
                    cmbUserField7.SelectedIndex = -1;
                }
                else { lblUserField7.Enabled = cmbUserField7.Enabled = false; }

                var entUserField8 = db.ProductVRLs.Where(x => x.UserField8 != "").Select(x => new { UserField8 = x.UserField8 }).GroupBy(x => x.UserField8).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField8.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8;
                    cmbUserField8.DisplayMember = "UserField8";
                    cmbUserField8.SelectedIndex = -1;
                }
                else { lblUserField8.Enabled = cmbUserField8.Enabled = false; }

                var entUserField9 = db.ProductVRLs.Where(x => x.UserField9 != "").Select(x => new { UserField9 = x.UserField9 }).GroupBy(x => x.UserField9).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField9.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9;
                    cmbUserField9.DisplayMember = "UserField9";
                    cmbUserField9.SelectedIndex = -1;
                }
                else { lblUserField9.Enabled = cmbUserField9.Enabled = false; }

                var entUserField10 = db.ProductVRLs.Where(x => x.UserField10 != "").Select(x => new { UserField10 = x.UserField10 }).GroupBy(x => x.UserField10).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField10.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10;
                    cmbUserField10.DisplayMember = "UserField10";
                    cmbUserField10.SelectedIndex = -1;
                }
                else { lblUserField10.Enabled = cmbUserField10.Enabled = false; }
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
                lblCurrencyName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                cmbCurrency.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                if (pnlSanctionStatus.Visible == false && pnlCurrencyCriteria.Visible)
                {
                    pnlCurrencyCriteria.Location = pnlSanctionStatus.Location;
                }
                //**PurchaseType**//
                lblPurchaseType.Enabled = cmbPurchaseType.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.ShowPurchaseType);

                //**Batch**//
                lblBatchName.Visible = cmbBatchName.Visible = GlobalFunctions.blnBatch;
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
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtVoucherwise.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgVoucherNumber;
            }
            if (rbtProductwise.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgProduct;
            }
            if (rbtSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria +  "\n" + MessageKeys.MsgSummary;
            }
            if (rbtDetail.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgDetail;
            }
            if (rbtConsolidated.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgConsolidated;
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgReportOf + "\n";
            sFilterCriteria = (chkPurchaseInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseInvoice + " ") : sFilterCriteria;
            sFilterCriteria = (chkPurchaseReturn.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseReturn + " ") : sFilterCriteria;
            if (rbtVoucherwise.Checked)
            {
                sFilterCriteria = (txtSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + txtSupplier.Text) : sFilterCriteria;
                sFilterCriteria = (ChkSupplierGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + cmbSupplierGroup.Text) : sFilterCriteria;
                sFilterCriteria = (chkReferenceBillDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceBillDate + " = " + dtpReferenceVoucherDate.Text) : sFilterCriteria;
                sFilterCriteria = (txtReferenceVoucherNo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceVoucherNo + " = " + txtReferenceVoucherNo.Text) : sFilterCriteria;
                sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;
                sFilterCriteria = (cmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepotName.Text) : sFilterCriteria;
                sFilterCriteria = (cmbPurchaseAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseAccount + " = " + cmbPurchaseAccount.Text) : sFilterCriteria;
                sFilterCriteria = (cmbPurchaseType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseType + " = " + cmbPurchaseType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbCurrency.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + cmbCurrency.Text) : sFilterCriteria;
                sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
            }
            if (rbtProductwise.Checked)
            {
                sFilterCriteria = (radProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (radGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (radAllProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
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
                sFilterCriteria = (cmbBatchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatchName + " = " + cmbBatchName.Text) : (sFilterCriteria);
                sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
                sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);                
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
        private void PurchaseIntegratedReport_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;
                rbtVoucherwise.Checked = true;
                PopulateCommonSearchingValues();
                PopulateProductGroup();
                PopulateUserFields();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
                chkPurchaseInvoice.Checked = chkPurchaseReturn.Checked = true;
                tabPurchaseIntegratedReport.SelectedTab = tabVoucherwise;
                grpUserFields.Enabled = cmbProductGroup.Enabled = false;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
                rbtDetail.Enabled = false;
                rbtConsolidated.Enabled = false;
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
        private void chkReferenceBillDate_CheckedChanged(object sender, EventArgs e)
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
        private void rbtVoucherwise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtVoucherwise.Checked)
            {
                tabPurchaseIntegratedReport.SelectedTab = tabVoucherwise;
                rbtDetail.Enabled = false;
                rbtConsolidated.Enabled = false;
                rbtSummary.Checked = true;
            }
            else
            {
                rbtDetail.Enabled = true;
                rbtConsolidated.Enabled = true;
                tabPurchaseIntegratedReport.SelectedTab = tabProductwise;
            }
        }
        private void radProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbProductGroup.SelectedIndex = -1;
                cmbProductGroup.Enabled = false;
                txtProductName.Enabled = true;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
                lblBatchName.Enabled = cmbBatchName.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Text = "";
                txtProductName.Enabled = false;
                cmbProductGroup.Enabled = true;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbProductGroup.Enabled = txtProductName.Enabled = false;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkUserFieldwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkUserFieldwise.Checked)
                {
                    grpUserFields.Enabled = true;
                }
                else
                {
                    grpUserFields.Enabled = false;
                    cmbUserField1.SelectedIndex = -1;
                    cmbUserField2.SelectedIndex = -1;
                    cmbUserField3.SelectedIndex = -1;
                    cmbUserField4.SelectedIndex = -1;
                    cmbUserField5.SelectedIndex = -1;
                    cmbUserField6.SelectedIndex = -1;
                    cmbUserField7.SelectedIndex = -1;
                    cmbUserField8.SelectedIndex = -1;
                    cmbUserField9.SelectedIndex = -1;
                    cmbUserField10.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool PurchaseIntegratedReport_atValidate(object source)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true && cmbSupplierGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (!chkPurchaseInvoice.Checked && !chkPurchaseReturn.Checked)
                {
                    errProvider.SetError(chkPurchaseInvoice, MessageKeys.MsgAtleastOneOptionMustBeSelected);
                }
                if (rbtProductwise.Checked && radProductwise.Checked && txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (rbtProductwise.Checked && radGroupwise.Checked && cmbProductGroup.Text.Trim() == string.Empty)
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
        private void PurchaseIntegratedReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtVoucherwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseIntegratedVoucherwiseReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPurchaseIntegratedVoucherwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                    sqlParameters.Add(new SqlParameter("PurchaseInvoice", chkPurchaseInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseReturn", chkPurchaseReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CurrencyID", cmbCurrency.SelectedValue.ToInt32()));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbSupplierGroup.Text.Trim() == string.Empty ? "" : cmbSupplierGroup.Text));
                    sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPPurchaseIntegratedReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsPurchaseIntegratedReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if ( rbtProductwise.Checked == true)
                {
                    if (rbtSummary.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportSummary.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgPurchaseIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportDetail.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgPurchaseIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportConsolidated.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgPurchaseIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() != string.Empty ? txtProductName.Tag : 0));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.SelectedValue != null ? cmbProductGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("All", radAllProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BatchID", cmbBatchName.SelectedValue != null ? cmbBatchName.SelectedValue : 0));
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
                    sqlParameters.Add(new SqlParameter("PurchaseInvoice", chkPurchaseInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PurchaseReturn", chkPurchaseReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    if (rbtCashPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "1"));
                    }
                    else if (rbtCashPurchase.Checked)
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
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.Text != string.Empty ? cmbBranch.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepot.Text != string.Empty ? cmbDepot.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    SqlHelper sqlh = new SqlHelper();
                    if (rbtSummary.Checked == true)
                    {
                        ds = sqlh.ExecuteProcedure("SPPurchaseIntegratedProductWiseReportSummary", sqlParameters);
                        ds.Tables[0].TableName = "dsPurchaseIntegratedProductWiseReportSummary";
                        StringBuilder strCondition = new StringBuilder();
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsPurchaseIntegratedProductWiseReportSummary";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        ds = sqlh.ExecuteProcedure("SPPurchaseIntegratedProductWiseReportDetail", sqlParameters);
                        ds.Tables[0].TableName = "dsPurchaseIntegratedProductWiseReportDetail";
                        StringBuilder strCondition = new StringBuilder();
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsPurchaseIntegratedProductWiseReportDetail";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        ds = sqlh.ExecuteProcedure("SPPurchaseIntegratedProductWiseReportConsolidate", sqlParameters);
                        ds.Tables[0].TableName = "dsPurchaseIntegratedProductWiseReportConsolidate";
                        StringBuilder strCondition = new StringBuilder();
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsPurchaseIntegratedProductWiseReportConsolidate";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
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
        private void PurchaseIntegratedReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    if (transtype == "Purchase%20Invoice")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                    }
                    else if (transtype == "Purchase%20Return")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, rowid.ToInt32());
                    }
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    if (transtype == "Purchase%20Invoice")
                    {
                        aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                    }
                    else if (transtype == "Purchase%20Return")
                    {
                        aniHelper.ShowHistory("TB_ANI_PurchaseReturnHDR_Log", rowid.ToInt32());
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void PurchaseIntegratedReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtVoucherwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedReportSummary.rdlc";
                }
                else if (rbtProductwise.Checked == true)
                {

                    if (rbtSummary.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportSummary.rdlc";
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportDetail.rdlc";
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPurchaseIntegratedProductwiseReportConsolidated.rdlc";
                    }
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
