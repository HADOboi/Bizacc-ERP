using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using System.Data.Entity;
using System.Data.Objects;
using System.Data.Objects.DataClasses;

namespace atACC.CommonExtensions
{
  public static  class StringExtentionControl
    {

	  public static void DetachAllEntities(this atACCContextEntities db)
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
      public static T Cast<T>(this Object obj, T typeHolder)
      {
          return (T)obj;
      }
      public static bool toBool(this Boolean? obj)
      { 
          try
          {
              return Convert.ToBoolean(obj);
          }
          catch (Exception)
          {
              return false;
          }
      }
      public static bool ToBool(this String obj)
      {
          try
          {
              return Convert.ToBoolean(obj);
          }
          catch (Exception)
          {
              return false;
          }
      }
      public static Int32 ToInt32(this String obj)
      {
          try
          {
			  if(obj == null || obj.Trim() == "")
				  return 0;
			  else
				return Convert.ToInt32(obj);
          }
          catch(Exception)
          {
              return 0;
          }
      }
      public static Int16 ToInt16(this String obj)
      {
          try
          {
			  if(obj == null || obj.Trim() == "")
				  return 0;
			  else
				  return Convert.ToInt16(obj);
          }
          catch (Exception)
          {
              return 0;
          }
      }
      public static Decimal ToDecimal(this String obj)
      {
          try
          {
			  Decimal dcm = 0;
			  if(Decimal.TryParse(obj, out dcm))
				  return dcm;
			  else
				  return 0;
          }
          catch (Exception)
          {
              return 0;
          }
      }
      public static double ToDouble(this Decimal? obj)
      {
              return Convert.ToDouble(obj);
      }
      public static string RoundFormatted(this decimal? obj, string Format)
      {
          if (obj == null) { return (0).ToString(Format); }
          return GlobalFunctions2.getFormattedValue(Format, obj.ToDecimal());
      }
        public static decimal ToRound(this decimal? obj)
        {
            if (obj == null) { return 0; }
            return Math.Round(obj.Value, GlobalFunctions2.iRoundDecimals, MidpointRounding.AwayFromZero);
        }
        public static decimal ToRoundNo(this decimal? obj)
        {
            if (obj == null) { return 0; }
            return Math.Round(obj.Value, GlobalFunctions2.CompanyNoofDecimals, MidpointRounding.AwayFromZero);
        }
        public static Double ToDouble(this String obj)
      {
          try
          {
              if (obj == null || obj.Trim() == "")
                  return 0;
              else
                  return Convert.ToDouble(obj);
          }
          catch (Exception)
          {
              return 0;
          }
      }
      public static DateTime toDateTime(this String Obj)
      {
          try
          {
              return Convert.ToDateTime(Obj);
          }
          catch (Exception ex)
          {
              throw ex;
          }
      }
      public static DateTime ToDateTime(this DateTime? Obj)
      {
          if (Obj == null) { return DateTime.Now; }
          return (DateTime)Obj;
      }
      public static bool isNumeric(this Object Expression)
      {
          double retNum;
          bool isNum = Double.TryParse(Convert.ToString(Expression), System.Globalization.NumberStyles.Any, System.Globalization.NumberFormatInfo.InvariantInfo, out retNum);
          return isNum;
      }
	  /// <summary>
	  /// Used To Convert Any Object To String Even Null
	  /// </summary>
	  /// <param name="_obj"></param>
	  /// <returns></returns>
	  public static string ToString2(this Object _obj)
	  {
		
			  if ( _obj != null )
			  {
				  return _obj.ToString();
			  }
			  else
			  {
				  return "";
			  }
		
	  }
	  public static Int32 ToInt32(this Object _obj)
	  {

		  if(_obj != null)
		  {
			  return _obj.ToString().ToInt32();
		  }
		  else
		  {
			  return 0;
		  }

	  }
        public static Int64 ToInt64(this Object _obj)
        {
            try
            {
                if (_obj != null)
                {
                    return Convert.ToInt64(_obj.ToString());
                }
                else
                {
                    return 0;
                }
            }
            catch { return 0; }

        }
        public static int toInt32(this int? _obj)
      {
          if (_obj != null)
          {
              return Convert.ToInt32(_obj);
          }
          else
          {
              return 0;
          }

      }
      public static List<ProductRates> FilterByProduct(this List<ProductRates> _productRates, int _ProductID)
      {
          return _productRates.Where(x => x.FK_ProductID == _ProductID).OrderByDescending(x => x.id).ToList();
      }
      public static List<ProductRates> FilterByBatch(this List<ProductRates> _productRates, int? _BatchID)
      {
          return _productRates.Where(x => x.FK_BatchID == _BatchID).OrderByDescending(x => x.id).ToList();
      }
      public static List<ProductRates> FilterByUnit(this List<ProductRates> _productRates, int? _UnitID)
      {
          return _productRates.Where(x => x.FK_UnitID == _UnitID).OrderByDescending(x => x.id).ToList();
      }
      public static List<ProductRates> FilterByMultiRate(this List<ProductRates> _productRates, int? _MultiRateID)
      {
          return _productRates.Where(x => x.FK_RateID == _MultiRateID).OrderByDescending(x => x.id).ToList();
      }
      public static Decimal ToDecimal(this decimal? obj)
      {
          return Convert.ToDecimal(obj);
      }
      public static Decimal ToDecimal(this double obj)
      {
          return Convert.ToDecimal(obj);
      }
      public static Decimal Round(this decimal? obj, int NoofDecimals)
      {
          return Math.Round(obj.ToDecimal(), NoofDecimals);
      }
      public static string ToString(this decimal? obj,string sFormat)
      {
          return (obj.ToDecimal()).ToString(sFormat);
      }
	  /// <summary>
	  /// if Inventory receipt transaction return 1 else return -1
	  /// </summary>
	  /// <param name="enm"></param>
	  /// <returns></returns>
      public static int ToInOrOut(this ENMVMTTransactionType enm)
      {
          return (enm == ENMVMTTransactionType.Purchase || enm == ENMVMTTransactionType.OpeningStock 
			  || enm == ENMVMTTransactionType.MaterialReceipt || enm == ENMVMTTransactionType.SalesReturn
			  || enm == ENMVMTTransactionType.Excess || enm == ENMVMTTransactionType.StockReceive
			  || enm == ENMVMTTransactionType.BundlingHDR || enm == ENMVMTTransactionType.UnBundlingDTL
			  || enm == ENMVMTTransactionType.ProductOpeningStock || enm == ENMVMTTransactionType.ProductionReceiptProduct) ? 1 : -1;
      }
	  /// <summary>
	  /// If rate is purchase rate retrun true else return false
	  /// </summary>
	  /// <param name="enm"></param>
	  /// <returns></returns>
	  public static bool IsPurchaseRateTransaction(this ENMVMTTransactionType enm)
	  {
		  return (enm == ENMVMTTransactionType.Purchase || enm == ENMVMTTransactionType.PurchaseReturn
			  || enm == ENMVMTTransactionType.PurchaseOrder || enm == ENMVMTTransactionType.PurchaseEstimation
			  || enm == ENMVMTTransactionType.OpeningStock || enm == ENMVMTTransactionType.ProductOpeningStock
			  || enm == ENMVMTTransactionType.MaterialReceipt || enm == ENMVMTTransactionType.Shortage
			  || enm == ENMVMTTransactionType.Excess || enm == ENMVMTTransactionType.Damage
			  || enm == ENMVMTTransactionType.StockTransfer || enm == ENMVMTTransactionType.StockReceive
			  || enm == ENMVMTTransactionType.BundlingDTL || enm == ENMVMTTransactionType.UnBundlingDTL
			  || enm == ENMVMTTransactionType.ServicePurchaseInvoice || enm == ENMVMTTransactionType.ServicePurchaseOrder
			  );
	  }
	  public static bool IsSalesRateTransaction(this ENMVMTTransactionType enm)
	  {
		  return !enm.IsPurchaseRateTransaction();
	  }
	  public static bool IsNumericKey(this System.Windows.Forms.KeyEventArgs key)
	  {
		  switch(key.KeyCode)
		  {			  
			  case System.Windows.Forms.Keys.Back:
			  case System.Windows.Forms.Keys.Delete:
			  case System.Windows.Forms.Keys.OemMinus:
			  case System.Windows.Forms.Keys.D0:
			  case System.Windows.Forms.Keys.D1:
			  case System.Windows.Forms.Keys.D2:
			  case System.Windows.Forms.Keys.D3:
			  case System.Windows.Forms.Keys.D4:
			  case System.Windows.Forms.Keys.D5:
			  case System.Windows.Forms.Keys.D6:
			  case System.Windows.Forms.Keys.D7:
			  case System.Windows.Forms.Keys.D8:
			  case System.Windows.Forms.Keys.D9:
			  case System.Windows.Forms.Keys.NumPad0:
			  case System.Windows.Forms.Keys.NumPad1:
			  case System.Windows.Forms.Keys.NumPad2:
			  case System.Windows.Forms.Keys.NumPad3:
			  case System.Windows.Forms.Keys.NumPad4:
			  case System.Windows.Forms.Keys.NumPad5:
			  case System.Windows.Forms.Keys.NumPad6:
			  case System.Windows.Forms.Keys.NumPad7:
			  case System.Windows.Forms.Keys.NumPad8:
			  case System.Windows.Forms.Keys.NumPad9:
				  return true;
			  
			  default:
				  return false;
		  }
	  }
	  public static void CopyTo(this object source, object target, bool CopyID = false)
	  {
		  if(source == null || target == null)
			  target = null;
		  else
              GlobalFunctions2.CopyData(source, target, CopyID);
	  }
        public static void CopyValues(this object target, object source,  bool CopyID = false)
        {
            if (source == null || target == null)
                target = null;
            else
                GlobalFunctions2.CopyData(source, target, CopyID);
        }
        public static bool IsNotValidSearchChar(this char c)
        {            
            if (c == (char)System.Windows.Forms.Keys.Escape) { return true; }

            return false;
        }
        public static string ToXStr(this string str)
        {
            return str.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
        }
    }
    
}
