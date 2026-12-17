using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using atACCORM;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace atACC.CommonExtensions
{
    public static class GlobalFunctions2
    {
        #region Private Variables
        private static string _CompanyName;
        private static string _CompanyAddress;
        private static string _LoginUser;
        private static string _LoginLocation;
        #endregion
        public static bool blnVAT = false;
        public static bool blnGST = false;
        public static bool blnExiseDuty = false;
        public static bool blnAddnlTax = false;
        public static bool blnTax1 = false;
        public static bool blnTax2 = false;
        public static bool blnTax3 = false;
        public static string Tax1Caption { get; set; }
        public static string Tax2Caption { get; set; }
        public static string Tax3Caption { get; set; }
        public static bool blnKeralaFloodCess = false;
        public static bool blnShowHandwritingonDoubletap = false;
        public static bool blnUnitWiseRate = false;
        public static int CompanyNoofDecimals;
        public static int CompanyNoofDecimalsQty;
        public static byte iRoundDecimals;
        public static bool blnShowPurchaseRateWhileSelling = false;
        public static bool blnUsrHidePurchaseRateWhileSelling;
        public static bool blnDepoWiseStockLevel = false;
        public static int CurrentFiscalPeriodID;
        public static string NmChar = "N";
        public static int iSearchLimit;
        public static bool blnUnit;
        public static string LanguageCulture { get; set; }
        public static bool blnShowKeyboardonDoubletap = false;
        public static bool blnFilterBranchInMasters = false;
        public static List<int> entCurrentLocations;
        public static bool blnShowKeyboardOnTouching = false;
        public static bool blnQuickVoucherReview;
        public static bool blnAutoPopupComboSearchWindow = false;
        public static bool blnPartiesInPurchase = false;
        public static bool blnSuppliersInSales = false;
        public static FinanPeriod financialPeriod;
        public static int LoginLocationID { get; set; }
        public static int CurrentCalendar { get; set; }
        public static int LoginUserID { get; set; }
        public static List<MenuAccessRights> entMenuAccessRights;
        public static bool blnConformWindowClose = false;
        public static bool blnConformBeforeClear = false;
        public static bool blnAddnlRoundoffAsDiscount = false;
        public static FinanPeriod entFinanPeriod;
        public static DateTime FYMinDate { get; set; }
        public static bool blnManpowerSupplyManagement = false;
        public static void RoundCorner(this System.Windows.Forms.Control ctrl, int CornerRadius)
        {
            Rectangle Bounds = new Rectangle(0, 0, ctrl.Width, ctrl.Height);
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(Bounds.X, Bounds.Y, CornerRadius, CornerRadius, 180, 90);
            path.AddArc(Bounds.X + Bounds.Width - CornerRadius, Bounds.Y, CornerRadius, CornerRadius, 270, 90);
            path.AddArc(Bounds.X + Bounds.Width - CornerRadius, Bounds.Y + Bounds.Height - CornerRadius, CornerRadius, CornerRadius, 0, 90);
            path.AddArc(Bounds.X, Bounds.Y + Bounds.Height - CornerRadius, CornerRadius, CornerRadius, 90, 90);
            path.CloseAllFigures();
            ctrl.Region = new Region(path);
        }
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
        public static bool boolSubScriptionExpired;
        public static List<MenuDetail> entMenuDetails;
        public static bool blnAdminVerificationBeforeDeleting = false;
        public static bool blnLoginUserWiseProductGroup;
        public static bool blnLoginUserWiseAccountGroup;
        public static bool blnIsAdmin = false;
        public static bool blnLockBranch = false;
        public static bool blnShowPrintDialog = false;
        public static string ReportAmountFormat;
        public static string ReportQtyFormat;
        public static List<ANISeting> ANISettings;
        public static string sCompanyEmail { get; set; }
        public static OEM _oemData { get; set; }




        public static Icon ToIcon(this Image img)
        {
            Icon icon;
            using (var msImg = new MemoryStream())
            using (var msIco = new MemoryStream())
            {
                img.Save(msImg, ImageFormat.Png);
                using (var bw = new BinaryWriter(msIco))
                {
                    bw.Write((short)0);           //0-1 reserved
                    bw.Write((short)1);           //2-3 image type, 1 = icon, 2 = cursor
                    bw.Write((short)1);           //4-5 number of images
                    bw.Write((byte)img.Width);         //6 image width
                    bw.Write((byte)img.Height);         //7 image height
                    bw.Write((byte)0);            //8 number of colors
                    bw.Write((byte)0);            //9 reserved
                    bw.Write((short)0);           //10-11 color planes
                    bw.Write((short)32);          //12-13 bits per pixel
                    bw.Write((int)msImg.Length);  //14-17 size of image data
                    bw.Write(22);                 //18-21 offset of image data
                    bw.Write(msImg.ToArray());    // write image data
                    bw.Flush();
                    bw.Seek(0, SeekOrigin.Begin);
                    icon = new Icon(msIco);
                }
            }
            return icon;
        }
        public static bool GetANISettings(int SettingsID)
        {
            return ANISettings.Where(x => x.id == SettingsID).Select(x => x.Value).SingleOrDefault().Value;
        }
        public static void ApplySecurity(ref atACCContextEntities db)
        {
            //int iUserID = GlobalFunctions2.LoginUserID.ToString2().ToInt32();
            //LoginUser Loginuser = db.LoginUsers.Where(x => x.id == iUserID).SingleOrDefault();
            //entMenuAccessRights = db.MenuAccessRights.Where(x => x.FK_UserID == iUserID).ToList();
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
            try
            {
                if (byteArrayIn == null) { return null; }
                MemoryStream ms = new MemoryStream(byteArrayIn);
                Image returnImage = Image.FromStream(ms);
                return returnImage;
            }
            catch (Exception)
            {
                return null;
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
                    RoundedValue = Math.Round(_value, NumberOfDecimals, MidpointRounding.AwayFromZero);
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
        public static void CopyData(Object source, Object target, bool CopyID = false)
        {
            Type sourceType = source.GetType();
            Type targetType = target.GetType();
            PropertyInfo[] srcProps = sourceType.GetProperties();
            foreach (PropertyInfo srcProp in srcProps)
            {
                PropertyInfo targetProperty = targetType.GetProperty(srcProp.Name);
                if (!isValidDataType(srcProp.PropertyType.ToString()))
                {
                    continue;
                }
                if (srcProp.Name == "id" && CopyID == false)
                {
                    continue;
                }
                if (!srcProp.CanRead)
                {
                    continue;
                }

                if (targetProperty == null)
                {
                    continue;
                }
                if (!targetProperty.CanWrite)
                {
                    continue;
                }
                if (targetProperty.GetSetMethod(true) != null && targetProperty.GetSetMethod(true).IsPrivate)
                {
                    continue;
                }
                if ((targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) != 0)
                {
                    continue;
                }
                if (!targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType))
                {
                    continue;
                }
                // Passed all tests, lets set the value
                try
                {

                    targetProperty.SetValue(target, srcProp.GetValue(source, null), null);
                }
                catch (Exception) { }
            }

        }
        private static bool isValidDataType(string dataType)
        {
            bool isValid = false;
            switch (dataType)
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
        public static decimal getAccountBalance(int AccountID, DateTime dtAsonDate, bool IncludeAsonDate)
        {
            atACCContextEntities db = atContext.CreateContext();
            decimal dcmBalance = 0;
            if (IncludeAsonDate)
            {
                dcmBalance = (from hdr in db.VoucherHDRs
                              join dtl in db.VoucherDTLs on hdr.id equals dtl.FK_VoucherHDRID
                              where EntityFunctions.TruncateTime(hdr.VoucherDate) <= dtAsonDate.Date
                              && dtl.FK_AccountID == AccountID
                              select dtl).Sum(x => x.HomeCurrencyAmount).ToDecimal();
            }
            else
            {
                dcmBalance = (from hdr in db.VoucherHDRs
                              join dtl in db.VoucherDTLs on hdr.id equals dtl.FK_VoucherHDRID
                              where EntityFunctions.TruncateTime(hdr.VoucherDate) < dtAsonDate.Date
                              && dtl.FK_AccountID == AccountID
                              select dtl).Sum(x => x.HomeCurrencyAmount).ToDecimal();
            }

            return dcmBalance;
        }
        public static decimal getAccountBalance(int AccountID, DateTime dtFromDate, DateTime dtToDate)
        {
            decimal dcmBalance = 0;
            atACCContextEntities db = atContext.CreateContext();
            dcmBalance = (from hdr in db.VoucherHDRs
                          join dtl in db.VoucherDTLs on hdr.id equals dtl.FK_VoucherHDRID
                          where EntityFunctions.TruncateTime(hdr.VoucherDate) >= dtFromDate.Date
                          && EntityFunctions.TruncateTime(hdr.VoucherDate) <= dtToDate.Date
                           && dtl.FK_AccountID == AccountID
                          select dtl).Sum(x => x.HomeCurrencyAmount).ToDecimal();
            return dcmBalance;
        }
        public static decimal getAccountBalance(int AccountID)
        {
            string sql = @"select sum(isnull(dtl.HomeCurrencyAmount,0)) from TB_ANI_VoucherHDR hdr
				inner join TB_ANI_VoucherDTL dtl on hdr.id = dtl.FK_VoucherHDRID
				where dtl.FK_AccountID = '" + AccountID + "' ";
            SqlHelper _sqlhelper = new SqlHelper();
            string sResult = _sqlhelper.ExecuteScalar(sql);
            return sResult.ToDecimal();
        }
        public static decimal getAccountBalance(int AccountID, int VoucherHdrIDExclude)
        {
            atACCContextEntities db = atContext.CreateContext();
            return db.VoucherDTLs.Where(x => x.FK_AccountID == AccountID && x.FK_VoucherHDRID != VoucherHdrIDExclude).Sum(x => x.HomeCurrencyAmount).ToDecimal();
        }
        public static decimal GetLastSalesRate(atACCContextEntities db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProductID", iProductID));
            sqlParameters.Add(new SqlParameter("BatchID", (iBatchID ?? 0)));
            sqlParameters.Add(new SqlParameter("RateID", (iRateID ?? 0)));
            sqlParameters.Add(new SqlParameter("UnitID", (iUnitID ?? 0)));
            sqlParameters.Add(new SqlParameter("UnitwiseRate", (blnUnitWiseRate ? 1 : 0)));
            sqlParameters.Add(new SqlParameter("UserType1", (sUserType1 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType2", (sUserType2 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType3", (sUserType3 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType4", (sUserType4 ?? "")));
            DataSet ds = sqlh.ExecuteProcedure("SP_GetLastSalesRate", sqlParameters);

            if (ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0].Rows[0][0].ToString().ToDecimal();
            else
                return 0;
        }
        public static decimal GetLastPurchaseRate(atACCContextEntities db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
        {
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("ProductID", iProductID));
            sqlParameters.Add(new SqlParameter("BatchID", (iBatchID ?? 0)));
            sqlParameters.Add(new SqlParameter("RateID", (iRateID ?? 0)));
            sqlParameters.Add(new SqlParameter("UnitID", (iUnitID ?? 0)));
            sqlParameters.Add(new SqlParameter("UnitwiseRate", (blnUnitWiseRate ? 1 : 0)));
            sqlParameters.Add(new SqlParameter("UserType1", (sUserType1 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType2", (sUserType2 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType3", (sUserType3 ?? "")));
            sqlParameters.Add(new SqlParameter("UserType4", (sUserType4 ?? "")));
            DataSet ds = sqlh.ExecuteProcedure("SP_GetLastPurchaseRate", sqlParameters);

            if (ds.Tables[0].Rows.Count > 0)
                return ds.Tables[0].Rows[0][0].ToString().ToDecimal();
            else
                return 0;
        }
        public static decimal GetPurchaseRateFromDTLID(int iDtlID)
        {
            SqlHelper sqlh = new SqlHelper();
            return sqlh.ExecuteScalar(@"select Rate / ISNULL(PU.cf,1) 
                                        from TB_ANI_PurchaseDTL PD 
                                        Left Join TB_ADM_ProductUnits PU on PD.FK_UnitID = PU.id 
                                        where PD.id = " + iDtlID).ToDecimal();
        }
    }
}
