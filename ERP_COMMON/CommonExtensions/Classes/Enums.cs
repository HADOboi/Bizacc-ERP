using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CommonExtensions
{
    public enum ENMasterValues
    {
		Purchase=19,
		Sales=20,
        DefaultCash = 301,
        DefaultBank=302,
        DefaultSalesAccount = 303,
        DefaultSalesMan = 304,
        DefaultDepo = 305,
     
    }
    public enum ENMasterType
    {
        CountryList=2,
        FinancialYearStatus=3,
        MTValueType=6,
        UserType1=9,
        UserType2 = 10,
        UserType3 = 11,
        UserType4 = 12,
		TransactionType=13
    }
	public enum ENOperation
	{
		None = 0,
		Save = 1 ,
		Update = 2 ,
		Delete = 3 ,
		Validate = 4 ,
		AfterSave = 5 ,
		AfterDelete = 6, 
		New = 7,
		BeforeSearch = 8,
		AfterSearch = 9,
		Initialise = 10,
		AfterInitialise = 11,
		AfterEdit = 12,
		OK =13,
		Edit =14,
		Preview=15,
		HyperLinkClick = 16,
		DesignClick = 17,
		SubReportProcess =18
	}
    /// <summary>
    /// Additional Slab Type Not In Database 
    /// Used for Account Setting and its Selection
    /// </summary>
    public enum ENAdditionalSlabType
    {
        CGST = 999999990,
        SGST = 999999991,
        IGST = 999999992,
        RoundoffPurchase = 999999993,
        RoundoffSales = 999999994
    }
    public class Enums
    {
        public static string Company { get { return "Company"; } }
        public static string CompanyAddress { get { return "CompanyAddress"; } }
        public static string LoginLocation { get { return "LoginLocation"; } }
        public static string LoginUserName { get { return "LoginUserName"; } }
        public static string AmountFormat { get { return "AmountFormat"; } }
        public static string QtyFormat { get { return "QtyFormat"; } }
        public static string DateTimeFormat { get { return "DateTimeFormat"; } }
        public static string VoucherDate { get { return "VoucherDate"; } }
        public static string DeliveryDate { get { return "DeliveryDate"; } }
        public static string DueDate { get { return "DueDate"; } }
        public static string IssueDate { get { return "IssueDate"; } }
        public static string ReceiptDate { get { return "ReceiptDate"; } }
        public static string ManufDate { get { return "ManufDate"; } }
        public static string ExpiryDate { get { return "ExpiryDate"; } }
        public static string StartDate { get { return "StartDate"; } }
        public static string EndDate { get { return "EndDate"; } }
        public static string ChequeDate { get { return "ChequeDate"; } }
        public static string BouncedDate { get { return "BouncedDate"; } }
    }
    public enum ENLoginUser
    {
        PowerUser=2,
        Admin=3
    }
    public enum ENUserRole
    {
        BuiltinAdmin=1,
        PowerUsers=9,
        Administrators=10
    }
    public enum ENEditLockLockType
    {
        UnLock=0,
        UptoDate=1,
        EntriesBeforeDays=2,
        Lock=3
    }
    public enum ENReportType
    {
        RDLC=0,
        Dotmatrix=1,
        CrystalReport=2
    }
    public enum ENSettingsTab
    {
        Default = 1
    }
    public enum ENSanctioningStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = -1,
        None  = -2
    }
}
