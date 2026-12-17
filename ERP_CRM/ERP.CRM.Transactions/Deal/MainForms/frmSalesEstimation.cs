using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Masters;
using atACC.CRM.Transactions.User_Controls;
using atACC.ADM.Masters;
using atACC.CRM.Masters.Forms;

namespace atACC.CRM.Transactions
{
    public partial class frmSalesEstimation : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SalesEstimation entCRMSalesEstimation;
        List<SalesEstimation> entCRMSalesEstimations;
        List<DealProductOrService> entDealProductOrServiceList;
        DealProductOrService entDealProductOrService;
        CommonLibClasses objLib;
        bool onLoad = true;
        string sQtyFormat,sAmountFormat;
        #endregion

        #region Constructor
        public frmSalesEstimation()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Methods
        private void LoadSettings()
        {
            sQtyFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
            sAmountFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            txtQuotedAmount.Format = sQtyFormat;
            txtDiscount.Format = sAmountFormat;
            Col_Qty.DefaultCellStyle.Format = sQtyFormat;
            lblCancelStatus.Visible = false;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
        }
        private void PopulateAgent()
        {
            try
            {
                List<Agent> entAgents = dbCRM.Agents.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                Agent entAgent = new Agent();
                entAgent.id = 0;
                entAgent.Name = MessageKeys.MsgNone;
                entAgents.Add(entAgent);
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                cmbAgent.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMSalesEstimation, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindProductDetailsGrid()
        {
            try
            {
                dgProductDetails.AutoGenerateColumns = false;
                dgProductDetails.DataSource = null;
                bindProductDetails.DataSource = null;
                bindProductDetails.DataSource = entDealProductOrServiceList;
                dgProductDetails.DataSource = bindProductDetails;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entCRMSalesEstimation = new SalesEstimation();
            entCRMSalesEstimations = new List<SalesEstimation>();
            entDealProductOrService = new DealProductOrService();
            entDealProductOrServiceList = new List<DealProductOrService>();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atDealInfo.Visible = false; atDealInfo.DealRating = 0;
            cmbAgent.SelectedIndex = -1;
            lblAgent.Enabled = cmbAgent.Enabled = false;
            txtQuotedAmount.Enabled = txtDiscount.Enabled = txtSalesEstimation.Enabled = false;
            lblQuotedAmount.Enabled = lblDiscount.Enabled = lblEstimationVoucher.Enabled = false;
            txtDealVoucherNo.Tag = txtSalesEstimation.Tag = null;
            BindProductDetailsGrid();
        }
        private void LoadDealInfo(int DealHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("DealHDRID", DealHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetDealDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atDealInfo.DealName = row["DealName"].ToString();
                atDealInfo.MobileNo = row["MobileNumber"].ToString();
                atDealInfo.DealSource = row["DealSource"].ToString();
                atDealInfo.DealMode = row["DealMode"].ToString();
                atDealInfo.DealStatus = row["DealStatus"].ToString();
                atDealInfo.DealStage = row["DealStage"].ToString();
                atDealInfo.DealRating = row["RatingOfDeal"].ToInt32();
            }
        }
        private void LoadDealProduct(int DealHDRID)
        {
            List<DealDTL> entDealDTLs = dbCRM.DealDTLs.Where(x => x.FK_DealHDRID == DealHDRID && x.ProductOrService == 1).ToList();
            if (entDealDTLs.Count > 0)
            {
                entDealProductOrServiceList = new List<DealProductOrService>();
                foreach (DealDTL Dealdtl in entDealDTLs)
                {
                    entDealProductOrService = new DealProductOrService();
                    entDealProductOrService.Id = Dealdtl.id;
                    entDealProductOrService.DealHDRID = Dealdtl.FK_DealHDRID;
                    entDealProductOrService.ProductOrService = Dealdtl.ProductOrService.ToInt32();
                    entDealProductOrService.SlNo = Dealdtl.SlNo;
                    entDealProductOrService.ProductID = Dealdtl.FK_ProductID;
                    entDealProductOrService.ServiceID = Dealdtl.FK_ServiceID;
                    if (entDealProductOrService.ProductOrService == 1)
                    {
                        Product prod = dbCRM.Products.Where(x => x.id == Dealdtl.FK_ProductID).SingleOrDefault();
                        entDealProductOrService.Code = prod.Code;
                        entDealProductOrService.Name = prod.Name;
                    }
                    entDealProductOrService.Qty = Dealdtl.Qty;
                    entDealProductOrService.ItemNote = Dealdtl.ItemNote;
                    entDealProductOrServiceList.Add(entDealProductOrService);
                }
                BindProductDetailsGrid();
            }
        }
        private void FindEstimationCount(int DealHDRID)
        {
            DateTime voucherdate = dtVoucherDate.Value;
            List<SalesEstimation> entCRMSalesEstimations = dbCRM.SalesEstimations.Where(x => x.FK_DealHDRID == DealHDRID && x.VoucherDate < voucherdate).ToList();
            if (entCRMSalesEstimations.Count > 0)
            {
                lblCountofEstimationValue.Value = entCRMSalesEstimations.Count + 1;
            }
            else
            {
                lblCountofEstimationValue.Value = 1;
            }
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.SalesEstimations.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.Items.Clear();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            dbCRM = atContext3.CreateContext();
            int _id = dbCRM.SalesEstimations
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        #endregion

        #region Form Events
        private void txtDealVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucherNo.Tag = frm.SelectedDealID;
                    txtDealVoucherNo.Text = frm.SelectedVoucherNo;
                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == frm.SelectedDealID).SingleOrDefault();
                    int iSalutation = entDealHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    if (entDealHDR.FK_Agent != null)
                    {
                        cmbAgent.SelectedValue = entDealHDR.FK_Agent;
                    }
                    else
                    {
                        cmbAgent.SelectedIndex = -1;
                    }
                    txtQuotedAmount.Value = entDealHDR.QuotedAmount.ToDecimal();
                    txtDiscount.Value = entDealHDR.Discount.ToDecimal();
                    txtDealVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtDealVoucherNo.Text != string.Empty)
                    {
                        LoadDealInfo(frm.SelectedDealID);
                        LoadDealProduct(frm.SelectedDealID);
                        FindEstimationCount(frm.SelectedDealID);
                    }
                    else
                    {
                        lblCountofEstimationValue.Value = 1;
                    }
                }
                else
                {
                    txtDealName.Text = txtDealName.Text = txtCustomer.Text = "";
                    txtDealName.SelectionStart = txtDealName.Text.Length;
                    txtDealName.Tag = null;
                    lblCountofEstimationValue.Value = 1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewSalesEstimation_Click(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Tag == null || txtDealVoucherNo.Tag.ToInt32() == 0)
            {
                errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                txtDealVoucherNo.Focus();
                return;
            }
            else
            {
                int? iSalesEstmationID = null; int? iAgentID = null; int? iPartyAccID = null;
                
                if (txtSalesEstimation.Tag.ToInt32() != 0 && txtSalesEstimation.Tag != null)
                {
                    iSalesEstmationID = txtSalesEstimation.Tag.ToInt32();
                }
                if (cmbAgent.SelectedValue.ToInt32() != 0 && cmbAgent.SelectedValue != null)
                {
                    iAgentID = cmbAgent.SelectedValue.ToInt32();
                }
                int iDealHdrid = txtDealVoucherNo.Tag.ToInt32();
                CRMPartyDTL pdtl =  dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == iDealHdrid).SingleOrDefault();
                if (pdtl != null)
                {
                    iPartyAccID = dbCRM.Parties.Where(x => x.id == pdtl.FK_PartyID).SingleOrDefault().FK_Account;
                }
                atACC.ANI.Transactions.SalesEstimationView frm = new ANI.Transactions.SalesEstimationView(iSalesEstmationID, iAgentID, iPartyAccID);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.FromOtherForm = true;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.SelectedVoucherID != 0)
                    {
                        txtSalesEstimation.Text = frm.SelectedVoucherNo;
                        txtSalesEstimation.Tag = frm.SelectedVoucherID;
                        lblGrandTotalValue.Value = frm.SelectedVoucherGrandTotal;
                    }
                }
            }
        }
        private void txtDealVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_Leave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        private void txtDealVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        #endregion

        #region Framework Events
        private void frmSalesEstimation_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmSalesEstimation_atAfterInitialise()
        {
            try
            {
                PopulateAgent();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmSalesEstimation_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateAgent();
                LoadSettings();
                GetSeqNo();
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmSalesEstimation_atValidate(object source)
        {
            try
            {
                if (txtDealVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    txtDealVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtDealName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealName, MessageKeys.MsgNameMustBeEntered);
                    txtDealName.Focus();
                    return false;
                }
                if (txtSalesEstimation.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSalesEstimation, MessageKeys.MsgEstimation + " " + MessageKeys.MsgMustbeSelected);
                    txtSalesEstimation.Focus();
                    return false;
                }
                if (NewRecord)
                {
                    int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckDealIsClosed(iDealHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgDealAlreadyClosedCannotCreateNewVoucher);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmSalesEstimation_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entCRMSalesEstimation = new SalesEstimation();
                    entCRMSalesEstimation.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_SalesEstimation
                entCRMSalesEstimation.ModifiedDate = DateTime.Now;
                entCRMSalesEstimation.ContextID = (int)EnContextID.CRM_frmSalesEstimation;
                entCRMSalesEstimation.LocationID = GlobalFunctions.LoginLocationID;
                entCRMSalesEstimation.LoginUserID = GlobalFunctions.LoginUserID;
                entCRMSalesEstimation.VoucherNo = txtVoucherNo.Text;
                entCRMSalesEstimation.VoucherDate = dtVoucherDate.Value;
                entCRMSalesEstimation.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entCRMSalesEstimation.FK_SalesEstimationHDRID = txtSalesEstimation.Tag.ToInt32();
                entCRMSalesEstimation.Comments = txtCommments.Text;
                entCRMSalesEstimation.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entCRMSalesEstimation.Cancelled = false;
                #endregion
                if (NewRecord)
                {
                    dbCRM.SalesEstimations.AddObject(entCRMSalesEstimation);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entCRMSalesEstimation, EntityState.Modified);
                }
                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_CRMSalesEstimationVoucherNo"))
                    {
                        return frmSalesEstimation_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmSalesEstimation_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginDealActivity)
                {
                    PrintClick();
                }
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void frmSalesEstimation_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entCRMSalesEstimations = dbCRM.SalesEstimations.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entCRMSalesEstimations.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    DealName = x.TB_CRM_DealHDR.DealName
                }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            dbCRM = atContext3.CreateContext();
            entCRMSalesEstimation = dbCRM.SalesEstimations.Where(x => x.id == ID).SingleOrDefault();
            if (entCRMSalesEstimation != null)
            {
                txtVoucherNo.Text = entCRMSalesEstimation.VoucherNo;
                dtVoucherDate.Value = entCRMSalesEstimation.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entCRMSalesEstimation.FK_DealHDRID).SingleOrDefault();
               
                int iSalutation = entDealHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                if(entDealHDR.FK_Agent != null)
                    cmbAgent.SelectedValue = entDealHDR.FK_Agent;
                txtQuotedAmount.Value = entDealHDR.QuotedAmount.ToDecimal();
                txtDiscount.Value = entDealHDR.Discount.ToDecimal();
                CRMSalesEstimationHDR salesestimation = dbCRM.CRMSalesEstimationHDRs.Where(x => x.id == entCRMSalesEstimation.FK_SalesEstimationHDRID).SingleOrDefault();
                txtSalesEstimation.Text = salesestimation.VoucherNo;
                txtSalesEstimation.Tag = salesestimation.id;
                lblGrandTotalValue.Value = salesestimation.GrandTotal.ToDecimal();
                txtCommments.Text = entCRMSalesEstimation.Comments;
                LoadDealInfo(entDealHDR.id);
                LoadDealProduct(entDealHDR.id);
                FindEstimationCount(entDealHDR.id);
            }
        }
        private bool frmSalesEstimation_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mDealEstimation = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mDealEstimation).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool frmSalesEstimation_atPrint(object source)
        {
            try
            {
                if (entCRMSalesEstimation.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                CRMPrintInvoiceHelper printInvoice = new CRMPrintInvoiceHelper();
                printInvoice.PrintOut("CRM Sales Estimation", entCRMSalesEstimation.id, 0, CRMGlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool frmSalesEstimation_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entCRMSalesEstimation.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void frmSalesEstimation_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                lblAgent.Enabled = cmbAgent.Enabled = false;
                txtQuotedAmount.Enabled = txtDiscount.Enabled = txtSalesEstimation.Enabled = false;
                lblQuotedAmount.Enabled = lblDiscount.Enabled = lblEstimationVoucher.Enabled = false;
                txtDealVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmSalesEstimation_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entCRMSalesEstimation.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entCRMSalesEstimation.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entCRMSalesEstimation, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entCRMSalesEstimation);
                }
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmSalesEstimation_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}
