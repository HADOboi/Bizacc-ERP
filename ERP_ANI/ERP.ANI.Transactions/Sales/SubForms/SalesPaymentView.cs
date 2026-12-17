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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
namespace atACC.ANI.Transactions
{
    public partial class SalesPaymentView : FormBase
    {
        #region Private Variable
        List<MasterValue> entPaymentModes;
        List<MasterValue> entCardTypes;
        bool blnPartyUnderCashInHand;
        List<SalesPayment> entSalesPayments;
        decimal dcmGrandAmount;
        string NumberFormat;
        atACCContextEntities db;
        List<AccountLedger> entCashOrBankAccounts;
        List<AccountLedger> entCashAccounts;
        int iDefaultCash, iDefaultBankAccount,iDefaultAccount;
        int iDefaultBankAccountID;
        #endregion

        #region Constructor
        public SalesPaymentView(List<SalesPayment> _entSalesPayments, decimal _dcmGrandAmount, string _NumberFormat, bool _blnPartyUnderCashInHand)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _entSalesPayments.RemoveAll(x => x.Payment == null);
            entSalesPayments = _entSalesPayments;
            dcmGrandAmount = _dcmGrandAmount;
            NumberFormat = _NumberFormat;
            blnPartyUnderCashInHand = _blnPartyUnderCashInHand;
            LoadSettings();
            PopulateEntities();
            PopulateCombos();
            ApplyZeroToInstrumentTypeID();
            BindGrid();
            CalcTotals();
        }
        #endregion

