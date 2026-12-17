using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;

namespace atACC.CommonMessages
{
    public partial class MessageKeys
    {
        public static string MsgApplicationName { get; set; }
		//public static string MsgNameMustbeEntered { get { return "MsgNameMustbeEntered"; } }
		//public static string MsgAreYouSureToClose { get { return "MsgAreYouSureToClose"; } }
		//public static string MsgCodeMustbeEntered { get { return "MsgCodeMustbeEntered"; } }
		//public static string MsgTypeMustbeSpecified { get { return "MsgTypeMustbeSpecified"; } }
		//public static string MsgAccountShouldbeSelected { get { return "MsgAccountShouldbeSelected"; } }
		//public static string MsgBranchTypeMustbeEntered { get { return "MsgBranchTypeMustbeEntered"; } }
		//public static string MsgBranchUnderShouldbeSelected { get { return "MsgBranchUnderShouldbeSelected"; } }
		//public static string MsgLoginNameMustbeEntered { get { return "MsgLoginNameMustbeEntered"; } }
		//public static string MsgPasswordMustbeEntered { get { return "MsgPasswordMustbeEntered"; } }
		//public static string MsgConfirnPasswordMustbeEntered { get { return "MsgConfirmPasswordMustbeEntered"; } }
		//public static string MsgEmployeeMustbeChosen { get { return "MsgEmployeeMustbeChosen"; } }
		//public static string MsgUserRoleMustbeChosen { get { return "MsgUserRoleMustbeChosen"; } }
		//public static string MsgMasterTypeMustbeSelected { get { return "MsgMasterTypeMustbeSelected"; } }
		//public static string MsgCashAccountShouldbeSelected { get { return "MsgCashAccountShouldbeSelected"; } }
		//public static string MsgGroupCodeMustbeEntered { get { return "MsgGroupCodeMustbeEntered"; } }
		//public static string MsgGroupNameMustbeEntered { get { return "MsgGroupNameMustbeEntered"; } }
		//public static string MsgLedgerCodeMustbeEntered { get { return "MsgLedgerCodeMustbeEntered"; } }
		//public static string MsgLedgerNameMustbeEntered { get { return "MsgLedgerNameMustbeEntered"; } }
		//public static string MsgShortNameMustbeEntered { get { return "MsgShortNameMustbeEntered"; } }
		//public static string MsgRangeFrom { get { return "MsgRangeFrom"; } }
		//public static string MsgRangeTo { get { return "MsgRangeTo"; } }
		//public static string MsgMustBeEntered { get { return "MsgMustBeEntered"; } }
		//public static string MsgValueType { get { return "MsgValueType"; } }
		//public static string MsgCalculationBase { get { return "MsgCalculationBase"; } }
		//public static string MsgSlabType { get { return "MsgSlabType"; } }
		//public static string MsgValue { get { return "MsgValue"; } }
		//public static string MsgApplicationNameMustbeEntered { get { return "MsgProductNameMustbeEntered"; } }
		//public static string MsgProductGroupMustbeSelected { get { return "MsgProductGroupMustbeSelected"; } }
		//public static string MsgVoucherNoMustbeSelected { get { return "MsgVoucherNoMustbeSelected"; } }
		//public static string MsgMustbeSelected { get { return "MsgMustbeSelected"; } }
		//public static string MsgExchangeRate { get { return "MsgExchangeRate"; } }
		//public static string MsgCannotBeBlank { get { return "MsgCannotBeBlank"; } }
		//public static string MsgAtleastOneRowMustbeEntered { get { return "MsgAtleastOneRowMustbeEntered"; } }
		//public static string MsgEnterName { get { return "MsgEnterName"; } }
		//public static string MsgEnterAnalysisName { get { return "MsgEnterAnalysisName"; } }
		//public static string MsgChooseMasterType { get { return "MsgChooseMasterType"; } }
		//public static string MsgChooseAccount { get { return "MsgChooseAccount"; } }
		//public static string MsgMerchantAccount { get { return "MsgMerchantAccount"; } }
		//public static string MsgStatusActive { get { return "MsgStatusActive"; } }
		//public static string MsgStatusInactive { get { return "MsgStatusInactive"; } }
		//public static string MsgIsLoginBranch { get { return "MsgIsLoginBranch"; } }
		//public static string MsgChooseStatus { get { return "MsgChooseStatus"; } }
		//public static string MsgBaseUnit { get { return "MsgBaseUnit"; } }
		//public static string MsgEnterCf { get { return "MsgEnterCf"; } }
		//public static string MsgEnterPackingValue { get { return "MsgEnterPackingValue"; } }
		//public static string MsgChooseManfDate { get { return "MsgChooseManfDate"; } }
		//public static string MsgChooseExpDate { get { return "MsgChooseExpDate"; } }
		//public static string MsgChooseTransactionType { get { return "MsgChooseTransactionType"; } }
		//public static string MsgChooseSlabType { get { return "MsgChooseSlabType"; } }
		//public static string MsgChooseSlab { get { return "MsgChooseSlab"; } }
		//public static string MsgChooseBatch { get { return "MsgChooseBatch"; } }
		//public static string MsgChooseUnit { get { return "MsgChooseUnit"; } }
		//public static string MsgChooseMultiRate { get { return "MsgChooseMultiRate"; } }
		//public static string MsgChooseUserField1 { get { return "MsgChooseUserField1"; } }
		//public static string MsgChooseUserField2 { get { return "MsgChooseUserField2"; } }
		//public static string MsgChooseUserField3 { get { return "MsgChooseUserField3"; } }
		//public static string MsgChooseUserField4 { get { return "MsgChooseUserField4"; } }
		//public static string MsgEnterPurchaseRate { get { return "MsgEnterPurchaseRate"; } }
		//public static string MsgEnterSalesRate { get { return "MsgEnterSalesRate"; } }
		//public static string MsgEnterMRP { get { return "MsgEnterMRP"; } }
		//public static string MsgEnterMinSaleRate { get { return "MsgEnterMinSaleRate"; } }
		//public static string MsgEnterBarcode { get { return "MsgEnterBarcode"; } }
		//public static string MsgEnterQRcode { get { return "MsgEnterQRcode"; } }
		//public static string MsgIsRangeApplicable { get { return "MsgIsRangeApplicable"; } }
		//public static string MsgStatusAdd { get { return "MsgStatusAdd"; } }
		//public static string MsgStatusLess { get { return "MsgStatusLess"; } }
		//public static string MsgChooseBranchType { get { return "MsgChooseBranchType"; } }
		//public static string MsgChooseBranchUnder { get { return "MsgChooseBranchUnder"; } }
		//public static string MsgChooseCountry { get { return "MsgChooseCountry"; } }
		//public static string MsgChooseCurrency { get { return "MsgChooseCurrency"; } }
		//public static string MsgChooseEmployee { get { return "MsgChooseEmployee"; } }
		//public static string MsgChooseEndingDate { get { return "MsgChooseEndingDate"; } }
		//public static string MsgChooseProductGroup { get { return "MsgChooseProductGroup"; } }
		//public static string MsgChooseStartingDate { get { return "MsgChooseStartingDate"; } }
		//public static string MsgChooseUserRole { get { return "MsgChooseUserRole"; } }
		//public static string MsgChooseWindowsLogin { get { return "MsgChooseWindowsLogin"; } }
		//public static string MsgCreateNewAccount { get { return "MsgCreateNewAccount"; } }
		//public static string MsgEnterAccountName { get { return "MsgEnterAccountName"; } }
		//public static string MsgEnterAddress1 { get { return "MsgEnterAddress1"; } }
		//public static string MsgEnterAddress2 { get { return "MsgEnterAddress2"; } }
		//public static string MsgEnterAddress3 { get { return "MsgEnterAddress3"; } }
		//public static string MsgEnterAnalysisCode { get { return "MsgEnterAnalysisCode"; } }
		//public static string MsgEnterAnalysisType { get { return "MsgEnterAnalysisType"; } }
		//public static string MsgEnterBankName { get { return "MsgEnterBankName"; } }
		//public static string MsgEnterBatch { get { return "MsgEnterBatch"; } }
		//public static string MsgEnterBranchCode { get { return "MsgEnterBranchCode"; } }
		//public static string MsgEnterBranchName { get { return "MsgEnterBranchName"; } }
		//public static string MsgEnterCity { get { return "MsgEnterCity"; } }
		//public static string MsgEnterCode { get { return "MsgEnterCode"; } }
		//public static string MsgEnterConfirmPassword { get { return "MsgEnterConfirmPassword"; } }
		//public static string MsgEnterContactPerson { get { return "MsgEnterContactPerson"; } }
		//public static string MsgEnterEmail { get { return "MsgEnterEmail"; } }
		//public static string MsgEnterEmployeeName { get { return "MsgEnterEmployeeName"; } }
		//public static string MsgEnterFinancialPeriod { get { return "MsgEnterFinancialPeriod"; } }
		//public static string MsgEnterIFSCCode { get { return "MsgEnterIFSCCode"; } }
		//public static string MsgEnterLicenseNumber { get { return "MsgEnterLicenseNumber"; } }
		//public static string MsgEnterLoginName { get { return "MsgEnterLoginName"; } }
		//public static string MsgEnterManufacturer { get { return "MsgEnterManufacturer"; } }
		//public static string MsgEnterMasterType { get { return "MsgEnterMasterType"; } }
		//public static string MsgEnterMaximumLimit { get { return "MsgEnterMaximumLimit"; } }
		//public static string MsgEnterMICRCode { get { return "MsgEnterMICRCode"; } }
		//public static string MsgEnterMobileNumber { get { return "MsgEnterMobileNumber"; } }
		//public static string MsgEnterMultiRateName { get { return "MsgEnterMultiRateName"; } }
		//public static string MsgEnterPartyName { get { return "MsgEnterPartyName"; } }
		//public static string MsgEnterPassword { get { return "MsgEnterPassword"; } }
		//public static string MsgEnterPostalCode { get { return "MsgEnterPostalCode"; } }
		//public static string MsgEnterProductDescription { get { return "MsgEnterProductDescription"; } }
		//public static string MsgEnterProductName { get { return "MsgEnterProductName"; } }
		//public static string MsgEnterReorderLimit { get { return "MsgEnterReorderLimit"; } }
		//public static string MsgEnterState { get { return "MsgEnterState"; } }
		//public static string MsgEnterStatus { get { return "MsgEnterStatus"; } }
		//public static string MsgEnterSupplierName { get { return "MsgEnterSupplierName"; } }
		//public static string MsgEnterTelephoneNumber { get { return "MsgEnterTelephoneNumber"; } }
		//public static string MsgEnterUnit { get { return "MsgEnterUnit"; } }
		//public static string MsgEnterUserRole { get { return "MsgEnterUserRole"; } }
		//public static string MsgMasterValue { get { return "MsgMasterValue"; } }
		//public static string MsgChooseGroupUnder { get { return "MsgChooseGroupUnder"; } }
		//public static string MsgEnterShortName { get { return "MsgEnterShortName"; } }
		//public static string MsgEnterDescription { get { return "MsgEnterDescription"; } }
		//public static string MsgChooseMonth { get { return "MsgChooseMonth"; } }
		//public static string MsgEnterAddress { get { return "MsgEnterAddress"; } }
		//public static string MsgEnterShippingAddress { get { return "MsgEnterShippingAddress"; } }
		//public static string MsgEnterRemarks { get { return "MsgEnterRemarks"; } }
		//public static string MsgEnableAll { get { return "MsgEnableAll"; } }
		//public static string MsgCompanyName { get { return "MsgCompanyName"; } }
		//public static string MsgNoofDecimals { get { return "MsgNoofDecimals"; } }
		//public static string MsgUserRoleMustbeEntered { get { return "MsgUserRoleMustbeEntered"; } }
		//public static string MsgParentRoleMustBeSelected { get { return "MsgParentRoleMustBeSelected"; } }
		//public static string MsgAdministratorCouldnotbeDeleted { get { return "MsgAdministratorCouldnotbeDeleted"; } }
		//public static string MsgAtleastDebitorCreditMustBeEntered { get { return "MsgAtleastDebitorCreditMustBeEntered"; } }
		//public static string MsgjournalEntryDifferenceIsNotZeroVoucherCannotBeSaved { get { return "MsgjournalEntryDifferenceIsNotZeroVoucherCannotBeSaved"; } }
		//public static string MsgAccountMustBeSelected { get { return "MsgAccountMustBeSelected"; } }
		//public static string MsgOpeningBalanceOf { get { return "MsgOpeningBalanceOf"; } }
		//public static string MsgExcessOf { get { return "MsgExcessOf"; } }
		//public static string MsgAlreadyExist { get { return "MsgAlreadyExist"; } }
		//public static string MsgDebitMustBeNumeric { get { return "MsgDebitMustBeNumeric"; } }
		//public static string MsgCreditMustBeNumeric { get { return "MsgCreditMustBeNumeric"; } }
		//public static string MsgSourceCurrencyMustBeSelected { get { return "MsgSourceCurrencyMustBeSelected"; } }
		//public static string MsgDestinationCurrencyMustBeSelected { get { return "MsgDestinationCurrencyMustBeSelected"; } }
		//public static string MsgEnterExchangeRate { get { return "MsgEnterExchangeRate"; } }
		//public static string MsgProductName { get { return "MsgProductName"; } }
		//public static string MsgRecordNotFound { get { return "MsgRecordNotFound"; } }
		//public static string MsgEnterVoucherNumber { get { return "MsgEnterVoucherNumber"; } }
		//public static string MsgChooseDepot { get { return "MsgChooseDepot"; } }
		//public static string MsgChooseFromDate { get { return "MsgChooseFromDate"; } }
		//public static string MsgChooseToDate { get { return "MsgChooseToDate"; } }
		//public static string MsgEnableToSearchUsingNameOrCode { get { return "MsgEnableToSearchUsingNameOrCode"; } }
		//public static string MsgErrAtInitialise { get { return "MsgErrAtInitialise"; } }
		//public static string MsgErrAtAftertInitialise { get { return "MsgErrAtAftertInitialise"; } }
		//public static string MsgErrAtNewClick { get { return "MsgErrAtNewClick"; } }
		//public static string MsgErrAtValidate { get { return "MsgErrAtValidate"; } }
		//public static string MsgErrAtSaveClick { get { return "MsgErrAtSaveClick"; } }
		//public static string MsgErrAtAfterSave { get { return "MsgErrAtAfterSave"; } }
		//public static string MsgErrAtBeforeSearch { get { return "MsgErrAtBeforeSearch"; } }
		//public static string MsgErrAtAfterSearch { get { return "MsgErrAtAfterSearch"; } }
		//public static string MsgErrAtDelete { get { return "MsgErrAtDelete"; } }
		//public static string MsgErrAtAfterDelete { get { return "MsgErrAtAfterDelete"; } }
		//public static string MsgErrAtOkClick { get { return "MsgErrAtOkClick"; } }
		//public static string MsgSavedSucessfully { get { return "MsgSavedSucessfully"; } }
		//public static string MsgCFShouldnotbeZero { get { return "MsgCFShouldnotbeZero"; } }
		//public static string MsgRevCFShouldnotbeZero { get { return "MsgRevCFShouldnotbeZero"; } }
		//public static string MsgInvalidEmailAddress { get { return "MsgInvalidEmailAddress"; } }
		//public static string MsgInvalidMobileNo { get { return "MsgInvalidMobileNo"; } }
		//public static string MsgInvalidPincode { get { return "MsgInvalidPincode"; } }
		//public static string MsgFormatGross { get { return "MsgFormatGross"; } }
		//public static string MsgFormatTaxabeAmount { get { return "MsgFormatTaxabeAmount"; } }
		//public static string MsgFormatTax1NetAmount { get { return "MsgFormatTax1NetAmount"; } }
		//public static string MsgFormatTax2NetAmount { get { return "MsgFormatTax2NetAmount"; } }
		//public static string MsgFormatTax3NetAmount { get { return "MsgFormatTax3NetAmount"; } }
		//public static string MsgFormatAddnlTaxNetAmount { get { return "MsgFormatAddnlTaxNetAmount"; } }
		//public static string MsgFormatVATandGSTNetAmount { get { return "MsgFormatVATandGSTNetAmount"; } }
		//public static string MsgFormatTax2AnotherSlabTax1 { get { return "MsgFormatTax2AnotherSlabTax1"; } }
		//public static string MsgFormatTax3AnotherSlabTax1 { get { return "MsgFormatTax3AnotherSlabTax1"; } }
		//public static string MsgFormatTax3AnotherSlabTax2 { get { return "MsgFormatTax3AnotherSlabTax2"; } }
		//public static string MsgFormatAddnlTaxAnotherSlabTax1 { get { return "MsgFormatAddnlTaxAnotherSlabTax1"; } }
		//public static string MsgFormatAddnlTaxAnotherSlabTax2 { get { return "MsgFormatAddnlTaxAnotherSlabTax2"; } }
		//public static string MsgFormatAddnlTaxAnotherSlabTax3 { get { return "MsgFormatAddnlTaxAnotherSlabTax3"; } }
		//public static string MsgFormatVATAnotherSlabTax1 { get { return "MsgFormatVATAnotherSlabTax1"; } }
		//public static string MsgFormatVATAnotherSlabTax2 { get { return "MsgFormatVATAnotherSlabTax2"; } }
		//public static string MsgFormatVATAnotherSlabTax3 { get { return "MsgFormatVATAnotherSlabTax3"; } }
		//public static string MsgFormatGSTAnotherSlabTax1 { get { return "MsgFormatGSTAnotherSlabTax1"; } }
		//public static string MsgFormatGSTAnotherSlabTax2 { get { return "MsgFormatGSTAnotherSlabTax2"; } }
		//public static string MsgFormatGSTAnotherSlabTax3 { get { return "MsgFormatGSTAnotherSlabTax3"; } }
		//public static string MsgFormatGSTAnotherSlabVAT { get { return "MsgFormatGSTAnotherSlabVAT"; } }
        public static string GetMessage(string MessageKey)
        {
			//System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageKeys));
			//return resources.GetString(MessageKey);
			return MessageKey;
			
        }
        
		public static string GetReportMessage(string MessageKey)
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageKeys));
			return resources.GetString(MessageKey);

		}
        public static string GetTest()
        {
            return "LocTest";
        }
        public static string GetMessage(string MessageKey,string CultureInfoName)
        {
            try
            {
				//CultureInfo ci = new CultureInfo(CultureInfoName);
				//System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageKeys));
				//foreach(object enm in resources.GetResourceSet(CultureInfo.CurrentCulture, false, false))
				//{
					
				//}


				//return resources.GetString(MessageKey, ci);
				return MessageKey;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        

    }
    
    public static class MessageStringExtension
    {
        public static string GetMsg(this String obj)
        {
            try
            {
				//System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MessageKeys));
				//return resources.GetString(obj);
				return obj;

            }
            catch (Exception)
            {
                return obj;
            }
        }
    }



}
