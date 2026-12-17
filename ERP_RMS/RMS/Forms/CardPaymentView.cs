using RMS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml.Schema;

namespace RMS.Forms
{
    public partial class CardPaymentView : Form
    {
        RMSPayment entRMSPayment;
        string sNumberFormat;
        public CardPaymentView(string _numberFormat, decimal dcmGrandAmount,RMSPayment _rmsPayment)
        {
            InitializeComponent();
             
            if(_rmsPayment.InstrumentTypeID==(int)ENMVInstrumentType.CreditCard)
            {
                lblhead.Text = "Card Payment";
                btnSelectCardType.Visible = true;
                txtcardNumber.Visible = true;
                lblInstrumentNoCap.Visible = true;
                lblInstrumentNoCap.Text = "Card Number :";
                
            }
            else if(_rmsPayment.InstrumentTypeID == (int)ENMVInstrumentType.EWallet)
            {
                lblhead.Text = "E-Wallet Payment";
                btnSelectCardType.Visible = false;
                txtcardNumber.Visible = true;
                lblInstrumentNoCap.Visible = true;
                lblInstrumentNoCap.Text = "Mobile Number :";
            }
            else if (_rmsPayment.InstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking)
            {
                lblhead.Text = "Online Banking Payment";
                btnSelectCardType.Visible = false;
                txtcardNumber.Visible = true;
                lblInstrumentNoCap.Visible = true;
                lblInstrumentNoCap.Text = "Reference Number :";
            }
            txtcardNumber.Text = _rmsPayment.InstrumentNo == null ? Properties.Settings.Default.defaultcardno : _rmsPayment.InstrumentNo;
            sNumberFormat = _numberFormat;
            lblNetAmount.Format = sNumberFormat;
            txtTendered.Format = sNumberFormat;
            lblBalanceAmount.Format = sNumberFormat;
            entRMSPayment = _rmsPayment;
            lblNetAmount.Value = dcmGrandAmount;
            txtTendered.Value = _rmsPayment.Payment.ToDecimal();
            

            txtpaidfromhotel.Value = Common.getHotelPaidAmount(_rmsPayment.FK_KOTHDRID);
            lblBalanceAmount.Value = lblNetAmount.Value.ToDecimal() - _rmsPayment.Payment.ToDecimal() - txtpaidfromhotel.Value;
            if (_rmsPayment.MVCardTypeID != null)
            {
                btnSelectCardType.Tag = _rmsPayment.MVCardTypeID;
                btnSelectCardType.Text = Common.getMasterValueNameFromID((int)_rmsPayment.MVCardTypeID);
            }
            else
            {
                btnSelectCardType.Tag = Properties.Settings.Default.DefaultCardType;
                btnSelectCardType.Text = Common.getMasterValueNameFromID(Properties.Settings.Default.DefaultCardType);
            }
            if (_rmsPayment.FK_AccountID != null)
            {
                btnSelectBank.Tag = _rmsPayment.FK_AccountID;
                btnSelectBank.Text = Common.getLedgerNameFromID((int)_rmsPayment.FK_AccountID);
            }
            else
            {
                btnSelectBank.Tag = Properties.Settings.Default.DefaultBankAccount;
                btnSelectBank.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultBankAccount);
            }

        }

        private void txtTendered_TextChanged(object sender, EventArgs e)
        {
            lblBalanceAmount.Value = lblNetAmount.Value - (txtTendered.Value + txtpaidfromhotel.Value);

        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (btnSelectCardType.Tag == null && entRMSPayment.InstrumentTypeID==(int)ENMVInstrumentType.CreditCard)
            {
                AnimatedMsgBox.Show("Card Type must be selected!");
                return;
            }
            if (btnSelectBank.Tag == null)
            {
                AnimatedMsgBox.Show("Bank account must be selected!");
                return;
            }
            if (txtcardNumber.Text.Trim()=="" && entRMSPayment.InstrumentTypeID==(int)ENMVInstrumentType.CreditCard)
            {
                AnimatedMsgBox.Show("Card Number can't be blank!");
                txtcardNumber.Focus();
                return;
            }
            if(txtTendered.Value<=0)
            {
                AnimatedMsgBox.Show("Tender Amount can't be blank!");
                txtcardNumber.Focus();
                return;
            }
            if(lblBalanceAmount.Value<0)
            {
                AnimatedMsgBox.Show("Payment can't graiterthan bill balance!");
                txtTendered.Focus();
                return;
            }
            entRMSPayment.InstrumentNo = txtcardNumber.Text;
            entRMSPayment.isCash = false;
            if (entRMSPayment.InstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
            {
                entRMSPayment.MVCardTypeID = btnSelectCardType.Tag.ToString().ToInt32();
            }
            entRMSPayment.Payment = txtTendered.Value;
            entRMSPayment.LocationID = Common.iCurrentBranchID;
            entRMSPayment.LoginUserID = Common.iCurrentUserID;
            entRMSPayment.FK_AccountID = (int)btnSelectBank.Tag;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSelectCardType_Click(object sender, EventArgs e)
        {
            
            string sql = "select id,Name from TB_ADM_MasterValue where FK_MasterTypeID=" + (int)ENMasterTypeT4.CardTypes;
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnSelectCardType.Text = frm.sSelectedName;
                btnSelectCardType.Tag = frm.iSelectedID;
            }
        }
        private void btnSelectBank_Click(object sender, EventArgs e)
        {
            string sql = "select FK_AccountID,Name from TB_ADM_Bank";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnSelectBank.Text = frm.sSelectedName;
                btnSelectBank.Tag = frm.iSelectedID;
            }
        }

        private void lblInstrumentNoCap_Click(object sender, EventArgs e)
        {

        }
    }
}
