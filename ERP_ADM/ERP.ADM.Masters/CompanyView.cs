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
using System.Data.Objects;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
namespace atACC.ADM.Masters
{
    public partial class CompanyView : DialogBase
    {
        #region Constructor
        public CompanyView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ADM_CompanyView;
        }
        #endregion

        #region Private Variables
        Company entCompany;
        List<MasterValue> entCountries;
        List<CurrencyClass> entCurrencys;
        List<CurrencyHDR> entCurrencies;
        atACCContextEntities db;
        CommonLibClasses obj;
        ToolTip tooltip; 
        int iNoofDecimalOld;
        #endregion

        #region Private Methods
        private void ShowRecords()
        {
            try
            {
                if (db.Companies.ToList().Count > 0)
                {
                    NewRecord = false;
                    entCompany = new Company();
                    entCompany = db.Companies.Single();
                    txtCompany.Text = entCompany.CompanyName;
                    txtaddress1.Text = entCompany.Address1;
                    txtaddress2.Text = entCompany.Address2;
                    txtaddress3.Text = entCompany.Address3;
                    txtcity.Text = entCompany.City;
                    txtDistict.Text = entCompany.District;
                    txtstate.Text = entCompany.State;
                    CmbCountry.SelectedValue = entCompany.FK_Country;
                    txtpostalcode.Text = entCompany.PostalCode;
                    txttelephone.Text = entCompany.Telephone;
                    txtmobile.Text = entCompany.Mobile;
                    txtfax.Text = entCompany.Fax;
                    txtEmail.Text = entCompany.Email;
                    txtEmailPassword.Text = entCompany.EmailPassword;
                    txtEmailHost.Text = entCompany.EmailHost;
                    txtwebsite.Text = entCompany.WebSite;
                    txtnoofdecimal.Text = entCompany.NoofDecimals.ToString();
                    iNoofDecimalOld = entCompany.NoofDecimals.ToString().ToInt32();
                    txtTax1Number.Text = entCompany.Tax1Number.ToString2();
                    txtTax2Number.Text = entCompany.Tax2Number.ToString2();
                    txtTax3Number.Text = entCompany.Tax3Number.ToString2();
                    txtGSTNumber.Text = entCompany.GSTNumber.ToString2();
                    txtVATNumber.Text = entCompany.VATNumber.ToString2();
                    txtFirebasePath.Text = entCompany.FirebasePath;
                    txtFirebaseCompany.Text = entCompany.FirebaseCompany;
                    txtAccountNumber.Text = entCompany.AccountNumber.ToString2();
                    txtNoofDecimalQty.Text = entCompany.NoofDecimalinQty.ToString2();
                    atImageframe.ImageData = entCompany.CompanyLogo;
                    cmbcurrency.SelectedValue = entCompany.FK_Currency.ToInt32();
                    txtArabicName.Text = entCompany.ArabicCompanyName;
                    txtArabicAddress1.Text = entCompany.ArabicAddress1;
                    txtArabicAddress2.Text = entCompany.ArabicAddress2;
                    txtArabicAddress3.Text = entCompany.ArabicAddress3;
                    txtArabicCity.Text = entCompany.ArabicCity;
                }
                else
                {
                    NewRecord = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Populate Events
        private void PopulateCountry()
        {
            try
            {

                entCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == 2).OrderBy(X => X.Name).ToList();
                obj.fnFillCombo(ref CmbCountry, entCountries, "Name", "id");
                if (GlobalFunctions.blnEnableCurrencyInCompanyMaster)
                {
                    entCurrencies = db.CurrencyHDRs.ToList();
                    var Currency = entCurrencies.Select(x => new { id = x.id, Name = x.Description + " (" + x.Code + ")" }).OrderBy(x=>x.Name).ToList();
                    obj.fnFillCombo(ref cmbcurrency, Currency, "Name", "id");
                }
                else
                {
                    entCurrencies = db.CurrencyHDRs.ToList();
                    obj.fnFillCombo(ref cmbcurrency, entCurrencies, "Name", "id");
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
                tooltip.SetToolTip(txtCompany, MessageKeys.MsgEnterCompanyName);
                tooltip.SetToolTip(txtaddress1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtaddress2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtaddress3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtcity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtstate, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtpostalcode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txttelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtmobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtfax, MessageKeys.MsgEnterFaxNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(txtwebsite, MessageKeys.MsgEnterWebsiteAddress);
                tooltip.SetToolTip(txtnoofdecimal, MessageKeys.MsgEnterNoOfDecimals);
                tooltip.SetToolTip(txtTax1Number, MessageKeys.MsgEnterTax1Number);
                tooltip.SetToolTip(txtTax2Number, MessageKeys.MsgEnterTax2Number);
                tooltip.SetToolTip(txtTax3Number, MessageKeys.MsgEnterTax3Number);
                tooltip.SetToolTip(txtVATNumber, MessageKeys.MsgEnterVATNumber);
                tooltip.SetToolTip(txtGSTNumber, MessageKeys.MsgEnterGSTNumber);
                tooltip.SetToolTip(txtAccountNumber, MessageKeys.MsgEnterAccountNumber);
                tooltip.SetToolTip(txtNoofDecimalQty, MessageKeys.MsgEnterNoOfDecimalsInQty);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void CmbCountry_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                int icountryid = CmbCountry.SelectedValue.ToString().ToInt32();
                CurrencyHDR entCurrency = entCurrencies.Where(x => x.FK_MasterValueCountryID == icountryid).FirstOrDefault();
                if (entCurrency != null)
                {
                    cmbcurrency.SelectedValue= entCurrency.id;
                   
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtFirebaseCompany_KeyDown(object sender, KeyEventArgs e)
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
        private void CompanyView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F8 && e.Shift)
            {
                txtFirebaseCompany.Enabled = true;
                txtFirebaseCompany.ReadOnly = false;
                txtFirebasePath.Enabled = true;
                txtFirebasePath.ReadOnly = false;
            }
        }
        private void cmbcurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbcurrency.SelectedValue == null) { return; }
            int icurrencyid = cmbcurrency.SelectedValue.ToString().ToInt32();
            CurrencyHDR _currHdr = entCurrencies.Where(x => x.id == icurrencyid).SingleOrDefault();
            txtFractionalUnit.Text = _currHdr.Change;
        }
        private void CmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void lblArabic_Click(object sender, EventArgs e)
        {
            gbArabic.Visible = true;
        }

        private void lblArabicClose_Click(object sender, EventArgs e)
        {
            gbArabic.Visible = false;
        }
        
        #endregion

        #region Framework Events
        private void Company_atInitialise()
        {
            try
            {
                obj = new CommonLibClasses();
                db = atContext.CreateContext();
                
                PopulateCountry();
                ShowToolTip();
                ShowRecords();
                cmbcurrency.Enabled = GlobalFunctions.blnEnableCurrencyInCompanyMaster;
                txtFractionalUnit.Enabled = false;
                if(GlobalFunctions.blnGenerateQRCodeWhilePrintingSalesInvoice)
                {
                    lbladdress2.Text = "Building No";
                    lbladdress3.Text = "Street Name";
                    lblstate.Text = "Country Sub";
                    lblGSTNumber.Text = "CR No";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private bool Company_atValidate(object source)
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                if(cmbcurrency.SelectedValue==null)
                {
                    errProvider.SetError(cmbcurrency, MessageKeys.MsgChooseCurrency.GetMsg());
                    cmbcurrency.Focus();
                    return false;
                }
                if (txtCompany.Text.Trim() == "") { errProvider.SetError(txtCompany, MessageKeys.MsgCompanyName + " " + MessageKeys.MsgMustBeEntered); txtCompany.Focus(); return false; };
                if (CmbCountry.Text.Trim() == "") { errProvider.SetError(CmbCountry, MessageKeys.MsgChooseCountry); CmbCountry.Focus(); return false; };
                //if (entCurrencies.Where(x => x.Name == cmbcurrency.Text).ToList().Count <= 0)
                //{
                //    errProvider.SetError(CmbCountry, MessageKeys.MsgChooseCurrency.GetMsg());
                //    CmbCountry.Focus();
                //    return false;
                //}
                if (txtnoofdecimal.Text.ToDecimal() == 0) { errProvider.SetError(txtnoofdecimal, MessageKeys.MsgNoOfDecimals+ " " + MessageKeys.MsgMustBeEntered); return false; };
                if (!txtEmail.Text.Contains('@') && txtEmail.Text.Trim() != string.Empty)
                {
                    txtEmail.Focus();
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    return false;
                }
                if (!txtEmail.Text.Contains('.') && txtEmail.Text.Trim() != string.Empty)
                {
                    txtEmail.Focus();
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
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
        private bool Company_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                if (db.Companies.ToList().Count <= 0) //New Record
                {
                    entCompany = new Company();
                }
                entCompany.CompanyName = txtCompany.Text;
                entCompany.Address1 = txtaddress1.Text;
                entCompany.Address2 = txtaddress2.Text;
                entCompany.Address3 = txtaddress3.Text;
                entCompany.City = txtcity.Text;
                entCompany.District = txtDistict.Text;
                entCompany.State = txtstate.Text;
               
                entCompany.FK_Country = CmbCountry.SelectedValue.ToString().ToInt32();
                entCompany.PostalCode = txtpostalcode.Text;
                entCompany.Telephone = txttelephone.Text;
                entCompany.Mobile = txtmobile.Text;
                entCompany.Fax = txtfax.Text;
                entCompany.Email = txtEmail.Text;
                entCompany.WebSite = txtwebsite.Text;
                entCompany.FK_Currency = cmbcurrency.SelectedValue.ToString().ToInt32();
                entCompany.NoofDecimals = txtnoofdecimal.Text.ToInt32();
                entCompany.Tax1Number = txtTax1Number.Text;
                entCompany.Tax2Number = txtTax2Number.Text;
                entCompany.Tax3Number = txtTax3Number.Text;
                entCompany.GSTNumber = txtGSTNumber.Text;
                entCompany.VATNumber = txtVATNumber.Text;
                entCompany.AccountNumber = txtAccountNumber.Text;
                entCompany.NoofDecimalinQty = txtNoofDecimalQty.Text.ToInt16();
                entCompany.CompanyLogo = atImageframe.ImageData;
                entCompany.EmailPassword = txtEmailPassword.Text;
                entCompany.EmailHost = txtEmailHost.Text;
                entCompany.FirebasePath = txtFirebasePath.Text;
                entCompany.FirebaseCompany = txtFirebaseCompany.Text;
                entCompany.ArabicCompanyName = txtArabicName.Text;
                entCompany.ArabicAddress1 = txtArabicAddress1.Text;
                entCompany.ArabicAddress2 = txtArabicAddress2.Text;
                entCompany.ArabicAddress3 = txtArabicAddress3.Text;
                entCompany.ArabicCity = txtArabicCity.Text;
                if (db.Companies.ToList().Count <= 0)
                {
                    db.Companies.AddObject(entCompany);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entCompany, EntityState.Modified);
                }
                if(iNoofDecimalOld!=txtnoofdecimal.Text.ToInt32())
                {
                    if(atMessageBox.Show(MessageKeys.MsgNoOfDecimalsHasBeenChangedDoYouWantToUpdateThisInAllTransactions,MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                    {
                        List<ANIDecimalSetting> entAnidecimalSettings = db.ANIDecimalSettings.ToList();
                        foreach (ANIDecimalSetting sett in entAnidecimalSettings)
                        {
                            sett.NoofDecimals = txtnoofdecimal.Text.ToInt32();
                            db.ObjectStateManager.ChangeObjectState(sett, EntityState.Modified);
                        }
                    }
                }
                db.SaveChanges();
                GlobalFunctions.fnLoadANISettings();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
                return false;
            }
        }
        private void CompanyView_atCancelClick(object source, CancelClickEventArgs e)
        {

        }

        #endregion

        
    }
}
