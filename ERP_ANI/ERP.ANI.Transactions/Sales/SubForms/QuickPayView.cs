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
    public partial class QuickPayView : FormBase
    {
        #region Private Variable
        List<SalesPayment> entSalesPayments;
        decimal dcmGrandAmount;
        string NumberFormat;
        decimal dcmRoundoff;
        bool blnPartyUnderCashInHand;
        List<MasterValue> entCardTypes;
        atACCContextEntities db;
        decimal dcmCashReceived;
        int iDefaultCash, iDefaultBankAccountID, iDefaultOnlineBankAccountID;
        #endregion
        #region public properties
        public List<SalesPayment> entSalesPaymentResult { get { return entSalesPayments; } }
        public decimal CurrentRoundoff { get { return txtRoundoff.Value; } }
        public decimal CurrentCashReceived { get { return dcmCashReceived; } }
		public decimal dcmActualTendered { get; set; }
        #endregion
        #region Constructor
		public QuickPayView(List<SalesPayment> _entSalesPayments, decimal _dcmGrandAmount, string _NumberFormat, bool _blnPartyUnderCashInHand, decimal _dcmRoundoff, decimal _dcmCashReceived, decimal _dcmActualTenderd,int _iDefaultCash,int _iDefaultBankAccountID, int _iDefaultOnlineBankAccountID)
        {
            InitializeComponent();
            db = atContext.CreateContext();

            entSalesPayments = _entSalesPayments;
            dcmGrandAmount = _dcmGrandAmount;
            NumberFormat = _NumberFormat;
            blnPartyUnderCashInHand = _blnPartyUnderCashInHand;
            dcmRoundoff = _dcmRoundoff;
            dcmCashReceived = _dcmCashReceived;
			dcmActualTendered = _dcmActualTenderd;
            iDefaultBankAccountID = _iDefaultBankAccountID;
            iDefaultOnlineBankAccountID = _iDefaultOnlineBankAccountID;
            iDefaultCash = _iDefaultCash;
            LoadSettings();
            PopulateCombos();
            fnReload();
        }
        #endregion
        #region private Methods
        private void fnReload()
        {
            txtCash.Value = dcmActualTendered > 0 ? dcmActualTendered : dcmCashReceived;
            txtRoundoff.Value = dcmRoundoff;
            SalesPayment cashPay = entSalesPayments.Where(x => x.isCash == true).FirstOrDefault();
            if (cashPay != null)
            {
                txtCash.Value = cashPay.Payment.ToDecimal();
            }
            SalesPayment cardPay = entSalesPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard).FirstOrDefault();
            if (cardPay != null)
            {
                txtCard.Value = cardPay.Payment.ToDecimal();
                if (cardPay.FK_MVCardType != null)
                {
                    cmbCardType.SelectedValue = cardPay.FK_MVCardType;
                }
                txtCardNo.Text = cardPay.InstrumentNo;
            }
            SalesPayment bankPay = entSalesPayments.Where(x => x.isCash == false && x.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking).FirstOrDefault();
            if (bankPay != null)
            {
                txtBank.Value = bankPay.Payment.ToDecimal();                
            }
            RefreshBalance();
        }
        private void LoadSettings()
        {
            txtCard.Format = NumberFormat;
            txtCash.Format = NumberFormat;
            txtBank.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
        }
        private void PopulateCombos()
        {
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x => x.Name).ToList();
            cmbCardType.DisplayMember = "Name";
            cmbCardType.ValueMember = "id";
            cmbCardType.DataSource = entCardTypes;
        }
        private void RefreshBalance()
        {
            lblBalance.Value = (dcmGrandAmount + txtRoundoff.Value) - (txtCash.Value + txtCard.Value + txtBank.Value);
        }
        #endregion
        #region Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            
            entSalesPayments = new List<SalesPayment>();
            if (txtCash.Value > 0 && blnPartyUnderCashInHand == false)
            {
                SalesPayment cashPay;
                if (lblBalance.Value < 0)
                {
                    cashPay = new SalesPayment();
                    cashPay.isCash = true;
                    cashPay.FK_MVInstrumentTypeID = null;
                    cashPay.FK_AccountID = iDefaultCash;
                    cashPay.Payment = txtCash.Value - (lblBalance.Value * -1);
                }
                else
                {
                    cashPay = new SalesPayment();
                    cashPay.isCash = true;
                    cashPay.FK_MVInstrumentTypeID = null;
                    cashPay.FK_AccountID = iDefaultCash;
                    cashPay.Payment = txtCash.Value;
                }
                entSalesPayments.Add(cashPay);
            }
            if (txtCard.Value > 0)
            {
                if (!GlobalFunctions.blnCreditCardNumberNotMandatory)
                {
                    if (txtCardNo.Text.Trim() == "") { errPrvdr.SetError(txtCardNo, "Card No must be entered!"); txtCardNo.Focus(); return; }
                }
                if (cmbCardType.SelectedValue == null) { errPrvdr.SetError(cmbCardType, "Card Type must be selected!"); cmbCardType.Focus(); return; }
                SalesPayment cardPay = new SalesPayment();
                cardPay.isCash = false;
                cardPay.FK_MVInstrumentTypeID =(int)ENMVInstrumentType.CreditCard;
                cardPay.InstrumentNo = txtCardNo.Text;
                cardPay.FK_MVCardType = cmbCardType.SelectedValue.ToInt32();
                cardPay.FK_AccountID = iDefaultBankAccountID;
                cardPay.Payment = txtCard.Value;
                entSalesPayments.Add(cardPay);  
            }
            if (txtBank.Value > 0)
            {                                
                SalesPayment bankPay = new SalesPayment();
                bankPay.isCash = false;
                bankPay.FK_MVInstrumentTypeID = (int)ENMVInstrumentType.OnlineBanking;                
                bankPay.FK_AccountID = iDefaultOnlineBankAccountID;
                bankPay.Payment = txtBank.Value;
                entSalesPayments.Add(bankPay);
            }
            if (blnPartyUnderCashInHand)
            {
				dcmActualTendered = txtCash.Value;
                txtCash.Value = (dcmGrandAmount + txtRoundoff.Value) - (txtCard.Value + txtBank.Value);
            }
            dcmCashReceived = txtCash.Value;
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion
      
        private void chkCash_CheckedChanged(object sender, EventArgs e)
        {
            
            if (chkCash.Checked)
            {
                txtCash.Value = dcmGrandAmount + txtRoundoff.Value;
                txtCard.Value = txtBank.Value = 0;
                chkCard.Checked = chkBank.Checked = false;
                RefreshBalance();
            }
        }
        private void chkCard_CheckedChanged(object sender, EventArgs e)
        {
            
            if (chkCard.Checked)
            {
                txtCard.Value = dcmGrandAmount + txtRoundoff.Value;
                txtCash.Value = txtBank.Value = 0;
                chkCash.Checked = chkBank.Checked = false;
                RefreshBalance();
            }
        }
        private void chkBank_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBank.Checked)
            {
                txtBank.Value = dcmGrandAmount + txtRoundoff.Value;
                txtCash.Value = txtCard.Value = 0;
                chkCash.Checked = chkCard.Checked = false;
                RefreshBalance();
            }
        }
        private void txtCard_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (chkCash.Checked || chkCard.Checked || chkBank.Checked) { e.Handled = true; }
        }

        private void txtCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (chkCash.Checked || chkCard.Checked || chkBank.Checked) { e.Handled = true; }
        }

        private void txtRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
            RefreshBalance();
            
        }

        private void txtCash_KeyUp(object sender, KeyEventArgs e)
        {
            RefreshBalance();
        }

        private void txtCard_KeyUp(object sender, KeyEventArgs e)
        {
            RefreshBalance();
            if (lblBalance.Value < 0)
            {
                txtCard.Value = (dcmGrandAmount + txtRoundoff.Value) - txtCash.Value - txtBank.Value;
                if (txtCard.Value < 0) { txtCard.Value = 0; }
                RefreshBalance();
            }
        }
        private void txtBank_KeyUp(object sender, KeyEventArgs e)
        {
            RefreshBalance();
            if (lblBalance.Value < 0)
            {
                txtBank.Value = (dcmGrandAmount + txtRoundoff.Value) - txtCash.Value - txtCard.Value;
                if (txtBank.Value < 0) { txtBank.Value = 0; }
                RefreshBalance();
            }
        }
        private void txtCash_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCard_TextChanged(object sender, EventArgs e)
        {

        }

        private void QuickPayView_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F5:
                    chkCash.Checked=true;
                    e.Handled = true;
                    break;
                case Keys.F6:
                    chkCard.Checked = true;
                    e.Handled = true;
                    break;
                case Keys.F4:
                    btnOK_Click(sender, e);
                    e.Handled = true;
                    break;
                case Keys.F7:
                    btnCancel_Click(sender, e);
                    e.Handled = true;
                    break;
            }
            
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOKSave_Click(object sender, EventArgs e)
        {

        }
    }
}
