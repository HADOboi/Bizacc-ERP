using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.EntityClient;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Data;
using atACCFramework.Common;
using System.Management;
using LocalORM;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Data.Objects;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using atACCFramework.BaseClasses;
using System.Data.SqlServerCe;
using atACC.UI.UIClasses;

namespace atACC.Common
{
    public static  class GlobalFunctions
    {
        #region Private Variables
        private static string _CompanyName;
        private static string _CompanyAddress;
        private static string _LoginUser;
        private static string _LoginLocation;
        public static bool boolSubScriptionExpired;
        public static bool boolIsClientSystem;
        private static int _CurrentFiscalPeriodID;
        private static int _CurrentMonthID;
        public static string BuildVersion = "";
        public static string DatabaseVersion = "";
        public static string SettingsDbVersion = "";
        public static int iCurrentRegistrationMode;
        public static int iCurrentEdition;
        public static List<int> entCurrentLocations;
        public static List<int> entCurrentUserAccountGroups;
        public static FinanPeriod financialPeriod;
        public static bool AutoLogOut;
        #endregion
		#region Private Functions
		private static bool isValidDataType(string dataType)
		{
			bool isValid = false;
			switch(dataType)
			{
				case "System.Nullable`1[System.Double]":
					isValid = true;
					break;
				case "System.Nullable`1[System.Decimal]":
					isValid = true;
					break;
				case "System.Nullable`1[System.Int16]":
					isValid = true;
					break;
				case "System.Nullable`1[System.Int32]":
					isValid = true;
					break;
				case "System.Nullable`1[System.Int64]":
					isValid = true;
					break;
				case "System.Nullable`1[System.Boolean]":
					isValid = true;
					break;
				case "System.Nullable`1[System.DateTime]":
					isValid = true;
					break;
				case "System.Boolean":
					isValid = true;
					break;
				case "System.Int16":
					isValid = true;
					break;
				case "System.Int32":
					isValid = true;
					break;
				case "System.Int64":
					isValid = true;
					break;
				case "System.String":
					isValid = true;
					break;
				case "System.Decimal":
					isValid = true;
					break;
				case "System.Double":
					isValid = true;
					break;
			}
			return isValid;
		}

        #endregion
        #region SeconDisplay
        public static SecondDisplayView frmSecond;
        public static List<POSDTL> entPOSDtls;
        public static decimal dcmCurrentBillAmount;
        public static string sSecondDispNumberFormat;
        public static string sSecondDispQtyFormat;
        #endregion
        #region public variables
        public static bool blnRefreshNotification;
        public static string sAutoBackupPath;
        public static string sAutoBackupLocalPath;
        public static bool blnIsAdmin = false;
        public static bool blnBackupWhileLogin;
        public static bool blnPopupSelectionForBatchUnitMultiRate;
        public static bool blnBackupWhileLogoff;
        public static int iBackupLimit;
        
        public static bool blnHideBackupWindow;
        public static DateTime dtInstallationDate;
        public static bool blnDisableSequenceConfiguration;
        public static bool blnDataSync;
        public static string ReportAmountFormat;
        public static string ReportQtyFormat;
        public static string NmChar = "N";
        public static int iSalesAccountID = 30;
        public static int iSalesReturnAccountID = 31;
        public static int iPurchaseAccountID = 33;
        public static int iPurchaseReturnAccountID = 34;
        public static bool blnQuickVoucherReview;
        public static int CompanyNoofDecimals;
        public static int CompanyNoofDecimalsQty;
		public static string ServerName;
        public static string DatabaseName;
        public static string DbUserName="";
        public static string DbPassword="";
        public static List<ANIDecimalSetting> ANIDecimalSettings;
        public static List<ANIDefaultSetting> ANIDefaultSettings;
        public static List<ANISeting> ANISettings;
        public static List<LocalSetting> entLocalSetting;
        public static List<LocalVariable> entLocalVariable;
        public static List<ANIVariable> entANIVariables;
        public static List<LoginSettingsMapping> entLoginSettingMap;
        public static DateTime dtFinancialFromDate;
        public static DateTime dtFinancialToDate;
        public static DataTable dtUserTypes1;
        public static DataTable dtUserTypes2;
        public static DataTable dtUserTypes3;
        public static DataTable dtUserTypes4;
        public static string entityConnectionString;
        public static string hotelEntityConnectionString;
        public static string productionEntityConnectionString;
        public static string CRMEntityConnectionString;
        public static int iMVRateSelection = 0;
        public static string sSqlAuthenticationConnectionString = "";
        public static string sWindowsAuthenticationConnectionString = "";
        public static bool blnRateWiseBarcodeReading = false;
		public static bool blnGenerateSalesRateFromPurchase = false;
        public static string strSalesRateLessthanMinimumSalesRate = "";
        public static string strSalesRateLessthanPurchaseRate = "";
        public static string strNegetiveStock = "";
        public static string strNegetiveStockRowWise = "";
        public static string strDuplicateProduct = "";
        public static string strDayLimitExceeded = "";
        public static string strMultiUnitName = "";
        public static string strMultiUnitName2 = "BOX";
        public static int iBatchExpiryDays = -1;
        public static int iLoginSalesManID;
		public static bool blnDisableRecoveryOfUnsavedData;
        public static bool blnDepoWiseStockLevel = false;
        public static bool blnModernDashboard = false;
        public static bool blnEnableWac = false;
        public static bool blnEnableMaterialIssue = false;
        public static bool blnCallSalesOrderInPOAndPI = false;
        public static bool blnLockBranch = false;
        public static bool blnFilterBranchInMasters = false;
        public static bool blnUserField1InItemSearch = false;
        public static bool blnUserField2InItemSearch = false;
        public static bool blnUserField3InItemSearch = false;
        public static bool blnUserField4InItemSearch = false;
        public static bool blnUserField5InItemSearch = false;
        public static bool blnUserField6InItemSearch = false;
        public static bool blnUserField7InItemSearch = false;
        public static bool blnUserField8InItemSearch = false;
        public static bool blnUserField9InItemSearch = false;
        public static bool blnUserField10InItemSearch = false;
        
        public static bool blnMobileIntegration = false;
        public static bool blnCreditCardNumberNotMandatory = false;
        public static bool blnAdminVerificationBeforeDeleting = false;
        public static bool blnShowSalesmanAndServicemansInCashier = false;
        public static bool blnBatchSelectionInPOS = false;
        public static bool blnEnableEwayBilling = false;
        public static bool blnlocationWiseVoucherSeries = false;
        public static bool blnSalesToEmployee = false;
        public static bool blnMultiBranchManagement = false;
        public static bool blnEnableDuplicateProductNameCreation = false;
        public static bool blnEnableDotmatrixInvoicePrinting = false;
        public static bool blnShowAgentInPurchaseInvoice = false;
        public static bool blnAgentCommissionInPurchaseInvoice = false;
        public static bool blnAgentCommissionInSalesInvoice = false;
        public static bool blnIntegratePRSCartMobileApp = false;
        public static bool blnEnableSalesmanCommissionInSales = false;
        public static bool blnCashCardAutoPostingInPOS = false;
        public static bool blnSerialNumberTracking = false;
        public static bool blnAlternateSerialNumber = false;
        public static bool blnSkipValidationofSerialNumberInput = false;
        public static bool blnSkipValidationofSerialNumberOutPut = false;
        public static bool blnSuggestSerialNo = false;
        public static bool blnSerialNumberBarcodeReading = false;
        public static bool blnEditSerialNumberAfterReading = false;
        public static bool blnAdditionalUnitAndRateInProductSearch = false;
        public static bool blnPartyNameInSalesHistory = false;
        public static bool blnSupplierNameInPurchaseHistory = false;
        public static bool blnDeleteOrderFromMobileAfterInvoice = false;
        public static bool blnPaymentTerminal = false;
        public static string strPaymentRequestURL = "";
        public static string strPaymentVerifyURL = "";
        public static bool blnUseNote5forHijriDate = false;
        public static bool blnArabicAccountNameAndGroupName = false;
        public static bool blnSupplierProduct = false;
        public static bool blnConfirmationForEmail = false;
        public static bool blnDisableGraphInDashboard = false;
        public static bool blnProfitMarginAndMarkUpInPurchaseInvoice = false;
        public static bool blnProfitMarginAndMarkUpInSalesInvoice = false;
        public static bool blnAllocatePurchaseAgainstNegativeQuantity = false;
        public static string blnMinimumSalesrateWarningCalculationOn ="";
        public static bool blnCashOrCreditinSalesInvoice = false;
        public static bool blnAddnlAmountinSalesTransactions = false;
        public static bool blnInclAddnlAmountinSalesTransactions = false;
        public static bool blnSalesTracking = false;
        public static bool blnRemarksMandatoryInSales = false;
        public static bool blnAutoPopupComboSearchWindow = false;
        public static int iNoOfClients = 5;
        public static bool blnEnableCurrencyInCompanyMaster = false;
        public static bool blnMultirateInLoyaltyCustomer = false;
        public static bool blnAdditionalSpecialDiscount = false;
        public static bool blnItemNoteBarcodeReadingInStockTransfer = false;
        public static bool blnCreditCardPaymentInReconcilation = false;
        public static bool blnUpdatePurchaseRatefromPurchaseOrder = false;
        public static bool blnGenerateQRCodeWhilePrintingSalesInvoice = false;
        public static bool blnBlockDuplicateReferenceNoInPurchase = false;
        public static bool blnBlockDuplicateModeinSales = false;
        public static bool blnBranchWiseQRCode = false;
        public static bool blnShowManufAndExpiryDateInBarcodePrinter = false;
        public static bool blnGenerateSalesForProjectUsingPurchase = false;
        public static bool blnShowDepotWiseStockInTransactions = false;
        public static bool blnSpecialRounOff = false;
        public static bool blnAllowZeroRate = false;
        public static bool blnProjectAsJobCard = false;
        public static bool blnPOSForRestaurants = false;
        public static bool blnEnterPartynameBeforeHold = false;
        public static string strProductCodeForRateFromBarcode;
        public static bool blnGenerateProductionReceiptFromSales = false;
        public static bool blnAdditionalQtyInProduction = false;
        public static int iRefreshDBInterval = 5;
        public static bool blnSelectAccountUsingDescriptionInTransactions = false;
        public static bool blnCreateStockReceiptAfterStockTransfer = false;
        public static bool blnShowAllBranchesInReports = false;
        public static bool blnGroupWiseAllocationInReceiptAndPayment = false;
        public static bool blnBlockInventoryTransactionInMainBranch = false;
        public static bool blnMultiSanctioningLevelPurchaseEstimation = false;
        public static bool blnMultiSanctioningLevelPurchaseOrder = false;
        public static bool blnSalesmanMandatoryInSales = false;
        public static bool blnEInvoicingPhase2 = false;
        public static bool blnEInvoicingPhase2ManualB2CSubmit = false;
        public static bool blnRoundAmountToCompDecl = false;
        public static bool blnCompanyDocumentManagement = false;
        public static bool blnCardCommision = false;

        #region AccountIDs
        public static int accOpeningStock = 36;
        #endregion
        #region Settings Variables
        public static bool blnAnyKeySearch;
        public static bool blnCreateNewProductFromPurchases;
        public static bool blnCreateNewProductFromSales;
        public static bool blnDescriptionInItemSearch;
        public static bool blnDescriptionBasedSearching;
        public static bool blnSanctioningRequiredInOpeningStock ;
		public static bool blnSanctioningRequiredInExcess ;
		public static bool blnSanctioningRequiredInShortage ;
		public static bool blnSanctioningRequiredInDamage ;
		public static bool blnSanctioningRequiredInOpeningBalance ;
		public static bool blnSanctioningRequiredInJournalEntry ;
		public static bool blnSanctioningRequiredInCreditNote ;	
		public static bool blnSanctioningRequiredInDebitNote ;
		public static bool blnSanctioningRequiredInPurchaseOrder ;
		public static bool blnSanctioningRequiredInPurchaseEstimation ;
		public static bool blnSanctioningRequiredInMaterialReceipt;
		public static bool blnSanctioningRequiredInPurchaseInvoice ;
		public static bool blnSanctioningRequiredInPurchaseReturn ;
		public static bool blnSanctioningRequiredInSalesOrder ;	
		public static bool blnSanctioningRequiredInSalesEstimation ;
		public static bool blnSanctioningRequiredInDeliveryNote ;	
		public static bool blnSanctioningRequiredInSalesInvoice ;
		public static bool blnSanctioningRequiredInSalesReturn ;
		public static bool blnSanctioningRequiredInCashVoucher ;
		public static bool blnSanctioningRequiredInBankVoucher ;
		public static bool blnSanctioningRequiredInWAC ;
        public static bool blnSanctioningRequiredInFloorSales ;
		public static bool blnSanctioningRequiredInCounterSales; 
		public static bool blnSanctioningRequiredInServicePurchaseInvoice ;
		public static bool blnSanctioningRequiredInServiceSalesInvoice ;
		public static bool blnSanctioningRequiredInServicePurchaseOrder ;
        public static bool blnSanctioningRequiredInServiceSalesOrder;


        public static bool blnConformWindowClose = false;
        public static bool blnSalesBySalesMan = false;
        public static bool blnShowServiceManInServiceInvoices = false;
        public static bool blnShowAgentInSales = false;
        public static bool blnShowDoctorInSales = false;
        public static bool blnShowMobileInSales = false;
        public static bool blnShowMobileNumberInServices = false;
        public static bool blnShowCardNumberInSales = false;
        public static bool blnSubDepo = false;
        public static bool blnMultiCurrency=false;
        public static bool blnShowPurchaseRateWhileSelling = false;
        public static bool blnBatch = false;
        public static bool blnUnit = false;
        public static bool blnMultiRate = false;
        public static bool blnUserType1 = false;
        public static bool blnUserType2 = false;
        public static bool blnUserType3 = false;
        public static bool blnUserType4 = false;
        public static bool blnItemNote = false;
        public static bool blnVAT = false;
        public static bool blnTax1 = false;
        public static bool blnTax2 = false;
        public static bool blnTax3 = false;
        public static bool blnGST = false;
        public static bool blnSpecialDiscount = false;
        public static bool blnSlabDiscount = false;
        public static bool blnAddnlDiscount = false;
        public static bool blnExiseDuty = false;
        public static bool blnAddnlTax = false;
		public static bool blnKeralaFloodCess = false;
        public static bool blnTransactionAnalysis = false;
        public static bool blnProductInfoToolTip = false;
        public static bool blnAddnlRoundoffInPurchase = false;
        public static bool blnAddnlRoundoffInSales = false;
        public static bool blnVoucherCancelling = false;
        public static bool blnAmountEditingInPurchase = false;
        public static bool blnAmountEditingInSales = false;
        public static bool blnFreeReceipts = false;
        public static bool blnFreeIssues = false;
        public static bool blnPartyNameInSales = false;
        public static bool blnPartyNameInPurchase = false;
        public static bool blnDueDaysForPayables = false;
        public static bool blnDueDaysForReceivables = false;
        public static bool blnPartiesInPurchase = false;
        public static bool blnSuppliersInSales = false;
        public static bool blnSalesManInSalesInvoiceGrid = false;
        public static bool blnPartyInfoToolTip = false;

        public static bool blnShowPurchaseType = false;
        public static bool blnShowSalesType = false;
        public static bool blnShowReceiptType = false;
        public static bool blnShowPaymentType = false;

        public static bool blnCounterSales = false;
        public static bool blnFloorSales = false;
        public static bool blnService = false;
        public static bool blnBudget = false;
        public static bool blnTAX1inReceiptAndPayment = false;
        public static bool blnTAX2inReceiptAndPayment = false;
        public static bool blnTAX3inReceiptAndPayment = false;
        public static bool blnVATinReceiptAndPayment = false;
        public static bool blnGSTinReceiptAndPayment = false;
        public static bool blnDiscountinReceiptAndPayment = false;
        public static bool blnBillWiseAllocationinReceiptAndPayment = false;
        public static bool blnBillWiseAllocationinCreditAndDebitNote = false;
        public static bool blnTAX1inService = false;
        public static bool blnTAX2inService = false;
        public static bool blnTAX3inService = false;
        public static bool blnVATinService = false;
        public static bool blnGSTinService = false;
        public static bool blnSlabDiscountinService = false;
        public static bool blnSpecialDiscountInService = false;
        public static bool blnAdditionalDiscountInService = false;
        public static bool blnExciseDutyInService = false;
        public static bool blnAddnlTaxinService = false;
        public static bool blnAddnlRoundoffinService = false;
        public static bool blnPartyNameinServicePurchase = false;
        public static bool blnPartyNameinServiceSales = false;
        public static bool blnInclusiveAmountinReceiptAndPayment = false;
		public static bool blnInclusiveRateInPurchase = false;
		public static bool blnInclusiveRateInSales = false;
		public static bool blnInclusiveRateInCreditDebitNote = false;
		public static bool blnInclusiveRateInServicePurchase = false;
		public static bool blnInclusiveRateInServiceSales = false;
        public static bool blnPrintPreview = false;
        public static bool blnUnitWiseRate = false;
        public static bool blnBatchSelection = false;
        public static bool blnFinalRateBilling = false;
        public static bool blnShowKeyboardonDoubletap = false;
        public static bool blnShowHandwritingonDoubletap = false;
        public static bool blnEnablePoleDisplay = false;
        public static bool blnShowRateEditWindow = false;
        public static bool blnShowPrintDialog = false;
        public static bool blnShowKeyboardOnTouching = false;
        public static bool blnEnableLoyaltyCard = false;
        public static bool blnSendEmailWhileClosingSession = false;
        public static bool blnSendEmailWhileSavingSales = false;
        public static bool blnSendEmailWhileSavingPurchase = false;
        public static bool blnShowProfitinSales = false;
        public static bool blnSubmitPendingEInvoice = false;
        public static bool blnEnablePromotion = false;
        public static bool blnUserTypeInPOS = false;

        public static string strExportPath = "";
        
           
        public static bool blnProductImageInItemSearch = false;
        public static bool blnProductImageInPOSButton = false;

        public static string strIdleDisplayText1 = "";
        public static string strIdleDisplayText2 = "";

        public static bool blnEnableMaterialReceipt = false;
        public static bool blnEnablePurchaseOrder = false;
        public static bool blnEnablePurchaseEstimation = false;
        public static bool blnEnableDeliveryNote = false;
        public static bool blnEnableSalesOrder = false;
        public static bool blnEnableSalesEstimation = false;
        public static bool blnEnableSalesCosting = false;
        public static bool blnEnableSalesPacking = false;
        public static bool blnEnablePOS = false;
        public static string strBudgetExceeded = "";
		public static string strCreditLimitExceeded = "";
        public static string strSalesmanCreditLimitExceeded = "";
        public static decimal dcQtyRateLimit = 0;

        public static bool blnUsingBarcodePurchase = false;
		public static bool blnPrintWhileSavingPurchase = false;
		public static bool blnPrintBarcodeLabelsPurchase = false;
		public static bool blnShowWacAfterPurchase = false;
		public static bool blnSetFocusToGridPurchase = false;
		public static bool blnPurchaseHistory = false;
		public static bool blnUsingBarcodeSales = false;
		public static bool blnPrintWhileSavingSales = false;
        public static bool blnPrintWhileSavingCashReceipt = false;
        public static bool blnPrintWhileSavingCashPayment = false;
        public static bool blnPrintWhileSavingBankReceipt = false;
        public static bool blnPrintWhileSavingBankPayment = false;
        public static bool blnFormatSelectionInPrint = false;
        public static bool blnInclusiveRateInWAC = false;
        public static bool blnMergeItemWhileUsingBarcode = false;

