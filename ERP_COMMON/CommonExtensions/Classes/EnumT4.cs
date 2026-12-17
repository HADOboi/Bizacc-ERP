
			

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace atACC.CommonExtensions
{
	public class EnumsT4
    {
        public static string Company { get { return "Company"; } }
        public static string CompanyAddress { get { return "CompanyAddress"; } }
        public static string LoginLocation { get { return "LoginLocation"; } }
        public static string LoginUserName { get { return "LoginUserName"; } }
        

    }
  // Ani Variables
  public enum ENAniVariables
    {
		BarcodeFormat = 3,
		AddnlDiscountCalculation = 5,
		RoundoffInPurchases = 1005,
		RoundoffInSaleses = 1006,
		BudgetExceeded = 1007,
		DefaultCaption = 1008,
		CreditLimit = 1009,
		SalesRateLessThanMinimumSalesRate = 1010,
		SalesRateLessThanPurchaseRate = 1011,
		NegetiveStock = 1012,
		DaylimitExceeded = 1013,
		BatchExpiryReminder = 1014,
		PaytmPaymentRequestUrl = 1015,
		PaytmPaymentVerifyUrl = 1016,
		MinimumSalesrateWarningCalculationOn = 1017,
		NumberofClients = 1018,
		ClientID = 1019,
		SearchLimit = 1020,
		NegetiveStockRowWise = 1021,
		DuplicateProduct = 1022,
		MultiUnitName = 1023,
		MultiUnitRevCF = 1024,
		ProductCodeForReadRateFromBarcodeInPOS = 1025,
		RefreshDatabaseConnectionInterval = 1026,
		MultiSanctioningLevelLimit = 1027,
		ProductUserFieldCount = 1028,
		SalesmanWiseCreditLimit = 1029,
		QtyAndRateLimit = 1030
	}
  //Master Types
    public enum ENMasterTypeT4
    {
		ActivityStatus = 47,
		AddorLess = 30,
		AgeingPeriodTypes = 1049,
		Appointedas = 1057,
		AttendanceType = 1065,
		BarcodeFields = 1045,
		BarcodeTransactions = 1044,
		BloodGroup = 1055,
		BOMComponentType = 1088,
		BOMProductType = 1087,
		Branch1 = 14,
		BranchType = 18,
		CardTypes = 1040,
		ChangeStatus = 56,
		ChangeType = 55,
		ComplaintRegisterStatus = 32,
		CostCenter = 1030,
		CountryList = 2,
		CustomerType = 44,
		DamageType = 1082,
		DealStage = 42,
		DealStatus = 43,
		DemoMode = 40,
		EducationLevel = 1059,
		EmployeeType = 20,
		ExpenseType = 1031,
		FinancialYearStatus = 3,
		Gender = 1054,
		HallUserFields = 34,
		HolidayAssignedTo = 1076,
		HolidayType = 1066,
		HotelRateTyeGroups = 1091,
		IDType = 45,
		IndustryType = 37,
		InstrumentStatus = 1048,
		InstrumentType = 1039,
		InvoiceSpecialFields = 1071,
		KOTType = 1085,
		LeadMode = 36,
		LeadSource = 35,
		LeadStatus = 39,
		LeaveMode = 1063,
		LeaveType = 1062,
		LoyaltyCardStatus = 1051,
		LoyaltyCardTypes = 1050,
		LoyaltyType = 1052,
		MailStatus = 49,
		MaritalStatus = 1056,
		MeetingMode = 41,
		Mobileprivilege = 1075,
		MTBase = 7,
		MTCustomerType = 23,
		MTDebitOrCredit = 22,
		MTDefault = 24,
		MTPaymentType = 1038,
		MTPurchaseType = 29,
		MTReceiptType = 1037,
		MTSalesType = 1035,
		MTSettingsType = 1032,
		MTSlabType = 8,
		MTTransactionType = 13,
		MTValueType = 6,
		MTVoucherMode = 1036,
		PaymentMode = 1067,
		POSTables = 1092,
		PreRepairCondition = 1083,
		Priority = 58,
		ProductBrand = 1093,
		ProfileSkills = 1095,
		ProjectFields = 1089,
		Projects = 1029,
		ProjectStatus = 1074,
		ProofTypes = 31,
		PurposeOfLead = 38,
		RateSelection = 1046,
		ReasonForReleave = 1080,
		RelieveType = 1068,
		RePaymentType = 1077,
		ReportFormat = 1086,
		RoomUserFields = 33,
		SalaryComponentExpressionType = 1081,
		SalaryComponentSystemType = 1061,
		SalaryComponentType = 1060,
		SalaryFrequency = 1058,
		Salutation = 48,
		SanctioningStatus = 1069,
		SequenceEntryType = 1042,
		SequenceResetTypes = 1041,
		ServiceEntryFields = 1090,
		ServiceStatus = 1084,
		SessionStatus = 1053,
		StateCodesIndia = 1033,
		StateCodesUAE = 1034,
		SupportMode = 52,
		SupportPotential = 54,
		SupportResponse = 53,
		SupportStage = 51,
		SupportStatus = 46,
		TaskStatus = 57,
		TransactionTypeGroup = 1043,
		TrialBalanceLevel = 1047,
		TypeOfSupport = 50,
		UserFields = 1073,
		UserType1 = 9,
		UserType2 = 10,
		UserType3 = 11,
		UserType4 = 12,
		UserTypes = 1094,
		WACOn = 1072,
		WeighScaleReadMethod = 1070,
		WorkShiftType = 1064
	}

	//Master Values
	public enum ENMVActivityStatus
	{
	}
	public enum ENMVAddorLess
	{
		Add = 319,
		Less = 320
	}
	public enum ENMVAgeingPeriodTypes
	{
		Days = 480,
		Week = 481,
		Month = 482
	}
	public enum ENMVAppointedas
	{
		PartTime = 547,
		Permanent = 548,
		Probation = 549,
		Contract = 550,
		Training = 551
	}
	public enum ENMVAttendanceType
	{
		CheckIn = 575,
		CheckOut = 576,
		BreakIn = 577,
		BreakOut = 578
	}
	public enum ENMVBarcodeFields
	{
		ProductCode = 437,
		ProductName = 438,
		PRate = 439,
		SRate = 440,
		MRP = 441,
		Barcode = 442,
		Batch = 443,
		Unit = 444,
		SlNo = 445,
		GroupName = 446,
		PriceCode = 447,
		BatchBarcode = 493,
		UnitBarcode = 494,
		ManufDate = 509,
		ExpiryDate = 510,
		UserField1 = 511,
		UserField2 = 512,
		UserField3 = 513,
		UserField4 = 514,
		PDesc = 515,
		ItemNote = 516,
		InclusiveRate = 517,
		MultiRateName = 518,
		ProductID = 632,
		SerialNumber1 = 633,
		SerialNumber2 = 634,
		Unit1Name = 701,
		Unit1RevCF = 702,
		Unit1CF = 703,
		Unit1PRate = 704,
		Unit1SRate = 705,
		Unit1Barcode = 706,
		Unit2Name = 707,
		Unit2RevCF = 708,
		Unit2CF = 709,
		Unit2PRate = 710,
		Unit2SRate = 711,
		Unit2Barcode = 712,
		Unit3Name = 713,
		Unit3RevCF = 714,
		Unit3CF = 715,
		Unit3PRate = 716,
		Unit3SRate = 717,
		Unit3Barcode = 718,
		Unit4Name = 719,
		Unit4RevCF = 720,
		Unit4CF = 721,
		Unit4PRate = 722,
		Unit4SRate = 723,
		Unit4Barcode = 724,
		BaseUnit = 792,
		BaseUnitPRate = 793,
		BaseUnitSRate = 794,
		InternationalBarcode = 795,
		PLUNo = 875
	}
	public enum ENMVBarcodeTransactions
	{
		OpeningStock = 434,
		MaterialReceipt = 435,
		PurchaseInvoice = 436,
		ShelfBarcode = 725,
		TextilesBarcode = 876
	}
	public enum ENMVBloodGroup
	{
		APositive = 535,
		ANegative = 536,
		BPositive = 537,
		BNegative = 538,
		OPositive = 539,
		ONegative = 540,
		ABPositive = 541,
		ABNegative = 542
	}
	public enum ENMVBOMComponentType
	{
		Product = 801,
		Resource = 802
	}
	public enum ENMVBOMProductType
	{
		Main = 799,
		ByProduct = 800
	}
	public enum ENMVBranch1
	{
	}
	public enum ENMVBranchType
	{
		HeadOffice = 21,
		LocalBranch = 22,
		Depot = 295
	}
	public enum ENMVCardTypes
	{
		AmericanExpress = 414,
		Discover = 415,
		MasterCard = 416,
		VisaCard = 417
	}
	public enum ENMVChangeStatus
	{
	}
	public enum ENMVChangeType
	{
	}
	public enum ENMVComplaintRegisterStatus
	{
		Open = 780,
		OnProcess = 781,
		Pending = 782,
		Close = 783
	}
	public enum ENMVCostCenter
	{
		Costcenter1 = 323
	}
	public enum ENMVCountryList
	{
		Colombia = 23,
		Comoros = 24,
		Congo = 25,
		CongoDemRep = 26,
		CookIslands = 27,
		CostaRica = 28,
		CÃtedIvoire = 29,
		Croatia = 30,
		Cuba = 31,
		Cyprus = 32,
		CyprusNorthern = 33,
		CzechRepublic = 34,
		Denmark = 35,
		Djibouti = 36,
		Dominica = 37,
		DominicanRep = 38,
		DronningMaudLand = 39,
		EastTimor = 40,
		Ecuador = 41,
		Egypt = 42,
		ElSalvador = 43,
		EquatorialGuinea = 44,
		Eritrea = 45,
		Estonia = 46,
		Ethiopia = 47,
		EuropeanUnion = 48,
		FaeroeIslands = 49,
		FalklandIslands = 50,
		Fiji = 51,
		Finland = 52,
		France = 53,
		FrenchGuiana = 54,
		FrenchPolynesia = 55,
		Gabon = 56,
		Gambia = 57,
		Gaza = 58,
		Georgia = 59,
		Germany = 60,
		Ghana = 61,
		Gibraltar = 62,
		GreatBritain = 63,
		Greece = 64,
		Greenland = 65,
		Grenada = 66,
		Guadeloupe = 67,
		Guam = 68,
		Guatemala = 69,
		Guernsey = 70,
		Guinea = 71,
		GuineaBissau = 72,
		Guyana = 73,
		Haiti = 74,
		HeardandMcDonaldIslands = 75,
		Honduras = 76,
		HongKong = 77,
		Hungary = 78,
		Iceland = 79,
		India = 80,
		Indonesia = 81,
		Iran = 82,
		Iraq = 83,
		Ireland = 84,
		IsleofMan = 85,
		Israel = 86,
		Italy = 87,
		IvoryCoast = 88,
		Jamaica = 89,
		Japan = 90,
		Jersey = 91,
		JohnstonIsland = 92,
		Jordan = 93,
		Kampuchea = 94,
		Kazakhstan = 95,
		Kenya = 96,
		Kiribati = 97,
		KoreaNorth = 98,
		KoreaSouth = 99,
		Kuwait = 100,
		Kyrgyzstan = 101,
		Laos = 102,
		Latvia = 103,
		Lebanon = 104,
		Lesotho = 105,
		Liberia = 106,
		Libya = 107,
		Liechtenstein = 108,
		Lithuania = 109,
		Luxembourg = 110,
		Macao = 111,
		Macedonia = 112,
		Madagascar = 113,
		Malawi = 114,
		Malaysia = 115,
		Maldives = 116,
		Mali = 117,
		Malta = 118,
		Martinique = 119,
		Mauritania = 120,
		Mauritius = 121,
		Mexico = 122,
		Micronesia = 123,
		MidwayIslands = 124,
		Moldova = 125,
		Monaco = 126,
		Mongolia = 127,
		Montserrat = 128,
		Morocco = 129,
		Mozambique = 130,
		Myanmar = 131,
		Namibia = 132,
		Nauru = 133,
		Nepal = 134,
		Netherlands = 135,
		NetherlandsAntilles = 136,
		NewCaledonia = 137,
		NewZealand = 138,
		Nicaragua = 139,
		Niger = 140,
		Nigeria = 141,
		Niue = 142,
		NorfolkIsland = 143,
		Norway = 144,
		Oman = 145,
		Pakistan = 146,
		Palau = 147,
		Panama = 148,
		PanamaCanalZone = 149,
		PapuaNewGuinea = 150,
		Paraguay = 151,
		Peru = 153,
		Philippines = 154,
		PitcairnIsland = 155,
		Poland = 156,
		Portugal1998 = 157,
		Portugal1999 = 158,
		PuertoRico = 159,
		Qatar = 160,
		Reunion = 161,
		Romania = 162,
		Russia1998 = 163,
		Rwanda = 164,
		SamoaAmerica = 165,
		SanMarino = 166,
		SaoTomePrincipe = 167,
		SaudiArabia = 168,
		Senegal = 169,
		Serbia = 170,
		Seychelles = 171,
		SierraLeone = 172,
		Singapore = 173,
		Slovakia = 174,
		Slovenia = 175,
		SolomonIsland = 176,
		Somalia = 177,
		SouthAfrica = 178,
		Spain = 179,
		SriLanka = 180,
		StHelena = 181,
		StKittsandNevis = 182,
		StLucia = 183,
		StVincentandtheGrenadines = 184,
		Sudan = 185,
		Suriname = 186,
		SvalbardandJanMayenIslands = 187,
		Swaziland = 188,
		Sweden = 189,
		Switzerland = 190,
		Syria = 191,
		Tahiti = 192,
		Taiwan = 193,
		Tajikistan = 194,
		Tanzania = 195,
		Thailand = 196,
		TimorLeste = 197,
		Togo = 198,
		Tokelau = 199,
		Tonga = 200,
		TrinidadandTobago = 201,
		Tunisia = 202,
		Turkey = 203,
		Turkmenistan = 204,
		TurksandCaicosIslands = 205,
		Tuvalu = 206,
		Uganda = 207,
		Ukraine = 208,
		UnitedArabEmirates = 209,
		UnitedKingdom = 210,
		UnitedStatesofAmerica = 211,
		Uruguay = 212,
		Uzbekistan = 213,
		Vanuatu = 214,
		Vatican = 215,
		Venezuela = 216,
		Vietnam = 217,
		VirginIslands = 218,
		WakeIsland = 219,
		WallisandFutunaIslands = 220,
		WesternSahara = 221,
		WesternSamoa = 222,
		Yemen = 223,
		Yugoslavia = 224,
		Zambia = 225,
		Zimbabwe = 226,
		Afghanistan = 227,
		Albania = 228,
		Algeria = 229,
		AmericanSamoa = 230,
		Andorra = 231,
		Angola = 232,
		Anguilla = 233,
		AntiguaandBarbuda = 234,
		Argentina = 235,
		Armenia = 236,
		Aruba = 237,
		Australia = 238,
		Austria = 239,
		Azerbaijan = 240,
		Bahamas = 241,
		Bahrain = 242,
		Bangladesh = 243,
		Barbados = 244,
		Belarus = 245,
		Belgium = 246,
		Belize = 247,
		Benin = 248,
		Bermuda = 249,
		Bhutan = 250,
		Bolivia = 251,
		BosniaHerzegovina = 252,
		Botswana = 253,
		Brazil = 254,
		BritishIndianOceanTerritory = 255,
		BritishVirginIslands = 256,
		Brunei = 257,
		Bulgaria = 258,
		BurkinaFaso = 259,
		Burundi = 260,
		Cambodia = 261,
		Cameroon = 262,
		Canada = 263,
		CantonandEnderburyIslands = 264,
		CapeVerdeIsland = 265,
		CaymanIslands = 266,
		CentralAfricanRepublic = 267,
		Chad = 268,
		Chile = 269,
		China = 270,
		ChristmasIsland = 271,
		CocosIslands = 272
	}
	public enum ENMVCustomerType
	{
	}
	public enum ENMVDamageType
	{
		Physical = 651,
		NonPhysical = 652
	}
	public enum ENMVDealStage
	{
	}
	public enum ENMVDealStatus
	{
	}
	public enum ENMVDemoMode
	{
	}
	public enum ENMVEducationLevel
	{
		None = 555,
		BasicEducation = 556,
		NonMatric = 557,
		Matric = 558,
		SeniorSecondary = 559,
		Graduate = 560,
		PostGraduate = 561,
		Doctorate = 562
	}
	public enum ENMVEmployeeType
	{
		SalesMan = 292,
		ServiceMan = 293,
		TemporaryDoctor = 376,
		Cashier = 403,
		ProjectManager = 628,
		Accountant = 666,
		Receptionist = 667,
		Manager = 668,
		PayrollManager = 669,
		PayrollAdmin = 670,
		HR = 671,
		Waiter = 686,
		DeliveryMan = 693
	}
	public enum ENMVExpenseType
	{
	}
	public enum ENMVFinancialYearStatus
	{
		Open = 2,
		Close = 3
	}
	public enum ENMVGender
	{
		Male = 533,
		Female = 534,
		Transgender = 658
	}
	public enum ENMVHallUserFields
	{
		UserField1 = 788,
		UserField2 = 789,
		UserField3 = 790,
		UserField4 = 791
	}
	public enum ENMVHolidayAssignedTo
	{
		All = 635,
		Department = 636,
		Branch = 637
	}
	public enum ENMVHolidayType
	{
		Holiday = 579,
		Vacation = 580
	}
	public enum ENMVHotelRateTyeGroups
	{
		Group1 = 827,
		Group2 = 828
	}
	public enum ENMVIDType
	{
	}
	public enum ENMVIndustryType
	{
	}
	public enum ENMVInstrumentStatus
	{
		None = 476,
		Submitted = 477,
		Cleared = 478,
		Bounced = 479
	}
	public enum ENMVInstrumentType
	{
		Cheque = 409,
		CreditCard = 410,
		DD = 411,
		OnlineBanking = 412,
		EWallet = 413,
		PaymentMethod1 = 796,
		PaymentMethod2 = 797
	}
	public enum ENMVInvoiceSpecialFields
	{
		Mode = 594,
		Transport = 595,
		RRMRNo = 596,
		Cases = 597,
		DocThru = 598,
		Note1 = 599,
		Note2 = 600,
		Note3 = 601,
		Note4 = 602,
		Note5 = 603,
		Notes = 604
	}
	public enum ENMVKOTType
	{
		Dinein = 688,
		TakeAway = 689,
		Delivery = 690,
		DriveThru = 691,
		QuickServe = 692
	}
	public enum ENMVLeadMode
	{
	}
	public enum ENMVLeadSource
	{
	}
	public enum ENMVLeadStatus
	{
	}
	public enum ENMVLeaveMode
	{
		FullDay = 570,
		ForeNoon = 571,
		AfterNoon = 572
	}
	public enum ENMVLeaveType
	{
		CasualLeave = 567,
		EarnLeave = 568,
		LossofPay = 569
	}
	public enum ENMVLoyaltyCardStatus
	{
		Open = 499,
		Close = 500,
		Stolen = 501,
		Lost = 502,
		Expired = 503
	}
	public enum ENMVLoyaltyCardTypes
	{
		None = 495,
		Platinum = 496,
		Gold = 497,
		Silver = 498
	}
	public enum ENMVLoyaltyType
	{
		PointBased = 504
	}
	public enum ENMVMailStatus
	{
	}
	public enum ENMVMaritalStatus
	{
		Married = 543,
		Single = 544,
		Divorced = 545,
		Widowed = 546
	}
	public enum ENMVMeetingMode
	{
	}
	public enum ENMVMobileprivilege
	{
		Transaction = 629,
		MISReport = 630,
		All = 631
	}
	public enum ENMVMTBase
	{
		TaxableAmount = 7,
		AnotherSlabValue = 8,
		NetAmount = 9,
		Gross = 311
	}
	public enum ENMVMTCustomerType
	{
		Retailer = 299,
		Wholesaler = 300
	}
	public enum ENMVMTDebitOrCredit
	{
		Credit = 297,
		Debit = 298
	}
	public enum ENMVMTDefault
	{
		DefaultCash = 301,
		DefaultBank = 302,
		DefaultSalesAccount = 303,
		DefaultSalesMan = 304,
		DefaultDepo = 305,
		DefaultPurchaseAccount = 314,
		ServicePurchaseAccount = 387,
		ServiceSalesAccount = 388,
		ReceiptType = 404,
		PaymentType = 405,
		DefaultSalesReturn = 483,
		DefaultPurchaseReturn = 484,
		DefaultPurchaseType = 490,
		DefaultSalesType = 491,
		DefaultCashier = 492,
		DefaultPurchaseVATSlab = 829,
		DefaultBankOnline = 830,
		DefaultMultirate = 855,
		DefaultSalesVATSlab = 858,
		DefaultNotes = 867,
		Period1 = 868,
		Period2 = 869,
		Period3 = 870,
		Period4 = 871,
		Period5 = 872,
		Period6 = 873,
		PeriodType = 874
	}
	public enum ENMVMTPaymentType
	{
		GSTIntraStateB2B = 394,
		GSTInterStateB2B = 396,
		GSTInterStateB2BUnreg = 398,
		GSTIntraStateB2BUnreg = 400,
		None = 489
	}
	public enum ENMVMTPurchaseType
	{
		GSTIntraStateB2B = 315,
		GSTIntraStateB2BUnreg = 316,
		GSTInterStateB2B = 317,
		GSTInterStateB2BUnreg = 318,
		Import = 324,
		None = 486,
		VATRegistered = 613,
		VATUnregistered = 614,
		NonTax = 621
	}
	public enum ENMVMTReceiptType
	{
		GSTIntraStateB2B = 393,
		GSTInterStateB2B = 395,
		GSTInterStateB2BUnreg = 397,
		GSTIntraStateB2BUnreg = 399,
		None = 488
	}
	public enum ENMVMTSalesType
	{
		GSTIntraStateB2B = 377,
		GSTIntraStateB2C = 378,
		GSTInterStateB2B = 379,
		GSTInterStateB2C = 380,
		None = 487,
		Export = 612,
		NonTax = 622
	}
	public enum ENMVMTSettingsType
	{
		Sales = 327,
		Purchase = 328,
		Common = 329,
		Sanctioning = 330,
		Slabs = 331
	}
	public enum ENMVMTSlabType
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
	public enum ENMVMTTransactionType
	{
		Purchase = 19,
		Sales = 20,
		CashReceipt = 274,
		CashPayment = 275,
		BankReceipt = 276,
		BankPayment = 277,
		PurchaseReturn = 278,
		SalesReturn = 279,
		ServiceSalesInvoice = 282,
		JournalEntry = 283,
		OpeningBalance = 284,
		CreditNote = 285,
		DebitNote = 286,
		DeliveryNote = 287,
		MaterialReceipt = 288,
		Excess = 289,
		Shortage = 290,
		Damage = 291,
		OpeningStock = 309,
		PurchaseOrder = 325,
		PurchaseEstimation = 326,
		SalesOrder = 381,
		SalesEstimation = 382,
		FloorSales = 383,
		CounterSales = 384,
		Product = 385,
		ServicePurchaseInvoice = 386,
		ServicePurchaseOrder = 389,
		ServiceSalesOrder = 390,
		Receipt = 401,
		Payment = 402,
		Agent = 448,
		AnalysisCode = 449,
		AnalysisType = 450,
		Bank = 451,
		Branch = 452,
		Employee = 453,
		Manufacturer = 454,
		Party = 455,
		Supplier = 456,
		POS = 457,
		AccountGroup = 458,
		AccountLedger = 459,
		ProductGroup = 460,
		Slab = 461,
		Service = 462,
		ServiceGroup = 463,
		LoyaltyCustomer = 505,
		StockTransfer = 520,
		StockReceive = 521,
		Bundling = 522,
		BundlingHDR = 523,
		BundlingDTL = 524,
		UnBundlingHDR = 525,
		UnBundlingDTL = 526,
		OB_Purchase = 527,
		OB_PurchaseReturn = 528,
		OB_Sales = 529,
		OB_SalesReturn = 530,
		OB_ServicePurchase = 531,
		OB_ServiceSales = 532,
		ProductOpeningStock = 590,
		WAC = 605,
		Project = 627,
		Advance = 659,
		Loan = 660,
		LeaveRequestAndAprroval = 661,
		LeaveOpening = 662,
		Attendance = 663,
		SalaryProcessing = 664,
		SalaryPayment = 665,
		RelieveRequestAndAprroval = 672,
		Department = 673,
		Designation = 674,
		Category = 675,
		ServiceDepartment = 676,
		ServiceInsurance = 677,
		ServiceEntry = 678,
		ServiceDepartmentHDR = 679,
		ServiceDispatch = 680,
		ContraVoucher = 681,
		RMSKOT = 687,
		DiscountVoucher = 726,
		BundleComponents = 727,
		HTL_Blocks = 728,
		HTL_Floors = 729,
		HTL_RoomTypes = 730,
		HTL_HallTypes = 731,
		HTL_Amenities = 732,
		HTL_ExtraServices = 733,
		HTL_Rooms = 734,
		HTL_Halls = 735,
		HTL_Guests = 736,
		HTL_RoomTariffs = 737,
		HTL_RateTypes = 738,
		HTL_Enquiry = 743,
		HTL_Booking = 744,
		HTL_GroupBooking = 745,
		HTL_CheckIn = 746,
		HTL_CheckOut = 747,
		HTL_GroupCheckIn = 748,
		HTL_GroupCheckOut = 749,
		HTL_Laundry = 750,
		HTL_RoomService = 751,
		HTL_HouseKeeping = 752,
		HTL_RoomShift = 753,
		HTL_ComplaintRegister = 754,
		HTL_RoomOutofOrder = 755,
		ProductionOrder = 803,
		ProductionReceipt = 804,
		ProductionReceiptProduct = 805,
		ProductionReceiptComponent = 806,
		MaterialIssue = 831,
		CRMNewLead = 832,
		CRMLeadEmailSubmission = 833,
		CRMLeadDemo = 834,
		CRMLeadMeeting = 835,
		CRMLeadTransfer = 836,
		CRMNewDeal = 837,
		CRMDealDemo = 838,
		CRMDealMeeting = 839,
		CRMDealTransfer = 840,
		CRMSalesEstimation = 841,
		CRMStageUpdate = 842,
		CRMAdvancePayment = 843,
		CRMSalesInvoice = 844,
		CRMSupportEntry = 845,
		CRMSupportTransfer = 846,
		CRMSupportStageUpdate = 847,
		CRMSupportPayment = 848,
		CRMOpeningWarranty = 849,
		CRMWarrantyRenewal = 850,
		CRMTaskMeeting = 851,
		CRMTask = 852,
		CRMProductChanges = 853,
		AMCRegister = 854,
		SalesCosting = 856,
		SalesPacking = 857
	}
	public enum ENMVMTValueType
	{
		FLAT = 5,
		Percentage = 6
	}
	public enum ENMVMTVoucherMode
	{
		Payment = 391,
		Receipt = 392
	}
	public enum ENMVPaymentMode
	{
		Cash = 581,
		Bank = 582
	}
	public enum ENMVPOSTables
	{
	}
	public enum ENMVPreRepairCondition
	{
		Powerbuttonnotworking = 682,
		Monitorscreenfade = 683,
		Scratches = 684,
		Waterdamage = 685
	}
	public enum ENMVPriority
	{
	}
	public enum ENMVProductBrand
	{
	}
	public enum ENMVProfileSkills
	{
	}
	public enum ENMVProjectFields
	{
		Note1 = 807,
		Note2 = 808,
		Note3 = 809,
		Note4 = 810,
		Note5 = 811,
		Note6 = 812,
		Note7 = 813,
		Note8 = 814,
		Note9 = 815,
		Note10 = 816
	}
	public enum ENMVProjects
	{
	}
	public enum ENMVProjectStatus
	{
		Open = 623,
		InProgress = 624,
		Completed = 625,
		OnHold = 626
	}
	public enum ENMVProofTypes
	{
		Passport = 739,
		Visa = 740,
		DrivingLicence = 741,
		IdentityCard = 742
	}
	public enum ENMVPurposeOfLead
	{
	}
	public enum ENMVRateSelection
	{
		Product = 464,
		Product_Batch = 465,
		Product_MultiRate = 466,
		Product_UserType = 467,
		Product_Batch_MultiRate = 468,
		Product_Batch_UserType = 469,
		Product_MultiRate_UserType = 470,
		Product_Batch_MultiRate_UserType = 471
	}
	public enum ENMVReasonForReleave
	{
		VoluntaryRetirement = 645,
		Retirement = 646,
		Releave = 647
	}
	public enum ENMVRelieveType
	{
		VoluntaryRetirement = 583,
		Retirement = 584,
		Relieve = 585
	}
	public enum ENMVRePaymentType
	{
		Advance = 638,
		Loan = 639
	}
	public enum ENMVReportFormat
	{
		Default = 756,
		Format1 = 757,
		Format2 = 758,
		Format3 = 759
	}
	public enum ENMVRoomUserFields
	{
		UserField1 = 784,
		UserField2 = 785,
		UserField3 = 786,
		UserField4 = 787
	}
	public enum ENMVSalaryComponentExpressionType
	{
		FixedValue = 648,
		Percentage = 649,
		Formula = 650
	}
	public enum ENMVSalaryComponentSystemType
	{
		Advance = 565,
		Loan = 566
	}
	public enum ENMVSalaryComponentType
	{
		Earning = 563,
		Deduction = 564
	}
	public enum ENMVSalaryFrequency
	{
		Hourly = 552,
		Daily = 553,
		Monthly = 554
	}
	public enum ENMVSalutation
	{
	}
	public enum ENMVSanctioningStatus
	{
		Approved = 586,
		Rejected = 587,
		Pending = 588
	}
	public enum ENMVSequenceEntryType
	{
		String = 422,
		Month = 423,
		Year = 424,
		DepoPrefix = 425,
		DepoSuffix = 426,
		SequenceNo = 427,
		MonthName = 428
	}
	public enum ENMVSequenceResetTypes
	{
		Yearly = 418,
		Monthly = 419,
		FiscalPeriod = 420,
		Never = 421
	}
	public enum ENMVServiceEntryFields
	{
		Note1 = 817,
		Note2 = 818,
		Note3 = 819,
		Note4 = 820,
		Note5 = 821,
		Note6 = 822,
		Note7 = 823,
		Note8 = 824,
		Note9 = 825,
		Note10 = 826
	}
	public enum ENMVServiceStatus
	{
		ServiceEntry = 653,
		Committed = 654,
		WaitingforSpares = 655,
		Transfer = 656,
		Dispatched = 657
	}
	public enum ENMVSessionStatus
	{
		Open = 506,
		Close = 507,
		CloseAndLock = 508
	}
	public enum ENMVStateCodesIndia
	{
		JammuKashmir = 332,
		HimachalPradesh = 333,
		Punjab = 334,
		Chandigarh = 335,
		Uttarakhand = 336,
		Haryana = 337,
		Delhi = 338,
		Rajasthan = 339,
		UttarPradesh = 340,
		Bihar = 341,
		Sikkimr = 342,
		ArunachalPradesh = 343,
		Nagaland = 344,
		Manipur = 345,
		Mizoram = 346,
		Tripura = 347,
		Meghalaya = 348,
		Assam = 349,
		WestBengal = 350,
		Jharkhand = 351,
		Odisha = 352,
		Chhattisgarh = 353,
		MadhyaPradesh = 354,
		Gujarat = 355,
		DamanDiu = 356,
		DadraNagarHaveli = 357,
		Maharashtra = 358,
		Karnataka = 359,
		Goa = 360,
		Lakshdweep = 361,
		Kerala = 362,
		TamilNadu = 363,
		Pondicherry = 364,
		AndamanNicobarIslands = 365,
		Telangana = 366,
		AndhraPradesh = 367,
		OtherTerritory = 368,
		None = 485
	}
	public enum ENMVStateCodesUAE
	{
		AbuDhabi = 369,
		Ajman = 370,
		Sharjah = 371,
		Dubai = 372,
		Fujairah = 373,
		RasAlKhaimah = 374,
		UmmAlQuwain = 375
	}
	public enum ENMVSupportMode
	{
	}
	public enum ENMVSupportPotential
	{
	}
	public enum ENMVSupportResponse
	{
	}
	public enum ENMVSupportStage
	{
	}
	public enum ENMVSupportStatus
	{
	}
	public enum ENMVTaskStatus
	{
	}
	public enum ENMVTransactionTypeGroup
	{
		Sales = 429,
		Purchase = 430,
		Inventory = 431,
		Receipt = 432,
		Payments = 433
	}
	public enum ENMVTrialBalanceLevel
	{
		Level1 = 472,
		Level2 = 473,
		Level3 = 474,
		Level4 = 475
	}
	public enum ENMVTypeOfSupport
	{
	}
	public enum ENMVUserFields
	{
		UserField1 = 608,
		UserField2 = 609,
		UserField3 = 610,
		UserField4 = 611,
		UserField5 = 615,
		UserField6 = 616,
		UserField7 = 617,
		UserField8 = 618,
		UserField9 = 619,
		UserField10 = 620
	}
	public enum ENMVUserType1
	{
		UserType1 = 15
	}
	public enum ENMVUserType2
	{
		UserType2 = 16
	}
	public enum ENMVUserType3
	{
		UserType3 = 17
	}
	public enum ENMVUserType4
	{
		UserType4 = 18
	}
	public enum ENMVUserTypes
	{
		UserType5 = 859,
		UserType6 = 860,
		UserType7 = 861,
		UserType8 = 862,
		UserType9 = 863,
		UserType10 = 864,
		UserType11 = 865,
		UserType12 = 866
	}
	public enum ENMVWACOn
	{
		Amount = 606,
		Qty = 607
	}
	public enum ENMVWeighScaleReadMethod
	{
		AmountWise = 591,
		QtyWise = 592,
		AmountAndQty = 593
	}
	public enum ENMVWorkShiftType
	{
		WorkHours = 573,
		Break = 574,
		OverTime = 589
	}

//ANI Settings
    public enum ENANISettings
    {
		Batch = 1,	
		Unit = 2,	
		MultiRate = 3,	
		UserType1 = 4,	
		UserType2 = 5,	
		UserType3 = 6,	
		UserType4 = 7,	
		SubDepo = 8,	
		IMENO = 9,	
		RateEdit = 10,	
		ConfirmWindowClose = 11,	
		PartyNameinSalesInvoice = 12,	
		PartyNameinPurchaseInvoice = 13,	
		ItemNote = 14,	
		MultiCurrency = 15,	
		BillwiseOpening = 16,	
		OpeningBalanceinAccountCreation = 17,	
		POS = 18,	
		QuickVoucherReview = 20,	
		PrintWhileSaving = 23,	
		ProductInfoToolTip = 24,	
		AccountInfoToolTip = 25,	
		MaterialReceipt = 26,	
		PurchaseOrder = 27,	
		PurchaseEstimation = 28,	
		DueDaysForPayables = 29,	
		FreeReceipts = 30,	
		GenerateSalesRateFromPurchase = 32,	
		PartiesInPurchaseInvoice = 33,	
		UpdatePurchaseRatefromPurchaseInvoice = 34,	
		CreateNewProductFromPurchase = 35,	
		DeliveryNote = 36,	
		SalesOrder = 37,	
		SalesEstimation = 38,	
		DueDaysForReceivables = 39,	
		FreeIssues = 40,	
		SuppliersInSalesInvoice = 42,	
		UpdateSalesRatefromSalesInvoice = 43,	
		CreateNewProductFromSales = 44,	
		ShowSundryCreditorsinCreditNote = 45,	
		ShowSundryDebtorsinDebitNote = 46,	
		AdjustCreditNoteAgainstInvoices = 47,	
		EnableChequeReminder = 48,	
		ManualStockValueInPANDL = 49,	
		ManualOpeningBalanceInLedger = 50,	
		ManualOpeningBalanceInDayBook = 51,	
		CreateNewBarchOnOpeningStock = 55,	
		CreateNewBarchOnPurchaseInvoice = 56,	
		EditBatchOnOpeningStock = 57,	
		EditBatchOnPurchaseInvoice = 58,	
		EnableVAT = 59,	
		EnableTAX1 = 60,	
		EnableTAX2 = 61,	
		EnableTAX3 = 62,	
		EnableGST = 63,	
		EnableExciseDuty = 64,	
		EnableAddnlTax = 65,	
		EnableSpecialDiscount = 67,	
		EnableAdditionalDiscount = 68,	
		EnableSlabDiscount = 69,	
		SGSTColumnInPurchaseInvoice = 70,	
		CGSTColumnInPurchaseInvoice = 71,	
		IGSTColumnInPurchaseInvoice = 72,	
		SanctioningRequiredInOpeningStock = 73,	
		SanctioningRequiredInExcess = 74,	
		SanctioningRequiredInShortage = 75,	
		SanctioningRequiredInDamage = 76,	
		SanctioningRequiredInOpeningBalance = 77,	
		SanctioningRequiredInJournalEntry = 78,	
		SanctioningRequiredInCreditNote = 79,	
		SanctioningRequiredInDebitNote = 80,	
		SanctioningRequiredInPurchaseOrder = 81,	
		SanctioningRequiredInPurchaseEstimation = 82,	
		SanctioningRequiredInMaterialReceipt = 83,	
		SanctioningRequiredInPurchaseInvoice = 84,	
		SanctioningRequiredInPurchaseReturn = 85,	
		SanctioningRequiredInSalesOrder = 86,	
		SanctioningRequiredInSalesEstimation = 87,	
		SanctioningRequiredInDeliveryNote = 88,	
		SanctioningRequiredInSalesInvoice = 89,	
		SanctioningRequiredInSalesReturn = 90,	
		SanctioningRequiredInCashVoucher = 91,	
		SanctioningRequiredInBankVoucher = 92,	
		SanctioningRequiredInWAC = 93,	
		EnableTransactionAnalysis = 94,	
		AddnlRoundoffInPurchase = 95,	
		AddnlRoundoffInSales = 96,	
		VoucherCancelling = 97,	
		AmountEditingInPurchase = 98,	
		AmountEditingInSales = 99,	
		SGSTColumnInSales = 100,	
		CGSTColumnInSales = 101,	
		IGSTColumnInSales = 102,	
		CreateNewBarchOnSalesInvoice = 103,	
		EditBarchOnSalesInvoice = 104,	
		SalesManInSalesInvoiceGrid = 105,	
		PartyInfoToolTip = 106,	
		SanctioningRequiredInFloorSales = 107,	
		SanctioningRequiredInCounterSales = 108,	
		SanctioningRequiredInServicePurchaseInvoice = 109,	
		SanctioningRequiredInServiceSalesInvoice = 110,	
		SanctioningRequiredInServicePurchaseOrder = 111,	
		SanctioningRequiredInServiceSalesOrder = 112,	
		TAX1inReceiptAndPayment = 113,	
		TAX2inReceiptAndPayment = 114,	
		TAX3inReceiptAndPayment = 115,	
		VATinReceiptAndPayment = 116,	
		GSTinReceiptAndPayment = 117,	
		DiscountinReceiptAndPayment = 118,	
		BillWiseAllocationinReceiptAndPayment = 119,	
		TAX1inService = 120,	
		TAX2inService = 121,	
		TAX3inService = 122,	
		VATinService = 123,	
		GSTinService = 124,	
		SlabDiscountinService = 125,	
		ExciseDutyInService = 126,	
		AddnlTaxinService = 127,	
		BillWiseAllocationinCreditAndDebitNote = 129,	
		SpecialDiscountInService = 130,	
		AdditionalDiscountInService = 131,	
		AdditionalRoundoffInService = 132,	
		PartyNameinServicePurchase = 133,	
		PartyNameinServiceSales = 134,	
		InclusiveRateInReceiptAndPayment = 135,	
		InclusiveRateInPurchase = 136,	
		InclusiveRateInSales = 137,	
		UnitWiseRate = 138,	
		BatchSelection = 139,	
		FinalRateBilling = 140,	
		InclusiveRateInCreditNoteAndDebitNote = 142,	
		ShowPurchaseRateWhileSelling = 143,	
		SalesBySalesMan = 144,	
		ShowDoctorInSales = 145,	
		ShowAgentInSales = 146,	
		ShowMobileNoInSales = 147,	
		ShowCardNumberInSales = 148,	
		ShowServiceManInServices = 149,	
		ShowMobileNoInService = 150,	
		ShowFiguresInCurrencyFormat = 151,	
		CounterSales = 152,	
		FloorSales = 153,	
		Service = 154,	
		Budget = 155,	
		DescriptionInItemSearch = 156,	
		DescriptionBasedSearching = 157,	
		AnyKeySearch = 158,	
		RateWiseBarcodeReading = 159,	
		LoyaltyCard = 160,	
		SessionManagement = 161,	
		OpeningCashBalanceWhileLogin = 162,	
		ShowPurchaseType = 163,	
		ShowSalesType = 164,	
		ShowPaymentType = 165,	
		ShowReceiptType = 166,	
		PriceCodeInItemSearch = 167,	
		ProductImageInPOSButton = 168,	
		ProductImageInItemSearch = 169,	
		SaveDirectlyFromQuickPayment = 170,	
		DisableSequenceConfiguration = 171,	
		PopupSelectionForBatchUnitMultiRate = 172,	
		DisableRecoveryofUnsavedData = 173,	
		OpeningStockinProductCreation = 174,	
		InclusiveRateinServicePurchaseTransactions = 175,	
		InclusiveRateinServiceSalesTransactions = 176,	
		DepoWiseStockLevel = 177,	
		ModernDashboard = 178,	
		WAC = 179,	
		CallSalesOrderInPOAndPI = 180,	
		LockBranch = 181,	
		FilterBranchInMasters = 182,	
		UserField1ItemSearch = 183,	
		UserField2ItemSearch = 184,	
		UserField3ItemSearch = 185,	
		UserField4ItemSearch = 186,	
		UserField5ItemSearch = 187,	
		UserField6ItemSearch = 188,	
		UserField7ItemSearch = 189,	
		UserField8ItemSearch = 190,	
		UserField9ItemSearch = 191,	
		UserField10ItemSearch = 192,	
		EnableKeralaFloodCess = 193,	
		TypeWiseVoucherSeries = 194,	
		MobileIntegration = 195,	
		CreditCardnonotmandatory = 196,	
		AdminVerificationBeforeDelete = 197,	
		ShowSalesmanAndServicemansInCashier = 198,	
		BatchSelectionInPOS = 199,	
		DataSync = 200,	
		EnableEwayBilling = 201,	
		BranchWiseSeries = 202,	
		SalesToEmployee = 203,	
		MultiBranch = 204,	
		EnableDuplicateProductNameCreation = 205,	
		EnableDotmatrixInvoicePrinting = 206,	
		CGSTColumnInPOS = 207,	
		SGSTColumnInPOS = 208,	
		IGSTColumnInPOS = 209,	
		VATColumnInPOS = 210,	
		ShowAgentInPurchase = 211,	
		AgentCommissionInPurchase = 212,	
		AgentCommissionInSales = 213,	
		IntegratePRSCart = 214,	
		EnableSalesmanCommissionInSales = 215,	
		StickerQtyInPurchase = 216,	
		CashCardAutoPostingInPOS = 217,	
		SerialNumberTracking = 218,	
		AlternateSerialNumber = 219,	
		SkipValidationofSerialNumberInput = 220,	
		SkipValidationofSerialNumberOutPut = 221,	
		SuggestSerialNumber = 222,	
		SerialNumberBarcodeReading = 223,	
		AdditionalUnitAndRateInProductSearch = 224,	
		EditSerialNumberAfterReading = 225,	
		PartyInSalesHistory = 226,	
		SupplierInPurchaseHistory = 227,	
		DeleteOrderFromMobileAfterInvoice = 228,	
		PaymentTerminal = 229,	
		DataTransfer = 230,	
		UseNote5forHijriDate = 231,	
		ArabicAccountNameAndGroupName = 232,	
		SupplierProduct = 233,	
		UserwiseBranch = 234,	
		ConfirmationforEmail = 235,	
		DisableGraphinDashboard = 236,	
		ProfitMarginAndMarkUpInPurchaseInvoice = 237,	
		ProfitMarginAndMarkUpInSalesInvoice = 238,	
		AllocatePurchaseAgainstNegativeQuantity = 239,	
		AdminVerificationonPOSReturn = 240,	
		CashorCreditOptionInSalesInvoice = 241,	
		AdditionalAmountinSalesTransactions = 242,	
		InclusiveAdditionalAmountinSalesTransactions = 243,	
		SalesTracking = 244,	
		RemarksMandatoryInSales = 245,	
		AutoPopupComboSearchWindow = 246,	
		EnableCurrencyinCompanyMaster = 247,	
		MultirateInLoyaltyCustomer = 248,	
		AddnlSpecialDiscount = 249,	
		PartyVNoInCashPaymentAndBankPayment = 250,	
		BundlingGenerationBasedOnSales = 251,	
		DiscountVoucher = 252,	
		UserWiseProductGroup = 253,	
		KOTTypewiseRateSelection = 254,	
		ItemNoteBarcodeReadingInStockTransfer = 255,	
		CreditCardPaymentInReconcilation = 256,	
		UpdatePurchaseRatefromPurchaseOrder = 257,	
		GenerateQrCodeWhilePrinting = 258,	
		MRPColumnInPOS = 259,	
		MultirateSelectionInBarcodeReadingofPOS = 260,	
		InclusiveRateInWAC = 264,	
		BlockDuplicatReferenceNumberInPurchase = 266,	
		ShowOtherUnitColumnInTransactions = 267,	
		DisableAdminVerificationForCashDrawerInPOS = 268,	
		ShowMultiQtyColumnInTransactions = 269,	
		GenerateSalesInvoiceFromPurchaseInvoice = 270,	
		BranchwiseQRCode = 271,	
		ShowManufacturingAndExpiryDateInBarcodePrinter = 272,	
		GenerateSalesForProjectUsingPurchase = 273,	
		ShowDepotWiseStockInTransactions = 274,	
		ConfirmBeforeClearWindow = 275,	
		SpecialRoundOff = 276,	
		AllowZeroRate = 277,	
		ProjectAsJobCard = 278,	
		OtherTransactionDetailsInReconciliation = 279,	
		StockReceiveReminder = 280,	
		ReadQtyFromBarcodeFieldInPOS = 281,	
		POSForRestaurants = 282,	
		EnterPartynameBeforeHoldInPOS = 283,	
		GenerateProductionReceiptFromSales = 284,	
		AdditionalQtyInProduction = 285,	
		DisableAdminVerificationForDeleteInPOS = 286,	
		ExcludeReturnTaxFromTotalTaxInSales = 287,	
		SelectAccountUsingDescriptionInTransactions = 288,	
		AddnlRoundoffAsDiscount = 289,	
		CreateStockReceiptAfterStockTransfer = 290,	
		ShowAllBranchesinReports = 291,	
		GroupWiseAllocationInReceiptAndPayment = 292,	
		ShowCreditorsWithDebitBalanceAsAssetInBS = 293,	
		DiscountColumnInPOS = 294,	
		BlockInventoryTransactionsInMainBranch = 295,	
		MultiSanctioningLevelPurchaseEstimation = 296,	
		SalesmanMandatoryInSales = 297,	
		EnableMaterialIssue = 298,	
		MultiSanctioningLevelPurchaseOrder = 299,	
		ShowStockLedgerInReportUnit1 = 300,	
		UserWiseAccountGroup = 301,	
		EnablePromotion = 302,	
		UserTypeSelectionInPOS = 303,	
		TailoringMeasurementsInParty = 304,	
		RoundAmountBeforeSum = 305,	
		EnableSalesCosting = 306,	
		EnableSalesPacking = 307,	
		BlockDuplicateModeInSales = 308,	
		EInvoicingPhase2 = 309,	
		SalesCostExceptNonStockInProjectReports = 310,	
		InstrumentStatusForOtherBankTransactions = 311,	
		ProductNameAsItemNote = 312,	
		NotesInRichTextFormat = 313,	
		DepoInSalesGrid = 314,	
		AgentJobInSalesInvoice = 315,	
		ManpowerSupplyManagement = 316,	
		EnableMulticode = 317,	
		SubGroupandCategoryinProduct = 318,	
		BrandinProduct = 319,	
		StockLevelsinProduct = 320,	
		InclusiveRateinItemSearch = 321,	
		CompanyDocumentsManagement = 322,	
		CardCommissionInSales = 323
	}
 //Local Settings
    public enum ENLocalSettings
    {
		PrintPreview = 1,	
		ShowKeyboardOnDoubleTap = 2,	
		Showhandwritingondoubletap = 3,	
		UsingBarcodePurchase = 4,	
		PrintWhileSavingPurchase = 5,	
		PrintBarcodeLabelsPurchase = 6,	
		ShowWacAfterPurchase = 7,	
		SetFocusToGridPurchase = 8,	
		PurchaseHistory = 9,	
		UsingBarcodeSales = 10,	
		PrintWhileSavingSales = 11,	
		SetFocusToGridSales = 12,	
		SalesHistory = 13,	
		EnablePoleDisplay = 14,	
		ShowRateEditWindowInPOS = 15,	
		ShowPrintDialog = 16,	
		ShowKeyboardOnTouching = 17,	
		SendEmailWhileClosingSession = 18,	
		PrintWhileSavingCashReceipt = 19,	
		PrintWhileSavingCashPayment = 20,	
		PrintWhileSavingBankReceipt = 21,	
		PrintWhileSavingBankPayment = 22,	
		SendEmailWhileSavingSales = 23,	
		SendEmailWhileSavingPurchase = 24,	
		UpdateWACCostWhileSaving = 25,	
		UpdateSalesRateWhileSavingWAC = 26,	
		ShowBalanceAfterPaymentInPOS = 27,	
		FormatSelectionForPrint = 28,	
		ShowLoyaltyHistoryWhileMobileNumberSelection = 29,	
		RefreshDatabaseConnection = 30,	
		ShowProfitInSales = 31,	
		SubmitPendingEInvoices = 32,	
		ShowDNAfterSalesInvoice = 33,	
		MergeItemWhileUsingBarcode = 34
	}
	//Local Variables
    public enum ENLocalVariable
    {
		ExportPath = 1,	
	}
	 //Calendar List
    public enum ENCalendars
    {
		GregorianCalendar = 1,	
		NepaliCalendar = 2,	
		Hijricalendar = 3
	}
	 //Registration Modes
    public enum ENRegistrationModes
    {
		OneTime = 1,	
		Subscription = 2,	
		Demo = 3
	}
	 //Editions
    public enum ENEditions
    {
		BasicEdition = 1,	
		StandardEdition = 2,	
		PremiumEdition = 3,	
		POSStandardEdition = 4
	}
 //ContextIds
    public enum EnContextID
    {
		ANI_Masters = 2,	
		ANI_Transactions = 3,	
		ADM_Settings = 6,	
		ANI_CheckList = 7,	
		ADM_Help = 8,	
		FAM_Masters = 9,	
		FAM_Transactions = 10,	
		FAM_Process = 11,	
		FAM_Tools = 12,	
		FAM_Settings = 13,	
		FAM_Reports = 14,	
		FAM_Help = 15,	
		PRS_Masters = 16,	
		PRS_Transactions = 17,	
		PRS_Process = 18,	
		PRS_Tools = 19,	
		PRS_Settings = 20,	
		PRS_Reports = 21,	
		PRS_Help = 22,	
		SVS_Masters = 23,	
		SVS_Transactions = 24,	
		SVS_Process = 25,	
		SVS_Tools = 26,	
		SVS_Settings = 27,	
		SVS_Reports = 28,	
		SVS_Help = 29,	
		ADM_Masters = 30,	
		ADM_Tools = 31,	
		ADM_CheckList = 33,	
		ADM_MasterType = 35,	
		ADM_MasterValue = 36,	
		ANI_Supplier = 37,	
		ANI_Bank = 39,	
		ANI_Party = 40,	
		ANI_ChartofAccount = 41,	
		ANI_Branch = 42,	
		ADM_Employee = 43,	
		ADM_UserRole = 45,	
		ADM_LoginUser = 46,	
		ADM_MenuAccessRightsView = 47,	
		ANI_Manufacturer = 49,	
		ANI_Multirate = 50,	
		ANI_Slab = 51,	
		ANI_ProductGroup = 52,	
		ANI_Product = 53,	
		ANI_Vouchers = 54,	
		ADM_CheckListMasterValue = 58,	
		ADM_CheckListEmployee = 60,	
		ADM_CheckListMasterType = 61,	
		ANI_CheckListBank = 62,	
		ANI_CheckListParty = 63,	
		ANI_CheckListBranch = 64,	
		ANI_CheckListManufacturer = 65,	
		ANI_CheckListProductGroup = 66,	
		ANI_CheckListProduct = 67,	
		ANI_CheckListMultiRate = 68,	
		ANI_CheckListSupplier = 70,	
		ANI_CheckListChartofAccounts = 71,	
		ANI_CheckListMasters = 73,	
		ANI_OpeningBalance = 74,	
		ADM_CompanyView = 75,	
		ANI_JournalEntryView = 76,	
		ANI_ExcessView = 77,	
		ANI_ShortageView = 78,	
		ANI_DamageView = 79,	
		ANI_OpeningStockView = 80,	
		ANI_CreditNoteView = 81,	
		ANI_DebitNoteView = 82,	
		ADM_SettingsView = 83,	
		ADM_CurrencyView = 84,	
		ANI_CheckListOpeningBalance = 85,	
		ANI_CheckListJournalEntry = 86,	
		ANI_CheckListExcess = 87,	
		ANI_CheckListDamage = 89,	
		ANI_CheckListShortage = 90,	
		ANI_CheckListOpeningStock = 91,	
		ANI_CheckListSlab = 92,	
		ANI_PurchaseInvoice = 94,	
		ANI_CheckListPurchase = 95,	
		ANI_SlabAccountSettingView = 1095,	
		ANI_PurchaseOrderView = 1096,	
		ANI_Inventory = 1097,	
		ANI_JournalEntry = 1098,	
		ANI_Purchase = 1099,	
		ANI_Sales = 1100,	
		ANI_PurchaseSanctioning = 1101,	
		ANI_SalesSanctioning = 1102,	
		ANI_PurchaseInvoiceSanctioning = 1103,	
		ADM_BackupCompany = 1104,	
		ADM_RestoreCompany = 1105,	
		ANI_PurchaseEstimation = 1106,	
		ANI_PurchaseReturn = 1107,	
		ANI_MaterialReceipt = 1108,	
		ANI_SalesInvoice = 1109,	
		ANI_SalesReturn = 1110,	
		ANI_SalesEstimation = 1111,	
		ANI_SalesOrder = 1112,	
		ANI_DeliveryNote = 1113,	
		ANI_SalesInvoiceSanctioning = 1114,	
		ANI_SalesReturnSanctioning = 1115,	
		ANI_SalesEstimationSanctioning = 1116,	
		ANI_SalesOrderSanctioning = 1117,	
		ANI_DeliveryNoteSanctioning = 1118,	
		ANI_PurchaseReturnSanctioning = 1119,	
		ANI_PurchaseEstimationSanctioning = 1120,	
		ANI_PurchaseOrderSanctioning = 1121,	
		ANI_MaterialReceiptSanctioning = 1122,	
		ANI_CheckListPurchaseOrder = 1123,	
		ADM_ApplyRates = 1124,	
		ANI_InventorySanctioning = 1125,	
		ANI_OpeningStockSanctioning = 1126,	
		ANI_ExcessSanctioning = 1127,	
		ANI_ShortageSanctioning = 1128,	
		ANI_DamageSanctioning = 1129,	
		ANI_AgentView = 1130,	
		ANI_LedgerReport = 1131,	
		ANI_FloorSales = 1133,	
		ANI_CounterSales = 1134,	
		ANI_CounterSalesSanctioning = 1135,	
		ANI_FloorSalesSanctioning = 1136,	
		ANI_JournalEntrySanctioning = 1137,	
		ANI_OpeningBalanceSanctioning = 1138,	
		ANI_JournalEntrysbSanctioning = 1139,	
		ANI_CreditNoteSanctioning = 1140,	
		ANI_DebitNoteSanctioning = 1141,	
		ANI_CashReceiptView = 1142,	
		ANI_BankReceiptView = 1143,	
		ANI_BankReconciliationView = 1144,	
		ANI_CheckListTransactions = 1145,	
		ANI_chkListVouchers = 1147,	
		ANI_chklstInventory = 1148,	
		ANI_chkLstJournalEntry = 1149,	
		ANI_chklstPurchase = 1150,	
		ANI_chklstSales = 1151,	
		ANI_Reports = 1152,	
		ANI_rptAccounting = 1154,	
		ANI_rptInventory = 1155,	
		ANI_rptPurchase = 1156,	
		ANI_rptSales = 1157,	
		ANI_rptDayBook = 1159,	
		ANI_rptCashBook = 1160,	
		ANI_rptBankBook = 1161,	
		ADM_chkMasters = 1162,	
		ANI_ServiceGroup = 1165,	
		ANI_Service = 1166,	
		ANI_srvPurchaseInvoice = 1167,	
		ANI_msService = 1168,	
		ANI_ServiceSalesInvoiceView = 1169,	
		ANI_ServicePurchaseOrderView = 1170,	
		ANI_ServiceSalesOrderView = 1171,	
		ANI_ServiceSanctioning = 1172,	
		ANI_ServicePurchaseSanctionView = 1173,	
		ANI_ServiceSalesSanctionView = 1174,	
		ANI_ServicePurchaseOrderSanctionView = 1175,	
		ANI_ServiceSalesOrderSanctionView = 1176,	
		ANI_CashPaymentView = 1177,	
		ANI_BankPaymentView = 1179,	
		ANI_VoucherSanctioning = 1180,	
		ANI_CashReceiptSanctioningView = 1181,	
		ANI_CashPaymentSanctioningView = 1182,	
		ANI_BankReceiptSanctioningView = 1183,	
		ANI_BankPaymentSanctioningView = 1184,	
		ADM_InvoiceDesigner = 1185,	
		ADM_SequenceConfigurationView = 1186,	
		ANI_PrefixandSuffixSettingsView = 1187,	
		ADM_BarcodeDesignerView = 1190,	
		ANI_POSView = 1191,	
		ADM_ApplySlabView = 1194,	
		ANI_CheckListPurchaseRetun = 1195,	
		ANI_CheckListPurchaseEstimation = 1196,	
		ANI_PurchaseReport = 1197,	
		ANI_SalesReport = 1198,	
		ANI_CheckListSales = 1199,	
		ANI_CheckListSalesReturn = 1200,	
		ANI_CheckListSalesOrder = 1201,	
		ANI_CheckListSalesEstimation = 1202,	
		ANI_CheckListMaterialReceipt = 1203,	
		ANI_CheckListDeliveryNote = 1204,	
		ANI_GSTReport = 1205,	
		ANI_PendingOrderReport = 1206,	
		ANI_CheckListCashReceipt = 1207,	
		ANI_CheckListCashPayment = 1208,	
		ANI_CheckListBankReceipt = 1209,	
		ADM_ReportDesignerView = 1210,	
		ANI_CheckListBankPayment = 1211,	
		ANI_VATReport = 1212,	
		ANI_CheckListServiceInvoice = 1213,	
		ANI_CheckListServicePurchase = 1214,	
		ANI_CheckListServiceSales = 1215,	
		ANI_CheckListServicePurchaseOrer = 1216,	
		ANI_CheckListServiceSalesOrder = 1217,	
		ANI_CheckListAgent = 1219,	
		ANI_CheckListService = 1220,	
		ANI_CheckListServiceGroup = 1221,	
		ANI_Batch = 1222,	
		ANI_frmPurchaseReturnReport = 1223,	
		ANI_PurchaseOrder = 1224,	
		ANI_frmPurchaseEstimationReport = 1225,	
		ANI_MaterialReceiptReport = 1226,	
		ANI_StockLedger = 1227,	
		ANI_frmSalesReturnReport = 1228,	
		ANI_frmSalesEstimationReport = 1229,	
		ANI_frmSalesOrderReport = 1230,	
		ANI_frmDeliveryNoteReport = 1231,	
		ANI_POS = 1232,	
		ANI_StockList = 1233,	
		ANI_CheckListPOS = 1236,	
		ANI_TrialBalanceView = 1237,	
		ANI_BalanceSheetView = 1238,	
		ANI_ProfitAndLossAccountView = 1239,	
		ANI_BudgetView = 1240,	
		ANI_rptDebtors = 1241,	
		ANI_rptCreditors = 1242,	
		ANI_DebtorsDueReportView = 1243,	
		ANI_CreditorsDueReportView = 1244,	
		ANI_DebtorsAgeingReport = 1245,	
		ANI_CreditorsAgeingReport = 1246,	
		ANI_ProfitReport = 1247,	
		ANI_StockValuation = 1248,	
		ANI_frmStockAgeing = 1249,	
		ANI_frmAccountBalance = 1250,	
		ANI_BouncedCheques = 1251,	
		ANI_PostDatedCheques = 1252,	
		ANI_BudgetAnalysis = 1253,	
		ANI_frmCheckListCounterSales = 1254,	
		ANI_frmCheckListFloorSales = 1255,	
		ANI_AboutUSView = 1256,	
		ADM_ImportView = 1257,	
		ADM_EditLockView = 1258,	
		ANI_CancelledVouchers = 1259,	
		ANI_AuditLog = 1260,	
		ADM_PeriodRangeView = 1261,	
		ADM_LoyaltyCustomerView = 1262,	
		ADM_LoyaltyPointSettingView = 1263,	
		ADM_LoyaltyProgramView = 1264,	
		ADM_ProductLoyaltyMappingView = 1265,	
		ANI_TransactionAnalysis = 1266,	
		ANI_CheckListCreditNote = 1267,	
		ANI_CheckListDebitNote = 1268,	
		ANI_TAX1Report = 1269,	
		ANI_TAX2Report = 1270,	
		ANI_TAX3Report = 1271,	
		ADM_DenominationView = 1272,	
		ADM_CloseCashView = 1273,	
		ANI_frmBillwiseBalance = 1274,	
		ANI_CheckListBatch = 1275,	
		ADM_OneTimeRegistrationWizard = 1276,	
		ANI_StockTransferView = 1277,	
		ADM_SubscriptionView = 1278,	
		ADM_RegistrationDetailsView = 1279,	
		ANI_StockReceiveView = 1280,	
		ANI_CheckListStockTransfer = 1281,	
		ANI_rptTaxReports = 1282,	
		ANI_BatchExpiryReport = 1283,	
		ADM_PriceCodeView = 1284,	
		ANI_CheckListStockReceive = 1285,	
		ADM_BarcodePrinterView = 1286,	
		ADM_AutoBackupView = 1287,	
		ANI_BundlingView = 1288,	
		ANI_StockAdjustment = 1290,	
		ANI_PartyVsProductView = 1291,	
		ANI_ProductVsPartyReport = 1292,	
		ANI_FastorSlowMovingItemReport = 1293,	
		ADM_ExportView = 1294,	
		PRS_DepartmentView = 1295,	
		PRS_DesignationView = 1296,	
		PRS_CategoryView = 1297,	
		PRS_WorkShiftView = 1298,	
		PRS_HolidayView = 1299,	
		PRS_SalaryPeriodView = 1300,	
		PRS_EmployeeView = 1301,	
		PRS_SalaryComponentView = 1302,	
		PRS_CategorySalaryView = 1303,	
		PRS_EmployeeSalaryView = 1304,	
		PRS_LeaveOpeningView = 1305,	
		PRS_AttendanceView = 1306,	
		PRS_AdvanceView = 1307,	
		PRS_LoanView = 1308,	
		PRS_LeaveRequestView = 1309,	
		PRS_LeaveAprovalView = 1310,	
		PRS_SalaryProcessingView = 1311,	
		PRS_SalaryPaymentView = 1312,	
		ADM_MultipleInvoicePrintView = 1313,	
		ANI_rptVoucherReports = 1314,	
		ANI_CashVoucherReport = 1315,	
		ANI_BankVoucherReport = 1316,	
		ANI_BundlingReport = 1317,	
		ANI_PartyvsProductPurchaseReport = 1318,	
		ANI_ProductvsPartyPurchaseReport = 1319,	
		ANI_CardSales = 1325,	
		ADM_GraphView = 1326,	
		ANI_WAC = 1327,	
		ANI_WACReport = 1328,	
		ANI_FinancialPeriod = 1329,	
		ADM_WeighmachinePLUView = 1330,	
		ADM_ProjectView = 1331,	
		ADM_ProjectStatusView = 1332,	
		ADM_ProjectReport = 1333,	
		ANI_StatementOfAccounts = 1334,	
		ANI_frmChequeRegister = 1335,	
		ANI_SalesIntegratedReport = 1336,	
		ANI_PurchaseIntegratedReport = 1337,	
		ADM_ImportFromOldVersionView = 1338,	
		ANI_BankReconciliationReport = 1340,	
		ANI_PendingEstimationReport = 1341,	
		ADM_AgentCommission = 1342,	
		ADM_CommissionSlab = 1343,	
		ADM_SalesmanCommission = 1344,	
		ANI_ProfitPredictionReport = 1345,	
		ANI_POSReport = 1346,	
		ANI_ShortcutListView = 1347,	
		ADM_frmSalesComparisonReport = 1348,	
		ADM_frmPurchaseComparisonReport = 1349,	
		ANI_frmLoyaltyReport = 1350,	
		ANI_SerialTrackerView = 1351,	
		ADM_frmDailySummaryReport = 1352,	
		ADM_LoadingListView = 1353,	
		ANI_frmStockAndOrder = 1354,	
		PRS_frmEmployeeReport = 1355,	
		PRS_frmAttendanceReport = 1356,	
		PRS_frmLeaveOpeningReport = 1357,	
		PRS_frmAdvanceReport = 1358,	
		PRS_frmLoanReport = 1359,	
		PRS_frmLeaveReport = 1360,	
		PRS_frmSalaryProcessingReport = 1361,	
		PRS_frmSalaryPaymentReport = 1362,	
		ANI_frmNonStockItemReport = 1363,	
		ANI_frmSalesmanVsProductReport = 1364,	
		ADM_PaymentTerminalView = 1365,	
		PRS_RelieveRequestView = 1366,	
		PRS_RelieveApprovalView = 1367,	
		PRS_frmSalaryComponentSettings = 1368,	
		PRS_frmSalarySlip = 1369,	
		PRS_frmRelieveReport = 1370,	
		SVS_CheckList = 1371,	
		SVS_CheckListMasters = 1372,	
		SVS_CheckListTransactions = 1373,	
		SVS_ServiceDepartmentView = 1374,	
		SVS_ServiceInsuranceView = 1375,	
		SVS_CheckListServiceDepartmentMaster = 1376,	
		SVS_CheckListServiceInsurance = 1377,	
		SVS_CheckListServiceEntry = 1378,	
		SVS_CheckListServiceDepartmentTransaction = 1379,	
		SVS_CheckListServiceEntryApproval = 1380,	
		SVS_CheckListServiceDispatch = 1381,	
		SVS_ServiceEntryView = 1382,	
		SVS_ServiceEntryApprovalView = 1383,	
		SVS_FrmServiceDepartmentView = 1384,	
		SVS_ServiceEntryPayment = 1385,	
		SVS_FrmServiceDispatch = 1386,	
		SVS_ServiceEntryReport = 1387,	
		SVS_ServiceDepartmentReport = 1388,	
		SVS_ServiceEntryPaymentReport = 1389,	
		SVS_ServiceDispatchReport = 1390,	
		ANI_ContraVoucherView = 1391,	
		PRS_frmDocumentList = 1392,	
		ADM_ProductSupplierMappingView = 1393,	
		ADM_UserBranchMappingView = 1394,	
		ANI_frmLedgerComparisonReport = 1395,	
		ANI_frmPartyOrSupplierTransactionHistoryReport = 1396,	
		ANI_SalesTrackingReportView = 1397,	
		ADM_ApplyHSNCode = 1398,	
		SVS_SetServiceDisplayCaptions = 1399,	
		ADM_EditUnlock = 1400,	
		ADM_ApplyDiscount = 1401,	
		ADM_CheckListProjectView = 1402,	
		HTL_Masters = 1403,	
		HTL_Transactions = 1404,	
		HTL_Reports = 1405,	
		HTL_Settings = 1406,	
		HTL_Tools = 1407,	
		HTL_AddOns = 1408,	
		HTL_Help = 1409,	
		HTL_BlocksView = 1410,	
		HTL_FloorsView = 1411,	
		HTL_AmenityView = 1412,	
		HTL_ExtraServicesView = 1413,	
		HTL_RateTypeView = 1414,	
		HTL_RoomTypesView = 1415,	
		HTL_RoomTariffView = 1416,	
		HTL_SlabView = 1417,	
		HTL_RoomView = 1418,	
		HTL_HallTypesView = 1419,	
		HTL_HallView = 1420,	
		HTL_GuestView = 1421,	
		HTL_EmployeeView = 1422,	
		HTL_AgentView = 1423,	
		HTL_EnquiryView = 1424,	
		HTL_BookingView = 1425,	
		HTL_GroupBookingView = 1426,	
		HTL_CheckInView = 1427,	
		HTL_CheckOutView = 1428,	
		HTL_GroupCheckInView = 1429,	
		HTL_GroupCheckOutView = 1430,	
		HTL_LaundryView = 1431,	
		HTL_RoomServiceView = 1432,	
		HTL_HouseKeepingView = 1433,	
		HTL_RoomShiftView = 1434,	
		HTL_ComplaintRegisterView = 1435,	
		HTL_RoomOutofOrderView = 1436,	
		HTL_ContactBookView = 1437,	
		HTL_HotelAboutUSView = 1438,	
		HTL_SettingsView = 1439,	
		HTL_GuestReminderView = 1440,	
		HTL_InvoiceDesigner = 1441,	
		HTL_frmAvailabilityReport = 1442,	
		HTL_frmBookingReport = 1443,	
		HTL_frmCheckInReport = 1444,	
		HTL_frmCheckOutReport = 1445,	
		HTL_frmComplaintRegisterReport = 1446,	
		HTL_frmEnquiryReport = 1447,	
		HTL_frmHallListReport = 1448,	
		HTL_frmLaundryReport = 1449,	
		HTL_frmOutOfOrderReport = 1450,	
		HTL_frmRoomListReport = 1451,	
		HTL_frmExtrasUsedReport = 1452,	
		HTL_frmTaskRecordingReport = 1453,	
		HTL_frmDailyConsolidatedReport = 1454,	
		ANI_rptPendingReports = 1455,	
		ANI_PendingMaterialReceiptOrDeliveryNoteReport = 1456,	
		ANI_PendingStockTransferReport = 1457,	
		ANI_SerializedProductReport = 1458,	
		HTL_ContactBookReport = 1459,	
		HTL_frmSessionClose = 1460,	
		PRD_Masters = 1463,	
		PRD_Transactions = 1464,	
		PRD_Reports = 1465,	
		PRD_StageView = 1467,	
		PRD_MachineView = 1468,	
		PRD_ResourceView = 1469,	
		PRD_BillofMaterialsView = 1470,	
		PRD_ProductionOrderView = 1471,	
		PRD_ProductionReceiptView = 1472,	
		PRD_BillofMaterialsReportView = 1473,	
		PRD_ProductionOrderReportView = 1474,	
		PRD_ProductionReceiptReportView = 1475,	
		HTL_UserAccessRights = 1476,	
		HTL_frmCheckInAdultDetailsReport = 1477,	
		HTL_frmGuestDetailsReport = 1482,	
		HTL_frmCheckInGuestActivityReport = 1483,	
		HTL_frmDailyCollectionReport = 1484,	
		PRS_StockTransferReport = 1485,	
		PRS_PartyClassificationReport = 1486,	
		ANI_MaterialIssueView = 1487,	
		ANI_CheckListMaterialIssueView = 1488,	
		CRM_CRM_Lead = 1501,	
		CRM_CRM_Deal = 1502,	
		CRM_CRM_Sales = 1503,	
		CRM_CRM_Support = 1504,	
		CRM_CRM_Warranty = 1505,	
		CRM_CRM_Task = 1506,	
		CRM_CRM_Reports = 1507,	
		CRM_CRM_Settings = 1508,	
		CRM_CRM_Help = 1509,	
		CRM_frmNewLead = 1511,	
		CRM_frmLeadEmailSubmission = 1512,	
		CRM_frmLeadDemo = 1513,	
		CRM_frmLeadMeeting = 1514,	
		CRM_frmLeadTransfer = 1515,	
		CRM_frmLeadStatus = 1516,	
		CRM_frmNewDeal = 1517,	
		CRM_frmDealDemo = 1518,	
		CRM_frmDealMeeting = 1519,	
		CRM_frmDealTransfer = 1520,	
		CRM_frmSalesEstimation = 1521,	
		CRM_frmStageUpdate = 1522,	
		CRM_frmDealStatus = 1523,	
		CRM_PartyView = 1524,	
		CRM_frmAdvancePayment = 1525,	
		CRM_frmSalesInvoice = 1527,	
		CRM_frmSupportEntry = 1528,	
		CRM_frmSupportTransfer = 1529,	
		CRM_frmSupportStageUpdate = 1530,	
		CRM_frmSupportPayment = 1531,	
		CRM_frmSupportStatus = 1532,	
		CRM_frmOpeningWarranty = 1533,	
		CRM_frmWarrantyRenewal = 1534,	
		CRM_frmMeeting = 1535,	
		CRM_frmTask = 1536,	
		CRM_frmProductChanges = 1537,	
		CRM_frmReminder = 1538,	
		CRM_frmImport = 1539,	
		CRM_frmInvoiceDesigner = 1540,	
		CRM_UserwiseSettingsView = 1541,	
		CRM_MessageTemplateView = 1542,	
		CRM_frmDefaultSettings = 1543,	
		CRM_CRM_ReportLead = 1544,	
		CRM_CRM_ReportDeal = 1545,	
		CRM_CRM_ReportSales = 1546,	
		CRM_CRM_ReportSupport = 1547,	
		CRM_CRM_ReportWarranty = 1548,	
		CRM_CRM_ReportTask = 1549,	
		CRM_CRMAboutUSView = 1550,	
		CRM_frmLeadReport = 1551,	
		CRM_frmLeadEmailSubmissionReport = 1552,	
		CRM_frmLeadDemoReport = 1553,	
		CRM_frmLeadMeetingReport = 1554,	
		CRM_frmLeadHistory = 1555,	
		CRM_frmDealReport = 1556,	
		CRM_frmDealDemoReport = 1557,	
		CRM_frmDealMeetingReport = 1558,	
		CRM_frmSalesEstimationReport = 1559,	
		CRM_frmAdvancePaymentReport = 1560,	
		CRM_frmDealHistory = 1561,	
		CRM_frmSalesInvoiceReport = 1562,	
		CRM_frmSupportReport = 1563,	
		CRM_frmSupportHistory = 1564,	
		CRM_frmOpeningWarrantyReport = 1565,	
		CRM_frmWarrantyRenewalReport = 1566,	
		CRM_frmWarrantyHistory = 1567,	
		CRM_frmTaskReport = 1568,	
		CRM_frmTaskMeetingReport = 1569,	
		CRM_frmProductChangesReport = 1570,	
		CRM_frmCustomerList = 1571,	
		ADM_PromotionSettingView = 1572,	
		ANI_PromotionReportView = 1573,	
		SVS_AMCRegisterView = 1574,	
		SVS_FrmAMCRegisterReport = 1575,	
		ADM_ProjectBalanceReportView = 1576,	
		ANI_SalesCostingView = 1577,	
		ANI_SalesPackingView = 1578,	
		ADM_ExpressionView = 1579,	
		ANI_ProductSubGroupView = 1580,	
		ANI_ProductCategoryView = 1581,	
		ANI_ProductBrandView = 1582,	
		ANI_CustomerReportView = 1583,	
		ANI_RptManpowerSupply = 1584,	
		ANI_AcquisitionReportView = 1585,	
		ANI_PlacementReportView = 1586,	
		ANI_AcquisitionReturnReportView = 1587,	
		ANI_PlacementReturnReportView = 1588,	
		ANI_ProfileDocumentsReportView = 1589,	
		ADM_frmCheckListBundleComponentsView = 1590,	
		ANI_frmCashFlowReport = 1591,	
		ADM_CompanyDocumentsView = 1592,	
		ADM_frmCheckListCompanyDocuments = 1593
	}

	// Log In Settings
  public enum ENLogInSettings
    {
		LockVoucherNo = 1,
		LockSalesMan = 2,
		LockDepot = 3,
		LockRateEdit = 4,
		DateLock = 5,
		LockPurchaseAccount = 6,
		LockSalesAccount = 7,
		LockPurchaseReturnAccount = 8,
		LockSalesReturnAccount = 9,
		LockServicePurchaseAccount = 10,
		LockServiceSalesAccount = 11,
		HideSpecialDiscount = 12,
		HideSlabDiscount = 13,
		HideAdditionalDiscount = 14,
		HidePurchaseRateWhileSelling = 15,
		BlockSalesRateLessThanMinimumSalesRate = 16,
		BlockSalesRateLessThanPurchaseRate = 17,
		BlockNegetiveStock = 18,
		BlockDaylimitExceeded = 19,
		BlockEditingOfOtherSalesmansTransactions = 20,
		EnablePrivilegeToCloseOtherUsersSession = 21,
		GraphIncomeAndExpense = 22,
		GraphSales = 23,
		GraphPurchase = 24,
		GraphAccountGroup = 25,
		CashandBankBalancesinDashboard = 26,
		PartyBalancesinDashboard = 27,
		SupplierBalancesinDashboard = 28,
		AdminVerificationForEditPOSInvoice = 29,
		WacInItemSearch = 30,
		BlockDirectDeliveryNote = 31,
		BlockDirectMaterialReceipt = 32,
		BlockProfitmarginandmarkupinPurchaseInvoice = 33,
		BlockProfitmarginandmarkupinSalesinvoice = 34,
		HiderateandamountcolumninMaterialReceiptandDeliveryNote = 35,
		PurchaseHistory = 36,
		SalesHistory = 37,
		AdminverificationforremoveproductfromPOSinvoice = 38,
		HiderateandamountcolumninStockTransfer = 39,
		HiderateandamountcolumninStockReceipt = 40,
		GraphFastMovingItems = 41,
		ReorderReminderinDashboard = 42,
		LockCashAccountinReports = 43
	}

	//OtherSettings
    public enum ENOtherSettings
    {
		RateSelection = 1
	}

 //AccountGroups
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
	 //AccountLedgers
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
		ProvisionforCardCommission_193 = 193,	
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

}