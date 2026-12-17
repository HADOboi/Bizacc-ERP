using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPWebAPI
{
    public enum EnContextID
    {
        ANI_SalesInvoice = 1109,
        ANI_Sales = 1100,
    }
    public enum ENTransactionType
    {
        Sales = 20,
        
    }
    public enum ENSessionStatus
    {
        Open = 506
    }
    public enum ENBranchType
    {
        Depot = 295
    }
    public enum ENSlabType
    {
        TAX1 = 10,
        TAX2 = 11,
        TAX3 = 12,
        VAT = 13,
        GST = 14,
        Discount = 310,
        AdditionalTax = 312,
        ExciseDuty = 313
    }
    public enum ENSalesType
    {
        GSTIntraStateB2B = 377,
        GSTIntraStateB2C = 378,
        GSTInterStateB2B = 379,
        GSTInterStateB2C = 380,
        None = 487,
        Export = 612,
        NonTax = 622
    }
    public enum ENAccountGroups
    {
        ProfitandLossAccount = 9,
        Assets = 10,
        Liabilities = 11,
        FixedAssets = 12,
        Investments = 13,
        CurrentAssets = 14,
        MiscellaneousAssets = 15,
        OwnersFunds = 16,
        LoanFunds = 17,
        CurrentLiabilitiesProvisions = 18,
        SuspenseAccounts = 19,
        Income = 20,
        Expenses = 21,
        ImmovableAssets = 22,
        MovableAssets = 23,
        Inventories = 24,
        Debtors = 25,
        Banks = 26,
        CashinHand = 27,
        LoansandAdvances = 28,
        UnclearedReceipts = 29,
        Insurance = 30,
        Capital = 31,
        ReservesandSurplus = 32,
        SecuredLoans = 33,
        UnsecuredLoans = 34,
        LoanfromPartners = 35,
        Creditors = 36,
        ProvisionsforExpense = 37,
        DutiesandTaxesPayable = 38,
        BankOverdraft = 39,
        AgentCommision = 40,
        SalaryPayable = 41,
        GST = 42,
        DirectIncome = 43,
        IndirectIncome = 44,
        Sales = 45,
        CarriageOutward = 46,
        DiscountReceived = 47,
        InterestReceived = 48,
        OtherIncome = 49,
        ServiceSales = 50,
        DirectExpenses = 51,
        IndirectExpenses = 52,
        Purchases = 53,
        CarriageInward = 54,
        OpeningStock = 55,
        ProductionExpenses = 56,
        ProductResources = 57,
        Freight = 58,
        SalariesandIncentives = 59,
        StaffWelfare = 60,
        AdministrativeExpenses = 61,
        DiscountGiven = 62,
        BankCommissionandCharges = 63,
        Rent = 64,
        Advertisement = 65,
        Depreciation = 66,
        InterestGiven = 67,
        BadDebts = 68,
        MiscellaneousExpense = 69,
        OtherExpense = 70,
        Interest = 71,
        Salaries = 72,
        Incentives = 73,
        OfficeExpenses = 74,
        PostageandTelegrams = 75,
        PrintingandStationeries = 76,
        MarketingExpenses = 77,
        ProfitLossforPreviousyear = 78,
        ClosingStock = 88,
        LoansGiven = 89,
        Advances = 90,
        Deposits = 91,
        DutiesAndTaxesReceivable = 95,
        ServicePurchase = 97,
        BalanceSheet = 102,
        SalesmanCommission = 103
    }
    public enum ENAccountLedgers
    {
        CashAccount_10 = 10,
        EquityShares_11 = 11,
        MutualFunds_12 = 12,
        Others_13 = 13,
        RealEstate_14 = 14,
        ChequesReceived_15 = 15,
        CreditCardReceived_16 = 16,
        PLBalance_17 = 17,
        PreliminaryExpenses_18 = 18,
        Capital_19 = 19,
        ProfitorLossforPreviousYear_20 = 20,
        OutstandingSalary_21 = 21,
        AdditionalTaxonPurchase_22 = 22,
        AdditionalTaxonSales_23 = 23,
        VATonPurchase_24 = 24,
        VATonPurchaseOutsideState_25 = 25,
        VATonSales_26 = 26,
        Zakkath_27 = 27,
        SalesAccount_30 = 30,
        SalesReturnAccount_31 = 31,
        ExciseDutyonPurchase_32 = 32,
        PurchaseAccount_33 = 33,
        PurchaseReturnAccount_34 = 34,
        SurchargeonPurchase_35 = 35,
        OpeningStock_36 = 36,
        DiscountOnAnniversary_37 = 37,
        DiscountOnBirthday_38 = 38,
        DiscountOnLoyalty_39 = 39,
        DiscountOnSales_40 = 40,
        DiscountOnServiceSales_41 = 41,
        RoundOffPurchase_42 = 42,
        CentralGSTonPurchase_43 = 43,
        IntegratedGSTonPurchase_44 = 44,
        ProvisionforAgentCommission_45 = 45,
        StateGSTonPurchase_46 = 46,
        Tax1onPurchase_47 = 47,
        Tax2onPurchases_48 = 48,
        Tax3onPurchases_49 = 49,
        UnrealisedProfitLoss_50 = 50,
        ProvisionforSalesmanCommission_51 = 51,
        Tax1onSales_171 = 171,
        Tax2onSales_172 = 172,
        Tax3onSales_173 = 173,
        CentralGSTonSales_175 = 175,
        CentralGSTonService_176 = 176,
        ExciseDutyonSales_177 = 177,
        IntegratedGSTonSales_178 = 178,
        ReverseCentralGSTonPurchase_180 = 180,
        ReverseIntegratedGSTonPurchase_181 = 181,
        ReverseStateGSTonPurchase_182 = 182,
        StateGSTonSales_183 = 183,
        StateGSTonService_184 = 184,
        DiscountonPurchase_187 = 187,
        RoundoffSales_188 = 188,
        EWalletReceived_191 = 191,
        OnlinePaymentReceived_192 = 192,
        ServicePurchaseAccount_302385 = 302385,
        ServiceSalesAccount_302386 = 302386,
        CentralGSTonReceipt_302389 = 302389,
        IntegratedGSTonReceipt_302390 = 302390,
        StateGSTonReceipt_302391 = 302391,
        TAX1onReceipt_302392 = 302392,
        TAX2onReceipt_302393 = 302393,
        TAX3onReceipt_302394 = 302394,
        VATonReceipt_302395 = 302395,
        CentralGSTonPayment_302397 = 302397,
        IntegratedGSTonPayment_302398 = 302398,
        StateGSTonPayment_302399 = 302399,
        TAX1onPayment_302400 = 302400,
        TAX2onPayment_302401 = 302401,
        TAX3onPayment_302402 = 302402,
        VATonPayment_302403 = 302403,
        TAX1onServiceSale_302404 = 302404,
        TAX2onServiceSale_302405 = 302405,
        TAX3onServiceSale_302406 = 302406,
        CentralGSTonServiceSales_302407 = 302407,
        IntegratedGSTonServiceSales_302408 = 302408,
        StateGSTonServiceSales_302409 = 302409,
        VATonServiceSales_302410 = 302410,
        Tax1onServicePurchase_302411 = 302411,
        Tax2onServicePurchase_302412 = 302412,
        Tax3onServicePurchase_302413 = 302413,
        CentralGSTonServicePurchase_302414 = 302414,
        IntegratedGSTonServicePurchase_302415 = 302415,
        StateGSTonServicePurchase_302416 = 302416,
        VATonServicePurchase_302417 = 302417,
        DiscountonPayment_302418 = 302418,
        DiscountonServicePurchase_302420 = 302420,
        DiscountonReceipt_302422 = 302422,
        RoundoffServicePurchase_302423 = 302423,
        RoundoffServiceSales_302424 = 302424,
        AdditionalTaxonServicePurchase_302425 = 302425,
        AdditionalTaxonServiceSales_302426 = 302426,
        ExciseDutyonServiceSales_302427 = 302427,
        ExciseDutyonServicePurchase_302428 = 302428,
        VATonExpenses_302430 = 302430,
        ProfessionalFees_302431 = 302431
    }
    public enum ENInstrumentStatus
    {
        None = 476,
        Submitted = 477,
        Cleared = 478,
        Bounced = 479
    }
    public enum ENCardTypes
    {
        AmericanExpress = 414,
        Discover = 415,
        MasterCard = 416,
        VisaCard = 417
    }
    public enum ENInstrumentType
    {
        Cheque = 409,
        CreditCard = 410,
        DD = 411,
        OnlineBanking = 412,
        EWallet = 413,
        PaymentMethod1 = 796,
        PaymentMethod2 = 797
    }
}
