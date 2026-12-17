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
    public partial class frmSalesPaymentView : FormBase2
    {
        #region Private Variable
        atACCContextEntities3 dbCRM;
        List<MasterValue> entPaymentModes;
        List<MasterValue> entCardTypes;
        List<MasterValue> entInstrumentStatus;
        bool blnPartyUnderCashInHand;
        List<SalesTrnsactionPayment> entSalesTrnsactionPayments;
        decimal dcmGrandAmount,dcmAdvance;
        List<AccountLedger> entCashOrBankAccounts;
        List<AccountLedger> entCashAccounts;
        string NumberFormat;
        #endregion

        #region Constructor
        public frmSalesPaymentView(ref List<SalesTrnsactionPayment> _entSalesTrnsactionPayments, decimal _dcmGrandAmount, decimal _dcmAdvance,string _NumberFormat)
        {
            InitializeComponent();

            dbCRM = atContext3.CreateContext();
            _entSalesTrnsactionPayments.RemoveAll(x => x.Payment == null);
            entSalesTrnsactionPayments = _entSalesTrnsactionPayments;
            NumberFormat = _NumberFormat;
            dcmGrandAmount = _dcmGrandAmount;
            dcmAdvance = _dcmAdvance;
            LoadSettings();
            PopulateEntities();
            PopulateCombos();
            ApplyZeroToInstrumentTypeID();
            BindGrid();
            CalcTotals();
        }
        #endregion

        #region private Methods
        private void ApplyZeroToInstrumentTypeID()
        {
            try
            {
                foreach (SalesTrnsactionPayment _EntryPay in entSalesTrnsactionPayments)
                {
                    if (_EntryPay.FK_MVInstrumentTypeID == null)
                    {
                        _EntryPay.FK_MVInstrumentTypeID = 0;
                    }
                }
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
                colAmount.DefaultCellStyle.Format = NumberFormat;
                lblGrandTotalValue.Format = NumberFormat;
                lblAdvanceValue.Format = NumberFormat;
                lblPaymentValue.Format = NumberFormat;
                lblBalanceValue.Format = NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateEntities()
        {
            try
            {
                entCashOrBankAccounts = dbCRM.AccountLedgers.Where(x => x.FK_AccountGroupID == (int)ENAccountGroups.CashinHand || x.FK_AccountGroupID == (int)ENAccountGroups.Banks)
                  .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                  .OrderBy(x => x.LedgerName).ToList();
                entCashAccounts = dbCRM.AccountLedgers.Where(x => x.FK_AccountGroupID == 25)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x => x.LedgerName).ToList();

                List<int> excludeModes = new List<int>();
                excludeModes.Add((int)ENMVInstrumentType.DD);
                excludeModes.Add((int)ENMVInstrumentType.OnlineBanking);
                excludeModes.Add((int)ENMVInstrumentType.EWallet);

                List<int> PaymentMode = new List<int>();
                PaymentMode.Add((int)ENMVInstrumentType.CreditCard);
                PaymentMode.Add((int)ENMVInstrumentType.Cheque);
                PaymentMode.Add((int)ENMVInstrumentType.DD);
                PaymentMode.Add((int)ENMVInstrumentType.OnlineBanking);
                PaymentMode.Add((int)ENMVInstrumentType.EWallet);

                entCardTypes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x => x.Name).ToList();
                entPaymentModes = new List<MasterValue>();
                if (blnPartyUnderCashInHand)
                {
                    entPaymentModes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                        && (!excludeModes.Contains(x.id)) && (PaymentMode.Contains(x.id))
                        ).OrderBy(x => x.Name).ToList();
                }
                else
                {
                    entPaymentModes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                         && (PaymentMode.Contains(x.id))).OrderBy(X => X.Name).ToList();
                    MasterValue mvCash = new MasterValue();
                    mvCash.Name = mvCash.Description = MessageKeys.MsgCash;
                    mvCash.id = 0;
                    entPaymentModes.Add(mvCash);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                colCardType.DisplayMember = "Description";
                colCardType.ValueMember = "id";
                colCardType.DataSource = entCardTypes;

                colMode.DisplayMember = "Description";
                colMode.ValueMember = "id";
                colMode.DataSource = entPaymentModes;

                colInstrumentStatus.DataSource = entInstrumentStatus;
                colInstrumentStatus.DisplayMember = "Description";
                colInstrumentStatus.ValueMember = "id";

                colAccount.DisplayMember = "LedgerName";
                colAccount.ValueMember = "id";
                colAccount.DataSource = entCashOrBankAccounts;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgPayment.AutoGenerateColumns = false;
                dgPayment.DataSource = null;
                bindPayment.DataSource = null;
                bindPayment.DataSource = entSalesTrnsactionPayments;
                dgPayment.DataSource = bindPayment;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcTotals()
        {
            try
            {
                if (entSalesTrnsactionPayments != null)
                {
                    lblGrandTotalValue.Value = dcmGrandAmount;
                    lblAdvanceValue.Value = dcmAdvance;
                }
                lblPaymentValue.Value = entSalesTrnsactionPayments.Sum(x => x.Payment).ToDecimal();
                lblBalanceValue.Value = lblGrandTotalValue.Value - lblAdvanceValue.Value - lblPaymentValue.Value;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ValidatePayment()
        {
            try
            {
                foreach (DataGridViewRow dgRow in dgPayment.Rows)
                {
                    dgRow.ErrorText = "";
                    SalesTrnsactionPayment _Pay = (SalesTrnsactionPayment)dgRow.DataBoundItem;
                    if (_Pay != null && _Pay.FK_MVInstrumentTypeID != null)
                    {
                        if (_Pay.FK_AccountID == null)
                        {
                            dgRow.ErrorText = MessageKeys.MsgAccountMustBeSelected;
                            dgPayment.CurrentCell = dgRow.Cells[colAccount.Name];
                            return false;
                        }
                        if (_Pay.Payment == null || _Pay.Payment == 0)
                        {
                            dgRow.ErrorText = MessageKeys.MsgPaymentAmountCannotBeZero; dgPayment.CurrentCell = dgRow.Cells[colAmount.Name];
                            return false;
                        }
                        if (_Pay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            if (_Pay.InstrumentNo == null || _Pay.InstrumentNo == "")
                            {
                                dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name];
                                return false;
                            }
                        }
                        else if (_Pay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            if (_Pay.InstrumentNo == null && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory)
                                || _Pay.InstrumentNo == "" && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory))
                            {
                                dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name];
                                return false;
                            }
                            if (_Pay.FK_MVCardType == null)
                            {
                                dgRow.ErrorText = MessageKeys.MsgCardTypeMustBeSelected; dgPayment.CurrentCell = dgRow.Cells[colCardType.Name];
                                return false;
                            }
                        }
                    }
                }
                var grpResult = (from sp in entSalesTrnsactionPayments
                                 where (sp.InstrumentNo ?? string.Empty) != string.Empty
                                 group sp by new
                                 {
                                     sp.FK_MVInstrumentTypeID,
                                     sp.InstrumentNo
                                 } into result
                                 select new
                                 {
                                     result.Key.FK_MVInstrumentTypeID,
                                     result.Key.InstrumentNo,
                                     result.ToList().Count
                                 }).ToList();
                var Result2 = grpResult.Where(x => x.Count > 1).FirstOrDefault();
                if (Result2 != null)
                {
                    atMessageBox.Show(MessageKeys.MsgInstrumentNumber + " " + Result2.InstrumentNo + " " + MessageKeys.MsgCannotBeDuplicated);
                    return false;
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                OKClick();
                if (!ValidatePayment()) { return; }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void OKClick()
        {
            try
            {
                dgPayment.EndEdit();
                foreach (SalesTrnsactionPayment entPay in entSalesTrnsactionPayments)
                {
                    if (entPay.FK_MVInstrumentTypeID == 0)
                    {
                        entPay.isCash = true;
                        entPay.FK_MVInstrumentTypeID = null;
                    }
                    else
                    {
                        entPay.isCash = false;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Grid Events
        private void dgPayment_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentRow.DataBoundItem == null) { return; }
                SalesTrnsactionPayment _Payment = (SalesTrnsactionPayment)dgPayment.CurrentRow.DataBoundItem;
                if (dgPayment.CurrentCell.OwningColumn.Name == colCardType.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentDate.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.Cheque)
                    {
                        e.Cancel = true;
                    }
                }
                if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentNo.Name)
                {
                    if (_Payment.FK_MVInstrumentTypeID == 0)
                    {
                        e.Cancel = true;
                    }
                }
                dgPayment.CurrentCell.Tag = dgPayment.CurrentCell.Value;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.Tag.ToString2() == dgPayment.CurrentCell.Value.ToString2()) { return; }
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    CalcTotals();
                }
                else if (dgPayment.CurrentCell.OwningColumn.Name == colMode.Name)
                {
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgPayment.Rows[e.RowIndex].Cells[colMode.Name];
                    SalesTrnsactionPayment pPayment = (SalesTrnsactionPayment)dgPayment.CurrentRow.DataBoundItem;
                    if (pPayment != null)
                    {
                        if (pPayment.FK_MVInstrumentTypeID != null)
                        {
                            switch (pPayment.FK_MVInstrumentTypeID.ToInt32())
                            {
                                case 0: //Cash
                                    if (CRMGlobalProperties.DefaultCashAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultCashAccount;
                                    break;
                                case (int)ENMVInstrumentType.CreditCard:
                                    if (CRMGlobalProperties.DefaultCardAccount > 0)
                                    {
                                        pPayment.FK_AccountID = CRMGlobalProperties.DefaultCardAccount;
                                        if (CRMGlobalProperties.DefaultCardType > 0) pPayment.FK_MVCardType = CRMGlobalProperties.DefaultCardType;
                                    };
                                    break;
                                case (int)ENMVInstrumentType.Cheque:
                                    if (CRMGlobalProperties.DefaultChequeAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultChequeAccount;
                                    break;
                                case (int)ENMVInstrumentType.DD:
                                    if (CRMGlobalProperties.DefaultDDAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultDDAccount;
                                    break;
                                case (int)ENMVInstrumentType.OnlineBanking:
                                    if (CRMGlobalProperties.DefaultOnlineBankingAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultOnlineBankingAccount;
                                    break;
                                case (int)ENMVInstrumentType.EWallet:
                                    if (CRMGlobalProperties.DefaultEWalletAccount > 0) pPayment.FK_AccountID = CRMGlobalProperties.DefaultEWalletAccount;
                                    break;
                            }
                            if (pPayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                            {
                                pPayment.FK_MVCardType = null;
                            }
                        }
                        if (pPayment.InstrumentDate == null)
                        {
                            pPayment.InstrumentDate = DateTime.Now.Date;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    decimal dcmPayments = 0;
                    foreach (DataGridViewRow dgRow in dgPayment.Rows)
                    {
                        if (dgRow.Cells[colMode.Name].Value != null)
                        {
                            if (dgRow.Index != dgPayment.CurrentRow.Index && dgRow.Cells[colAmount.Name].Value != null)
                            {
                                dcmPayments += dgRow.Cells[colAmount.Name].Value.ToString().ToDecimal();
                            }
                        }
                    }
                    decimal dcmNetPayment = dcmPayments + e.FormattedValue.ToString().ToDecimal();
                    if (dcmNetPayment > lblBalanceValue.Value)
                    {
                        dgPayment.CurrentRow.ErrorText = MessageKeys.MsgPaymentCannotBeGreaterThanBillAmount;
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void dgPayment_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
                {
                    GlobalFunctions.AllowNumericCharOnly(sender, e);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgPayment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            try
            {
                CalcTotals();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
    }
}
