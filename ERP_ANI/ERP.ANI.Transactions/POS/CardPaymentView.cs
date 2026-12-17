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
    public partial class CardPaymentView : FormBase
    {
        #region Private Variable
        string NumberFormat;
        ENMVInstrumentType instrumentType;
        #endregion
        #region Public Properties
        public decimal dcmTenderAmount { get; set; }
        public int? iCardTypeID { get; set; }
        public string sInstrumentNo { get; set; }
        public DateTime? dtInstrument { get; set; }
        public Int16? iInstrumentStatus  { get; set; }
        public string sTransactionID = "";
        public int? iPayTerminalID { get; set; }
        public int iSelectedBankAccountID { get; set; }
        public bool blnDisablePrint { get; set; }
        atACCContextEntities db;
        string svno = "";
        public string sIssueingBankName;
        public string acquirementId;
        ANIHelper _anihelper;
        private int iDefaultBankAccountID;
        #endregion
        #region Constructor
        public CardPaymentView(string _svno,decimal _dcmNetAmount, string _NumberFormat,ENMVInstrumentType _instrumentType,POSPayment _posPayment,int _iDefaultBankAccountID)
        {
            InitializeComponent();
            svno = _svno;
            db =atContext.CreateContext();
            _anihelper = new ANIHelper();
            iDefaultBankAccountID = _iDefaultBankAccountID;
            NumberFormat = _NumberFormat;
            LoadSettings();
            if (_posPayment != null)
            {
                dcmTenderAmount = _posPayment.Payment.ToDecimal();
                txtInstrumentNo.Text = _posPayment.InstrumentNo;
                MasterValue mvCardType = db.MasterValues.Where(x => x.id == _posPayment.FK_MVCardType).SingleOrDefault();
                if (mvCardType != null)
                {
                    btnSelectCardType.Text = mvCardType.Name;
                    btnSelectCardType.Tag = _posPayment.FK_MVCardType;
                }
                dtInstrumentDate.Value = _posPayment.InstrumentDate.ToDateTime();
                chkInstrumentStatus.Checked = _posPayment.InstrumentStatus==1?true:false;
                iPayTerminalID = _posPayment.FK_PaymentTerminalID;
                sIssueingBankName = _posPayment.issuingBankName == null ? "" : _posPayment.issuingBankName;
                acquirementId = _posPayment.acquirementId == null ? "" : _posPayment.acquirementId;
                btnSelectBank.Tag = _posPayment.FK_AccountID==null? iDefaultBankAccountID: _posPayment.FK_AccountID;
                btnSelectBank.Text = _anihelper.getLedNameFromAccountID(btnSelectBank.Tag.ToString().ToInt32());
            }
            else
            {
                btnSelectBank.Tag = iDefaultBankAccountID;
                btnSelectBank.Text = _anihelper.getLedNameFromAccountID(iDefaultBankAccountID);
                dcmTenderAmount = _dcmNetAmount;
                btnSelectCardType.Tag = null;
                btnSelectCardType.Text = MessageKeys.MsgSelectCardType;
                chkInstrumentStatus.Checked = false;
                txtInstrumentNo.Text = "";
                iPayTerminalID = null;
                if (GlobalFunctions.blnPaymentTerminal && Properties.Settings.Default.DefaultTerminalID != 0)
                {
                    iPayTerminalID = Properties.Settings.Default.DefaultTerminalID;
                }
                if(Properties.Settings.Default.DefaultCardTypeID!=0)
                {
                    MasterValue mvCardType = db.MasterValues.Where(x => x.id == Properties.Settings.Default.DefaultCardTypeID).SingleOrDefault();
                    if (mvCardType != null)
                    {
                        btnSelectCardType.Text = mvCardType.Name;
                        btnSelectCardType.Tag = mvCardType.id;
                    }
                }
                sIssueingBankName = "";
                acquirementId = "";
            }
            
            txtissueingBank.Text = sIssueingBankName;
            lblNetAmount.Value = _dcmNetAmount;
            txtTendered.Value = dcmTenderAmount;
            
            instrumentType = _instrumentType;
            
            txtInstrumentNo.Focus();
            numkeypad.QtyButton.Enabled = false;
            numkeypad.RateButton.Enabled = false;
            btnPaymentTerminal.Visible = GlobalFunctions.blnPaymentTerminal;
            btnRequestPayment.Visible = GlobalFunctions.blnPaymentTerminal;
            btnVerifyPayment.Visible = GlobalFunctions.blnPaymentTerminal;
            if (iPayTerminalID != null)
            {
                PaymentTerminal _terminal = db.PaymentTerminals.Where(x => x.id == iPayTerminalID).SingleOrDefault();
                if(_terminal!=null)
                {
                    btnPaymentTerminal.Tag = _terminal.id;
                    btnPaymentTerminal.Text = _terminal.Name;
                    btnPaymentTerminal.Refresh();
                }
            }
            
            
        }
        #endregion
        #region Private Methods
        private void LoadSettings()
        {
            txtTendered.Format = NumberFormat;
            lblBalanceAmount.Format = NumberFormat;
            switch (instrumentType)
            {
                case ENMVInstrumentType.Cheque:
                    this.Text = MessageKeys.MsgChequePayment;
                    lblInstrumentNoCap.Text = MessageKeys.MsgChequeNumber;
                    lblInstrumentNoCap.Visible = true;
                    txtInstrumentNo.Visible = true;
                    lblInstrumentDateCap.Text = MessageKeys.MsgChequeDate;
                    lblInstrumentDateCap.Visible = lblColon2.Visible = true;
                    dtInstrumentDate.Visible = true;
                    chkInstrumentStatus.Text = MessageKeys.MsgCleared;
                    chkInstrumentStatus.Visible = true;
                    btnSelectCardType.Visible = false;
                    break;
                case ENMVInstrumentType.CreditCard:
                    this.Text = MessageKeys.MsgCreditCardPayment;
                     lblInstrumentNoCap.Text = MessageKeys.MsgCardNumber;
                    lblInstrumentNoCap.Visible = true;
                    txtInstrumentNo.Visible = true;
                    dtInstrumentDate.Visible = false;
                    lblInstrumentDateCap.Visible = lblColon2.Visible = false;
                    chkInstrumentStatus.Visible = false;
                    btnSelectCardType.Visible = true;
                    break;
                case ENMVInstrumentType.DD:
                    this.Text = MessageKeys.MsgDDPayment;
                    lblInstrumentNoCap.Text = MessageKeys.MsgDDNumber;
                    lblInstrumentNoCap.Visible = true;
                    txtInstrumentNo.Visible = true;
                    lblInstrumentDateCap.Text = MessageKeys.MsgDDDate;
                    dtInstrumentDate.Visible = true;
                    lblInstrumentDateCap.Visible = lblColon2.Visible = true;
                    chkInstrumentStatus.Visible = false;
                    btnSelectCardType.Visible = false;
                    break;
                case ENMVInstrumentType.OnlineBanking:
                    this.Text = MessageKeys.MsgOnlinePayment;
                    lblInstrumentNoCap.Text = MessageKeys.MsgInstrumentNumber;
                    lblInstrumentNoCap.Visible = true;
                    txtInstrumentNo.Visible = true;
                    dtInstrumentDate.Visible = false;
                    lblInstrumentDateCap.Visible = lblColon2.Visible =false;
                    chkInstrumentStatus.Visible = false;
                    btnSelectCardType.Visible = false;
                    break;
                case ENMVInstrumentType.EWallet:
                    this.Text = MessageKeys.MsgPaytmPayment;
                    lblInstrumentNoCap.Text = MessageKeys.MsgMobileNumber;
                    lblInstrumentNoCap.Visible = true;
                    txtInstrumentNo.Visible = true;
                    dtInstrumentDate.Visible = false;
                    lblInstrumentDateCap.Visible = lblColon2.Visible = false;
                    chkInstrumentStatus.Visible =false;
                    btnSelectCardType.Visible = false;
                    break;
            }
            lblHeader.Text = this.Text;
        }
        #endregion
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (txtTendered.Value > lblNetAmount.Value)
            {
                atMessageBox.Show(MessageKeys.MsgAmountCannotBeGreaterThanNetAmount);
                return;
            }
            if (btnPaymentTerminal.Tag != null && btnPaymentTerminal.Tag.ToString() != "")
            {
                iPayTerminalID = btnPaymentTerminal.Tag.ToString().ToInt32();
            }
            sIssueingBankName = txtissueingBank.Text;
            switch (instrumentType)
            {
                case ENMVInstrumentType.Cheque:
                    if (txtInstrumentNo.Text.Trim() == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgChequeNumberMustBeEntered);
                        txtInstrumentNo.Focus();
                        return;
                    }
                    dcmTenderAmount = txtTendered.Value;
                    dtInstrument = dtInstrumentDate.Value;
                    sInstrumentNo = txtInstrumentNo.Text;
                    iInstrumentStatus = (Int16)(chkInstrumentStatus.Checked?1:0);
                    iCardTypeID = null;
                    iSelectedBankAccountID = btnSelectBank.Tag.ToString().ToInt32();
                    break;
                case ENMVInstrumentType.CreditCard:
                    if (btnSelectCardType.Tag == null) { MessageBox.Show(MessageKeys.MsgCardTypeMustBeSelected, MessageKeys.MsgApplicationName); return; }
                    if (!GlobalFunctions.blnCreditCardNumberNotMandatory)
                    {
                        if (txtInstrumentNo.Text.Trim() == "")
                        {
                            atMessageBox.Show(MessageKeys.MsgCreditCardNumberMustBeEntered);
                            txtInstrumentNo.Focus();
                            return;
                        }
                    }
                    dcmTenderAmount = txtTendered.Value;
                    dtInstrument = null;
                    sInstrumentNo = txtInstrumentNo.Text;
                    iInstrumentStatus = null;
                    iCardTypeID = btnSelectCardType.Tag.ToInt32();
                    iSelectedBankAccountID = btnSelectBank.Tag.ToString().ToInt32();
                    break;
                case ENMVInstrumentType.DD:
                    if (txtInstrumentNo.Text.Trim() == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgDDNumberMustBeEntered);
                        txtInstrumentNo.Focus();
                        return;
                    }
                    dcmTenderAmount = txtTendered.Value;
                    dtInstrument = dtInstrumentDate.Value;
                    sInstrumentNo = txtInstrumentNo.Text;
                    iInstrumentStatus = null;
                    iCardTypeID = null;
                    iSelectedBankAccountID = btnSelectBank.Tag.ToString().ToInt32();
                    break;
                case ENMVInstrumentType.OnlineBanking:
                    if (txtInstrumentNo.Text.Trim() == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgInstrumentNumberMustBeEntered);
                        txtInstrumentNo.Focus();
                        return;
                    }
                    dcmTenderAmount = txtTendered.Value;
                    dtInstrument = null;
                    sInstrumentNo = txtInstrumentNo.Text;
                    iInstrumentStatus = null;
                    iCardTypeID = null;
                    iSelectedBankAccountID = btnSelectBank.Tag.ToString().ToInt32();
                    break;
                case ENMVInstrumentType.EWallet:
                    if (txtInstrumentNo.Text.Trim() == "")
                    {
                        atMessageBox.Show(MessageKeys.MsgMobileNumberMustBeEntered);
                        txtInstrumentNo.Focus();
                        return;
                    }
                    dcmTenderAmount = txtTendered.Value;
                    dtInstrument = null;
                    sInstrumentNo = txtInstrumentNo.Text;
                    iInstrumentStatus = null;
                    iCardTypeID = null;
                    iSelectedBankAccountID = btnSelectBank.Tag.ToString().ToInt32();
                    break;
            }
           this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void CardPaymentView_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F8:
                    btnOK_Click(sender, e);
                    break;
                case Keys.F12:
                    btnOK_Click(sender, e);
                    break;
                case Keys.F5:
                    btnSelectCardType_Click(sender, e);
                    break;
                case Keys.Escape:
                    btnCancel_Click(sender, e);
                    break;
                case Keys.PageDown:
                    blnDisablePrint = true;
                    btnOK_Click(sender, e);
                    break;
            }
        }
        private void btnSelectCardType_Click(object sender, EventArgs e)
        {
            SelectCardView card = new SelectCardView();
            if (card.ShowDialog() == DialogResult.OK)
            {
                if (card.SelectedID != null)
                {
                    btnSelectCardType.Text = card.sCardName;
                    btnSelectCardType.Tag = card.SelectedID;
                    btnSelectCardType.Refresh();
                    Properties.Settings.Default.DefaultCardTypeID= card.SelectedID.ToInt32();
                }
                else
                {
                    btnSelectCardType.Text = "Select Card Type";
                    btnSelectCardType.Refresh();
                    btnSelectCardType.Tag = null;
                    Properties.Settings.Default.DefaultCardTypeID = 0;
                }
            }
            else 
            {
                btnSelectCardType.Text = "Select Card Type";
                btnSelectCardType.Tag = null;
                btnSelectCardType.Refresh();
                Properties.Settings.Default.DefaultCardTypeID = 0;
            }
            Properties.Settings.Default.Save();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTendered.Value = 0;
            lblBalanceAmount.Value = 0;
            txtInstrumentNo.Text = "";
            txtissueingBank.Text = "";
            lblstatus.Text = "";
            txtTendered.Focus();
        }
        private void txtTendered_TextChanged(object sender, EventArgs e)
        {
            decimal _dcmChange = lblNetAmount.Value - txtTendered.Value;
            lblBalanceAmount.Value = _dcmChange;
        }

        private void btnPaymentTerminal_Click(object sender, EventArgs e)
        {
            SelectPayTerminalView terminal = new SelectPayTerminalView();
            if (terminal.ShowDialog() == DialogResult.OK)
            {
                if (terminal.SelectedID != null)
                {
                    btnPaymentTerminal.Text = terminal.SelectedName;
                    btnPaymentTerminal.Tag = terminal.SelectedID;
                    btnPaymentTerminal.Refresh();
                    Properties.Settings.Default.DefaultTerminalID= terminal.SelectedID.ToInt32();
                }
                else
                {
                    btnPaymentTerminal.Text = "Select Terminal";
                    btnPaymentTerminal.Tag = null;
                    btnPaymentTerminal.Refresh();
                    Properties.Settings.Default.DefaultTerminalID = 0;
                }
            }
            else
            {
                btnPaymentTerminal.Text = "Select Terminal";
                btnPaymentTerminal.Tag = null;
                btnPaymentTerminal.Refresh();
                Properties.Settings.Default.DefaultTerminalID = 0;
            }
            Properties.Settings.Default.Save();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            TerminalHelper _terminalHelper = new TerminalHelper();
            PaymentResponse _verifyPaymentResponse = _terminalHelper.PaymentVerify(iPayTerminalID, sTransactionID, svno);
            if (_verifyPaymentResponse.resultCode == "F")
            {
                lblstatus.Text = _verifyPaymentResponse.resultMsg;
            }
            else
            {
                lblstatus.Text = _verifyPaymentResponse.resultMsg;
                txtissueingBank.Text = _verifyPaymentResponse.issuingBankName;
                txtInstrumentNo.Text = _verifyPaymentResponse.issuerMaskCardNo;
                acquirementId = _verifyPaymentResponse.acquirementId;
                
            }
        }
        private void btnRequestPayment_Click(object sender, EventArgs e)
        {
            sTransactionID = DateTime.Now.Ticks.ToString();
            TerminalHelper _terminalHelper = new TerminalHelper();
            PaymentResponse _response = _terminalHelper.PaymentRequest(iPayTerminalID, sTransactionID, svno, txtTendered.Value.ToString("0.00").ToDecimal());
            if (_response.resultCode == "F")
            {
                lblstatus.Text= _response.resultMsg;
            }
            else
            {
                lblstatus.Text = _response.resultMsg;
            }
        }

        private void btnSelectBank_Click(object sender, EventArgs e)
        {
            SelectBankView bank = new SelectBankView();
            if (bank.ShowDialog() == DialogResult.OK)
            {
                if (bank.SelectedID != null)
                {
                    btnSelectBank.Text = bank.sLedgerName;
                    btnSelectBank.Tag = bank.SelectedID;
                    btnSelectBank.Refresh();
                }
                else
                {
                    btnSelectBank.Tag = iDefaultBankAccountID;
                    btnSelectBank.Text = _anihelper.getLedNameFromAccountID(iDefaultBankAccountID);
                    btnSelectBank.Refresh();
                }
            }
            else
            {
                btnSelectBank.Tag = iDefaultBankAccountID;
                btnSelectBank.Text = _anihelper.getLedNameFromAccountID(iDefaultBankAccountID);
                btnSelectBank.Refresh();
            }
            Properties.Settings.Default.Save();
        }
    }
}
