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
    public partial class frmSupportStageUpdate : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SupportStageTransfer entSupportStageTransfer;
        List<SupportStageTransfer> entSupportStageTransfers;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Constructor
        public frmSupportStageUpdate()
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
                                 join stgo in dbCRM.SupportStageDisplayOrders on stg.id equals stgo.FK_SupportStage
                                 where stg.id == stgo.FK_SupportStage
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.SupportStage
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
                                 join stgo in dbCRM.SupportStageDisplayOrders on stg.id equals stgo.FK_SupportStage
                                 where stg.id == stgo.FK_SupportStage
                                 && stg.FK_MasterTypeID == (int)ENCRMMasterType.SupportStage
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
                 txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMSupportStageUpdate, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entSupportStageTransfer = new SupportStageTransfer();
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            cmbFromStage.SelectedIndex = -1;
            cmbFromStage.Enabled = false;
            txtSupportVoucherNo.Tag = null;
        }
        private void FetchLastFromStage(int SupportHDRId)
        {
            List<SupportStageTransfer> entSupportStageTransfers = dbCRM.SupportStageTransfers.Where(x => x.FK_SupportHDRID == SupportHDRId).ToList();
            if (entSupportStageTransfers.Count > 0)
            {
                SupportStageTransfer entSupportStageTransfer = entSupportStageTransfers.OrderByDescending(x => x.id).FirstOrDefault();
                if (entSupportStageTransfer != null)
                {
                    cmbFromStage.SelectedValue = entSupportStageTransfer.FK_ToStage.ToInt32();
                }
            }
            else
            {
                SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == SupportHDRId).SingleOrDefault();
                cmbFromStage.SelectedValue = entSupportHDR.FK_SupportStage;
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
                List<UpDownData> _Vouchers = dbCRM.SupportStageTransfers.OrderByDescending(x => x.id)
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
            int _id = dbCRM.SupportStageTransfers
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
        private void txtSupportVoucherNo_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchSupportView frm = new SearchSupportView(txtSupportVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVSupportStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportVoucherNo.Tag = frm.SelectedSupportID;
                    txtSupportVoucherNo.Text = frm.SelectedVoucherNo;
                    txtParty.Text = frm.SelectedParty;
                    txtTokenNumber.Value = frm.SelectedTokenNumber;
                    txtSupportVoucherNo.SelectAll();
                    SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == frm.SelectedSupportID).SingleOrDefault();
                    FetchLastFromStage(frm.SelectedSupportID);
                    e.Handled = true;

                }
                else
                {
                    txtSupportVoucherNo.Text = txtParty.Text = txtTokenNumber.Text = "";
                    txtSupportVoucherNo.SelectionStart = txtSupportVoucherNo.Text.Length;
                    txtSupportVoucherNo.Tag = null;
                    cmbFromStage.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateNewFromStage_Click(object sender, EventArgs e)
        {
            try
            {
                SupportStageView frm = new SupportStageView(true);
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
                SupportStageView frm = new SupportStageView(true);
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
        private void frmSupportStageUpdate_atInitialise()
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
        private void frmSupportStageUpdate_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtSupportVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmSupportStageUpdate_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtSupportVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmSupportStageUpdate_atValidate(object source)
        {
            try
            {
                if (txtSupportVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSupportVoucherNo, MessageKeys.MsgSupportVoucherMustBeSpecified);
                    txtSupportVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtParty.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtParty, MessageKeys.MsgNameMustBeEntered);
                    txtParty.Focus();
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
                    int iSupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckSupportIsClosed(iSupportHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgSupportAlreadyClosedCannotCreateNewVoucher);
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
        private bool frmSupportStageUpdate_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entSupportStageTransfer = new SupportStageTransfer();
                    entSupportStageTransfer.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_SupportStageTransfer
                entSupportStageTransfer.ModifiedDate = DateTime.Now;
                entSupportStageTransfer.ContextID = (int)EnContextID.CRM_frmSupportStageUpdate;
                entSupportStageTransfer.LocationID = GlobalFunctions.LoginLocationID;
                entSupportStageTransfer.LoginUserID = GlobalFunctions.LoginUserID;
                entSupportStageTransfer.VoucherNo = txtVoucherNo.Text;
                entSupportStageTransfer.VoucherDate = dtVoucherDate.Value;
                entSupportStageTransfer.FK_SupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                entSupportStageTransfer.FK_FromStage = cmbFromStage.SelectedValue.ToInt32();
                entSupportStageTransfer.FK_ToStage = cmbToStage.SelectedValue.ToInt32();
                entSupportStageTransfer.FK_UpdatedBy = cmbUpdatedBy.SelectedValue.ToInt32();
                entSupportStageTransfer.StageUpdateDate = dtVoucherDate.Value;
                entSupportStageTransfer.Note1 = txtNote1.Text;
                entSupportStageTransfer.Note2 = txtNote2.Text;
                entSupportStageTransfer.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entSupportStageTransfer.Cancelled = false;
                #endregion

                #region UpdateStage to Main
                SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == entSupportStageTransfer.FK_SupportHDRID).SingleOrDefault();
                entSupportHDR.FK_SupportStage = cmbToStage.SelectedValue.ToInt32();
                dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
                #endregion

                if (NewRecord)
                {
                    dbCRM.SupportStageTransfers.AddObject(entSupportStageTransfer);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportStageTransfer, EntityState.Modified);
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
                    if (updEx.InnerException.Message.Contains("UC_SupportStageTransferVoucherNo"))
                    {
                        return frmSupportStageUpdate_atSaveClick(source, e);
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
        private bool frmSupportStageUpdate_atAfterSave(object source)
        {
            try
            {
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
        private void frmSupportStageUpdate_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entSupportStageTransfers = dbCRM.SupportStageTransfers.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entSupportStageTransfers.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    SupportVoucher = x.TB_CRM_SupportHDR.VoucherNo,
                    Party = x.TB_CRM_SupportHDR.TB_ADM_Party.Name,
                    TokenNumber = x.TB_CRM_SupportHDR.TokenNumber.ToString(),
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
            entSupportStageTransfer = dbCRM.SupportStageTransfers.Where(x => x.id == ID).SingleOrDefault();
            if (entSupportStageTransfer != null)
            {
                txtVoucherNo.Text = entSupportStageTransfer.VoucherNo;
                dtVoucherDate.Value = entSupportStageTransfer.VoucherDate;
                txtSupportVoucherNo.Text = entSupportStageTransfer.TB_CRM_SupportHDR.VoucherNo;
                txtSupportVoucherNo.Tag = entSupportStageTransfer.TB_CRM_SupportHDR.id;
                txtParty.Text = entSupportStageTransfer.TB_CRM_SupportHDR.TB_ADM_Party.Name;
                txtTokenNumber.Value = entSupportStageTransfer.TB_CRM_SupportHDR.TokenNumber.ToInt32();
                cmbFromStage.SelectedValue = entSupportStageTransfer.FK_FromStage;
                cmbToStage.SelectedValue = entSupportStageTransfer.FK_ToStage;
                cmbUpdatedBy.SelectedValue = entSupportStageTransfer.FK_UpdatedBy;
                txtNote1.Text = entSupportStageTransfer.Note1;
                txtNote2.Text = entSupportStageTransfer.Note2;
            }
        }
        private bool frmSupportStageUpdate_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mSupportStageTransfer = new { id = 0, VoucherNo = "", SupportVoucher = "", Party = "", TokenNumber = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mSupportStageTransfer).id);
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
        private bool frmSupportStageUpdate_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportStageTransfer.FK_SupportHDRID))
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
        private void frmSupportStageUpdate_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtSupportVoucherNo.Focus();
                cmbFromStage.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmSupportStageUpdate_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckSupportIsClosed(entSupportStageTransfer.FK_SupportHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entSupportStageTransfer.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportStageTransfer, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entSupportStageTransfer);
                }
                #region Update Stage to Main
                int LastStage = 0;
                List<SupportStageTransfer> entSupportStageTransfers = dbCRM.SupportStageTransfers.Where(x => x.FK_SupportHDRID == entSupportStageTransfer.FK_SupportHDRID && x.id != entSupportStageTransfer.id).ToList();
                if (entSupportStageTransfers.Count > 0)
                {
                    SupportStageTransfer entLastHistory = entSupportStageTransfers.LastOrDefault();
                    LastStage = entLastHistory.FK_ToStage;
                }
                else
                {
                    LastStage = dbCRM.SupportStageDisplayOrders.Where(x => x.DisplayOrder == 1).SingleOrDefault().FK_SupportStage;
                }
                SupportHDR entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == txtSupportVoucherNo.Tag.ToInt32()).SingleOrDefault();
                entSupportHDR.FK_SupportStage = LastStage;
                dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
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
        private void frmSupportStageUpdate_atAfterDelete(object source)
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
