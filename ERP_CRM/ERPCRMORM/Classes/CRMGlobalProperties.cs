using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CRM.ORM
{
    public static class CRMGlobalProperties
    {
        public static bool RefreshDashboard { get; set; }
        public static int iAnalysisPostCounter = -1;
        public static bool PrintPreview { get; set; }
        public static bool ShowPrintDialogue { get; set; }

        public static bool PrintwhilesavinginLead { get; set; }
        public static bool PrintwhilesavinginDeal { get; set; }
        public static bool PrintwhilesavinginSales { get; set; }
        public static bool PrintwhilesavinginSupport { get; set; }
        public static bool PrintwhilesavinginWarranty { get; set; }
        public static bool PrintwhilesavinginLeadActivity { get; set; }
        public static bool PrintwhilesavinginDealActivity { get; set; }
        public static bool PrintwhilesavinginSupportActivity { get; set; }

        public static bool SendEmailwhilesavinginLead { get; set; }
        public static bool SendEmailwhilesavinginDeal { get; set; }
        public static bool SendEmailwhilesavinginSales { get; set; }
        public static bool SendEmailwhilesavinginSupport { get; set; }
        public static bool SendEmailwhilesavinginWarranty { get; set; }
        public static bool SendEmailwhilesavinginLeadActivity { get; set; }
        public static bool SendEmailwhilesavinginDealActivity { get; set; }
        public static bool SendEmailwhilesavinginSupportActivity { get; set; }

        public static bool SendSMSwhilesavinginLead { get; set; }
        public static bool SendSMSwhilesavinginDeal { get; set; }
        public static bool SendSMSwhilesavinginSales { get; set; }
        public static bool SendSMSwhilesavinginSupport { get; set; }
        public static bool SendSMSwhilesavinginWarranty { get; set; }
        public static bool SendSMSwhilesavinginLeadActivity { get; set; }
        public static bool SendSMSwhilesavinginDealActivity { get; set; }
        public static bool SendSMSwhilesavinginSupportActivity { get; set; }

        public static int DefaultCashAccount { get; set; }
        public static int DefaultCardAccount { get; set; }
        public static int DefaultChequeAccount { get; set; }
        public static int DefaultDDAccount { get; set; }
        public static int DefaultOnlineBankingAccount { get; set; }
        public static int DefaultEWalletAccount { get; set; }
        public static int DefaultCardType { get; set; }
        public static int DefaultWarrantyPeriod { get; set; }
        public static int DefaultPeriodType { get; set; }
        public static int DefaultStartTokeNumber { get; set; }
        public static int DefaultResetOnAfterDays { get; set; }
    }
    public enum ENCRMDefaultUserSettings
    {
        PrintPreview = 1,
        ShowPrintDialogue = 2,

        PrintwhilesavinginLead = 3,
        PrintwhilesavinginDeal = 4,
        PrintwhilesavinginSales = 5,
        PrintwhilesavinginSupport = 6,
        PrintwhilesavinginWarranty = 7,
        PrintwhilesavinginLeadActivity = 8,
        PrintwhilesavinginDealActivity = 9,
        PrintwhilesavinginSupportActivity = 10,

        SendEmailwhilesavinginLead = 11,
        SendEmailwhilesavinginDeal = 12,
        SendEmailwhilesavinginSales = 13,
        SendEmailwhilesavinginSupport = 14,
        SendEmailwhilesavinginWarranty = 15,
        SendEmailwhilesavinginLeadActivity = 16,
        SendEmailwhilesavinginDealActivity = 17,
        SendEmailwhilesavinginSupportActivity = 18,

        SendSMSwhilesavinginLead = 19,
        SendSMSwhilesavinginDeal = 20,
        SendSMSwhilesavinginSales = 21,
        SendSMSwhilesavinginSupport = 22,
        SendSMSwhilesavinginWarranty = 23,
        SendSMSwhilesavinginLeadActivity = 24,
        SendSMSwhilesavinginDealActivity = 25,
        SendSMSwhilesavinginSupportActivity = 26,
    }
}
