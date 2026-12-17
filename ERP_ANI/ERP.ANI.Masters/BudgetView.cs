using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
namespace atACC.ANI.Masters
{
    public partial class BudgetView : SearchFormBase2
    {
        #region Constructor
        public BudgetView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        List<AccountGroup> entGroups;
        List<BudgetClass> entBudgetClasses;
        List<BudgetHDR> entBudgetHdrs;
        BudgetHDR entBudgetHdr;
        ToolTip tooltip;
        string m_NumberFormat;
        #endregion

        #region Private Methods
        private void fnPopulateGroupsAndLedgers()
        {
            entBudgetClasses = new List<BudgetClass>();
            fnBindGrid();
            if (cmbAccountGroup.SelectedValue == null) { return; }
            if (cmbAccountGroup.SelectedIndex == -1) { return; }

            List<AccountGroup> entGroups;
            List<AccountLedger> entLedgers;
            int iGroupID=cmbAccountGroup.SelectedValue.ToInt32();
            entGroups=db.AccountGroups.Where(x => x.Under == iGroupID).ToList();
            entLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == iGroupID).ToList();
            entBudgetClasses = new List<BudgetClass>();
            List<BudgetDTL> entCurrentBudgetDTLs= db.BudgetDTLs.Where(x => x.FK_BudgetHDRID == entBudgetHdr.id
                        && x.FK_AccountGroupID == iGroupID).ToList();
            int i = 1;
            foreach (AccountGroup accountgroup in entGroups)
            {
                BudgetClass budgetclass = new BudgetClass();
                budgetclass.Slno = i;
                budgetclass.AccountGroupSource = iGroupID;
                budgetclass.AccountID = null;
                budgetclass.AccountGroupID = accountgroup.id;
                budgetclass.AccountorGroupName = accountgroup.GroupName;
                budgetclass.TypeofAccount = "Group";
                if (entCurrentBudgetDTLs.Where(x => x.FK_AccountGroupIDDTL == accountgroup.id).Any())
                {
                    BudgetDTL _budgetdtl = entCurrentBudgetDTLs.Where(x => x.FK_AccountGroupIDDTL == accountgroup.id).FirstOrDefault();
                    budgetclass.DcmAmount = _budgetdtl.AllocatedAmount.ToDecimal();
                    txtAmountAssigned.Value = _budgetdtl.AssignedAmount.ToDecimal();
                }
                entBudgetClasses.Add(budgetclass);
                i++;
            }
            foreach (AccountLedger ledger in entLedgers)
            {
                BudgetClass budgetclass = new BudgetClass();
                budgetclass.Slno = i;
                budgetclass.AccountGroupSource = iGroupID;
                budgetclass.AccountID = ledger.id;
                budgetclass.AccountGroupID = null;
                budgetclass.AccountorGroupName = ledger.LedgerName;
                budgetclass.TypeofAccount = "Ledger";
                if (entCurrentBudgetDTLs.Where(x => x.FK_AccountID == ledger.id).Any())
                {
                    BudgetDTL _budgetdtl = entCurrentBudgetDTLs.Where(x => x.FK_AccountID == ledger.id).FirstOrDefault();
                    budgetclass.DcmAmount = _budgetdtl.AllocatedAmount.ToDecimal();
                    txtAmountAssigned.Value = _budgetdtl.AssignedAmount.ToDecimal();
                }
                entBudgetClasses.Add(budgetclass);
                i++;
            }
            fnBindGrid();
            txtTotal.Value = entBudgetClasses.Sum(x => x.DcmAmount);

        }
        private void fnBindGrid()
        {
            dgBudget.AutoGenerateColumns = false;
            dgBudget.DataSource = null;
            bindBudget.DataSource = null;
            bindBudget.DataSource = entBudgetClasses;
            dgBudget.DataSource = bindBudget;
        }
        private void fnClearAll()
        {
            db = atContext.CreateContext();
            dtFromDate.Value = DateTime.Now;
            dtTodate.Value = DateTime.Now;
            entBudgetHdr = new BudgetHDR();
            entBudgetHdrs = db.BudgetHDRs.ToList();
            entBudgetClasses = new List<BudgetClass>();
            fnBindGrid();
        }
        private void fnFullAllocation()
        {
            decimal dcmAmount = txtAmountAssigned.Value;
            List<BudgetClass> _budgets = entBudgetClasses.ToList();
            if (_budgets.Count == 0) { return; }
            decimal allocAmount = dcmAmount / _budgets.Count;
            foreach (BudgetClass budgetClass in entBudgetClasses)
            {
                budgetClass.DcmAmount = allocAmount;
            }
            dgBudget.Refresh();
            txtTotal.Value = entBudgetClasses.Sum(x => x.DcmAmount);
        }
        private bool fnAllocatePartial()
        {
            decimal dcmAmount = txtAmountAssigned.Value;
            List<BudgetClass> entFixedBudgetClasses= entBudgetClasses.Where(x => x.FixedStatus.toBool() == true).ToList();
            List<BudgetClass> entNonFixedBudgetClasses= entBudgetClasses.Where(x => x.FixedStatus.toBool() == false).ToList();
            decimal dcmFixedAmount = entFixedBudgetClasses.Sum(x => x.DcmAmount);
            decimal dcmNonFixedAmount = entNonFixedBudgetClasses.Sum(x => x.DcmAmount);
            decimal dcmBalAllocation = dcmAmount - dcmFixedAmount;
            if (entNonFixedBudgetClasses.Count == 0) { return true; }
            decimal allocAmount = dcmBalAllocation / entNonFixedBudgetClasses.Count;
            foreach (BudgetClass budgetClass in entBudgetClasses.Where(x=>x.FixedStatus.toBool()==false))
            {
                budgetClass.DcmAmount = allocAmount;
            }
            dgBudget.Refresh();
            txtTotal.Value = entBudgetClasses.Sum(x => x.DcmAmount);
            if (txtTotal.Value > txtAmountAssigned.Value)
            {
                foreach (BudgetClass budgetClass in entBudgetClasses.Where(x => x.FixedStatus.toBool() == false))
                {
                    budgetClass.DcmAmount = 0;
                }
                dgBudget.Refresh();
                txtTotal.Value = entBudgetClasses.Sum(x => x.DcmAmount);
                return false;
            }
            else
            {
                return true;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtBudgetName,MessageKeys.MsgEnter+" "+MessageKeys.MsgBudgetName);
                tooltip.SetToolTip(dtFromDate, MessageKeys.MsgChooseStartingDate);
                tooltip.SetToolTip(dtTodate, MessageKeys.MsgChooseEndingDate);
                tooltip.SetToolTip(cmbAccountGroup, MessageKeys.MsgChoose+" "+MessageKeys.MsgAccountGroup);
                tooltip.SetToolTip(txtAmountAssigned, MessageKeys.MsgEnter+" "+MessageKeys.MsgAmount);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtAmountAssigned.Format = m_NumberFormat;
                txtTotal.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameWork Events
        private void BudgetView_atInitialise()
        {
            try
            {
                fnClearAll();
                entGroups = db.AccountGroups.ToList();
                cmbAccountGroup.DisplayMember = "GroupName";
                cmbAccountGroup.ValueMember = "id";
                cmbAccountGroup.DataSource = entGroups;
                PrintButton.Visible = false;
                ShowToolTip();
                LoadSettings();
                ShareButton.Visible = false;
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void BudgetView_atNewClick(object source)
        {
            try
            {
                fnClearAll();
                txtBudgetName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool BudgetView_atValidate(object source)
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                if (txtBudgetName.Text.Trim() == "")
                {
                    errProvider.SetError(txtBudgetName, MessageKeys.MsgBudgetNameMustBeEntered);
                    return false;
                }
                if (cmbAccountGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbAccountGroup, MessageKeys.MsgAccountGroupMustBeSelected);
                    return false;
                }
                if (entBudgetClasses.Count <= 0)
                {
                    errProvider.SetError(dgBudget, MessageKeys.MsgAtleastOneRowMustBeEnteredInAllocationGrid);
                    return false;
                }
                foreach (DataGridViewRow dgRow in dgBudget.Rows)
                {
                    dgRow.ErrorText = "";
                    if (dgRow.DataBoundItem == null) { continue; }
                    BudgetClass budgetclass = (BudgetClass)dgRow.DataBoundItem;
                    if (budgetclass != null)
                    {
                        if (budgetclass.DcmAmount == 0)
                        {
                            dgRow.ErrorText = MessageKeys.MsgAllocationAmountCannotBeZero;
                            return false;
                        }
                    }
                }
                if (dtTodate.Value.Date < dtFromDate.Value.Date)
                {
                    errProvider.SetError(dtFromDate, MessageKeys.MsgToDateShouldBeGreaterThanFromDate);
                    return false;
                }

                int StartDateCount = db.BudgetHDRs.Where(x => EntityFunctions.TruncateTime(x.StartDate) >= EntityFunctions.TruncateTime(dtFromDate.Value) &&
                     EntityFunctions.TruncateTime(x.StartDate) <= EntityFunctions.TruncateTime(dtTodate.Value) && x.id != entBudgetHdr.id).ToList().Count;
                int endDateCount = db.BudgetHDRs.Where(x => EntityFunctions.TruncateTime(x.EndDate) >= EntityFunctions.TruncateTime(dtFromDate.Value) &&
                    EntityFunctions.TruncateTime(x.EndDate) <= EntityFunctions.TruncateTime(dtTodate.Value) && x.id != entBudgetHdr.id).ToList().Count;
                if ((StartDateCount + endDateCount) > 0)
                {
                    errProvider.SetError(dtFromDate, MessageKeys.MsgInvalidBudgetPeriod);
                    return false;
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
        private bool BudgetView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                int iBudgetGroupId = cmbAccountGroup.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    entBudgetHdr = new BudgetHDR();
                }
                entBudgetHdr.BudgetName = txtBudgetName.Text;
                entBudgetHdr.StartDate = dtFromDate.Value;
                entBudgetHdr.EndDate = dtTodate.Value;
                entBudgetHdr.LocationID = GlobalFunctions.LoginLocationID;
                entBudgetHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entBudgetHdr.ContextID = (int)EnContextID.ANI_BudgetView;
                if (NewRecord)
                {
                    db.BudgetHDRs.AddObject(entBudgetHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entBudgetHdr, EntityState.Modified);
                }
                // delete existing Budget Dtls
                List<BudgetDTL> entBudgetDtls = db.BudgetDTLs.Where(x => x.FK_BudgetHDRID == entBudgetHdr.id
                    && x.FK_AccountGroupID == iBudgetGroupId).ToList();
                foreach (BudgetDTL budgetDtl in entBudgetDtls)
                {
                    db.DeleteObject(budgetDtl);
                }
                // Insert new Budget  Dtl
                foreach (BudgetClass budgetClass in entBudgetClasses)
                {
                    BudgetDTL budgetDtl = new BudgetDTL();
                    budgetDtl.FK_AccountGroupID = iBudgetGroupId;
                    budgetDtl.FK_AccountGroupIDDTL = budgetClass.AccountGroupID;
                    budgetDtl.FK_AccountID = budgetClass.AccountID;
                    budgetDtl.Fixed = budgetClass.FixedStatus;
                    budgetDtl.AssignedAmount = txtAmountAssigned.Value;
                    budgetDtl.AllocatedAmount = budgetClass.DcmAmount;
                    budgetDtl.FK_BudgetHDRID = entBudgetHdr.id;
                    db.BudgetDTLs.AddObject(budgetDtl);
                }
                db.SaveChanges();
                NewClick();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_BudgetName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgBudget + " (" + txtBudgetName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtBudgetName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private void BudgetView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = entBudgetHdrs;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool BudgetView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                BudgetHDR hdr = (BudgetHDR)e.GetSelectedEntity();
                if (hdr != null)
                {
                    entBudgetHdr = db.BudgetHDRs.Where(x => x.id == hdr.id).SingleOrDefault();
                    txtBudgetName.Text = entBudgetHdr.BudgetName;
                    dtFromDate.Value = entBudgetHdr.StartDate.ToDateTime();
                    dtTodate.Value = entBudgetHdr.EndDate.ToDateTime();
                    cmbAccountGroup.SelectedIndex = -1;
                    entBudgetClasses = new List<BudgetClass>();
                    fnBindGrid();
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
        private void BudgetView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtBudgetName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private void dgBudget_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
          
        }
        private bool BudgetView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                List<BudgetDTL> entBudgetDtls = db.BudgetDTLs.Where(x => x.FK_BudgetHDRID == entBudgetHdr.id).ToList();
                foreach (BudgetDTL budgetdtl in entBudgetDtls)
                {
                    db.DeleteObject(budgetdtl);
                }
                db.DeleteObject(entBudgetHdr);
                db.SaveChanges();
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        #endregion

        #region Control Events
        private void cmdAllocate_Click(object sender, EventArgs e)
        {
            fnFullAllocation();
        }
        private void cmbAccountGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            fnPopulateGroupsAndLedgers();
        }
        private void dgBudget_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            fnAllocatePartial();
        }
        #endregion
    }
}
