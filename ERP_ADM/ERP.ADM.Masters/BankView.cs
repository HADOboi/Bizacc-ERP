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
namespace atACC.ADM.Masters
{
    public partial class BankView : SearchFormBase2
    {
        #region Constructor
        public BankView()
        {
            InitializeComponent();
            iContextID = 39;
        }
        public BankView(bool _blnFromOtherForm)
        {
            blnFromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 39;
        }
        #endregion

        #region Public Properties
        public Bank CurrentBank { get; set; }
        #endregion

        #region Private Variables
        Bank m_Bank;
        List<Bank> m_Banks;
        BankDTL m_BankDTL;
        AccountLedger Ledger;
        List<CurrencyClass> entCurrencys;
        ANIHelper aniHelper;
        atACCContextEntities db;
        ToolTip tooltip;
        string m_NumberFormat;
        bool blnFromOtherForm = false;
        bool onLoad = true;
        #endregion

        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Bank, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulatBanks()
        {
            try
            {
                m_Banks = db.Banks
                .Where(x=>(GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x=>x.Name)
                .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCountry()
        {
            try
            {
                entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).OrderBy(x=>x.CurrencyName).ToList();
                CmbCurrency.DisplayMember = "CurrencyName";
                CmbCurrency.ValueMember = "Id";
                CmbCurrency.DataSource = entCurrencys;
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableMultiCurrency()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                {
                    CmbCurrency.Visible = false;
                    txtExRate.Visible = false;
                    lblCurrency.Visible = false;
                    lblExRate.Visible = false;
                    lblMandatory4.Visible = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectCompanyCurrencyExRate()
        {
            try
            {
                if (CmbCurrency.SelectedValue.ToString2().ToInt32() == GlobalFunctions.CompanyCurrencyID)
                {
                    txtExRate.Enabled = false;
                    return;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtBankName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(CmbCurrency, MessageKeys.MsgChooseCurrency);
                tooltip.SetToolTip(txtExRate, MessageKeys.MsgEnterExchangeRate);
                tooltip.SetToolTip(chkMerchantAccount, MessageKeys.MsgEnableToAddThisAccountAsMerchantAccount);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtAddress1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAddress2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAddress3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(txtBranchCode, MessageKeys.MsgEnterBranchCode);
                if (lblSWIFTCode.Text != MessageKeys.MsgIFSCCode)
                {
                    tooltip.SetToolTip(txtSWIFTCode, MessageKeys.MsgEnterSWIFTCode);
                }
                else
                {
                    tooltip.SetToolTip(txtSWIFTCode, MessageKeys.MsgEnterIFSCCode);
                }
                tooltip.SetToolTip(txtMICR, MessageKeys.MsgEnterMICRCode);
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
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtExRate.Format = m_NumberFormat;
                lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
                txtAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {

                    Bank Bank = db.Banks.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (Bank != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(Bank.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtBankName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAccount.Text = txtBankName.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (CmbCurrency.SelectedValue != null)
                {
                    int iCurrencyID = CmbCurrency.SelectedValue.ToString2().ToInt32();
                    CurrencyClass entCurrency = entCurrencys.Where(x => x.Id == iCurrencyID).SingleOrDefault();
                    Company company = db.Companies.Single();
                    int _sourcecurrencyId = company.FK_Currency.toInt32();
                    int _destinationCurrencyID = entCurrency.Id;
                    txtExRate.Value = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbCurrency_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtMICR_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameWork Events
        private void BankView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Bank = new Bank();
                Ledger = new AccountLedger();
                aniHelper = new ANIHelper();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
                return;
            }
        }
        private void BankView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                LoadSettings();
                ShowToolTip();
                PopulatBanks();
                PopulateCountry();
                EnableMultiCurrency();
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                GetSeqNo();
                if (GlobalFunctions.CompanyCurrencyID == 62817) //For India Only
                {
                    lblSWIFTCode.Text = MessageKeys.MsgIFSCCode;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void BankView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_Bank = new Bank();
                txtCode.Focus();
                rbtActive.Checked = true;
                onLoad = true;
                GetSeqNo();
                PopulatBanks();
                EnableMultiCurrency();
                CmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID; 
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool BankView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtBankName.Text.Trim() == "") { errProvider.SetError(txtBankName, MessageKeys.MsgNameMustBeEntered); txtBankName.Focus(); return false; }
                if (CmbCurrency.Text.Trim() == "") { errProvider.SetError(CmbCurrency, MessageKeys.MsgChooseCurrency); CmbCurrency.Focus(); return false; }
                if (txtExRate.Text.Trim() == "") { errProvider.SetError(txtExRate, MessageKeys.MsgEnterExchangeRate); txtExRate.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode);
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    txtMobile.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    txtEmail.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool BankView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    Ledger = objHelper.CreateAccount(ref db, 39,txtCode.Text, txtAccount.Text, 26, CurrencyID, rbtActive.Checked ? 1 : 0,txtAccountDescription.Text);
                }
                else if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = CmbCurrency.SelectedValue.ToString().ToInt32();
                    objHelper.UpdateAccount(ref db, 39, txtAccount.Text, 26, CurrencyID, rbtActive.Checked ? 1 : 0, Ledger, txtAccountDescription.Text);
                }
                if (NewRecord)
                {
                    m_Bank = new Bank();
                    m_BankDTL = new BankDTL();
                }

                //** Main Details ** Table = TB_ADM_Bank **// 
                m_Bank.ContextID = iContextID;
                m_Bank.LocationID = GlobalFunctions.LoginLocationID;
                m_Bank.LoginUserID = GlobalFunctions.LoginUserID;
                m_Bank.Code = txtCode.Text;
                m_Bank.Name = txtBankName.Text;
                m_Bank.FK_AccountID = Ledger.id;
                m_Bank.FK_CurrencyHDRID = CmbCurrency.SelectedValue.ToString().ToInt32();
                if (txtExRate.Text.ToDecimal() == 0)
                {
                    txtExRate.Text = "1";
                }
                else
                {
                    m_Bank.ExRate = txtExRate.Text.ToDecimal();
                }
                m_Bank.Status = rbtActive.Checked ? 1 : 0;   
                m_Bank.IsMerchantAccount = chkMerchantAccount.Checked ? 1 : 0;

                //** Contact Details ** Table = TB_ADM_BankDTL//
                m_BankDTL.ContextID = iContextID;
                m_BankDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_BankDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_BankDTL.Address1 = txtAddress1.Text;
                m_BankDTL.Address2 = txtAddress2.Text;
                m_BankDTL.Address3 = txtAddress3.Text;
                m_BankDTL.City = txtCity.Text;
                m_BankDTL.State = txtState.Text;
                m_BankDTL.Country = CmbCountry.Text;
                m_BankDTL.PostalCode = txtPostalCode.Text;
                m_BankDTL.TelephoneNumber = txtTelephone.Text;
                m_BankDTL.MobileNumber = txtMobile.Text;
                m_BankDTL.Email = txtEmail.Text;
                m_BankDTL.AccountNo = txtAccountNumber.Text;
                m_BankDTL.BranchCode = txtBranchCode.Text;
                m_BankDTL.IFSCCode = txtSWIFTCode.Text;
                m_BankDTL.MICRCode = txtMICR.Text;
                m_BankDTL.FK_BankID = m_Bank.id;
               
                if(NewRecord)
                {
                    db.Banks.AddObject(m_Bank);
                    db.BankDTLs.AddObject(m_BankDTL);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Bank, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_BankDTL, EntityState.Modified);
                }

                aniHelper.UpdateExchangeRate(db, iContextID, CmbCurrency.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                db.SaveChanges();
                CurrentBank = m_Bank;
                if (blnFromOtherForm)
                {
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_BankCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return BankView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_BankName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgBank + " (" + txtBankName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtBankName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtAccount.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtBankName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool BankView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void BankView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vBank = m_Banks.Select(x => new { id = x.id, Code = x.Code, BankName = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vBank;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            m_Bank = db.Banks.Where(x => x.id == ID).SingleOrDefault();
            if (m_Bank != null)
            {
                txtCode.Text = m_Bank.Code;
                txtBankName.Text = m_Bank.Name;
                Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Bank.FK_AccountID).First();
                txtAccount.Text = Ledger.LedgerName;
                txtAccountDescription.Text = Ledger.LedgerName2;
                CmbCurrency.SelectedValue = m_Bank.FK_CurrencyHDRID;
                chkMerchantAccount.Checked = m_Bank.IsMerchantAccount == 1 ? true : false;
                rbtActive.Checked = m_Bank.Status == 1 ? true : false;
                rbtInactive.Checked = m_Bank.Status == 1 ? false : true;

                m_BankDTL = db.BankDTLs.Where(x => x.FK_BankID == m_Bank.id).Single();
                txtAddress1.Text = m_BankDTL.Address1;
                txtAddress2.Text = m_BankDTL.Address2;
                txtAddress3.Text = m_BankDTL.Address3;
                txtCity.Text = m_BankDTL.City;
                txtState.Text = m_BankDTL.State;
                CmbCountry.Text = m_BankDTL.Country;
                txtPostalCode.Text = m_BankDTL.PostalCode;
                txtTelephone.Text = m_BankDTL.TelephoneNumber;
                txtMobile.Text = m_BankDTL.MobileNumber;
                txtEmail.Text = m_BankDTL.Email;
                txtAccountNumber.Text = m_BankDTL.AccountNo;
                txtBranchCode.Text = m_BankDTL.BranchCode;
                txtSWIFTCode.Text = m_BankDTL.IFSCCode;
                txtMICR.Text = m_BankDTL.MICRCode;
            }
        }
        private bool BankView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vBank = new { id = 0, Code = "", BankName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vBank).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool BankView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void BankView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
                SelectCompanyCurrencyExRate();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool BankView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(Ledger);
                db.DeleteObject(m_BankDTL);
                db.DeleteObject(m_Bank);
                db.SaveChanges();
                PopulatBanks();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void BankView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
 }

