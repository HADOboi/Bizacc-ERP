using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ZXing.QrCode;
using RMS.Forms;
using Emgu.CV.ML;
using System.Xml.Serialization;

namespace RMS
{
    public class Common
    {
        public static Dashboard objDash;
        #region public variables
        public static List<int> entAllCashAccountIDs;
        public static string sApplicationName { get; set; }
        public static DataTable dtItems;
        public static decimal dcmCurrentBillAmount;
        public static string sCompanyName { get; set; }
        public static string sAddress1 { get; set; }
        public static string sAddress2 { get; set; }
        public static string sAddress3 { get; set; }
        public static string sCity { get; set; }
        public static string sState { get; set; }
        public static int iCountryID { get; set; }
        public static int iNoofDecimals { get; set; }
        public static int iNoofDecimalsQty { get; set; }
        public static int iCurrencyID { get; set; }
        public static string sVatNumber { get; set; }
        public static string sGSTNumber { get; set; }
        public static string sEmail { get; set; }
        public static string sMobile { get; set; }
        public static string sEmailPassword { get; set; }

        public static Dictionary<int, GroupPrinterMapp> entGroupPrinterMapping;
        public static DataTable dtGroupPrinters;
        public static bool isLogined  = false;
        public static int iCurrentUserID { get; set; }
        public static int iCurrentLoginWaiterID { get; set; }
        public static string sCurrentUserName { get; set; }
        public static int iCurrentFinancialPeriodID { get; set; }
        public static int iCurrentBranchID { get; set; }
        public static string sCurrentBranchName { get; set; }
        public static string sCurrentFinancialPeriodName { get; set; }
        public static DateTime FinancialPeriodStartDate { get; set; }
        public static DateTime FinancialPeriodEndDate { get; set; }
        public static List<ANISettingClass> entAnisettings { get; set; }
        public static OEM OEMData { get; set; }
        #endregion
        #region Global Settings Variable
        public static bool blnEnableGST { get; set; }
        public static bool blnEnableVAT { get; set; }
        public static bool blnEnableTax1 { get; set; }
        public static bool blnEnableTax2 { get; set; }
        public static bool blnEnableTax3 { get; set; }

        

        public static bool blnEnableSpecialDiscount { get; set; }
        public static bool blnEnableAddnlDiscount { get; set; }
        public static bool blnFreeQty { get; set; }
        public static bool blnKOTTypeWiseRateSelection { get; set; }
        public static bool blnQRCodeWhilePrinting { get; set; }
        public static bool blnSalesManCommission { get; set; }
        public static bool blnSessionManagement { get; set; }
        public static bool blnOpeningCashWhileLogin { get; set; }

        public static bool blnUsrFloor { get; set; }
        public static bool blnUsrTable { get; set; }
        public static bool blnUsrModifiers { get; set; }
        public static bool blnUsrWaiter { get; set; }
        public static bool blnUsrDeliveryMan { get; set; }
        public static bool blnUsrSalesReport { get; set; }
        //public static bool blnUsrAuditLogReport { get; set; }
        public static bool blnUsrCloseCash { get; set; }
        public static bool blnUsrDining { get; set; }
        public static bool blnUsrTakeAway { get; set; }
        public static bool blnUsrDelivery { get; set; }
        public static bool blnUsrDriveThru { get; set; }
        public static bool blnUsrQuickServe { get; set; }

        public static bool blnUsrKOT { get; set; }

        public static bool blnUsrBooking { get; set; }
        public static bool blnUsrSettings { get; set; }
        public static bool blnUsrTableList { get; set; }
        public static bool blnUsrRateEdit { get; set; }
         
        public static bool blnUsrSaveOrder { get; set; }
        public static bool blnUsrUpdateOrder { get; set; }
        public static bool blnUsrSearchOrder { get; set; }
        public static bool blnUsrPrintOrder { get; set; }
        public static bool blnUsrDeleteOrder { get; set; }
        public static bool blnUsrSaveBill { get; set; }
        public static bool blnUsrUpdateBill { get; set; }
        public static bool blnUsrSearchBill { get; set; }
        public static bool blnUsrPrintBill { get; set; }
        public static bool blnUsrDeleteBill { get; set; }
        public static bool blnUsrPayment { get; set; }
        public static bool blnUsrLockWaiter { get; set; }
        public static bool blnUsrDirectBill { get; set; }
        public static bool blnComplimentary { get; set; }
        public static int? iSessionID { get; set; }