        public static bool blnSetFocusToGridSales = false;
		public static bool blnSalesHistory = false;
        public static bool blnSessionManagement = false;
        public static bool blnOpeningCashWhileLogin = false;
        public static bool blnPriceCodeInItemSearch = false;
		public static string strSlabDiscountName;
		public static string strSlabExciseDutyName;
		public static string strSlabTAX1Name;
		public static string strSlabTAX2Name;
		public static string strSlabTAX3Name;
		public static string strSlabAdditionalTaxName;
		public static string strSlabVATName;
        public static string strSlabGSTName;
        public static bool blnSaveDirectlyFromQuickPayment;
		public static bool blnUpdateWACCostFromWAC = false;
		public static bool blnUpdateSalesRateFromWAC = false;
		public static bool blnShowBalanceAfterPaymentinWAC = false;
        public static bool blnShowLoyaltyHistoryWhileMobileNumberSelection = false;
        public static bool blnRefreshDatabaseConnection = false;

        public static bool blnUpdatePurchaseRatefromPurchaseInvoice;
		public static bool blnUpdateSalesRatefromSalesInvoice;
        public static bool blnCGSTColumnInPOS=false;
        public static bool blnSGSTColumnInPOS=false;
        public static bool blnIGSTColumnInPOS = false;
        public static bool blnVATColumnInPOS = false;
        public static bool blnDiscountColumnInPOS = false;
        public static bool blnStickerQtyInPurchase = false;
        public static bool blnDataTransfer = false;
        public static bool blnUserWiseBranch = false;
        public static bool blnRateEdit = false;
        public static bool blnPartyVNoInCashPaymentAndBankPayment = false;
        public static bool blnOtherUnitColumnInTransactions = false;
        public static bool blnDisableAdminVerificationForCashDrawerInPOS = false;
        public static bool blnDisableAdminVerificationForDeleteInPOS = false;
        public static bool blnMultiQtyColumnInTransactions = false;
        public static decimal dcMultiQtyRevCF = 16;
        public static bool blnGenerateSalesInvoiceFromPurchaseInvoice = false;
        public static bool blnExcludeReturnTaxFromTotalTaxInSales = false;
        public static bool blnTailoringMeasurementsInParty = false;
        public static bool blnRoundAmountBeforeSum = false;
        public static bool blnInstrumentStatusForOtherBankTransactions = false;
        public static bool blnProductNameAsItemNote = false;
        public static bool blnNotesInRichTextFormat = false;
        public static bool blnDepoinSalesGrid = false;
        public static bool blnShowDNAfterSalesInvoice = false;
        public static bool blnAgentJobInSalesInvoice = false;
        public static bool blnManpowerSupplyManagement = false;
        public static bool blnMulticode= false;
        public static bool blnSubGroupandCategoryinProduct = false;
        public static bool blnBrandinProduct = false;
        public static bool blnStockLevelsinProduct = false;
        #endregion
        #region ANIVariables
        public static string strRoundoffPurchases;
        public static string strRoundoffSaleses;
        public static string strDefaultCaption;
        public static string strSanctioningLevelLimit;
        public static string strProductUserFieldCount;
        #endregion
        #endregion
        #region public properties
        public static bool POSMode { get; set; }
        public static bool IsLocalDB { get; set; }
        public static int iLastSelectedGroupIDinProduct;
        public static string UserType1Caption { get; set; }
        public static string UserType2Caption { get; set; }
        public static string UserType3Caption { get; set; }
        public static string UserType4Caption { get; set; }

        public static string UserType5Caption { get; set; }
        public static string UserType6Caption { get; set; }
        public static string UserType7Caption { get; set; }
        public static string UserType8Caption { get; set; }
        public static string UserType9Caption { get; set; }
        public static string UserType10Caption { get; set; }
        public static string UserType11Caption { get; set; }
        public static string UserType12Caption { get; set; }

        public static string UserField1Caption { get; set; }
		public static string UserField2Caption { get; set; }
		public static string UserField3Caption { get; set; }
		public static string UserField4Caption { get; set; }
        public static string UserField5Caption { get; set; }
        public static string UserField6Caption { get; set; }
        public static string UserField7Caption { get; set; }
        public static string UserField8Caption { get; set; }
        public static string UserField9Caption { get; set; }
        public static string UserField10Caption { get; set; }
        public static string Tax1Caption {get;set;}
        public static string Tax2Caption { get; set; }
        public static string Tax3Caption { get; set; }

        public static string ModeCaption { get; set; }
        public static string TransportCaption { get; set; }
        public static string RRMRNoCaption { get; set; }
        public static string CasesCaption { get; set; }
        public static string DocThruCaption { get; set; }
        public static string Note1Caption { get; set; }
        public static string Note2Caption { get; set; }
        public static string Note3Caption { get; set; }
        public static string Note4Caption { get; set; }
        public static string Note5Caption { get; set; }
        public static string NotesCaption { get; set; }
        public static string ProjectNote1Caption { get; set; }
        public static string ProjectNote2Caption { get; set; }
        public static string ProjectNote3Caption { get; set; }
        public static string ProjectNote4Caption { get; set; }
        public static string ProjectNote5Caption { get; set; }
        public static string ProjectNote6Caption { get; set; }
        public static string ProjectNote7Caption { get; set; }
        public static string ProjectNote8Caption { get; set; }
        public static string ProjectNote9Caption { get; set; }
        public static string ProjectNote10Caption { get; set; }
        public static string ServiceEntryNote1Caption { get; set; }
        public static string ServiceEntryNote2Caption { get; set; }
        public static string ServiceEntryNote3Caption { get; set; }
        public static string ServiceEntryNote4Caption { get; set; }
        public static string ServiceEntryNote5Caption { get; set; }
        public static string ServiceEntryNote6Caption { get; set; }
        public static string ServiceEntryNote7Caption { get; set; }
        public static string ServiceEntryNote8Caption { get; set; }
        public static string ServiceEntryNote9Caption { get; set; }
        public static string ServiceEntryNote10Caption { get; set; }
        public static OEM _oemData { get; set; }
        public static int CurrentFiscalPeriodID
        {
            get { return GlobalFunctions._CurrentFiscalPeriodID; }
            set { GlobalFunctions._CurrentFiscalPeriodID = value; }
        }
        
        public static int CurrentMonthID
        {
            get { return GlobalFunctions._CurrentMonthID; }
            set { GlobalFunctions._CurrentMonthID = value; }
        }
        public static int LoginUserID { get; set; }
        public static int LoginLocationID { get; set; }
        public static int LoginSessionID { get; set; }
        public static string sCompanyName
        {
            get
            {
                if (_CompanyName == "" || _CompanyName == null)
                {
                    _CompanyName = "Company";

                }
                return _CompanyName;
            }
            set { _CompanyName = value; }
        }
        public static string sCompanyAddress
        {
            get
            {
                if (_CompanyAddress == null || _CompanyAddress == "")
                {
                    _CompanyAddress = "Address";
                }
                return _CompanyAddress;
            }
            set { _CompanyAddress = value; }
        }
        public static string sCompanyAddress2 { get; set; }
        public static string sCompanyAddress3 { get; set; }
        public static string sCompanyCity { get; set; }
        public static string sCompanyDistrict { get; set; }
        public static string sCompanyState { get; set; }
        public static string sCompanyCountry { get; set; }
        public static int? iCompanyCountryID { get; set; }
        public static string sCompanyPostalCode { get; set; }
        public static string sCompanyTelephone { get; set; }
        public static string sCompanyMobile { get; set; }
        public static string sCompanyFax { get; set; }
        public static string sCompanyEmail { get; set; }
        public static string sCompanyWebSite { get; set; }
        public static string sCompanyGSTNumber { get; set; }
        public static string sCompanyVATNumber { get; set; }
        public static string sCompanyTax1Number { get; set; }
        public static string sCompanyTax2Number { get; set; }
        public static string sCompanyTax3Number { get; set; }
		public static string sCompanyCurrencySymbol { get; set; }

        public static string sLoginLocation
        {
            get
            {
                if (_LoginLocation == null || _LoginLocation == "")
                {
                    _LoginLocation = "Login Location";
                }
                return _LoginLocation;
            }
            set
            {
                _LoginLocation = value;
            }
        }
        public static string sLoginUserName
        {
            get
            {
                if (_LoginUser == null || _LoginUser == "")
                {
                    _LoginUser = "Login User";
                }
                return _LoginUser;
            }
            set
            {
                _LoginUser = value;
            }
        }
        public static string sfinancialPeriodName;
        public static int CompanyCurrencyID { get; set; }
        public static string LanguageCulture { get; set; }
        public static int CurrentCalendar { get; set; }

        #endregion
        #region public entities
        public static List<MasterValue> entCountries;
        public static List<MasterValue> entStateCodes;
        public static List<MasterType> entAnalysisTypes;
        public static List<MasterValue> entAnalysisValues;
        public static List<MasterValue> entAddorLess;
        public static List<MasterValue> entSalesType;
        public static List<Party> entParties;
        public static List<Branch> entdepoBranches;
        public static List<AccountLedger> entCashorParty;
        public static List<AccountLedger> entSalesAccounts;
        public static List<AccountLedger> entAdjustmentAccounts;
        public static List<CurrencyHDR> entCurrencies;
        public static List<Agent> entAgents;
        public static List<Employee> entSalesMans;
        public static List<Employee> entDoctors;
        public static List<MultiRate> entMultirates;
        public static List<UserType1> entPartyNames;
        public static List<UserType1> entRemarks;
        public static List<ExpressionDTL> entExpressionDTLs;
        public static Bank entDefaultBank;
        public static Bank entDefaultOnlineBank;
        #endregion
        #region Login Settings Variables
        public static bool blnUsrLockVoucherNo;
        public static bool blnUsrLockSalesMan;
        public static bool blnUsrLockDepot;
        public static bool blnUsrLockRateEdit;
        public static bool blnUsrDateLock;
        public static bool blnUsrLockCashAccountInReports;
        public static bool blnUsrLockPurchaseAccount;
        public static bool blnUsrLockSalesAccount;
        public static bool blnUsrLockPurchaseReturnAccount;
        public static bool blnUsrLockSalesReturnAccount;
        public static bool blnUsrLockServicePurchaseAccount;
        public static bool blnUsrLockServiceSalesAccount;
        public static bool blnUsrHideSpecialDiscount;
        public static bool blnUsrHideSlabDiscount;
        public static bool blnUsrHideAdditionalDiscount;
        public static bool blnUsrHidePurchaseRateWhileSelling;
        public static bool blnUsrBlockSalesRateLessThanMinimumSalesRate;
        public static bool blnUsrBlockSalesRateLessThanPurchaseRate;
        public static bool blnUsrBlockNegetiveStock;
        public static bool blnUsrBlockDayLimitExceeded;
        public static bool blnUsrBlockEditingofOtherSalesMansTransactions;