        #region Private Methods
        private void ApplyZeroToInstrumentTypeID()
        {
            foreach (SalesPayment _salesPay in entSalesPayments)
            {
                if (_salesPay.FK_MVInstrumentTypeID == null)
                {
                    _salesPay.FK_MVInstrumentTypeID=0;
                }
            }
        }
        private void LoadSettings()
        {
            colAmount.DefaultCellStyle.Format = NumberFormat;
            lblBillAmount.Format = NumberFormat;
            lblPayments.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
        }
        private void PopulateEntities()
        {
            entCashAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 27)
          .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
          .OrderBy(x => x.LedgerName).ToList();
            entCashOrBankAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26 || x.FK_AccountGroupID == 27)
          .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
          .OrderBy(x => x.LedgerName).ToList();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            Bank entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();
            iDefaultBankAccountID = 0;
            if (entDefaultBank != null)
            {
                iDefaultBankAccountID = entDefaultBank.FK_AccountID.ToInt32();
            }
            List<int> excludeModes = new List<int>();
            excludeModes.Add((int)ENMVInstrumentType.DD);
            //excludeModes.Add((int)ENMVInstrumentType.OnlineBanking);
            excludeModes.Add((int)ENMVInstrumentType.EWallet);
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x=>x.Name).ToList();
            entPaymentModes = new List<MasterValue>();
            if (blnPartyUnderCashInHand)
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                    && (!excludeModes.Contains(x.id))
                    ).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType).OrderBy(X => X.Name).ToList();
                MasterValue mvCash = new MasterValue();
				mvCash.Name = mvCash.Description = MessageKeys.MsgCash;
                mvCash.id = 0;
                entPaymentModes.Add(mvCash);
            }
        }
        private void PopulateCombos()
        {
			colCardType.DisplayMember = "Description";
            colCardType.ValueMember = "id";
            colCardType.DataSource = entCardTypes;
			colMode.DisplayMember = "Description";
            colMode.ValueMember = "id";
            colMode.DataSource = entPaymentModes;
            colAccount.DisplayMember = "LedgerName";
            colAccount.ValueMember = "id";
            colAccount.DataSource = entCashOrBankAccounts;
        }
        private void BindGrid()
        {
            dgPayment.AutoGenerateColumns = false;
            dgPayment.DataSource = null;
            bindPayment.DataSource = null;
            bindPayment.DataSource = entSalesPayments;
            dgPayment.DataSource = bindPayment;
        }
        private void CalcTotals()
        {
            lblBillAmount.Value = dcmGrandAmount;
            lblPayments.Value = entSalesPayments.Sum(x => x.Payment).ToDecimal();
            lblBalance.Value = lblBillAmount.Value - lblPayments.Value;
        }
        private bool ValidatePayment()
        {
            foreach (DataGridViewRow dgRow in dgPayment.Rows)
            {
                dgRow.ErrorText = "";
                SalesPayment _SalesPay = (SalesPayment)dgRow.DataBoundItem;
                if (_SalesPay != null && _SalesPay.FK_MVInstrumentTypeID!=null)
                {
                    if (_SalesPay.FK_AccountID == null)
                    {
                        dgRow.ErrorText = MessageKeys.MsgAccountMustBeSelected;
                        dgPayment.CurrentCell = dgRow.Cells[colAccount.Name];
                        return false;
                    }
                    if (_SalesPay.Payment == null || _SalesPay.Payment==0)
                    {
                        dgRow.ErrorText = MessageKeys.MsgPaymentAmountCannotBeZero; dgPayment.CurrentCell = dgRow.Cells[colAmount.Name]; 
                        return false; 
                    }
                    if (_SalesPay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        if (_SalesPay.InstrumentNo==null || _SalesPay.InstrumentNo == "")
                        { 
                            dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name]; 
                            return false; 
                        }
                    }
                    else if (_SalesPay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        if (_SalesPay.InstrumentNo == null && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory) 
                            || _SalesPay.InstrumentNo == "" && !GlobalFunctions.GetANISettings((int)ENANISettings.CreditCardnonotmandatory)) 
                        { 
                            dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name]; 
                            return false; 
                        }
                        if (_SalesPay.FK_MVCardType == null) 
                        {
                            dgRow.ErrorText = MessageKeys.MsgCardTypeMustBeSelected; dgPayment.CurrentCell = dgRow.Cells[colCardType.Name]; 
                            return false; 
                        }
                    }
                }
            }
            var grpResult = (from sp in entSalesPayments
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
         var Result2=grpResult.Where(x=>x.Count>1).FirstOrDefault();
            if (Result2!=null)
            {
                atMessageBox.Show(MessageKeys.MsgInstrumentNumber+ " " + Result2.InstrumentNo + " "+ MessageKeys.MsgCannotBeDuplicated);
                return false;
            }
            return true;
        }
        private void OKClick()
        {
            dgPayment.EndEdit();
            foreach (SalesPayment salesPay in entSalesPayments)
            {
                if (salesPay.FK_MVInstrumentTypeID == 0)
                {
                    salesPay.isCash = true;
                    salesPay.FK_MVInstrumentTypeID = null;
                }
                else
                {
                    salesPay.isCash = false;
                }
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OKClick();
            if (!ValidatePayment()) { return; }
            this.DialogResult = DialogResult.OK;
        }
		#region Grid events
		private void dgPayment_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if(e.Control is DataGridViewTextBoxEditingControl)
			{
				DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
				if(textbox != null)
				{
					textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
				}

			}
			
		}

		void textbox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if(dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
			{
				GlobalFunctions.AllowNumericCharOnly(sender, e);
			}
            
		}
        private void dgPayment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
            {
                CalcTotals();
            }
            else if (dgPayment.CurrentCell.OwningColumn.Name == colMode.Name)
            {
                SalesPayment sPayment = (SalesPayment)dgPayment.CurrentRow.DataBoundItem;
                if (sPayment != null)
                {
                    sPayment.FK_AccountID = null;
                    if (sPayment.InstrumentDate == null)
                    {
                        sPayment.InstrumentDate = DateTime.Now.Date;
                    }
                    dgPayment.Refresh();
                    List<AccountLedger> _entCashOrBankAccounts = new List<AccountLedger>();
                    DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgPayment.Rows[e.RowIndex].Cells[1];
                    cb.DataSource = null;
                    if (sPayment.FK_MVInstrumentTypeID == 0)
                    {
                        _entCashOrBankAccounts = entCashAccounts;
                        iDefaultAccount = iDefaultCash;
                    }
                    else
                    {
                        _entCashOrBankAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26)
                          .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                          .OrderBy(x => x.LedgerName).ToList();
                        iDefaultAccount = iDefaultBankAccountID;
                    }
                    cb.DisplayMember = "LedgerName";
                    cb.ValueMember = "id";
                    cb.DataSource = _entCashOrBankAccounts;
                    if (iDefaultAccount != 0)
                    {
                        cb.Value = iDefaultAccount;
                    }
                }
            }
        }
        private void dgPayment_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
			
        }
        private void dgPayment_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
			if(dgPayment.CurrentRow.DataBoundItem == null) { return; }
            SalesPayment _salesPayment = (SalesPayment)dgPayment.CurrentRow.DataBoundItem;
            if (dgPayment.CurrentCell.OwningColumn.Name == colCardType.Name)
            {
                if (_salesPayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                {
                    e.Cancel = true;
                }
            }
            if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentDate.Name)
            {
                if (_salesPayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.Cheque)
                {
                    e.Cancel = true;
                }
				else if(dgPayment.CurrentCell.Value == null)
				{
					dgPayment.CurrentCell.Value = DateTime.Now.ToShortDateString();
				}
            }
            if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentNo.Name)
            {
                if (_salesPayment.FK_MVInstrumentTypeID ==0)
                {
                    e.Cancel = true;
                }
            }
        }

        private void dgPayment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if(dgPayment.CurrentCell.OwningColumn.Name==colAmount.Name)
            {
                decimal dcmPayments = 0;
                dgPayment.CurrentRow.ErrorText = "";
                foreach (DataGridViewRow dgRow in dgPayment.Rows)
                {
                    if (dgRow.Cells[colMode.Name].Value != null)
                    {
                        if (dgRow.Index != dgPayment.CurrentRow.Index && dgRow.Cells[colAmount.Name].Value!=null)
                        {
                            dcmPayments += dgRow.Cells[colAmount.Name].Value.ToString().ToDecimal();
                        }
                    }
                }
                decimal dcmNetPayment = dcmPayments + e.FormattedValue.ToString().ToDecimal();
                if (dcmNetPayment > dcmGrandAmount)
                {
                    dgPayment.CurrentRow.ErrorText = MessageKeys.MsgPaymentCannotBeGreaterThanBillAmount;
                    e.Cancel = true;
                }
            }
            
        }
        private void dgPayment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcTotals();
        }
		#endregion
		private void SalesPaymentView_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            OKClick();
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        #endregion     
    }
}
