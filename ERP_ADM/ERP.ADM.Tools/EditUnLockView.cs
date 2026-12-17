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
using atACCORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework;

namespace atACC.ADM.Tools
{
    public partial class EditUnLockView : FormBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<EditUnLockClass> entEditUnLockClasses;
        List<EditUnLockClass> entEditUnLockClassesOld;
        bool onLoading;
        #endregion

        #region Constructor
        public EditUnLockView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            bindEditUnLocks.AddingNew += BindEditUnLocks_AddingNew;
            onLoading = true;
        }

        private void BindEditUnLocks_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgEditLocks.Rows.Count == bindEditUnLocks.Count)
            {
                bindEditUnLocks.RemoveAt(bindEditUnLocks.Count - 1);
            }
        }
        #endregion

        #region Private Methods
        private void Clear()
        {
            entEditUnLockClasses = new List<EditUnLockClass>();
            entEditUnLockClassesOld = new List<EditUnLockClass>();
            cmbLoginUser.SelectedIndex = -1;
            cmbTransactions.SelectedIndex = -1;
            fnBindGrid();
        }
        private void fnBindGrid()
        {
            try
            {
                dgEditLocks.AutoGenerateColumns = false;
                dgEditLocks.DataSource = null;
                bindEditUnLocks.DataSource = null;
                bindEditUnLocks.DataSource = entEditUnLockClasses;
                dgEditLocks.DataSource = bindEditUnLocks;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ReloadData()
        {
            if (cmbLoginUser.SelectedValue != null && cmbTransactions.SelectedValue != null)
            {
                db = atContext.CreateContext();
                int iUserID = cmbLoginUser.SelectedValue.ToInt32();
                int iTransID = cmbTransactions.SelectedValue.ToInt32();
                IEnumerable<EditUnLock> editUnLocks = db.EditUnLocks.Where(x =>
                                                x.FK_UserID == iUserID && x.FK_TransactionType == iTransID)
                                                .Select(y => y).AsEnumerable();
                ENMVMTTransactionType transactionType = (ENMVMTTransactionType)iTransID;
                entEditUnLockClasses = GetUnlockClassList(editUnLocks, transactionType);
                entEditUnLockClassesOld = new List<EditUnLockClass>(entEditUnLockClasses);
                fnBindGrid();
            }
        }
        private List<EditUnLockClass> GetUnlockClassList(IEnumerable<EditUnLock> editUnLocks, ENMVMTTransactionType transactionType)
        {
            List<EditUnLockClass> editUnLockClasses ;
            switch (transactionType)
            {
                case ENMVMTTransactionType.Purchase:
                    editUnLockClasses = (from hdr in db.PurchaseHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.Sales:
                    editUnLockClasses = (from hdr in db.SalesHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.CashReceipt:
                    editUnLockClasses = (from hdr in db.CashHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.CashPayment:
                    editUnLockClasses = (from hdr in db.CashHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.BankReceipt:
                    editUnLockClasses = (from hdr in db.BankVoucherHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.BankPayment:
                    editUnLockClasses = (from hdr in db.BankVoucherHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.PurchaseReturn:
                    editUnLockClasses = (from hdr in db.PurchaseReturnHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.SalesReturn:
                    editUnLockClasses = (from hdr in db.SalesReturnHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.ServiceSalesInvoice:
                    editUnLockClasses = (from hdr in db.ServiceSalesHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.JournalEntry:
                    editUnLockClasses = (from hdr in db.JournalEntryHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.OpeningBalance:
                    editUnLockClasses = (from hdr in db.OpeningBalanceHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.CreditNote:
                    editUnLockClasses = (from hdr in db.CreditNoteHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.DebitNote:
                    editUnLockClasses = (from hdr in db.DebitNoteHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.DeliveryNote:
                    editUnLockClasses = (from hdr in db.DeliveryNoteHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.MaterialReceipt:
                    editUnLockClasses = (from hdr in db.MaterialReceiptHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.Excess:
                    editUnLockClasses = (from hdr in db.ExcessHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.Shortage:
                    editUnLockClasses = (from hdr in db.ShortageHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.Damage:
                    editUnLockClasses = (from hdr in db.DamageHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.OpeningStock:
                    editUnLockClasses = (from hdr in db.OpeningStockHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.PurchaseOrder:
                    editUnLockClasses = (from hdr in db.PurchaseOrderHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.PurchaseEstimation:
                    editUnLockClasses = (from hdr in db.PurchaseEstimationHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.SalesOrder:
                    editUnLockClasses = (from hdr in db.SalesOrderHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.SalesEstimation:
                    editUnLockClasses = (from hdr in db.SalesEstimationHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.FloorSales:
                    editUnLockClasses = (from hdr in db.FloorSalesHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.CounterSales:
                    editUnLockClasses = (from hdr in db.CounterSalesHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.ServicePurchaseInvoice:
                    editUnLockClasses = (from hdr in db.ServicePurchaseHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.ServicePurchaseOrder:
                    editUnLockClasses = (from hdr in db.ServicePurchaseOrderHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.ServiceSalesOrder:
                    editUnLockClasses = (from hdr in db.ServiceSalesOrderHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.POS:
                    editUnLockClasses = (from hdr in db.POSHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.StockTransfer:
                    editUnLockClasses = (from hdr in db.StockTransferHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.StockReceive:
                    editUnLockClasses = (from hdr in db.StockReceiveHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.Bundling:
                    editUnLockClasses = (from hdr in db.BundlingHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                case ENMVMTTransactionType.WAC:
                    editUnLockClasses = (from hdr in db.WacHDRs
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;

                case ENMVMTTransactionType.ContraVoucher:
                    editUnLockClasses = (from hdr in db.ContraVouchers
                                            join unl in editUnLocks on hdr.id equals unl.FK_TransactionID
                                            select new EditUnLockClass()
                                            {
                                                ID = unl.id,
                                                TransactionID = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                NoofEdit = unl.NoofEdit.Value
                                            }).ToList();
                    break;
                default:
                    editUnLockClasses = new List<EditUnLockClass>();
                    break;
            }
            return editUnLockClasses;
        }
        private void PopulateUsers()
        {
            List<LoginUser> entLoginUsers = db.LoginUsers
                            .Where(x => x.FK_RoleID != (int)ENUserRole.Administrators
                                && x.FK_RoleID != (int)ENUserRole.BuiltinAdmin
                                && x.FK_RoleID != (int)ENUserRole.PowerUsers)
                            .OrderBy(x => x.UserName).ToList();
            cmbLoginUser.DisplayMember = "UserName";
            cmbLoginUser.ValueMember = "id";
            cmbLoginUser.DataSource = entLoginUsers;
        }
        private void PopulateTransactions()
        {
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
            List<MasterValue> entMVTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTTransactionType
                     && iIncludeList.Contains(x.id)
                     ).OrderBy(x => x.Name).ToList();
            cmbTransactions.DisplayMember = "Name";
            cmbTransactions.ValueMember = "id";
            cmbTransactions.DataSource = entMVTransactions;
        }

        private bool ValidateData()
        {
            errorProvider.Clear();
            if (cmbLoginUser.SelectedValue == null)
            {
                errorProvider.SetError(cmbLoginUser, "Choose User");
                return false;
            }
            if (cmbTransactions.SelectedValue == null)
            {
                errorProvider.SetError(cmbLoginUser, MessageKeys.MsgChooseTransactionType);
                return false;
            }
            return true;
        }
        private EditUnLockClass CastSelectedItem(object selectedItem, ENMVMTTransactionType transactionType)
        {
            switch (transactionType)
            {
                case ENMVMTTransactionType.Purchase:
                case ENMVMTTransactionType.PurchaseReturn:
                case ENMVMTTransactionType.MaterialReceipt:
                case ENMVMTTransactionType.PurchaseOrder:
                case ENMVMTTransactionType.PurchaseEstimation:
                case ENMVMTTransactionType.ServiceSalesInvoice:
                case ENMVMTTransactionType.ServicePurchaseInvoice:
                case ENMVMTTransactionType.ServicePurchaseOrder:
                case ENMVMTTransactionType.ServiceSalesOrder:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new PurchaseSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new PurchaseSearch()).Id,
                        NoofEdit = 1
                    };
                case ENMVMTTransactionType.Sales:
                case ENMVMTTransactionType.SalesReturn:
                case ENMVMTTransactionType.SalesOrder:
                case ENMVMTTransactionType.SalesEstimation:
                case ENMVMTTransactionType.FloorSales:
                case ENMVMTTransactionType.CounterSales:
                case ENMVMTTransactionType.POS:
                case ENMVMTTransactionType.DeliveryNote:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new SalesSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new SalesSearch()).Id,
                        NoofEdit = 1
                    };
                case ENMVMTTransactionType.CashReceipt:
                case ENMVMTTransactionType.CashPayment:
                case ENMVMTTransactionType.BankReceipt:
                case ENMVMTTransactionType.BankPayment:
                case ENMVMTTransactionType.ContraVoucher:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new VoucherSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new VoucherSearch()).Id,
                        NoofEdit = 1
                    };
                case ENMVMTTransactionType.JournalEntry:
                case ENMVMTTransactionType.OpeningBalance:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new { id = 0, VoucherNo = "" }).VoucherNo,
                        TransactionID = selectedItem.Cast(new { id = 0, VoucherNo = "" }).id,
                        NoofEdit = 1
                    };
                case ENMVMTTransactionType.CreditNote:
                case ENMVMTTransactionType.DebitNote:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new CreditDebitNoteSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new CreditDebitNoteSearch()).Id,
                        NoofEdit = 1
                    };
                case ENMVMTTransactionType.Excess:
                case ENMVMTTransactionType.Shortage:
                case ENMVMTTransactionType.Damage:
                case ENMVMTTransactionType.OpeningStock:
                case ENMVMTTransactionType.StockTransfer:
                case ENMVMTTransactionType.StockReceive:
                case ENMVMTTransactionType.Bundling:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new OpeningStockSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new OpeningStockSearch()).Id,
                        NoofEdit = 1
                    };                
                case ENMVMTTransactionType.WAC:
                    return new EditUnLockClass()
                    {
                        VoucherNo = selectedItem.Cast(new WACSearch()).VoucherNo,
                        TransactionID = selectedItem.Cast(new WACSearch()).Id,
                        NoofEdit = 1
                    };                                
                default:
                    return new EditUnLockClass();
            }
        }
        #endregion

        #region Events
        private void btnClose2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void EditUnLockView_Load(object sender, EventArgs e)
        {
            PopulateUsers();
            PopulateTransactions();
            Clear();
            onLoading = false;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (cmbTransactions.SelectedValue == null)
            {
                atMessageBox.Show(MessageKeys.MsgChooseTransactionType);
                cmbTransactions.Focus();
            }
            else
            {
                frmCommonSearch frm = new frmCommonSearch();
                frm.MVTransactionType = cmbTransactions.SelectedValue.ToInt32();
                frm.fnFillGrid();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    SalesSearch entSalesSearch = new SalesSearch();
                    ENMVMTTransactionType transType = (ENMVMTTransactionType)cmbTransactions.SelectedValue.ToInt32();
                    entEditUnLockClasses.Add(CastSelectedItem(frm.selectedEntity, transType));
                    fnBindGrid();
                }
            }
        }
        #endregion

        #region Form Events
        private void cmbLoginUser_SelectedValueChanged(object sender, EventArgs e)
        {
            if(!onLoading)
                ReloadData();
        }
        private void cmbTransactions_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!onLoading)
                ReloadData();
        }
        private void btnApply_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                
                #region Removing Deleted Grid Items
                var a1 = entEditUnLockClassesOld.Select(x => new { id = x.ID });
                var a2 = entEditUnLockClasses.Select(y => new { id = y.ID });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    EditUnLock delItem = db.EditUnLocks.Where(x=> x.id == deletedItem.id).SingleOrDefault();
                    EditUnLockClass delItemClass = entEditUnLockClassesOld.Where(x => x.ID == deletedItem.id).SingleOrDefault();
                    db.EditUnLocks.DeleteObject(delItem);
                    entEditUnLockClasses.Remove(delItemClass);
                }
                #endregion
                foreach (EditUnLockClass item in entEditUnLockClasses)
                {
                    bool blnNewRecord = false;
                    EditUnLock editUnLock = db.EditUnLocks.Where(x => x.id == item.ID).SingleOrDefault();
                    if (editUnLock == null)
                    {
                        editUnLock = new EditUnLock();
                        blnNewRecord = true;
                    }
                    editUnLock.LocationID = GlobalFunctions.LoginLocationID;
                    editUnLock.LoginUserID = GlobalFunctions.LoginUserID;
                    editUnLock.FK_UserID = cmbLoginUser.SelectedValue.ToInt32();
                    editUnLock.FK_TransactionType = cmbTransactions.SelectedValue.ToInt32();
                    editUnLock.FK_TransactionID = item.TransactionID;
                    editUnLock.NoofEdit = item.NoofEdit;
                    if (blnNewRecord)
                    {
                        db.EditUnLocks.AddObject(editUnLock);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(editUnLock, EntityState.Modified);
                    }                    
                }
                db.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgSavedSucessfully);
                Clear();
            }
        }
        private void btnClose2_MouseEnter(object sender, EventArgs e)
        {
            btnClose2.ForeColor = Color.White;
        }
        private void btnClose2_MouseLeave(object sender, EventArgs e)
        {
            btnClose2.ForeColor = Color.DarkGray;
        }
        #endregion
    }
}
