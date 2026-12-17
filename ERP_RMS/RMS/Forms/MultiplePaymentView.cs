using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Classes;
using RMS.Controls;

namespace RMS.Forms
{
    public partial class MultiplePaymentView : Form
    {
        #region Private Variable
        decimal dcmGrandAmount;
        public List<RMSPayment> entRMSPayments;
        string NumberFormat;
        bool blnPartyUnderCashInHand;
        int iDefaultBankAccountID;
        public string svno;
        #endregion

        #region Constructor
        public MultiplePaymentView(List<RMSPayment> _entRMSPayments, decimal _dcmGrandAmount, string _NumberFormat, bool _blnPartyUnderCashInHand, int _iDefaultBankAccountID)
        {
            InitializeComponent();
            dcmGrandAmount = _dcmGrandAmount;
            entRMSPayments = _entRMSPayments;
            NumberFormat = _NumberFormat;
            blnPartyUnderCashInHand = _blnPartyUnderCashInHand;
            iDefaultBankAccountID = _iDefaultBankAccountID;
            LoadSettings();
            BindGrid();
            CalcTotals();
        }
        #endregion

        #region Private Methods
        private void LoadSettings()
        {
            colAmount.DefaultCellStyle.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
            lblBillAmount.Format = NumberFormat;
            lblChange.Format = NumberFormat;
            lblPaid.Format = NumberFormat;
        }
        private void CalcTotals()
        {
            lblBillAmount.Value = dcmGrandAmount;
            lblPaid.Value = entRMSPayments.Sum(x => x.Payment).ToDecimal(); 
            lblBalance.Value = lblBillAmount.Value - lblPaid.Value;
        }
        private void BindGrid()
        {
            List<PaymentList> Payments = (from pay in entRMSPayments
                                          select new PaymentList
                                          {
                                              Id = pay.id,
                                              Mode =  pay.isCash == true ? "Cash" : Common.getMasterValueNameFromID((int)pay.InstrumentTypeID),
                                              InstrumentNo = pay.InstrumentNo,
                                              CardType = pay.MVCardTypeID == null ? "" : Common.getMasterValueNameFromID((int)pay.MVCardTypeID),
                                              Payment = pay.Payment,
                                              DeleteSign = " 🗑",
                                          }).ToList();

            dgDetail.AutoGenerateColumns = false; 
            dgDetail.DataSource = null;
            bindPayments.DataSource = null;
            bindPayments.DataSource = Payments;
            dgDetail.DataSource = bindPayments;
            CalcTotals();
        }
        #endregion

        #region Form Events
        private void btnCashPay_Click(object sender, EventArgs e)
        {
            decimal dcTotalPayment = 0, dcBalanceAmount = 0; 
            RMSPayment _cashPayment = new RMSPayment();
            if (entRMSPayments.Count != 0)
            {
                dcTotalPayment = entRMSPayments.Sum(x => x.Payment).ToDecimal();
            }
            if (dcmGrandAmount == dcTotalPayment) { AnimatedMsgBox.Show("No pending payments, Cannot add more payments"); return; }
            else
            {
                dcBalanceAmount = dcmGrandAmount - dcTotalPayment;
            }
            CashPaymentView frm = new CashPaymentView(NumberFormat, dcBalanceAmount, _cashPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _cashPayment.id = (entRMSPayments.Count + 1) * -1;
                entRMSPayments.Add(_cashPayment); 
                lblChange.Value = frm.dcChangeAmount;
                BindGrid();
            }
        }
        private void btnCardPay_Click(object sender, EventArgs e)
        {
            decimal dcTotalPayment = 0, dcBalanceAmount = 0;
            RMSPayment _cardPayment = new RMSPayment();
            _cardPayment.InstrumentTypeID = (int)ENMVInstrumentType.CreditCard;
            _cardPayment.FK_AccountID = iDefaultBankAccountID;
            if (entRMSPayments.Count != 0)
            {
                dcTotalPayment = entRMSPayments.Sum(x => x.Payment).ToDecimal();
            }
            if (dcmGrandAmount == dcTotalPayment) { AnimatedMsgBox.Show("No pending payments, Cannot add more payments"); return; }
            else
            {
                dcBalanceAmount = dcmGrandAmount - dcTotalPayment;
            }
            CardPaymentView frm = new CardPaymentView(NumberFormat, dcBalanceAmount, _cardPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _cardPayment.id = (entRMSPayments.Count + 1) * -1;
                entRMSPayments.Add(_cardPayment);
                BindGrid();
            }
        }
        private void btnEWalletPay_Click(object sender, EventArgs e)
        {
            decimal dcTotalPayment = 0, dcBalanceAmount = 0;
            RMSPayment _ewalletPayment = new RMSPayment();
            _ewalletPayment.InstrumentTypeID = (int)ENMVInstrumentType.EWallet;
            _ewalletPayment.FK_AccountID = iDefaultBankAccountID;
            if (entRMSPayments.Count != 0)
            {
                dcTotalPayment = entRMSPayments.Sum(x => x.Payment).ToDecimal();
            }
            if (dcmGrandAmount == dcTotalPayment) { AnimatedMsgBox.Show("No pending payments, Cannot add more payments"); return; }
            else
            {
                dcBalanceAmount = dcmGrandAmount - dcTotalPayment;
            }
            CardPaymentView frm = new CardPaymentView(NumberFormat, dcBalanceAmount, _ewalletPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _ewalletPayment.id = (entRMSPayments.Count + 1) * -1;
                entRMSPayments.Add(_ewalletPayment);
                BindGrid();
            }
        }
        private void btnOnlineBankingPay_Click(object sender, EventArgs e)
        {
            decimal dcTotalPayment = 0, dcBalanceAmount = 0;
            RMSPayment _onlineBankingPayment = new RMSPayment();
            _onlineBankingPayment.InstrumentTypeID = (int)ENMVInstrumentType.OnlineBanking;
            _onlineBankingPayment.FK_AccountID = iDefaultBankAccountID;
            if (entRMSPayments.Count != 0)
            {
                dcTotalPayment = entRMSPayments.Sum(x => x.Payment).ToDecimal();
            }
            if (dcmGrandAmount == dcTotalPayment) {AnimatedMsgBox.Show("No pending payments, Cannot add more payments"); return; }
            else
            {
                dcBalanceAmount = dcmGrandAmount - dcTotalPayment;
            }
            CardPaymentView frm = new CardPaymentView(NumberFormat, dcBalanceAmount, _onlineBankingPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                _onlineBankingPayment.id = (entRMSPayments.Count + 1) * -1;
                entRMSPayments.Add(_onlineBankingPayment);
                BindGrid();
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (blnPartyUnderCashInHand)
            {
                if (lblBalance.Value > 0)
                {
                    AnimatedMsgBox.Show("Balance is pending");  
                    return;
                }
                else
                {
                    this.DialogResult = DialogResult.OK;
                }
            }
            else
            {
                this.DialogResult = DialogResult.OK;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion

        #region Grid Events
        private void dgDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetail.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                if (dgDetail.CurrentRow.DataBoundItem != null)
                {
                    PaymentList payList = (PaymentList)dgDetail.CurrentRow.DataBoundItem;
                    RMSPayment rmsPayment = entRMSPayments.Where(x => x.id == payList.Id).SingleOrDefault();
                    entRMSPayments.Remove(rmsPayment);
                    BindGrid();  
                    CalcTotals();
                }
            }
        }
        #endregion
    }
}
