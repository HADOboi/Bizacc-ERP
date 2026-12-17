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

using System.Windows.Forms;

namespace atACC.CRM.Transactions
{
    public partial class frmStageUpdate : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        StageHistory entStageHistory;
        List<StageHistory> entStageHistorys;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmStageUpdate()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Methods
        private void PopulateFromStage()
        {
            try
            {
                var entStages = (from stg in dbCRM.CRMMasterValues
                                 join stgo in dbCRM.StageDisplayOrders on stg.id equals stgo.FK_Stage
                                 where stg.id == stgo.FK_Stage
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.DealStage
                                 select new { stg.id, stg.Name, stg.EnglishCaption, stg.ArabicCaption, stgo.DisplayOrder }).ToList();

                cmbFromStage.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbFromStage.ValueMember = "id";
                cmbFromStage.DataSource = entStages.OrderBy(x => x.DisplayOrder).ToList();
                cmbFromStage.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateToStage()
        {
            try
            {
                var entStages = (from stg in dbCRM.CRMMasterValues
                                 join stgo in dbCRM.StageDisplayOrders on stg.id equals stgo.FK_Stage
                                 where stg.id == stgo.FK_Stage
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.DealStage
                                 select new { stg.id, stg.Name, stg.EnglishCaption, stg.ArabicCaption, stgo.DisplayOrder }).ToList();

                cmbToStage.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbToStage.ValueMember = "id";
                cmbToStage.DataSource = entStages.OrderBy(x => x.DisplayOrder).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateUpdatedBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbUpdatedBy, entEmployees, "Name", "id"); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                PopulateFromStage();
                PopulateToStage();
                PopulateUpdatedBy();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void LoadSettings()
        {
            try
            {
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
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
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMStageUpdate, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entStageHistory = new StageHistory();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            atDealInfo.Visible = false; atDealInfo.DealRating = 0;
            cmbFromStage.SelectedIndex = -1;
            cmbFromStage.Enabled = false;
            txtDealVoucherNo.Tag = null;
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
        private void FetchLastFromStage(int DealHDRId)
        {
            List<StageHistory> entStageHistorys = dbCRM.StageHistories.Where(x => x.FK_DealHDRID == DealHDRId).ToList();
            if (entStageHistorys.Count > 0)
            {
                StageHistory entStageHistory = entStageHistorys.OrderByDescending(x => x.id).FirstOrDefault();
                if (entStageHistory != null)
                {
                    cmbFromStage.SelectedValue = entStageHistory.FK_ToStage.ToInt32();
                }
            }
            else
            {
                DealHDR entDealHdr = dbCRM.DealHDRs.Where(x => x.id == DealHDRId).SingleOrDefault();
                cmbFromStage.SelectedValue = entDealHdr.FK_Stage;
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
                List<UpDownData> _Vouchers = dbCRM.StageHistories.OrderByDescending(x => x.id)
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
            int _id = dbCRM.StageHistories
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
        private void txtDealVoucherNo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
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
                    int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    txtDealVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtDealVoucherNo.Text != string.Empty)
                    {
                        LoadDealInfo(frm.SelectedDealID);
                        FetchLastFromStage(frm.SelectedDealID);
                        atDealInfo.Visible = true;
                    }
                    else
                    {
                        atDealInfo.Visible = false;
                    }
                }
                else
                {
                    txtDealName.Text = txtDealName.Text = txtCustomer.Text = "";
                    txtDealName.SelectionStart = txtDealName.Text.Length;
                    txtDealName.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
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
        private void btnCreateNewFromStage_Click(object sender, EventArgs e)
        {
            try
            {
                StageView frm = new StageView(true);
                frm.Text = MessageKeys.MsgStage;
                frm.ShowDialog();
                PopulateFromStage();
                cmbFromStage.SelectedValue = frm.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateNewToStage_Click(object sender, EventArgs e)
        {
            try
            {
                StageView frm = new StageView(true);
                frm.Text = MessageKeys.MsgStage;
                frm.ShowDialog();
                PopulateToStage();
                cmbToStage.SelectedValue = frm.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateNewUpdatedBy_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateUpdatedBy();
                        cmbUpdatedBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtNote2_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmUpdateStage_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = false;
                SettingsButton.Visible = PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmUpdateStage_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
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
        private void frmUpdateStage_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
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
        private bool frmUpdateStage_atValidate(object source)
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
                if (cmbFromStage.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbFromStage, MessageKeys.MsgStageMustBeChosen);
                    cmbFromStage.Focus();
                    return false;
                }
                if (cmbToStage.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbToStage, MessageKeys.MsgStageMustBeChosen);
                    cmbToStage.Focus();
                    return false;
                }
                if (cmbUpdatedBy.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbUpdatedBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbUpdatedBy.Focus();
                    return false;
                }
                if (cmbFromStage.Text == cmbToStage.Text)
                {
                    errProvider.SetError(cmbToStage, MessageKeys.MsgStageShouldBeDifferent);
                    cmbToStage.Focus();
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
        private bool frmUpdateStage_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entStageHistory = new StageHistory();
                    entStageHistory.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_DealDemo
                entStageHistory.ModifiedDate = DateTime.Now;
                entStageHistory.ContextID = (int)EnContextID.CRM_frmStageUpdate;
                entStageHistory.LocationID = GlobalFunctions.LoginLocationID;
                entStageHistory.LoginUserID = GlobalFunctions.LoginUserID;
                entStageHistory.VoucherNo = txtVoucherNo.Text;
                entStageHistory.VoucherDate = dtVoucherDate.Value;
                entStageHistory.FK_DealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entStageHistory.FK_FromStage = cmbFromStage.SelectedValue.ToInt32();
                entStageHistory.FK_ToStage = cmbToStage.SelectedValue.ToInt32();
                entStageHistory.FK_UpdatedBy = cmbUpdatedBy.SelectedValue.ToInt32();
                entStageHistory.StageUpdateDate = dtVoucherDate.Value;
                entStageHistory.Note1 = txtNote1.Text;
                entStageHistory.Note2 = txtNote2.Text;
                entStageHistory.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entStageHistory.Cancelled = false;
                #endregion

                #region UpdateStage to Main
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entStageHistory.FK_DealHDRID).SingleOrDefault();
                entDealHDR.FK_Stage = cmbToStage.SelectedValue.ToInt32();
                dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                #endregion

                if (NewRecord)
                {
                    dbCRM.StageHistories.AddObject(entStageHistory);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entStageHistory, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_StageHistoryVoucherNo"))
                    {
                        return frmUpdateStage_atSaveClick(source, e);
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
        private bool frmUpdateStage_atAfterSave(object source)
        {
            try
            {
                //if (CRMGlobalProperties.PrintwhilesavinginDealActivity)
                //{
                //    PrintClick();
                //}
                //if (CRMGlobalProperties.SendEmailwhilesavinginDealActivity)
                //{
                //    SendEmail();
                //}
                //if (CRMGlobalProperties.SendSMSwhilesavinginDealActivity)
                //{
                //    SendSMS();
                //}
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
        private void frmUpdateStage_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entStageHistorys = dbCRM.StageHistories.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entStageHistorys.Select(x => new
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
            entStageHistory = dbCRM.StageHistories.Where(x => x.id == ID).SingleOrDefault();
            if (entStageHistory != null)
            {
                txtVoucherNo.Text = entStageHistory.VoucherNo;
                dtVoucherDate.Value = entStageHistory.VoucherDate;
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == entStageHistory.FK_DealHDRID).SingleOrDefault();
                int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtDealVoucherNo.Text = entDealHDR.VoucherNo;
                txtDealVoucherNo.Tag = entDealHDR.id;
                txtDealName.Text = entDealHDR.DealName;
                txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                cmbFromStage.SelectedValue = entStageHistory.FK_FromStage;
                cmbToStage.SelectedValue = entStageHistory.FK_ToStage;
                cmbUpdatedBy.SelectedValue = entStageHistory.FK_UpdatedBy;
                txtNote1.Text = entStageHistory.Note1;
                txtNote2.Text = entStageHistory.Note2;
                LoadDealInfo(entDealHDR.id);
            }
        }
        private bool frmUpdateStage_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mDealDemo = new { id = 0, VoucherNo = "", DealName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mDealDemo).id);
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
        private bool frmStageUpdate_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entStageHistory.FK_DealHDRID))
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
        private void frmUpdateStage_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtDealVoucherNo.Focus();
                cmbFromStage.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmUpdateStage_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckDealIsClosed(entStageHistory.FK_DealHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entStageHistory.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entStageHistory, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entStageHistory);
                }
                #region Update Stage to Main
                int LastStage = 0;
                List<StageHistory> entStageHistorys = dbCRM.StageHistories.Where(x => x.FK_DealHDRID == entStageHistory.FK_DealHDRID && x.id != entStageHistory.id).ToList();
                if (entStageHistorys.Count > 0)
                {
                    StageHistory entLastHistory = entStageHistorys.LastOrDefault();
                    LastStage = entLastHistory.FK_ToStage;
                }
                else
                {
                    LastStage = dbCRM.StageDisplayOrders.Where(x => x.DisplayOrder == 1).SingleOrDefault().FK_Stage;
                }
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == txtDealVoucherNo.Tag.ToInt32()).SingleOrDefault();
                entDealHDR.FK_Stage = LastStage;
                dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                #endregion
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
        private void frmUpdateStage_atAfterDelete(object source)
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
