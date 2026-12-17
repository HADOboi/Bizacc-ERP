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
using LocalORM;
using System.Data.SqlClient;
using System.Data.SqlServerCe;
using atACC.Framework.NepaliDateConversion;
using atACC.Common.SubForms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace atACC.ANI.Settings
{
    public partial class SettingsView : DialogBase
    {
        #region private Variables
        atACCContextEntities db;
        SettingsDbEntities sdb;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        List<MasterValue> entTransactions;
        List<ANIDefaultSetting> entDefaultSettings;
        List<OtherSetting> entOtherSettings;
        List<AccountLedger> cashAccounts;
        List<AccountLedger> salesAccounts;
        List<AccountLedger> purchaseAccounts;
        List<AccountLedger> entSalesReturnAccounts;
        List<AccountLedger> entPurchaseReturnAccounts;
        List<AccountLedger> entServicepurchaseAccounts;
        List<AccountLedger> entServiceSalesAccounts;
        List<Bank> banks;
        List<Employee> salesmans;
        List<Branch> branches;
        ColorDialog dlg;
        List<ANISeting> entANISettings;
        List<ANIDecimalSetting> entANIDecimalSettings;
        List<ANIVariable> entANIVariables;
        List<MasterValue> entSettingsTypes;
        List<MasterValue> entReceiptTypes;
        List<MasterValue> entPurchaseTypes;
        List<MasterValue> entSalesTypes;
        List<MasterValue> entPaymentTypes;
        List<LocalSetting> entLocalSettings;
        List<MasterValue> entRateSelections;
        List<Employee> entDefaultCashier;
        List<Module> entModules;
        List<Slab> entVATSlabs;
        List<MultiRate> entMultirates;
        List<int> entPowerSettings;
        Module entAccountingAndInventory;
        Module entAdministration;
        Module entPayrollSystem;
        Module entServiceSystem;
        Module entRestaurentSystem;
        Module entProductionSystem;
        Module entHotelSystem;
        Module entHospitalSystem;
        Module entFixedAssetSystem;
        Module entCRM;
        bool blnIsPowerUser = false;
        int _SelectTab;
        #endregion

        #region Constructor
        public SettingsView()
        {
            InitializeComponent();
            dlg = new ColorDialog();
            iContextID = (int)EnContextID.ADM_SettingsView;
            aniHelper = new ANIHelper();
        }
        public SettingsView(int iSelectTab):this()
        {
            _SelectTab = iSelectTab;
        }
        #endregion

        #region Framework Events
        private void SettingsView_Shown(object sender, EventArgs e)
        {
            txtSearch.Focus();
            
        }
        private void SettingsView_atInitialise()
        {
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            objLib = new CommonLibClasses();
            populateEntities();
            PopulateCombos();
            initSettings();
            chkAll.Checked = true;
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser != null)
            {
                if (loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
                {
                    col_Caption.ReadOnly = false;
                    btnUp.Visible = true;
                    btnDown.Visible = true;
                    col_SlNo.Visible = true;
                    blnIsPowerUser = true;
                }
                else
                {
                    entANISettings.RemoveAll(x => entPowerSettings.Contains(x.id));
                }
                if (loginUser.id != (int)ENLoginUser.Admin && loginUser.id != (int)ENLoginUser.PowerUser)
                {
                    grpReminder.Visible = false;
                }
            }
            cmbCalandar_SelectedValueChanged(null, null);
            MinimizeButton.Visible = false;
            MaximizeButton.Visible = false;
            SelectButtonModuleGlobal();
            EnableModulesEditionWise();
            LoadEdition();
        } 
        private bool SettingsView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                SaveModuleSettings();
                if (blnIsPowerUser)
                {
                    int i = 1;
                    foreach (ANISeting anisett in bindSettings.List)
                    {
                        anisett.DisplayPosition = i;
                        i++;
                    }
                }
                
                
                // Saving Common Module Settings [Global]
                foreach (ANISeting setting in entANISettings)
                {
                    db.ObjectStateManager.ChangeObjectState(setting, System.Data.EntityState.Modified);   
                } 
                // Saving Default Settings [Local]
                foreach (ANIDefaultSetting setting in entDefaultSettings)
                {
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesReturn)
                    {
                        setting.Value = cmbDefaultSalesReturn.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseReturn)
                    {
                        setting.Value = cmbDefaultPurchaseReturn.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultCash) 
                    {
                        setting.Value= cmbDefaultCash.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultBank)
                    {
                        setting.Value = cmbDefaultBank.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultBankOnline)
                    {
                        setting.Value = cmbDefaultBankOnline.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultSalesAccount)
                    {
                        setting.Value = cmbDefaultSalesAccount.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultSalesMan)
                    {
                        setting.Value = cmbDefaultSalesMan.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultDepo)
                    {
                        setting.Value = cmbDefaultDepo.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseAccount)
                    {
                        setting.Value = cmbDefaultPurchaseAccount.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.ServicePurchaseAccount)
                    {
                        setting.Value = cmbServicePurchaseAccount.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.ServiceSalesAccount)
                    {
                        setting.Value = cmbServiceSalesAccount.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.ReceiptType)
                    {
                        setting.Value = cmbDefaultReceiptType.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.PaymentType)
                    {
                        setting.Value = cmbDefaultPaymentType.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseType)
                    {
                        setting.Value = cmbDefaultPurchaseType.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType)
                    {
                        setting.Value = cmbDefaultSalesType.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultCashier)
                    {
                        setting.Value = cmbDefaultCashier.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseVATSlab)
                    {
                        setting.Value = cmbDefaultPurchaseVATSlab.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesVATSlab)
                    {
                        setting.Value = cmbDefaultSalesVATSlab.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultMultirate)
                    {
                        setting.Value = cmbDefaultMultirate.SelectedValue.ToString2().ToInt32();
                    }
                    if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes)
                    {
                        setting.Value2 = GlobalFunctions.blnNotesInRichTextFormat ?
                                txtDefaultNotes.Rtf : txtDefaultNotes.Text;
                    }
                    sdb.ObjectStateManager.ChangeObjectState(setting, System.Data.EntityState.Modified);
                }
                // Saving Other Settings
                foreach (OtherSetting othersetting in entOtherSettings)
                {
                    if (othersetting.id == (int)ENOtherSettings.RateSelection)
                    {
                        othersetting.Value = cmbRateSelection.SelectedValue.ToString2().ToInt32();
                    }
                    db.ObjectStateManager.ChangeObjectState(othersetting, System.Data.EntityState.Modified);
                }
                // Saving DecimalSettings [Global]
                foreach (ANIDecimalSetting decsetting in entANIDecimalSettings)
                {
                    db.ObjectStateManager.ChangeObjectState(decsetting, System.Data.EntityState.Modified);
                } 
                //Saving Variables
                foreach (ANIVariable variable in entANIVariables)
                {
                    db.ObjectStateManager.ChangeObjectState(variable, System.Data.EntityState.Modified);
                }
                // Saving Report Format
                bool blnNewFormat=false;
                FormatSetting formatSetting = db.FormatSettings.SingleOrDefault();
                if (formatSetting == null)
                {
                    formatSetting = new FormatSetting();
                    blnNewFormat=true;
                }
                formatSetting.FromatForQtyReport = txtQtyFormatInReports.Text;
                formatSetting.FromatForAmountInReport = txtAmountFormatInReports.Text;
                if (blnNewFormat)
                {
                    db.FormatSettings.AddObject(formatSetting);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(formatSetting, System.Data.EntityState.Modified);
                }

                //Saving UserTypes
                MasterValue mtUserType1 = db.MasterValues.Where(x => x.id == (int)ENMVUserType1.UserType1).SingleOrDefault();
                MasterValue mtUserType2 = db.MasterValues.Where(x => x.id == (int)ENMVUserType2.UserType2).SingleOrDefault();
                MasterValue mtUserType3 = db.MasterValues.Where(x => x.id == (int)ENMVUserType3.UserType3).SingleOrDefault();
                MasterValue mtUserType4 = db.MasterValues.Where(x => x.id == (int)ENMVUserType4.UserType4).SingleOrDefault();
                mtUserType1.Description = txtuserType1.Text;
                mtUserType2.Description = txtusertype2.Text;
                mtUserType3.Description = txtusertype3.Text;
                mtUserType4.Description = txtusertype4.Text;
                db.ObjectStateManager.ChangeObjectState(mtUserType1, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mtUserType2, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mtUserType3, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mtUserType4, System.Data.EntityState.Modified);
                // Saving Tax1,Tax2,Tax3
                MasterValue mvTax1 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1).SingleOrDefault();
                MasterValue mvTax2 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2).SingleOrDefault();
                MasterValue mvTax3 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3).SingleOrDefault();
                mvTax1.Description = txtTax1.Text;
                mvTax2.Description = txtTax2.Text;
                mvTax3.Description = txtTax3.Text;

                MasterValue mvMode = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Mode).SingleOrDefault();
                MasterValue mvTransport = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Transport).SingleOrDefault();
                MasterValue mvRRNo = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.RRMRNo).SingleOrDefault();
                MasterValue mvCases = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Cases).SingleOrDefault();
                MasterValue mvDocThru = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.DocThru).SingleOrDefault();
                MasterValue mvNote1 = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Note1).SingleOrDefault();
                MasterValue mvNote2 = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Note2).SingleOrDefault();
                MasterValue mvNote3 = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Note3).SingleOrDefault();
                MasterValue mvNote4 = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Note4).SingleOrDefault();
                MasterValue mvNote5 = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Note5).SingleOrDefault();
                MasterValue mvNotes = db.MasterValues.Where(x => x.id == (int)ENMVInvoiceSpecialFields.Notes).SingleOrDefault();
                mvMode.Description = txtMode.Text;
                mvTransport.Description = txtTransport.Text;
                mvRRNo.Description = txtRRNo.Text;
                mvCases.Description=txtcases.Text;
                mvDocThru.Description = txtDocThru.Text;
                mvNote1.Description = txtnote1.Text;
                mvNote2.Description = txtnote2.Text;
                mvNote3.Description = txtnote3.Text;
                mvNote4.Description = txtnote4.Text;
                mvNote5.Description = txtnote5.Text;
                mvNotes.Description = txtnotes.Text;

				MasterValue mvUserField1 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField1).SingleOrDefault();
				MasterValue mvUserField2 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField2).SingleOrDefault();
				MasterValue mvUserField3 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField3).SingleOrDefault();
				MasterValue mvUserField4 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField4).SingleOrDefault();
                MasterValue mvUserField5 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField5).SingleOrDefault();
                MasterValue mvUserField6 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField6).SingleOrDefault();
                MasterValue mvUserField7 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField7).SingleOrDefault();
                MasterValue mvUserField8 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField8).SingleOrDefault();
                MasterValue mvUserField9 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField9).SingleOrDefault();
                MasterValue mvUserField10 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField10).SingleOrDefault();
                
				mvUserField1.Description = txtUserField1.Text;
				mvUserField2.Description = txtUserField2.Text;
				mvUserField3.Description = txtUserField3.Text;
				mvUserField4.Description = txtUserField4.Text;
                mvUserField5.Description = txtUserField5.Text;
                mvUserField6.Description = txtUserField6.Text;
                mvUserField7.Description = txtUserField7.Text;
                mvUserField8.Description = txtUserField8.Text;
                mvUserField9.Description = txtUserField9.Text;
                mvUserField10.Description = txtUserField10.Text;

                db.ObjectStateManager.ChangeObjectState(mvTax1, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvTax2, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvTax3, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvMode, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvTransport, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvRRNo, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvDocThru, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNote1, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNote2, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNote3, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNote4, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNote5, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvNotes, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(mvUserField1, System.Data.EntityState.Modified);
				db.ObjectStateManager.ChangeObjectState(mvUserField2, System.Data.EntityState.Modified);
				db.ObjectStateManager.ChangeObjectState(mvUserField3, System.Data.EntityState.Modified);
				db.ObjectStateManager.ChangeObjectState(mvUserField4, System.Data.EntityState.Modified);


                MultiRate multiRate1 = db.MultiRates.Where(x => x.id == 1).SingleOrDefault();
                MultiRate multiRate2 = db.MultiRates.Where(x => x.id == 2).SingleOrDefault();
                MultiRate multiRate3 = db.MultiRates.Where(x => x.id == 3).SingleOrDefault();
                MultiRate multiRate4 = db.MultiRates.Where(x => x.id == 4).SingleOrDefault();
                MultiRate multiRate5 = db.MultiRates.Where(x => x.id == 5).SingleOrDefault();

                multiRate1.RateName = txtMutirate1.Text;
                multiRate2.RateName = txtMutirate2.Text;
                multiRate3.RateName = txtMutirate3.Text;  
                multiRate4.RateName = txtMutirate4.Text;
                multiRate5.RateName = txtMutirate5.Text;

                db.SaveChanges();

                foreach (LocalSetting localsetting in entLocalSettings) // Saving Local Settings
                {
                    sdb.ObjectStateManager.ChangeObjectState(localsetting, System.Data.EntityState.Modified);
                }
                sdb.SaveChanges();
                SaveDefaultServer();
                SaveLocalSettings();
             
                GlobalFunctions.fnLoadANISettings();

                UpdateAccountVisibility();
                if (atACC.UI.UIClasses.UICommon.frmNewDashboard != null)
                {
                    atACC.UI.UIClasses.UICommon.frmNewDashboard.PopulateMenuDetails();
                }
                this.DialogResult = DialogResult.OK;
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Private Methods
        private void UpdateAccountVisibility()
        {
            //GST
            List<AccountLedger> gstAccounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("GST")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnGST)
                .ToList();
            if (gstAccounts.Any())
            {
                foreach (var item in gstAccounts)
                {
                    item.Visible = GlobalFunctions.blnGST;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //VAT
            List<AccountLedger> vatAccounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("VAT")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnVAT)
                .ToList();
            if (vatAccounts.Any())
            {
                foreach (var item in vatAccounts)
                {
                    item.Visible = GlobalFunctions.blnVAT;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }
            //Tax 1
            List<AccountLedger> tax1Accounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("tax1")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnTax1)
                .ToList();
            if (tax1Accounts.Any())
            {
                foreach (var item in tax1Accounts)
                {
                    item.Visible = GlobalFunctions.blnTax1;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //Tax 2
            List<AccountLedger> tax2Accounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("tax2")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnTax2)
                .ToList();
            if (tax2Accounts.Any())
            {
                foreach (var item in tax2Accounts)
                {
                    item.Visible = GlobalFunctions.blnTax2;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //Tax 3
            List<AccountLedger> tax3Accounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("tax3")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnTax3)
                .ToList();
            if (tax3Accounts.Any())
            {
                foreach (var item in tax3Accounts)
                {
                    item.Visible = GlobalFunctions.blnTax3;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //Addnl Tax
            List<AccountLedger> additionalTaxAccounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("Additional Tax")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnAddnlTax)
                .ToList();
            if (additionalTaxAccounts.Any())
            {
                foreach (var item in additionalTaxAccounts)
                {
                    item.Visible = GlobalFunctions.blnAddnlTax;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //Excise Duty
            List<AccountLedger> exciseDutyAccounts = db.AccountLedgers.Where(x => x.LedgerName.Contains("Excise Duty")
            && (x.FK_AccountGroupID == (int)ENAccountGroups.DutiesandTaxesPayable || x.FK_AccountGroupID == (int)ENAccountGroups.DutiesAndTaxesReceivable)
            && (x.Visible ?? true) != GlobalFunctions.blnExiseDuty)
                .ToList();
            if (exciseDutyAccounts.Any())
            {
                foreach (var item in exciseDutyAccounts)
                {
                    item.Visible = GlobalFunctions.blnExiseDuty;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }

            //Loyalty accounts
            List<AccountLedger> loyaltyAccounts = db.AccountLedgers.Where(x => 
               (x.id == (int)ENAccountLedgers.DiscountOnAnniversary_37 || 
                x.id == (int)ENAccountLedgers.DiscountOnBirthday_38 ||
                x.id == (int)ENAccountLedgers.DiscountOnLoyalty_39)
            && (x.Visible ?? true) != GlobalFunctions.blnEnableLoyaltyCard)
                .ToList();
            if (loyaltyAccounts.Any())
            {
                foreach (var item in loyaltyAccounts)
                {
                    item.Visible = GlobalFunctions.blnExiseDuty;
                    db.ObjectStateManager.ChangeObjectState(item, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
            }
        }
        private void SelectTab()
        {
            if (_SelectTab == (int)ENSettingsTab.Default)
                SelectButtonDefaultGlobal();
        }
        private void LoadEdition()
        {
            try
            {
                List<Module> entModules = db.Modules.ToList();
                entAccountingAndInventory = entModules.Where(x => x.id == 1).FirstOrDefault();
                entFixedAssetSystem = entModules.Where(x => x.id == 2).FirstOrDefault();
                entPayrollSystem = entModules.Where(x => x.id == 3).FirstOrDefault();
                entServiceSystem = entModules.Where(x => x.id == 4).FirstOrDefault();
                entHospitalSystem = entModules.Where(x => x.id == 5).FirstOrDefault();
                entRestaurentSystem = entModules.Where(x => x.id == 6).FirstOrDefault();
                entCRM = entModules.Where(x => x.id == 11).FirstOrDefault();
                entAdministration = entModules.Where(x => x.id == 8).FirstOrDefault();
                entHotelSystem = entModules.Where(x => x.id == 9).FirstOrDefault();
                entProductionSystem = entModules.Where(x => x.id == 10).FirstOrDefault();
                if (entAccountingAndInventory.status == true)
                {
                    chkAccountingAndInventory.Checked = true;
                }
                if (entAdministration.status == true)
                {
                    chkAdministration.Checked = true;
                }
                if (entPayrollSystem.status == true)
                {
                    chkPayrollSystem.Checked = true;
                }
                if (entServiceSystem.status == true)
                {
                    chkServiceManagement.Checked = true;
                }
                if (entRestaurentSystem.status == true)
                {
                    chkRestaurent.Checked = true;
                }
                if (entHotelSystem.status == true)
                {
                    chkHotel.Checked = true;
                }
                if (entProductionSystem.status == true)
                {
                    chkProduction.Checked = true;
                }
                if (entHospitalSystem.status == true)
                {
                    chkHospital.Checked = true;
                }
                if (entFixedAssetSystem.status == true)
                {
                    chkFixedAsset.Checked = true;
                }
                if (entCRM.status == true)
                {
                    chkCRM.Checked = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableModulesEditionWise()
        {
            pnlAccountingAndInventory.Enabled = pnlAdministartion.Enabled = false;
            //pnlRestaurent.Visible = pnlHotel.Visible = false;
            pnlHospital.Visible = pnlFixedAsset.Visible =  false;
            pnlPayrollManagement.Enabled = true;
            pnlServiceManagement.Enabled = true;
            pnlRestaurent.Enabled = pnlHotel.Enabled = pnlProduction.Enabled = true;
            if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition || GlobalFunctions.POSMode)
            {
                pnlPayrollManagement.Enabled  = pnlServiceManagement.Enabled = 
                pnlRestaurent.Enabled = pnlHotel.Enabled = pnlHospital.Enabled = 
                pnlFixedAsset.Enabled = pnlCRM.Enabled = pnlProduction.Enabled = false;
            }
            else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.StandardEdition)
            {
                pnlPayrollManagement.Enabled = pnlServiceManagement.Enabled = pnlRestaurent.Enabled = pnlProduction.Enabled = true;
                pnlHotel.Enabled = pnlHospital.Enabled = pnlFixedAsset.Enabled = pnlCRM.Enabled = false;
            }
            else if (GlobalFunctions.iCurrentEdition == (int)ENEditions.PremiumEdition)
            {
                pnlHotel.Enabled = pnlCRM.Enabled = true;
                pnlHospital.Enabled = pnlFixedAsset.Enabled = false;
            }
        }
        private void SaveModuleSettings()
        {
            try
            {
                entPayrollSystem.status = chkPayrollSystem.Checked ? true : false;
                entServiceSystem.status = chkServiceManagement.Checked ? true : false;
                entRestaurentSystem.status = chkRestaurent.Checked ? true : false;
                entHospitalSystem.status = chkHospital.Checked ? true : false;
                entFixedAssetSystem.status = chkFixedAsset.Checked ? true : false;
                entCRM.status = chkCRM.Checked ? true : false;
                entHotelSystem.status = chkHotel.Checked ? true : false;
                entProductionSystem.status = chkProduction.Checked ? true : false;

                db.ObjectStateManager.ChangeObjectState(entPayrollSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entServiceSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entRestaurentSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entHospitalSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entFixedAssetSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entCRM, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entHotelSystem, System.Data.EntityState.Modified);
                db.ObjectStateManager.ChangeObjectState(entProductionSystem, System.Data.EntityState.Modified);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
        }
		private void SaveDefaultServer()
		{
			SettingsDbEntities sdb = new SettingsDbEntities();
			ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
			serverDetail.DefaultServer = txtDefaultServer.Text;
			serverDetail.DefaultDatabase = txtDefaultDatabase.Text;
			sdb.ObjectStateManager.ChangeObjectState(serverDetail, System.Data.EntityState.Modified);
            foreach (Language lang in sdb.Languages.ToList())
			{
				if(lang.id == cmbLanguage.SelectedValue.ToString2().ToInt32())
				{
					lang.Active = true;
				}
				else
				{
					lang.Active = false;
				}
				sdb.ObjectStateManager.ChangeObjectState(lang, System.Data.EntityState.Modified);
			}
            foreach (Calendar calender in sdb.Calendars.ToList())
            {
                if (calender.id == cmbCalandar.SelectedValue.ToString2().ToInt32())
                {
                    calender.Status = true;
                }
                else
                {
                    calender.Status = false;
                }
                sdb.ObjectStateManager.ChangeObjectState(calender, System.Data.EntityState.Modified);
            }
			sdb.SaveChanges();
		}
		private void SaveLocalSettings()
		{
			//Save Color Settings
			atColorSettings.Default.FormBackColor = lblFormBackColor.BackColor;
			atColorSettings.Default.GroupBoxBackColor = lblGrpBoxBackColor.BackColor;
			atColorSettings.Default.PanelBackColor = lblPanelBackColor.BackColor;
			atColorSettings.Default.ButtonBackColor = lblButtonColor.BackColor;
			atColorSettings.Default.TextBoxBackColor = lblTextBackColor.BackColor;
			atColorSettings.Default.TextBoxFocusColor = lblTextFocusColor.BackColor;
			atColorSettings.Default.GridViewBackColor = lblGridBackColor.BackColor;
			atColorSettings.Default.GridViewLineColor = lblGridLineColor.BackColor;
			atColorSettings.Default.GridViewHeaderBackColor = lblGridHeaderBackColor.BackColor;
			atColorSettings.Default.GridViewHeaderForeColor = lblGridHeaderForeColor.BackColor;
			atColorSettings.Default.GridViewCellBackColor = lblCellBackColor.BackColor;
			atColorSettings.Default.GridViewCellForeColor = lblCellForeColor.BackColor;
            
            atColorSettings.Default.Save();
            // Save Loacal Settings
            atLocalSettings.Default.ReverseSkipLines = txtreverseskip.Value.ToInt32();
            atLocalSettings.Default.Save();
		}
		private void RetriveLocalSettings()
		{
			lblFormBackColor.BackColor = atColorSettings.Default.FormBackColor;
			lblGrpBoxBackColor.BackColor = atColorSettings.Default.GroupBoxBackColor;
			lblPanelBackColor.BackColor = atColorSettings.Default.PanelBackColor;
			lblButtonColor.BackColor = atColorSettings.Default.ButtonBackColor;
			lblTextBackColor.BackColor = atColorSettings.Default.TextBoxBackColor;
			lblTextFocusColor.BackColor = atColorSettings.Default.TextBoxFocusColor;
			lblGridBackColor.BackColor = atColorSettings.Default.GridViewBackColor;
			lblGridLineColor.BackColor = atColorSettings.Default.GridViewLineColor;
			lblGridHeaderBackColor.BackColor = atColorSettings.Default.GridViewHeaderBackColor;
			lblGridHeaderForeColor.BackColor = atColorSettings.Default.GridViewHeaderForeColor;
			lblCellBackColor.BackColor = atColorSettings.Default.GridViewCellBackColor;
			lblCellForeColor.BackColor = atColorSettings.Default.GridViewCellForeColor;

			SettingsDbEntities sdb = new SettingsDbEntities();
			ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
			Language language = sdb.Languages.Where(x => x.Active.Value).Select(x => x).FirstOrDefault();
            Calendar calender = sdb.Calendars.Where(x => x.Status.Value).Select(x => x).FirstOrDefault();
			txtDefaultServer.Text = serverDetail.DefaultServer;
			txtDefaultDatabase.Text = serverDetail.DefaultDatabase;
			cmbLanguage.SelectedValue = language.id;
            cmbCalandar.SelectedValue = calender.id;
            txtreverseskip.Value = atLocalSettings.Default.ReverseSkipLines;
		}
        private void ApplyPOSModeANISettings()
        {
            List<ENANISettings> Ids = new List<ENANISettings>
            {
                ENANISettings.Batch,
                ENANISettings.BatchSelectionInPOS,
                ENANISettings.Unit,
                ENANISettings.UnitWiseRate,
                ENANISettings.FreeIssues,
                ENANISettings.FreeReceipts,
                ENANISettings.RateEdit,
                ENANISettings.EnableSlabDiscount,
                ENANISettings.EnableVAT,
                ENANISettings.EnableSpecialDiscount,
                ENANISettings.EnableAdditionalDiscount,
                ENANISettings.DiscountinReceiptAndPayment,
                ENANISettings.VATinReceiptAndPayment,
                ENANISettings.InclusiveRateInPurchase,
                ENANISettings.InclusiveRateInSales,
                ENANISettings.AnyKeySearch,
                ENANISettings.QuickVoucherReview,
                ENANISettings.SessionManagement,
                ENANISettings.OpeningCashBalanceWhileLogin,
                ENANISettings.ProductImageInPOSButton,
                ENANISettings.ProductImageInItemSearch,
                ENANISettings.PopupSelectionForBatchUnitMultiRate,
                ENANISettings.CreditCardnonotmandatory,
                ENANISettings.SalesToEmployee,
                ENANISettings.EnableDuplicateProductNameCreation,
                ENANISettings.VATColumnInPOS,
                ENANISettings.StickerQtyInPurchase,
                ENANISettings.CashCardAutoPostingInPOS,
                ENANISettings.AdminVerificationonPOSReturn,
                ENANISettings.DiscountVoucher,
                ENANISettings.GenerateQrCodeWhilePrinting,
                ENANISettings.DisableAdminVerificationForCashDrawerInPOS,
                ENANISettings.ReadQtyFromBarcodeFieldInPOS,
                ENANISettings.POSForRestaurants,
                ENANISettings.EnterPartynameBeforeHoldInPOS,
                ENANISettings.POS,
                ENANISettings.GenerateSalesRateFromPurchase,
                ENANISettings.UpdatePurchaseRatefromPurchaseInvoice,
                ENANISettings.UpdateSalesRatefromSalesInvoice
            };

            entANISettings = entANISettings.Where(x => Ids.Contains((ENANISettings)x.id)).ToList();

        }
        private void ApplyPOSOtherSettings()
        {
            List<ENMVMTTransactionType> trsnIds = new List<ENMVMTTransactionType>();
            trsnIds.Add(ENMVMTTransactionType.Purchase);
            trsnIds.Add(ENMVMTTransactionType.Sales);
            trsnIds.Add(ENMVMTTransactionType.CashReceipt);
            trsnIds.Add(ENMVMTTransactionType.CashPayment);
            trsnIds.Add(ENMVMTTransactionType.BankReceipt);
            trsnIds.Add(ENMVMTTransactionType.BankPayment);
            trsnIds.Add(ENMVMTTransactionType.PurchaseReturn);
            trsnIds.Add(ENMVMTTransactionType.JournalEntry);
            trsnIds.Add(ENMVMTTransactionType.OpeningBalance);
            trsnIds.Add(ENMVMTTransactionType.Excess);
            trsnIds.Add(ENMVMTTransactionType.Shortage);
            trsnIds.Add(ENMVMTTransactionType.OpeningStock);

            entANIDecimalSettings = entANIDecimalSettings
                .Where(x => trsnIds.Contains((ENMVMTTransactionType)x.FK_MVTransactionType))
                .ToList();

            //ANI Variable
            List<ENAniVariables> varIds = new List<ENAniVariables>();
            varIds.Add(ENAniVariables.BarcodeFormat);
            varIds.Add(ENAniVariables.RoundoffInPurchases);
            varIds.Add(ENAniVariables.RoundoffInSaleses);
            varIds.Add(ENAniVariables.SearchLimit);
            varIds.Add(ENAniVariables.ProductCodeForReadRateFromBarcodeInPOS);
            entANIVariables = entANIVariables
                .Where(x => varIds.Contains((ENAniVariables)x.id)).ToList();

            //Local Settings
            List<ENLocalSettings> locIds = new List<ENLocalSettings>();
            locIds.Add(ENLocalSettings.PrintPreview);
            locIds.Add(ENLocalSettings.PrintWhileSavingPurchase);
            locIds.Add(ENLocalSettings.PrintBarcodeLabelsPurchase);
            locIds.Add(ENLocalSettings.SetFocusToGridPurchase);
            locIds.Add(ENLocalSettings.EnablePoleDisplay);
            locIds.Add(ENLocalSettings.ShowRateEditWindowInPOS);
            locIds.Add(ENLocalSettings.ShowPrintDialog);
            locIds.Add(ENLocalSettings.SendEmailWhileClosingSession);
            locIds.Add(ENLocalSettings.PrintWhileSavingBankPayment);
            locIds.Add(ENLocalSettings.PrintWhileSavingBankReceipt);
            locIds.Add(ENLocalSettings.PrintWhileSavingCashPayment);
            locIds.Add(ENLocalSettings.PrintWhileSavingCashReceipt);
            locIds.Add(ENLocalSettings.ShowBalanceAfterPaymentInPOS);
            locIds.Add(ENLocalSettings.RefreshDatabaseConnection);
            entLocalSettings = entLocalSettings
                .Where(x => locIds.Contains((ENLocalSettings)x.id)).ToList();
        }
		private void initSettings()
		{
			GlobalFunctions.fnLoadANISettings();
            entANISettings = db.ANISetings.Where(x => x.istatus == 1).OrderBy(x => x.DisplayPosition).ToList();
			entDefaultSettings = sdb.ANIDefaultSettings.ToList();
			entANIDecimalSettings = db.ANIDecimalSettings.ToList();
			entANIVariables = db.ANIVariables.ToList();
            entOtherSettings = db.OtherSettings.ToList();
            if (GlobalFunctions.POSMode)
                ApplyPOSOtherSettings();

            foreach (ANIDefaultSetting setting in entDefaultSettings)
			{
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesReturn && setting.Value != null)
                {
                    cmbDefaultSalesReturn.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseReturn && setting.Value != null)
                {
                    cmbDefaultPurchaseReturn.SelectedValue = setting.Value;
                }
				if(setting.DefaultSettingsType == (int)ENMasterValues.DefaultCash && setting.Value != null)
				{
					cmbDefaultCash.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultBank && setting.Value != null)
				{
					cmbDefaultBank.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultBankOnline && setting.Value != null)
                {
                    cmbDefaultBankOnline.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultSalesAccount && setting.Value != null)
				{
					cmbDefaultSalesAccount.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultSalesMan && setting.Value != null)
				{
					cmbDefaultSalesMan.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMasterValues.DefaultDepo && setting.Value != null)
				{
					cmbDefaultDepo.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseAccount && setting.Value != null)
				{
					cmbDefaultPurchaseAccount.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.ServicePurchaseAccount && setting.Value != null)
				{
					cmbServicePurchaseAccount.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.ServiceSalesAccount && setting.Value != null)
				{
					cmbServiceSalesAccount.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.ReceiptType && setting.Value != null)
				{
					cmbDefaultReceiptType.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.PaymentType && setting.Value != null)
				{
					cmbDefaultPaymentType.SelectedValue = setting.Value;
				}
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseType && setting.Value != null)
                {
                    cmbDefaultPurchaseType.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType && setting.Value != null)
                {
                    cmbDefaultSalesType.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultCashier && setting.Value != null)
                {
                    cmbDefaultCashier.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultPurchaseVATSlab && setting.Value != null)
                {
                    cmbDefaultPurchaseVATSlab.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesVATSlab && setting.Value != null)
                {
                    cmbDefaultSalesVATSlab.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultMultirate && setting.Value != null)
                {
                    cmbDefaultMultirate.SelectedValue = setting.Value;
                }
                if (setting.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes && setting.Value2 != null)
                {
                    try
                    {
                        if (GlobalFunctions.blnNotesInRichTextFormat)
                            txtDefaultNotes.Rtf = setting.Value2;
                        else
                            txtDefaultNotes.Text = setting.Value2;
                    }
                    catch 
                    {

                    }
                }
            }
		    // Other Settings
            foreach (OtherSetting othersetting in entOtherSettings)
            {
                if (othersetting.id == (int)ENOtherSettings.RateSelection && othersetting.Value != null)
                {
                    cmbRateSelection.SelectedValue = othersetting.Value;
                }
            }

            FormatSetting formatSetting = db.FormatSettings.SingleOrDefault();
            if (formatSetting != null)
            {
                txtQtyFormatInReports.Text = formatSetting.FromatForQtyReport;
                txtAmountFormatInReports.Text = formatSetting.FromatForAmountInReport;
            }


            //Getting UserType Caption

			txtuserType1.Text = GlobalFunctions.UserType1Caption;
			txtusertype2.Text = GlobalFunctions.UserType2Caption;
			txtusertype3.Text = GlobalFunctions.UserType3Caption;
			txtusertype4.Text = GlobalFunctions.UserType4Caption;
            txtTax1.Text = GlobalFunctions.Tax1Caption;
            txtTax2.Text = GlobalFunctions.Tax2Caption;
            txtTax3.Text = GlobalFunctions.Tax3Caption;

            txtMode.Text = GlobalFunctions.ModeCaption;
            txtTransport.Text = GlobalFunctions.TransportCaption;
            txtRRNo.Text = GlobalFunctions.RRMRNoCaption;
            txtcases.Text = GlobalFunctions.CasesCaption;
            txtDocThru.Text = GlobalFunctions.DocThruCaption;
            txtnote1.Text = GlobalFunctions.Note1Caption;
            txtnote2.Text = GlobalFunctions.Note2Caption;
            txtnote3.Text = GlobalFunctions.Note3Caption;
            txtnote4.Text = GlobalFunctions.Note4Caption;
            txtnote5.Text = GlobalFunctions.Note5Caption;
            txtnotes.Text = GlobalFunctions.NotesCaption;
			txtUserField1.Text = GlobalFunctions.UserField1Caption;
			txtUserField2.Text = GlobalFunctions.UserField2Caption;
			txtUserField3.Text = GlobalFunctions.UserField3Caption;
			txtUserField4.Text = GlobalFunctions.UserField4Caption;
            txtUserField5.Text = GlobalFunctions.UserField5Caption;
            txtUserField6.Text = GlobalFunctions.UserField6Caption;
            txtUserField7.Text = GlobalFunctions.UserField7Caption;
            txtUserField8.Text = GlobalFunctions.UserField8Caption;
            txtUserField9.Text = GlobalFunctions.UserField9Caption;
            txtUserField10.Text = GlobalFunctions.UserField10Caption;

            MultiRate multiRate1 = db.MultiRates.Where(x => x.id == 1).SingleOrDefault();
            MultiRate multiRate2 = db.MultiRates.Where(x => x.id == 2).SingleOrDefault();
            MultiRate multiRate3 = db.MultiRates.Where(x => x.id == 3).SingleOrDefault();
            MultiRate multiRate4 = db.MultiRates.Where(x => x.id == 4).SingleOrDefault();
            MultiRate multiRate5 = db.MultiRates.Where(x => x.id == 5).SingleOrDefault();

            txtMutirate1.Text = multiRate1.RateName;
            txtMutirate2.Text = multiRate2.RateName;
            txtMutirate3.Text = multiRate3.RateName;
            txtMutirate4.Text = multiRate4.RateName;
            txtMutirate5.Text = multiRate5.RateName;
            BindGrid();
			RetriveLocalSettings();
		}
        private void PopulateCombos()
        {
            col_TransactionType.DataSource = entTransactions;
            col_TransactionType.DisplayMember = "Name";
            col_TransactionType.ValueMember = "id";
            //Col_Type Default Setting Combos
            objLib.fnFillCombo(ref cmbDefaultCash, cashAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbDefaultSalesAccount,salesAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbDefaultBank, banks, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultBankOnline, banks, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultSalesMan, salesmans, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultDepo,branches, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultPurchaseAccount, purchaseAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbSettingsType, entSettingsTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbServicePurchaseAccount, entServicepurchaseAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbServiceSalesAccount, entServiceSalesAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbDefaultReceiptType, entReceiptTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultPaymentType, entPaymentTypes, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultPurchaseType, entPurchaseTypes, "Description", "id");
            objLib.fnFillCombo(ref cmbDefaultSalesType, entSalesTypes, "Description", "id");


            objLib.fnFillCombo(ref cmbRateSelection, entRateSelections, "Name", "id");

            objLib.fnFillCombo(ref cmbDefaultSalesReturn, entSalesReturnAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbDefaultPurchaseReturn, entPurchaseReturnAccounts, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbDefaultCashier, entDefaultCashier, "Name", "id");
            SettingsDbEntities sdb = new SettingsDbEntities();
			objLib.fnFillCombo(ref cmbLanguage, sdb.Languages.Where(x=>x.id == 1 || x.id==2).ToList(), "Name", "id");
            objLib.fnFillCombo(ref cmbCalandar, sdb.Calendars.Where(x=>x.id==1 || x.id==2 ).ToList(), "Name", "id");

            objLib.fnFillCombo(ref cmbDefaultPurchaseVATSlab, entVATSlabs, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultSalesVATSlab, entVATSlabs, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultMultirate, entMultirates, "RateName", "id");
        }
        private void populateEntities()
        {
            cashAccounts = aniHelper.GetAccountLedgers(27).OrderBy(x => x.LedgerName).ToList(); 
            salesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45).OrderBy(x=>x.id).ToList();
            purchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53).OrderBy(x => x.id).ToList();
            entSalesReturnAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45).OrderBy(x => x.id).ToList();
            entPurchaseReturnAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 53).OrderBy(x => x.id).ToList();

            entServicepurchaseAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 97).OrderBy(x => x.id).ToList();
            entServiceSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 50).OrderBy(x => x.id).ToList();
            banks = db.Banks.Where(x=>x.Status==1).OrderBy(x => x.id).ToList();
            salesmans = db.Employees.Where(x => x.FK_MVEmployeeTypeID ==(int) ENMVEmployeeType.SalesMan).OrderBy(x => x.id).ToList();
            branches = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.id).ToList();
            entTransactions = db.MasterValues.Where(x => x.FK_MasterTypeID == 13).ToList();

            entDefaultSettings = sdb.ANIDefaultSettings.ToList();
            entSettingsTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSettingsType).ToList();
            entReceiptTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTReceiptType).ToList();
            entPaymentTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTPaymentType).ToList();
            entPurchaseTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTPurchaseType);
            entSalesTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            if (GlobalFunctions.blnShowSalesmanAndServicemansInCashier)
            {
                entDefaultCashier = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                            || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).Where(x => (GlobalFunctions.blnFilterBranchInMasters == false
                            || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entDefaultCashier = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Cashier)
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.Name).ToList();
            }
            entRateSelections = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.RateSelection).ToList();
            entLocalSettings = sdb.LocalSettings.OrderBy(x=>x.id).ToList();

            entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
            Slab entVATSlab = new Slab() { id = 0, Name = MessageKeys.MsgNone };
            entVATSlabs.Insert(0, entVATSlab);

            entMultirates = new List<MultiRate>(GlobalFunctions.entMultirates);
            entMultirates.Add(new MultiRate { id = -1, RateName = "Not Set" });

            entPowerSettings = new List<int>
            {
                (int)ENANISettings.CompanyDocumentsManagement
            };
        }
        private void BindAniSettings()
        {
            dgSettings.DataSource = null;
            bindSettings.DataSource = null;
            dgSettings.AutoGenerateColumns = false;
            bindSettings.DataSource = entANISettings; 
            dgSettings.DataSource = bindSettings;

            dgLocal.DataSource = null;
            bindLocal.DataSource = null;
            dgLocal.AutoGenerateColumns = false;
            bindLocal.DataSource = entLocalSettings;
            dgLocal.DataSource = bindLocal;
        }
        private void BindGrid()
        {
            BindAniSettings();
            dgDecimal.AutoGenerateColumns = false;
            bindDecimalSettings.DataSource = entANIDecimalSettings;
            dgDecimal.DataSource = bindDecimalSettings;
            dgVariables.AutoGenerateColumns = false;
            bindVariables.DataSource = entANIVariables;
            dgVariables.DataSource = bindVariables;
            

        }
        private void RefreshAniSettings()
        {
            if (chkAll.Checked)
            {
                entANISettings = db.ANISetings.Where(x=>x.istatus==1).OrderBy(x=>x.DisplayPosition).ToList();
                if (txtSearch.Text.Trim() != "")
                {
                    entANISettings = db.ANISetings.Where(x =>
                        x.istatus==1 && (
                        x.SettingsName.ToUpper().Contains(txtSearch.Text.ToUpper())
                        || x.ToolTip.ToUpper().Contains(txtSearch.Text.ToUpper())
                        )
                        ).OrderBy(x=>x.DisplayPosition).ToList();
                }

            }
            else
            {
                if (cmbSettingsType.SelectedValue == null) { return; }
                int iSettingsType = cmbSettingsType.SelectedValue.ToString().ToInt32();
                entANISettings = db.ANISetings.Where(x => x.istatus == 1 && x.FK_SettingsType == iSettingsType).OrderBy(x => x.DisplayPosition).ToList();
            }
            if (GlobalFunctions.iCurrentEdition == (int)ENEditions.BasicEdition)
            {
                //MultiBranch
                entANISettings = entANISettings.Where(x => x.id !=(int)ENANISettings.MultiBranch).ToList();
                entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.LockBranch).ToList();
                entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.FilterBranchInMasters).ToList();
                entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.BranchWiseSeries).ToList();
                entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.DataSync).ToList();
                entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.UserwiseBranch).ToList();

                ////Serial Number
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.SerialNumberTracking).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.AlternateSerialNumber).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.SkipValidationofSerialNumberInput).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.SkipValidationofSerialNumberOutPut).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.SuggestSerialNumber).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.SerialNumberBarcodeReading).ToList();
                //entANISettings = entANISettings.Where(x => x.id != (int)ENANISettings.EditSerialNumberAfterReading).ToList();
            }
            if (GlobalFunctions.POSMode)
                ApplyPOSModeANISettings();
            if(!blnIsPowerUser)
                entANISettings.RemoveAll(x => entPowerSettings.Contains(x.id));
            BindAniSettings();
        }
        public void SelectButtonModuleGlobal()
        {
            tbSettings.SelectedTab = tabModule;
            btnModule.BackColor = Color.White;
            btnModule.ForeColor = Color.FromArgb(61, 77, 125);
            btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor= btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnModule.Top;
            txtSearch.Focus();
        }
        public void SelectButtonGeneralGlobal()
        {
            tbSettings.SelectedTab = tbpGeneralSettings;
            btnGeneralGlobal.BackColor = Color.White;
            btnGeneralGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnGeneralGlobal.Top;
            txtSearch.Focus();
        }
        private void SelectButtonDefaultGlobal()
        {
            tbSettings.SelectedTab = tbpDefaultSettings;
            btnDefaultGlobal.BackColor = Color.White;
            btnDefaultGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnDefaultGlobal.Top;
        }
        private void SelectButtonDecimalGlobal()
        {
            tbSettings.SelectedTab = tbpDecimalSettings;
            btnDecimalGlobal.BackColor = Color.White;
            btnDecimalGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnDecimalGlobal.Top;
        }
        private void SelectButtonVariablesGlobal()
        {
            tbSettings.SelectedTab = tbpVariableSettings;
            btnVariablesGlobal.BackColor = Color.White;
            btnVariablesGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnVariablesGlobal.Top;
        }
        private void SelectButtonDisplayGlobal()
        {
            tbSettings.SelectedTab = tabDisplayGlobal;
            btnDisplayGlobal.BackColor = Color.White;
            btnDisplayGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnVariablesGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnDisplayGlobal.Top;
        }
        private void SelectButtonOtherGlobal()
        {
            tbSettings.SelectedTab = tbOther;
            btnOtherGlobal.BackColor = Color.White;
            btnOtherGlobal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnDisplayLocal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnDisplayLocal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnOtherGlobal.Top;
        }
        private void SelectButtonDisplayLocal()
        {
            tbSettings.SelectedTab = tbpDisplay;
            btnDisplayLocal.BackColor = Color.White;
            btnDisplayLocal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnGeneralLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnGeneralLocal.ForeColor = Color.White;
            btnSelected.Top = btnDisplayLocal.Top;
        }
        private void SelectButtonGeneralLocal()
        {
            tbSettings.SelectedTab = tabGeneralLocal;
            btnGeneralLocal.BackColor = Color.White;
            btnGeneralLocal.ForeColor = Color.FromArgb(61, 77, 125);
            btnModule.BackColor = btnGeneralGlobal.BackColor = btnDefaultGlobal.BackColor = btnDecimalGlobal.BackColor = btnVariablesGlobal.BackColor = btnDisplayGlobal.BackColor = btnOtherGlobal.BackColor = btnDisplayLocal.BackColor = Color.Transparent;
            btnModule.ForeColor = btnGeneralGlobal.ForeColor = btnDefaultGlobal.ForeColor = btnDecimalGlobal.ForeColor = btnVariablesGlobal.ForeColor = btnDisplayGlobal.ForeColor = btnOtherGlobal.ForeColor = btnDisplayLocal.ForeColor = Color.White;
            btnSelected.Top = btnGeneralLocal.Top;
        }
        #endregion

        #region ControlEvents
        private void btnAdditionalUserTypes_Click(object sender, EventArgs e)
        {
            AdditionalUsertTypeSettingsView view = new AdditionalUsertTypeSettingsView();
            view.ShowDialog();
        }
        private void btnPrintFormats_Click(object sender, EventArgs e)
        {
            PrintFormatNameView view = new PrintFormatNameView();
            view.ShowDialog();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
           
        }
        private void btnFormColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblFormBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblFormBackColor.BackColor = dlg.Color;
            }
        }
        private void btnGrpBoxColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblGrpBoxBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblGrpBoxBackColor.BackColor = dlg.Color;
            }
        }
        private void btnPanelColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblPanelBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblPanelBackColor.BackColor = dlg.Color;
            }
        }
        private void btnButtonColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblButtonColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblButtonColor.BackColor = dlg.Color;
            }
        }
        private void btnTextBackcolor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblTextBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblTextBackColor.BackColor = dlg.Color;
            }
        }
        private void btnTextFocusColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblTextFocusColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblTextFocusColor.BackColor = dlg.Color;
            }
        }
        private void btnGridBackColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblGridBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblGridBackColor.BackColor = dlg.Color;
            }
        }
        private void btnGridLineColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblGridLineColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblGridLineColor.BackColor = dlg.Color;
            }

        }
        private void btnHeaderBackColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblGridHeaderBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblGridHeaderBackColor.BackColor = dlg.Color;
            }
        }
        private void btnHeaderForeColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblGridHeaderForeColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblGridHeaderForeColor.BackColor = dlg.Color;
            }
        }
        private void btnCellBackColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblCellBackColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblCellBackColor.BackColor = dlg.Color;
            }
        }
        private void btnCellForeColor_Click(object sender, EventArgs e)
        {
            dlg.Color = lblCellForeColor.BackColor;
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                lblCellForeColor.BackColor = dlg.Color;
            }
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            atColorSettings.Default.Reset();
            atColorSettings.Default.Save();
            RetriveLocalSettings();
        }
        private void SettingsView_Load(object sender, EventArgs e)
        {
            EnableModulesEditionWise();
            LoadEdition();
            SelectTab();
        }
        private void btnSetDefaultDb_Click(object sender, EventArgs e)
        {
            frmSelectCompany frm = new frmSelectCompany(txtDefaultServer.Text,txtDefaultDatabase.Text);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtDefaultServer.Text = frm.sDefaultServerName;
                txtDefaultDatabase.Text = frm.sDefaultDbName;
            }
        }

        private void btnResetDefaultServer_Click(object sender, EventArgs e)
        {
            txtDefaultServer.Text = "";
            txtDefaultDatabase.Text = "";
        }
        
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            cmbSettingsType.Enabled = !chkAll.Checked;
            txtSearch.Enabled = chkAll.Checked;
            imgSearch.Enabled = chkAll.Checked;
            RefreshAniSettings();
        }

        private void cmbSettingsType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshAniSettings();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                RefreshAniSettings();
                e.Handled = true;
            }
        }
		private void txtSearch_KeyUp(object sender, KeyEventArgs e)
		{
			RefreshAniSettings();
		}
        private void imgSearch_Click(object sender, EventArgs e)
        {
            RefreshAniSettings();
        }
        private void btnVoucherNo_Click(object sender, EventArgs e)
        {
            VoucherNoSettingsView view = new VoucherNoSettingsView();
            view.ShowDialog();
        }
        #endregion

        #region Form Events
        private bool SettingsView_atValidate(object source)
        {
            dgSettings.EndEdit();
            dgLocal.EndEdit();
            dgVariables.EndEdit();
            dgDecimal.EndEdit();
            
            foreach (ANISeting setting in entANISettings)
            {
                if (setting.ToolTip==null || setting.ToolTip=="")
                {
                    atMessageBox.Show(MessageKeys.MsgSettingsCaptionCannotBeEmpty);
                    return false;
                }
            }
            return true;
        }
        private void btnEditDefaultNotes_Click(object sender, EventArgs e)
        {
            RichTextEditView view = new RichTextEditView(this);
            view.TextData = txtDefaultNotes.Rtf;
            if (view.ShowDialog() == DialogResult.OK)
                txtDefaultNotes.Rtf = view.TextData;
        }
        private void btnUp_Click(object sender, EventArgs e)
        {
            try
            {
                if (bindSettings.Count <= 1) return; // one or zero elements

                int position = bindSettings.Position;
                if (position <= 0) return;  // already at top

                bindSettings.RaiseListChangedEvents = false;

                ANISeting current = (ANISeting)bindSettings.Current;
                bindSettings.Remove(current);

                position--;

                bindSettings.Insert(position, current);
                bindSettings.Position = position;

                bindSettings.RaiseListChangedEvents = true;
                bindSettings.ResetBindings(false);
            }
            catch (Exception)
            {

            }
        }
        private void btnDown_Click(object sender, EventArgs e)
        {
            try
            {
                if (bindSettings.Count <= 1) return; // one or zero elements

                int position = bindSettings.Position;
                if (position == bindSettings.Count - 1) return;  // already at bottom

                bindSettings.RaiseListChangedEvents = false;

                ANISeting current = (ANISeting)bindSettings.Current;
                bindSettings.Remove(current);

                position++;

                bindSettings.Insert(position, current);
                bindSettings.Position = position;

                bindSettings.RaiseListChangedEvents = true;
                bindSettings.ResetBindings(false);
            }
            catch (Exception) { }
        }
        private void btnNepalicalendarSettings_Click(object sender, EventArgs e)
        {
            atNepaliDateConverter.addEditNepaliMonths();
        }
        private void cmbCalandar_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbCalandar.SelectedValue.ToString2().ToInt32() == 2)
            {
                btnNepalicalendarSettings.Visible = true;
            }
            else
            {
                btnNepalicalendarSettings.Visible = false;
            }
        }
        private void btnEmailTemplate_Click(object sender, EventArgs e)
        {
            EmailTemplateView frm = new EmailTemplateView();
            frm.ShowDialog();
        }
        private void btnChequeReminder_Click(object sender, EventArgs e)
        {
            ChequeReminderSettingsView frm = new ChequeReminderSettingsView();
            frm.Show();
        }
        private void btnDocumentReminder_Click(object sender, EventArgs e)
        {
            DocumentReminderSettingsView frm = new DocumentReminderSettingsView();
            frm.Show();
        }
        private void btnModule_Click(object sender, EventArgs e)
        {
            SelectButtonModuleGlobal();
        }
        private void btnModuleGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonGeneralGlobal();
        }
        private void btnDefaultGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonDefaultGlobal();
        }
        private void btnDecimalGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonDecimalGlobal();
        }
        private void btnVariablesGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonVariablesGlobal();
        }
        private void btnDisplayGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonDisplayGlobal();
        }
        private void btnOtherGlobal_Click(object sender, EventArgs e)
        {
            SelectButtonOtherGlobal();
        }
        private void btnDisplayLocal_Click(object sender, EventArgs e)
        {
            SelectButtonDisplayLocal();
        }
        private void btnModuleLocal_Click(object sender, EventArgs e)
        {
            SelectButtonGeneralLocal();
        }
        private void SettingsView_Activated(object sender, EventArgs e)
        {
            
        }
        private void btnAssignShortcuts_Click(object sender, EventArgs e)
        {
            atACC.Common.AssignShortCutView frm = new AssignShortCutView();
            frm.ShowDialog();
        }
        private void btnSMSSettings_Click(object sender, EventArgs e)
        {
            SMSSettingsView frm = new SMSSettingsView();
            frm.ShowDialog();
        }
        private void btnNewBank_Click(object sender, EventArgs e)
        {
            UI.UIClasses.UICommon.fnActivateDialog("ERP.ADM.Masters", "atACC.ADM.Masters.BankView");
            populateEntities();
            objLib.fnFillCombo(ref cmbDefaultBank, banks, "Name", "id");
            objLib.fnFillCombo(ref cmbDefaultBankOnline, banks, "Name", "id");
        }
        private void btnNewSalesman_Click(object sender, EventArgs e)
        {
            UI.UIClasses.UICommon.fnActivateDialog("ERP.ADM.Masters", "atACC.ADM.Masters.EmployeeView");
            populateEntities();
            objLib.fnFillCombo(ref cmbDefaultSalesMan, salesmans, "Name", "id");
        }
        #endregion

        #region Unique Constraints
        private void btnadduniqueLedger_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ANI_AccountLedger ADD CONSTRAINT UC_LedgerName UNIQUE (LedgerName)");
                atMessageBox.Show("Enabled Account ledger unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueLedger_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ANI_AccountLedger DROP CONSTRAINT UC_LedgerName");
                atMessageBox.Show("Disabled Account ledger unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueconstraint_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Party ADD CONSTRAINT IX_TB_ADM_Party_NameUnique UNIQUE (Name)");
                atMessageBox.Show("Enabled party unique naming.");
            }
            catch(Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueconstraint_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Party DROP CONSTRAINT IX_TB_ADM_Party_NameUnique");
                atMessageBox.Show("Disabled party unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Supplier ADD CONSTRAINT IX_TB_ADM_Supplier_Name_Unique UNIQUE (Name)");
                atMessageBox.Show("Enabled supplier unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueSupplier_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Supplier DROP CONSTRAINT IX_TB_ADM_Supplier_Name_Unique");
                atMessageBox.Show("Disabled supplier unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueAgent_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Agent ADD CONSTRAINT IX_TB_ADM_Agent_name UNIQUE (Name)");
                atMessageBox.Show("Enabled agent unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueAgent_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Agent DROP CONSTRAINT IX_TB_ADM_Agent_name");
                atMessageBox.Show("Disabled agent unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery(" ALTER TABLE TB_ADM_Employee ADD CONSTRAINT UC_EmployeeName unique(Name)");
                atMessageBox.Show("Enabled employee unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueEmployee_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_Employee DROP CONSTRAINT UC_EmployeeName");
                atMessageBox.Show("Disabled employee unique naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueBatch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery(" ALTER TABLE TB_ADM_ProductBatch ADD CONSTRAINT UC_BatchCode unique(BatchCode)");
                atMessageBox.Show("Enabled unique Batch Code.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueBatch_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_ProductBatch DROP CONSTRAINT UC_BatchCode");
                atMessageBox.Show("Disabled unique Batch Code.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnadduniqueName_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery(" ALTER TABLE TB_ADM_ProductBatch ADD CONSTRAINT UC_BatchName unique(BatchName)");
                atMessageBox.Show("Enabled unique Batch naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void btnremoveuniqueBatchName_Click(object sender, EventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                _sqlhelper.ExecuteNonQuery("ALTER TABLE TB_ADM_ProductBatch DROP CONSTRAINT UC_BatchName");
                atMessageBox.Show("Disabled unique Batch naming.");
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }







        #endregion

        

        
    }
}