        public static string ReportAmountFormat;
        public static string ReportQtyFormat;
        #endregion
        #region public methods
        public static int getWaiterIDFromLoginUserID(int iUserID)
        {
            string sql = "select FK_EmployeeID from TB_ADM_LoginUser where id=" + iUserID;
            object obj = DbHelper.ExecuteScalar(sql);
            if(obj==null)
            {
                return 0;
            }
            else
            {
               return obj.ToString().ToInt32();
            }
        }
        public static bool ValidateDefaultSettings()
        {
            if(Properties.Settings.Default.DefaultWaiter==0)
            {
                MessageBox.Show("Must set default waiter!");
                return false;
            }
            if (Properties.Settings.Default.DefaultDepo == 0)
            {
                MessageBox.Show("Must set default depo!");
                return false;
            }
            if (Properties.Settings.Default.DefaultSalesAccount == 0)
            {
                MessageBox.Show("Must set default sales account!");
                return false;
            }
            if (Properties.Settings.Default.DefaultCashAccount == 0)
            {
                MessageBox.Show("Must set default cash account!");
                return false;
            }
            if (Properties.Settings.Default.DefaultBankAccount == 0)
            {
                MessageBox.Show("Must set default bank account!");
                return false;
            }
            if (Properties.Settings.Default.ComplimentaryAccount == 0)
            {
                MessageBox.Show("Must set complimentary account!");
                return false;
            }
            return true;
        }
        public static int GetSessionID(int iUserID)
        {
            string sql = "select id from TB_ADM_Session where FK_LoginUserID=" + iUserID + " AND FK_MVStatus=" + (int)ENMVSessionStatus.Open;
            string sResult = DbHelper.ExecuteScalar2(sql);
            if(sResult.Trim()=="")
            {
                return CreateNewSession(iUserID);
            }
            else
            {
                return sResult.ToInt32();
            }

            
        }
        public static decimal getHotelPaidAmount(int itransid)
        {
            string sql = @"select sum(isnull(Amount,0)) as paid from TB_HTL_BillAllocation 
            where FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + " and FK_TransactionID=" + itransid;
            return DbHelper.ExecuteScalar2(sql).ToDecimal();
        }
        private static int CreateNewSession(int iUserID)
        {
            int iSessionID=0;
            decimal dcmOpeningCashBalance = 0;
            if (Common.blnOpeningCashWhileLogin)
            {
                OpeningCashView frm = new OpeningCashView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    dcmOpeningCashBalance = frm.dblOpeningCash;
                }
            }

            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    string sql = @"INSERT into TB_ADM_Session(FK_LoginUserID,LocationID,DateFrom,FK_MVStatus,OpeningCash)
                values(" + Common.iCurrentUserID + "," + Common.iCurrentBranchID + ",@datefrom," + (int)ENMVSessionStatus.Open + "," + dcmOpeningCashBalance + ")";
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    SqlParameter _paramdate = new SqlParameter("@datefrom", SqlDbType.DateTime);
                    _paramdate.Value = DateTime.Now;
                    cmd.Parameters.Add(_paramdate);
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    sql = " select SCOPE_IDENTITY()";
                    cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 0;
                    object objResult = cmd.ExecuteScalar();
                    if (objResult != null)
                    {
                        iSessionID = objResult.ToString().ToInt32();
                    }
                   
                  
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
                if (iSessionID == 0)
                {
                  string  sql = "select id from TB_ADM_Session where FK_LoginUserID=" + Common.iCurrentUserID + " AND FK_MVStatus=" + (int)ENMVSessionStatus.Open;
                    iSessionID = DbHelper.ExecuteScalar2(sql).ToInt32();
                }
                return iSessionID;
            }
        }
        public static int GetAccountIDFromEmployeeID(int _empid)
        {
            string sql = "select FK_Account from TB_ADM_Employee where id=" + _empid;
            return DbHelper.ExecuteScalar2(sql).ToInt32();
        }
        public static decimal CalculateSalesmanCommission(int _SalesmanID, DateTime _VoucherDate, decimal _VoucherTotal)
        {
            decimal CommissionValue;
            decimal CommissionPerc = 0;
            SqlParameter _paramEmpID = new SqlParameter("EmpID", SqlDbType.Int);
            SqlParameter _paramVoucherDate = new SqlParameter("VoucherDate", SqlDbType.DateTime);
            SqlParameter _pramVoucherTotal = new SqlParameter("VoucherTotal", SqlDbType.Decimal);
            _paramEmpID.Value = _SalesmanID;
            _paramVoucherDate.Value = _VoucherDate;
            _pramVoucherTotal.Value = _VoucherTotal;
            List<SqlParameter> _parameters = new List<SqlParameter>();
            _parameters.Add(_paramEmpID);
            _parameters.Add(_paramVoucherDate);
            _parameters.Add(_pramVoucherTotal);
            DataTable dt = new DataTable();
            dt=DbHelper.FillData("spGetCommissionPercentage", _parameters);
            if(dt.Rows.Count>0)
            {
                CommissionPerc= dt.Rows[0][0].ToString().ToDecimal();
            }
            if (CommissionPerc == 0) { return 0; }
            CommissionValue = _VoucherTotal * CommissionPerc / 100;
            return CommissionValue;
        }
        public static string getPartyVATNo(int _id)
        {
            string sql = @"select top 1 COALESCE(pdtl.Tax2No,supdtl.Tax2No,'') as Tax2Number from TB_ANI_AccountLedger al
            left join TB_ADM_Party pa on al.id=pa.FK_Account
            left join TB_ADM_PartyDTL pdtl on pa.id=pdtl.FK_PartyID
            left join TB_ADM_Supplier sup on al.id=sup.FK_Account
            left join TB_ADM_SupplierDTL supDtl on sup.id=supdtl.FK_SupplierID
            where COALESCE(pdtl.Tax2No,supdtl.Tax2No,'')<>''
            and al.id=" + _id ;
            return DbHelper.ExecuteScalar2(sql);
        }
        public static string GenerateQrCode(string sQrCode, string sVNo)
        {
            string sPath = Application.StartupPath + "\\QrCode1";
            if (!Directory.Exists(sPath))
            {
                Directory.CreateDirectory(sPath);
            }
            sPath = sPath + "\\" + sVNo + ".jpg";
            QrCodeEncodingOptions options = new QrCodeEncodingOptions();
            options = new QrCodeEncodingOptions
            {
                DisableECI = true,
                CharacterSet = "UTF-8",
                Width = 250,
                Height = 250,
            };
            var qr = new ZXing.BarcodeWriter();
            qr.Options = options;
            qr.Format = ZXing.BarcodeFormat.QR_CODE;
            var result = new Bitmap(qr.Write(sQrCode));
            result.Save(sPath, ImageFormat.Jpeg);
            
            result.Dispose();
            return sPath;
        }
        public static string getCommissionNameFromId(int _id)
        {
            string sql = "select Name from TB_ADM_CommissionSlabHDR where id=" + _id;
            return DbHelper.ExecuteScalar2(sql);
        }
        public static string getUserNameFromId(int _id)
        {
            string sql = "select UserName from TB_ADM_loginUser where id=" + _id;
            return DbHelper.ExecuteScalar2(sql);
        }
        private static void EnableUserSettings(bool blnEnable)
        {
            blnUsrFloor = blnEnable;
            blnUsrTable = blnEnable;
            blnUsrModifiers = blnEnable;
            blnUsrWaiter = blnEnable;
            blnUsrDeliveryMan = blnEnable;
            blnUsrSalesReport = blnEnable;
           // blnUsrAuditLogReport = blnEnable;
            blnUsrCloseCash = blnEnable;
            blnUsrDining = blnEnable;
            blnUsrTakeAway = blnEnable;
            blnUsrDelivery = blnEnable;
            blnUsrDriveThru = blnEnable;
            blnUsrQuickServe = blnEnable;
            blnUsrKOT = blnEnable;
            blnUsrBooking = blnEnable;
            blnUsrSettings = blnEnable;
            blnUsrTableList = blnEnable;
            blnUsrRateEdit = blnEnable;
            blnUsrDirectBill = blnEnable;
            blnComplimentary = blnEnable;

            blnUsrSaveOrder = blnEnable;
            blnUsrUpdateOrder = blnEnable;
            blnUsrSearchOrder = blnEnable;
            blnUsrPrintOrder = blnEnable;
            blnUsrDeleteOrder = blnEnable;

            blnUsrSaveBill = blnEnable;
            blnUsrUpdateBill = blnEnable;
            blnUsrSearchBill = blnEnable;
            blnUsrPrintBill = blnEnable;
            blnUsrDeleteBill = blnEnable;
            blnUsrPayment = blnEnable;
            blnUsrLockWaiter = !blnEnable;

        }
        public static void initReportFormats()
        {
            ReportAmountFormat = getFormattedStringForReport(Common.iNoofDecimals);
            ReportQtyFormat = getFormattedStringForReport(Common.iNoofDecimalsQty);   
        }
        public static string getFormattedStringForReport(int NoofDecimals)
        {
            string s1 = "0.";
            for (int i = 0; i < NoofDecimals; i++)
            {
                s1 += "0";
            }
            return s1 + ";(" + s1 + ")";
        }
        public static decimal getCFFromProductUnit(int iProductID,int iUnitID,SqlTransaction _trans)
        {
            string sql = "select CF from TB_ADM_ProductUnits where id=" + iUnitID + " and FK_ProductID=" + iProductID;
            return DbHelper.ExecuteScalar2(sql,_trans).ToDecimal();
        }
        public static void LoadUserSetting()
        {
            EnableUserSettings(false);

            if(Common.iCurrentUserID==(int)ENLoginUser.Administrator)
            {
                EnableUserSettings(true);
                return;
            }
             DataTable dtLoginUserSetting = new DataTable();
            string sql = @" select FloorMaster, TableMaster, Modifiers, WaiterMaster, DeliveryMan, SalesReport
        , CloseCash, Dining, TakeAway, Delivery, DriveThru, QuickServe, Booking, Settings, TableList, RateEdit 
            ,SavOrder,UpdateOrder,SearchOrder,PrintOrder,DeleteOrder,SavBill,UpdateBill,SearchBill,PrintBill
            ,DeleteBill,Payment,LockWaiter,KOT,DirectBill,Complimentary
                from TB_RMS_LoginUserSetting where FK_LoginUserID=" + Common.iCurrentUserID;
            dtLoginUserSetting = DbHelper.FillData(sql);
            if(dtLoginUserSetting.Rows.Count>0)
            {
                blnUsrFloor = dtLoginUserSetting.Rows[0]["FloorMaster"].ToString().ToBool();
                blnUsrTable = dtLoginUserSetting.Rows[0]["TableMaster"].ToString().ToBool();
                blnUsrModifiers = dtLoginUserSetting.Rows[0]["Modifiers"].ToString().ToBool();
                blnUsrWaiter = dtLoginUserSetting.Rows[0]["WaiterMaster"].ToString().ToBool();
                blnUsrDeliveryMan = dtLoginUserSetting.Rows[0]["DeliveryMan"].ToString().ToBool();
                blnUsrSalesReport = dtLoginUserSetting.Rows[0]["SalesReport"].ToString().ToBool();
               // blnUsrAuditLogReport = dtLoginUserSetting.Rows[0]["AuditLogReport"].ToString().ToBool();
                blnUsrCloseCash = dtLoginUserSetting.Rows[0]["CloseCash"].ToString().ToBool();
                blnUsrDining = dtLoginUserSetting.Rows[0]["Dining"].ToString().ToBool();
                blnUsrTakeAway = dtLoginUserSetting.Rows[0]["TakeAway"].ToString().ToBool();
                blnUsrDelivery = dtLoginUserSetting.Rows[0]["Delivery"].ToString().ToBool();
                blnUsrDriveThru = dtLoginUserSetting.Rows[0]["DriveThru"].ToString().ToBool();
                blnUsrQuickServe = dtLoginUserSetting.Rows[0]["QuickServe"].ToString().ToBool();
                blnUsrKOT = dtLoginUserSetting.Rows[0]["KOT"].ToString().ToBool();
                blnUsrBooking = dtLoginUserSetting.Rows[0]["Booking"].ToString().ToBool();
                blnUsrSettings = dtLoginUserSetting.Rows[0]["Settings"].ToString().ToBool();
                blnUsrTableList = dtLoginUserSetting.Rows[0]["TableList"].ToString().ToBool();
                blnUsrRateEdit = dtLoginUserSetting.Rows[0]["RateEdit"].ToString().ToBool();

                blnUsrSaveOrder = dtLoginUserSetting.Rows[0]["SavOrder"].ToString().ToBool();
                blnUsrUpdateOrder = dtLoginUserSetting.Rows[0]["UpdateOrder"].ToString().ToBool();
                blnUsrSearchOrder = dtLoginUserSetting.Rows[0]["SearchOrder"].ToString().ToBool();
                blnUsrPrintOrder = dtLoginUserSetting.Rows[0]["PrintOrder"].ToString().ToBool();
                blnUsrDeleteOrder = dtLoginUserSetting.Rows[0]["DeleteOrder"].ToString().ToBool();

                blnUsrSaveBill = dtLoginUserSetting.Rows[0]["SavBill"].ToString().ToBool();
                blnUsrUpdateBill = dtLoginUserSetting.Rows[0]["UpdateBill"].ToString().ToBool();
                blnUsrSearchBill = dtLoginUserSetting.Rows[0]["SearchBill"].ToString().ToBool();
                blnUsrPrintBill = dtLoginUserSetting.Rows[0]["PrintBill"].ToString().ToBool();
                blnUsrDeleteBill = dtLoginUserSetting.Rows[0]["DeleteBill"].ToString().ToBool();
                blnUsrPayment = dtLoginUserSetting.Rows[0]["Payment"].ToString().ToBool();
                blnUsrLockWaiter = dtLoginUserSetting.Rows[0]["LockWaiter"].ToString().ToBool();
                blnUsrDirectBill = dtLoginUserSetting.Rows[0]["DirectBill"].ToString().ToBool();
                blnComplimentary = dtLoginUserSetting.Rows[0]["Complimentary"].ToString().ToBool();

            }
        }
        public static bool isUnderCashInHand(int iAccountID)
        {
            if(entAllCashAccountIDs.Contains(iAccountID))
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public static int? getRateIDFromKotType(int iKottypeID)
        {
            try
            {
                string sql = "select id from TB_ADM_MultiRate where FK_KOTType=" + iKottypeID;
                object objResult = DbHelper.ExecuteScalar(sql);
                if (objResult != null)
                {
                    return objResult.ToString().ToInt32();
                }
                else
                {
                    return null;
                }
            }
            catch(Exception ex)
            {
                throw;
            }
        }
        public static void LoadAllCashAccounts()
        {
            entAllCashAccountIDs = new List<int>();
            using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 0;
                    cmd.CommandText = "sp_GetLedgers";
                    cmd.Connection = conn;
                    SqlParameter _parmGroupID = new SqlParameter("GroupID", SqlDbType.Int);
                    _parmGroupID.Value =(int)ENAccountGroups.CashinHand;
                    cmd.Parameters.Add(_parmGroupID);
                    SqlDataAdapter dad = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    dad.Fill(dt);
                    entAllCashAccountIDs= dt.AsEnumerable().Select(x => x["id"].ToString().ToInt32()).ToList();
                }
                catch(Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        public static void LoadANISettings()
        {
            string sql = "select id,SettingsName,Value from TB_ANI_ANISetings order by id asc ";
            DataTable dtAniSettings = new DataTable();
            dtAniSettings= DbHelper.FillData(sql);
            entAnisettings = dtAniSettings.AsEnumerable().Select(x => new ANISettingClass
            {
                id=x["id"].ToString().ToInt32(),
                SettingsName = x["SettingsName"].ToString(),
                Value=x["Value"].ToString().ToBool()
            }
            ).ToList();
            blnEnableGST = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableGST).SingleOrDefault().Value;
            blnEnableVAT = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableVAT).SingleOrDefault().Value;
            blnEnableTax1 = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableTAX1).SingleOrDefault().Value;
            blnEnableTax2 = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableTAX2).SingleOrDefault().Value;
            blnEnableTax3 = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableTAX3).SingleOrDefault().Value;

            

            blnEnableSpecialDiscount = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableSpecialDiscount).SingleOrDefault().Value;
            blnEnableAddnlDiscount = entAnisettings.Where(x => x.id == (int)ENANISettings.EnableAdditionalDiscount).SingleOrDefault().Value;
            blnFreeQty= entAnisettings.Where(x => x.id == (int)ENANISettings.FreeIssues).SingleOrDefault().Value;
            blnKOTTypeWiseRateSelection= entAnisettings.Where(x => x.id == (int)ENANISettings.KOTTypewiseRateSelection).SingleOrDefault().Value;
            blnQRCodeWhilePrinting = entAnisettings.Where(x => x.id == (int)ENANISettings.GenerateQrCodeWhilePrinting).SingleOrDefault().Value;
            blnSalesManCommission= entAnisettings.Where(x => x.id == (int)ENANISettings.EnableSalesmanCommissionInSales).SingleOrDefault().Value;
            blnSessionManagement = entAnisettings.Where(x => x.id == (int)ENANISettings.SessionManagement).SingleOrDefault().Value;
            blnOpeningCashWhileLogin = entAnisettings.Where(x => x.id == (int)ENANISettings.OpeningCashBalanceWhileLogin).SingleOrDefault().Value;
        }
        public static void SaveGlobalSettings(ENANISettings _enisetting,bool blnValue)
        {
            string sql = "update TB_ANI_ANISetings set Value=" + (blnValue?1:0) + " where id=" + (int)_enisetting;
            DbHelper.ExecuteNonQuery(sql);
        }
        public static void AssignStatus(int iCurrentOrderID,ref TableClass obj)
        {
            string sql = @"select top 1 isnull(BilledStatus,0) as BilledStatus from TB_RMS_KOTHDR hdr
            left join TB_RMS_RMSPayment pay on hdr.id=pay.FK_KOTHDRID
            where hdr.FK_TableID=" + obj.id + " and pay.id is null ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            if (dt.Rows.Count>0)
            {
                obj.BilledStatus = dt.Rows[0]["BilledStatus"].ToString().ToBool();
               
            }
            else
            {
                obj.BilledStatus = false;
                
            }
             sql = @"select top 1 isnull(isHolded,0) as isHolded from TB_RMS_KOTHDR hdr
            where hdr.FK_TableID=" + obj.id ;
            dt = DbHelper.FillData(sql);
            if (dt.Rows.Count > 0)
            {
                obj.isHolded = dt.Rows[0]["isHolded"].ToString().ToBool();

            }
            else
            {
                obj.isHolded = false;

            }

            // ,isnull(isHolded, 0) as isHolded
        }
        public static Int32 getOrderedChairs(int iCurrentOrderID,int iTableID)
        {
            string sql = @"select sum(isnull(hdr.NoofSeats,0)) as UsedChairs from TB_RMS_KOTHDR hdr
            where hdr.FK_TableID=" + iTableID + " and hdr.BilledStatus=0 and hdr.id<>" + iCurrentOrderID;
            object objRes= DbHelper.ExecuteScalar(sql);
            if (objRes != null)
            {
                return objRes.ToString().ToInt32();
            }
            else
            {
                return 0;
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
                    RoundedValue = Math.Round(_value, NumberOfDecimals);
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
        public static byte[] imageToByteArray(System.Drawing.Image imageIn)
        {
            using (Bitmap bmp = new Bitmap(imageIn))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    return ms.ToArray();
                }
            }
        }
        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null) { return null; }
            Image returnImage;
            using (MemoryStream ms = new MemoryStream(byteArrayIn))
            {
                
                returnImage = Image.FromStream(ms);
            }
            return returnImage;
        }
        public static string getPDescFromProduct(int iProductID)
        {
            string sql = "select Description from TB_ADM_Product where id=" + iProductID;
            return DbHelper.ExecuteScalar2(sql);
        }
        public static GroupPrinterMapp getPrinterNameAndGroupFromProductID(int iProductID)
        {
            GroupPrinterMapp mapp = new GroupPrinterMapp();
            mapp.PrinterName = "";
            mapp.GroupName = "";
            if (Common.entGroupPrinterMapping.ContainsKey(iProductID))
            {
               mapp  = Common.entGroupPrinterMapping[iProductID];
                return mapp;
            }
            else
            {
                return mapp;
            }
            
        }
        public static string getBranchNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_Branch where id=" + _id);
        }
        public static string getTableNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_RMS_Table where id=" + _id);
        }
        public static string getFinancialPeriodNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_FinanPeriod where id=" + _id);
        }
        public static string getfloorNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_RMS_Floor where id=" + _id);
        }
        public static string getWaiterFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_Employee where id=" + _id);
        }
        public static string getUnitNameFromID(int _unitid,int _ipcode)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_Productunits where FK_ProductID=" + _ipcode + " and id=" + _unitid);
        }
        public static string getEmployeeNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_Employee where id=" + _id);
        }
        public static string getLedgerNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select LedgerName from TB_ANI_AccountLedger WHERE id=" + _id);
        }
        public static string getSequenceNoBundle(int iTransactionID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo, int iFinancialPeriodID,SqlTransaction _trans)
        {
            try
            {
                DataTable dtSeq = new DataTable();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFinancialPeriodID);
                SqlParameter paramLocationID = new SqlParameter("LocationID", Common.iCurrentBranchID);
                using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = _trans.Connection;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.Transaction = _trans;
                        cmd.CommandText = "sp_GetSequenceNumber";
                        cmd.Parameters.Add(paramTransactionTypeID);
                        cmd.Parameters.Add(paramSalesOrPurchaseTypeID);
                        cmd.Parameters.Add(paramDepoID);
                        cmd.Parameters.Add(paramInputVNo);
                        cmd.Parameters.Add(paramFiscalPeriodID);
                        cmd.Parameters.Add(paramLocationID);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtSeq);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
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
                throw ex;
            }
        }
        public static string getSequenceNo(int iTransactionID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo, int iFinancialPeriodID)
        {
            try
            {
                DataTable dtSeq = new DataTable();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", iFinancialPeriodID);
                SqlParameter paramLocationID = new SqlParameter("LocationID", Common.iCurrentBranchID);
                using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "sp_GetSequenceNumber";
                        cmd.Parameters.Add(paramTransactionTypeID);
                        cmd.Parameters.Add(paramSalesOrPurchaseTypeID);
                        cmd.Parameters.Add(paramDepoID);
                        cmd.Parameters.Add(paramInputVNo);
                        cmd.Parameters.Add(paramFiscalPeriodID);
                        cmd.Parameters.Add(paramLocationID);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtSeq);
                    }
                    catch(Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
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
                throw ex;
            }
        }
        public static string getSequenceNo(int iTransactionID, int SalesOrPurchaseTypeID, int DepoID, string sInputVoucherNo)
        {
            try
            {
                DataTable dtSeq = new DataTable();
                SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", iTransactionID);
                SqlParameter paramSalesOrPurchaseTypeID = new SqlParameter("SalesorPurchaseTypeID", SalesOrPurchaseTypeID);
                SqlParameter paramDepoID = new SqlParameter("DepoID", DepoID);
                SqlParameter paramInputVNo = new SqlParameter("InputVNo", sInputVoucherNo);
                SqlParameter paramFiscalPeriodID = new SqlParameter("FiscalPeriodID", -1);
                SqlParameter paramLocationID = new SqlParameter("LocationID", Common.iCurrentBranchID);
                using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                {
                    conn.Open();
                    try
                    {
                        SqlCommand cmd = new SqlCommand();
                        cmd.Connection = conn;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.CommandText = "sp_GetSequenceNumber";
                        cmd.Parameters.Add(paramTransactionTypeID);
                        cmd.Parameters.Add(paramSalesOrPurchaseTypeID);
                        cmd.Parameters.Add(paramDepoID);
                        cmd.Parameters.Add(paramInputVNo);
                        cmd.Parameters.Add(paramFiscalPeriodID);
                        cmd.Parameters.Add(paramLocationID);
                        SqlDataAdapter dad = new SqlDataAdapter(cmd);
                        dad.Fill(dtSeq);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                    finally
                    {
                        conn.Close();
                    }
                }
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
                throw ex;
            }
        }
        public static string getMasterValueNameFromID(int _id)
        {
            return DbHelper.ExecuteScalar2("select Name from TB_ADM_MasterValue where id=" + _id);
        }
        public static OEM ReadOEMData()
        {
            string sFileName = Application.StartupPath +  @"\\OEMData.dll";
            if (!File.Exists(sFileName))
            {

                MessageBox.Show("Sensitive file missing!");
                return null;
            }
            XmlSerializer serializer = new XmlSerializer(typeof(OEM));
            serializer.UnknownNode += new XmlNodeEventHandler(serializer_UnknownNode);
            serializer.UnknownAttribute += new XmlAttributeEventHandler(serializer_UnknownAttribute);
            // Declare an object variable of the type to be deserialized.
            OEM _oem;
            // A FileStream is needed to read the XML document.
            using (FileStream fs = new FileStream(sFileName, FileMode.Open))
            {
                /* Use the Deserialize method to restore the object's state with
                data from the XML document. */
                _oem = (OEM)serializer.Deserialize(fs);
                fs.Close();
            }
            return _oem;
        }

        static void serializer_UnknownAttribute(object sender, XmlAttributeEventArgs e)
        {

        }

        static void serializer_UnknownNode(object sender, XmlNodeEventArgs e)
        {

        }
        #endregion
    }
}