        public static bool blnEnablePrevilegeToCloseOtherUsersSession=false;
        public static bool blnGraphIncomeExpense ;
        public static bool blnGraphSales;
        public static bool blnGraphPurchase;
        public static bool blnGraphAccountGroup;
        public static decimal dcmUserDiscountPercentage;
        public static bool blnCashandBankBalancesInDashboard;
        public static bool blnPartyBalancesInDashboard;
        public static bool blnSupplierBalancesInDashboard;
        public static bool blnReorderReminderInDashboard;
        public static bool blnGraphFastMovingItems;
        public static bool blnAdminVerificationForEditPOSInvoice;
        public static bool blnWacInItemSearch;
        public static bool blnBlockDirectDeliveryNote;
        public static bool blnBlockDirectMaterialReceipt;
        public static bool blnBlockProfitmarginandmarkupinPurchaseInvoice;
        public static bool blnBlockProfitmarginandmarkupinSalesinvoice;
        public static bool blnAdminverificationOnPOSReturn;
        public static bool blnHideRateAndAmountinMaterialReceiptAndDeliveryNote;
        public static bool blnHideRateAndAmountinStockTransfer;
        public static bool blnHideRateAndAmountinStockReceipt;
        public static bool blnHidePOSReportFromPOSWindow;
        public static bool blnAdminVerificationForRemoveProductFromPOSInvoice;
        public static bool blnAutoBundleCreation;
        public static bool blnDiscountVoucherInSalesTransactions;
        public static bool blnLoginUserWiseProductGroup;
        public static bool blnLoginUserWiseAccountGroup;
        public static int iLoginBranchAnalysisType;
        public static int iLoginBranchAnalysisValue;
        public static bool blnStockReceiveReminder;
        public static bool blnReadQtyFromBarcodeInPOS;
        public static short iUsrSanctionLevel;
        #endregion
        #region Global Functions
        public static void SetAccessControl(string sPath)
        {
            try
            {
                string strCmdText = "/C ICACLS \"" + sPath + "\" /GRANT Users:F /T";

                using (System.Diagnostics.Process process = new System.Diagnostics.Process())
                {
                    System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo();
                    startInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                    startInfo.FileName = "cmd.exe";
                    startInfo.Arguments = strCmdText;
                    process.StartInfo = startInfo;
                    process.Start();
                    process.WaitForExit();
                }

            }
            catch { }
        }
        public static string GetZStatus(string status)
        {
            if (status.Contains("Call failed") || status.Contains("Call timed out"))
                return "NOT SUBMITTED";
            else if (status == "NOT_REPORTED" || status == "NOT_CLEARED")
                return "REJECTED";
            else
                return status;
        }
        public static List<MasterValue> getReportFormats()
        {
            using (atACCContextEntities db2 = atContext.CreateContext())
            {
                return db2.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ReportFormat).OrderBy(x => x.id).ToList();
            }

        }
        public static string getReportFormatString(Object _obj)
        {
            if (_obj == null) { return ""; }
            int _id = _obj.ToString().ToInt32();
            using (atACCContextEntities db2 = atContext.CreateContext())
            {
                string sFormat= db2.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ReportFormat
                && x.id==_id
                ).Select(x=>x.Name).SingleOrDefault();
                if(sFormat.Trim()== "Default")
                {
                    return "";
                }
                else if(sFormat.Trim()=="")
                {
                    return "";
                }
                else
                {
                   return sFormat.Substring(6).ToInt32().ToString();
                }
            }
        }
        public static void LoadAutoBackupSettings()
        {
            GlobalFunctions.sAutoBackupPath = "";
            GlobalFunctions.sAutoBackupLocalPath = "";
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                AutoBackup bkp = sdb.AutoBackups.FirstOrDefault();
                if (bkp != null)
                {
                    GlobalFunctions.sAutoBackupPath = bkp.BackupPath;
                    GlobalFunctions.sAutoBackupLocalPath = bkp.LocalBackupPath;
                    GlobalFunctions.blnBackupWhileLogin = bkp.BackupWhileLogin.toBool();
                    GlobalFunctions.blnBackupWhileLogoff = bkp.BackupWhileLogoff.toBool();
                    GlobalFunctions.iBackupLimit = bkp.BackupLimit.toInt32();
                    GlobalFunctions.blnHideBackupWindow = bkp.HideBackupWindow.toBool();
                }
                else
                {
                    GlobalFunctions.sAutoBackupPath = "";
                    GlobalFunctions.sAutoBackupLocalPath = "";
                }
            }
        }
        public static void fnLoadLoginSettings()
        {
            
            atACCContextEntities db = atContext.CreateContext();
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser.FK_RoleID == (int)ENUserRole.Administrators
                || loginUser.FK_RoleID == (int)ENUserRole.BuiltinAdmin || loginUser.FK_RoleID ==(int) ENUserRole.PowerUsers)
            {
                blnIsAdmin = GlobalFunctions2.blnIsAdmin = true;
                blnUsrLockVoucherNo = false;
                blnUsrLockSalesMan = false;
                blnUsrLockDepot = false;
                blnUsrLockRateEdit = false;
                blnUsrDateLock = false;
                blnUsrLockPurchaseAccount = false;
                blnUsrLockSalesAccount = false;
                blnUsrLockCashAccountInReports = false;
                blnUsrLockPurchaseReturnAccount = false;
                blnUsrLockSalesReturnAccount = false;
                blnUsrLockServicePurchaseAccount = false;
                blnUsrLockServiceSalesAccount = false;
                blnUsrHideSpecialDiscount = false;
                blnUsrHideSlabDiscount = false;
                blnUsrHideAdditionalDiscount = false;
                blnUsrHidePurchaseRateWhileSelling = GlobalFunctions2.blnUsrHidePurchaseRateWhileSelling = false;
                
                blnUsrBlockSalesRateLessThanMinimumSalesRate = false;
                blnUsrBlockSalesRateLessThanPurchaseRate = false;
                blnUsrBlockNegetiveStock = false;
                blnUsrBlockDayLimitExceeded = false;
                blnUsrBlockEditingofOtherSalesMansTransactions = false;
                blnEnablePrevilegeToCloseOtherUsersSession = true;
                dcmUserDiscountPercentage = 0;
                blnGraphAccountGroup = true;
                blnGraphIncomeExpense = true;
                blnGraphPurchase = true;
                blnGraphSales = true;
                blnCashandBankBalancesInDashboard = true;
                blnPartyBalancesInDashboard = true;
                blnSupplierBalancesInDashboard = true;
                blnGraphFastMovingItems = true;
                blnReorderReminderInDashboard = true;
                blnAdminVerificationForEditPOSInvoice = false;
                blnWacInItemSearch = true;
                blnBlockDirectDeliveryNote = false;
                blnBlockDirectMaterialReceipt = false;
                blnBlockProfitmarginandmarkupinPurchaseInvoice = false;
                blnBlockProfitmarginandmarkupinSalesinvoice = false;
                blnHideRateAndAmountinMaterialReceiptAndDeliveryNote = false;
                blnHideRateAndAmountinStockTransfer = false;
                blnHideRateAndAmountinStockReceipt = false;
                blnAdminVerificationForRemoveProductFromPOSInvoice = false;
                iUsrSanctionLevel = 0;
                return;
            }
            blnIsAdmin = GlobalFunctions2.blnIsAdmin = false;
            var salesMan = (from login in db.LoginUsers
                            join emp in db.Employees on login.FK_EmployeeID equals emp.id
                            where emp.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan
                            && login.id == GlobalFunctions.LoginUserID
                            select emp
                        ).FirstOrDefault();
            if (salesMan != null)
            {
                iLoginSalesManID = salesMan.id;
            }
            else
            {
                iLoginSalesManID = 0;
            }
            if (loginUser != null)
            {
                dcmUserDiscountPercentage = loginUser.DiscountPercentage.ToDecimal();
            }
            else
            {
                dcmUserDiscountPercentage = 0;
            }
            iUsrSanctionLevel = loginUser.SanctioningLevel ?? 0;
            entLoginSettingMap = db.LoginSettingsMappings.Where(x => x.FK_UserID == GlobalFunctions.LoginUserID).ToList();
            blnUsrLockVoucherNo = GetLoginSetting(ENLogInSettings.LockVoucherNo);
            blnUsrLockSalesMan = GetLoginSetting(ENLogInSettings.LockSalesMan);
            blnUsrLockDepot = GetLoginSetting(ENLogInSettings.LockDepot);
            blnUsrLockRateEdit = GetLoginSetting(ENLogInSettings.LockRateEdit);
            blnUsrDateLock = GetLoginSetting(ENLogInSettings.DateLock);
            blnUsrLockPurchaseAccount = GetLoginSetting(ENLogInSettings.LockPurchaseAccount);
            blnUsrLockSalesAccount = GetLoginSetting(ENLogInSettings.LockSalesAccount);
            blnUsrLockCashAccountInReports = GetLoginSetting(ENLogInSettings.LockCashAccountinReports);
            blnUsrLockPurchaseReturnAccount = GetLoginSetting(ENLogInSettings.LockPurchaseReturnAccount);
            blnUsrLockSalesReturnAccount = GetLoginSetting(ENLogInSettings.LockSalesReturnAccount);
            blnUsrLockServicePurchaseAccount = GetLoginSetting(ENLogInSettings.LockServicePurchaseAccount);
            blnUsrLockServiceSalesAccount = GetLoginSetting(ENLogInSettings.LockServiceSalesAccount);
            blnUsrHideSpecialDiscount = GetLoginSetting(ENLogInSettings.HideSpecialDiscount);
            blnUsrHideSlabDiscount = GetLoginSetting(ENLogInSettings.HideSlabDiscount);
            blnUsrHideAdditionalDiscount = GetLoginSetting(ENLogInSettings.HideAdditionalDiscount);
            blnUsrHidePurchaseRateWhileSelling = GlobalFunctions2.blnUsrHidePurchaseRateWhileSelling = GetLoginSetting(ENLogInSettings.HidePurchaseRateWhileSelling);
            blnUsrBlockSalesRateLessThanMinimumSalesRate = GetLoginSetting(ENLogInSettings.BlockSalesRateLessThanMinimumSalesRate);
            blnUsrBlockSalesRateLessThanPurchaseRate = GetLoginSetting(ENLogInSettings.BlockSalesRateLessThanPurchaseRate);
            blnUsrBlockNegetiveStock = GetLoginSetting(ENLogInSettings.BlockNegetiveStock);
            blnUsrBlockDayLimitExceeded = GetLoginSetting(ENLogInSettings.BlockDaylimitExceeded);
            blnUsrBlockEditingofOtherSalesMansTransactions = GetLoginSetting(ENLogInSettings.BlockEditingOfOtherSalesmansTransactions);
            blnEnablePrevilegeToCloseOtherUsersSession = GetLoginSetting(ENLogInSettings.EnablePrivilegeToCloseOtherUsersSession);
            blnGraphAccountGroup = GetLoginSetting(ENLogInSettings.GraphAccountGroup);
            blnGraphIncomeExpense = GetLoginSetting(ENLogInSettings.GraphIncomeAndExpense);
            blnGraphPurchase = GetLoginSetting(ENLogInSettings.GraphPurchase);
            blnGraphSales = GetLoginSetting(ENLogInSettings.GraphSales);
            blnCashandBankBalancesInDashboard = GetLoginSetting(ENLogInSettings.CashandBankBalancesinDashboard);
            blnPartyBalancesInDashboard = GetLoginSetting(ENLogInSettings.PartyBalancesinDashboard);
            blnSupplierBalancesInDashboard = GetLoginSetting(ENLogInSettings.SupplierBalancesinDashboard);
            blnReorderReminderInDashboard = GetLoginSetting(ENLogInSettings.ReorderReminderinDashboard);
            blnGraphFastMovingItems = GetLoginSetting(ENLogInSettings.GraphFastMovingItems);
            blnAdminVerificationForEditPOSInvoice = GetLoginSetting(ENLogInSettings.AdminVerificationForEditPOSInvoice);
            blnWacInItemSearch = GetLoginSetting(ENLogInSettings.WacInItemSearch);
            blnBlockDirectDeliveryNote = GetLoginSetting(ENLogInSettings.BlockDirectDeliveryNote);
            blnBlockDirectMaterialReceipt = GetLoginSetting(ENLogInSettings.BlockDirectMaterialReceipt);
            blnBlockProfitmarginandmarkupinPurchaseInvoice = GetLoginSetting(ENLogInSettings.BlockProfitmarginandmarkupinPurchaseInvoice);
            blnBlockProfitmarginandmarkupinSalesinvoice = GetLoginSetting(ENLogInSettings.BlockProfitmarginandmarkupinSalesinvoice);
            blnHideRateAndAmountinMaterialReceiptAndDeliveryNote = GetLoginSetting(ENLogInSettings.HiderateandamountcolumninMaterialReceiptandDeliveryNote);
            blnHideRateAndAmountinStockTransfer = GetLoginSetting(ENLogInSettings.HiderateandamountcolumninStockTransfer);
            blnHideRateAndAmountinStockReceipt = GetLoginSetting(ENLogInSettings.HiderateandamountcolumninStockReceipt);
            blnPurchaseHistory = GetLoginSetting(ENLogInSettings.PurchaseHistory);
            blnSalesHistory = GetLoginSetting(ENLogInSettings.SalesHistory);
            blnAdminVerificationForRemoveProductFromPOSInvoice = GetLoginSetting(ENLogInSettings.AdminverificationforremoveproductfromPOSinvoice);
            
        }
        public static bool GetLoginSetting(ENLogInSettings _variable)
        {
            LoginSettingsMapping logMapp = entLoginSettingMap.Where(x => x.FK_LoginSettingID == (int)_variable).SingleOrDefault();
            if (logMapp != null)
            {
                return logMapp.Value.toBool();
            }
            else
            {
                return false;
            }
        }
        public static void GetRdlDecimalFormat()
        {
            try
            {
                using (atACCContextEntities db = atContext.CreateContext())
                {
                    FormatSetting formatSetting = db.FormatSettings.SingleOrDefault();
                    if (formatSetting != null)
                    {
                        ReportAmountFormat = GlobalFunctions2.ReportAmountFormat = formatSetting.FromatForAmountInReport;
                        ReportQtyFormat = GlobalFunctions2.ReportQtyFormat = formatSetting.FromatForQtyReport;
                    }
                    else
                    {
                        ReportAmountFormat = GlobalFunctions2.ReportAmountFormat = "";
                        ReportQtyFormat = GlobalFunctions2.ReportQtyFormat = "";
                    }
                }
                if (ReportAmountFormat.Trim() == "")
                {
                  ReportAmountFormat= GlobalFunctions2.ReportAmountFormat = getFormattedStringForReport(GlobalFunctions.CompanyNoofDecimals);
                }
                if (ReportQtyFormat.Trim() == "")
                {
                    ReportQtyFormat = GlobalFunctions2.ReportQtyFormat = getFormattedStringForReport(GlobalFunctions.CompanyNoofDecimalsQty);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw ex;
            }
        }
        private static string getFormattedStringForReport(int NoofDecimals)
        {
            string s1 = "0.";
            for (int i = 0; i < NoofDecimals; i++)
            {
                s1 += "0";
            }
            return s1 + ";(" + s1 + ")";
        }
        public static List<MenuAccessRights> entMenuAccessRights;
        public static List<MenuDetail> entMenuDetails;
        public static void GenerateEntityConnection()
        {

            string providerName = "System.Data.SqlClient";
            // Initialize the connection string builder for the
            // underlying provider.
            SqlConnectionStringBuilder sqlBuilder =
                new SqlConnectionStringBuilder();

            SettingsDbEntities sdb = new SettingsDbEntities();
            ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();

            // Set the properties for the data source.
            sqlBuilder.DataSource = GlobalFunctions.ServerName;
            sqlBuilder.InitialCatalog = GlobalFunctions.DatabaseName;
            sqlBuilder.IntegratedSecurity = false;
            sqlBuilder.UserID = serverDetail.ServerUserName;
            sqlBuilder.Password = serverDetail.ServerPassword;
            // Build the SqlConnection connection string.
            string providerString = sqlBuilder.ToString();
            if (IsLocalDB)
                providerString = GlobalFunctions.sSqlAuthenticationConnectionString;
            // Initialize the EntityConnectionStringBuilder.
            EntityConnectionStringBuilder entityBuilder =
                new EntityConnectionStringBuilder();

            //Set the provider name.
            entityBuilder.Provider = providerName;

            // Set the provider-specific connection string.
            entityBuilder.ProviderConnectionString = providerString;
            
            // Set the Metadata location.

            entityBuilder.Metadata = @"res://*/atACCModel.csdl|
                            res://*/atACCModel.ssdl|
                            res://*/atACCModel.msl";            
            GlobalFunctions.entityConnectionString = ORMProperties.ConnectionString = entityBuilder.ConnectionString;

            //ProductionORM Connection Sting
            // Initialize the EntityConnectionStringBuilder.
            EntityConnectionStringBuilder productionEntityBuilder =
                new EntityConnectionStringBuilder();

            //Set the provider name.
            productionEntityBuilder.Provider = providerName;

            // Set the provider-specific connection string.
            productionEntityBuilder.ProviderConnectionString = providerString;

            // Set the Metadata location.

            productionEntityBuilder.Metadata = @"res://*/atACCModel2.csdl|
                            res://*/atACCModel2.ssdl|
                            res://*/atACCModel2.msl";
            GlobalFunctions.productionEntityConnectionString = productionEntityBuilder.ConnectionString;

            //Hotel Connection Sting
            // Initialize the EntityConnectionStringBuilder.
            EntityConnectionStringBuilder hotelEntityBuilder =
                new EntityConnectionStringBuilder();

            //Set the provider name.
            hotelEntityBuilder.Provider = providerName;

            // Set the provider-specific connection string.
            hotelEntityBuilder.ProviderConnectionString = providerString;

            // Set the Metadata location.

            hotelEntityBuilder.Metadata = @"res://*/atACCHotelModel.csdl|
                            res://*/atACCHotelModel.ssdl|
                            res://*/atACCHotelModel.msl";

            GlobalFunctions.hotelEntityConnectionString = hotelEntityBuilder.ConnectionString;

            //CRM Connection Sting
            // Initialize the EntityConnectionStringBuilder.
            EntityConnectionStringBuilder crmEntityBuilder =
                new EntityConnectionStringBuilder();

            //Set the provider name.
            crmEntityBuilder.Provider = providerName;

            // Set the provider-specific connection string.
            crmEntityBuilder.ProviderConnectionString = providerString;

            // Set the Metadata location.

            crmEntityBuilder.Metadata = @"res://*/atACCModel3.csdl|
                            res://*/atACCModel3.ssdl|
                            res://*/atACCModel3.msl";

            GlobalFunctions.CRMEntityConnectionString = crmEntityBuilder.ConnectionString;
        }
        public static void fnLoadCompanyDetails()
        {
            //DateTime dt = DateTime.Now;
            //using (atACCContextEntities db = atContext.CreateContext())
            //{
            //    Company company = db.Companies.Single();
            //    sCompanyName = GlobalFunctions2.sCompanyName = company.CompanyName;
            //    sCompanyAddress = GlobalFunctions2.sCompanyAddress = company.Address1;
            //    DatabaseVersion = company.Version;
            //    sCompanyAddress2 = company.Address2;
            //    sCompanyAddress3 = company.Address3;
            //    sCompanyCity = company.City;
            //    sCompanyState = company.State;
            //    sCompanyCountry = company.MasterValue.Name;
            //    iCompanyCountryID = company.FK_Country;
            //    sCompanyPostalCode = company.PostalCode;
            //    sCompanyTelephone = company.Telephone;
            //    sCompanyMobile = company.Mobile;
            //    sCompanyFax = company.Fax;
            //    sCompanyEmail = GlobalFunctions2.sCompanyEmail = company.Email;
            //    sCompanyWebSite = company.WebSite;
            //    sCompanyGSTNumber = company.GSTNumber;
            //    sCompanyVATNumber = company.VATNumber;
            //    sCompanyTax1Number = company.Tax1Number;
            //    sCompanyTax2Number = company.Tax2Number;
            //    sCompanyTax3Number = company.Tax3Number;
            //    BuildVersion = company.Version;

            //    CurrencyHDR currency = db.CurrencyHDRs.Where(x => x.id == company.FK_Currency).SingleOrDefault();
            //    sCompanyCurrencySymbol = currency == null ? "" : currency.Symbol;
            //}
            SqlHelper sqlHelper = new SqlHelper();
            DataTable dtCompany = sqlHelper.FillData(@"select CompanyName,Address1,Version,Address2,
                                                Address3,City,District,State,mv.Name Country,FK_Country,FK_Currency,
                                                PostalCode,Telephone,Mobile,Fax,Email,WebSite,
                                                GSTNumber,VATNumber,Tax1Number,Tax2Number,Tax3Number,Symbol
                                                from TB_ADM_Company com 
                                                join TB_ADM_CurrencyHDR cur on cur.id = FK_Currency
                                                join TB_ADM_MasterValue mv on mv.id = com.FK_Country");
            if (dtCompany.Rows.Count > 0)
            {
                DataRow dr = dtCompany.Rows[0];

                sCompanyName = GlobalFunctions2.sCompanyName = dr["CompanyName"].ToString2();
                sCompanyAddress = GlobalFunctions2.sCompanyAddress = dr["Address1"].ToString2();
                DatabaseVersion = dr["Version"].ToString2();
                sCompanyAddress2 = dr["Address2"].ToString2();
                sCompanyAddress3 = dr["Address3"].ToString2();
                sCompanyCity = dr["City"].ToString2();
                sCompanyDistrict = dr["District"].ToString2();
                sCompanyState = dr["State"].ToString2();
                sCompanyCountry = dr["Country"].ToString2();
                iCompanyCountryID = dr["FK_Country"].ToInt32();
                sCompanyPostalCode = dr["PostalCode"].ToString2();
                sCompanyTelephone = dr["Telephone"].ToString2();
                sCompanyMobile = dr["Mobile"].ToString2();
                sCompanyFax = dr["Fax"].ToString2();
                sCompanyEmail = GlobalFunctions2.sCompanyEmail = dr["Email"].ToString2();
                sCompanyWebSite = dr["WebSite"].ToString2();
                sCompanyGSTNumber = dr["GSTNumber"].ToString2();
                sCompanyVATNumber = dr["VATNumber"].ToString2();
                sCompanyTax1Number = dr["Tax1Number"].ToString2();
                sCompanyTax2Number = dr["Tax2Number"].ToString2();
                sCompanyTax3Number = dr["Tax3Number"].ToString2();
                BuildVersion = dr["Version"].ToString2();
                sCompanyCurrencySymbol = dr["Symbol"].ToString2();
            }
            //MessageBox.Show((DateTime.Now - dt).TotalMilliseconds.ToString());
        }
        public static void fnLoadMasterEntities(atACCContextEntities db)
        {
            ANIHelper aniHelper = new ANIHelper();
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
            entAddorLess = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AddorLess).ToList();
            entCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x => x.Name).ToList();
            entParties = db.Parties
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x => x.Name).ToList();
            entCashorParty =  aniHelper.GetCashorPartyEntity(db);
            entSalesAccounts = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45 && x.id != GlobalFunctions.iSalesReturnAccountID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && x.Status == 1)
                .OrderBy(x => x.LedgerName).ToList();
            entAdjustmentAccounts = db.AccountLedgers.OrderBy(x => x.LedgerName)
                    .Where(x => (x.Visible ?? true) && (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .ToList();
            entCurrencies = db.CurrencyHDRs.ToList();
            entAgents = db.Agents
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .OrderBy(x => x.Name).ToList();
            entSalesMans = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
            entDoctors = db.Employees
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)) && (x.Status == 1))
                .ToList()
                .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.TemporaryDoctor).OrderBy(x => x.Name).ToList();
            entAgents.Add(new Agent() { id = 0, Name = "None" });
            entSalesMans.Add(new Employee() { id = 0, Name = "None" });
            entDoctors.Add(new Employee() { id = 0, Name = "None" });

            entMultirates = db.MultiRates.OrderBy(x => x.id).ToList();
            MultiRate defaultMultirate = new MultiRate();
            defaultMultirate.RateName = GlobalFunctions.strDefaultCaption;
            defaultMultirate.id = 0;
            entMultirates.Add(defaultMultirate);

            entPartyNames = db.SalesHDRs.Select(x => new UserType1 { Name = x.PartysName }).Distinct().ToList();
            entRemarks = db.SalesHDRs.Where(x => x.Remarks != null).Select(x => new UserType1 { Name = x.Remarks }).Distinct().ToList();

            int ibranchtype = (int)ENMVBranchType.Depot;
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                        .Where(x => x.FK_BranchType == ibranchtype && (x.Status == true)).OrderBy(x => x.Name).ToList();

            
            entSalesType = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
            GlobalFunctions2.entFinanPeriod = db.FinanPeriods.Where(x => x.id == GlobalFunctions2.CurrentFiscalPeriodID).SingleOrDefault();
            GlobalFunctions2.entMenuAccessRights = db.MenuAccessRights.Where((MenuAccessRights x) => x.FK_UserID == (int?)LoginUserID).ToList();

            int iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();

            int iDefaultOnlineBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBankOnline).Single().Value.toInt32();
            entDefaultOnlineBank = db.Banks.Where(x => x.id == iDefaultOnlineBankAccount).SingleOrDefault();

            if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
            {
                entStateCodes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesIndia)
                    .OrderBy(x => x.Name).ToList();
            }
            else if (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.UnitedArabEmirates)
            {
                entStateCodes = (db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.StateCodesUAE)).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entStateCodes = new List<MasterValue>();
            }

            //UserWiseAccountGroup
            if (blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin)
            {
                entCurrentUserAccountGroups = new List<int>();
                List<LoginUserAccountGroupMapp> mapps = db.LoginUserAccountGroupMapps
                    .Where(x => x.FK_UserID == GlobalFunctions.LoginUserID).ToList();
                if (mapps != null)
                {
                    foreach (var item in mapps)
                    {
                        entCurrentUserAccountGroups.AddRange(aniHelper.GetAccountGroups(item.FK_AccountGroupID ?? 0).Select(x => x.id).ToList());
                    }
                }
            }

            entExpressionDTLs = db.ExpressionDTLs.ToList();
        }
		public static void fnLoadANILocalSettings()
		{
			SettingsDbEntities sdb = new SettingsDbEntities();
			entLocalSetting = sdb.LocalSettings.ToList();
            entLocalVariable = sdb.LocalVariables.ToList();
			ANIDefaultSettings = sdb.ANIDefaultSettings.ToList();
			GlobalFunctions.LanguageCulture = GlobalFunctions2.LanguageCulture = sdb.Languages.Where(x => x.Active.Value).Select(x => x.Culture).SingleOrDefault();
            GlobalFunctions.CurrentCalendar = GlobalFunctions2.CurrentCalendar = sdb.Calendars.Where(x => x.Status.Value).Select(x => x.id).SingleOrDefault();
			blnPrintPreview = GetLocalSettings((int)ENLocalSettings.PrintPreview);
			blnShowKeyboardonDoubletap = GlobalFunctions2.blnShowKeyboardonDoubletap = GetLocalSettings((int)ENLocalSettings.ShowKeyboardOnDoubleTap);
			blnShowHandwritingonDoubletap = GlobalFunctions2.blnShowHandwritingonDoubletap = GetLocalSettings((int)ENLocalSettings.Showhandwritingondoubletap);
			blnUsingBarcodePurchase = GetLocalSettings((int)ENLocalSettings.UsingBarcodePurchase);
			blnPrintWhileSavingPurchase = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingPurchase);
            blnPrintWhileSavingCashReceipt = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingCashReceipt);
            blnPrintWhileSavingCashPayment = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingCashPayment);
            blnPrintWhileSavingBankReceipt = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingBankReceipt);
            blnPrintWhileSavingBankPayment = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingBankPayment);
			blnPrintBarcodeLabelsPurchase = GetLocalSettings((int)ENLocalSettings.PrintBarcodeLabelsPurchase);
			blnShowWacAfterPurchase = GetLocalSettings((int)ENLocalSettings.ShowWacAfterPurchase);
            blnShowDNAfterSalesInvoice = GetLocalSettings((int)ENLocalSettings.ShowDNAfterSalesInvoice);
            blnSetFocusToGridPurchase = GetLocalSettings((int)ENLocalSettings.SetFocusToGridPurchase);
			blnPurchaseHistory = GetLocalSettings((int)ENLocalSettings.PurchaseHistory);
			blnUsingBarcodeSales = GetLocalSettings((int)ENLocalSettings.UsingBarcodeSales);
			blnPrintWhileSavingSales = GetLocalSettings((int)ENLocalSettings.PrintWhileSavingSales);
			blnSetFocusToGridSales = GetLocalSettings((int)ENLocalSettings.SetFocusToGridSales);
			blnSalesHistory = GetLocalSettings((int)ENLocalSettings.SalesHistory);
            blnEnablePoleDisplay = GetLocalSettings((int)ENLocalSettings.EnablePoleDisplay);
            blnShowRateEditWindow = GetLocalSettings((int)ENLocalSettings.ShowRateEditWindowInPOS);
            blnShowPrintDialog = GlobalFunctions2.blnShowPrintDialog = GetLocalSettings((int)ENLocalSettings.ShowPrintDialog);
            blnSendEmailWhileClosingSession = GetLocalSettings((int)ENLocalSettings.SendEmailWhileClosingSession);
            blnSendEmailWhileSavingSales = GetLocalSettings((int)ENLocalSettings.SendEmailWhileSavingSales);
            blnSendEmailWhileSavingPurchase = GetLocalSettings((int)ENLocalSettings.SendEmailWhileSavingPurchase);
			blnUpdateWACCostFromWAC = GetLocalSettings((int)ENLocalSettings.UpdateWACCostWhileSaving);
			blnUpdateSalesRateFromWAC = GetLocalSettings((int)ENLocalSettings.UpdateSalesRateWhileSavingWAC);
			blnShowBalanceAfterPaymentinWAC = GetLocalSettings((int)ENLocalSettings.ShowBalanceAfterPaymentInPOS);
            strExportPath = GetLocalVariable(ENLocalVariable.ExportPath);
            blnFormatSelectionInPrint = GetLocalSettings((int)ENLocalSettings.FormatSelectionForPrint);
            blnShowLoyaltyHistoryWhileMobileNumberSelection = GetLocalSettings((int)ENLocalSettings.ShowLoyaltyHistoryWhileMobileNumberSelection);
            blnRefreshDatabaseConnection = GetLocalSettings((int)ENLocalSettings.RefreshDatabaseConnection);
            blnShowProfitinSales = GetLocalSettings((int)ENLocalSettings.ShowProfitInSales);
            blnSubmitPendingEInvoice= GetLocalSettings((int)ENLocalSettings.SubmitPendingEInvoices);
            blnMergeItemWhileUsingBarcode = GetLocalSettings((int)ENLocalSettings.MergeItemWhileUsingBarcode);



            using (SettingsDbEntities sdb1 = new SettingsDbEntities())
            {
                PoleDisplay poleDisply = sdb1.PoleDisplays.SingleOrDefault();
                
                strIdleDisplayText1 = poleDisply.IdleDisplayText1;
                strIdleDisplayText2 = poleDisply.IdleDisplayText2;

            }
            blnShowKeyboardOnTouching = GlobalFunctions2.blnShowKeyboardOnTouching = GetLocalSettings((int)ENLocalSettings.ShowKeyboardOnTouching);
		}
        public static int getParity(string name)
        {
            int iparity;
            switch (name)
            {
                case "None":
                    iparity = 0;
                    break;
                case "Odd":
                    iparity = 1;
                    break;
                case "Even":
                    iparity = 2;
                    break;
                case "Mark":
                    iparity = 3;
                    break;
                case "Space":
                    iparity = 4;
                    break;
                default:
                    iparity = 0;
                    break;
            }
            return iparity;
        }
		public static void fnLoadSlabNames()
		{
			using(atACCContextEntities db = atContext.CreateContext())
			{
				var _Slabs = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSlabType).ToList();

				strSlabDiscountName = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.Discount)).SingleOrDefault().Name;
				strSlabExciseDutyName = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.ExciseDuty)).SingleOrDefault().Name;
				strSlabTAX1Name = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.TAX1)).SingleOrDefault().Name;
				strSlabTAX2Name = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.TAX2)).SingleOrDefault().Name;
				strSlabTAX3Name = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.TAX3)).SingleOrDefault().Name;
				strSlabAdditionalTaxName = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.AdditionalTax)).SingleOrDefault().Name;
				strSlabVATName = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.VAT)).SingleOrDefault().Name;
				strSlabGSTName = _Slabs.Where(x => x.id == ((int)ENMVMTSlabType.GST)).SingleOrDefault().Name;
			}
		}
        public static void fnLoadProjectCaptions()
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                MasterValue mvProjectNote1 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note1).SingleOrDefault();
                MasterValue mvProjectNote2 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note2).SingleOrDefault();
                MasterValue mvProjectNote3 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note3).SingleOrDefault();
                MasterValue mvProjectNote4 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note4).SingleOrDefault();
                MasterValue mvProjectNote5 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note5).SingleOrDefault();
                MasterValue mvProjectNote6 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note6).SingleOrDefault();
                MasterValue mvProjectNote7 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note7).SingleOrDefault();
                MasterValue mvProjectNote8 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note8).SingleOrDefault();
                MasterValue mvProjectNote9 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note9).SingleOrDefault();
                MasterValue mvProjectNote10 = db.MasterValues.Where(x => x.id == (int)ENMVProjectFields.Note10).SingleOrDefault();

                GlobalFunctions.ProjectNote1Caption = mvProjectNote1.Description;
                GlobalFunctions.ProjectNote2Caption = mvProjectNote2.Description;
                GlobalFunctions.ProjectNote3Caption = mvProjectNote3.Description;
                GlobalFunctions.ProjectNote4Caption = mvProjectNote4.Description;
                GlobalFunctions.ProjectNote5Caption = mvProjectNote5.Description;
                GlobalFunctions.ProjectNote6Caption = mvProjectNote6.Description;
                GlobalFunctions.ProjectNote7Caption = mvProjectNote7.Description;
                GlobalFunctions.ProjectNote8Caption = mvProjectNote8.Description;
                GlobalFunctions.ProjectNote9Caption = mvProjectNote9.Description;
                GlobalFunctions.ProjectNote10Caption = mvProjectNote10.Description;
            }
        }
        public static void fnLoadServiceEntryCaptions()
        {
            GlobalFunctions.ServiceEntryNote1Caption = GetMasterValue((int)ENMVServiceEntryFields.Note1);
            GlobalFunctions.ServiceEntryNote2Caption = GetMasterValue((int)ENMVServiceEntryFields.Note2);
            GlobalFunctions.ServiceEntryNote3Caption = GetMasterValue((int)ENMVServiceEntryFields.Note3);
            GlobalFunctions.ServiceEntryNote4Caption = GetMasterValue((int)ENMVServiceEntryFields.Note4);
            GlobalFunctions.ServiceEntryNote5Caption = GetMasterValue((int)ENMVServiceEntryFields.Note5);
            GlobalFunctions.ServiceEntryNote6Caption = GetMasterValue((int)ENMVServiceEntryFields.Note6);
            GlobalFunctions.ServiceEntryNote7Caption = GetMasterValue((int)ENMVServiceEntryFields.Note7);
            GlobalFunctions.ServiceEntryNote8Caption = GetMasterValue((int)ENMVServiceEntryFields.Note8);
            GlobalFunctions.ServiceEntryNote9Caption = GetMasterValue((int)ENMVServiceEntryFields.Note9);
            GlobalFunctions.ServiceEntryNote10Caption = GetMasterValue((int)ENMVServiceEntryFields.Note10);
        }
        
        public static string GetMasterValue(int id)
        {
            SqlHelper sqlHelper = new SqlHelper();
            return sqlHelper.ExecuteScalar("Select Description from TB_ADM_MasterValue where id =" + id);
        }
        public static void SetMasterValue(int id, string description)
        {
            SqlHelper sqlHelper = new SqlHelper();
            sqlHelper.ExecuteNonQuery("Update TB_ADM_MasterValue set Description = N'" + description + "' where id = " + id);
        }
        public static void fnLoadANISettings()
        {
            
            atACCContextEntities db = atContext.CreateContext();
            GlobalFunctions.ANISettings = GlobalFunctions2.ANISettings = db.ANISetings.ToList();
            fnLoadCompanyDetails();
			fnLoadANILocalSettings();            
            SMSHelper.LoadSMSSettings();
            fnLoadLoginSettings();// Move to Login OK Click when performance
			fnLoadSlabNames();
            GetRdlDecimalFormat();

            if (atACC.Common.atLocalSettings.Default.SecondDisplay)
            {
                atACCContextEntities db3 = atContext.CreateContext();
                GlobalFunctions.sSecondDispNumberFormat = GlobalFunctions.NmChar + db3.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
                GlobalFunctions.sSecondDispQtyFormat = GlobalFunctions.NmChar + db3.Companies.Select(x => x.NoofDecimalinQty).Single().ToString();
                GlobalFunctions.frmSecond.ApplyFormat();
            }

            ANIDecimalSettings = db.ANIDecimalSettings.ToList();
            entANIVariables = db.ANIVariables.ToList();
            GlobalFunctions2.FYMinDate = db.FinanPeriods.Min(x => x.FromDate).ToDateTime().ToBegin();

            MasterValue mtUserType1 = db.MasterValues.Where(x => x.id == (int)ENMVUserType1.UserType1).SingleOrDefault();
            MasterValue mtUserType2 = db.MasterValues.Where(x => x.id == (int)ENMVUserType2.UserType2).SingleOrDefault();
            MasterValue mtUserType3 = db.MasterValues.Where(x => x.id == (int)ENMVUserType3.UserType3).SingleOrDefault();
            MasterValue mtUserType4 = db.MasterValues.Where(x => x.id == (int)ENMVUserType4.UserType4).SingleOrDefault();

            MasterValue mtUserType5 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType5).SingleOrDefault();
            MasterValue mtUserType6 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType6).SingleOrDefault();
            MasterValue mtUserType7 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType7).SingleOrDefault();
            MasterValue mtUserType8 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType8).SingleOrDefault();
            MasterValue mtUserType9 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType9).SingleOrDefault();
            MasterValue mtUserType10 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType10).SingleOrDefault();
            MasterValue mtUserType11 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType11).SingleOrDefault();
            MasterValue mtUserType12 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType12).SingleOrDefault();

            GlobalFunctions.UserType1Caption = mtUserType1.Description;
            GlobalFunctions.UserType2Caption = mtUserType2.Description;
            GlobalFunctions.UserType3Caption = mtUserType3.Description;
            GlobalFunctions.UserType4Caption = mtUserType4.Description;
            GlobalFunctions.UserType5Caption = mtUserType5.Description;
            GlobalFunctions.UserType6Caption = mtUserType6.Description;
            GlobalFunctions.UserType7Caption = mtUserType7.Description;
            GlobalFunctions.UserType8Caption = mtUserType8.Description;
            GlobalFunctions.UserType9Caption = mtUserType9.Description;
            GlobalFunctions.UserType10Caption = mtUserType10.Description;
            GlobalFunctions.UserType11Caption = mtUserType11.Description;
            GlobalFunctions.UserType12Caption = mtUserType12.Description;

            MasterValue mtUserField1 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField1).SingleOrDefault();
			MasterValue mtUserField2 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField2).SingleOrDefault();
			MasterValue mtUserField3 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField3).SingleOrDefault();
			MasterValue mtUserField4 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField4).SingleOrDefault();
            MasterValue mtUserField5 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField5).SingleOrDefault();
            MasterValue mtUserField6 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField6).SingleOrDefault();
            MasterValue mtUserField7 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField7).SingleOrDefault();
            MasterValue mtUserField8 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField8).SingleOrDefault();
            MasterValue mtUserField9 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField9).SingleOrDefault();
            MasterValue mtUserField10 = db.MasterValues.Where(x => x.id == (int)ENMVUserFields.UserField10).SingleOrDefault();
			GlobalFunctions.UserField1Caption = mtUserField1.Description;
			GlobalFunctions.UserField2Caption = mtUserField2.Description;
			GlobalFunctions.UserField3Caption = mtUserField3.Description;
			GlobalFunctions.UserField4Caption = mtUserField4.Description;
            GlobalFunctions.UserField5Caption = mtUserField5.Description;
            GlobalFunctions.UserField6Caption = mtUserField6.Description;
            GlobalFunctions.UserField7Caption = mtUserField7.Description;
            GlobalFunctions.UserField8Caption = mtUserField8.Description;
            GlobalFunctions.UserField9Caption = mtUserField9.Description;
            GlobalFunctions.UserField10Caption = mtUserField10.Description;

            MasterValue mvTax1 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX1).SingleOrDefault();
            MasterValue mvTax2 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX2).SingleOrDefault();
            MasterValue mvTax3 = db.MasterValues.Where(x => x.id == (int)ENMVMTSlabType.TAX3).SingleOrDefault();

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

            GlobalFunctions.Tax1Caption = GlobalFunctions2.Tax1Caption = mvTax1.Description;
            GlobalFunctions.Tax2Caption = GlobalFunctions2.Tax2Caption = mvTax2.Description;
            GlobalFunctions.Tax3Caption = GlobalFunctions2.Tax3Caption = mvTax3.Description;

            GlobalFunctions.ModeCaption = mvMode.Description;
            GlobalFunctions.TransportCaption = mvTransport.Description;
            GlobalFunctions.RRMRNoCaption = mvRRNo.Description;
            GlobalFunctions.CasesCaption = mvCases.Description;
            GlobalFunctions.DocThruCaption = mvDocThru.Description;
            GlobalFunctions.Note1Caption = mvNote1.Description;
            GlobalFunctions.Note2Caption = mvNote2.Description;
            GlobalFunctions.Note3Caption = mvNote3.Description;
            GlobalFunctions.Note4Caption = mvNote4.Description;
            GlobalFunctions.Note5Caption = mvNote5.Description;
            GlobalFunctions.NotesCaption = mvNotes.Description;

            fnLoadProjectCaptions();
            fnLoadServiceEntryCaptions();

            blnMultiCurrency = GetANISettings((int)ENANISettings.MultiCurrency);
            blnBatch = GetANISettings((int)ENANISettings.Batch);
            blnUnit = GlobalFunctions2.blnUnit = GetANISettings((int)ENANISettings.Unit);
            blnMultiRate = GetANISettings((int)ENANISettings.MultiRate);
            blnUserType1 = GetANISettings((int)ENANISettings.UserType1);
            blnUserType2 = GetANISettings((int)ENANISettings.UserType2);
            blnUserType3 = GetANISettings((int)ENANISettings.UserType3);
            blnUserType4 = GetANISettings((int)ENANISettings.UserType4);
            blnItemNote = GetANISettings((int)ENANISettings.ItemNote);
            blnPopupSelectionForBatchUnitMultiRate = GetANISettings((int)ENANISettings.PopupSelectionForBatchUnitMultiRate);

            blnDescriptionBasedSearching = GetANISettings((int)ENANISettings.DescriptionBasedSearching);
            blnDescriptionInItemSearch = GetANISettings((int)ENANISettings.DescriptionInItemSearch);
            blnCreateNewProductFromPurchases = GetANISettings((int)ENANISettings.CreateNewProductFromPurchase);
            blnCreateNewProductFromSales = GetANISettings((int)ENANISettings.CreateNewProductFromSales);
        blnSanctioningRequiredInOpeningStock = GetANISettings((int)ENANISettings.SanctioningRequiredInOpeningStock);
		blnSanctioningRequiredInExcess = GetANISettings((int)ENANISettings.SanctioningRequiredInExcess);
		blnSanctioningRequiredInShortage = GetANISettings((int)ENANISettings.SanctioningRequiredInShortage);
		blnSanctioningRequiredInDamage = GetANISettings((int)ENANISettings.SanctioningRequiredInDamage);
		blnSanctioningRequiredInOpeningBalance = GetANISettings((int)ENANISettings.SanctioningRequiredInOpeningBalance);
		blnSanctioningRequiredInJournalEntry = GetANISettings((int)ENANISettings.SanctioningRequiredInJournalEntry);
		blnSanctioningRequiredInCreditNote 	= GetANISettings((int)ENANISettings.SanctioningRequiredInCreditNote);
		blnSanctioningRequiredInDebitNote = GetANISettings((int)ENANISettings.SanctioningRequiredInDebitNote);
		blnSanctioningRequiredInPurchaseOrder = GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseOrder);
		blnSanctioningRequiredInPurchaseEstimation = GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseEstimation);
		blnSanctioningRequiredInMaterialReceipt= GetANISettings((int)ENANISettings.SanctioningRequiredInMaterialReceipt);
		blnSanctioningRequiredInPurchaseInvoice = GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseInvoice);
		blnSanctioningRequiredInPurchaseReturn = GetANISettings((int)ENANISettings.SanctioningRequiredInPurchaseReturn);
        blnSanctioningRequiredInSalesOrder = GetANISettings((int)ENANISettings.SanctioningRequiredInSalesOrder);
		blnSanctioningRequiredInSalesEstimation = GetANISettings((int)ENANISettings.SanctioningRequiredInSalesEstimation);
		blnSanctioningRequiredInDeliveryNote 	= GetANISettings((int)ENANISettings.SanctioningRequiredInDeliveryNote);
		blnSanctioningRequiredInSalesInvoice = GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice);
		blnSanctioningRequiredInSalesReturn = GetANISettings((int)ENANISettings.SanctioningRequiredInSalesReturn);
		blnSanctioningRequiredInCashVoucher = GetANISettings((int)ENANISettings.SanctioningRequiredInCashVoucher);
		blnSanctioningRequiredInBankVoucher = GetANISettings((int)ENANISettings.SanctioningRequiredInBankVoucher);
		blnSanctioningRequiredInWAC = GetANISettings((int)ENANISettings.SanctioningRequiredInWAC);
        blnSanctioningRequiredInFloorSales = GetANISettings((int)ENANISettings.SanctioningRequiredInFloorSales);
		blnSanctioningRequiredInCounterSales = GetANISettings((int)ENANISettings.SanctioningRequiredInCounterSales);
		blnSanctioningRequiredInServicePurchaseInvoice = GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseInvoice);
        blnSanctioningRequiredInServiceSalesInvoice = GetANISettings((int)ENANISettings.SanctioningRequiredInServiceSalesInvoice);
        blnSanctioningRequiredInServicePurchaseOrder = GetANISettings((int)ENANISettings.SanctioningRequiredInServicePurchaseOrder);
        blnSanctioningRequiredInServiceSalesOrder = GetANISettings((int)ENANISettings.SanctioningRequiredInServiceSalesOrder);
        blnPriceCodeInItemSearch = GetANISettings((int)ENANISettings.PriceCodeInItemSearch);
        blnShowPurchaseType = GetANISettings((int)ENANISettings.ShowPurchaseType);
        blnShowSalesType = GetANISettings((int)ENANISettings.ShowSalesType);
        blnShowReceiptType = GetANISettings((int)ENANISettings.ShowReceiptType);
        blnShowPaymentType = GetANISettings((int)ENANISettings.ShowPaymentType);
        blnDisableSequenceConfiguration = GetANISettings((int)ENANISettings.DisableSequenceConfiguration);
        blnDataSync = GetANISettings((int)ENANISettings.DataSync);
        blnAnyKeySearch = GetANISettings((int)ENANISettings.AnyKeySearch);
        blnCounterSales = GetANISettings((int)ENANISettings.CounterSales);
        blnFloorSales = GetANISettings((int)ENANISettings.FloorSales);
        blnService = GetANISettings((int)ENANISettings.Service);
        blnBudget = GetANISettings((int)ENANISettings.Budget);
        blnEnableLoyaltyCard = GetANISettings((int)ENANISettings.LoyaltyCard);
            blnVAT = GlobalFunctions2.blnVAT = GetANISettings((int)ENANISettings.EnableVAT);
            blnTax1 = GlobalFunctions2.blnTax1 =  GetANISettings((int)ENANISettings.EnableTAX1);
            blnTax2 = GlobalFunctions2.blnTax2 = GetANISettings((int)ENANISettings.EnableTAX2);
            blnTax3 = GlobalFunctions2.blnTax3 = GetANISettings((int)ENANISettings.EnableTAX3);
            blnGST = GlobalFunctions2.blnGST = GetANISettings((int)ENANISettings.EnableGST);
            blnSpecialDiscount = GetANISettings((int)ENANISettings.EnableSpecialDiscount);
            blnSlabDiscount = GetANISettings((int)ENANISettings.EnableSlabDiscount);
            blnAddnlDiscount = GetANISettings((int)ENANISettings.EnableAdditionalDiscount);
            blnExiseDuty = GlobalFunctions2.blnExiseDuty = GetANISettings((int)ENANISettings.EnableExciseDuty);
            blnAddnlTax = GlobalFunctions2.blnAddnlTax = GetANISettings((int)ENANISettings.EnableAddnlTax);
			blnKeralaFloodCess = GlobalFunctions2.blnKeralaFloodCess = GetANISettings((int)ENANISettings.EnableKeralaFloodCess);
            blnTransactionAnalysis = GetANISettings((int)ENANISettings.EnableTransactionAnalysis);
            blnProductInfoToolTip = GetANISettings((int)ENANISettings.ProductInfoToolTip);
            blnAddnlRoundoffInPurchase = GetANISettings((int)ENANISettings.AddnlRoundoffInPurchase);
            blnAddnlRoundoffInSales = GetANISettings((int)ENANISettings.AddnlRoundoffInSales);
            blnVoucherCancelling = GetANISettings((int)ENANISettings.VoucherCancelling);
            blnAmountEditingInPurchase = GetANISettings((int)ENANISettings.AmountEditingInPurchase);
            blnAmountEditingInSales = GetANISettings((int)ENANISettings.AmountEditingInSales);
            blnFreeReceipts = GetANISettings((int)ENANISettings.FreeReceipts);
            blnFreeIssues = GetANISettings((int)ENANISettings.FreeIssues);
            blnPartyNameInPurchase = GetANISettings((int)ENANISettings.PartyNameinPurchaseInvoice);
            blnPartyNameInSales = GetANISettings((int)ENANISettings.PartyNameinSalesInvoice);
            blnDueDaysForPayables = GetANISettings((int)ENANISettings.DueDaysForPayables);
            blnDueDaysForReceivables = GetANISettings((int)ENANISettings.DueDaysForReceivables);
            blnPartiesInPurchase = GlobalFunctions2.blnPartiesInPurchase = GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice);
            blnSuppliersInSales = GlobalFunctions2.blnSuppliersInSales = GetANISettings((int)ENANISettings.SuppliersInSalesInvoice);
            blnSalesManInSalesInvoiceGrid = GetANISettings((int)ENANISettings.SalesManInSalesInvoiceGrid);
            blnPartyInfoToolTip = GetANISettings((int)ENANISettings.PartyInfoToolTip);
            blnUnitWiseRate = GlobalFunctions2.blnUnitWiseRate = GetANISettings((int)ENANISettings.UnitWiseRate);
            blnConformWindowClose = GlobalFunctions2.blnConformWindowClose = GetANISettings((int)ENANISettings.ConfirmWindowClose);
            GlobalFunctions2.blnConformBeforeClear = GetANISettings((int)ENANISettings.ConfirmBeforeClearWindow);
            blnBatchSelection = GetANISettings((int)ENANISettings.BatchSelection);
            strRoundoffPurchases = GlobalFunctions.getANIVariable((int)ENAniVariables.RoundoffInPurchases).Trim();
            strRoundoffSaleses = GlobalFunctions.getANIVariable((int)ENAniVariables.RoundoffInSaleses).Trim();
            strBudgetExceeded = GlobalFunctions.getANIVariable((int)ENAniVariables.BudgetExceeded).Trim();
            strDefaultCaption = GlobalFunctions.getANIVariable((int)ENAniVariables.DefaultCaption).Trim();
			strCreditLimitExceeded = GlobalFunctions.getANIVariable((int)ENAniVariables.CreditLimit).Trim();
            strSalesmanCreditLimitExceeded = GlobalFunctions.getANIVariable((int)ENAniVariables.SalesmanWiseCreditLimit).Trim();
            strSalesRateLessthanMinimumSalesRate = GlobalFunctions.getANIVariable((int)ENAniVariables.SalesRateLessThanMinimumSalesRate).Trim();
            strSalesRateLessthanPurchaseRate = GlobalFunctions.getANIVariable((int)ENAniVariables.SalesRateLessThanPurchaseRate).Trim();
            strNegetiveStock = GlobalFunctions.getANIVariable((int)ENAniVariables.NegetiveStock).Trim();
            strNegetiveStockRowWise = GlobalFunctions.getANIVariable((int)ENAniVariables.NegetiveStockRowWise).Trim();
            strDuplicateProduct = GlobalFunctions.getANIVariable((int)ENAniVariables.DuplicateProduct).Trim();
            strDayLimitExceeded = GlobalFunctions.getANIVariable((int)ENAniVariables.DaylimitExceeded).Trim();
            iBatchExpiryDays = GlobalFunctions.getANIVariable((int)ENAniVariables.BatchExpiryReminder).Trim().ToInt32();
            GlobalFunctions2.iSearchLimit = GlobalFunctions.getANIVariable((int)ENAniVariables.SearchLimit).Trim().ToInt32();
            strPaymentRequestURL = GlobalFunctions.getANIVariable((int)ENAniVariables.PaytmPaymentRequestUrl).Trim();
            strPaymentVerifyURL = GlobalFunctions.getANIVariable((int)ENAniVariables.PaytmPaymentVerifyUrl).Trim();
            blnMinimumSalesrateWarningCalculationOn = GlobalFunctions.getANIVariable((int)ENAniVariables.MinimumSalesrateWarningCalculationOn).Trim().ToString();
            strMultiUnitName = GlobalFunctions.getANIVariable((int)ENAniVariables.MultiUnitName).Trim().ToString();
            dcMultiQtyRevCF = GlobalFunctions.getANIVariable((int)ENAniVariables.MultiUnitRevCF).Trim().ToString().ToDecimal();
            strProductCodeForRateFromBarcode = GlobalFunctions.getANIVariable((int)ENAniVariables.ProductCodeForReadRateFromBarcodeInPOS).Trim().ToString();
            iRefreshDBInterval = GlobalFunctions.getANIVariable((int)ENAniVariables.RefreshDatabaseConnectionInterval).ToInt32();
            strSanctioningLevelLimit = GlobalFunctions.getANIVariable((int)ENAniVariables.MultiSanctioningLevelLimit);
            strProductUserFieldCount = GlobalFunctions.getANIVariable((int)ENAniVariables.ProductUserFieldCount);
            dcQtyRateLimit = GlobalFunctions.getANIVariable((int)ENAniVariables.QtyAndRateLimit).Trim().ToDecimal();

            blnTAX1inReceiptAndPayment = GetANISettings((int)ENANISettings.TAX1inReceiptAndPayment);
            blnTAX2inReceiptAndPayment = GetANISettings((int)ENANISettings.TAX2inReceiptAndPayment);
            blnTAX3inReceiptAndPayment = GetANISettings((int)ENANISettings.TAX3inReceiptAndPayment);
            blnVATinReceiptAndPayment = GetANISettings((int)ENANISettings.VATinReceiptAndPayment);
            blnGSTinReceiptAndPayment = GetANISettings((int)ENANISettings.GSTinReceiptAndPayment);
            blnSalesBySalesMan = GetANISettings((int)ENANISettings.SalesBySalesMan);
            blnSubDepo = GetANISettings((int)ENANISettings.SubDepo);
            blnDiscountinReceiptAndPayment = GetANISettings((int)ENANISettings.DiscountinReceiptAndPayment);
            blnBillWiseAllocationinReceiptAndPayment = GetANISettings((int)ENANISettings.BillWiseAllocationinReceiptAndPayment);
            blnBillWiseAllocationinCreditAndDebitNote = GetANISettings((int)ENANISettings.BillWiseAllocationinCreditAndDebitNote);
            blnTAX1inService = GetANISettings((int)ENANISettings.TAX1inService);
            blnShowServiceManInServiceInvoices = GetANISettings((int)ENANISettings.ShowServiceManInServices);
            blnTAX2inService = GetANISettings((int)ENANISettings.TAX2inService);
            blnTAX3inService = GetANISettings((int)ENANISettings.TAX3inService);
            blnVATinService = GetANISettings((int)ENANISettings.VATinService);
            blnGSTinService = GetANISettings((int)ENANISettings.GSTinService);
            blnSlabDiscountinService = GetANISettings((int)ENANISettings.SlabDiscountinService);
            blnSpecialDiscountInService = GetANISettings((int)ENANISettings.SpecialDiscountInService);
            blnAdditionalDiscountInService = GetANISettings((int)ENANISettings.AdditionalDiscountInService);
            blnExciseDutyInService = GetANISettings((int)ENANISettings.ExciseDutyInService);
            blnAddnlTaxinService = GetANISettings((int)ENANISettings.AddnlTaxinService);
            blnShowPurchaseRateWhileSelling = GlobalFunctions2.blnShowPurchaseRateWhileSelling = GetANISettings((int)ENANISettings.ShowPurchaseRateWhileSelling);
            blnAddnlRoundoffinService = GetANISettings((int)ENANISettings.AdditionalRoundoffInService);
            blnPartyNameinServicePurchase = GetANISettings((int)ENANISettings.PartyNameinServicePurchase);
            blnPartyNameinServiceSales = GetANISettings((int)ENANISettings.PartyNameinServiceSales);
            blnInclusiveAmountinReceiptAndPayment = GetANISettings((int)ENANISettings.InclusiveRateInReceiptAndPayment);
			blnInclusiveRateInPurchase = GetANISettings((int)ENANISettings.InclusiveRateInPurchase);
            blnShowMobileNumberInServices = GetANISettings((int)ENANISettings.ShowMobileNoInService);
			blnInclusiveRateInSales = GetANISettings((int)ENANISettings.InclusiveRateInSales);
            blnShowAgentInSales = GetANISettings((int)ENANISettings.ShowAgentInSales);
            blnShowDoctorInSales = GetANISettings((int)ENANISettings.ShowDoctorInSales);
            blnShowCardNumberInSales = GetANISettings((int)ENANISettings.ShowCardNumberInSales);
            blnShowMobileInSales = GetANISettings((int)ENANISettings.ShowMobileNoInSales);
			blnInclusiveRateInCreditDebitNote = GetANISettings((int)ENANISettings.InclusiveRateInCreditNoteAndDebitNote);
			blnInclusiveRateInServicePurchase = GetANISettings((int)ENANISettings.InclusiveRateinServicePurchaseTransactions);
			blnInclusiveRateInServiceSales = GetANISettings((int)ENANISettings.InclusiveRateinServiceSalesTransactions);
            blnFinalRateBilling = GetANISettings((int)ENANISettings.FinalRateBilling);
            blnRateWiseBarcodeReading = GetANISettings((int)ENANISettings.RateWiseBarcodeReading);
			blnGenerateSalesRateFromPurchase = GetANISettings((int)ENANISettings.GenerateSalesRateFromPurchase);
            blnProductImageInItemSearch = GetANISettings((int)ENANISettings.ProductImageInItemSearch);
            blnProductImageInPOSButton = GetANISettings((int)ENANISettings.ProductImageInPOSButton);
            blnQuickVoucherReview = GlobalFunctions2.blnQuickVoucherReview = GetANISettings((int)ENANISettings.QuickVoucherReview);

            blnDepoWiseStockLevel = GlobalFunctions2.blnDepoWiseStockLevel = GetANISettings((int)ENANISettings.DepoWiseStockLevel);
            blnModernDashboard = true;// GetANISettings((int)ENANISettings.ModernDashboard);
            blnEnableWac = GetANISettings((int)ENANISettings.WAC);
            blnEnableMaterialIssue = GetANISettings((int)ENANISettings.EnableMaterialIssue);

            blnCallSalesOrderInPOAndPI = GetANISettings((int)ENANISettings.CallSalesOrderInPOAndPI);
            blnLockBranch = GlobalFunctions2.blnLockBranch = GetANISettings((int)ENANISettings.LockBranch);
            blnFilterBranchInMasters = GlobalFunctions2.blnFilterBranchInMasters = GetANISettings((int)ENANISettings.FilterBranchInMasters);
            blnUserField1InItemSearch = GetANISettings((int)ENANISettings.UserField1ItemSearch);
            blnUserField2InItemSearch = GetANISettings((int)ENANISettings.UserField2ItemSearch);
            blnUserField3InItemSearch = GetANISettings((int)ENANISettings.UserField3ItemSearch);
            blnUserField4InItemSearch = GetANISettings((int)ENANISettings.UserField4ItemSearch);
            blnUserField5InItemSearch = GetANISettings((int)ENANISettings.UserField5ItemSearch);
            blnUserField6InItemSearch = GetANISettings((int)ENANISettings.UserField6ItemSearch);
            blnUserField7InItemSearch = GetANISettings((int)ENANISettings.UserField7ItemSearch);
            blnUserField8InItemSearch = GetANISettings((int)ENANISettings.UserField8ItemSearch);
            blnUserField9InItemSearch = GetANISettings((int)ENANISettings.UserField9ItemSearch);
            blnUserField10InItemSearch = GetANISettings((int)ENANISettings.UserField10ItemSearch);
            blnMobileIntegration = GetANISettings((int)ENANISettings.MobileIntegration);
            blnCreditCardNumberNotMandatory = GetANISettings((int)ENANISettings.CreditCardnonotmandatory);
            if(GetANISettings((int)ENANISettings.ShowFiguresInCurrencyFormat))
            {
                NmChar = GlobalFunctions2.NmChar = "C";
            }
            else
            {
                NmChar = GlobalFunctions2.NmChar = "N";
            }
            
            CompanyCurrencyID = db.Companies.Single().FK_Currency.toInt32();
           financialPeriod= GlobalFunctions2.financialPeriod = new FinanPeriod();
               financialPeriod= GlobalFunctions2.financialPeriod = db.FinanPeriods.Where(x => x.id == CurrentFiscalPeriodID).SingleOrDefault();
               dtFinancialFromDate =(DateTime)financialPeriod.FromDate;
               dtFinancialToDate = (DateTime)financialPeriod.ToDate;
               sfinancialPeriodName = financialPeriod.Name;

               CompanyNoofDecimals = GlobalFunctions2.CompanyNoofDecimals = db.Companies.Single().NoofDecimals.toInt32();
               CompanyNoofDecimalsQty = GlobalFunctions2.CompanyNoofDecimalsQty = Convert.ToInt32(db.Companies.Single().NoofDecimalinQty);
               iMVRateSelection = db.OtherSettings.Where(x => x.id == (int)ENOtherSettings.RateSelection).SingleOrDefault().Value.toInt32();

            blnEnablePOS = GetANISettings((int)ENANISettings.POS);
            blnEnableMaterialReceipt = GetANISettings((int)ENANISettings.MaterialReceipt);
            blnEnablePurchaseOrder = GetANISettings((int)ENANISettings.PurchaseOrder);
            blnEnablePurchaseEstimation = GetANISettings((int)ENANISettings.PurchaseEstimation);
            blnEnableDeliveryNote = GetANISettings((int)ENANISettings.DeliveryNote);
            blnEnableSalesOrder = GetANISettings((int)ENANISettings.SalesOrder);
            blnEnableSalesEstimation = GetANISettings((int)ENANISettings.SalesEstimation);
            blnEnableSalesCosting = GetANISettings((int)ENANISettings.EnableSalesCosting);
            blnEnableSalesPacking = GetANISettings((int)ENANISettings.EnableSalesPacking);
            blnSessionManagement = GetANISettings((int)ENANISettings.SessionManagement);
            blnOpeningCashWhileLogin = GetANISettings((int)ENANISettings.OpeningCashBalanceWhileLogin);
            blnSaveDirectlyFromQuickPayment = GetANISettings((int)ENANISettings.SaveDirectlyFromQuickPayment);
			blnDisableRecoveryOfUnsavedData = GetANISettings((int)ENANISettings.DisableRecoveryofUnsavedData);
			blnUpdatePurchaseRatefromPurchaseInvoice = GetANISettings((int)ENANISettings.UpdatePurchaseRatefromPurchaseInvoice);
			blnUpdateSalesRatefromSalesInvoice = GetANISettings((int)ENANISettings.UpdateSalesRatefromSalesInvoice);
            blnAdminVerificationBeforeDeleting = GlobalFunctions2.blnAdminVerificationBeforeDeleting = GetANISettings((int)ENANISettings.AdminVerificationBeforeDelete);
            blnShowSalesmanAndServicemansInCashier = GetANISettings((int)ENANISettings.ShowSalesmanAndServicemansInCashier);
            blnBatchSelectionInPOS = GetANISettings((int)ENANISettings.BatchSelectionInPOS);
            blnEnableEwayBilling = GetANISettings((int)ENANISettings.EnableEwayBilling);
            blnlocationWiseVoucherSeries = GetANISettings((int)ENANISettings.BranchWiseSeries);
            blnSalesToEmployee = GetANISettings((int)ENANISettings.SalesToEmployee);
            blnMultiBranchManagement = GetANISettings((int)ENANISettings.MultiBranch);
            blnCGSTColumnInPOS = GetANISettings((int)ENANISettings.CGSTColumnInPOS);
            blnSGSTColumnInPOS = GetANISettings((int)ENANISettings.SGSTColumnInPOS);
            blnIGSTColumnInPOS = GetANISettings((int)ENANISettings.IGSTColumnInPOS);
            blnVATColumnInPOS = GetANISettings((int)ENANISettings.VATColumnInPOS);
            blnDiscountColumnInPOS = GetANISettings((int)ENANISettings.DiscountColumnInPOS);
            if (GlobalFunctions.iCurrentEdition ==(int) ENEditions.BasicEdition)
            {
                blnMultiBranchManagement = false;
            }
            blnEnableDuplicateProductNameCreation = GetANISettings((int)ENANISettings.EnableDuplicateProductNameCreation);
            blnEnableDotmatrixInvoicePrinting = GetANISettings((int)ENANISettings.EnableDotmatrixInvoicePrinting);
            blnShowAgentInPurchaseInvoice = GetANISettings((int)ENANISettings.ShowAgentInPurchase);
            blnAgentCommissionInPurchaseInvoice = GetANISettings((int)ENANISettings.AgentCommissionInPurchase);
            blnAgentCommissionInSalesInvoice = GetANISettings((int)ENANISettings.AgentCommissionInSales);
            blnIntegratePRSCartMobileApp = GetANISettings((int)ENANISettings.IntegratePRSCart);
            blnEnableSalesmanCommissionInSales = GetANISettings((int)ENANISettings.EnableSalesmanCommissionInSales);
            blnStickerQtyInPurchase = GetANISettings((int)ENANISettings.StickerQtyInPurchase);
            blnCashCardAutoPostingInPOS= GetANISettings((int)ENANISettings.CashCardAutoPostingInPOS);
            blnSerialNumberTracking = GetANISettings((int)ENANISettings.SerialNumberTracking);
            blnAlternateSerialNumber = GetANISettings((int)ENANISettings.AlternateSerialNumber);
            blnSkipValidationofSerialNumberInput = GetANISettings((int)ENANISettings.SkipValidationofSerialNumberInput);
            blnSkipValidationofSerialNumberOutPut = GetANISettings((int)ENANISettings.SkipValidationofSerialNumberOutPut);
            blnSuggestSerialNo = GetANISettings((int)ENANISettings.SuggestSerialNumber);
            blnSerialNumberBarcodeReading = GetANISettings((int)ENANISettings.SerialNumberBarcodeReading);
            blnEditSerialNumberAfterReading = GetANISettings((int)ENANISettings.EditSerialNumberAfterReading);
            blnAdditionalUnitAndRateInProductSearch = GetANISettings((int)ENANISettings.AdditionalUnitAndRateInProductSearch);
            blnPartyNameInSalesHistory = GetANISettings((int)ENANISettings.PartyInSalesHistory);
            blnSupplierNameInPurchaseHistory = GetANISettings((int)ENANISettings.SupplierInPurchaseHistory);
            blnDeleteOrderFromMobileAfterInvoice = GetANISettings((int)ENANISettings.DeleteOrderFromMobileAfterInvoice);
            blnPaymentTerminal = GetANISettings((int)ENANISettings.PaymentTerminal);
            blnDataTransfer = GetANISettings((int)ENANISettings.DataTransfer);
            blnUseNote5forHijriDate= GetANISettings((int)ENANISettings.UseNote5forHijriDate);
            blnArabicAccountNameAndGroupName = GetANISettings((int)ENANISettings.ArabicAccountNameAndGroupName);
            blnSupplierProduct = GetANISettings((int)ENANISettings.SupplierProduct);
            blnUserWiseBranch= GetANISettings((int)ENANISettings.UserwiseBranch);
            blnConfirmationForEmail= GetANISettings((int)ENANISettings.ConfirmationforEmail);
            blnDisableGraphInDashboard= GetANISettings((int)ENANISettings.DisableGraphinDashboard);
            blnProfitMarginAndMarkUpInPurchaseInvoice = GetANISettings((int)ENANISettings.ProfitMarginAndMarkUpInPurchaseInvoice);
            blnProfitMarginAndMarkUpInSalesInvoice = GetANISettings((int)ENANISettings.ProfitMarginAndMarkUpInSalesInvoice);
            blnAllocatePurchaseAgainstNegativeQuantity = GetANISettings((int)ENANISettings.AllocatePurchaseAgainstNegativeQuantity);
            blnAdminverificationOnPOSReturn = GetANISettings((int)ENANISettings.AdminVerificationonPOSReturn);
            blnRateEdit = GetANISettings((int)ENANISettings.RateEdit);
            blnCashOrCreditinSalesInvoice = GetANISettings((int)ENANISettings.CashorCreditOptionInSalesInvoice);
            blnAddnlAmountinSalesTransactions = GetANISettings((int)ENANISettings.AdditionalAmountinSalesTransactions);
            blnInclAddnlAmountinSalesTransactions = GetANISettings((int)ENANISettings.InclusiveAdditionalAmountinSalesTransactions);
            blnSalesTracking = GetANISettings((int)ENANISettings.SalesTracking);
            blnRemarksMandatoryInSales = GetANISettings((int)ENANISettings.RemarksMandatoryInSales);
            blnAutoPopupComboSearchWindow = GlobalFunctions2.blnAutoPopupComboSearchWindow = GetANISettings((int)ENANISettings.AutoPopupComboSearchWindow);
            blnEnableCurrencyInCompanyMaster = GetANISettings((int)ENANISettings.EnableCurrencyinCompanyMaster);
            blnMultirateInLoyaltyCustomer = GetANISettings((int)ENANISettings.MultirateInLoyaltyCustomer);
            blnAdditionalSpecialDiscount = GetANISettings((int)ENANISettings.AddnlSpecialDiscount);
            blnPartyVNoInCashPaymentAndBankPayment = GetANISettings((int)ENANISettings.PartyVNoInCashPaymentAndBankPayment);
            blnAutoBundleCreation = GetANISettings((int)ENANISettings.BundlingGenerationBasedOnSales);
            blnDiscountVoucherInSalesTransactions = GetANISettings((int)ENANISettings.DiscountVoucher);
            blnLoginUserWiseProductGroup = GlobalFunctions2.blnLoginUserWiseProductGroup = GetANISettings((int)ENANISettings.UserWiseProductGroup);
            blnLoginUserWiseAccountGroup = GlobalFunctions2.blnLoginUserWiseAccountGroup = GetANISettings((int)ENANISettings.UserWiseAccountGroup);
            blnItemNoteBarcodeReadingInStockTransfer = GetANISettings((int)ENANISettings.ItemNoteBarcodeReadingInStockTransfer);
            blnCreditCardPaymentInReconcilation = GetANISettings((int)ENANISettings.CreditCardPaymentInReconcilation);
            blnUpdatePurchaseRatefromPurchaseOrder= GetANISettings((int)ENANISettings.UpdatePurchaseRatefromPurchaseOrder);
            blnGenerateQRCodeWhilePrintingSalesInvoice = GetANISettings((int)ENANISettings.GenerateQrCodeWhilePrinting);
            blnBlockDuplicateReferenceNoInPurchase = GetANISettings((int)ENANISettings.BlockDuplicatReferenceNumberInPurchase);
            blnBlockDuplicateModeinSales = GetANISettings((int)ENANISettings.BlockDuplicateModeInSales);
            blnOtherUnitColumnInTransactions = GetANISettings((int)ENANISettings.ShowOtherUnitColumnInTransactions);
            blnInclusiveRateInWAC = GetANISettings((int)ENANISettings.InclusiveRateInWAC);
            blnDisableAdminVerificationForCashDrawerInPOS = GetANISettings((int)ENANISettings.DisableAdminVerificationForCashDrawerInPOS);
            blnDisableAdminVerificationForDeleteInPOS = GetANISettings((int)ENANISettings.DisableAdminVerificationForDeleteInPOS);
            blnMultiQtyColumnInTransactions = GetANISettings((int)ENANISettings.ShowMultiQtyColumnInTransactions);
            blnGenerateSalesInvoiceFromPurchaseInvoice = GetANISettings((int)ENANISettings.GenerateSalesInvoiceFromPurchaseInvoice);
            blnBranchWiseQRCode = GetANISettings((int)ENANISettings.BranchwiseQRCode);
            blnShowManufAndExpiryDateInBarcodePrinter = GetANISettings((int)ENANISettings.ShowManufacturingAndExpiryDateInBarcodePrinter);
            blnGenerateSalesForProjectUsingPurchase = GetANISettings((int)ENANISettings.GenerateSalesForProjectUsingPurchase);
            blnShowDepotWiseStockInTransactions = GetANISettings((int)ENANISettings.ShowDepotWiseStockInTransactions);
            blnSpecialRounOff = GetANISettings((int)ENANISettings.SpecialRoundOff);
            blnAllowZeroRate = GetANISettings((int)ENANISettings.AllowZeroRate);
            blnProjectAsJobCard = GetANISettings((int)ENANISettings.ProjectAsJobCard);
            blnStockReceiveReminder = GetANISettings((int)ENANISettings.StockReceiveReminder);
            blnReadQtyFromBarcodeInPOS = GetANISettings((int)ENANISettings.ReadQtyFromBarcodeFieldInPOS);
            blnPOSForRestaurants = GetANISettings((int)ENANISettings.POSForRestaurants);
            blnEnterPartynameBeforeHold = GetANISettings((int)ENANISettings.EnterPartynameBeforeHoldInPOS);
            blnGenerateProductionReceiptFromSales = GetANISettings((int)ENANISettings.GenerateProductionReceiptFromSales);
            blnAdditionalQtyInProduction = GetANISettings((int)ENANISettings.AdditionalQtyInProduction);
            blnExcludeReturnTaxFromTotalTaxInSales = GetANISettings((int)ENANISettings.ExcludeReturnTaxFromTotalTaxInSales);
            blnSelectAccountUsingDescriptionInTransactions = GetANISettings((int)ENANISettings.SelectAccountUsingDescriptionInTransactions);
            GlobalFunctions2.blnAddnlRoundoffAsDiscount = GetANISettings((int)ENANISettings.AddnlRoundoffAsDiscount);
            blnCreateStockReceiptAfterStockTransfer= GetANISettings((int)ENANISettings.CreateStockReceiptAfterStockTransfer);
            blnShowAllBranchesInReports= GetANISettings((int)ENANISettings.ShowAllBranchesinReports);
            blnGroupWiseAllocationInReceiptAndPayment = GetANISettings((int)ENANISettings.GroupWiseAllocationInReceiptAndPayment);
            blnBlockInventoryTransactionInMainBranch = GetANISettings((int)ENANISettings.BlockInventoryTransactionsInMainBranch);
            blnMultiSanctioningLevelPurchaseEstimation = GetANISettings((int)ENANISettings.MultiSanctioningLevelPurchaseEstimation);
            blnMultiSanctioningLevelPurchaseOrder = GetANISettings((int)ENANISettings.MultiSanctioningLevelPurchaseOrder);
            blnSalesmanMandatoryInSales = GetANISettings((int)ENANISettings.SalesmanMandatoryInSales);
            blnEnablePromotion = GetANISettings((int)ENANISettings.EnablePromotion);
            blnUserTypeInPOS = GetANISettings((int)ENANISettings.UserTypeSelectionInPOS);
            blnTailoringMeasurementsInParty = GetANISettings((int)ENANISettings.TailoringMeasurementsInParty);
            blnRoundAmountBeforeSum = GetANISettings((int)ENANISettings.RoundAmountBeforeSum);
            blnEInvoicingPhase2 = GetANISettings((int)ENANISettings.EInvoicingPhase2);
            //blnEInvoicingPhase2ManualB2CSubmit = GetANISettings((int)ENANISettings.EInvoicingPhase2ManualB2CSubmit);
            GlobalFunctions2.iRoundDecimals = (byte)(blnRoundAmountBeforeSum ? GlobalFunctions2.CompanyNoofDecimals
                : (blnEInvoicingPhase2 ? 2 : 16));
            blnInstrumentStatusForOtherBankTransactions = GetANISettings((int)ENANISettings.InstrumentStatusForOtherBankTransactions);
            blnProductNameAsItemNote = GetANISettings((int)ENANISettings.ProductNameAsItemNote);
            blnNotesInRichTextFormat = GetANISettings((int)ENANISettings.NotesInRichTextFormat);
            blnDepoinSalesGrid = GetANISettings((int)ENANISettings.DepoInSalesGrid);
            blnAgentJobInSalesInvoice = GetANISettings((int)ENANISettings.AgentJobInSalesInvoice);
            blnManpowerSupplyManagement= GlobalFunctions2.blnManpowerSupplyManagement
                = GetANISettings((int)ENANISettings.ManpowerSupplyManagement);
            blnMulticode = GetANISettings((int)ENANISettings.EnableMulticode);
            blnSubGroupandCategoryinProduct = GetANISettings((int)ENANISettings.SubGroupandCategoryinProduct);
            blnBrandinProduct = GetANISettings((int)ENANISettings.BrandinProduct);
            blnStockLevelsinProduct = GetANISettings((int)ENANISettings.StockLevelsinProduct);
            blnCompanyDocumentManagement = GetANISettings((int)ENANISettings.CompanyDocumentsManagement);
            blnCardCommision = GetANISettings((int)ENANISettings.CardCommissionInSales);


            //Always call at last
            fnLoadMasterEntities(db);                      
        }
        public static string getFormatString(int iNoofDecimals)
        {
            string str="0.";
            for (int i = 1; i <= iNoofDecimals; i++)
            {
                str += "0";
            }
            return str;
        }
        public static bool GetANISettings(string SettingName)
		{
			return ANISettings.Where(x => x.SettingsName == SettingName).Select(x => x.Value).SingleOrDefault().Value;
		}
		public static bool GetANISettings(int SettingsID)
		{
			return ANISettings.Where(x => x.id == SettingsID).Select(x => x.Value).SingleOrDefault().Value;
		}
        public static bool GetLocalSettings(int SettingsID)
		{
			return entLocalSetting.Where(x => x.id == SettingsID).Select(x => x.Value).SingleOrDefault().Value;
		}
        public static string GetLocalVariable(ENLocalVariable settingsId)
        {
            int _SettingsID = (int)settingsId;
            return entLocalVariable.Where(x => x.id == _SettingsID).Select(x => x.LocalValue).SingleOrDefault();
        }
		public static void SetLocalSettings(int SettingsID, bool SettingsValue)
		{
			using(SettingsDbEntities sdb = new SettingsDbEntities())
			{
				LocalSetting localSettings = sdb.LocalSettings.Where(x => x.id == SettingsID).SingleOrDefault();
				if(localSettings != null)
				{
					localSettings.Value = SettingsValue;
					sdb.ObjectStateManager.ChangeObjectState(localSettings, EntityState.Modified);
					sdb.SaveChanges();
				}
			}
			
        }
        public static void SetGlobalSettings(ENANISettings _aniSettingsID,bool blnValue)
        {
            int iSettingsID = (int)_aniSettingsID;
            using(atACCContextEntities db2=atContext.CreateContext())
            {
                ANISeting _anisetting = db2.ANISetings.Where(x => x.id == iSettingsID).SingleOrDefault();
                if (_anisetting != null)
                {
                    _anisetting.Value = blnValue;
                    db2.ObjectStateManager.ChangeObjectState(_anisetting, EntityState.Modified);
                    db2.SaveChanges();
                }
            }
        }
        public static void AddToFireBase(string sMasterString)
        {
            Process process = new Process();
            process.StartInfo.FileName = "MobileSync.exe";
            string sArguments = sMasterString;
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void AddToPRSCart(string sMasterString, string sId)
        {
            Process process = new Process();
            process.StartInfo.FileName = "PRSCartSync.exe";
            string sArguments = sMasterString + " " + sId;
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void AddToPRSCart(string sMasterString, string sId,string sNew)
        {
            Process process = new Process();
            process.StartInfo.FileName = "PRSCartSync.exe";
            string sArguments = sMasterString + " " + sId + " " + sNew;
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void AddToDataSync(int _id,string sVtype)
        {
            Process process = new Process();
            process.StartInfo.FileName = "DataSync.exe";
            string sArguments = sVtype + " " + _id.ToString();
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void AddToDataTransfer(string sArgs)
        {
            Process process = new Process();
            process.StartInfo.FileName = "DataTransfer.exe";
            process.StartInfo.Arguments = sArgs;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void AddToFireBase(string sMasterString, string sId)
        {
            Process process = new Process();
            process.StartInfo.FileName = "MobileSync.exe";
            string sArguments = sMasterString + " \"" + sId;
            process.StartInfo.Arguments = sArguments;
            process.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
            process.Start();
        }
        public static void SetLocalVariable(ENLocalVariable SettingsID, string SettingsValue)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                int _isettingsID = (int)SettingsID;
                LocalVariable localvariable = sdb.LocalVariables.Where(x => x.id == _isettingsID).SingleOrDefault();
                if (localvariable != null)
                {
                    localvariable.LocalValue = SettingsValue;
                    sdb.ObjectStateManager.ChangeObjectState(localvariable, EntityState.Modified);
                    sdb.SaveChanges();
                }
            }

        }
        public static string getANIVariable(int _ivariableName)
        {
            ANIVariable variable = new ANIVariable();
            variable = entANIVariables.Where(x => x.id == _ivariableName).Single();
            if (variable.Value != null)
            {
                return variable.Value;
            }
            else
            {
                return variable.DefaultValue;
            }
        }
        public static string getANIVariable(string VariableName)
        {
            ANIVariable variable = new ANIVariable();
             variable = entANIVariables.Where(x => x.settingsName == VariableName).Single();
             if (variable.Value != null)
             {
                 return variable.Value;
             }
             else
             {
                 return variable.DefaultValue;
             }
        }
        public static string getFormattedValue(string Format, decimal _value)
        {
            string _FormattedValue;
            int NumberOfDecimals;
            decimal RoundedValue;
            if (Format != null && Format != "" && Format.Length > 1)
            {
                NumberOfDecimals = Format.Substring(1).ToInt32();
                if (NumberOfDecimals > 0)
                {
                    RoundedValue = Math.Round(_value, NumberOfDecimals,MidpointRounding.AwayFromZero);
                    _FormattedValue = RoundedValue.ToString(Format);
                }
                else
                {
                    _FormattedValue = _value.ToString(Format);
                }
            }
            else
            {
                _FormattedValue = _value.ToString();
            }
            return _FormattedValue;
        }
        public static List<int> getListofAnalysisTypes()
        {
            return new List<int>()
            {(int)ENMasterTypeT4.Projects
             ,(int)ENMasterTypeT4.CostCenter
            };
        }
        // For Checking Valid Email Id
        public static bool IsValidEmailId(string emailstring)
        {
            if (emailstring.Trim() == string.Empty)
            {
                return true;
            }
            return Regex.IsMatch(emailstring, @"\A(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)\Z", RegexOptions.IgnoreCase);
       

        }
        public static bool UpdatePLU(out string sMessage)
        {
            try
            {
                sMessage = "";
                SettingsDbEntities sdb = new SettingsDbEntities();
                WheighPLUUpdate _pluUpdate = sdb.WheighPLUUpdates.SingleOrDefault();
                if (_pluUpdate == null) { sMessage = "No Entries in PLU update settings"; return false; }
                string sPluPath = _pluUpdate.PLUPath;
                string sPluFormat = _pluUpdate.PLUFormat;
                string sPluFileName=_pluUpdate.PLUFileName;
                if (sPluPath == "") { sMessage = "PLU Path can't be blank!"; return false; }
                if (sPluFormat == "") { sMessage = "PLU Format can't be blank!"; return false; }
                if (sPluFileName == "") { sMessage = "PLU File Name can't be blank!"; return false; }
                if (!Directory.Exists(sPluPath)) { sMessage = "Invalid PLU Path!"; return false; }
                SqlHelper _sqlhelper = new SqlHelper();
                string sql = @"select vrl.PLUNO,p.Name,p.Code,prate.SalesRate,isnull(vrl.SenseWeighScale,0) as SenseWeighScale 
                ,max(pb.ExpiryDate) as ExpiryDate
                ,isnull(pu.Name,'') as Unit
                ,isnull(vrl.UserField1,'') as UserField1
                from TB_ADM_Product p
                inner join TB_ADM_ProductVRL vrl on p.id=vrl.FK_ProductID
                inner join TB_ADM_ProductRates prate on prate.FK_ProductID=p.id 
                left join TB_ADM_ProductBatch pb on pb.FK_ProductID=p.id
                left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id and pu.isBaseUnit=1
                where prate.isDefault=1
                and prate.FK_BatchID is null and prate.FK_RateID is null and prate.FK_UnitID is null
                and vrl.IsWeighingScaleProduct=1
                group by vrl.PLUNO,p.Name,p.Code,prate.SalesRate,vrl.SenseWeighScale,pu.Name,vrl.UserField1 order by convert(int,vrl.PLUNO) ";
                DataTable dtWh = new DataTable();
                dtWh = _sqlhelper.FillData(sql);

                if (dtWh.Rows.Count <= 0) { sMessage = "Nothing To Update"; return false; }
                string sFormatedString = "";
				string sPLUNo = "",sExpiryDate="";
                foreach(DataRow drow in dtWh.Rows)
                {
                    sPLUNo = drow["PLUNO"].ToString();   // plu.pluno.ToString() == "" ? "0" : plu.pluno.ToString();
                    sExpiryDate = drow["ExpiryDate"] == DBNull.Value ? "" : drow["ExpiryDate"].ToString().toDateTime().ToString("dd-MM-yy");

                    sFormatedString += sPluFormat.Replace("@PLUNO", sPLUNo)
                        .Replace("@PCODE", drow["Code"].ToString())
                        .Replace("@PNAME", drow["Name"].ToString())
                        .Replace("@SALESRATE", drow["SalesRate"].ToString())
                        .Replace("@SENSESCALE", (drow["SenseWeighScale"].ToString() == "True") ? "1" : "2")
                        .Replace("@EXPIRYDATE", sExpiryDate)
                        .Replace("@USERFIELD1", drow["UserField1"].ToString())
                        .Replace("@SALESUNIT", drow["Unit"].ToString()) + Environment.NewLine;
                }
                if (sFormatedString == "") { sMessage = "Invalid Format "; return false; }
                string sTempPath = Application.StartupPath + "\\" + sPluFileName; 
                if (File.Exists(sTempPath))
                {
                    File.Delete(sTempPath);
                }
                System.IO.File.WriteAllText(sTempPath, sFormatedString);
                sPluPath = sPluPath + "\\" + sPluFileName;
                if (File.Exists(sPluPath))
                {
                    File.Delete(sPluPath);
                }
                System.IO.File.Copy(sTempPath, sPluPath);
                sMessage = "PLU Updated successfully...";
                return true;
            }
            catch (Exception ex)
            {
                sMessage = ex.Message;
                return false;
            }     
           
        }
        public static bool IsValidMobileNo(string PhoneString)
        {
            if (PhoneString.Trim() == string.Empty)
            {
                return true;
            }
          return Regex.IsMatch(PhoneString,@"^(?:\+\d{1,3}|0\d{1,3}|00\d{1,2})?(?:\s?\(\d+\))?(?:[-\/\s.]|\d)+$",RegexOptions.IgnoreCase);
         

        }

        public static bool IsValidPincode(string pincodestring)
        {
            if (pincodestring.Trim() == string.Empty)
            {
                return true;
            }

            return Regex.IsMatch(pincodestring, @"^[0-9]{0,8}$", RegexOptions.IgnoreCase);
        
        }
        public static void ApplySecurity(ref atACCContextEntities db)
        {
            int iUserID = GlobalFunctions.LoginUserID.ToString2().ToInt32();
            LoginUser Loginuser = db.LoginUsers.Where(x => x.id == iUserID).SingleOrDefault();
            entMenuAccessRights = GlobalFunctions2.entMenuAccessRights = db.MenuAccessRights.Where(x => x.FK_UserID == iUserID).ToList();
        }
        public static List<EnContextID> GetPOSMenuIDs()
        {
            List<EnContextID> res = new List<EnContextID>();
            //ANI Masters
            res.Add(EnContextID.ANI_Masters);
            res.Add(EnContextID.ANI_Product);
            res.Add(EnContextID.ANI_ProductGroup);
            res.Add(EnContextID.ANI_Party);
            res.Add(EnContextID.ANI_Supplier);
            res.Add(EnContextID.ANI_Bank);
            res.Add(EnContextID.ANI_ChartofAccount);
            res.Add(EnContextID.ANI_Slab);
            res.Add(EnContextID.ANI_Batch);

            //ANI Transaction
            res.Add(EnContextID.ANI_Transactions);
            //Vouchers
            //res.Add(EnContextID.ANI_Vouchers);
            res.Add(EnContextID.ANI_CashReceiptView);
            res.Add(EnContextID.ANI_CashPaymentView);
            res.Add(EnContextID.ANI_BankReceiptView);
            res.Add(EnContextID.ANI_BankPaymentView);
            //Journal Entry
            //res.Add(EnContextID.ANI_JournalEntry);
            res.Add(EnContextID.ANI_JournalEntryView);
            res.Add(EnContextID.ANI_OpeningBalance);
            //Purchase
            //res.Add(EnContextID.ANI_Purchase);
            res.Add(EnContextID.ANI_PurchaseInvoice);
            res.Add(EnContextID.ANI_PurchaseReturn);
            //Sales
            //res.Add(EnContextID.ANI_Sales);
            res.Add(EnContextID.ANI_POSView);
            res.Add(EnContextID.ANI_POSReport);
            //Inventory
            //res.Add(EnContextID.ANI_Inventory);
            res.Add(EnContextID.ANI_ExcessView);
            res.Add(EnContextID.ANI_ShortageView);
            res.Add(EnContextID.ANI_OpeningStockView);

            //ANI Reports
            res.Add(EnContextID.ANI_Reports);
            //Masters
            res.Add(EnContextID.ANI_CheckListProduct);
            //Accountings
            //res.Add(EnContextID.ANI_rptAccounting);
            res.Add(EnContextID.ANI_rptDayBook);
            res.Add(EnContextID.ANI_LedgerReport);
            res.Add(EnContextID.ANI_ProfitAndLossAccountView);
            //Vouchers
            //res.Add(EnContextID.ANI_rptVoucherReports);
            res.Add(EnContextID.ANI_CashVoucherReport);
            res.Add(EnContextID.ANI_BankVoucherReport);
            //Purchase
            //res.Add(EnContextID.ANI_rptPurchase);
            res.Add(EnContextID.ANI_PurchaseReport);
            res.Add(EnContextID.ANI_frmPurchaseReturnReport);
            //Sales
            //res.Add(EnContextID.ANI_rptSales);
            res.Add(EnContextID.ANI_POS);
            //res.Add(EnContextID.ANI_POSReport);
            //Inventory
            //res.Add(EnContextID.ANI_rptInventory);
            res.Add(EnContextID.ANI_StockLedger);
            res.Add(EnContextID.ANI_StockList);
            res.Add(EnContextID.ANI_StockValuation);
            res.Add(EnContextID.ANI_BatchExpiryReport);

            //Tax Reports
            //res.Add(EnContextID.ANI_rptTaxReports);
            res.Add(EnContextID.ANI_VATReport);
            res.Add(EnContextID.ANI_GSTReport);

            res.Add(EnContextID.ANI_frmAccountBalance);
            res.Add(EnContextID.ANI_ProfitReport);
            res.Add(EnContextID.ADM_frmDailySummaryReport);

            //ADM Settings
            res.Add(EnContextID.ADM_Settings);
            res.Add(EnContextID.ADM_SettingsView);

            //ADM Masters
            res.Add(EnContextID.ADM_Masters);
            res.Add(EnContextID.ADM_Employee);
            res.Add(EnContextID.ADM_LoginUser);
            res.Add(EnContextID.ADM_MenuAccessRightsView);
            res.Add(EnContextID.ADM_CompanyView);
            res.Add(EnContextID.ANI_FinancialPeriod);
            res.Add(EnContextID.ADM_DenominationView);
            res.Add(EnContextID.ADM_CloseCashView);

            //ADM Tools
            res.Add(EnContextID.ADM_Tools);
            res.Add(EnContextID.ADM_AutoBackupView);
            res.Add(EnContextID.ADM_BackupCompany);
            res.Add(EnContextID.ADM_RestoreCompany);
            res.Add(EnContextID.ADM_InvoiceDesigner);
            res.Add(EnContextID.ADM_BarcodeDesignerView);
            res.Add(EnContextID.ADM_ImportView);
            res.Add(EnContextID.ADM_ApplyDiscount);
            res.Add(EnContextID.ADM_ApplySlabView);
            res.Add(EnContextID.ADM_BarcodePrinterView);
            res.Add(EnContextID.ADM_SubscriptionView);
            res.Add(EnContextID.ADM_RegistrationDetailsView);
            res.Add(EnContextID.ADM_WeighmachinePLUView);
            res.Add(EnContextID.ADM_ApplyRates);
            res.Add(EnContextID.ADM_ApplySlabView);

            //Help
            res.Add(EnContextID.ADM_Help);
            res.Add(EnContextID.ANI_ShortcutListView);
            res.Add(EnContextID.ANI_AboutUSView);

            return res;
        }
        public static void ChangeMenuParent(List<MenuDetail> menuDetails)
        {
            //ANI Trans
            List<MenuDetail> mds = menuDetails.Where(x => 
                x.Parentid == (int)EnContextID.ANI_Vouchers ||
                x.Parentid == (int)EnContextID.ANI_JournalEntry ||
                x.Parentid == (int)EnContextID.ANI_Purchase ||
                x.Parentid == (int)EnContextID.ANI_Sales ||
                x.Parentid == (int)EnContextID.ANI_Inventory
                )
                .ToList();
            foreach (MenuDetail md in mds)
            {
                if (md.Parentid == (int)EnContextID.ANI_Vouchers)
                    md.DisplayPosition = 1;
                else if (md.Parentid == (int)EnContextID.ANI_JournalEntry)
                    md.DisplayPosition = 2;
                else if (md.Parentid == (int)EnContextID.ANI_Purchase)
                    md.DisplayPosition = 3;
                else if (md.Parentid == (int)EnContextID.ANI_Inventory)
                    md.DisplayPosition = 4;
                else
                    md.DisplayPosition = 5;
                md.Parentid = (int)EnContextID.ANI_Transactions;
                md.MenuCaption = md.FullCaption;
                md.CaptionArabic = md.FullCaptionArabic;
            }


            //ANI Reports
            mds = menuDetails.Where(x =>
                x.Parentid == (int)EnContextID.ANI_rptAccounting ||
                x.Parentid == (int)EnContextID.ANI_rptVoucherReports ||
                x.Parentid == (int)EnContextID.ANI_rptPurchase ||
                x.Parentid == (int)EnContextID.ANI_rptSales ||
                x.Parentid == (int)EnContextID.ANI_rptInventory ||
                x.Parentid == (int)EnContextID.ANI_rptTaxReports ||
                x.Parentid == (int)EnContextID.ANI_CheckListMasters
                )
                .ToList();
            foreach (MenuDetail md in mds)
            {
                if (md.Parentid == (int)EnContextID.ANI_rptAccounting)
                    md.DisplayPosition = 1;
                else if (md.Parentid == (int)EnContextID.ANI_rptVoucherReports)
                    md.DisplayPosition = 2;
                else if (md.Parentid == (int)EnContextID.ANI_rptPurchase)
                    md.DisplayPosition = 3;
                else if (md.Parentid == (int)EnContextID.ANI_rptSales)
                    md.DisplayPosition = 4;
                else if (md.Parentid == (int)EnContextID.ANI_rptInventory)
                    md.DisplayPosition = 5;
                else
                    md.DisplayPosition = 6;
                md.Parentid = (int)EnContextID.ANI_Reports;
                md.MenuCaption = md.FullCaption;
                md.CaptionArabic = md.FullCaptionArabic;
            }
        }
        public static void LoadMenuDetails(ref atACCContextEntities db)
        {
            int iUserID = GlobalFunctions.LoginUserID.ToString2().ToInt32();
            LoginUser Loginuser = db.LoginUsers.Where(x => x.id == iUserID).SingleOrDefault();
            GlobalFunctions.ApplySecurity(ref db);
            List<MenuAccessRights> m_MenuAccessRights = GlobalFunctions.entMenuAccessRights;
            var menudetails = (
                 from md in db.MenuDetails.Where(x=>x.status==true || POSMode && x.id == (int)EnContextID.ANI_POSView).ToList()
                 join ar in m_MenuAccessRights
                 on md.id equals ar.FK_MenuContextID into mdr
                 from m in mdr.DefaultIfEmpty()
                 select new
                 {
                     md,
                     MenuVisible = (m == null ? false : m.MenueVisible.toBool()),
                     EnableSave = (m == null ? false : m.EnableSave.toBool()),
                     EnableDelete = (m == null ? false : m.EnableDelete.toBool()),
                     EnablePrint = (m == null ? false : m.EnablePrint.toBool()),
                     EnableEdit = (m == null ? false : m.EnableEdit.toBool())
                 }).ToList();
            
            menudetails.ForEach(x =>
            {
                if (Loginuser.FK_RoleID != (int)ENUserRole.PowerUsers && Loginuser.FK_RoleID!=(int)ENUserRole.BuiltinAdmin && Loginuser.FK_RoleID!=(int)ENUserRole.Administrators && ((x.md.isForm == true) || (x.md.isDialog == true)))
                {
                    x.md.EnableSave = x.EnableSave;
                    x.md.EnableEdit = x.EnableEdit;
                    x.md.EnablePrint = x.EnablePrint;
                    x.md.EnableDelete = x.EnableDelete;
                    x.md.MenuVisible = x.MenuVisible;
                }
            });
            entMenuDetails = GlobalFunctions2.entMenuDetails = new List<MenuDetail>();
            entMenuDetails = menudetails.Select(x => x.md).ToList();
            entMenuDetails.ForEach(x =>
            {
                if (Loginuser.FK_RoleID == (int)ENUserRole.Administrators || Loginuser.FK_RoleID==(int)ENUserRole.BuiltinAdmin || Loginuser.FK_RoleID==(int)ENUserRole.PowerUsers) // is Admin
                {
                    x.EnableSave = true;
                    x.EnableEdit = true;
                    x.EnablePrint = true;
                    x.EnableDelete = true;
                    x.MenuVisible = true;
                }
                else if (((x.isForm == false) && (x.isDialog == false)))
                {
                    if (isAnyActiveChild(x.id))
                    {
                        x.EnableSave = true;
                        x.EnableEdit = true;
                        x.EnablePrint = true;
                        x.EnableDelete = true;
                        x.MenuVisible = true;
                    }
                    else
                    {
                        x.EnableSave = false;
                        x.EnableEdit = false;
                        x.EnablePrint = false;
                        x.EnableDelete = false;
                        x.MenuVisible = false;
                    }
                }

            });
            
            HideMenuBasedonSettings();
            if (Loginuser.FK_RoleID != (int)ENUserRole.PowerUsers)
            {
                HidePowerUserMenus();
            }
            if (Loginuser.FK_RoleID != (int)ENUserRole.Administrators)
            {
                HideAdminUserMenus();
            }
            MenuDetail mdInitial = entMenuDetails.Where(x => x.id == 2).FirstOrDefault();
            if (mdInitial != null)
            {
                mdInitial.Icon = GlobalFunctions._oemData.IConData;
            }
            if(blnProjectAsJobCard)
            {
                foreach(MenuDetail menu in entMenuDetails.Where(x=> x.FullCaption.Contains("Project")))
                {
                    menu.MenuCaption = menu.MenuCaption.Replace("Project", "Job Card");
                    menu.FullCaption = menu.FullCaption.Replace("Project", "Job Card");
                }
            }
            if (blnManpowerSupplyManagement)
            {
                foreach (MenuDetail menu in entMenuDetails.Where(x => x.FullCaption.Contains("Product")))
                {
                    menu.MenuCaption = menu.MenuCaption.Replace("Product", "Profile");
                    menu.FullCaption = menu.FullCaption.Replace("Product", "Profile");
                }
                foreach (MenuDetail menu in entMenuDetails.Where(x => x.FullCaption.Contains("Purchase")))
                {
                    menu.MenuCaption = menu.MenuCaption.Replace("Purchase", "Acquisition");
                    menu.FullCaption = menu.FullCaption.Replace("Purchase", "Acquisition");
                }
                foreach (MenuDetail menu in entMenuDetails.Where(x => x.FullCaption.Contains("Sales")))
                {
                    menu.MenuCaption = menu.MenuCaption.Replace("Sales", "Placement");
                    menu.FullCaption = menu.FullCaption.Replace("Sales", "Placement");
                }
                foreach (MenuDetail menu in entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ProductSubGroupView
                    || x.id == (int)EnContextID.ANI_ProductCategoryView || x.id == (int)EnContextID.ANI_ProductBrandView))
                {
                    menu.MenuVisible = false;
                }
            }
            if (POSMode)
            {
                entMenuDetails = new List<MenuDetail>(entMenuDetails.Where(x => GetPOSMenuIDs().Contains((EnContextID)x.id)).ToList());
                ChangeMenuParent(entMenuDetails);
            }
            GlobalFunctions2.entMenuDetails = entMenuDetails;
        }
        public static void HideAdminUserMenus()
        {
            // Impliment Code Here
        }
        public static void HidePowerUserMenus()
        {
            if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_MasterType).ToList().Count > 0)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_MasterType).SingleOrDefault().MenuVisible = false;
            }
            if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SlabAccountSettingView).ToList().Count > 0)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SlabAccountSettingView).SingleOrDefault().MenuVisible = false;
            }
        }
        public static void HideMenuBasedonSettings()
        {
            if(!GlobalFunctions.blnSalesTracking)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesTrackingReportView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesTrackingReportView).SingleOrDefault().MenuVisible = false;
                }
            }
            if(!GlobalFunctions.blnSupplierProduct)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProductSupplierMappingView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProductSupplierMappingView).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnUserWiseBranch)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_UserBranchMappingView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_UserBranchMappingView).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnSessionManagement)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CloseCashView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CloseCashView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_DenominationView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_DenominationView).SingleOrDefault().MenuVisible = false;
                }

            }
            if(!GlobalFunctions.blnPaymentTerminal)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PaymentTerminalView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PaymentTerminalView).SingleOrDefault().MenuVisible = false;
                }
            }
            if(!GlobalFunctions.blnSerialNumberTracking)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SerialTrackerView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SerialTrackerView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SerializedProductReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SerializedProductReport).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnTransactionAnalysis)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectStatusView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectStatusView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectReport).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectBalanceReportView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProjectBalanceReportView).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnEnableWac)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_WAC).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_WAC).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_WACReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_WACReport).SingleOrDefault().MenuVisible = false;
                }
              
            }
            if (!GlobalFunctions.blnEnableMaterialIssue)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialIssueView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialIssueView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListMaterialIssueView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListMaterialIssueView).SingleOrDefault().MenuVisible = false;
                }

            }
            if (!GlobalFunctions.blnTax1)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX1Report).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX1Report).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnTax2)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX2Report).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX2Report).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnTax3)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX3Report).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_TAX3Report).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnEnableLoyaltyCard)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyPointSettingView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyPointSettingView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyProgramView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyProgramView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProductLoyaltyMappingView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ProductLoyaltyMappingView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PeriodRangeView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PeriodRangeView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyCustomerView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_LoyaltyCustomerView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmLoyaltyReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmLoyaltyReport).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnEnablePromotion)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PromotionSettingView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_PromotionSettingView).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PromotionReportView).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PromotionReportView).SingleOrDefault().MenuVisible = false;
                }
                
            }
            if (!GlobalFunctions.blnVAT)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_VATReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_VATReport).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnGST)
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_GSTReport).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_GSTReport).SingleOrDefault().MenuVisible = false;
                }
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ApplyHSNCode).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_ApplyHSNCode).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnBatch) 
            {
                if (entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_Batch).ToList().Count > 0)
                {
                    entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_Batch).SingleOrDefault().MenuVisible = false;
                }
            }
            if (!GlobalFunctions.blnMultiRate)
            { 
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_Multirate).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListMultiRate).SingleOrDefault().MenuVisible = false; 
            }
            if (!GlobalFunctions.blnMultiCurrency)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CurrencyView).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnablePOS && !GlobalFunctions.POSMode)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_POS).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListPOS).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_POSView).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnableMaterialReceipt)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialReceipt).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialReceiptSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListMaterialReceipt).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialReceiptReport).SingleOrDefault().MenuVisible = false;

            }
            if (!GlobalFunctions.blnEnablePurchaseOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseOrder).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseOrderSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseOrderView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListPurchaseOrder).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnablePurchaseEstimation)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseEstimation).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseEstimationSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmPurchaseEstimationReport).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListPurchaseEstimation).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnableDeliveryNote)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_DeliveryNote).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_DeliveryNoteSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListDeliveryNote).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmDeliveryNoteReport).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnableSalesOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesOrder).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesOrderSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListSalesOrder).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmSalesOrderReport).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnableSalesEstimation)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesEstimation).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesEstimationSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListSalesEstimation).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmSalesEstimationReport).SingleOrDefault().MenuVisible = false;
            }
            if (!GlobalFunctions.blnEnableSalesCosting)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesCostingView).SingleOrDefault().MenuVisible = false;                
            }
            if (!GlobalFunctions.blnEnableSalesPacking)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesPackingView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInBankVoucher)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_BankReceiptSanctioningView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_BankPaymentSanctioningView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInCashVoucher)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CashReceiptSanctioningView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CashPaymentSanctioningView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInBankVoucher && !blnSanctioningRequiredInCashVoucher)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_VoucherSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInDamage && !blnSanctioningRequiredInExcess && !blnSanctioningRequiredInShortage && !blnSanctioningRequiredInOpeningStock)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_InventorySanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInMaterialReceipt && !blnSanctioningRequiredInPurchaseEstimation
                && !blnSanctioningRequiredInPurchaseOrder && !blnSanctioningRequiredInPurchaseInvoice && !blnSanctioningRequiredInPurchaseReturn)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInSalesEstimation && !blnSanctioningRequiredInSalesOrder && !blnSanctioningRequiredInSalesReturn
                && !blnSanctioningRequiredInSalesInvoice && !blnSanctioningRequiredInDeliveryNote)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInServicePurchaseInvoice && !blnSanctioningRequiredInServicePurchaseOrder
                && !blnSanctioningRequiredInServiceSalesInvoice && !blnSanctioningRequiredInServiceSalesOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInCounterSales)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CounterSalesSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInCreditNote)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CreditNoteSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInDamage)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_DamageSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInDebitNote)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_DebitNoteSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInDeliveryNote)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_DeliveryNoteSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInExcess)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ExcessSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInFloorSales)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_FloorSalesSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInJournalEntry)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_JournalEntrySanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInMaterialReceipt)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_MaterialReceiptSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInOpeningBalance)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_OpeningBalanceSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInOpeningStock)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_OpeningStockSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInPurchaseEstimation)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseEstimationSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInPurchaseInvoice)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseInvoiceSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInPurchaseOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseOrderSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInPurchaseReturn)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_PurchaseReturnSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInSalesEstimation)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesEstimationSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInSalesInvoice)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesInvoiceSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInSalesOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesOrderSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInSalesReturn)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SalesReturnSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInServicePurchaseInvoice)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServicePurchaseSanctionView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInServicePurchaseOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServicePurchaseOrderSanctionView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInServiceSalesInvoice)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesSanctionView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInServiceSalesOrder)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesOrderSanctionView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSanctioningRequiredInShortage)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ShortageSanctioning).SingleOrDefault().MenuVisible = false;
            }
            if (!blnService)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceGroup).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_Service).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_msService).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServicePurchaseOrderSanctionView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServicePurchaseOrderView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesSanctionView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServicePurchaseSanctionView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesInvoiceView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesOrderSanctionView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSalesOrderView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_ServiceSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListService).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServiceGroup).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServiceInvoice).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServicePurchase).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServicePurchaseOrer).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServiceSales).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CheckListServiceSalesOrder).SingleOrDefault().MenuVisible = false;
            }
            if (!blnBudget)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_BudgetView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_BudgetAnalysis).SingleOrDefault().MenuVisible = false;
            }
            if (!blnCounterSales)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CounterSales).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_CounterSalesSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmCheckListCounterSales).SingleOrDefault().MenuVisible = false;
            }
            if (!blnFloorSales)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_FloorSales).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_FloorSalesSanctioning).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_frmCheckListFloorSales).SingleOrDefault().MenuVisible = false;                
            }
            if (!blnShowAgentInSales && !blnShowAgentInPurchaseInvoice)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_AgentView).SingleOrDefault().MenuVisible = false;
            }
            if (!blnAgentCommissionInSalesInvoice && !blnAgentCommissionInPurchaseInvoice)
            {
                entMenuDetails.Where(x=>x.id == (int)EnContextID.ADM_AgentCommission).SingleOrDefault().MenuVisible = false;
            }
            if (!blnEnableSalesmanCommissionInSales)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CommissionSlab).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_SalesmanCommission).SingleOrDefault().MenuVisible = false;
            }
            if (!blnSerialNumberTracking)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ANI_SerialTrackerView).SingleOrDefault().MenuVisible = false;
            }

            if (!blnCompanyDocumentManagement)
            {
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_CompanyDocumentsView).SingleOrDefault().MenuVisible = false;
                entMenuDetails.Where(x => x.id == (int)EnContextID.ADM_frmCheckListCompanyDocuments).SingleOrDefault().MenuVisible = false;
            }
        }
        public static bool isAnyActiveChild(int menuID)
        {
            bool isActive=entMenuDetails.Where(x => x.Parentid == menuID && x.MenuVisible == true).Any();
            if (isActive)
            {
                return true;
            }
            else
            {
                foreach (MenuDetail menu in entMenuDetails.Where(x => x.Parentid == menuID).ToList())
                {
                   isActive=isActive || isAnyActiveChild(menu.id);
                }
            }
            return isActive;
        }
        public static string getSequenceNo(int iTransactionID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo,int iFinancialPeriodID)
        {
            try
            {
                DataTable dtSeq = new DataTable();

                SqlHelper sqlHelper = new SqlHelper();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFinancialPeriodID);
                SqlParameter paramLocationID = new SqlParameter("LocationID", GlobalFunctions.LoginLocationID);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramTransactionTypeID);
                sqlParameters.Add(paramSalesOrPurchaseTypeID);
                sqlParameters.Add(paramDepoID);
                sqlParameters.Add(paramInputVNo);
                sqlParameters.Add(paramFiscalPeriodID);
                sqlParameters.Add(paramLocationID);

                dtSeq = sqlHelper.ExecuteProcedure("sp_GetSequenceNumber", sqlParameters).Tables[0];
                if (dtSeq.Rows.Count > 0)
                {
                    return dtSeq.Rows[0][0].ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw ex;
            }
        }
        public static string getSequenceNo(int iTransactionID,int SalesOrPurchaseTypeID,int DepoID,string sInputVoucherNo)
        {
            try
            {
                DataTable dtSeq = new DataTable();

                SqlHelper sqlHelper = new SqlHelper();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo=new SqlParameter("InputVNo",sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", -1);
                SqlParameter paramLocationID = new SqlParameter("LocationID", GlobalFunctions.LoginLocationID);
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(paramTransactionTypeID);
                sqlParameters.Add(paramSalesOrPurchaseTypeID);
                sqlParameters.Add(paramDepoID);
                sqlParameters.Add(paramInputVNo);
                sqlParameters.Add(paramFiscalPeriodID);
                sqlParameters.Add(paramLocationID);
                dtSeq = sqlHelper.ExecuteProcedure("sp_GetSequenceNumber", sqlParameters).Tables[0];
                if (dtSeq.Rows.Count > 0)
                {
                    return dtSeq.Rows[0][0].ToString();
                }
                else
                {
                    return "1";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw ex;
            }
        }
        public static void LoadProductUserTypes(int iNo)
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("No", iNo));
            DataSet ds = sqlh.ExecuteProcedure("sp_GetProductUserTypes", sqlParameters);
            switch (iNo)
            {
                case 1:
                    dtUserTypes1 = ds.Tables[0];
                    break;
                case 2:
                    dtUserTypes2 = ds.Tables[0];
                    break;
                case 3:
                    dtUserTypes3 = ds.Tables[0];
                    break;
                case 4:
                    dtUserTypes4 = ds.Tables[0];
                    break;
                default:
                    break;
            }

        }
        public static List<UserType1> GetProductUserType1(int iProductID)
        {
            dtUserTypes1.DefaultView.RowFilter = "FK_ProductID = " + iProductID;
            return dtUserTypes1.DefaultView.ToTable().AsEnumerable()
                .Select(x => new UserType1() { Name = x["UserType1"].ToString() }).ToList();
        }
        public static List<UserType2> GetProductUserType2(int iProductID)
        {
            dtUserTypes2.DefaultView.RowFilter = "FK_ProductID = " + iProductID;
            return dtUserTypes2.DefaultView.ToTable().AsEnumerable()
                .Select(x => new UserType2() { Name = x["UserType2"].ToString() }).ToList();
        }
        public static List<UserType3> GetProductUserType3(int iProductID)
        {
            dtUserTypes3.DefaultView.RowFilter = "FK_ProductID = " + iProductID;
            return dtUserTypes3.DefaultView.ToTable().AsEnumerable()
                .Select(x => new UserType3() { Name = x["UserType3"].ToString() }).ToList();
        }
        public static List<UserType4> GetProductUserType4(int iProductID)
        {
            dtUserTypes4.DefaultView.RowFilter = "FK_ProductID = " + iProductID;
            return dtUserTypes4.DefaultView.ToTable().AsEnumerable()
                .Select(x => new UserType4() { Name = x["UserType4"].ToString() }).ToList();
        }
        public static void CopyData(Object source, Object target, bool CopyID = false)
		{
			Type sourceType = source.GetType();
			Type targetType = target.GetType();
			PropertyInfo[] srcProps = sourceType.GetProperties();
			foreach(PropertyInfo srcProp in srcProps)
			{
				PropertyInfo targetProperty = targetType.GetProperty(srcProp.Name);
				if(!isValidDataType(srcProp.PropertyType.ToString()))
				{
					continue;
				}
				if(srcProp.Name == "id" && CopyID == false)
				{
					continue;
				}
				if(!srcProp.CanRead)
				{
					continue;
				}

				if(targetProperty == null)
				{
					continue;
				}
				if(!targetProperty.CanWrite)
				{
					continue;
				}
				if(targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
				{
					continue;
				}
				if((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
				{
					continue;
				}
				if(!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
				{
					continue;
				}
				// Passed all tests, lets set the value
				try
				{

					targetProperty.SetValue(target, srcProp.GetValue(source, null), null);
				}
				catch(Exception) { }
			}

		}
		public static void ApplyNumericCellStyle(string format,params DataGridViewColumn[] cols)
		{
			foreach(DataGridViewColumn item in cols)
			{
				item.DefaultCellStyle.Format = format;
				item.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
			}
		}
        public static void ApplyComboBoxStyle(ComboBox cb)
        {
			cb.DropDownStyle = ComboBoxStyle.DropDown;
			cb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			cb.AutoCompleteSource = AutoCompleteSource.ListItems;
            cb.DropDownHeight = 256;
            cb.SelectedIndex = -1;
        }
		public static void DetachEntities(ref atACCContextEntities db)
		{
			foreach(ObjectStateEntry Entry in db.ObjectStateManager.GetObjectStateEntries(System.Data.EntityState.Added))
			{
				if(Entry.Entity != null)
				{
					db.Detach(Entry.Entity);
				}
			}
			foreach(ObjectStateEntry Entry in db.ObjectStateManager.GetObjectStateEntries(System.Data.EntityState.Modified))
			{
				if(Entry.Entity != null)
				{
					db.Detach(Entry.Entity);
				}
			}
		}
		public static void AllowNumericCharOnly(object sender, KeyPressEventArgs e)
		{
			if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
            (e.KeyChar != '.') && (e.KeyChar != '-'))
			{
				e.Handled = true;
			}

            // only allow one decimal point
            if ((sender as TextBox).SelectedText != "")
            {
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Replace((sender as TextBox).SelectedText, "").IndexOf('.') > -1))
                {
                    e.Handled = true;
                }
            }
            else
            {
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                {
                    e.Handled = true;
                }
            }
		}
        public static void AllowMultiQty(object sender, KeyPressEventArgs e)
        {
            string sText = (sender as TextBox).GetCharInsertText(e.KeyChar);
            decimal? dcFractPart = Math.Abs(sText.ToDecimal() % 1);
            if (dcFractPart > 0)
            {
                bool isSingleDigit = sText.Substring(sText.IndexOf('.') + 1).Count() == 1;
                if (!isSingleDigit && (dcFractPart * 100 / dcMultiQtyRevCF >= 1))
                    e.Handled = true;
            }
        }
        public static void ActivateDialog(MenuDetail md)
        {
            try
            {
                string AssemblyName = md.AssemblyName;
                string ClassName = md.ClassName;
                if (ClassName.Contains("AboutUSView"))
                {
                    ClassName = "atACC.UI.AboutUSView";
                    AssemblyName = "atACC.UI";
                }
                AssemblyName = AssemblyName.Replace("atACC", "ERP");
                Assembly assembly;
                if (AssemblyName == "ERP.UI")
                {
                    assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".exe");
                }
                else
                {
                    assembly = Assembly.LoadFile(Application.StartupPath + "\\" + AssemblyName + ".dll");
                }
                Type type = assembly.GetType(ClassName);
                Form form = (Form)Activator.CreateInstance(type);
                form.Icon = UICommon._currentICon;
                if (form is ISearchFormBase)
                {
                    ((ISearchFormBase)form).iContextID = md.id;
                }
                switch (LanguageCulture.ToString2())
                {
                    case "":
                        form.Text = md.MenuCaption;
                        break;
                    case "en-US":
                        form.Text = md.MenuCaption;
                        break;
                    case "ar-QA":
                        form.Text = md.CaptionArabic == null ? md.MenuCaption : md.CaptionArabic;
                        break;
                    case "fr-FR":
                        form.Text = md.CaptionFrench == null ? md.MenuCaption : md.CaptionFrench;
                        break;
                    case "ml-IN":
                        form.Text = md.CaptionMalayalam == null ? md.MenuCaption : md.CaptionMalayalam;
                        break;
                    case "hi-IN":
                        form.Text = md.CaptionHindi == null ? md.MenuCaption : md.CaptionHindi;
                        break;
                    case "es-ES":
                        form.Text = md.CaptionSpanish == null ? md.MenuCaption : md.CaptionSpanish;
                        break;
                    case "si-LK":
                        form.Text = md.CaptionSinhala == null ? md.MenuCaption : md.CaptionSinhala;
                        break;
                }
                form.StartPosition = FormStartPosition.CenterScreen;
                form.ShowDialog();

                if (GlobalFunctions.AutoLogOut == true)
                {
                    atACC.UI.UIClasses.UICommon.frmNewDashboard.LogOut();  // for logout from close session
                    GlobalFunctions.AutoLogOut = false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show("On Development");
            }
        }
        public static string GetExtensionFromByteArray(byte[] fileBytes)
        {
            if (fileBytes == null || fileBytes.Length < 4)
                return ".bin";

            // JPEG
            if (fileBytes[0] == 0xFF && fileBytes[1] == 0xD8)
                return ".jpg";

            // PNG
            if (fileBytes[0] == 0x89 && fileBytes[1] == 0x50 &&
                fileBytes[2] == 0x4E && fileBytes[3] == 0x47)
                return ".png";

            // GIF87a / GIF89a
            if (fileBytes[0] == 0x47 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x38)
                return ".gif";

            // PDF
            if (fileBytes[0] == 0x25 && fileBytes[1] == 0x50 &&
                fileBytes[2] == 0x44 && fileBytes[3] == 0x46)
                return ".pdf";

            // ZIP / DOCX / XLSX / PPTX (OOXML files)
            if (fileBytes[0] == 0x50 && fileBytes[1] == 0x4B &&
                fileBytes[2] == 0x03 && fileBytes[3] == 0x04)
                return ".zip";

            // RAR
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x61 &&
                fileBytes[2] == 0x72 && fileBytes[3] == 0x21)
                return ".rar";

            // 7-Zip
            if (fileBytes[0] == 0x37 && fileBytes[1] == 0x7A &&
                fileBytes[2] == 0xBC && fileBytes[3] == 0xAF)
                return ".7z";

            // MP3
            if (fileBytes[0] == 0x49 && fileBytes[1] == 0x44 &&
                fileBytes[2] == 0x33)
                return ".mp3";

            // MP4
            if (fileBytes.Length > 11 &&
                fileBytes[4] == 0x66 && fileBytes[5] == 0x74 &&
                fileBytes[6] == 0x79 && fileBytes[7] == 0x70)
                return ".mp4";

            // WAV
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x46 &&
                fileBytes[8] == 0x57 && fileBytes[9] == 0x41 &&
                fileBytes[10] == 0x56 && fileBytes[11] == 0x45)
                return ".wav";

            // AVI
            if (fileBytes[0] == 0x52 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x46 && fileBytes[3] == 0x46 &&
                fileBytes[8] == 0x41 && fileBytes[9] == 0x56 &&
                fileBytes[10] == 0x49)
                return ".avi";

            // BMP
            if (fileBytes[0] == 0x42 && fileBytes[1] == 0x4D)
                return ".bmp";

            // TIFF (little endian)
            if (fileBytes[0] == 0x49 && fileBytes[1] == 0x49 &&
                fileBytes[2] == 0x2A && fileBytes[3] == 0x00)
                return ".tif";

            // TIFF (big endian)
            if (fileBytes[0] == 0x4D && fileBytes[1] == 0x4D &&
                fileBytes[2] == 0x00 && fileBytes[3] == 0x2A)
                return ".tif";

            // ICO
            if (fileBytes[0] == 0x00 && fileBytes[1] == 0x00 &&
                fileBytes[2] == 0x01 && fileBytes[3] == 0x00)
                return ".ico";

            // EXE / DLL
            if (fileBytes[0] == 0x4D && fileBytes[1] == 0x5A)
                return ".exe";

            // XML (very basic check)
            if (fileBytes[0] == 0x3C && fileBytes[1] == 0x3F &&
                fileBytes[2] == 0x78 && fileBytes[3] == 0x6D)
                return ".xml";

            return ".bin"; // Unknown default
        }
        public static void UpdateSettingsDBColumn()
        {
            try
            {
                string sLocalConnection = @"Data Source=" + Application.StartupPath + "\\SettingsDb.sdf; Password = atl@123";
                using (SqlCeConnection con = new SqlCeConnection(sLocalConnection))
                {
                    con.Open();
                    string Query = "select islocaldb from tblServerDetails ";
                    try
                    {
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        Query = "alter table tblServerDetails add islocaldb bit  ";
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }

                    Query = "alter table tblRegistration add isClient bit ";
                    try
                    {
                        using (SqlCeCommand cmd = new SqlCeCommand(Query, con))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch
                    {
                        
                    }
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }

        }
        public static int GetBranchIdFromDepoId(atACCContextEntities db, int iDepoID)
        {
            Branch parentBr = (from br in db.Branches
                         join parentbr in db.Branches on br.FK_Under equals parentbr.id
                         where br.id == iDepoID
                         select parentbr).SingleOrDefault();
            if(parentBr != null)
            {
                if (parentBr.FK_BranchType != (int)ENMVBranchType.Depot)
                    return parentBr.id;
                else
                    return GetBranchIdFromDepoId(db, parentBr.id);
            }
            return 0;
        }
        public static string getBranchNameFromID(int iID)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                Branch branch = db.Branches.FirstOrDefault(x => x.id == iID);
                if (branch != null) return branch.Name;
            }
            return "";
        }
        
        #endregion
    }
}
