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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using System.Data.SqlClient;
using atACC.CRM.Masters.Classes;

namespace atACC.CRM.Masters
{
    public partial class frmDefaultSettings : DialogBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        GetAccounts getAccc;
        List<AccountLedger> entCashAccounts;
        List<AccountLedger> entBankAccounts;
        List<MasterValue> entCardTypes;
        DefaultSettings entDefaultSettings;
        #endregion

        #region Constructor
        public frmDefaultSettings()
        {
            InitializeComponent();
        }
        #endregion

        #region Populate Events
        private void PopulateCashAndBankAccounts()
        {
            entCashAccounts = getAccc.GetAccountLedgers(27);
            objLib.fnFillCombo(ref cmbCash, entCashAccounts, "LedgerName", "id");

            entBankAccounts = getAccc.GetAccountLedgers(26);
            objLib.fnFillCombo(ref cmbCreditCard, entBankAccounts, "LedgerName", "id"); cmbCreditCard.SelectedIndex = -1;
            objLib.fnFillCombo(ref cmbCheque, entBankAccounts, "LedgerName", "id"); cmbCheque.SelectedIndex = -1;
            objLib.fnFillCombo(ref cmbDD, entBankAccounts, "LedgerName", "id"); cmbDD.SelectedIndex = -1;
            objLib.fnFillCombo(ref cmbOnlineBanking, entBankAccounts, "LedgerName", "id"); cmbOnlineBanking.SelectedIndex = -1;
            objLib.fnFillCombo(ref cmbEWallet, entBankAccounts, "LedgerName", "id"); cmbEWallet.SelectedIndex = -1;
        }
        private void PopulateCardType()
        {
            entCardTypes = dbCRM.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).ToList();
            objLib.fnFillCombo(ref cmbCreditCardType, entCardTypes, "Description", "id"); 
        }
        private void PopulateWarrantyType()
        {
            var items = new[] {
                      new { Text = "Day", Value = 1 },
                      new { Text = "Month", Value = 2 },
                      new { Text = "Year", Value = 3 },
            };
            cmbWarrantyType.DisplayMember = "Text";
            cmbWarrantyType.ValueMember = "Value";
            cmbWarrantyType.DataSource = items; 
        }
        private void LoadData()
        {
            entDefaultSettings = dbCRM.DefaultSettings.Where(x => x.id == 1).SingleOrDefault();
            if (entDefaultSettings != null)
            {
                if (entDefaultSettings.CashAccount != null)
                    cmbCash.SelectedValue = entDefaultSettings.CashAccount;
                if (entDefaultSettings.CardAccount != null)
                    cmbCreditCard.SelectedValue = entDefaultSettings.CardAccount;
                if (entDefaultSettings.ChequeAccount != null)
                    cmbCheque.SelectedValue = entDefaultSettings.ChequeAccount;
                if (entDefaultSettings.DD != null)
                    cmbDD.SelectedValue = entDefaultSettings.DD;
                if (entDefaultSettings.OnlineBanking != null)
                    cmbOnlineBanking.SelectedValue = entDefaultSettings.OnlineBanking;
                if (entDefaultSettings.EWallet != null)
                    cmbEWallet.SelectedValue = entDefaultSettings.EWallet;
                if (entDefaultSettings.CardType != null)
                    cmbCreditCardType.SelectedValue = entDefaultSettings.CardType;
                if (entDefaultSettings.WarrantyPeriod != null)
                    txtWarrantyPeriod.Value = entDefaultSettings.WarrantyPeriod.ToInt32();
                if (entDefaultSettings.PeriodType != null)
                    cmbWarrantyType.SelectedValue = entDefaultSettings.PeriodType.ToInt32();
                if (entDefaultSettings.StartTokeNumber != null)
                    txtTokenNumber.Value = entDefaultSettings.StartTokeNumber.ToInt32();
                if (entDefaultSettings.ResetOnAfterDays != null)
                    txtTokenResetAfter.Value = entDefaultSettings.ResetOnAfterDays.ToInt32();
            }
            else
            {
                cmbCash.SelectedIndex = -1;
                cmbCreditCard.SelectedIndex = -1;
                cmbCheque.SelectedIndex = -1;
                cmbDD.SelectedIndex = -1;
                cmbOnlineBanking.SelectedIndex = -1;
                cmbEWallet.SelectedIndex = -1;
                cmbCreditCardType.SelectedIndex = -1;
                txtWarrantyPeriod.Value = 0;
                cmbWarrantyType.SelectedIndex = -1;
                txtTokenNumber.Value = 0;
                txtTokenResetAfter.Value = 0;
            }
        }
        #endregion

        #region Framework Events
        private void frmDefaultSettings_atInitialise()
        {
            try
            {
                objLib = new CommonLibClasses();
                dbCRM = atContext3.CreateContext();
                getAccc = new GetAccounts();
                MaximizeButton.Visible = MinimizeButton.Visible = false;
                PopulateCashAndBankAccounts();
                PopulateCardType();
                PopulateWarrantyType();
                LoadData();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private bool frmDefaultSettings_atValidate(object source)
        {
            try
            {
                if (cmbCash.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbCash, MessageKeys.MsgCashAccountMustBeSelected);
                    cmbCash.Focus();
                    return false;
                }
                if (cmbCreditCard.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbCreditCard, MessageKeys.MsgBankAccount + " " + MessageKeys.MsgMustbeSelected);
                    cmbCreditCard.Focus();
                    return false;
                }
                if (cmbCheque.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbCheque, MessageKeys.MsgBankAccount + " " + MessageKeys.MsgMustbeSelected);
                    cmbCheque.Focus();
                    return false;
                }
                if (cmbDD.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDD, MessageKeys.MsgBankAccount + " " + MessageKeys.MsgMustbeSelected);
                    cmbDD.Focus();
                    return false;
                }
                if (cmbOnlineBanking.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbOnlineBanking, MessageKeys.MsgBankAccount + " " + MessageKeys.MsgMustbeSelected);
                    cmbOnlineBanking.Focus();
                    return false;
                }
                if (cmbEWallet.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbEWallet, MessageKeys.MsgBankAccount + " " + MessageKeys.MsgMustbeSelected);
                    cmbEWallet.Focus();
                    return false;
                }
                if (cmbCreditCardType.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbCreditCardType, MessageKeys.MsgCreditCardNumberMustBeSelected);
                    cmbCreditCardType.Focus();
                    return false;
                }
                if (txtTokenNumber.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtTokenNumber, MessageKeys.MsgTokenNumberMustBeEntered);
                    txtTokenNumber.Focus();
                    return false;
                }
                if (txtTokenNumber.Value == 0)
                {
                    errProvider.SetError(txtTokenNumber, MessageKeys.MsgValueMustBeGreaterThanZero);
                    txtTokenNumber.Focus();
                    return false;
                }
                if (txtTokenResetAfter.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtTokenResetAfter, MessageKeys.MsgValueMustBeEntered);
                    txtTokenResetAfter.Focus();
                    return false;
                }
                if (txtTokenResetAfter.Value == 0)
                {
                    errProvider.SetError(txtTokenResetAfter, MessageKeys.MsgValueMustBeGreaterThanZero);
                    txtTokenResetAfter.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmDefaultSettings_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                entDefaultSettings.CashAccount = cmbCash.SelectedValue.ToInt32();
                entDefaultSettings.CardAccount = cmbCreditCard.SelectedValue.ToInt32();
                entDefaultSettings.ChequeAccount = cmbCheque.SelectedValue.ToInt32();
                entDefaultSettings.DD = cmbDD.SelectedValue.ToInt32();
                entDefaultSettings.OnlineBanking = cmbOnlineBanking.SelectedValue.ToInt32();
                entDefaultSettings.EWallet = cmbEWallet.SelectedValue.ToInt32();
                entDefaultSettings.CardType = cmbCreditCardType.SelectedValue.ToInt32();
                entDefaultSettings.WarrantyPeriod = txtWarrantyPeriod.Value.ToInt32();
                entDefaultSettings.PeriodType = Convert.ToByte(cmbWarrantyType.SelectedValue);
                entDefaultSettings.StartTokeNumber = txtTokenNumber.Value.ToInt32();
                entDefaultSettings.ResetOnAfterDays = Convert.ToByte(txtTokenResetAfter.Value);
                dbCRM.ObjectStateManager.ChangeObjectState(entDefaultSettings, EntityState.Modified);
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
                return false;
            }
        }
        private void frmDefaultSettings_atCancelClick(object source, CancelClickEventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
