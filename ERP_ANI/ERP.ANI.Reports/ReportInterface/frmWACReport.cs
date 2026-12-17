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
    public partial class frmWACReport : atReportFormBase
    {
        #region Private Variables
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entDepot;
        AccountLedger entAccountLedger;
        List<AccountLedger> entCashOrSupplier;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmWACReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                #region Supplier Group
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                    CmbSupplierGroup.DataSource = SupplierGroups;
                    CmbSupplierGroup.DisplayMember = "SupplierGroup";
                    CmbSupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    ChkSupplierGroup.Text = GlobalFunctions.LanguageCulture == "ar-QA" ? ": " + MessageKeys.MsgGroupWise : ChkSupplierGroup.Text = MessageKeys.MsgGroupWise + " :";

                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    CmbSupplierGroup.DataSource = PartyandSupplierGroups;
                    CmbSupplierGroup.DisplayMember = "Name";
                    CmbSupplierGroup.SelectedIndex = -1;
                }
                #endregion

                //**Branch**//
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref CmbBranchName, entBranches, "Name", "id");

                //**Depot**//
                List<Branch> entDepots = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                           .Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref CmbDepotName, entDepots, "Name", "id");

                //**PurchaseAccount**//
                List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53).ToList();
                entAccountLedger = new AccountLedger();
                entAccountLedger.id = 0;
                entAccountLedger.LedgerCode = "0";
                entAccountLedger.LedgerName = MessageKeys.MsgAll;
                entAccountLedgers.Insert(0, entAccountLedger);
                objLib.fnFillCombo(ref CmbPurchaseAccount, entAccountLedgers, "LedgerName", "LedgerCode");

                #region PurchaseType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.ShowPurchaseType))
                {
                    var entPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
                    var entPurchaseType = new MasterValue();
                    entPurchaseType.id = 0;
                    entPurchaseType.Description = MessageKeys.MsgAll;
                    entPurchaseTypes.Insert(0, entPurchaseType);
                    objLib.fnFillCombo(ref CmbPurchaseType, entPurchaseTypes, "Description", "id");
                }
                #endregion

                //**ProductGroup**//
                CmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                CmbProductGroup.DisplayMember = "Name";
                CmbProductGroup.ValueMember = "id";
                CmbProductGroup.SelectedIndex = -1;

                //**VoucherNumber and Partys Voucher Number**//
                var entwacHDR = db.WacHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtVoucherNumber.LoadSuggest(entwacHDR, "VoucherNo");

                #region UserType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    || GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    var mvWACDtl = db.WacDTLs.Where(x => x.UserType1 != null && x.UserType2 != null && x.UserType3 != null && x.UserType4 != null).
                    Select(x => new { UserType1 = x.UserType1, UserType2 = x.UserType2, UserType3 = x.UserType3, UserType4 = x.UserType4 }).ToList();
                    txtUserType1.LoadSuggest(mvWACDtl, "UserType1");
                    txtUserType2.LoadSuggest(mvWACDtl, "UserType2");
                    txtUserType3.LoadSuggest(mvWACDtl, "UserType3");
                    txtUserType4.LoadSuggest(mvWACDtl, "UserType4");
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
                //**UserTypeVisiblity**//
                lblUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
                txtUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
                lblUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
                txtUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
                lblUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
                txtUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
                lblUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);
                txtUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);

                //**PanelCurrencyOption

                //**Batch*//
                CmbBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);

                //**AnalysisType Visiblity will check in the rbtDetailed_Checked Changed Event.

                if (!GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    GrpUserTypewise.Visible = false;
                }

                lblPurchaseType.Visible = CmbPurchaseType.Visible = GlobalFunctions.blnShowPurchaseType;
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
                pnlForDetail.Enabled = false;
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
                GrpVoucherNumberwise.Enabled = false;
               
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
                
                if (_AnalysisCondition.ToString() != string.Empty)
                {
                    _AnalysisCondition.Remove(_AnalysisCondition.ToString().Length - 3, 3);
                }
                if (txtProductName.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DProductName = '" + txtProductName.Text + "'And");
                }
                if (CmbBatchName.Visible == true && CmbBatchName.Text.Trim() != MessageKeys.MsgAll && CmbBatchName.Text.Trim() != "")
                {
                    _ProductwiseCondition.Append(" DBatchName = '" + CmbBatchName.Text + "'And");
                }
                if (txtIMEI.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DIMEI = '" + txtIMEI.Text + "'And");
                }
                if (txtUserType1.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DUserType1 = '" + txtUserType1.Text + "'And");
                }
                if (txtUserType2.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DUserType2 = '" + txtUserType2.Text + "'And");
                }
                if (txtUserType3.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DUserType3 = '" + txtUserType3.Text + "'And");
                }
                if (txtUserType4.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" DUserType4 = '" + txtUserType4.Text + "'And");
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
            sFilterCriteria = (ChkSupplierGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + CmbSupplierGroup.Text) : sFilterCriteria;
            sFilterCriteria = (chkReferenceBillDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceBillDate + " = " + dtpReferenceVoucherDate.Text) : sFilterCriteria;
            sFilterCriteria = (txtReferenceVoucherNo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgReferenceVoucherNo + " = " + txtReferenceVoucherNo.Text) : sFilterCriteria;            
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + CmbBranchName.Text;
            sFilterCriteria = (CmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + CmbDepotName.Text) : sFilterCriteria;
            sFilterCriteria = (CmbPurchaseAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseAccount + " = " + CmbPurchaseAccount.Text) : sFilterCriteria;
            sFilterCriteria = (CmbPurchaseType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseType + " = " + CmbPurchaseType.Text) : sFilterCriteria;
            
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (CmbBatchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch + " = " + CmbBatchName.Text) : sFilterCriteria;
                sFilterCriteria = (txtIMEI.Text.Trim() != "") ? (sFilterCriteria + "\n" + "IMEI = " + txtIMEI.Text) : sFilterCriteria;
                sFilterCriteria = (CmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + CmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtVoucherNumber.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType1.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType1 + " = " + txtUserType1.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType2.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType2 + " = " + txtUserType2.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType3.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType3 + " = " + txtUserType3.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType4.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType4 + " = " + txtUserType4.Text) : sFilterCriteria;
            }
            if (pnlSearchByCommon.Visible == true && rbtAll.Checked == false)
            {
                sFilterCriteria = (rbtAgainstPurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAgainstPurchase) : (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAgainstMaterialReceipt);
            }
            
        }
        #endregion

        #region Form Events
        private void frmWACReport_Load(object sender, EventArgs e)
        {
            try
            {
                rbtSummarised.Checked = true;
                SummaryReportFormStyle();
                PopulateCommonSearchingValues();
                SetUserTypeCaptions();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
                lblReferenceBillNumber.Enabled = txtReferenceVoucherNo.Enabled = chkReferenceBillDate.Enabled = dtpReferenceVoucherDate.Enabled = false;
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
                SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), 1, 1, 1);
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
        private void rbtAgainstPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblReferenceBillNumber.Enabled = txtReferenceVoucherNo.Enabled = chkReferenceBillDate.Enabled = dtpReferenceVoucherDate.Enabled = true;
                List<PurchaseHDR> mvPurchase = db.PurchaseHDRs.Where(x => x.PartysVno != "").ToList();
                txtReferenceVoucherNo.LoadSuggest(mvPurchase, "PartysVno");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAgainstMR_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                lblReferenceBillNumber.Enabled = txtReferenceVoucherNo.Enabled = chkReferenceBillDate.Enabled = dtpReferenceVoucherDate.Enabled = true;
                List<MaterialReceiptHDR> mvMaterialReceipt = db.MaterialReceiptHDRs.Where(x => x.PartysVno != "").ToList();
                txtReferenceVoucherNo.LoadSuggest(mvMaterialReceipt, "PartysVno");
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
                chkReferenceBillDate.Checked = false;
                txtReferenceVoucherNo.Text = "";
                lblReferenceBillNumber.Enabled = txtReferenceVoucherNo.Enabled = chkReferenceBillDate.Enabled = dtpReferenceVoucherDate.Enabled = false;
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
                        objLib.fnFillCombo(ref CmbBatchName, entProductBatches, "BatchName", "id");
                    }
                }
                else
                {
                    CmbBatchName.DataSource = null;
                    CmbBatchName.Items.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmWACReport_atValidate(object source)
        {
            try
            {
                if (ChkSupplierGroup.Checked == true && CmbSupplierGroup.SelectedValue == null)
                {
                    errProvider.SetError(CmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (chkProductGroup.Checked == true && CmbProductGroup.SelectedValue == null)
                {
                    errProvider.SetError(CmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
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
        private void frmWACReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptWACReportSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptWACReportDetail.rdlc";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        private void frmWACReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptWACReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgWACReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgWACReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", CmbBranchName.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("LedgerID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag));
                    sqlParameters.Add(new SqlParameter("PartyOrSupplierGroup", CmbSupplierGroup.Text));
                    if (rbtAgainstPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "1"));
                    }
                    else if (rbtAgainstMR.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "2"));
                    }
                    else if (rbtAll.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "0"));
                    }
                    sqlParameters.Add(new SqlParameter("ReferenceBillDate", chkReferenceBillDate.Checked ? dtpReferenceVoucherDate.Value.ToString2() : ""));
                    sqlParameters.Add(new SqlParameter("ReferenceBillNo", txtReferenceVoucherNo.Text));
                    sqlParameters.Add(new SqlParameter("Depot", CmbDepotName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurchaseAccount", CmbPurchaseAccount.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurchaseType",CmbPurchaseType.Text != string.Empty  ?  CmbPurchaseType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPWACReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsWACReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptWACReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgWACReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgWACReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", CmbBranchName.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? -1 : txtProductName.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("BatchID", CmbBatchName.Text.Trim() == "" || CmbBatchName.Text.Trim() == MessageKeys.MsgAll ? -1 : CmbBatchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", CmbProductGroup.Text.Trim() == "" ? 1 : CmbProductGroup.SelectedValue.ToString2().ToInt32())); //**If Select Non should select Master
                    sqlParameters.Add(new SqlParameter("usertype1", txtUserType1.Text));
                    sqlParameters.Add(new SqlParameter("usertype2", txtUserType2.Text));
                    sqlParameters.Add(new SqlParameter("usertype3", txtUserType3.Text));
                    sqlParameters.Add(new SqlParameter("usertype4", txtUserType4.Text));
                    sqlParameters.Add(new SqlParameter("LedgerID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag));
                    sqlParameters.Add(new SqlParameter("PartyOrSupplierGroup", CmbSupplierGroup.Text));
                    if (rbtAgainstPurchase.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "1"));
                    }
                    else if (rbtAgainstMR.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "2"));
                    }
                    else if (rbtAll.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("WACFromPIOrMR", "0"));
                    }
                    sqlParameters.Add(new SqlParameter("ReferenceBillDate", chkReferenceBillDate.Checked ? dtpReferenceVoucherDate.Value.ToString2() : ""));
                    sqlParameters.Add(new SqlParameter("ReferenceBillNo", txtReferenceVoucherNo.Text));
                    sqlParameters.Add(new SqlParameter("Depot", CmbDepotName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurchaseAccount", CmbPurchaseAccount.SelectedValue));
                    sqlParameters.Add(new SqlParameter("PurchaseType", CmbPurchaseType.Text != string.Empty ? CmbPurchaseType.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    sqlParameters.Add(new SqlParameter("WACVoucherNo", txtVoucherNumber.Text));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPWACReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsWACReportDetail";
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
        private void frmWACReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsWACReportDetailSub")
                {
                    string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPWACReportDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsProductDetail = new DataSet();
                    DataTable dtPrdDtl = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtPrdDtl = rows.CopyToDataTable();
                    }
                    dtPrdDtl.TableName = "dsWACReportDetailSub";
                    dsProductDetail.Tables.Add(dtPrdDtl);
                    ReportDataSource rds = new ReportDataSource("dsWACReportDetailSub", dsProductDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsWACReportAdjustmentSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPWACReportAdjustmentSub", sqlParameters);
                    ds.Tables[0].TableName = "dsWACReportAdjustmentSub";
                    ReportDataSource rds1 = new ReportDataSource("dsWACReportAdjustmentSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
               
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmWACReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_WAC, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_WacHDR_Log", rowid.ToInt32());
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
