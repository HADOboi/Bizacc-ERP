using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ERPWebService
{
    public class Common : ControllerBase
    {
        public static string ConnectionString { get; set; }
        public static int LoginLocationID { get; set; }
        public enum ENTransactionType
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
            ProductionReceiptComponent = 806
        }
        public static bool ValidateToken(ISession ss, string sToken)
        {
            return true;
            //if (sToken == "7BXKBHLAWXPK4AHB0VBMT5WZYNNIZ3MYBZFL55XKM71UEFSD4LHU6R3CP7WX3DL2") return true;
            if (sToken !=null && ss.GetString("token") == sToken) return true;
            return false;
        }
        public static string GetSequenceNo(int iTransactionID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo, int iFinancialPeriodID = -1)
        {
            try
            {
                DataTable dtSeq = new DataTable();

                using (SqlHelper sqlHelper = new SqlHelper())
                {
                    SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                    SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                    SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                    SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                    SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFinancialPeriodID);
                    SqlParameter paramLocationID = new SqlParameter("LocationID", Common.LoginLocationID);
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
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        
    }
}
