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
namespace atACC.ADM.Tools
{
    public partial class EditLockView : FormBase
    {
        #region Constructor
        public EditLockView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        List<LoginUser> entLoginUsers;
        List<MasterValue> entMVTransactions;
        atACCContextEntities db;
        List<EditLock> entEditLocks;
        List<EditLockClass> entEditLockClasses;
        #endregion

        #region Private Methods
        private void fnPopulateInitialTransactions()
        {
            try
            {
                if (cmbLoginUser.SelectedValue == null || cmbLoginUser.SelectedIndex == -1)
                {
                    return;
                }
                entEditLocks = new List<EditLock>();
                entEditLockClasses = new List<EditLockClass>();
                entMVTransactions = new List<MasterValue>();
                List<int> iIncludeList = new List<int>();
                iIncludeList.Add((int)ENMVMTTransactionType.Excess);
                iIncludeList.Add((int)ENMVMTTransactionType.Shortage);
                iIncludeList.Add((int)ENMVMTTransactionType.Damage);
                iIncludeList.Add((int)ENMVMTTransactionType.OpeningStock);
                iIncludeList.Add((int)ENMVMTTransactionType.OpeningBalance);
                iIncludeList.Add((int)ENMVMTTransactionType.PurchaseEstimation);
                iIncludeList.Add((int)ENMVMTTransactionType.PurchaseOrder);
                iIncludeList.Add((int)ENMVMTTransactionType.MaterialReceipt);
                iIncludeList.Add((int)ENMVMTTransactionType.Purchase);
                iIncludeList.Add((int)ENMVMTTransactionType.PurchaseReturn);
                iIncludeList.Add((int)ENMVMTTransactionType.SalesEstimation);
                iIncludeList.Add((int)ENMVMTTransactionType.SalesOrder);
                iIncludeList.Add((int)ENMVMTTransactionType.DeliveryNote);
                iIncludeList.Add((int)ENMVMTTransactionType.Sales);
                iIncludeList.Add((int)ENMVMTTransactionType.CounterSales);
                iIncludeList.Add((int)ENMVMTTransactionType.SalesReturn);
                iIncludeList.Add((int)ENMVMTTransactionType.CashReceipt);
                iIncludeList.Add((int)ENMVMTTransactionType.BankReceipt);
                iIncludeList.Add((int)ENMVMTTransactionType.BankPayment);
                iIncludeList.Add((int)ENMVMTTransactionType.CashPayment);
                iIncludeList.Add((int)ENMVMTTransactionType.CreditNote);
                iIncludeList.Add((int)ENMVMTTransactionType.DebitNote);
                iIncludeList.Add((int)ENMVMTTransactionType.JournalEntry);
                iIncludeList.Add((int)ENMVMTTransactionType.ServicePurchaseOrder);
                iIncludeList.Add((int)ENMVMTTransactionType.ServicePurchaseInvoice);
                iIncludeList.Add((int)ENMVMTTransactionType.ServiceSalesOrder);
                iIncludeList.Add((int)ENMVMTTransactionType.ServiceSalesInvoice);
                iIncludeList.Add((int)ENMVMTTransactionType.POS);
                int iUserID = cmbLoginUser.SelectedValue.ToInt32();
                atACCContextEntities db = atContext.CreateContext();
                entMVTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTTransactionType
                     && iIncludeList.Contains(x.id)
                     ).OrderBy(x => x.Name).ToList();
                foreach (MasterValue mv in entMVTransactions)
                {
                    EditLock editlock = new EditLock();
                    editlock.FK_TransactionType = mv.id;
                    editlock.FK_UserID = iUserID;
                    EditLock savedEditLock = db.EditLocks.Where(x => x.FK_UserID == iUserID && x.FK_TransactionType == mv.id).FirstOrDefault();
                    if (savedEditLock != null)
                    {
                        editlock.id = savedEditLock.id;
                        editlock.LockType = savedEditLock.LockType;
                        editlock.LockUpToDate = savedEditLock.LockUpToDate;
                        editlock.BeforeDays = savedEditLock.BeforeDays;
                    }
                    entEditLocks.Add(editlock);
                }
                foreach (EditLock elock in entEditLocks)
                {
                    EditLockClass obj = new EditLockClass();
                    obj.Id = elock.id;
                    obj.m_EditLock = elock;
                    obj.TransactionName = entMVTransactions.Where(x => x.id == elock.FK_TransactionType).FirstOrDefault().Name;
                    entEditLockClasses.Add(obj);
                }
                fnBindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ApplyToCurrentRow()
        {
            try
            {
                if (dgEditLocks.CurrentRow.DataBoundItem == null) { return; }
                EditLockClass editlockClass = (EditLockClass)dgEditLocks.CurrentRow.DataBoundItem;
                if (radLock.Checked)
                {
                    editlockClass.m_EditLock.LockType = (int)ENEditLockLockType.Lock;
                    editlockClass.m_EditLock.LockUpToDate = null;
                    editlockClass.m_EditLock.BeforeDays = null;
                }
                else if (radUptoDate.Checked)
                {
                    editlockClass.m_EditLock.LockType = (int)ENEditLockLockType.UptoDate;
                    editlockClass.m_EditLock.LockUpToDate = dtDate.Value;
                    editlockClass.m_EditLock.BeforeDays = null;
                }
                else if (radEntriesbeforedays.Checked)
                {
                    editlockClass.m_EditLock.LockType = (int)ENEditLockLockType.EntriesBeforeDays;
                    editlockClass.m_EditLock.LockUpToDate = null;
                    editlockClass.m_EditLock.BeforeDays = txtDays.Text.ToInt32();
                }
                else
                {
                    editlockClass.m_EditLock.LockType = (int)ENEditLockLockType.UnLock;
                    editlockClass.m_EditLock.LockUpToDate = null;
                    editlockClass.m_EditLock.BeforeDays = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void getRowValue()
        {
            try
            {
                if (dgEditLocks.CurrentRow.DataBoundItem == null) { return; }
                EditLockClass editlockClass = (EditLockClass)dgEditLocks.CurrentRow.DataBoundItem;
                radUnlock.Checked = true; radLock.Checked = false; radEntriesbeforedays.Checked = false; radUptoDate.Checked = false;
                txtDays.Text = "";
                dtDate.Value = DateTime.Now;
                switch (editlockClass.m_EditLock.LockType)
                {
                    case (int)ENEditLockLockType.UptoDate:
                        radUnlock.Checked = false; radLock.Checked = false; radEntriesbeforedays.Checked = false; radUptoDate.Checked = true;
                        dtDate.Value = editlockClass.m_EditLock.LockUpToDate.ToDateTime();
                        txtDays.Text = "";
                        break;
                    case (int)ENEditLockLockType.EntriesBeforeDays:
                        radUnlock.Checked = false; radLock.Checked = false; radEntriesbeforedays.Checked = true; radUptoDate.Checked = false;
                        txtDays.Text = editlockClass.m_EditLock.BeforeDays.toInt32().ToString();
                        dtDate.Value = DateTime.Now;
                        break;
                    case (int)ENEditLockLockType.Lock:
                        radUnlock.Checked = false; radLock.Checked = true; radEntriesbeforedays.Checked = false; radUptoDate.Checked = false;
                        txtDays.Text = "";
                        dtDate.Value = DateTime.Now;
                        break;
                    case (int)ENEditLockLockType.UnLock:
                        radUnlock.Checked = true; radLock.Checked = false; radEntriesbeforedays.Checked = false; radUptoDate.Checked = false;
                        txtDays.Text = "";
                        dtDate.Value = DateTime.Now;
                        break;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrid()
        {
            try
            {
                dgEditLocks.AutoGenerateColumns = false;
                dgEditLocks.DataSource = null;
                bindEditLocks.DataSource = null;
                bindEditLocks.DataSource = entEditLockClasses.OrderBy(x => x.TransactionName).ToList();
                dgEditLocks.DataSource = bindEditLocks;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLoginUser.SelectedValue == null || cmbLoginUser.SelectedIndex == -1)
                {
                    return;
                }
                if (entEditLockClasses.Count <= 0) { return; }
                int iUserID = cmbLoginUser.SelectedValue.ToInt32();
                
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    if (iUserID == 0)
                    {
                        foreach (LoginUser item in entLoginUsers.Where(x => x.id != 0).ToList())
                        {
                            ApplyEditLock(item.id, db);
                        }
                    }
                    else
                    {
                        ApplyEditLock(iUserID, db);
                    }
                    db.SaveChanges();
                    atMessageBox.Show(MessageKeys.MsgEditLockHasBeenAppliedToAllTransactions);
                    fnPopulateInitialTransactions();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }

        private void ApplyEditLock(int iUserID, atACCContextEntities db)
        {
            foreach (EditLockClass objclass in entEditLockClasses)
            {
                int iTransactionTypeID = objclass.m_EditLock.FK_TransactionType.toInt32();
                if (db.EditLocks.Where(x => x.FK_UserID == iUserID && x.FK_TransactionType == iTransactionTypeID).Any())
                {
                    EditLock elock = db.EditLocks.Where(x => x.FK_UserID == iUserID && x.FK_TransactionType == iTransactionTypeID).SingleOrDefault();
                    if (elock != null)
                    {
                        elock.LocationID = GlobalFunctions.LoginLocationID;
                        elock.LoginUserID = GlobalFunctions.LoginUserID;
                        if (radLock.Checked)
                        {
                            elock.LockType = (int)ENEditLockLockType.Lock;
                            elock.LockUpToDate = null;
                            elock.BeforeDays = null;
                        }
                        else if (radUnlock.Checked)
                        {
                            elock.LockType = (int)ENEditLockLockType.UnLock;
                            elock.LockUpToDate = null;
                            elock.BeforeDays = null;
                        }
                        else if (radUptoDate.Checked)
                        {
                            elock.LockType = (int)ENEditLockLockType.UptoDate;
                            elock.LockUpToDate = dtDate.Value;
                            elock.BeforeDays = null;
                        }
                        else if (radEntriesbeforedays.Checked)
                        {
                            elock.LockType = (int)ENEditLockLockType.EntriesBeforeDays;
                            elock.LockUpToDate = null;
                            elock.BeforeDays = txtDays.Text.ToInt32();
                        }
                        elock.FK_TransactionType = iTransactionTypeID;
                        elock.FK_UserID = iUserID;
                        db.ObjectStateManager.ChangeObjectState(elock, EntityState.Modified);
                    }
                }
                else
                {
                    EditLock elock = new EditLock();
                    elock.LocationID = GlobalFunctions.LoginLocationID;
                    elock.LoginUserID = GlobalFunctions.LoginUserID;
                    if (radLock.Checked)
                    {
                        elock.LockType = (int)ENEditLockLockType.Lock;
                        elock.LockUpToDate = null;
                        elock.BeforeDays = null;
                    }
                    else if (radUnlock.Checked)
                    {
                        elock.LockType = (int)ENEditLockLockType.UnLock;
                        elock.LockUpToDate = null;
                        elock.BeforeDays = null;
                    }
                    else if (radUptoDate.Checked)
                    {
                        elock.LockType = (int)ENEditLockLockType.UptoDate;
                        elock.LockUpToDate = dtDate.Value;
                        elock.BeforeDays = null;
                    }
                    else if (radEntriesbeforedays.Checked)
                    {
                        elock.LockType = (int)ENEditLockLockType.EntriesBeforeDays;
                        elock.LockUpToDate = null;
                        elock.BeforeDays = txtDays.Text.ToInt32();
                    }
                    elock.FK_TransactionType = iTransactionTypeID;
                    elock.FK_UserID = iUserID;
                    db.EditLocks.AddObject(elock);
                }
            }
        }

        private void EditLockView_Load(object sender, EventArgs e)
        {
            try
            {
                entLoginUsers = db.LoginUsers
                        .Where(x => x.FK_RoleID != (int)ENUserRole.Administrators
                            && x.FK_RoleID != (int)ENUserRole.BuiltinAdmin
                            && x.FK_RoleID != (int)ENUserRole.PowerUsers)
                        .OrderBy(x => x.UserName).ToList();
                entLoginUsers.Insert(0, new LoginUser { id = 0, UserName = "All" });
                cmbLoginUser.DisplayMember = "UserName";
                cmbLoginUser.ValueMember = "id";
                cmbLoginUser.DataSource = entLoginUsers;
                dtDate.Value = DateTime.Now;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbLoginUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                fnPopulateInitialTransactions();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgEditLocks_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                getRowValue();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgEditLocks_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                e.Cancel = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnSet_Click(object sender, EventArgs e)
        {
            try
            {
                ApplyToCurrentRow();
                if (dgEditLocks.CurrentRow.DataBoundItem == null) { return; }
                if (cmbLoginUser.SelectedValue == null || cmbLoginUser.SelectedIndex == -1)
                {
                    return;
                }
                int iUserID = cmbLoginUser.SelectedValue.ToInt32();
                EditLockClass editlockClass = (EditLockClass)dgEditLocks.CurrentRow.DataBoundItem;
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    int iTransactionTypeID = editlockClass.m_EditLock.FK_TransactionType.toInt32();
                    if (db.EditLocks.Where(x => x.FK_UserID == iUserID && x.FK_TransactionType == iTransactionTypeID).Any())
                    {
                        EditLock elock = db.EditLocks.Where(x => x.FK_UserID == iUserID && x.FK_TransactionType == iTransactionTypeID).SingleOrDefault();
                        if (elock != null)
                        {
                            elock.LocationID = GlobalFunctions.LoginLocationID;
                            elock.LoginUserID = GlobalFunctions.LoginUserID;
                            elock.LockType = editlockClass.m_EditLock.LockType;
                            elock.LockUpToDate = editlockClass.m_EditLock.LockUpToDate;
                            elock.BeforeDays = editlockClass.m_EditLock.BeforeDays;
                            elock.FK_TransactionType = iTransactionTypeID;
                            elock.FK_UserID = iUserID;
                            db.ObjectStateManager.ChangeObjectState(elock, EntityState.Modified);
                        }
                    }
                    else
                    {
                        EditLock elock = new EditLock();
                        elock.LocationID = GlobalFunctions.LoginLocationID;
                        elock.LoginUserID = GlobalFunctions.LoginUserID;
                        elock.LockType = editlockClass.m_EditLock.LockType;
                        elock.LockUpToDate = editlockClass.m_EditLock.LockUpToDate;
                        elock.BeforeDays = editlockClass.m_EditLock.BeforeDays;
                        elock.FK_TransactionType = iTransactionTypeID;
                        elock.FK_UserID = iUserID;
                        db.EditLocks.AddObject(elock);
                    }
                    db.SaveChanges();
                    atMessageBox.Show(MessageKeys.MsgEditLockHasBeenAppliedToSelectedTransactions);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
