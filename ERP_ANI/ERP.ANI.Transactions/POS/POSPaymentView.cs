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
    public partial class POSPaymentView : FormBase
    {
        #region Private Variable
        decimal dcmGrandAmount;
        atACCContextEntities db;
        List<POSPayment> entPOSPayments;
        List<MasterValue> entPaymentModes;
        List<MasterValue> entCardTypes;
        string NumberFormat;
        bool blnPartyUnderCashInHand;
        int iDefaultBankAccountID;
        int iDefaultBankAccountIDOnline;
        public string svno;
        #endregion
        #region Constructor
        public POSPaymentView(string _svno, List<POSPayment> _entPOSPayments,decimal _dcmGrandAmount,string _NumberFormat,bool _blnPartyUnderCashInHand,int _iDefaultBankAccountID, int _iDefaultBankAccountIDOnline)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            svno = _svno;
            dcmGrandAmount = _dcmGrandAmount;
            entPOSPayments = _entPOSPayments;
            NumberFormat = _NumberFormat;
            blnPartyUnderCashInHand = _blnPartyUnderCashInHand;
            iDefaultBankAccountID = _iDefaultBankAccountID;
            iDefaultBankAccountIDOnline = _iDefaultBankAccountIDOnline;
            LoadSettings();
            PopulateEntities();
            PopulatePaymentModes();
            BindGrid();
            CalcTotals();
        }
        #endregion
        #region private Methods
        private void LoadSettings()
        {
            colAmount.DefaultCellStyle.Format = NumberFormat;
            lblBalance.Format = NumberFormat;
            lblBillAmount.Format = NumberFormat;
            lblChange.Format = NumberFormat;
            lblPaid.Format = NumberFormat;
        }
        private void PopulateEntities()
        {
            List<int> excludeModes = new List<int>();
            excludeModes.Add((int)ENMVInstrumentType.DD);
            //excludeModes.Add((int)ENMVInstrumentType.OnlineBanking);
            //excludeModes.Add((int)ENMVInstrumentType.EWallet);
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).ToList();
            if (blnPartyUnderCashInHand)
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                    && (!excludeModes.Contains(x.id))
                    ).ToList();
            }
            else
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType).ToList();
            }
        }
        private void CalcTotals()
        {
            lblBillAmount.Value = dcmGrandAmount;
            lblPaid.Value= entPOSPayments.Sum(x => x.Payment).ToDecimal();
            lblBalance.Value = lblBillAmount.Value - lblPaid.Value;
        }
        private void PopulatePaymentModes()
        { 
            MasterValue mvCash = new MasterValue();
			mvCash.Name = mvCash.Description = MessageKeys.MsgCash;
            mvCash.id = 0;
            AddPaymentMode(mvCash);
            foreach (MasterValue mv in entPaymentModes)
            {
                AddPaymentMode(mv);
            }
        }
        private void AddCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment = new POSPayment();
            payment.id = (entPOSPayments.Count + 1) * -1;
            payment.isCash = true;
            payment.Payment = dcmPaidAmount;
            entPOSPayments.Add(payment);
        }
        private void AddOtherPayment(int? iPaymentTerminalID, decimal dcmPaidAmount,ENMVInstrumentType instrumentType,int? iCardType,string sInstrumentNo,DateTime? instrumentDate,Int16? blnInstrumentStatus,string MerchantTransactionID,string acquirementId,string issuingBankName,int iBankAccountID)
        {
            POSPayment payment = new POSPayment();
            payment.id = (entPOSPayments.Count + 1) * -1;
            payment.isCash = false;
            payment.Payment = dcmPaidAmount;
            payment.FK_MVInstrumentTypeID = (int)instrumentType;
            payment.InstrumentNo = sInstrumentNo;
            payment.InstrumentDate = instrumentDate;
            payment.InstrumentStatus = blnInstrumentStatus;
            payment.FK_PaymentTerminalID = iPaymentTerminalID;
            payment.acquirementId = acquirementId;
            payment.MerchantTransactionID = MerchantTransactionID;
            payment.issuingBankName = issuingBankName;
            payment.FK_AccountID = iBankAccountID;
            entPOSPayments.Add(payment);
        }
        private void UpdateCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment=entPOSPayments.Where(x => x.FK_MVInstrumentTypeID == null).SingleOrDefault();
            decimal dcmCurrent = payment.Payment.ToDecimal();
            payment.Payment = dcmCurrent + dcmPaidAmount;
        }
        private void AddPaymentMode(MasterValue mv)
        {
            atPOSButton btnMode = new atPOSButton();
            switch (mv.id)
            {
                case 0: // Cash
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 1]";
                    break;
                case (int)ENMVInstrumentType.Cheque:
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 2]";
                    break;
                case (int)ENMVInstrumentType.CreditCard:
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 3]";
                    break;
                case (int)ENMVInstrumentType.DD:
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 4]";
                    break;
                case (int)ENMVInstrumentType.OnlineBanking:
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 5]";
                    break;
                case (int)ENMVInstrumentType.EWallet:
                    btnMode.Text = mv.Description + "\n [ALT + Numpad 6]";
                    break;
            }
            btnMode.Size = new Size(150, 50);
            btnMode.FlatStyle = FlatStyle.Flat;
            btnMode.FlatAppearance.BorderSize = 0;
            btnMode.ForeColor = Color.Black;
            btnMode.BackColor = SystemColors.ButtonShadow;
            btnMode.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnMode.Tag = mv;
            btnMode.Click += (sndd, ee) =>
            {
                if (lblBalance.Value == 0) 
                {
                    atMessageBox.Show("Transaction amount has already been paid in full.");
                    return;
                }
                MasterValue __selectedMode = (MasterValue)btnMode.Tag;
                switch (__selectedMode.id)
                {
                    case 0: // Cash
                        CashPay();
                        break;
                    case (int)ENMVInstrumentType.Cheque:
                        OtherPay(ENMVInstrumentType.Cheque);
                        break;
                    case (int)ENMVInstrumentType.CreditCard:
                        OtherPay(ENMVInstrumentType.CreditCard);
                        break;
                    case (int)ENMVInstrumentType.DD:
                        OtherPay(ENMVInstrumentType.DD);
                        break;
                    case (int)ENMVInstrumentType.OnlineBanking:
                        OtherPay(ENMVInstrumentType.OnlineBanking);
                        break;
                    case (int)ENMVInstrumentType.EWallet:
                        OtherPay(ENMVInstrumentType.EWallet);
                        break;
                }


            };
            flowModes.Controls.Add(btnMode);
        }
        private void BindGrid()
        {
            List<PaymentList> Payments = (from pay in entPOSPayments
                            join modes in entPaymentModes on pay.FK_MVInstrumentTypeID equals modes.id into modeGrp
                            from modlef in modeGrp.DefaultIfEmpty()
                            join cardType in entCardTypes on pay.FK_MVCardType equals cardType.id into cardGrp
                            from card in cardGrp.DefaultIfEmpty()
                            select new PaymentList
                            {
                                Id=pay.id,
                                Mode = modlef== null ? MessageKeys.MsgCash : modlef.Name,
                                InstrumentNo = pay.InstrumentNo,
                                CardType = card == null ? "" : card.Name,
                                Amount=pay.Payment
                            }).ToList();
            dgDetail.AutoGenerateColumns = false;
            dgDetail.DataSource = null;
            bs.DataSource = null;
            bs.DataSource = Payments;
            dgDetail.DataSource = bs;
        }
        #endregion
        #region ModeButton Methods
        private void CashPay()
        {
            POSPayment entcashPay = entPOSPayments.Where(x => x.isCash == true).FirstOrDefault();
            decimal dcmPaid=0;
            if (entcashPay != null)
            {
                dcmPaid = entcashPay.Payment.ToDecimal();
            }
            PaymentDenominations frm = new PaymentDenominations(lblBalance.Value, NumberFormat, dcmPaid);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTendered == 0) { return; }
              //  if (!blnPartyUnderCashInHand) commented by lenin for paid cash first for calculation
               // {
                    if (entPOSPayments.Where(x => x.FK_MVInstrumentTypeID == null).Any())
                    {
                        UpdateCashPayment(frm.dcmTendered);
                    }
                    else
                    {
                        AddCashPayment(frm.dcmTendered);
                    }
                // }
                BindGrid();
                lblChange.Value = frm.dcmChange;
                CalcTotals();
            }
        }
        private void OtherPay(ENMVInstrumentType instrumentType)
        {
            POSPayment _posPayment = entPOSPayments.Where(x => x.FK_MVInstrumentTypeID == (int)instrumentType).FirstOrDefault();
            CardPaymentView frm = new CardPaymentView(svno,lblBalance.Value, NumberFormat, instrumentType, _posPayment, instrumentType == ENMVInstrumentType.OnlineBanking ? iDefaultBankAccountIDOnline : iDefaultBankAccountID);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTenderAmount == 0) { return; }
                AddOtherPayment(frm.iPayTerminalID, frm.dcmTenderAmount, instrumentType, frm.iCardTypeID, frm.sInstrumentNo, frm.dtInstrument, frm.iInstrumentStatus,frm.sTransactionID,frm.acquirementId,frm.sIssueingBankName,frm.iSelectedBankAccountID);
                BindGrid();
                CalcTotals();
            }
            
        }
        #endregion
        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (blnPartyUnderCashInHand)
            {
                POSPayment _cashPayment = entPOSPayments.Where(x => x.isCash == true).SingleOrDefault();
                if (_cashPayment != null && lblBalance.Value > 0)
                {
                    atMessageBox.Show(MessageKeys.MsgBalanceIsPending);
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
        private void POSPaymentView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt)
            {
                switch (e.KeyCode)
                {
                    case Keys.NumPad1:
                        CashPay();
                        break;
                    case Keys.NumPad2:
                        OtherPay(ENMVInstrumentType.Cheque);
                        break;
                    case Keys.NumPad3:
                        OtherPay(ENMVInstrumentType.CreditCard);
                        break;
                    case  Keys.NumPad4:
                        OtherPay(ENMVInstrumentType.DD);
                        break;
                    case Keys.NumPad5:
                        OtherPay(ENMVInstrumentType.OnlineBanking);
                        break;
                    case Keys.NumPad6:
                        OtherPay(ENMVInstrumentType.EWallet);
                        break;
                }
                return;
            }
            switch (e.KeyCode)
            {
                case Keys.F12:
                    btnOK_Click(sender, e);
                    break;
                case Keys.Escape:
                    btnCancel_Click(sender, e);
                    break;
            }
        }
        #endregion

        private void dgDetail_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
           
        }

        private void dgDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetail.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                if (dgDetail.CurrentRow.DataBoundItem != null)
                {
                    PaymentList payList =(PaymentList)dgDetail.CurrentRow.DataBoundItem;
                    POSPayment posPayment= entPOSPayments.Where(x => x.id == payList.Id).SingleOrDefault();
                    entPOSPayments.Remove(posPayment);
                    BindGrid();
                    CalcTotals();
                }
            }

        }
    }
}
