using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Windows.Forms;
using atACCFramework;
using atACCFramework.BaseClasses;
using System.Data;
using System.Data.SqlClient;
using atACC.CommonMessages;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using atACCFramework.Common;
using System.Globalization;

namespace atACC.Common
{
	public class ANIHelper
	{
		#region Inventory Related
		public List<ProductRates> SelectRateFromProduct(int? _productid, int? _batchid, int? _rateid, int? _unitid)
		{
			atACCContextEntities db = atContext.CreateContext();
			return db.ProductRates.Where(x => x.FK_ProductID == _productid && x.isDefault == true &&
				(_batchid == null ? x.FK_BatchID == null : x.FK_BatchID == _batchid) &&
			(_rateid == null ? x.FK_RateID == null : x.FK_RateID == _rateid) &&
			(_unitid == null ? x.FK_UnitID == null : x.FK_UnitID == _unitid)
			)
			.ToList().OrderByDescending(x => x.CreatedDate).ToList();
		}
		private DataSet GetRateFromProductProcedure(IInventoryDTL2 invtDTL, atACCContextEntities db, ENMVMTTransactionType transType,bool blnFinalRateBilling, int? iPartyID)
		{
			int? iProductID = invtDTL.FK_ProductID;
			int? iBatchID = invtDTL.FK_BatchID;
			int? iRateID = invtDTL.FK_RateID;
			int? iUnitID = invtDTL.FK_UnitID;
			string sUserType1 = invtDTL.UserType1;
			string sUserType2 = invtDTL.UserType2;
			string sUserType3 = invtDTL.UserType3;
			string sUserType4 = invtDTL.UserType4;

			DataSet dsResult = new DataSet();
			SqlHelper sqlHelper = new SqlHelper();
			sqlHelper.SqlParameters = new List<SqlParameter>();
			SqlParameter parProductID = new SqlParameter("ProductID", SqlDbType.Int); parProductID.Value = iProductID;
			SqlParameter parBatchID = new SqlParameter("BatchID", SqlDbType.Int); parBatchID.Value = iBatchID;
			SqlParameter parRateID = new SqlParameter("RateID", SqlDbType.Int); parRateID.Value = iRateID;
			SqlParameter parUnitID = new SqlParameter("UnitID", SqlDbType.Int); parUnitID.Value = iUnitID;
			SqlParameter parUserType1 = new SqlParameter("UserType1", SqlDbType.NVarChar); parUserType1.Value = sUserType1;
			SqlParameter parUserType2 = new SqlParameter("UserType2", SqlDbType.NVarChar); parUserType2.Value = sUserType2;
			SqlParameter parUserType3 = new SqlParameter("UserType3", SqlDbType.NVarChar); parUserType3.Value = sUserType3;
			SqlParameter parUserType4 = new SqlParameter("UserType4", SqlDbType.NVarChar); parUserType4.Value = sUserType4;
			SqlParameter parRateSelection = new SqlParameter("RateSelection", SqlDbType.Int);
			SqlParameter parTransType = new SqlParameter("TransactionType", SqlDbType.Int); parTransType.Value = (int)transType;
			parRateSelection.Value = GlobalFunctions.iMVRateSelection;
			SqlParameter parboolUnitWiseRate = new SqlParameter("boolUnitWiseRate", SqlDbType.SmallInt);
			parboolUnitWiseRate.Value = GlobalFunctions.blnUnitWiseRate ? 1 : 0;
			SqlParameter parFinalRateBilling = new SqlParameter("FinalRateBilling", SqlDbType.SmallInt);
			parFinalRateBilling.Value = blnFinalRateBilling;
			SqlParameter parPartyID = new SqlParameter("PartyID", SqlDbType.Int);
			parPartyID.Value = iPartyID==null?0:iPartyID;
			sqlHelper.SqlParameters.Add(parProductID); sqlHelper.SqlParameters.Add(parBatchID);
			sqlHelper.SqlParameters.Add(parRateID); sqlHelper.SqlParameters.Add(parUnitID);
			sqlHelper.SqlParameters.Add(parUserType1); sqlHelper.SqlParameters.Add(parUserType2);
			sqlHelper.SqlParameters.Add(parUserType3); sqlHelper.SqlParameters.Add(parUserType4);
			sqlHelper.SqlParameters.Add(parRateSelection); sqlHelper.SqlParameters.Add(parboolUnitWiseRate);
			sqlHelper.SqlParameters.Add(parFinalRateBilling);
			sqlHelper.SqlParameters.Add(parTransType);
			sqlHelper.SqlParameters.Add(parPartyID);
			sqlHelper.SPName = "sp_SelectRateFromProduct";
			dsResult = sqlHelper.ExecuteProcedure();
			return dsResult;
		}
		public decimal? SelectRateFromProduct(IInventoryDTL2 invtDTL, atACCContextEntities db, ENMVMTTransactionType transType,int? iPartyID)
		{
			
			decimal? Result = 0;
			DataSet dsResult = new DataSet();
			dsResult = GetRateFromProductProcedure(invtDTL, db, transType, GlobalFunctions.blnFinalRateBilling,iPartyID);
			if (dsResult.Tables[0].Rows.Count > 0)
			{
				DataRow drow = dsResult.Tables[0].Rows[0];
				//Result = transType == ENMVMTTransactionType.Purchase ? drow["PurchaseRate"].ToString().ToDecimal() : drow["SalesRate"].ToString().ToDecimal();
                if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.PurchaseReturn
                    || transType == ENMVMTTransactionType.PurchaseOrder || transType == ENMVMTTransactionType.PurchaseEstimation
                    || transType == ENMVMTTransactionType.MaterialReceipt || transType == ENMVMTTransactionType.OpeningStock
                    || transType == ENMVMTTransactionType.Excess || transType == ENMVMTTransactionType.Shortage 
                    || transType == ENMVMTTransactionType.Damage || transType == ENMVMTTransactionType.StockTransfer
                    || transType == ENMVMTTransactionType.StockReceive || transType == ENMVMTTransactionType.MaterialIssue)
                {
                    Result = drow["PurchaseRate"].ToString().ToDecimal();
                }
                else if (transType == ENMVMTTransactionType.Sales || transType == ENMVMTTransactionType.SalesReturn
                    || transType == ENMVMTTransactionType.SalesOrder || transType == ENMVMTTransactionType.SalesEstimation
                    || transType == ENMVMTTransactionType.CounterSales || transType == ENMVMTTransactionType.FloorSales
                    || transType == ENMVMTTransactionType.POS || transType == ENMVMTTransactionType.DeliveryNote)
                {
                    Result = drow["SalesRate"].ToString().ToDecimal();
                }
			}
			else 
			{
				if (GlobalFunctions.blnFinalRateBilling)
				{
					dsResult = new DataSet();
					dsResult = GetRateFromProductProcedure(invtDTL, db, transType, false,iPartyID);
					if (dsResult.Tables[0].Rows.Count > 0)
					{
						DataRow drow = dsResult.Tables[0].Rows[0];
						//Result = transType == ENMVMTTransactionType.Purchase ? drow["PurchaseRate"].ToString().ToDecimal() : drow["SalesRate"].ToString().ToDecimal();
						if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.PurchaseReturn
							|| transType == ENMVMTTransactionType.PurchaseOrder || transType == ENMVMTTransactionType.PurchaseEstimation
							|| transType == ENMVMTTransactionType.MaterialReceipt || transType == ENMVMTTransactionType.OpeningStock
							|| transType == ENMVMTTransactionType.Excess || transType == ENMVMTTransactionType.Shortage
							|| transType == ENMVMTTransactionType.Damage || transType == ENMVMTTransactionType.StockTransfer
							|| transType == ENMVMTTransactionType.StockReceive)
						{
							Result = drow["PurchaseRate"].ToString().ToDecimal();
						}
						else if (transType == ENMVMTTransactionType.Sales || transType == ENMVMTTransactionType.SalesReturn
							|| transType == ENMVMTTransactionType.SalesOrder || transType == ENMVMTTransactionType.SalesEstimation
							|| transType == ENMVMTTransactionType.CounterSales || transType == ENMVMTTransactionType.FloorSales
							|| transType == ENMVMTTransactionType.POS || transType == ENMVMTTransactionType.DeliveryNote)
						{
							Result = drow["SalesRate"].ToString().ToDecimal();
						}
					}
					else
					{
						Result = 0;
					}

				}
				else
				{
					Result = 0;
				}
			}
			return Result;
		}
		public decimal GetInclusiveRateFromRate(int iProductID, decimal dcRate)
        {
			using(atACCContextEntities db = atContext.CreateContext())
            {
				decimal? dcVatRate = (from ps in db.ProductSlabs
									  join s in db.Slabs on ps.FK_SlabID equals s.id
									  where s.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT
									  && ps.FK_MasterValueSlabTypeID == (int)ENMVMTSlabType.VAT
									  && ps.FK_MasterValueTransactionType == (int)ENMVMTTransactionType.Sales
									  && ps.FK_ProductID == iProductID
									  select s.Value).FirstOrDefault();
				return dcRate * (100 + dcVatRate.ToDecimal()) / 100;

			}
        }
        public string GetSanctioningStatusName(ENSanctioningStatus en)
        {
            switch (en)
            {
                case ENSanctioningStatus.Pending:
                    return "Pending";
                case ENSanctioningStatus.Approved:
                    return "Approved";
                case ENSanctioningStatus.Rejected:
                    return "Rejected";
                case ENSanctioningStatus.None:
                    return "None";
                default:
                    return "";
            }
        }
        public void UpdateProductRecordStatus(int iProductID)
		{
			if (GlobalFunctions.iNoOfClients == 0) return;
			SqlHelper sqlHelper = new SqlHelper();
			sqlHelper.SqlParameters = new List<SqlParameter>();
			SqlParameter parProductID = new SqlParameter("ProductID", SqlDbType.Int); parProductID.Value = iProductID;			
			sqlHelper.SqlParameters.Add(parProductID); 	
			sqlHelper.SPName = "sp_UpdateProductRecordStatus";
			sqlHelper.ExecuteProcedure();
		}
		public void UpdateProductGroupRecordStatus(int iProductGroupID)
		{
			if (GlobalFunctions.iNoOfClients == 0) return;
			SqlHelper sqlHelper = new SqlHelper();
			sqlHelper.SqlParameters = new List<SqlParameter>();
			SqlParameter parProductID = new SqlParameter("ProductGroupID", SqlDbType.Int); parProductID.Value = iProductGroupID;
			sqlHelper.SqlParameters.Add(parProductID);
			sqlHelper.SPName = "sp_UpdateProductGroupRecordStatus";
			sqlHelper.ExecuteProcedure();
		}
		public string GetQtyinOtherUnit(int? iProductID, decimal? dcQty, decimal? dcFreeQty, int? iUnitID)
        {
			SqlHelper sqlHelper = new SqlHelper();
			return sqlHelper.ExecuteScalar("select dbo.[FN_GetUnitStockinOtherUnit](" 
				+ iProductID.ToInt32() + "," 
				+ (dcQty.ToDecimal() + dcFreeQty.ToDecimal()) + ","
				+ iUnitID.ToInt32() + ","
				+ GlobalFunctions.CompanyNoofDecimalsQty
				+ ") ");
		}
		public void UpdateRate(atACCContextEntities db, IInventoryDTL2 invtDTL, ENMVMTTransactionType transType, decimal dcmExRate, bool blnNewRecord)
		{
			if (transType == ENMVMTTransactionType.PurchaseOrder && !GlobalFunctions.blnUpdatePurchaseRatefromPurchaseOrder)
			{
				return;
			}
			else
			{
				if (transType.IsPurchaseRateTransaction() && !GlobalFunctions.blnUpdatePurchaseRatefromPurchaseInvoice) { return; }
			}
			if (transType.IsSalesRateTransaction() && !GlobalFunctions.blnUpdateSalesRatefromSalesInvoice) { return; }
			if (!blnNewRecord)
			{
				//  if (atMessageBox.Show("Do you want to update rate", MessageBoxButtons.YesNo) == DialogResult.No) { return; }
			}

			int iProductID = (int)invtDTL.FK_ProductID;
			int? iBatchID = invtDTL.FK_BatchID;
			int? iUnitID = invtDTL.FK_UnitID;
			int? iRateID = invtDTL.FK_RateID;
			decimal? dcmHomeRate = 0;
			if (transType.IsSalesRateTransaction())
			{
				if (GlobalFunctions.blnInclusiveRateInSales)
				{
					dcmHomeRate = invtDTL.InclusiveRate * dcmExRate;
				}
				else
				{
					dcmHomeRate = invtDTL.Rate * dcmExRate;
				}
			}
			else
			{
				if (GlobalFunctions.blnInclusiveRateInPurchase)
				{
					dcmHomeRate = invtDTL.InclusiveRate * dcmExRate;
				}
				else
				{
					dcmHomeRate = invtDTL.Rate * dcmExRate;
				}
			}


			bool blnPurchaseRateTrans = transType.IsPurchaseRateTransaction();

			//Update default rate of batch + unit + multirate 
			ProductRates productrate = GetDefaultRate(db, iProductID, iBatchID, iUnitID, iRateID);
			if (productrate != null)
			{
				if (blnPurchaseRateTrans)
				{
					productrate.PurchaseRate = dcmHomeRate;
				}
				else
				{
					productrate.SalesRate = dcmHomeRate;
				}
				db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
				
			}
			if (iUnitID != null)
			{
				int? isBaseUnit = db.ProductUnits.Where(x => x.FK_ProductID == iProductID
				  && x.id == iUnitID
				&& x.isBaseUnit == 1
				).Select(x => x.isBaseUnit).FirstOrDefault();
				if (isBaseUnit!=null && isBaseUnit.ToInt32() == 1)
				{
					ProductRates prateDefaultNoUnits = GetDefaultRate(db, iProductID, null, null, null);
					if(prateDefaultNoUnits!=null)
					{
						if (blnPurchaseRateTrans)
						{
							prateDefaultNoUnits.PurchaseRate = dcmHomeRate;
						}
						else
						{
							prateDefaultNoUnits.SalesRate = dcmHomeRate;
						}
						db.ObjectStateManager.ChangeObjectState(prateDefaultNoUnits, EntityState.Modified);
					}
				}

			}


			//Update default rate where batch, unit and multirate are default or null 
			productrate = GetDefaultRate(db, iProductID);
			if (productrate != null && !(iUnitID != null && GlobalFunctions.blnUnitWiseRate))
			{
				if (blnPurchaseRateTrans)
				{
					productrate.PurchaseRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
				}
				else
				{
					productrate.SalesRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
				}
				db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
			}

			//Update default rate of batch where unit and multirate are default or null 
			if (iBatchID != null)
			{
				productrate = GetDefaultBatchRate(db, iProductID, iBatchID);
				if (productrate != null)
				{
					if (blnPurchaseRateTrans)
					{
						productrate.PurchaseRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
					}
					else
					{
						productrate.SalesRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
					}
					db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
				}
			}

			if (iUnitID != null && GlobalFunctions.blnUnitWiseRate)
			{
				productrate = GetDefaultUnitRate(db, iProductID, iUnitID);
				if (productrate != null)
				{
					if (blnPurchaseRateTrans)
					{
						productrate.PurchaseRate = dcmHomeRate;
					}
					else
					{
						productrate.SalesRate = dcmHomeRate;
					}
					db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
				}
			}

			if (iRateID != null)
			{
				productrate = GetDefaultMultiRate(db, iProductID, iRateID);
				if (productrate != null)
				{
					if (blnPurchaseRateTrans)
					{
						productrate.PurchaseRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
					}
					else
					{
						productrate.SalesRate = dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
					}
					db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
				}
			}
			if(iUnitID!=null && !GlobalFunctions.blnUnitWiseRate) // Updating all other unit
			{
				decimal? dcmBaseRate= dcmHomeRate / GetUnitCF(db, iProductID, iUnitID);
				List<ProductUnit> _productUnits = db.ProductUnits.Where(x => x.FK_ProductID == iProductID).ToList();
				decimal? dcmCurrentRate = 0;
				foreach(ProductUnit _punit in _productUnits)
				{
					if(_punit.id!= iUnitID)
					{
						dcmCurrentRate = dcmBaseRate * _punit.CF;
						ProductRates _prate= GetDefaultUnitRate(db, iProductID, _punit.id);
						if (blnPurchaseRateTrans)
						{
							_prate.PurchaseRate = dcmCurrentRate;
						}
						else
						{
							_prate.SalesRate = dcmCurrentRate;
						}
						db.ObjectStateManager.ChangeObjectState(_prate, EntityState.Modified);
					}
				}
			}
		}
		public void UpdatesalesRate(atACCContextEntities db, InventoryDTL2 invtDTL)
		{
			if (GlobalFunctions.blnUpdateSalesRatefromSalesInvoice)
			{
				if (invtDTL.FK_BatchID != null)
				{
					ProductRates productrate = GetDefaultBatchRate(db, invtDTL.FK_ProductID, invtDTL.FK_BatchID);
					if (productrate != null)
					{
						productrate.PurchaseRate = invtDTL.Rate;
						db.ObjectStateManager.ChangeObjectState(productrate, EntityState.Modified);
					}
				}
			}
		}
		public decimal GetSpecialRoundOffValue(decimal dcAmount)
        {
			decimal dcFraction = dcAmount % 1;
			decimal dcRouningValue = (dcFraction * 1000) % 100;
			decimal dcRoundedValue = dcRouningValue;
			if (dcRouningValue >= 0 && dcRouningValue < 25) dcRoundedValue = 0;
			else if (dcRouningValue >= 25 && dcRouningValue < 50) dcRoundedValue = 25;
			else if (dcRouningValue >= 50 && dcRouningValue < 75) dcRoundedValue = 50;
			else if (dcRouningValue >= 75 ) dcRoundedValue = 75;
			return dcFraction - ((dcFraction * 1000) - dcRouningValue + dcRoundedValue) / 1000;
		}
		public List<ProductRates> GetRates(List<ProductRates> _prates, int? _BatchID)
		{
			return _prates.Where(x => x.FK_BatchID == _BatchID).OrderByDescending(x => x.CreatedDate).ToList();
		}
		public List<ProductRates> GetRates(List<ProductRates> _prates, int? _BatchID, int? _UnitID, int? _RateID, string _NumberFormat)
		{
			return _prates.Where(x => x.FK_BatchID == _BatchID
													&& x.FK_UnitID == _UnitID
													&& x.FK_RateID == _RateID).OrderByDescending(x => x.CreatedDate).ToList();
		}
		public List<ProductRates> GetRates(List<ProductRates> _prates, string _usertype1, string _usertype2, string _usertype3, string _usertype4)
		{
			return _prates.Where(x => x.UserType1.ToString2() == _usertype1.ToString2()
									&& x.UserType2.ToString2() == _usertype2.ToString2()
									&& x.UserType3.ToString2() == _usertype3.ToString2()
									&& x.UserType4.ToString2() == _usertype4.ToString2()).ToList()
									.OrderByDescending(x => x.CreatedDate).ToList();
		}
		public decimal GetUnitCF(atACCContextEntities db, int? iProductID, int? iUnitID)
		{
			if (iUnitID == null) { return 1; }
			ProductUnit productUnit = db.ProductUnits.Where(x => x.id == iUnitID && x.FK_ProductID == iProductID).SingleOrDefault();
			return productUnit != null ? productUnit.CF.ToDecimal() : 1;
		}
		
		public decimal? CalcMultiQty(atACCContextEntities db, int? iProductID, int? iUnitID, ref decimal? dcMultiQty)
        {
			if(!db.ProductUnits.Any(x=> x.id == iUnitID && x.Name == GlobalFunctions.strMultiUnitName))
            {
				return dcMultiQty;
            }
			string sText = dcMultiQty.ToString2();
			decimal? dcWholePart = dcMultiQty - dcMultiQty % 1;
			decimal? dcFractPart = dcMultiQty % 1;
			if (dcFractPart != 0)
			{
				bool isSingleDigit = sText.Substring(sText.IndexOf('.') + 1).Count() == 1;
				if (isSingleDigit)
				{
					dcMultiQty = dcWholePart + dcFractPart / 10;
					dcFractPart *= 10;
				}
				else
				{
					dcFractPart *= 100;
				}
			}
			return dcWholePart + dcFractPart / GlobalFunctions.dcMultiQtyRevCF;
		}
		public decimal? GetMultiQty(decimal? dcQty)
		{
			decimal? dcFractPart = dcQty % 1;
			decimal? dcWholePart = dcQty - dcFractPart;
			return dcWholePart + dcFractPart * GlobalFunctions.dcMultiQtyRevCF / 100;
		}
		public decimal GetLastSalesRate(atACCContextEntities db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
		{
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("ProductID", iProductID));
			sqlParameters.Add(new SqlParameter("BatchID", (iBatchID ?? 0)));
			sqlParameters.Add(new SqlParameter("RateID", (iRateID ?? 0)));
			sqlParameters.Add(new SqlParameter("UnitID", (iUnitID ?? 0)));
			sqlParameters.Add(new SqlParameter("UnitwiseRate", (GlobalFunctions.blnUnitWiseRate ? 1 : 0)));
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
		public decimal GetLastPurchaseRate(atACCContextEntities db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
		{
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("ProductID", iProductID));
			sqlParameters.Add(new SqlParameter("BatchID", (iBatchID ?? 0)));
			sqlParameters.Add(new SqlParameter("RateID", (iRateID ?? 0)));
			sqlParameters.Add(new SqlParameter("UnitID", (iUnitID ?? 0)));
			sqlParameters.Add(new SqlParameter("UnitwiseRate", (GlobalFunctions.blnUnitWiseRate ? 1 : 0)));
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
		public decimal? getExchangeRate(int iSourceCurrencyID, int iDestinationCurrencyID)
		{
			atACCContextEntities db = atContext.CreateContext();
			var Currency = (from hdr in db.CurrencyHDRs
							join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
							where hdr.id == iSourceCurrencyID
							&& dtl.FK_DestinationCountryID == iDestinationCurrencyID
							select new { hdr.Name, dtl.ExRate }).ToList();
			if (Currency.Count > 0)
			{
				return Currency.Single().ExRate;
			}
			else
			{
				return 1;
			}

		}
		public decimal? getExchangeRate(int iDestinationCurrencyID)
		{
			atACCContextEntities db = atContext.CreateContext();
			Company company = db.Companies.Single();
			int iSourceCurrencyID = company.FK_Currency.toInt32();
			return getExchangeRate(iSourceCurrencyID, iDestinationCurrencyID);
		}
		public void UpdateExchangeRate(atACCContextEntities db, int iContextID, int iDestinationCurrencyID, decimal dcExRate)
		{
			int iCompCurrID = GlobalFunctions.CompanyCurrencyID;
			bool isNewExrate = false;
			CurrencyDTL currencyDtl = db.CurrencyDTLs.Where(x => x.FK_CurrencyHdrID == iCompCurrID
										&& x.FK_DestinationCountryID == iDestinationCurrencyID).SingleOrDefault();
			if (currencyDtl == null)
			{
				isNewExrate = true;
				currencyDtl = new CurrencyDTL();
			}
			currencyDtl.ContextID = iContextID;
			currencyDtl.LocationID = GlobalFunctions.LoginLocationID;
			currencyDtl.LoginUserID = GlobalFunctions.LoginUserID;
			currencyDtl.FK_CurrencyHdrID = iCompCurrID;
			currencyDtl.FK_DestinationCountryID = iDestinationCurrencyID;
			currencyDtl.ExRate = dcExRate;
			if (isNewExrate)
			{
				db.CurrencyDTLs.AddObject(currencyDtl);
			}
			else
			{
				db.ObjectStateManager.ChangeObjectState(currencyDtl, EntityState.Modified);
			}

		}
		public decimal getTotalInclusiveTaxPercentage(params Slab[] slabs)
		{
			decimal totalPerc = 0;
			foreach (Slab slab in slabs)
			{
				if(slab != null && slab.isInclusive.toInt32() == 1 && slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount)
				{
					totalPerc += slab.Value.ToDecimal();
				}
			}
			return totalPerc;
		}
		public List<ProductGroup> GetProductGroups(int iGrpID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetProductGroupIDs", sqlParameters);
			List<ProductGroup> entProductGroup = db.ProductGroups.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<ProductGroup> entFilteredGroup = (from grp in entProductGroup
												   join row in drows on grp.id equals row["id"].ToString().ToInt32()
												   select grp).ToList();
			return entFilteredGroup;
		}
		public List<Product> GetProducts(int iGrpID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetProductIDs", sqlParameters);
			List<Product> entProducts = db.Products.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<Product> entFilteredProducts = (from prd in entProducts
												 join row in drows on prd.id equals row["id"].ToString().ToInt32()
												 select prd).ToList();
			return entFilteredProducts;
		}
		public List<Branch> GetBranchs(int iUnderID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("UnderID", iUnderID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetBranchIDs", sqlParameters);
			List<Branch> entBranch = db.Branches.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<Branch> entFilteredBranchs = (from br in entBranch
											   join row in drows on br.id equals row["id"].ToString().ToInt32()
											   select br).ToList();
			return entFilteredBranchs;
		}
		public static List<Branch> GetLoginBranches()
		{
			atACCContextEntities db = atContext.CreateContext();
			List<Branch> entBranches = new List<Branch>();
			entBranches = db.Branches
                        .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.blnShowAllBranchesInReports == true || GlobalFunctions.entCurrentLocations.Contains((int)x.id)))
						.ToList()
						.Where(x => (x.FK_BranchType == (int)ENMVBranchType.LocalBranch
						|| x.FK_BranchType == (int)ENMVBranchType.HeadOffice
						) || x.isLoginBranch == true

						).ToList();

			if (!GlobalFunctions.blnLockBranch)
			{
				//Branch entBranch = new Branch();  
				//entBranch.id = 0;
				//entBranch.Code = "0";
				//entBranch.Name = MessageKeys.MsgAll;
				//entBranches.Insert(0, entBranch);
			}
			return entBranches;
		}
		public List<int> GetBranchIDs(int iUnderID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("UnderID", iUnderID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetBranchIDs", sqlParameters);
			List<Branch> entBranch = db.Branches.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<Branch> entFilteredBranchs = (from br in entBranch
											   join row in drows on br.id equals row["id"].ToString().ToInt32()
											   select br).ToList();
			List<int> brids = new List<int>();
			brids = (from br in entFilteredBranchs
					 select br.id
				   ).ToList();
			return brids;

		}
		public bool isUserType1AlreadyExist(int? _ProductID, string sUserType, atACCContextEntities db)
		{
			if (db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType1 == sUserType).ToList().Count <= 0)
			{
				return false;
			}
			else
			{
				return true;
			}

		}
		public bool isUserType2AlreadyExist(int? _ProductID, string sUserType, atACCContextEntities db)
		{
			if (db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType2 == sUserType).ToList().Count <= 0)
			{
				return false;
			}
			else
			{
				return true;
			}

		}
		public bool isUserType3AlreadyExist(int? _ProductID, string sUserType, atACCContextEntities db)
		{
			if (db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 == sUserType).ToList().Count <= 0)
			{
				return false;
			}
			else
			{
				return true;
			}

		}
		public bool isUserType4AlreadyExist(int? _ProductID, string sUserType, atACCContextEntities db)
		{
			if (db.ProductRates.Where(x => x.FK_ProductID == _ProductID && x.UserType4 == sUserType).ToList().Count <= 0)
			{
				return false;
			}
			else
			{
				return true;
			}

		}
		public void SaveInventory(ref atACCContextEntities db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			if (IsInventoryAlreadyPosted(transType, invtDTL)) { return; }
			if(GlobalFunctions.blnBlockInventoryTransactionInMainBranch && GlobalFunctions.LoginLocationID == 3)
			{
				throw new Exception("The transaction is not permitted in the main branch.");
			}
            decimal dcStock = (invtDTL.Qty ?? 0) + (invtDTL.FreeQty ?? 0);
            if (dcStock != 0)
            {
                int iSign = transType.ToInOrOut();
                ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == invtDTL.FK_ProductID && x.id == invtDTL.FK_UnitID).SingleOrDefault();
                decimal dcCF = productUnit == null ? 1 : productUnit.CF.ToDecimal();
                Inventory inventory = GetInventoryMatched(ref db, transType, invtHDR, invtDTL);
                if (inventory != null)
                {
                    inventory.Stock += dcStock * dcCF * iSign;
                    db.ObjectStateManager.ChangeObjectState(inventory, EntityState.Modified);
                }
                else
                {
                    int? iSuppAccID = GetSupplierAccID(transType, invtHDR, invtDTL);
                    inventory = new Inventory()
                    {
                        LocationID = invtHDR.LocationID,
                        InvDate = invtHDR.VoucherDate.ToDateTime().Date,
                        FK_DepoID = (invtDTL.FK_DepoBranchID ?? invtHDR.FK_DepoBranchID),
                        FK_ProductID = invtDTL.FK_ProductID,
                        FK_BatchID = (invtDTL.FK_BatchID ?? null),
                        UserType1 = (invtDTL.UserType1 ?? null),
                        UserType2 = (invtDTL.UserType2 ?? null),
                        UserType3 = (invtDTL.UserType3 ?? null),
                        UserType4 = (invtDTL.UserType4 ?? null),
                        FK_TransactionTypeID = (int)transType,
                        FK_SupplierAccountID = (iSuppAccID ?? null),
                        Stock = dcStock * dcCF * iSign
                    };
                    db.Inventories.AddObject(inventory);
                }
            }


   //         SqlHelper sqlh = new SqlHelper();
			//List<SqlParameter> sqlParameters = new List<SqlParameter>();
			//sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
			//sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
			//sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
			//sqlParameters.Add(new SqlParameter("InvDate", invtHDR.VoucherDate.ToDateTime().Date));
			//sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
			//sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

			//sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
			//sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
			//sqlParameters.Add(new SqlParameter("SupplierID", GetSupplierAccID(transType, invtHDR, invtDTL).ToInt32()));
			//sqlParameters.Add(new SqlParameter("Qty", invtDTL.Qty.ToDecimal()));
			//sqlParameters.Add(new SqlParameter("Free", invtDTL.FreeQty.ToDecimal()));
			//sqlParameters.Add(new SqlParameter("InOut", transType.ToInOrOut()));

			//sqlh.ExecuteProcedure("sp_SaveInventory", sqlParameters);

		}
		public void DeleteInventory(ref atACCContextEntities db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
            IInventoryHDR oldInventHdr;
            IInventoryDTL2 oldInventDtl;
            GetOldInventory(transType, invtHDR.id, invtDTL.id, out oldInventHdr, out oldInventDtl);
            if (oldInventHdr == null || oldInventDtl == null) { return; }
            if (IsInventoryAlreadyPosted(transType, oldInventDtl)) { return; }

            decimal dcStock = (oldInventDtl.Qty ?? 0) + (oldInventDtl.FreeQty ?? 0);
            if (dcStock != 0)
            {
                int iSign = transType.ToInOrOut();
                decimal dcCF = GetUnitCF(db, oldInventDtl.FK_ProductID, oldInventDtl.FK_UnitID);
                Inventory inventory = GetInventoryMatched(ref db, transType, oldInventHdr, oldInventDtl);
                if (inventory != null)
                {
                    inventory.Stock -= dcStock * dcCF * iSign;
                    db.ObjectStateManager.ChangeObjectState(inventory, EntityState.Modified);
                }

            }

   //         SqlHelper sqlh = new SqlHelper();
			//List<SqlParameter> sqlParameters = new List<SqlParameter>();
			//sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
			//sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
			//sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
			//sqlParameters.Add(new SqlParameter("InvDate", invtHDR.VoucherDate.ToDateTime().Date));
			//sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
			//sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));

			//sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
			//sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

			//sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
			//sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
			//sqlParameters.Add(new SqlParameter("SupplierID", GetSupplierAccID(transType, invtHDR, invtDTL).ToInt32()));


			//sqlh.ExecuteProcedure("sp_RevertInventory", sqlParameters);
		}
		public void UpdateInventory(ref atACCContextEntities db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			DeleteInventory(ref db, transType, invtHDR, invtDTL);
			SaveInventory(ref db, transType, invtHDR, invtDTL);
		}
		public decimal GetStock(int _productID)
		{
			atACCContextEntities db = atContext.CreateContext();
			return db.Inventories.Where(x => x.FK_ProductID == _productID)
				 .Sum(x => x.Stock).ToDecimal();
		}
		public decimal GetStock(int _productID, int _depotID)
		{
			atACCContextEntities db = atContext.CreateContext();
			return db.Inventories.Where(x => x.FK_ProductID == _productID && x.FK_DepoID == _depotID)
				 .Sum(x => x.Stock).ToDecimal();
		}
        public decimal GetStock(int _productID, int _depotID, int _batchID)
        {
            atACCContextEntities db = atContext.CreateContext();
            return db.Inventories.Where(x => x.FK_ProductID == _productID && x.FK_DepoID == _depotID && x.FK_BatchID == _batchID)
                 .Sum(x => x.Stock).ToDecimal();
        }
        public List<MasterValue> GetMasterValues(atACCContextEntities db, ENMasterTypeT4 masterTypeID)
		{
			bool blnShowGSTType = GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India;
			bool blnShowVATType = GlobalFunctions.blnVATinReceiptAndPayment && masterTypeID == ENMasterTypeT4.MTReceiptType
								|| GlobalFunctions.blnVATinReceiptAndPayment && masterTypeID == ENMasterTypeT4.MTPaymentType
								|| GlobalFunctions.blnVATinService && masterTypeID == ENMasterTypeT4.MTSalesType
								|| GlobalFunctions.blnVATinService && masterTypeID == ENMasterTypeT4.MTPurchaseType
								|| GlobalFunctions.blnVAT && masterTypeID == ENMasterTypeT4.MTSalesType
								|| GlobalFunctions.blnVAT && masterTypeID == ENMasterTypeT4.MTPurchaseType;
			return db.MasterValues.Where(x =>
				x.FK_MasterTypeID == (int)masterTypeID &&
				(blnShowGSTType || !x.Name.Contains("GST")) &&
				(blnShowVATType || !x.Name.Contains("VAT"))
				).ToList();
		}
		private Inventory GetInventoryMatched(ref atACCContextEntities db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			int? iSuppAccID = GetSupplierAccID(transType, invtHDR, invtDTL);
			Inventory inventory = db.Inventories.Where(x =>
						x.InvDate == EntityFunctions.TruncateTime(invtHDR.VoucherDate) &&
						x.FK_DepoID == (invtDTL.FK_DepoBranchID ?? invtHDR.FK_DepoBranchID) &&
						x.FK_ProductID == invtDTL.FK_ProductID &&
						x.FK_TransactionTypeID == (int)transType &&
						((x.LocationID == invtHDR.LocationID) || (x.LocationID == null && invtHDR.LocationID == null)) &&
						((x.FK_BatchID == invtDTL.FK_BatchID) || (x.FK_BatchID == null && invtDTL.FK_BatchID == null)) &&
						((x.UserType1 == invtDTL.UserType1) || (x.UserType1 == null && invtDTL.UserType1 == null)) &&
						((x.UserType2 == invtDTL.UserType2) || (x.UserType2 == null && invtDTL.UserType2 == null)) &&
						((x.UserType3 == invtDTL.UserType3) || (x.UserType3 == null && invtDTL.UserType3 == null)) &&
						((x.UserType4 == invtDTL.UserType4) || (x.UserType4 == null && invtDTL.UserType4 == null)) &&
						((x.FK_SupplierAccountID == iSuppAccID) || ((x.FK_SupplierAccountID == null || x.FK_SupplierAccountID == 0) && iSuppAccID == null))
						).FirstOrDefault();
			return inventory;
		}
		private void GetOldInventory(ENMVMTTransactionType transType, int iTransID, int iTransDtlID, out IInventoryHDR invtHDR, out IInventoryDTL2 invtDTL)
		{
			int iHdrId, iDtlId;
			atACCContextEntities oldDb = atContext.CreateContext();
			switch (transType)
			{
				case ENMVMTTransactionType.Purchase:
					invtHDR = oldDb.PurchaseHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.PurchaseDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					#region Filling Material Receipt Purchase Mapping DTL
					iHdrId = invtHDR.id;
					iDtlId = invtDTL.id;
					MaterialReceiptPurchaseMapping materialReceiptPurchaseMapp = oldDb.MaterialReceiptPurchaseMappings
								.Where(x => x.FK_PurchaseHDRID == iHdrId && x.FK_PurchaseDTLID == iDtlId).SingleOrDefault();
					if (materialReceiptPurchaseMapp != null)
					{
						((PurchaseDTL)invtDTL).MaterialReceiptHDRID = materialReceiptPurchaseMapp.FK_MaterialReceiptHDRID;
						((PurchaseDTL)invtDTL).MaterialReceiptDTLID = materialReceiptPurchaseMapp.FK_MaterialReceiptDTLID;
					}
					#endregion
					break;
				case ENMVMTTransactionType.Sales:
					invtHDR = oldDb.SalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.SalesDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					if (invtHDR == null) { return; }
					#region Filling Delivery Note Sales Mapping DTL
					iHdrId = invtHDR.id;
					iDtlId = invtDTL.id;
					DeliveryNoteSalesMapping deliveryNoteSalesMapp = oldDb.DeliveryNoteSalesMappings
								.Where(x => x.FK_SalesHDRID == iHdrId && x.FK_SalesDTLID == iDtlId).SingleOrDefault();
					if (deliveryNoteSalesMapp != null)
					{
						((SalesDTL)invtDTL).DeliveryNoteHDRID = deliveryNoteSalesMapp.FK_DeliveryNoteHDRID;
						((SalesDTL)invtDTL).DeliveryNoteDTLID = deliveryNoteSalesMapp.FK_DeliveryNoteDTLID;
					}
					#endregion
					break;
				case ENMVMTTransactionType.PurchaseReturn:
					invtHDR = oldDb.PurchaseReturnHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.PurchaseReturnDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.SalesReturn:
					invtHDR = oldDb.SalesReturnHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.SalesReturnDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.DeliveryNote:
					invtHDR = oldDb.DeliveryNoteHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.DeliveryNoteDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					#region Filling Sales Delivery Note Mapping DTL
					iHdrId = invtHDR.id;
					iDtlId = invtDTL.id;
					SalesDeliveryNoteMapping salesDeliveryNoteMapp = oldDb.SalesDeliveryNoteMappings
								.Where(x => x.FK_DeliveryNoteHDRID == iHdrId && x.FK_DeliveryNoteDTLID == iDtlId).SingleOrDefault();
					if (salesDeliveryNoteMapp != null)
					{
						((DeliveryNoteDTL)invtDTL).SalesHDRID = salesDeliveryNoteMapp.FK_SalesHDRID;
						((DeliveryNoteDTL)invtDTL).SalesDTLID = salesDeliveryNoteMapp.FK_SalesDTLID;
					}
					#endregion
					break;
				case ENMVMTTransactionType.MaterialReceipt:
					invtHDR = oldDb.MaterialReceiptHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.MaterialReceiptDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();

					#region Filling Purchase Material Receipt Mapping DTL
					iHdrId = invtHDR.id;
					iDtlId = invtDTL.id;
					PurchaseMaterialReceiptMapping piMaterialReceiptMapp = oldDb.PurchaseMaterialReceiptMappings
								.Where(x => x.FK_MaterialReceiptHDRID == iHdrId && x.FK_MaterialReceiptDTLID == iDtlId).SingleOrDefault();
					if (piMaterialReceiptMapp != null)
					{
						((MaterialReceiptDTL)invtDTL).PurchaseHDRID = piMaterialReceiptMapp.FK_PurchaseHDRID;
						((MaterialReceiptDTL)invtDTL).PurchaseDTLID = piMaterialReceiptMapp.FK_PurchaseDTLID;
					}
					#endregion
					break;
				case ENMVMTTransactionType.FloorSales:
					invtHDR = oldDb.FloorSalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.FloorSalesDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.CounterSales:
					invtHDR = oldDb.CounterSalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.CounterSalesDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.POS:
					invtHDR = oldDb.POSHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.POSDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.Excess:
					invtHDR = oldDb.ExcessHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.ExcessDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.Shortage:
					invtHDR = oldDb.ShortageHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.ShortageDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.Damage:
					invtHDR = oldDb.DamageHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.DamageDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.OpeningStock:
					invtHDR = oldDb.OpeningStockHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.OpeningStockDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.StockTransfer:
					StockTransferHDR stockTransHdr = oldDb.StockTransferHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					stockTransHdr.FK_DepoBranchID = stockTransHdr.FK_FromDepoID;
					invtHDR = stockTransHdr;
					invtDTL = oldDb.StockTransferDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.StockReceive:
					StockReceiveHDR stockRecHdr = oldDb.StockReceiveHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					stockRecHdr.FK_DepoBranchID = stockRecHdr.FK_ToDepoID;
					invtHDR = stockRecHdr;
					invtDTL = oldDb.StockReceiveDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.BundlingHDR:
				case ENMVMTTransactionType.UnBundlingHDR:
					invtHDR = oldDb.BundlingHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.BundlingHDRs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.BundlingDTL:
				case ENMVMTTransactionType.UnBundlingDTL:
					invtHDR = oldDb.BundlingHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.BundlingDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
				case ENMVMTTransactionType.ProductOpeningStock:
					invtHDR = oldDb.ProductOpeningStocks.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.ProductOpeningStocks.Where(x => x.id == iTransDtlID).SingleOrDefault();
					break;
                case ENMVMTTransactionType.MaterialIssue:
                    invtHDR = oldDb.MaterialIssueHDRs.Where(x => x.id == iTransID).SingleOrDefault();
                    invtDTL = oldDb.MaterialIssueDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
                    break;
                default:
					invtHDR = null;
					invtDTL = null;
					break;
			}
		}
		private bool IsInventoryAlreadyPosted(ENMVMTTransactionType transType, IInventoryDTL2 invtDTL)
		{
			if (transType == ENMVMTTransactionType.Sales)
			{
				SalesDTL dtl = (SalesDTL)invtDTL;
				return dtl.DeliveryNoteDTLID != null;
			}
			else if (transType == ENMVMTTransactionType.DeliveryNote)
			{
				DeliveryNoteDTL dtl = (DeliveryNoteDTL)invtDTL;
				return dtl.SalesDTLID != null;
			}
			else if (transType == ENMVMTTransactionType.Purchase)
			{
				PurchaseDTL dtl = (PurchaseDTL)invtDTL;
				return dtl.MaterialReceiptDTLID != null;
			}
			else if (transType == ENMVMTTransactionType.MaterialReceipt)
			{
				MaterialReceiptDTL dtl = (MaterialReceiptDTL)invtDTL;
				return dtl.PurchaseDTLID != null;
			}
			else { return false; }
		}
		private int? GetSupplierAccID(ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.PurchaseReturn)
			{
				return invtHDR.FK_CashAccountID;
			}
			else { return null; }
		}
		/// <summary>
		/// Revert current barcode to previous Balance and update Balance
		/// </summary>
		/// <param name="RowCount"></param>
		/// <param name="db"></param>
		/// <param name="transType"></param>
		/// <param name="iContextID"></param>
		/// <param name="entInventHDR"></param>
		/// <param name="entInventDTL"></param>
		public void UpdateBarcode(int RowCount, ref atACCContextEntities db, ENMVMTTransactionType transType, int iContextID, IInventoryHDR entInventHDR, IInventoryDTL2 entInventDTL, decimal dcmExRate)
		{
			RevertCurrentPreviousQty(ref db, iContextID, entInventHDR.id, entInventDTL.id, transType);
			if (entInventDTL.FK_ProductID != null)
			{
				CreateNewBarcode(RowCount, ref db, entInventHDR, entInventDTL, transType);
			}
		}
		public void DeleteBarcode(ref atACCContextEntities db, ENMVMTTransactionType transType, int iContextID, IInventoryHDR entInventHDR, IInventoryDTL2 entInventDTL)
		{
			RevertCurrentPreviousQty(ref db, iContextID, entInventHDR.id, entInventDTL.id, transType);
			DeleteCurrentBarcodeTrans(ref db, iContextID, entInventHDR.id, entInventDTL.id, transType);
		}
		public bool ValidateSalesRate(atACCContextEntities db, IInventoryDTL invtDTL, Decimal dcmExRate, bool isFromPurchase = false)
		{
			try
			{
				bool blnWarnMinSalesRate = GlobalFunctions.strSalesRateLessthanMinimumSalesRate == "1";
                bool blnBlockMinSalesRate = GlobalFunctions.blnUsrBlockSalesRateLessThanMinimumSalesRate
                        || GlobalFunctions.strSalesRateLessthanMinimumSalesRate == "2";
				bool blnWarnBelowPurRate = GlobalFunctions.strSalesRateLessthanPurchaseRate == "1";
				bool blnBlockBelowPurRate = GlobalFunctions.blnUsrBlockSalesRateLessThanPurchaseRate
						|| GlobalFunctions.strSalesRateLessthanPurchaseRate == "2";
				if (blnWarnMinSalesRate || blnBlockMinSalesRate || blnWarnBelowPurRate || blnBlockBelowPurRate)
				{
					decimal dcmCurrentBaseRate, dcmPurchaseRate, dcmCF, dcmMinimumSalesRate, dcmMinSalesRateWarningValue = 0;
					string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
					string sUnit = "";
					string sDtls = "";
					Product _product = db.Products.Where(x => x.id == invtDTL.FK_ProductID).SingleOrDefault();
					ProductUnit punit = db.ProductUnits.Where(x => x.FK_ProductID == invtDTL.FK_ProductID
						&& x.id == invtDTL.FK_UnitID).SingleOrDefault();
					if (punit != null)
					{
						dcmCF = punit.CF.ToDecimal();
						sUnit = " / " + punit.Name;
					}
					else
					{
						dcmCF = 1;
					}
					if(isFromPurchase)
					{
                        dcmCurrentBaseRate = (invtDTL.SalesRate * dcmExRate / dcmCF).ToDecimal();
                    }
					else if (invtDTL.InclusiveRate != 0 && invtDTL.InclusiveRate != null && GlobalFunctions.blnInclusiveRateInSales)
					{
						dcmCurrentBaseRate = (invtDTL.InclusiveRate * dcmExRate / dcmCF).ToDecimal();
					}
					else
					{
						dcmCurrentBaseRate = (invtDTL.Rate * dcmExRate / dcmCF).ToDecimal();
					}
					ProductRates _prate = GetDefaultRate(db, invtDTL.FK_ProductID.toInt32());
					dcmPurchaseRate = _prate.PurchaseRate.ToDecimal();
					dcmMinimumSalesRate = _prate.MinimumSalesRate.ToDecimal();


					#region Check SalesRate lessthan Minimum Salesrate
					if(isFromPurchase)
					{
						dcmMinSalesRateWarningValue = dcmCurrentBaseRate;
                    }
					else if (GlobalFunctions.blnMinimumSalesrateWarningCalculationOn == "1")       // Based On Rate
					{
						dcmMinSalesRateWarningValue = (invtDTL.Rate * dcmExRate / dcmCF).ToDecimal();
					}
					else if (GlobalFunctions.blnMinimumSalesrateWarningCalculationOn == "2")  // Based On InclusiveRate
					{
						dcmMinSalesRateWarningValue = (invtDTL.InclusiveRate * dcmExRate / dcmCF).ToDecimal();
					}
					else if (GlobalFunctions.blnMinimumSalesrateWarningCalculationOn == "3") // Based On Rate - Discount
					{
						dcmMinSalesRateWarningValue = (((invtDTL.TaxableAmount / invtDTL.Qty) * dcmExRate) / dcmCF).ToDecimal();
					}
					else if (GlobalFunctions.blnMinimumSalesrateWarningCalculationOn == "4") // Based On Rate - Discount + Tax
					{
						dcmMinSalesRateWarningValue = (((invtDTL.NetAmount / invtDTL.Qty) * dcmExRate) / dcmCF).ToDecimal();
					}
					if (dcmMinSalesRateWarningValue < dcmMinimumSalesRate)
					{
						string sMsg = MessageKeys.MsgSalesRateShouldNotBeLessThanMinimumSalesRate;
						if (_product != null)
						{
							sDtls += "\n" + MessageKeys.MsgProduct + ":     " + _product.Name;
						}
						sDtls += "\n" + MessageKeys.MsgMinimumSalesRate + ":     "
							+ GlobalFunctions.getFormattedValue(sFormat, (dcmMinimumSalesRate / dcmExRate * dcmCF)) + sUnit;

						if (blnBlockMinSalesRate)
						{
							throw new Exception(sMsg);
						}
						else if (blnWarnMinSalesRate)
						{
							if (atMessageBox.Show(sMsg + " " + MessageKeys.MsgDoYouWantToContinue + sDtls, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
							{
								throw new Exception(sMsg);
							}
						}
					}
					sDtls = "";

					#endregion

					// Check Sales Rate Less Than Purchase Rate
					if (dcmCurrentBaseRate < dcmPurchaseRate)
					{
						string sMsg = MessageKeys.MsgSalesRateShouldNotBeLessThanPurchasePrate;
						if (_product != null)
						{
							sDtls += "\n" + MessageKeys.MsgProduct + ":     " + _product.Name;
						}
						sDtls += "\n" + MessageKeys.MsgPurchaseRate + ":     "
							+ GlobalFunctions.getFormattedValue(sFormat, (dcmPurchaseRate / dcmExRate * dcmCF)) + sUnit;

						if (blnBlockBelowPurRate)
						{
							throw new Exception(sMsg);
						}
						else if (blnWarnBelowPurRate)
						{
							if (atMessageBox.Show(sMsg + " " + MessageKeys.MsgDoYouWantToContinue + sDtls, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
							{
								throw new Exception(sMsg);
							}
						}
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public bool ValidateNegetiveStock(IInventoryDTL2 invtDTL, bool blnNewRecord, int iDepotID, decimal? dcmOldQty, bool blnRowWise = false)
		{
			try
			{
				atACCContextEntities db = atContext.CreateContext();
				string strNegativeStock = "";
				decimal dcmCurrentBaseQty, dcmCurrentStock, dcmCF;
				string sFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
				string sNagativeSett = blnRowWise ? GlobalFunctions.strNegetiveStockRowWise : GlobalFunctions.strNegetiveStock;
				// Negetive Stock
				if (blnNewRecord)
				{
                    ProductVRL _NonStock = db.ProductVRLs.Where(x => x.FK_ProductID == invtDTL.FK_ProductID).SingleOrDefault();
                    if (_NonStock.IsNonStock.Value == 0)
                    {
                        Product _product = db.Products.Where(x => x.id == invtDTL.FK_ProductID).SingleOrDefault();
                        ProductUnit punit = db.ProductUnits.Where(x => x.FK_ProductID == invtDTL.FK_ProductID
                        && x.id == invtDTL.FK_UnitID).SingleOrDefault();
                        if (punit != null)
                        {
                            dcmCF = punit.CF.ToDecimal();
                        }
                        else
                        {
                            dcmCF = 1;
                        }
                        
                        dcmCurrentBaseQty = (invtDTL.Qty * dcmCF).ToDecimal();
						if(invtDTL.FK_BatchID != null)
							dcmCurrentStock = GetStock(invtDTL.FK_ProductID.toInt32(), iDepotID, invtDTL.FK_BatchID.ToInt32());
						else
                            dcmCurrentStock = GetStock(invtDTL.FK_ProductID.toInt32(), iDepotID);
                        if (Math.Round((dcmCurrentStock - dcmCurrentBaseQty), GlobalFunctions.CompanyNoofDecimalsQty) < 0)
                        {
                            strNegativeStock += "Product: \t\t" + _product.Code + "-" + _product.Name
                                + " , \nStock: \t\t" + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentStock)
                                + ", \nCurrent Qty: \t" + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentBaseQty) + "\n";
                            if (GlobalFunctions.blnUsrBlockNegetiveStock || sNagativeSett == "2")
                            {
								atMessageBox.Show("There are Negative stock, Cannot continue.\n\n" + strNegativeStock);
                                throw new Exception("There are Negative stock");
                            }
                            else if (sNagativeSett == "1")
                            {
                                if (MessageBox.Show("There are Negative stock, Do you want to continue?\n\n" + strNegativeStock
                                    , MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                                {
                                    throw new Exception("There are Negative stock" );
                                }
                            }
                        }
                    }
				}
				else
				{
					ProductVRL _NonStock = db.ProductVRLs.Where(x => x.FK_ProductID == invtDTL.FK_ProductID).SingleOrDefault();
					if (_NonStock.IsNonStock.Value == 0)
					{
						Product _product = db.Products.Where(x => x.id == invtDTL.FK_ProductID).SingleOrDefault();
						ProductUnit punit = db.ProductUnits.Where(x => x.FK_ProductID == invtDTL.FK_ProductID
						&& x.id == invtDTL.FK_UnitID).SingleOrDefault();
						if (punit != null)
						{
							dcmCF = punit.CF.ToDecimal();
						}
						else
						{
							dcmCF = 1;
						}
						dcmCurrentBaseQty = (invtDTL.Qty * dcmCF).ToDecimal();
						dcmCurrentStock = GetStock(invtDTL.FK_ProductID.toInt32(), iDepotID);
						dcmCurrentStock = dcmCurrentStock + dcmOldQty.ToDecimal();
						if (Math.Round((dcmCurrentStock - dcmCurrentBaseQty), GlobalFunctions.CompanyNoofDecimalsQty) < 0)
						{
							strNegativeStock += " [ Product: " + _product.Code + "-" + _product.Name
								+ " , Stock: " + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentStock)
								+ ", Current Qty: " + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentBaseQty) + "]" + "\n";
							if (GlobalFunctions.blnUsrBlockNegetiveStock || sNagativeSett == "2")
							{
								throw new Exception("There are Negative stock for product " + strNegativeStock);
							}
							else if (sNagativeSett == "1")
							{
								if (MessageBox.Show("There are Negative stock for product " + strNegativeStock
									+ "Do you want to continue?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
								{
									throw new Exception("There are Negative stock for product " + strNegativeStock);
								}
							}
						}
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public ENMVMTTransactionType GetTransactionTypeFromBarcodeTransactionType(ENMVBarcodeTransactions barcodeTran)
		{
			switch (barcodeTran)
			{
				case ENMVBarcodeTransactions.OpeningStock:
					return ENMVMTTransactionType.OpeningStock;
				case ENMVBarcodeTransactions.MaterialReceipt:
					return ENMVMTTransactionType.MaterialReceipt;
				case ENMVBarcodeTransactions.PurchaseInvoice:
					return ENMVMTTransactionType.Purchase;
				default:
					return ENMVMTTransactionType.Purchase;
			}
		}
		public ENMVMTTransactionType GetTransactionTypeFromChar(string sChar)
		{
			switch (sChar)
			{
				case "SI":
				case "SI-PAY":
				case "SI-AG-COM":
				case "SI-AG-PAY":
				case "SI-SM-COM":
					return ENMVMTTransactionType.Sales;
				case "PR":
				case "PR-AG-COM":
					return ENMVMTTransactionType.PurchaseReturn;
				case "SVSI":
				case "SVSI-PAY":
					return ENMVMTTransactionType.ServiceSalesInvoice;
				case "JE":
					return ENMVMTTransactionType.JournalEntry;
				case "POS":
				case "POS-PAY":
				case "POS-SM-COM":
					return ENMVMTTransactionType.POS;
				case "OB-SI":
					return ENMVMTTransactionType.OB_Sales;
				case "OB-PR":
					return ENMVMTTransactionType.OB_PurchaseReturn;
				case "OB-SVSI":
					return ENMVMTTransactionType.OB_ServiceSales;
				case "PI":
				case "PI-PAY":
				case "PI-AG-COM":
					return ENMVMTTransactionType.Purchase;
				case "SR":
				case "SR-AG-COM":
					return ENMVMTTransactionType.SalesReturn;
				case "SVPI":
				case "SVPI-PAY":
					return ENMVMTTransactionType.ServicePurchaseInvoice;
				case "OB-PI":
					return ENMVMTTransactionType.OB_Purchase;
				case "OB-SR":
					return ENMVMTTransactionType.OB_SalesReturn;
				case "OB-SVPI":
					return ENMVMTTransactionType.OB_ServicePurchase;
				case "WAC":
					return ENMVMTTransactionType.WAC;
				case "CTR":
					return ENMVMTTransactionType.ContraVoucher;
				case "CR":
					return ENMVMTTransactionType.CashReceipt;
				case "CP":
					return ENMVMTTransactionType.CashPayment;
				case "OS":
					return ENMVMTTransactionType.OpeningStock;
				case "CN":
					return ENMVMTTransactionType.CreditNote;
				case "DR":
					return ENMVMTTransactionType.DebitNote;
				case "OSP":
					return ENMVMTTransactionType.ProductOpeningStock;
				case "JP":
				case "OBP":
				case "OBS":
					return ENMVMTTransactionType.OpeningBalance;
				case "PRR":
					return ENMVMTTransactionType.ProductionReceipt;
				case "H-CI":
					return ENMVMTTransactionType.HTL_CheckIn;
				case "H-CO":
					return ENMVMTTransactionType.HTL_CheckOut;
				default:
					return ENMVMTTransactionType.Sales;
			}
		}
		public decimal GetSalesDtlCost(ref atACCContextEntities db, IInventoryHDR invtHDR, IInventoryDTL invtDTL, decimal dcmExRate)
		{
			{
				decimal dcmTotalCost = 0;
				bool blnNewRecord = false;
				int iHdrID = invtHDR.id;
				int itransactionType = (int)ENMVMTTransactionType.Sales;
				int iProductID = invtDTL.FK_ProductID.toInt32();
				ProductRates prate;
				ProductUnit productUnit = db.ProductUnits.Where(x => x.id == invtDTL.FK_UnitID && x.FK_ProductID == iProductID).SingleOrDefault();
				decimal dcmCF = productUnit != null ? productUnit.CF.ToDecimal() : 1;
				decimal dcmInitialBaseQty = (invtDTL.Qty.ToDecimal() + invtDTL.FreeQty.ToDecimal()) * dcmCF;
				decimal dcmCurrentQty = (dcmInitialBaseQty);
				BarcodeTransaction barcodeTransaction = db.BarcodeTransactions.Where(x => x.FK_TransactionID == iHdrID
				   && x.FK_TransactionDTLID == invtDTL.id && x.FK_TransactionTypeID == itransactionType).FirstOrDefault();
				blnNewRecord = barcodeTransaction == null ? true : false;
				if (blnNewRecord)
				{
					if (invtDTL.iBarcode != null) // Read Using Barcode
					{
						prate = db.ProductRates.Where(x => x.id == invtDTL.iBarcode).SingleOrDefault();
						return (prate != null) ? dcmCurrentQty * (prate.WACCost ?? prate.PurchaseRate).ToDecimal() / dcmExRate : 0;
					}
					decimal dcmCurrentBalance = 0;
					
					List<ProductRates> entProductRates = getProductRatesInDb(ref db, invtHDR, invtDTL, true);
					foreach (ProductRates productRate in entProductRates)
					{
						if ((productRate.Balance ?? 0) <= 0)
						{
							continue;
						}
						if (dcmCurrentQty > productRate.Balance)
						{
							decimal Cost = 0;
							if (productRate.WACCost != 0 && productRate.WACCost != null)
							{
								Cost = productRate.WACCost.ToDecimal();
							}
							else if (productRate.Cost != 0 && productRate.Cost != null)
							{
								Cost = productRate.Cost.ToDecimal();
							}
							else
							{
								Cost = productRate.PurchaseRate.ToDecimal();
							}
							dcmCurrentBalance = productRate.Balance.ToDecimal();
							dcmTotalCost += dcmCurrentBalance * Cost;
							dcmCurrentQty = dcmCurrentQty - dcmCurrentBalance;
						}
						else if (dcmCurrentQty <= productRate.Balance)
						{
							decimal Cost = 0;
							if (productRate.WACCost != 0 && productRate.WACCost != null)
							{
								Cost = productRate.WACCost.ToDecimal();
							}
							else if (productRate.Cost != 0 && productRate.Cost != null)
							{
								Cost = productRate.Cost.ToDecimal();
							}
							else
							{
								Cost = productRate.PurchaseRate.ToDecimal();
							}
							dcmTotalCost += dcmCurrentQty * Cost;
							dcmCurrentQty = 0;
							break;
						}
					}

					if (dcmCurrentQty > 0) // Negetive Stock
					{
						prate = GetDefaultRate(db, invtDTL.FK_ProductID.ToInt32());
                        decimal? Cost = GlobalFunctions.blnInclusiveRateInSales 
							? prate.PurchaseRate * 100 / (100 + invtDTL.VATPerc)
							: prate.PurchaseRate;
                        dcmTotalCost += dcmCurrentQty * Cost.ToDecimal();

					}
				}
                else
                {
					var varDtl = (from bt in db.BarcodeTransactions
													   join pr in db.ProductRates on bt.FK_ProductRateID equals pr.id
													   where bt.FK_TransactionID == iHdrID
														 && bt.FK_TransactionDTLID == invtDTL.id && bt.FK_TransactionTypeID == itransactionType
													   select new { pr, bt }).ToList();
                    foreach (var item in varDtl)
                    {
						decimal Cost = 0;
						ProductRates productRate = item.pr;
						if (productRate.WACCost != 0 && productRate.WACCost != null)
						{
							Cost = productRate.WACCost.ToDecimal();
						}
						else if (productRate.Cost != 0 && productRate.Cost != null)
						{
							Cost = productRate.Cost.ToDecimal();
						}
						else
						{
							Cost = productRate.PurchaseRate.ToDecimal();
						}
						dcmTotalCost += Cost * item.bt.Qty.ToDecimal() * -1;
					}

				}
				return dcmTotalCost / dcmExRate;

			}
		}

		public DataTable GetUserTypes(int iTypeNo)
        {
			string sql = "select distinct FK_ProductID, UserType"+ iTypeNo.ToString() 
						+ " from TB_ADM_ProductRates where UserType" + iTypeNo.ToString() + " is not null";
			SqlHelper sqlHelper = new SqlHelper();
			return sqlHelper.FillData(sql);
		}
		public DataTable GetProductUserTypes(DataTable dtAllUserTypes, int iProductID)
		{
			DataView dv = dtAllUserTypes.DefaultView;
			dv.RowFilter = "FK_ProductID = " + iProductID;
			return dv.ToTable();
		}
		#endregion
		#region Barcode Methods
		public List<ProductRates> getProductRatesInDb(ref atACCContextEntities db, IInventoryHDR invtHDR, IInventoryDTL invtDTL, bool blnExcludeZeroStock, bool isNegativeStockBarcode = false)
		{
			int iProductID;
			int? iBatchID, iRateID, iUnitID;
			string sUserType1, sUserType2, sUserType3, sUserType4;

			iProductID = invtDTL.FK_ProductID.toInt32();
			iBatchID = invtDTL.FK_BatchID;
			iRateID = invtDTL.FK_RateID;
			iUnitID = invtDTL.FK_UnitID;

			sUserType1 = invtDTL.UserType1 ?? ""; sUserType2 = invtDTL.UserType2 ?? ""; sUserType3 = invtDTL.UserType3 ?? "";
			sUserType4 = invtDTL.UserType4 ?? "";

			List<ProductRates> entProductRates = db.ProductRates
							   .Where(PR => (
								(sUserType1.Trim() == "" || PR.UserType1 == sUserType1)
								&& (sUserType2.Trim() == "" || PR.UserType2 == sUserType2)
								&& (sUserType3.Trim() == "" || PR.UserType3 == sUserType3)
								&& (sUserType4.Trim() == "" || PR.UserType4 == sUserType4)
								&& PR.FK_ProductID == iProductID
								&& (iBatchID == null ? PR.FK_BatchID == null : PR.FK_BatchID == iBatchID)
								&& (iRateID == null ? PR.FK_RateID == null : PR.FK_RateID == iRateID)
								&& (!GlobalFunctions.blnUnitWiseRate || (iUnitID == null ? PR.FK_UnitID == null : PR.FK_UnitID == iUnitID))
								&& (PR.isDefault == null ? true : PR.isDefault == false)
								&& (!isNegativeStockBarcode || PR.Qty < 0)
								)
								).OrderBy(x => x.id).ToList();
			if (blnExcludeZeroStock && !isNegativeStockBarcode)
			{
				entProductRates = entProductRates.Where(x => (x.Balance ?? 0) > 0).ToList();
			}
			return entProductRates;
		}

		public void ApplyInventoryDTLToProductRate(IInventoryHDR invtHDR, decimal dcmCF, ProductRates prate, IInventoryDTL2 invtDTL, ENMVMTTransactionType transType, decimal dcmQty)
		{
			decimal dcmExRate = (invtHDR.ExRate ?? 1);
			prate.ContextID = (invtHDR.ContextID ?? 0);
			prate.LocationID = invtHDR.LocationID;
			prate.LoginUserID = invtHDR.LoginUserID;
			prate.FK_ProductID = invtDTL.FK_ProductID;
			prate.FK_BatchID = invtDTL.FK_BatchID;
			prate.FK_RateID = invtDTL.FK_RateID;
			prate.FK_UnitID = invtDTL.FK_UnitID;
			prate.UserType1 = invtDTL.UserType1;
			prate.UserType2 = invtDTL.UserType2;
			prate.UserType3 = invtDTL.UserType3;
			prate.UserType4 = invtDTL.UserType4;
			prate.Qty = dcmQty;
			if (transType.IsPurchaseRateTransaction())
			{
				prate.PurchaseRate = invtDTL.Rate * dcmExRate / dcmCF;
				prate.SalesRate = invtDTL.SalesRate * dcmExRate / dcmCF;
				if (invtDTL.Qty + (invtDTL.FreeQty ?? 0) > 0)
				{
					prate.Cost = (invtDTL.TaxableAmount ?? invtDTL.Amount) / (invtDTL.Qty + (invtDTL.FreeQty ?? 0)) * dcmExRate / dcmCF;
				}
			}
			else
			{
				if (transType == ENMVMTTransactionType.BundlingHDR || transType == ENMVMTTransactionType.UnBundlingHDR)
				{
					prate.PurchaseRate = ((BundlingHDR)invtDTL).Cost * dcmExRate / dcmCF;
				}
				prate.SalesRate = invtDTL.Rate * dcmExRate / dcmCF;
			}

		}
		public void ApplyBarcodeTransaction(atACCContextEntities db, int iContextID, BarcodeTransaction barcodeTransaction, int PrateID, ENMVMTTransactionType transType, IInventoryHDR hdr, int DtlID, decimal dcmQty, int? iBarcode)
		{
			bool blnNewRecord = false;
			if (barcodeTransaction == null)
			{
				barcodeTransaction = new BarcodeTransaction();
				blnNewRecord = true;
			}
			barcodeTransaction.ContextID = iContextID;
			barcodeTransaction.LocationID = hdr.LocationID;
			barcodeTransaction.LoginUserID = hdr.LoginUserID;
			barcodeTransaction.FK_ProductRateID = PrateID;
			barcodeTransaction.FK_TransactionTypeID = (int)transType;
			barcodeTransaction.FK_TransactionID = hdr.id;
			barcodeTransaction.FK_TransactionDTLID = DtlID;
			barcodeTransaction.Qty = dcmQty;
			if (blnNewRecord)
			{
				db.BarcodeTransactions.AddObject(barcodeTransaction);
			}
			else
			{
				db.ObjectStateManager.ChangeObjectState(barcodeTransaction, EntityState.Modified);
			}
		}
		public void DeleteCurrentBarcodeTrans(ref atACCContextEntities db, int iContextID, int HdrID, int dtlid, ENMVMTTransactionType TransactionType)
		{
			//List<BarcodeTransaction> entbarcodeTransactions = db.BarcodeTransactions.Where(
			//	x => x.FK_TransactionID == HdrID
			//	&& x.FK_TransactionDTLID == dtlid
			//	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entbarcodeTransactions)
			//{
			//	db.DeleteObject(barcodeTrans);
			//}

			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", HdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", dtlid));

			sqlh.ExecuteProcedure("sp_DeleteCurrentBarcodeTransaction", sqlParameters);
		}
		public void DeleteBarcodeTrans(ref atACCContextEntities db, int iContextID, int HdrID, ENMVMTTransactionType TransactionType)
		{
			//RevertPreviousQty(ref db, iContextID, HdrID, TransactionType);
			//List<BarcodeTransaction> entbarcodeTransactions = db.BarcodeTransactions.Where(x => x.FK_TransactionID == HdrID
			//	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entbarcodeTransactions)
			//{
			//	db.DeleteObject(barcodeTrans);
			//}
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", HdrID));

			sqlh.ExecuteProcedure("sp_DeleteBarcodeTransaction", sqlParameters);
		}
		public void RevertPreviousQty(ref atACCContextEntities db, int iContextID, int iHdrID, ENMVMTTransactionType TransactionType)
		{
			//List<BarcodeTransaction> entBarcodeTransaction = db.BarcodeTransactions.Where(x => x.FK_TransactionID == iHdrID && x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entBarcodeTransaction)
			//{
			//	decimal dcmQty = barcodeTrans.Qty.ToDecimal();
			//	ProductRates prate = db.ProductRates.Where(x => x.id == barcodeTrans.FK_ProductRateID).SingleOrDefault();
			//	if (prate != null)
			//	{
			//		prate.Balance -= dcmQty;
			//		db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//	}
			//}

			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));

			sqlh.ExecuteProcedure("sp_RevertPreviousQty", sqlParameters);
		}
		public void RevertCurrentPreviousQty(ref atACCContextEntities db, int iContextID, int iHdrID, int iDtlID, ENMVMTTransactionType TransactionType)
		{
			//List<BarcodeTransaction> entBarcodeTransaction = db.BarcodeTransactions.Where(x =>
			//	x.FK_TransactionID == iHdrID
			//	&& x.FK_TransactionDTLID == iDtlID
			//	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entBarcodeTransaction)
			//{
			//	decimal dcmQty = barcodeTrans.Qty.ToDecimal();
			//	ProductRates prate = db.ProductRates.Where(x => x.id == barcodeTrans.FK_ProductRateID).SingleOrDefault();
			//	if (prate != null)
			//	{
			//		prate.Balance -= dcmQty;
			//		db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//	}
			//}

			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", iDtlID));

			sqlh.ExecuteProcedure("sp_RevertCurrentPreviousQty", sqlParameters);
		}
		public void UpdateReferenceBarcodeRates(int iHdrID, int iDtlID, ENMVMTTransactionType TransactionType, bool IsDelete)
		{
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", iDtlID));
			sqlParameters.Add(new SqlParameter("IsDelete", IsDelete));

			sqlh.ExecuteProcedure("sp_UpdateReferenceBarcodeRates", sqlParameters);
		}
		public void CreateNewBarcode(int RowCount, ref atACCContextEntities db, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL, ENMVMTTransactionType transType)
		{
			SerialHelper.SaveSerialNos(ref db, transType, invtHDR, invtDTL);

			bool blnIsInventoryPosted = IsInventoryAlreadyPosted(transType, invtDTL);
			decimal dcmCost = 0;
			bool blnUpdateRate = false;
			if (transType == ENMVMTTransactionType.BundlingHDR || transType == ENMVMTTransactionType.UnBundlingHDR)
			{
				dcmCost = ((BundlingHDR)invtDTL).Cost.ToDecimal();
			}
			if (transType == ENMVMTTransactionType.PurchaseOrder && GlobalFunctions.blnUpdatePurchaseRatefromPurchaseOrder)
			{
				blnUpdateRate = true;
			}
			else
			{
				if (transType.IsPurchaseRateTransaction() && GlobalFunctions.blnUpdatePurchaseRatefromPurchaseInvoice) { blnUpdateRate = true; }
				else if (transType.IsSalesRateTransaction() && GlobalFunctions.blnUpdateSalesRatefromSalesInvoice) { blnUpdateRate = true; }
			}
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
			sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
			sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
			sqlParameters.Add(new SqlParameter("DepoBranchID", (invtDTL.FK_DepoBranchID ?? invtHDR.FK_DepoBranchID).ToInt32()));
			sqlParameters.Add(new SqlParameter("CashAccountID", invtHDR.FK_CashAccountID.ToInt32()));

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)transType));
			sqlParameters.Add(new SqlParameter("TransID", invtHDR.id));
			sqlParameters.Add(new SqlParameter("TransDtlID", invtDTL.id));
			sqlParameters.Add(new SqlParameter("ProductID", invtDTL.FK_ProductID.ToInt32()));

			sqlParameters.Add(new SqlParameter("BatchID", invtDTL.FK_BatchID.ToInt32()));
			sqlParameters.Add(new SqlParameter("UnitID", invtDTL.FK_UnitID.ToInt32()));
			sqlParameters.Add(new SqlParameter("RateID", invtDTL.FK_RateID.ToInt32()));
			sqlParameters.Add(new SqlParameter("UserType1", (invtDTL.UserType1 ?? "")));
			sqlParameters.Add(new SqlParameter("UserType2", (invtDTL.UserType2 ?? "")));

			sqlParameters.Add(new SqlParameter("UserType3", (invtDTL.UserType3 ?? "")));
			sqlParameters.Add(new SqlParameter("UserType4", (invtDTL.UserType4 ?? "")));
			sqlParameters.Add(new SqlParameter("Qty", invtDTL.Qty.ToDecimal()));
			sqlParameters.Add(new SqlParameter("Free", invtDTL.FreeQty.ToDecimal()));
			sqlParameters.Add(new SqlParameter("Rate", invtDTL.Rate.ToDecimal()));
			sqlParameters.Add(new SqlParameter("InclRate", invtDTL.InclusiveRate.ToDecimal()));

			sqlParameters.Add(new SqlParameter("Cost", dcmCost));
			sqlParameters.Add(new SqlParameter("SalesRate", invtDTL.SalesRate.ToDecimal()));
			sqlParameters.Add(new SqlParameter("Amount", invtDTL.Amount.ToDecimal()));
			sqlParameters.Add(new SqlParameter("TaxableAmt", invtDTL.TaxableAmount.ToDecimal()));
			sqlParameters.Add(new SqlParameter("ExRate", (invtHDR.ExRate.ToDecimal() == 0 ? 1 : invtHDR.ExRate.ToDecimal())));

			sqlParameters.Add(new SqlParameter("Barcode", invtDTL.iBarcode.ToInt32()));
			sqlParameters.Add(new SqlParameter("UnitwiseRate", GlobalFunctions.blnUnitWiseRate));
			sqlParameters.Add(new SqlParameter("UpdateRate", blnUpdateRate));
			sqlParameters.Add(new SqlParameter("InclusiveRateinSales", GlobalFunctions.blnInclusiveRateInSales));
			sqlParameters.Add(new SqlParameter("InclusiveRateinPurchase", GlobalFunctions.blnInclusiveRateInPurchase));
			sqlParameters.Add(new SqlParameter("IsInventoryPosted", blnIsInventoryPosted));

			sqlh.ExecuteProcedure("sp_CreateBarcode", sqlParameters);

			#region Old Code
			//         if (IsInventoryAlreadyPosted(transType, invtDTL)) { return; }

			//         bool blnNewRecord = false;
			//         int iContextID = (invtHDR.ContextID ?? 0);
			//         int iHdrID = invtHDR.id;
			//         int iProductID = invtDTL.FK_ProductID.toInt32();
			//         int iInitialRow = -999999;
			//         //ProductRates prate;
			//         decimal dcmCF = GetUnitCF(db, invtDTL.FK_ProductID, invtDTL.FK_UnitID);
			//         decimal dcmInitialBaseQty = (invtDTL.Qty.ToDecimal() + invtDTL.FreeQty.ToDecimal()) * dcmCF;
			//         decimal dcmCurrentQty = (dcmInitialBaseQty);
			//         BarcodeTransaction barcodeTrans = db.BarcodeTransactions.Where(x => x.FK_TransactionID == iHdrID
			//            && x.FK_TransactionDTLID == invtDTL.id && x.FK_TransactionTypeID == (int)transType).FirstOrDefault();
			//         blnNewRecord = barcodeTrans == null ? true : false;
			//         #region Barcode In
			//         #region PI,OS,MR, BundleHdr, UnBundleDtl, ProductOS
			//         // Always Generate New Barcode
			//         if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.OpeningStock
			//             || transType == ENMVMTTransactionType.MaterialReceipt || transType == ENMVMTTransactionType.BundlingHDR
			//             || transType == ENMVMTTransactionType.UnBundlingDTL || transType == ENMVMTTransactionType.ProductOpeningStock
			//             )
			//         {
			//             #region ProductRates
			//             // Add/Update Productrate
			//             ProductRates prate;
			//             if (blnNewRecord)
			//             {
			//                 prate = new ProductRates();
			//                 ApplyInventoryDTLToProductRate(invtHDR, dcmCF, prate, invtDTL, transType, dcmInitialBaseQty);
			//                 prate.Balance = dcmInitialBaseQty;
			//                 prate.id = (RowCount + iInitialRow);
			//                 db.ProductRates.AddObject(prate);
			//             }
			//             else
			//             {
			//                 int iProductRateID = barcodeTrans.FK_ProductRateID.toInt32();
			//                 prate = db.ProductRates.Where(x => x.id == iProductRateID).SingleOrDefault();
			//                 ApplyInventoryDTLToProductRate(invtHDR, dcmCF, prate, invtDTL, transType, dcmInitialBaseQty);
			//                 prate.Balance = prate.Balance.ToDecimal() + (dcmInitialBaseQty);
			//                 db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//             }
			//             #endregion

			//             #region BarcodeTransactions
			//             // Add/Update BarcodeTransaction
			//             ApplyBarcodeTransaction(db, iContextID, barcodeTrans, prate.id, transType, invtHDR, invtDTL.id, dcmInitialBaseQty, invtDTL.iBarcode);
			//             #endregion
			//         }
			//         #endregion
			//         #region SR,EX, Stock Receive
			//         // Get Barcode from previous transaction
			//         else if (transType == ENMVMTTransactionType.SalesReturn || transType == ENMVMTTransactionType.Excess
			//                 || transType == ENMVMTTransactionType.StockReceive)
			//         {
			//             if (invtDTL.iBarcode != null && IsBarcodeIsProductRateID(db, invtDTL.iBarcode)) //Using Barcode
			//             {
			//                 #region ProductRates
			//                 // Update Productrate
			//                 ProductRates prate = db.ProductRates.Where(x => x.id == invtDTL.iBarcode).SingleOrDefault();
			//                 prate.Balance = prate.Balance.ToDecimal() + dcmInitialBaseQty;
			//                 db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//                 #endregion

			//                 #region BarcodeTransaction
			//                 // Add/Update BarcodeTransaction                  
			//                 ApplyBarcodeTransaction(db, iContextID, barcodeTrans, prate.id, transType, invtHDR, invtDTL.id, dcmInitialBaseQty, invtDTL.iBarcode);
			//                 #endregion
			//             }
			//             else
			//             {
			//                 #region ProductRates
			//                 // Add / Update First ProductRates In Db
			//                 ProductRates prate;
			//                 List<ProductRates> entProductRates = getProductRatesInDb(ref db, invtHDR, invtDTL, false);
			//                 if (entProductRates.Count > 0)
			//                 {
			//                     prate = entProductRates.First();
			//                     prate.Balance = prate.Balance.ToDecimal() + (dcmInitialBaseQty);
			//                     db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);

			//                 }
			//                 else
			//                 {
			//                     prate = new ProductRates();
			//                     ApplyInventoryDTLToProductRate(invtHDR, dcmCF, prate, invtDTL, transType, dcmInitialBaseQty);
			//                     prate.Balance = dcmInitialBaseQty;
			//                     prate.id = (RowCount + iInitialRow);
			//                     db.ProductRates.AddObject(prate);

			//                 }
			//                 #endregion

			//                 #region BarcodeTransaction
			//                 //Add/Update BarcodeTransaction				                
			//                 ApplyBarcodeTransaction(db, iContextID, barcodeTrans, prate.id, transType, invtHDR, invtDTL.id, dcmInitialBaseQty, invtDTL.iBarcode);
			//                 #endregion
			//             }
			//         }
			//         #endregion
			//         #endregion
			//         #region Barcode Out
			//         #region Sales,DN,Shortage,Damage,CounterSales,POS,PurchaseReturn,StockTransfer, BundlingDtl, UnBundlingHdr
			//         else if (transType == ENMVMTTransactionType.Sales || transType == ENMVMTTransactionType.DeliveryNote
			//             || transType == ENMVMTTransactionType.Shortage || transType == ENMVMTTransactionType.Damage
			//             || transType == ENMVMTTransactionType.CounterSales || transType == ENMVMTTransactionType.POS
			//             || transType == ENMVMTTransactionType.PurchaseReturn || transType == ENMVMTTransactionType.StockTransfer
			//             || transType == ENMVMTTransactionType.BundlingDTL || transType == ENMVMTTransactionType.UnBundlingHDR)
			//         {
			//             List<BarcodeTransaction> oldBarcodeTrans = db.BarcodeTransactions.Where(x => x.FK_TransactionID == iHdrID
			//            && x.FK_TransactionDTLID == invtDTL.id && x.FK_TransactionTypeID == (int)transType).ToList();

			//             dcmCurrentQty = dcmInitialBaseQty;
			//             if (invtDTL.iBarcode != null && IsBarcodeIsProductRateID(db, invtDTL.iBarcode)) // Read Using Barcode
			//             {
			//                 #region ProductRates
			//                 // Update Productrate
			//                 ProductRates prate;
			//                 prate = db.ProductRates.Where(x => x.id == invtDTL.iBarcode).SingleOrDefault();
			//                 prate.Balance = prate.Balance.ToDecimal() - dcmCurrentQty;
			//                 db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//                 #endregion

			//                 #region BarcodeTransaction
			//                 //Add/Update BarcodeTransaction
			//                 barcodeTrans = oldBarcodeTrans.FirstOrDefault();
			//                 oldBarcodeTrans.Remove(barcodeTrans);
			//                 ApplyBarcodeTransaction(db, iContextID, barcodeTrans, prate.id, transType, invtHDR, invtDTL.id, dcmCurrentQty * -1, invtDTL.iBarcode);
			//                 dcmCurrentQty = 0;
			//                 #endregion
			//             }
			//             if (dcmCurrentQty > 0) // Decrease FIFO
			//             {

			//                 decimal dcmCurrentBalance = 0;

			//                 //DeleteCurrentBarcodeTrans(ref db, iContextID, iHdrID, invtDTL.id, transType);
			//                 //barcodeTrans = null;

			//                 List<ProductRates> entProductRates = getProductRatesInDb(ref db, invtHDR, invtDTL, true);
			//                 foreach (ProductRates productRate in entProductRates)
			//                 {
			//                     if ((productRate.Balance ?? 0) <= 0)
			//                     {
			//                         continue;
			//                     }
			//                     if (dcmCurrentQty > productRate.Balance)
			//                     {
			//                         #region ProductRates
			//                         // Update Productrate
			//                         dcmCurrentBalance = productRate.Balance.ToDecimal();
			//                         dcmCurrentQty = dcmCurrentQty - dcmCurrentBalance;
			//                         productRate.Balance = 0;
			//                         db.ObjectStateManager.ChangeObjectState(productRate, EntityState.Modified);
			//                         #endregion

			//                         #region BarcodeTransactions                         
			//                         //Add/Update BarcodeTransaction
			//                         barcodeTrans = oldBarcodeTrans.FirstOrDefault();
			//                         oldBarcodeTrans.Remove(barcodeTrans);
			//                         ApplyBarcodeTransaction(db, iContextID, barcodeTrans, productRate.id, transType, invtHDR, invtDTL.id, dcmCurrentBalance * -1, invtDTL.iBarcode);
			//                         #endregion
			//                     }
			//                     else if (dcmCurrentQty <= productRate.Balance)
			//                     {
			//                         #region ProductRates
			//                         // Update Productrate
			//                         productRate.Balance = productRate.Balance - dcmCurrentQty;
			//                         db.ObjectStateManager.ChangeObjectState(productRate, EntityState.Modified);
			//                         #endregion

			//                         #region BarcodeTransactions                            
			//                         //Add/Update BarcodeTransaction		
			//                         barcodeTrans = oldBarcodeTrans.FirstOrDefault();
			//                         oldBarcodeTrans.Remove(barcodeTrans);
			//                         ApplyBarcodeTransaction(db, iContextID, barcodeTrans, productRate.id, transType, invtHDR, invtDTL.id, dcmCurrentQty * -1, invtDTL.iBarcode);
			//                         dcmCurrentQty = 0;
			//                         #endregion

			//                         break;
			//                     }
			//                 }

			//                 if (dcmCurrentQty > 0) // Negetive Stock
			//                 {
			//                     #region ProductRates
			//                     ProductRates prate = getProductRatesInDb(ref db, invtHDR, invtDTL, true, true).FirstOrDefault();
			//                     if (prate == null)
			//                     {
			//                         prate = new ProductRates();
			//                         prate.PurchaseRate = GetDefaultRate(db, invtDTL.FK_ProductID.ToInt32()).PurchaseRate;
			//                         ApplyInventoryDTLToProductRate(invtHDR, dcmCF, prate, invtDTL, transType, dcmCurrentQty * -1);
			//                         prate.Balance = dcmCurrentQty * -1;
			//                         prate.id = (RowCount + iInitialRow);
			//                         db.ProductRates.AddObject(prate);
			//                     }
			//                     else
			//                     {
			//                         prate.Balance += dcmCurrentQty * -1;
			//                         db.ObjectStateManager.ChangeObjectState(prate, EntityState.Modified);
			//                     }
			//                     #endregion

			//                     #region BarcodeTransactions
			//                     //Add/Update BarcodeTransaction
			//                     barcodeTrans = oldBarcodeTrans.FirstOrDefault();
			//                     oldBarcodeTrans.Remove(barcodeTrans);
			//                     ApplyBarcodeTransaction(db, iContextID, barcodeTrans, prate.id, transType, invtHDR, invtDTL.id, dcmCurrentQty * -1, invtDTL.iBarcode);
			//                     #endregion
			//                 }
			//             }
			//             foreach (BarcodeTransaction item in oldBarcodeTrans)
			//             {
			//                 db.DeleteObject(item);
			//             }

			//         }

			//#endregion
			//#endregion

			//UpdateRate(db, invtDTL, transType, (invtHDR.ExRate ?? 1), blnNewRecord);
			#endregion
		}
		public List<BarcodeTransaction> GetBarcodes(atACCContextEntities db, ENMVMTTransactionType transType, int? iTransHDRID, int? iTransDTLID)
		{
			return db.BarcodeTransactions.Where(x =>
												x.FK_TransactionDTLID == iTransDTLID &&
												x.FK_TransactionID == iTransHDRID &&
												x.FK_TransactionTypeID == (int)transType
												).ToList();
		}
		public bool IsBarcodeIsProductRateID(atACCContextEntities db, int? iBarcode)
		{
			return db.ProductRates.Where(x => x.id == iBarcode).Any();
		}
		public string getPriceCodeFromRate(string sRate)
		{
			atACCContextEntities db = atContext.CreateContext();
			List<PriceCode> entPriceCodes = db.PriceCodes.ToList();
			string spriceCode = sRate.Replace(".", entPriceCodes.Where(x => x.Digit == ".").SingleOrDefault().Code)
				.Replace("0", entPriceCodes.Where(x => x.Digit == "0").SingleOrDefault().Code)
				.Replace("1", entPriceCodes.Where(x => x.Digit == "1").SingleOrDefault().Code)
				.Replace("2", entPriceCodes.Where(x => x.Digit == "2").SingleOrDefault().Code)
				.Replace("3", entPriceCodes.Where(x => x.Digit == "3").SingleOrDefault().Code)
				.Replace("4", entPriceCodes.Where(x => x.Digit == "4").SingleOrDefault().Code)
				.Replace("5", entPriceCodes.Where(x => x.Digit == "5").SingleOrDefault().Code)
				.Replace("6", entPriceCodes.Where(x => x.Digit == "6").SingleOrDefault().Code)
				.Replace("7", entPriceCodes.Where(x => x.Digit == "7").SingleOrDefault().Code)
				.Replace("8", entPriceCodes.Where(x => x.Digit == "8").SingleOrDefault().Code)
				.Replace("9", entPriceCodes.Where(x => x.Digit == "9").SingleOrDefault().Code);
			return spriceCode;
		}
		public string GetMaxBatchBarcode()
		{
			decimal dcmMaxCode = 1;
			using (atACCContextEntities db = atContext.CreateContext())
			{
				List<string> barcodes = (from bach in db.ProductBatches
										 join pr in db.ProductRates on bach.FK_ProductID equals pr.FK_ProductID
										 where bach.id == pr.FK_BatchID && pr.isDefault == true
										 select pr.BatchBarcode).ToList();
				if (barcodes.Count <= 0) { barcodes.Add("0"); }
				dcmMaxCode = barcodes.Max(x => x.ToDecimal()) + 1;
			}
			return dcmMaxCode.ToString();
		}
		#endregion
		#region Account Related
		public static int iAnalysisPostCounter = -1;
		public decimal getStockValue(DateTime dtAsonDate, int iDepoID, int iProductID, int iGroupID,int iIgnoreZeroStock)
		{
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("AsOnDate", dtAsonDate));
			sqlParameters.Add(new SqlParameter("DepoID", iDepoID));
			sqlParameters.Add(new SqlParameter("ProductID", iProductID));
			sqlParameters.Add(new SqlParameter("GroupID", iGroupID));
            sqlParameters.Add(new SqlParameter("IgnoreZeroStock", iIgnoreZeroStock));
			DataSet ds = sqlh.ExecuteProcedure("SP_GetStockValue", sqlParameters);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return ds.Tables[0].Rows[0]["StockValue"].ToString().ToDecimal();
			}
			else
			{
				return 0;
			}
		}
		public decimal getStockValue(DateTime dtAsonDate, int iDepoID, int iProductID, int iGroupID, int iIgnoreZeroStock, bool blnAnalysisWise = false, int iAnalysisTypeID = 0, int iAnalysisValueID = 0)
		{
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("AsOnDate", dtAsonDate));
			sqlParameters.Add(new SqlParameter("DepoID", iDepoID));
			sqlParameters.Add(new SqlParameter("ProductID", iProductID));
			sqlParameters.Add(new SqlParameter("GroupID", iGroupID));
			sqlParameters.Add(new SqlParameter("IgnoreZeroStock", iIgnoreZeroStock));
			sqlParameters.Add(new SqlParameter("AnalysisWise", blnAnalysisWise));
			sqlParameters.Add(new SqlParameter("AnalysisTypeID", iAnalysisTypeID));
			sqlParameters.Add(new SqlParameter("AnalysisValueID", iAnalysisValueID));
			DataSet ds = sqlh.ExecuteProcedure("SP_GetStockValue", sqlParameters);
			if (ds.Tables[0].Rows.Count > 0)
			{
				return ds.Tables[0].Rows[0]["StockValue"].ToString().ToDecimal();
			}
			else
			{
				return 0;
			}
		}
		public int? getStateCodeOfAccount(int _accID)
        {
            atACCContextEntities db = atContext.CreateContext();
            string sCompanyStateCode = db.Companies.Select(x => x.GSTNumber).SingleOrDefault();
            int _StateCode;
            Supplier supp = db.Suppliers.Where(x => x.FK_Account == _accID).SingleOrDefault();
            if (supp != null)
            {
                SupplierDTL suppDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == supp.id).SingleOrDefault();
                if (suppDtl.FK_StateCode != null)
                {
                    _StateCode = suppDtl.FK_StateCode.ToInt32();
                    return _StateCode;
                }
            }
            Party party = db.Parties.Where(x => x.FK_Account == _accID).SingleOrDefault();
            if (party != null)
            {
                PartyDTL partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).SingleOrDefault();
                if (partyDtl.FK_StateCode != null)
                {
                    _StateCode = partyDtl.FK_StateCode.toInt32();
                    return _StateCode;
                }
            }
            return null;
        }
		public int? getGSTTypeOfAccount(int accID, List<MasterValue> dataSource)
		{
			atACCContextEntities db = atContext.CreateContext();
			string sCompanyStateCode = db.Companies.Select(x => x.GSTNumber).SingleOrDefault();
			int[] intraB2B = new int[] { 315, 377, 393, 394 };
			int[] intraB2C = new int[] { 316, 399, 400, 378 };
			int[] interB2B = new int[] { 317, 379, 395, 396 };
			int[] interB2C = new int[] { 318, 398, 397, 380 };

			Supplier supp = db.Suppliers.Where(x => x.FK_Account == accID).SingleOrDefault();
			if (supp != null)
			{
				SupplierDTL suppDtl = db.SupplierDTLs.Where(x => x.FK_SupplierID == supp.id).SingleOrDefault();
				if (suppDtl != null)
				{
                    MasterValue mv = db.MasterValues.Where(x => x.id == suppDtl.FK_StateCode && suppDtl.FK_StateCode != (int)ENMVStateCodesIndia.None).SingleOrDefault();
					if (mv != null)
					{
						string sAccStateCode = mv.Description;
						if (sCompanyStateCode.Substring(0, 2) == sAccStateCode.Substring(0, 2)) //Intra-State B2B
						{
							mv = dataSource.Where(x => intraB2B.Contains(x.id)).SingleOrDefault();
							if (mv != null)
							{
								return mv.id;
							}
						}
						else  //Inter-State B2B
						{
							mv = dataSource.Where(x => interB2B.Contains(x.id)).SingleOrDefault();
							if (mv != null)
							{
								return mv.id;
							}
						}
					}
				}
			}

			Party party = db.Parties.Where(x => x.FK_Account == accID).SingleOrDefault();
			if (party != null)
			{
				PartyDTL partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == party.id).SingleOrDefault();
				if (partyDtl != null)
				{
                    MasterValue mv = db.MasterValues.Where(x => x.id == partyDtl.FK_StateCode && partyDtl.FK_StateCode != (int)ENMVStateCodesIndia.None).SingleOrDefault();
					if (mv != null)
					{
						string sAccStateCode = mv.Description;
						if (sCompanyStateCode.Substring(0, 2) == sAccStateCode.Substring(0, 2)) //Intra-State B2B
						{
							mv = dataSource.Where(x => intraB2B.Contains(x.id)).SingleOrDefault();
							if (mv != null)
							{
								return mv.id;
							}
						}
						else  //Inter-State B2B
						{
							mv = dataSource.Where(x => interB2B.Contains(x.id)).SingleOrDefault();
							if (mv != null)
							{
								return mv.id;
							}
						}
					}
				}
			}

			return null;
		}
		public bool IsEditLocked(ENMVMTTransactionType _transType, DateTime dtVoucherDate, int transactionID)
		{
			bool blnLocked = false;
			atACCContextEntities db = atContext.CreateContext();
			if (db.EditLocks.Where(x => x.FK_TransactionType == (int)_transType
				&& x.FK_UserID == GlobalFunctions.LoginUserID).Any())
			{
				EditLock editLock = db.EditLocks.Where(x => x.FK_TransactionType == (int)_transType
				&& x.FK_UserID == GlobalFunctions.LoginUserID).FirstOrDefault();
				if (editLock != null)
				{
					switch (editLock.LockType)
					{
						case (int)ENEditLockLockType.UnLock:
							blnLocked = false;
							break;
						case (int)ENEditLockLockType.Lock:
							blnLocked = true;
							break;
						case (int)ENEditLockLockType.UptoDate:
							if (dtVoucherDate.ToEnd() <= editLock.LockUpToDate.ToDateTime().ToEnd())
							{
								blnLocked = true;
							}
							else
							{
								blnLocked = false;
							}
							break;
						case (int)ENEditLockLockType.EntriesBeforeDays:
							if ((DateTime.Now - dtVoucherDate).TotalDays > editLock.BeforeDays)
							{
								blnLocked = true;
							}
							else
							{
								blnLocked = false;
							}
							break;

					}
				}
			}

			if(blnLocked)
            {
                EditUnLock unLock = db.EditUnLocks.Where(x =>
                                    x.FK_UserID == GlobalFunctions.LoginUserID &&
                                    x.FK_TransactionType == (int)_transType &&
                                    x.FK_TransactionID == transactionID &&
                                    x.NoofEdit > 0).FirstOrDefault();
                if (unLock != null) { blnLocked = false; }
            }

			return blnLocked;
		}
		public void UpdateEditUnlock(atACCContextEntities db, ENMVMTTransactionType transType, int transactionID)
        {
            EditUnLock unLock = db.EditUnLocks.Where(x =>
                                    x.FK_UserID == GlobalFunctions.LoginUserID &&
                                    x.FK_TransactionType == (int)transType &&
                                    x.FK_TransactionID == transactionID &&
                                    x.NoofEdit > 0).FirstOrDefault();
            if (unLock != null)
            {
                unLock.NoofEdit -= 1;
                db.ObjectStateManager.ChangeObjectState(unLock, EntityState.Modified);
            }
        }
		public int GetCompanyCurrency()
		{
			atACCContextEntities db = atContext.CreateContext();
			return db.Companies.Single().FK_Currency.Value;
		}
		public decimal getAccountBalance(int AccountID, DateTime dtAsonDate, bool IncludeAsonDate)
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
		public decimal getAccountBalance(int AccountID, DateTime dtFromDate, DateTime dtToDate)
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
		public decimal getAccountBalance(int AccountID)
		{
			//string sql = @"select sum(isnull(dtl.HomeCurrencyAmount,0)) from TB_ANI_VoucherHDR hdr
			//	inner join TB_ANI_VoucherDTL dtl on hdr.id = dtl.FK_VoucherHDRID
			//	where dtl.FK_AccountID = '" + AccountID + "' ";
			SqlHelper _sqlhelper = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>
			{
				new SqlParameter("@AccountID", AccountID)
			};
			DataSet ds = _sqlhelper.ExecuteProcedure("SPGetAccountBalance", sqlParameters);
			return ds.Tables[0].Rows[0][0].ToString2().ToDecimal();
		}
		public decimal getAccountBalance(int AccountID, int VoucherHdrIDExclude)
		{
			using (atACCContextEntities db = atContext.CreateContext())
			{
				return db.VoucherDTLs.Where(x => x.FK_AccountID == AccountID && x.FK_VoucherHDRID != VoucherHdrIDExclude).Sum(x => x.HomeCurrencyAmount).ToDecimal();
			}
		}
        public decimal getAccountBalance(int AccountID, DateTime dtAsonDate, int VoucherHdrIDExclude)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                return (from hdr in db.VoucherHDRs
                        join dtl in db.VoucherDTLs on hdr.id equals dtl.FK_VoucherHDRID
                        where EntityFunctions.TruncateTime(hdr.VoucherDate) <= dtAsonDate.Date
                        && dtl.FK_AccountID == AccountID
                        && hdr.id != VoucherHdrIDExclude
                        select dtl.HomeCurrencyAmount).Sum().ToDecimal();
            }
        }
        public decimal getBankOpeningBalance(int AccountID, DateTime dtAsonDate)
        {
            
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>
            {
                new SqlParameter("@BankID", AccountID),
                new SqlParameter("@AsOnDate", dtAsonDate),
                new SqlParameter("@BranchID", GlobalFunctions.LoginLocationID)
            };
            DataSet ds = _sqlhelper.ExecuteProcedure("SPGetBankBalance", sqlParameters);
            return ds.Tables[0].Rows[0][0].ToString2().ToDecimal();
        }

        public void UpdatePartyBalanceInTransactionHDR(ENMVMTTransactionType transType, int iTransID)
		{
			atACCContextEntities db = atContext.CreateContext();
            decimal PartyBalance = 0;
            int TransactionTypeID = 0; 
            int TransactionID =0;
			switch (transType)
			{
                
				case ENMVMTTransactionType.Sales:
					{
						SalesHDR hdr = db.SalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 1; TransactionID = hdr.id;
						}
						break;
					}
				case ENMVMTTransactionType.CounterSales:
					{
						CounterSalesHDR hdr = db.CounterSalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 2; TransactionID = hdr.id;
						}
						break;
					}
				case ENMVMTTransactionType.FloorSales:
					{
						FloorSalesHDR hdr = db.FloorSalesHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 3; TransactionID = hdr.id;
						}
						break;
					}
				case ENMVMTTransactionType.DeliveryNote:
					{
						DeliveryNoteHDR hdr = db.DeliveryNoteHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 4; TransactionID = hdr.id;
						}
						break;
					}
				case ENMVMTTransactionType.SalesReturn:
					{
						SalesReturnHDR hdr = db.SalesReturnHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 5; TransactionID = hdr.id;
						}
						break;
					}

				case ENMVMTTransactionType.POS:
					{
						POSHDR hdr = db.POSHDRs.Where(x => x.id == iTransID).SingleOrDefault();
						if (hdr != null)
						{
                            PartyBalance = getAccountBalance(hdr.FK_CashAccountID.ToInt32());
                            TransactionTypeID = 6; TransactionID = hdr.id;
						}
						break;
					}
				default:
					break;
			}
            DataSet ds = new DataSet();
            SqlHelper sqlh = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("PartyBalance", PartyBalance));
            sqlParameters.Add(new SqlParameter("TransactionID", TransactionID));
            sqlParameters.Add(new SqlParameter("TransactionTypeID", TransactionTypeID));
            sqlh.ExecuteProcedure("SPUpdatePartyBalance", sqlParameters);
			db.SaveChanges();
		}
		public decimal getToDaysBalance(int AccountID, int VoucherHdrIDExclude, DateTime dtCurrentDate)
		{
			atACCContextEntities db = atContext.CreateContext();
			return (from hdr in db.VoucherHDRs
					join dtl in db.VoucherDTLs on hdr.id equals dtl.FK_VoucherHDRID
					where dtl.FK_AccountID == AccountID
					&& dtl.FK_VoucherHDRID != VoucherHdrIDExclude
					&& EntityFunctions.TruncateTime(hdr.VoucherDate) == EntityFunctions.TruncateTime(dtCurrentDate)
					select dtl).Sum(x => x.HomeCurrencyAmount).ToDecimal();

		}
		public MasterValue CreateMasterValueProject(ref atACCContextEntities db, int icontextID, string Name)
		{
			MasterValue mValue = new MasterValue();
			mValue.ContextID = icontextID;
			mValue.LoginUserID = GlobalFunctions.LoginUserID;
			mValue.LocationID = GlobalFunctions.LoginLocationID;
			mValue.Name = Name;
			mValue.Description = Name;
			mValue.isUserDefined = true;
			mValue.FK_MasterTypeID = (int)ENMasterTypeT4.Projects;
			db.MasterValues.AddObject(mValue);
			return mValue;
		}
		public void UpdateMasterValueProject(ref atACCContextEntities db, int icontextID, int MVId, string Name)
		{
			MasterValue mValue = db.MasterValues.Where(x => x.id == MVId).SingleOrDefault();
			mValue.ContextID = icontextID;
			mValue.LoginUserID = GlobalFunctions.LoginUserID;
			mValue.LocationID = GlobalFunctions.LoginLocationID;
			mValue.Name = Name;
			mValue.Description = Name;
			mValue.isUserDefined = true;
			mValue.FK_MasterTypeID = (int)ENMasterTypeT4.Projects;
			db.ObjectStateManager.ChangeObjectState(mValue, System.Data.EntityState.Modified);
			return;
		}
		public AccountLedger CreateAccount(ref atACCContextEntities db, int contextID, string AccountCode, string AccountName, int ParentID, int CurrencyID, int Status,string accountName2="")
		{

			AccountLedger ledger = new AccountLedger();
			//ledger.LedgerCode = AccountCode;
			ledger.LedgerCode = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AccountLedger, 0, 0, "");
			ledger.LedgerName = AccountName;
			ledger.LedgerName2 = accountName2 == null ? "" : accountName2;
			ledger.FK_AccountGroupID = ParentID;
			ledger.FK_CurrencyHDRID = CurrencyID;
			ledger.ContextID = contextID;
			ledger.LoginUserID = GlobalFunctions.LoginUserID;
			ledger.LocationID = GlobalFunctions.LoginLocationID;
			ledger.Status = Status;

			int iloginCurrency = db.Companies.Single().CurrencyHDR.id;
			var vexrates = from hdr in db.CurrencyHDRs
						   join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
						   where hdr.id == iloginCurrency && dtl.FK_DestinationCountryID == CurrencyID
						   select new { ExRate = dtl.ExRate };
			if (vexrates.ToList().Count > 0)
			{
				ledger.ExRate = vexrates.Single().ExRate;
			}
			else
			{
				ledger.ExRate = 1;
			}
			db.AccountLedgers.AddObject(ledger);

			return ledger;
		}

		public void UpdateAccount(ref atACCContextEntities db, int contextID, string AccountName, int ParentID, int CurrencyID, int Status, AccountLedger ledger,string accountName2="")
		{

			//AccountLedger ledger = db.AccountLedgers.Where(x => x.id == CurrentID).SingleOrDefault();
			ledger.LedgerName = AccountName;
			ledger.FK_AccountGroupID = ParentID;
			ledger.FK_CurrencyHDRID = CurrencyID;
			ledger.ContextID = contextID;
			ledger.LoginUserID = GlobalFunctions.LoginUserID;
			ledger.LocationID = GlobalFunctions.LoginLocationID;
			ledger.LedgerName2 = accountName2==null?"":accountName2;
			ledger.Status = Status;
			int iloginCurrency = db.Companies.Single().CurrencyHDR.id;
			var vexrates = from hdr in db.CurrencyHDRs
						   join dtl in db.CurrencyDTLs on hdr.id equals dtl.FK_CurrencyHdrID
						   where hdr.id == iloginCurrency && dtl.FK_DestinationCountryID == CurrencyID
						   select new { ExRate = dtl.ExRate };
			if (vexrates.ToList().Count > 0)
			{
				ledger.ExRate = vexrates.Single().ExRate;
			}
			else
			{
				ledger.ExRate = 1;
			}
			db.ObjectStateManager.ChangeObjectState(ledger, System.Data.EntityState.Modified);

			return;
		}
		public int? getAccountIDFromSupplier(int _SupplierID)
		{
			atACCContextEntities db = atContext.CreateContext();
			if (db.Suppliers.Where(x => x.id == _SupplierID).ToList().Count > 0)
			{
				return db.Suppliers.Where(x => x.id == _SupplierID).SingleOrDefault().FK_Account;
			}
			else
			{
				return 0;
			}
		}
		public int? getAccountIDFromParty(int _PartyID)
		{
			atACCContextEntities db = atContext.CreateContext();
			return db.Parties.Where(x => x.id == _PartyID).SingleOrDefault().FK_Account;
		}
		public string getLedNameFromAccountID(int _AccountID)
		{
			atACCContextEntities db = atContext.CreateContext();
			AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == _AccountID).SingleOrDefault();
			if (accountLedger != null)
				return accountLedger.LedgerName;
			else
				return "";
		}
		/// <summary>
		/// Fill Code, Name, Rate,InclusiveRate, Sales Rate, Qty and Default Unit
		/// </summary>
		/// <param name="iProductID"></param>
		/// <param name="invtDTL"></param>
		/// <param name="db"></param>
		/// <param name="TransactionType"></param>
		public void FillProductDetailsFromID(int iProductID, IInventoryDTL2 invtDTL, atACCContextEntities db, ENMVMTTransactionType TransactionType,int? ipartyID)
		{
			if (invtDTL != null)
			{
				Product objProduct = db.Products.Where(x => x.id == iProductID).Single();
				invtDTL.ProductCode = objProduct.Code;
				invtDTL.ProductName = objProduct.Name;
				invtDTL.FK_ProductID = iProductID;
				invtDTL.Qty = invtDTL.Qty == null ? 1 : invtDTL.Qty;
				invtDTL.SalesRate = GetDefaultRate(db, iProductID).SalesRate;
				if(GlobalFunctions.blnProductNameAsItemNote)
					invtDTL.ItemNote = objProduct.Name;
                ProductVRL _pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == iProductID).FirstOrDefault();
                if (_pvrl != null && invtDTL.FK_UnitID == null)  
				{
					if (TransactionType == ENMVMTTransactionType.Sales)
					{
						invtDTL.FK_UnitID = _pvrl.FK_DefaultSalesUnit;
					}
					else
					{
						invtDTL.FK_UnitID = _pvrl.FK_DefaultPurchaseUnit;
					}
				}
				invtDTL.Rate = SelectRateFromProduct(invtDTL, db, TransactionType, ipartyID);
				invtDTL.InclusiveRate = invtDTL.Rate;
			}

		}
		public ProductRates GetDefaultRate(atACCContextEntities db, int iProductID)
		{
			ProductRates productRate = db.ProductRates.Where(x =>
					x.FK_ProductID == iProductID &&
					x.FK_BatchID == null &&
					x.FK_RateID == null &&
					x.FK_UnitID == null &&
					x.isDefault == true
					).SingleOrDefault();
			return productRate == null ? new ProductRates() : productRate;
		}
		public ProductRates GetDefaultRate(atACCContextEntities db, int iProductID, int? iBatchID, int? iUnitID, int? iRateID)
		{
			List<ProductRates> productRates = db.ProductRates.Where(x =>
					x.FK_ProductID == iProductID &&
					x.isDefault == true
					).ToList();
			if (iBatchID != null && productRates.Any(x => x.FK_BatchID == iBatchID))
			{
				productRates = productRates.Where(x => x.FK_BatchID == iBatchID).ToList();
			}
			else
			{
				productRates = productRates.Where(x => x.FK_BatchID == null).ToList();
			}

			if (iRateID != null && productRates.Any(x => x.FK_RateID == iRateID))
			{
				productRates = productRates.Where(x => x.FK_RateID == iRateID).ToList();
			}
			else
			{
				productRates = productRates.Where(x => x.FK_RateID == null).ToList();
			}

			ProductRates productRate;
			if (iUnitID != null && productRates.Any(x => x.FK_UnitID == iUnitID))
			{
				productRate = productRates.Where(x => x.FK_UnitID == iUnitID).FirstOrDefault();
			}
			else
			{
				productRate = productRates.Where(x => x.FK_UnitID == null).FirstOrDefault();
				if (productRate != null && iUnitID != null)
				{
					decimal dcCF = GetUnitCF(db, iProductID, iUnitID);
					productRate.PurchaseRate = productRate.PurchaseRate * dcCF;
					productRate.SalesRate = productRate.SalesRate * dcCF;
					productRate.MRPRate = productRate.MRPRate * dcCF;
					productRate.MinimumSalesRate = productRate.MinimumSalesRate * dcCF;
				}
			}

			if (productRate == null)
			{
				productRate = new ProductRates();
			}
			return productRate;
		}
		public ProductRates GetDefaultBatchRate(atACCContextEntities db, int? iProductID, int? iBatchID)
		{
			ProductRates productRate = db.ProductRates.Where(x =>
					x.FK_ProductID == iProductID &&
					(x.FK_BatchID ?? 0) == (iBatchID ?? 0) &&
					x.FK_RateID == null &&
					x.FK_UnitID == null &&
					x.isDefault == true
					).SingleOrDefault();
			return productRate;
		}
		public ProductRates GetDefaultUnitRate(atACCContextEntities db, int? iProductID, int? iUnitID)
		{
			ProductRates productRate = db.ProductRates.Where(x =>
					x.FK_ProductID == iProductID &&
					x.FK_BatchID == null &&
					x.FK_RateID == null &&
					x.FK_UnitID == iUnitID &&
					x.isDefault == true
					).SingleOrDefault();
			return productRate;
		}
		public ProductRates GetDefaultMultiRate(atACCContextEntities db, int? iProductID, int? iRateID)
		{
			ProductRates productRate = db.ProductRates.Where(x =>
					x.FK_ProductID == iProductID &&
					x.FK_BatchID == null &&
					x.FK_RateID == iRateID &&
					x.FK_UnitID == null &&
					x.isDefault == true
					).SingleOrDefault();
			return productRate;
		}
        public List<AccountLedger> GetAllCashorPartyEntity(atACCContextEntities db)
        {
            List<AccountLedger> entCashorParty = GetAccountLedgers(27);
            entCashorParty = (entCashorParty)
                            .Union(from AL in db.AccountLedgers
                                   join PA in db.Parties on AL.id equals PA.FK_Account
                                   select AL)
                                   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                            .OrderBy(x => x.LedgerName)
                            .ToList();
            if (GlobalFunctions.blnSuppliersInSales)
            {
                entCashorParty = (entCashorParty)
                                .Union(from AL in db.AccountLedgers
                                       join SU in db.Suppliers on AL.id equals SU.FK_Account
                                       select AL)
                                .OrderBy(x => x.LedgerName)
                                .ToList();
            }
            if (GlobalFunctions.blnSalesToEmployee)
            {
                entCashorParty = (entCashorParty)
                                .Union(from AL in db.AccountLedgers
                                       join EMP in db.Employees on AL.id equals EMP.FK_Account
                                       select AL)
                                .OrderBy(x => x.LedgerName)
                                .ToList();
            }
            return entCashorParty;
        }
		public List<AccountLedger> GetCashorPartyEntity(atACCContextEntities db)
		{
			List<AccountLedger> entCashorParty = GetAccountLedgers(27);
			entCashorParty = (entCashorParty)
							.Union(from AL in db.AccountLedgers join PA in db.Parties on AL.id equals PA.FK_Account
								   where PA.Status == 1
								   select AL)
								   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
							.OrderBy(x => x.LedgerName)
							.ToList();
			if (GlobalFunctions.blnSuppliersInSales)
			{
				entCashorParty = (entCashorParty)
								.Union(from AL in db.AccountLedgers join SU in db.Suppliers on AL.id equals SU.FK_Account
									   where SU.Status == 1
									   select AL)
								.OrderBy(x => x.LedgerName)
								.ToList();
			}
			if (GlobalFunctions.blnSalesToEmployee)
			{
				entCashorParty = (entCashorParty)
								.Union(from AL in db.AccountLedgers
									   join EMP in db.Employees on AL.id equals EMP.FK_Account
									   where EMP.Status == 1
									   select AL)
								.OrderBy(x => x.LedgerName)
								.ToList();
			}
			return entCashorParty;
		}

		public List<AccountLedger> GetAllAccounts()
		{
			using (atACCContextEntities db = atContext.CreateContext())
			{
				return GetAllAccounts(db);
			}
		}
		public List<AccountLedger> GetAllAccounts(atACCContextEntities db)
		{
			List<AccountLedger> entLedgers = db.AccountLedgers
				.Where(x => (x.Visible ?? true) && (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
				.OrderBy(x => x.LedgerName).ToList();
			return entLedgers;
		}
        public List<AccountLedger> GetAllCashorSuppierEntity(atACCContextEntities db)
        {
            List<AccountLedger> entCashorParty;
            entCashorParty = (from AL in db.AccountLedgers where AL.FK_AccountGroupID == 27 select AL)
                            .Union(from AL in db.AccountLedgers
                                   join SU in db.Suppliers on AL.id equals SU.FK_Account
                                   select AL)
                                   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                            .OrderBy(x => x.LedgerName)
                            .ToList();
            if (GlobalFunctions.blnPartiesInPurchase)
            {
                entCashorParty = (entCashorParty)
                                .Union(from AL in db.AccountLedgers
                                       join PA in db.Parties on AL.id equals PA.FK_Account
                                       select AL)
                                .OrderBy(x => x.LedgerName)
                                .ToList();
            }
            return entCashorParty;
        }
		public List<AccountLedger> GetCashorSuppierEntity(atACCContextEntities db)
		{
			List<AccountLedger> entCashorParty;
			entCashorParty = (from AL in db.AccountLedgers where AL.FK_AccountGroupID == 27 select AL)
							.Union(from AL in db.AccountLedgers join SU in db.Suppliers on AL.id equals SU.FK_Account
								   where SU.Status == 1
								   select AL)
								   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || x.BuiltIn == true || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
							.OrderBy(x => x.LedgerName)
							.ToList();
			if (GlobalFunctions.blnPartiesInPurchase)
			{
				entCashorParty = (entCashorParty)
								.Union(from AL in db.AccountLedgers join PA in db.Parties on AL.id equals PA.FK_Account
									   where PA.Status == 1
									   select AL)
								.OrderBy(x => x.LedgerName)
								.ToList();
			}
			return entCashorParty;
		}
		public List<AccountLedger> GetAllPartyorSuppierEntity(atACCContextEntities db)
		{
			List<AccountLedger> entPartyorSupplier;
			entPartyorSupplier = (from AL in db.AccountLedgers join PA in db.Parties on AL.id equals PA.FK_Account select AL)
								.Union(from AL in db.AccountLedgers
									   join SU in db.Suppliers on AL.id equals SU.FK_Account
									   select AL)
									   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
								.OrderBy(x => x.LedgerName)
								.ToList();
			return entPartyorSupplier;
		}
		public List<AccountLedger> GetPartyorSuppierEntity(atACCContextEntities db)
		{
			List<AccountLedger> entPartyorSupplier;
            entPartyorSupplier = (from AL in db.AccountLedgers join PA in db.Parties on AL.id equals PA.FK_Account where PA.Status == 1 select AL)
								.Union(from AL in db.AccountLedgers join SU in db.Suppliers on AL.id equals SU.FK_Account
									   where SU.Status == 1
									   select AL)
									   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
								.OrderBy(x => x.LedgerName)
								.ToList();
			return entPartyorSupplier;
		}
		public List<AccountLedger> GetCashAccounts(atACCContextEntities db)
		{
			return GetAccountLedgers((int)ENAccountGroups.CashinHand);
		}
		public List<AccountLedger> GetSupplierAccounts(atACCContextEntities db)
		{
			return GetAccountLedgers((int)ENAccountGroups.Creditors);
		}
		public List<AccountLedger> GetPartyAccounts(atACCContextEntities db)
		{
			return GetAccountLedgers((int)ENAccountGroups.Debtors);
		}
		public List<AccountLedger> GetAccountLedgers(int iGrpID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
			List<int> drows = ds.Tables[0].AsEnumerable().Select(x => (int)x["id"]).ToList();
			List<AccountLedger> entFilteredProducts = (from acc in db.AccountLedgers
														where drows.Contains(acc.id)
                                                       select acc).OrderBy(x => x.LedgerName).ToList();
			return entFilteredProducts;
		}
		public bool isUnderCashInHand(int iAccountID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", (int)ENAccountGroups.CashinHand));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
			//List<AccountLedger> entAccountLedgers = db.AccountLedgers.ToList();
			//List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			//List<AccountLedger> entFilteredProducts = (from prd in entAccountLedgers
			//										   join row in drows on prd.id equals row["id"].ToString().ToInt32()
			//										   select prd).ToList();
			DataView dv = ds.Tables[0].DefaultView;
			dv.RowFilter = "id = " + iAccountID;
            if (dv.Count > 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}
		public List<AccountGroup> GetAccountGroups(int iGrpID)
		{
			atACCContextEntities db = atContext.CreateContext();
			SqlHelper sqlh = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetGroups", sqlParameters);
			List<AccountGroup> entAccountGroup = db.AccountGroups.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<AccountGroup> entFilteredGroup = (from grp in entAccountGroup
												   join row in drows on grp.id equals row["id"].ToString().ToInt32()
												   select grp).ToList();

			if (GlobalFunctions.blnArabicAccountNameAndGroupName)
			{
				foreach (AccountGroup al in entFilteredGroup)
				{
					if (al.GroupName2 != null && al.GroupName2 != "")
					{
						al.GroupName = al.GroupName2;
					}
				}
			}
			return entFilteredGroup;
		}
		#endregion

		#region Salesman Commission Calculation
		public decimal CalculateSalesmanCommission(atACCContextEntities db,int _SalesmanID, DateTime _VoucherDate,decimal _VoucherTotal)
		{
			decimal CommissionValue;
			List<Employee> salesman = db.Employees.Where(x => x.id == _SalesmanID).ToList();
			int CommissionSlabID = salesman.Select(x => x.FK_CommissionSlabID).SingleOrDefault().ToInt32();
			List<CommissionSlabDTL> slabDtl;
			slabDtl = (from slab in db.CommissionSlabDTLs
									 where (EntityFunctions.TruncateTime(_VoucherDate) >= EntityFunctions.TruncateTime(slab.StartDate) 
									 && EntityFunctions.TruncateTime(_VoucherDate) <= EntityFunctions.TruncateTime(slab.EndDate))
									 && _VoucherTotal >= slab.RangeFrom && _VoucherTotal <= slab.RangeTo
									 && slab.FK_CommissionSlabHDRID == CommissionSlabID
					                 select slab).ToList();

			decimal CommissionPerc = slabDtl.Select(x => x.Value).SingleOrDefault().ToDecimal();
			CommissionValue = _VoucherTotal * CommissionPerc / 100;
			return CommissionValue;
		}
	    #endregion

	 #region Tax & Discount Calculation - Product
    public void TaxCalculations(IInventoryDTL invtDTL, DateTime invoiceDate, atACCContextEntities db, ENMVMTTransactionType TransactionType, DataGridViewCell cell = null, int PurchaseSalesType = 0, bool blnUpdateAddDiscAmount = true)
	{


		List<Slab> Slabs;
		Slab Tax1Slab=null, Tax2Slab=null, Tax3Slab=null, GSTSlab=null, VATSlab=null, AddnlTaxSlab=null, DiscountSlab=null, ExciseDutySlab=null;
		int iProductID, iTransactionType;
		if(invtDTL != null)
		{
			if(invtDTL.FK_ProductID == null) { return; }

				#region AdditionalAmount
				if (cell != null && cell.OwningColumn.Name == "col_AddnlAmount")
				{
					if (invtDTL.AddnlAmount.ToDecimal() == 0)
					{
						invtDTL.InclAddnlAmount = 0;
					}
					else
					{
						decimal dcNewGrossAmount = invtDTL.Amount.ToDecimal() + invtDTL.AddnlAmount.ToDecimal(); //Tag contain value before edit; 
						decimal dcOldGrossAmount = invtDTL.Amount.ToDecimal();
						decimal dcDiscPerc = invtDTL.SlabDiscountPerc.ToDecimal() + invtDTL.DiscountPerc.ToDecimal() + invtDTL.AddnlDiscPerc.ToDecimal();
						decimal dcTaxPerc = invtDTL.CGSTPerc.ToDecimal() + invtDTL.SGSTPerc.ToDecimal() + invtDTL.IGSTPerc.ToDecimal()
											+ invtDTL.VATPerc.ToDecimal() + invtDTL.Tax1Perc.ToDecimal() + invtDTL.Tax2Perc.ToDecimal()
											+ invtDTL.Tax3Perc.ToDecimal() + invtDTL.AddnlTaxPerc.ToDecimal() + invtDTL.ExcisePerc.ToDecimal();
						decimal dcNewNetAmt = (dcNewGrossAmount * (100 - dcDiscPerc + dcTaxPerc - (dcDiscPerc * dcTaxPerc / 100))) / 100;
						decimal dcOldNetAmt = (dcOldGrossAmount * (100 - dcDiscPerc + dcTaxPerc - (dcDiscPerc * dcTaxPerc / 100))) / 100;
						invtDTL.InclAddnlAmount = dcNewNetAmt - dcOldNetAmt;
					}
				}
				else if (cell != null && cell.OwningColumn.Name == "col_InclAddnlAmount")
				{
					if (invtDTL.InclAddnlAmount.ToDecimal() == 0)
					{
						invtDTL.AddnlAmount = 0;
					}
					else
					{
						decimal dcNewInclAddnlAmount = invtDTL.InclAddnlAmount.ToDecimal() - cell.Tag.ToString2().ToDecimal(); //Tag contain value before edit
						decimal dcNewNetAmt = invtDTL.NetAmount.ToDecimal() + dcNewInclAddnlAmount;
						decimal dcDiscPerc = invtDTL.SlabDiscountPerc.ToDecimal() + invtDTL.DiscountPerc.ToDecimal() + invtDTL.AddnlDiscPerc.ToDecimal();
						decimal dcTaxPerc = invtDTL.CGSTPerc.ToDecimal() + invtDTL.SGSTPerc.ToDecimal() + invtDTL.IGSTPerc.ToDecimal()
											+ invtDTL.VATPerc.ToDecimal() + invtDTL.Tax1Perc.ToDecimal() + invtDTL.Tax2Perc.ToDecimal()
											+ invtDTL.Tax3Perc.ToDecimal() + invtDTL.AddnlTaxPerc.ToDecimal() + invtDTL.ExcisePerc.ToDecimal();
						decimal dcNewAmount = 100 * dcNewNetAmt / (100 - dcDiscPerc + dcTaxPerc - (dcDiscPerc * dcTaxPerc / 100));
						invtDTL.AddnlAmount = dcNewAmount - invtDTL.Amount;
					}

                }
				//Any other column,
				//If InclAddnlAmt enabled set both AddnlAmt columns to 0
				else if(GlobalFunctions.blnInclAddnlAmountinSalesTransactions)
                {
					if (cell != null && cell.Tag.ToString2() != cell.Value.ToString2())//Cell value changed
					{
						invtDTL.InclAddnlAmount = 0;
						invtDTL.AddnlAmount = 0;
					}
				}
				#endregion

				iProductID = invtDTL.FK_ProductID.toInt32();
			iTransactionType = (int)TransactionType;
			if(cell != null && (cell.OwningColumn.Name == "col_Code" || cell.OwningColumn.Name == "col_Product" || cell.OwningColumn.Name== "col_ProductName"))
			{
				initSlabPercentageAndID(invtDTL);
				Slabs = (from slab in db.Slabs
						 join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
						 where (EntityFunctions.TruncateTime(invoiceDate) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(invoiceDate) <= EntityFunctions.TruncateTime(slab.EndDate))
						 && prdSlab.FK_ProductID == iProductID
						 && prdSlab.FK_MasterValueTransactionType == iTransactionType
						 select slab).ToList();
                if (GlobalFunctions.blnTax1) { Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault(); }
                if (GlobalFunctions.blnTax2) { Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault(); }
                if (GlobalFunctions.blnTax3) { Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault(); }
                if (GlobalFunctions.blnGST) { GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault(); }
                if (GlobalFunctions.blnVAT) { VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault(); }
                if (GlobalFunctions.blnAddnlTax) { AddnlTaxSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault(); }
                if (GlobalFunctions.blnSlabDiscount) { DiscountSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault(); }
                if (GlobalFunctions.blnExiseDuty) { ExciseDutySlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault(); }
				if(Tax1Slab != null) invtDTL.FK_TAX1SlabID = Tax1Slab.id;
				if(Tax2Slab != null) invtDTL.FK_TAX2SlabID = Tax2Slab.id;
				if(Tax3Slab != null) invtDTL.FK_TAX3SlabID = Tax3Slab.id;
				if(VATSlab != null) invtDTL.FK_VATSlabID = VATSlab.id;
				if(AddnlTaxSlab != null) invtDTL.FK_AddnlTaxSlabID = AddnlTaxSlab.id;
				if(DiscountSlab != null) invtDTL.FK_DiscountSlabID = DiscountSlab.id;
				if(ExciseDutySlab != null) invtDTL.FK_ExciseSlabID = ExciseDutySlab.id;
				if(GSTSlab != null) invtDTL.FK_GSTSlabID = GSTSlab.id;
			}
			else
			{
                initSlabPercentage(invtDTL);
				Slabs = (from slab in db.Slabs
						 select slab).ToList();
				Tax1Slab = Slabs.Where(x => x.id == invtDTL.FK_TAX1SlabID).SingleOrDefault();
				Tax2Slab = Slabs.Where(x => x.id == invtDTL.FK_TAX2SlabID).SingleOrDefault();
				Tax3Slab = Slabs.Where(x => x.id == invtDTL.FK_TAX3SlabID).SingleOrDefault();
				GSTSlab = Slabs.Where(x => x.id == invtDTL.FK_GSTSlabID).SingleOrDefault();
				VATSlab = Slabs.Where(x => x.id == invtDTL.FK_VATSlabID).SingleOrDefault();
				AddnlTaxSlab = Slabs.Where(x => x.id == invtDTL.FK_AddnlTaxSlabID).SingleOrDefault();
				DiscountSlab = Slabs.Where(x => x.id == invtDTL.FK_DiscountSlabID).SingleOrDefault();
				ExciseDutySlab = Slabs.Where(x => x.id == invtDTL.FK_ExciseSlabID).SingleOrDefault();
			}
				bool blnApplyGST = IsInterStateGST(TransactionType, PurchaseSalesType) != null ;
				bool blnApplyAddnlTax = !(GlobalFunctions.blnKeralaFloodCess && !(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C));
				decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, (blnApplyGST ? GSTSlab: null), VATSlab, (blnApplyAddnlTax ? AddnlTaxSlab : null), DiscountSlab, ExciseDutySlab);
				
				#region Exclusive Rate From Inclusive Rate

				if (cell == null || (cell.OwningColumn.Name == "col_InclusiveRate" || cell.OwningColumn.Name == "col_Unit" || cell.OwningColumn.Name== "col_Batch" || cell.OwningColumn.Name== "col_MultiRate" || cell.OwningColumn.Name == "col_Product" || cell.OwningColumn.Name == "col_ProductName"))
				{
					if(TransactionType == ENMVMTTransactionType.Purchase && GlobalFunctions.blnInclusiveRateInPurchase || TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
					{
						invtDTL.Rate = (invtDTL.InclusiveRate * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
					}
				}

				#endregion
				
				#region Applying Slab
				invtDTL.Amount = (invtDTL.Qty * invtDTL.Rate).ToRound();
				

            invtDTL.GrossAmount = invtDTL.Amount + invtDTL.AddnlAmount.ToDecimal();
			invtDTL.NetAmount = invtDTL.GrossAmount;

			ApplySlabDiscount(DiscountSlab, invtDTL);
			ApplySpecialDiscount(invtDTL, cell);
			ApplyDiscount2(invtDTL, cell);
			ApplyAdditionalDiscount(invtDTL, blnUpdateAddDiscAmount);
			invtDTL.TaxableAmount = invtDTL.NetAmount;
            if ((PurchaseSalesType == (int)ENMVMTPurchaseType.NonTax && TransactionType == ENMVMTTransactionType.Purchase)
                   || (PurchaseSalesType == (int)ENMVMTSalesType.NonTax && TransactionType == ENMVMTTransactionType.Sales)
                   || (PurchaseSalesType == (int)ENMVMTSalesType.Export && GlobalFunctions.blnEInvoicingPhase2 && TransactionType == ENMVMTTransactionType.Sales)
                   || (PurchaseSalesType == (int)ENMVMTSalesType.Export && GlobalFunctions.blnEInvoicingPhase2 && TransactionType == ENMVMTTransactionType.SalesReturn)
               )
            {
                initSlabPercentage(invtDTL);
            }
            else
            {
                ApplyExcise(ExciseDutySlab, invtDTL);
                ApplyTax1(Tax1Slab, invtDTL);
                ApplyTax2(Tax2Slab, invtDTL, db);
                ApplyTax3(Tax3Slab, invtDTL, db);
                ApplyAddnlTax(AddnlTaxSlab, invtDTL, PurchaseSalesType, db);
                if((PurchaseSalesType == (int)ENMVMTPurchaseType.Import && TransactionType == ENMVMTTransactionType.Purchase)
                   && ((GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.SaudiArabia) || (GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.Oman))
                  )
                {
                    invtDTL.VATAmount = 0;
                    invtDTL.VATPerc = 0;
                }
                else
                {
                    ApplyVAT(VATSlab, invtDTL, db);
                }
                ApplyGST(GSTSlab, invtDTL, db, TransactionType, PurchaseSalesType);
            }
			#endregion
			
           #region Inclusive
			if(cell != null && cell.OwningColumn.Name == "col_Rate")
			{
				if(TransactionType == ENMVMTTransactionType.Purchase && GlobalFunctions.blnInclusiveRateInPurchase || TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
				{
					invtDTL.InclusiveRate = (invtDTL.Rate * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
				}
			}
			#endregion
			
		}
	}
private void initSlabPercentage(IInventoryDTL invtDTL)
    {
        invtDTL.SlabDiscount = 0;
        invtDTL.SlabDiscountPerc = 0;
        invtDTL.ExciseAmount = 0;
        invtDTL.ExcisePerc = 0;
        invtDTL.Tax1Amount = 0;
        invtDTL.Tax1Perc = 0;
        invtDTL.Tax2Amount = 0;
        invtDTL.Tax2Perc = 0;
        invtDTL.Tax3Amount = 0;
        invtDTL.Tax3Perc = 0;
        invtDTL.AddnlTaxAmount = 0;
        invtDTL.AddnlTaxPerc = 0;
        invtDTL.VATAmount = 0;
        invtDTL.VATPerc = 0;
        invtDTL.CGSTAmount = 0;
        invtDTL.CGSTPerc = 0;
        invtDTL.SGSTAmount = 0;
        invtDTL.SGSTPerc = 0;
        invtDTL.IGSTAmount = 0;
        invtDTL.IGSTPerc = 0;

    }
	private void initSlabPercentageAndID(IInventoryDTL invtDTL)
	{
		invtDTL.FK_TAX1SlabID = null;
		invtDTL.FK_TAX2SlabID = null;
		invtDTL.FK_TAX3SlabID = null;
		invtDTL.FK_VATSlabID = null;
		invtDTL.FK_ExciseSlabID = null;
		invtDTL.FK_AddnlTaxSlabID = null;
		invtDTL.FK_DiscountSlabID = null;
		invtDTL.FK_GSTSlabID = null;
		invtDTL.SlabDiscount = 0;
		invtDTL.SlabDiscountPerc = 0;
		invtDTL.ExciseAmount = 0;
		invtDTL.ExcisePerc = 0;
		invtDTL.Tax1Amount = 0;
		invtDTL.Tax1Perc = 0;
		invtDTL.Tax2Amount = 0;
		invtDTL.Tax2Perc = 0;
		invtDTL.Tax3Amount = 0;
		invtDTL.Tax3Perc = 0;
		invtDTL.AddnlTaxAmount = 0;
		invtDTL.AddnlTaxPerc = 0;
		invtDTL.VATAmount = 0;
		invtDTL.VATPerc = 0;
		invtDTL.CGSTAmount = 0;
		invtDTL.CGSTPerc = 0;
		invtDTL.SGSTAmount = 0;
		invtDTL.SGSTPerc = 0;
		invtDTL.IGSTAmount = 0;
		invtDTL.IGSTPerc = 0;
	}
	private void ApplySlabDiscount(Slab DiscountSlab, IInventoryDTL purchaseDtl)
	{
		if(DiscountSlab == null) { return; }
		if(DiscountSlab.Value == 0) { return; }
			if (DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				if (DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
				{
					purchaseDtl.SlabDiscountPerc = DiscountSlab.Value;
					purchaseDtl.SlabDiscount = (purchaseDtl.GrossAmount * purchaseDtl.SlabDiscountPerc / 100).ToRound();

				}
				purchaseDtl.NetAmount = purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount;
			}
			else if (DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.FLAT)
			{
				if (DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
				{
					if (purchaseDtl.GrossAmount != 0)
					{
						purchaseDtl.SlabDiscountPerc = DiscountSlab.Value * 100 / purchaseDtl.GrossAmount;
					}
					purchaseDtl.SlabDiscount = (DiscountSlab.Value * purchaseDtl.Qty).ToRound();
				}
				purchaseDtl.NetAmount = purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount;

			}
	}
	private void ApplySpecialDiscount(IInventoryDTL purchaseDtl, DataGridViewCell cell)
	{
		if(cell != null && cell.OwningColumn.Name == "col_SpcialDiscount")
		{
			purchaseDtl.DiscountPerc = (purchaseDtl.SpcialDiscount * 100) / purchaseDtl.NetAmount;
		}
		else if(cell != null && cell.Tag.ToString2() != cell.Value.ToString2())	//cell value changed
		{
			purchaseDtl.SpcialDiscount = (purchaseDtl.NetAmount * purchaseDtl.DiscountPerc / 100).ToRound();
		}
		purchaseDtl.NetAmount -= purchaseDtl.SpcialDiscount ?? 0;

	}
	private void ApplyDiscount2(IInventoryDTL purchaseDtl, DataGridViewCell cell)
	{
		if (cell != null && cell.OwningColumn.Name == "colDisc2")
		{
			purchaseDtl.Discount2Perc = ((purchaseDtl.Discount2 ?? 0 ) * 100) / purchaseDtl.NetAmount;
		}
		else if (cell != null && cell.OwningColumn.Name == "colDisc2Percentage")
		{
			purchaseDtl.Discount2 = (purchaseDtl.NetAmount * (purchaseDtl.Discount2Perc ?? 0) / 100).ToRound();
		}
		purchaseDtl.NetAmount -= purchaseDtl.Discount2 ?? 0;
	}
	private void ApplyAdditionalDiscount(IInventoryDTL purchaseDtl, bool IsUpdateAddlDiscount)
	{
		if(IsUpdateAddlDiscount)
		{
			if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
			{
				purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - ((purchaseDtl.SlabDiscount ?? 0) + (purchaseDtl.SpcialDiscount ?? 0) + (purchaseDtl.Discount2 ?? 0))) * purchaseDtl.AddnlDiscPerc/100;
			}
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
			{
				 purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount ?? 0)) * purchaseDtl.AddnlDiscPerc/100;
			}
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - ((purchaseDtl.SpcialDiscount ?? 0) + (purchaseDtl.Discount2 ?? 0))) * purchaseDtl.AddnlDiscPerc / 100;
            }
			else if(GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "G")
			{
				 purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount  * (purchaseDtl.AddnlDiscPerc ?? 0) / 100);
			}
			else
			{
				purchaseDtl.AddnlDiscount = purchaseDtl.NetAmount * (purchaseDtl.AddnlDiscPerc ?? 0) / 100;
			}
			purchaseDtl.AddnlDiscount = purchaseDtl.AddnlDiscount.ToRound();

        }
		purchaseDtl.NetAmount -= purchaseDtl.AddnlDiscount ?? 0;
	}
	private void ApplyExcise(Slab ExciseSlab, IInventoryDTL purchaseDtl)
	{
		if(ExciseSlab == null) { return; }
		if(ExciseSlab.Value == 0) { return; }
		if(ExciseSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.ExcisePerc = ExciseSlab.Value;
			if(ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.ExciseAmount = (purchaseDtl.GrossAmount * purchaseDtl.ExcisePerc / 100);
			}
			else if(ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.ExciseAmount = (purchaseDtl.TaxableAmount * purchaseDtl.ExcisePerc / 100);
			}
			if(ExciseSlab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.ExciseAmount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.ExciseAmount;
			}
		}
	}
	private void ApplyTax1(Slab Tax1Slab, IInventoryDTL purchaseDtl)
	{
		if(Tax1Slab == null) { return; }
		if(Tax1Slab.Value == 0) { return; }
		if(Tax1Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.Tax1Perc = Tax1Slab.Value;
			if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.Tax1Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax1Perc / 100);
			}
			else if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.Tax1Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax1Perc / 100);
			}
			else if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				purchaseDtl.Tax1Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount) * purchaseDtl.Tax1Perc / 100);
			}
			if(Tax1Slab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax1Amount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax1Amount;
			}
		}

	}
	private void ApplyTax2(Slab Tax2Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
	{
		if(Tax2Slab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(Tax2Slab.Value == 0) { return; }
		if(Tax2Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.Tax2Perc = Tax2Slab.Value;
			if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.Tax2Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.Tax2Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				purchaseDtl.Tax2Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherSlabAmount(Tax2Slab.FK_AnotherSlab, purchaseDtl, db);
				purchaseDtl.Tax2Amount = (dcanotherSlabAmount * purchaseDtl.Tax2Perc / 100);
			}
			if(Tax2Slab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax2Amount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax2Amount;
			}
		}
	}
	private void ApplyTax3(Slab Tax3Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
	{
		if(Tax3Slab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(Tax3Slab.Value == 0) { return; }
		if(Tax3Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.Tax3Perc = Tax3Slab.Value;
			if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.Tax3Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.Tax3Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				purchaseDtl.Tax3Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount) * purchaseDtl.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherSlabAmount(Tax3Slab.FK_AnotherSlab, purchaseDtl, db);
				purchaseDtl.Tax3Amount = (dcanotherSlabAmount * purchaseDtl.Tax3Perc / 100);
			}
			if(Tax3Slab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax3Amount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax3Amount;
			}
		}
	}
	private void ApplyAddnlTax(Slab AddnlTaxSlab, IInventoryDTL purchaseDtl, int PurchaseSalesType, atACCContextEntities db)
	{
		if(AddnlTaxSlab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(AddnlTaxSlab.Value == 0) { return; }
		if(GlobalFunctions.blnKeralaFloodCess && !(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C))
		{
			return;
		}
		if(AddnlTaxSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.AddnlTaxPerc = AddnlTaxSlab.Value;
			if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.AddnlTaxAmount = (purchaseDtl.GrossAmount * purchaseDtl.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.AddnlTaxAmount = (purchaseDtl.TaxableAmount * purchaseDtl.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				purchaseDtl.AddnlTaxAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount + purchaseDtl.Tax3Amount) * purchaseDtl.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherSlabAmount(AddnlTaxSlab.FK_AnotherSlab, purchaseDtl, db);
				purchaseDtl.AddnlTaxAmount = (dcanotherSlabAmount * purchaseDtl.AddnlTaxPerc / 100);
			}
			if(AddnlTaxSlab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.AddnlTaxAmount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.AddnlTaxAmount;
			}
		}
	}
	private void ApplyVAT(Slab VATSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
	{
		if(VATSlab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(VATSlab.Value == 0) { return; }
		if(VATSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			purchaseDtl.VATPerc = VATSlab.Value;
			if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				purchaseDtl.VATAmount = (purchaseDtl.GrossAmount * purchaseDtl.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				purchaseDtl.VATAmount = (purchaseDtl.TaxableAmount * purchaseDtl.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				purchaseDtl.VATAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherSlabAmount(VATSlab.FK_AnotherSlab, purchaseDtl, db);
				purchaseDtl.VATAmount = (dcanotherSlabAmount * purchaseDtl.VATPerc / 100);
			}
			purchaseDtl.VATAmount = purchaseDtl.VATAmount.ToRound();

            if (VATSlab.AddorLess == 1)
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.VATAmount;
			}
			else
			{
				purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.VATAmount;
			}
		}
	}
	private void ApplyGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db, ENMVMTTransactionType TransactionType, int? PurchaseSalesType)
	{
		if(GSTSlab == null) { return; }
		if(PurchaseSalesType == null) { return; }
		if(GSTSlab.Value == 0) { return; }
		if(GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			bool? blnInterState = IsInterStateGST(TransactionType, PurchaseSalesType.Value);
			if(blnInterState != null)
			{
				if(!blnInterState.Value)
				{
					purchaseDtl.CGSTPerc = GSTSlab.Value / 2;
					purchaseDtl.SGSTPerc = GSTSlab.Value / 2;
					purchaseDtl.IGSTPerc = 0;
				}
				else
				{
					purchaseDtl.CGSTPerc = 0;
					purchaseDtl.SGSTPerc = 0;
					purchaseDtl.IGSTPerc = GSTSlab.Value;
				}

				decimal? dcanotherSlabAmount = 0;

				if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					purchaseDtl.CGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.CGSTPerc / 100);
					purchaseDtl.SGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.SGSTPerc / 100);
					purchaseDtl.IGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					purchaseDtl.CGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.CGSTPerc / 100);
					purchaseDtl.SGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.SGSTPerc / 100);
					purchaseDtl.IGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					purchaseDtl.CGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.CGSTPerc / 100);
					purchaseDtl.SGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.SGSTPerc / 100);
					purchaseDtl.IGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, purchaseDtl, db);
					purchaseDtl.CGSTAmount = (dcanotherSlabAmount * purchaseDtl.CGSTPerc / 100);
					purchaseDtl.SGSTAmount = (dcanotherSlabAmount * purchaseDtl.SGSTPerc / 100);
					purchaseDtl.IGSTAmount = (dcanotherSlabAmount * purchaseDtl.IGSTPerc / 100);
				}
				purchaseDtl.CGSTAmount = purchaseDtl.CGSTAmount.ToRound();
                purchaseDtl.SGSTAmount = purchaseDtl.SGSTAmount.ToRound();
                purchaseDtl.IGSTAmount = purchaseDtl.IGSTAmount.ToRound();
                if (GSTSlab.AddorLess == 1)
				{
					purchaseDtl.NetAmount = purchaseDtl.NetAmount + (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount + purchaseDtl.IGSTAmount);
				}
				else
				{
					purchaseDtl.NetAmount = purchaseDtl.NetAmount - (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount + purchaseDtl.IGSTAmount);
				}
			}
		}
	}
		
	private decimal? getAnotherSlabAmount(int? slabTypeId, IInventoryDTL purchaseDtl, atACCContextEntities db)
	{
		decimal? dcAmount = 0;
		switch(slabTypeId)
		{
			case (int)ENMVMTSlabType.TAX1:
				dcAmount = purchaseDtl.Tax1Amount;
				break;
			case (int)ENMVMTSlabType.TAX2:
				dcAmount = purchaseDtl.Tax2Amount;
				break;
			case (int)ENMVMTSlabType.TAX3:
				dcAmount = purchaseDtl.Tax3Amount;
				break;
			case (int)ENMVMTSlabType.VAT:
				dcAmount = purchaseDtl.VATAmount;
				break;
		}

		return dcAmount;
	}
    public void ApplySlabID(int iSlabTypeID, int? iSlabID, IInventoryDTL invtDTL)
    {
        switch (iSlabTypeID)
        {
            case (int)ENMVMTSlabType.AdditionalTax:
                invtDTL.FK_AddnlTaxSlabID = iSlabID ;
                break;
            case (int)ENMVMTSlabType.Discount:
                invtDTL.FK_DiscountSlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.ExciseDuty:
                invtDTL.FK_ExciseSlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.GST:
                invtDTL.FK_GSTSlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.TAX1:
                invtDTL.FK_TAX1SlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.TAX2:
                invtDTL.FK_TAX2SlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.TAX3:
                invtDTL.FK_TAX3SlabID = iSlabID;
                break;
            case (int)ENMVMTSlabType.VAT:
                invtDTL.FK_VATSlabID = iSlabID;
                break;
        }
    }
	public bool? IsInterStateGST(ENMVMTTransactionType TransType, int PurchaseSalesType)
	{
		if((int)TransType == (int)ENMVMTTransactionType.Purchase || (int)TransType == (int)ENMVMTTransactionType.ServicePurchaseInvoice)
		{
			if(PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2BUnreg)
			{
				return true;
			}
			else if(PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2BUnreg)
			{
				return false;
			}
			else
			{
				return null;
			}
		}
		else if((int)TransType == (int)ENMVMTTransactionType.Sales || (int)TransType == (int)ENMVMTTransactionType.ServiceSalesInvoice)
		{
			if(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C)
			{
				return true;
			}
			else if(PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C)
			{
				return false;
			}
			else
			{
				return null;
			}
		}
		else
		{
			return null;
		}
	}
	#endregion
	#region Tax & Discount Calculation - Service
	public void ServiceTaxCalculations(IServiceDTL serviceDTL, DateTime invoiceDate, atACCContextEntities db, ENMVMTTransactionType transType, DataGridViewCell cell = null, int PurchaseSalesType = 0, bool blnUpdateAddDiscAmount = true)
	{

		List<Slab> slabs;
		Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab;
		int iServiceID, iTransactionType;
		if(serviceDTL != null)
		{
			initServiceSlabPercentage(serviceDTL);
			DateTime dtPdate = invoiceDate;
			iServiceID = serviceDTL.FK_ServiceID.toInt32();
			iTransactionType = (int)transType;
			slabs = (from slab in db.Slabs
					 join srvSlab in db.ServiceSlabs on slab.id equals srvSlab.FK_SlabID
					 where (EntityFunctions.TruncateTime(dtPdate) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(dtPdate) <= EntityFunctions.TruncateTime(slab.EndDate))
					 && srvSlab.FK_ServiceID == iServiceID
					 && srvSlab.FK_MVTransactionTypeID == iTransactionType
					 select slab).ToList();
			Tax1Slab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault();
			Tax2Slab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault();
			Tax3Slab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault();
			GSTSlab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault();
			VATSlab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault();
			AddnlTaxSlab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault();
			DiscountSlab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault();
			ExciseDutySlab = slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault();

			
			bool blnApplyGST = IsInterStateGST(transType, PurchaseSalesType) != null;
			bool blnApplyAddnlTax = !(GlobalFunctions.blnKeralaFloodCess && !(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C));
			decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, (blnApplyGST ? GSTSlab : null), VATSlab, (blnApplyAddnlTax ? AddnlTaxSlab : null), DiscountSlab, ExciseDutySlab);

			#region Exclusive Rate From Inclusive Rate
			if (cell == null || (cell.OwningColumn.Name == "col_InclusiveRate" || cell.OwningColumn.Name == "col_Service"))
			{
				if(transType == ENMVMTTransactionType.ServicePurchaseInvoice && GlobalFunctions.blnInclusiveRateInServicePurchase 
					|| transType == ENMVMTTransactionType.ServiceSalesInvoice && GlobalFunctions.blnInclusiveRateInServiceSales)
				{
					serviceDTL.Rate = (serviceDTL.InclusiveRate * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
				}
			}

			#endregion
			serviceDTL.Amount = (serviceDTL.Qty * serviceDTL.Rate).ToDecimal();
			serviceDTL.GrossAmount = (serviceDTL.Qty * serviceDTL.Rate).ToDecimal();
			serviceDTL.NetAmount = serviceDTL.GrossAmount;
			ApplyServiceDiscount(DiscountSlab, serviceDTL);
			ApplyServiceSpecialDiscount(serviceDTL, cell);
			ApplyServiceAdditionalDiscount(serviceDTL, blnUpdateAddDiscAmount);
			serviceDTL.TaxableAmount = serviceDTL.NetAmount;
			ApplyServiceExcise(ExciseDutySlab, serviceDTL);
			ApplyServiceTax1(Tax1Slab, serviceDTL);
			ApplyServiceTax2(Tax2Slab, serviceDTL, db);
			ApplyServiceTax3(Tax3Slab, serviceDTL, db);
			ApplyServiceAddnlTax(AddnlTaxSlab, serviceDTL, PurchaseSalesType, db);
			ApplyServiceVAT(VATSlab, serviceDTL, db);
			ApplyServiceGST(GSTSlab, serviceDTL, db, transType, PurchaseSalesType);

			#region Inclusive
			if(cell != null && cell.OwningColumn.Name == "col_Rate")
			{
				if(transType == ENMVMTTransactionType.ServicePurchaseInvoice && GlobalFunctions.blnInclusiveRateInServicePurchase
					|| transType == ENMVMTTransactionType.ServiceSalesInvoice && GlobalFunctions.blnInclusiveRateInServiceSales)
				{
					serviceDTL.InclusiveRate = (serviceDTL.Rate * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
				}
			}
			#endregion
		}
	}
	private void initServiceSlabPercentage(IServiceDTL servicePurchaseDTL)
	{
		servicePurchaseDTL.SlabDiscount = 0;
		servicePurchaseDTL.SlabDiscountPerc = 0;
		servicePurchaseDTL.ExciseAmount = 0;
		servicePurchaseDTL.ExcisePerc = 0;
		servicePurchaseDTL.Tax1Amount = 0;
		servicePurchaseDTL.Tax1Perc = 0;
		servicePurchaseDTL.Tax2Amount = 0;
		servicePurchaseDTL.Tax2Perc = 0;
		servicePurchaseDTL.Tax3Amount = 0;
		servicePurchaseDTL.Tax3Perc = 0;
		servicePurchaseDTL.AddnlTaxAmount = 0;
		servicePurchaseDTL.AddnlTaxPerc = 0;
		servicePurchaseDTL.VATAmount = 0;
		servicePurchaseDTL.VATPerc = 0;
		servicePurchaseDTL.CGSTAmount = 0;
		servicePurchaseDTL.CGSTPerc = 0;
		servicePurchaseDTL.SGSTAmount = 0;
		servicePurchaseDTL.SGSTPerc = 0;
		servicePurchaseDTL.IGSTAmount = 0;
		servicePurchaseDTL.IGSTPerc = 0;
	}
	private void ApplyServiceDiscount(Slab DiscountSlab, IServiceDTL servicePurchaseDTL)
	{
		if(DiscountSlab == null) { return; }
		if(DiscountSlab.Value == 0) { return; }
		if(DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			if(DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
			{
				servicePurchaseDTL.SlabDiscountPerc = DiscountSlab.Value;
				servicePurchaseDTL.SlabDiscount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.SlabDiscountPerc / 100);
			}
			servicePurchaseDTL.NetAmount = servicePurchaseDTL.GrossAmount - servicePurchaseDTL.SlabDiscount;
		}
	}
	private void ApplyServiceSpecialDiscount(IServiceDTL servicePurchaseDTL, DataGridViewCell cell)
	{
		if(cell != null && cell.OwningColumn.Name == "col_SpcialDiscount")
		{
			if(servicePurchaseDTL.SpcialDiscount > 0)
			{
				servicePurchaseDTL.DiscountPerc = (servicePurchaseDTL.SpcialDiscount * 100) / servicePurchaseDTL.NetAmount;
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.SpcialDiscount;

			}
		}
		else if(cell != null && cell.Tag.ToString2() != cell.Value.ToString2())		//cell value changed
			{
			if(servicePurchaseDTL.DiscountPerc > 0)
			{
				servicePurchaseDTL.SpcialDiscount = (servicePurchaseDTL.NetAmount * servicePurchaseDTL.DiscountPerc / 100);
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.SpcialDiscount;
			}
		}
		else
		{
			if(servicePurchaseDTL.SpcialDiscount > 0)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.SpcialDiscount;
			}
		}

	}
	private void ApplyServiceAdditionalDiscount(IServiceDTL servicePurchaseDTL, bool IsUpdateAddlDiscount)
	{
        if (IsUpdateAddlDiscount)
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                servicePurchaseDTL.AddnlDiscount = (servicePurchaseDTL.GrossAmount - ((servicePurchaseDTL.SlabDiscount ?? 0) + (servicePurchaseDTL.SpcialDiscount ?? 0))) * servicePurchaseDTL.AddnlDiscPerc / 100;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                servicePurchaseDTL.AddnlDiscount = (servicePurchaseDTL.GrossAmount - (servicePurchaseDTL.SlabDiscount ?? 0)) * servicePurchaseDTL.AddnlDiscPerc / 100;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                servicePurchaseDTL.AddnlDiscount = (servicePurchaseDTL.GrossAmount - (servicePurchaseDTL.SpcialDiscount ?? 0)) * servicePurchaseDTL.AddnlDiscPerc / 100;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "G")
            {
                servicePurchaseDTL.AddnlDiscount = (servicePurchaseDTL.GrossAmount * (servicePurchaseDTL.AddnlDiscPerc ?? 0) / 100);
            }
            else
            {
                servicePurchaseDTL.AddnlDiscount = servicePurchaseDTL.NetAmount * (servicePurchaseDTL.AddnlDiscPerc ?? 0) / 100;
            }
        }
        servicePurchaseDTL.NetAmount -= servicePurchaseDTL.AddnlDiscount ?? 0;
	}
	private void ApplyServiceExcise(Slab ExciseSlab, IServiceDTL servicePurchaseDTL)
	{
		if(ExciseSlab == null) { return; }
		if(ExciseSlab.Value == 0) { return; }
		if(ExciseSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.ExcisePerc = ExciseSlab.Value;
			if(ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.ExciseAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.ExcisePerc / 100);
			}
			else if(ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.ExciseAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.ExcisePerc / 100);
			}
			if(ExciseSlab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.ExciseAmount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.ExciseAmount;
			}
		}
	}
	private void ApplyServiceTax1(Slab Tax1Slab, IServiceDTL servicePurchaseDTL)
	{
		if(Tax1Slab == null) { return; }
		if(Tax1Slab.Value == 0) { return; }
		if(Tax1Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.Tax1Perc = Tax1Slab.Value;
			if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.Tax1Amount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.Tax1Perc / 100);
			}
			else if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.Tax1Amount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.Tax1Perc / 100);
			}
			else if(Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				servicePurchaseDTL.Tax1Amount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount) * servicePurchaseDTL.Tax1Perc / 100);
			}
			if(Tax1Slab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.Tax1Amount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.Tax1Amount;
			}
		}

	}
	private void ApplyServiceTax2(Slab Tax2Slab, IServiceDTL servicePurchaseDTL, atACCContextEntities db)
	{
		if(Tax2Slab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(Tax2Slab.Value == 0) { return; }
		if(Tax2Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.Tax2Perc = Tax2Slab.Value;
			if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.Tax2Amount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.Tax2Amount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				servicePurchaseDTL.Tax2Amount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount) * servicePurchaseDTL.Tax2Perc / 100);
			}
			else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherServiceSlabAmount(Tax2Slab.FK_AnotherSlab, servicePurchaseDTL, db);
				if(dcanotherSlabAmount > 0)
				{
					servicePurchaseDTL.Tax2Amount = (dcanotherSlabAmount * servicePurchaseDTL.Tax2Perc / 100);
				}
			}
			if(Tax2Slab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.Tax2Amount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.Tax2Amount;
			}
		}
	}
	private void ApplyServiceTax3(Slab Tax3Slab, IServiceDTL servicePurchaseDTL, atACCContextEntities db)
	{
		if(Tax3Slab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(Tax3Slab.Value == 0) { return; }
		if(Tax3Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.Tax3Perc = Tax3Slab.Value;
			if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.Tax3Amount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.Tax3Amount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				servicePurchaseDTL.Tax3Amount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount + servicePurchaseDTL.Tax2Amount) * servicePurchaseDTL.Tax3Perc / 100);
			}
			else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherServiceSlabAmount(Tax3Slab.FK_AnotherSlab, servicePurchaseDTL, db);
				if(dcanotherSlabAmount > 0)
				{
					servicePurchaseDTL.Tax3Amount = (dcanotherSlabAmount * servicePurchaseDTL.Tax3Perc / 100);
				}
			}
			if(Tax3Slab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.Tax3Amount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.Tax3Amount;
			}
		}
	}
	private void ApplyServiceAddnlTax(Slab AddnlTaxSlab, IServiceDTL servicePurchaseDTL, int PurchaseSalesType, atACCContextEntities db)
	{
		if(AddnlTaxSlab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(AddnlTaxSlab.Value == 0) { return; }
		if(GlobalFunctions.blnKeralaFloodCess && !(PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C))
		{
			return;
		}
		if(AddnlTaxSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.AddnlTaxPerc = AddnlTaxSlab.Value;
			if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.AddnlTaxAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.AddnlTaxAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				servicePurchaseDTL.AddnlTaxAmount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount + servicePurchaseDTL.Tax2Amount + servicePurchaseDTL.Tax3Amount) * servicePurchaseDTL.AddnlTaxPerc / 100);
			}
			else if(AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherServiceSlabAmount(AddnlTaxSlab.FK_AnotherSlab, servicePurchaseDTL, db);
				if(dcanotherSlabAmount > 0)
				{
					servicePurchaseDTL.AddnlTaxAmount = (dcanotherSlabAmount * servicePurchaseDTL.AddnlTaxPerc / 100);
				}
			}
			if(AddnlTaxSlab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.AddnlTaxAmount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.AddnlTaxAmount;
			}
		}
	}
	private void ApplyServiceVAT(Slab VATSlab, IServiceDTL servicePurchaseDTL, atACCContextEntities db)
	{
		if(VATSlab == null) { return; }
		decimal? dcanotherSlabAmount = 0;
		if(VATSlab.Value == 0) { return; }
		if(VATSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			servicePurchaseDTL.VATPerc = VATSlab.Value;
			if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				servicePurchaseDTL.VATAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				servicePurchaseDTL.VATAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				servicePurchaseDTL.VATAmount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount) * servicePurchaseDTL.VATPerc / 100);
			}
			else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherServiceSlabAmount(VATSlab.FK_AnotherSlab, servicePurchaseDTL, db);
				if(dcanotherSlabAmount > 0)
				{
					servicePurchaseDTL.VATAmount = (dcanotherSlabAmount * servicePurchaseDTL.VATPerc / 100);
				}
			}
			if(VATSlab.AddorLess == 1)
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + servicePurchaseDTL.VATAmount;
			}
			else
			{
				servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - servicePurchaseDTL.VATAmount;
			}
		}
	}
	private void ApplyServiceGST(Slab GSTSlab, IServiceDTL servicePurchaseDTL, atACCContextEntities db, ENMVMTTransactionType TransactionType, int? PurchaseSalesType)
	{
		if(GSTSlab == null) { return; }
		if(PurchaseSalesType == null) { return; }
		if(GSTSlab.Value == 0) { return; }
		if(GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
		{
			bool? blnInterState = IsInterStateGST(TransactionType, PurchaseSalesType.Value);
			if(blnInterState != null)
			{
				if(!blnInterState.Value)
				{
					servicePurchaseDTL.CGSTPerc = GSTSlab.Value / 2;
					servicePurchaseDTL.SGSTPerc = GSTSlab.Value / 2;
					servicePurchaseDTL.IGSTPerc = 0;
				}
				else
				{
					servicePurchaseDTL.CGSTPerc = 0;
					servicePurchaseDTL.SGSTPerc = 0;
					servicePurchaseDTL.IGSTPerc = GSTSlab.Value;
				}

				decimal? dcanotherSlabAmount = 0;

				if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					servicePurchaseDTL.CGSTAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.CGSTPerc / 100);
					servicePurchaseDTL.SGSTAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.SGSTPerc / 100);
					servicePurchaseDTL.IGSTAmount = (servicePurchaseDTL.GrossAmount * servicePurchaseDTL.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					servicePurchaseDTL.CGSTAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.CGSTPerc / 100);
					servicePurchaseDTL.SGSTAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.SGSTPerc / 100);
					servicePurchaseDTL.IGSTAmount = (servicePurchaseDTL.TaxableAmount * servicePurchaseDTL.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					servicePurchaseDTL.CGSTAmount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount) * servicePurchaseDTL.CGSTPerc / 100);
					servicePurchaseDTL.SGSTAmount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount) * servicePurchaseDTL.SGSTPerc / 100);
					servicePurchaseDTL.IGSTAmount = ((servicePurchaseDTL.TaxableAmount + servicePurchaseDTL.ExciseAmount + servicePurchaseDTL.Tax1Amount) * servicePurchaseDTL.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherServiceSlabAmount(GSTSlab.FK_AnotherSlab, servicePurchaseDTL, db);
					if(dcanotherSlabAmount > 0)
					{
						servicePurchaseDTL.CGSTAmount = (dcanotherSlabAmount * servicePurchaseDTL.CGSTPerc / 100);
						servicePurchaseDTL.SGSTAmount = (dcanotherSlabAmount * servicePurchaseDTL.SGSTPerc / 100);
						servicePurchaseDTL.IGSTAmount = (dcanotherSlabAmount * servicePurchaseDTL.IGSTPerc / 100);
					}
				}
				if(GSTSlab.AddorLess == 1)
				{
					servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount + (servicePurchaseDTL.CGSTAmount + servicePurchaseDTL.SGSTAmount);
				}
				else
				{
					servicePurchaseDTL.NetAmount = servicePurchaseDTL.NetAmount - (servicePurchaseDTL.CGSTAmount + servicePurchaseDTL.SGSTAmount);
				}
			}
		}
	}
	private decimal? getAnotherServiceSlabAmount(int? slabid, IServiceDTL servicePurchaseDTL, atACCContextEntities db)
	{
		decimal? dcAmount = 0;
		Slab Slab = db.Slabs.Where(x => x.id == slabid).FirstOrDefault();
		switch(Slab.FK_MasterValueSlabType)
		{
			case (int)ENMVMTSlabType.TAX1:
				dcAmount = servicePurchaseDTL.Tax1Amount;
				break;
			case (int)ENMVMTSlabType.TAX2:
				dcAmount = servicePurchaseDTL.Tax2Amount;
				break;
			case (int)ENMVMTSlabType.TAX3:
				dcAmount = servicePurchaseDTL.Tax3Amount;
				break;
			case (int)ENMVMTSlabType.VAT:
				dcAmount = servicePurchaseDTL.VATAmount;
				break;
		}

		return dcAmount;
	}
	#endregion
	#region EmployeeCreation & Updation
	public Employee CreateEmployee(ref atACCContextEntities db, int contextID, string Code, string Name, int EmployeeType)
    {
        Employee employee = new Employee();
        employee.Code = Code;
        employee.Name = Name;
        AccountLedger accountLedger= CreateAccount(ref db,contextID,Code,Name,41,GlobalFunctions.CompanyCurrencyID,1);
        employee.FK_Account =accountLedger.id;
        employee.FK_MVEmployeeTypeID = EmployeeType;
        employee.ContextID = contextID;
        employee.LoginUserID = GlobalFunctions.LoginUserID;
        employee.LocationID = GlobalFunctions.LoginLocationID;
        db.Employees.AddObject(employee);
        return employee;
    }
    public void UpdateEmployee(ref atACCContextEntities db, int contextID, string Code, string Name, int EmployeeType,Employee employee)
    {
          
        employee.Code = Code;
        employee.Name = Name;
        employee.FK_MVEmployeeTypeID = EmployeeType;
        employee.ContextID = contextID;
        employee.LoginUserID = GlobalFunctions.LoginUserID;
        employee.LocationID = GlobalFunctions.LoginLocationID;
        db.ObjectStateManager.ChangeObjectState(employee, System.Data.EntityState.Modified);
        return ;
    }

    #endregion
    #region Account Posting
    #region GetSlab Account of Purchase
    public int getAccountIDofTax1Purchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett= entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2Purchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3Purchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofExcisePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofAdditionalTaxPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofRoundoffPurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.RoundoffPurchase && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Purchase).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region GetSlab Account of Sales
    public int getAccountIDofTax1Sales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2Sales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3Sales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofExciseSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofAdditionalTaxSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofRoundoffSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.RoundoffSales && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region GetSlab Account of Service Purchase
    public int getAccountIDofTax1ServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2ServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3ServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofExciseServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofAdditionalTaxServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofRoundoffServicePurchase(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.RoundoffPurchase && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServicePurchaseInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region GetSlab Account of Service Sales
    public int getAccountIDofTax1ServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2ServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3ServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofExciseServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.ExciseDuty && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofAdditionalTaxServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.AdditionalTax && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofRoundoffServiceSales(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.RoundoffSales && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.ServiceSalesInvoice).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region GetSlab Account of Receipt
    public int getAccountIDofTax1Receipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2Receipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3Receipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATReceipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTReceipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTReceipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTReceipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountReceipt(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Receipt).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region GetSlab Account of Payment
    public int getAccountIDofTax1Payment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX1 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax2Payment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX2 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofTax3Payment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.TAX3 && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofVATPayment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.VAT && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofCGSTPayment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.CGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofSGSTPayment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.SGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofIGSTPayment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENAdditionalSlabType.IGST && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    public int getAccountIDofDiscountPayment(List<SlabAccountSetting> entSlabAccountSettings)
    {
        SlabAccountSetting sett = entSlabAccountSettings.Where(x => x.FK_MVSlabTypeID == (int)ENMVMTSlabType.Discount && x.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Payment).SingleOrDefault();
        return sett.FK_AccountID.toInt32();
    }
    #endregion
    #region Posting Methods
    public void DeleteVoucher(int? _VoucherID, ref atACCContextEntities db)
    {
        if (_VoucherID == null) { return; }
        VoucherHDR entVoucherHdr = db.VoucherHDRs.Where(x => x.id == _VoucherID).SingleOrDefault();
        List<VoucherDTL> entVoucherDtls = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == _VoucherID).ToList();
        foreach (VoucherDTL vdtl in entVoucherDtls)
        {
            List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == vdtl.id).ToList();

            if (vaDtls != null)
            {
                foreach (var dtls in vaDtls)
                {
                    db.VoucherAnalysisDTLs.DeleteObject(dtls);
                }
            }
            db.DeleteObject(vdtl);
        }
        if (entVoucherHdr != null)
        {
            db.DeleteObject(entVoucherHdr);
        }
        
    }
    public void DecorateVoucherHdr(VoucherHDR entVoucherHdr,int _ContextID, string _VoucherNo, DateTime dtVoucherDate, int _TransactionCurrencyID, decimal _dcVoucherTotal, string _referenceNumber, string _TransactionType,int? iLocationID=null)
    {
        try
        {
            string sVoucherNo = "";
            entVoucherHdr.LoginUserID = GlobalFunctions.LoginUserID;
			if(iLocationID!=null)
			{
				entVoucherHdr.LocationID = iLocationID;
			}
			else
			{
				entVoucherHdr.LocationID = GlobalFunctions.LoginLocationID;
			}
            
            entVoucherHdr.ContextID = _ContextID;
            if (_VoucherNo == "")
            {
                sVoucherNo = "GL-" + _TransactionType + "-" + _referenceNumber;
            }
            else
            {
                sVoucherNo = _VoucherNo;
            }
            entVoucherHdr.VoucherNo = sVoucherNo;
            entVoucherHdr.VoucherDate = dtVoucherDate;
            entVoucherHdr.FK_FiscalPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entVoucherHdr.FK_TransactionCurrencyID = _TransactionCurrencyID;
            entVoucherHdr.ReferenceNumber = _referenceNumber;
            entVoucherHdr.VoucherTotal = _dcVoucherTotal;
            entVoucherHdr.TransactionType = _TransactionType;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void DecorateVoucherDtl(VoucherDTL Vdtl, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks)
    {
        try
        {
            Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
            Vdtl.FK_AccountID = _AccountID;
            Vdtl.Narration = _Narration;
            Vdtl.ExRate = _exRate;
            Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
            Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
            Vdtl.Comments = sComments;
            Vdtl.Remarks = sRemarks;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
		public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks)
		{
			AddVoucherDtl(entVoucherDtls, _FK_VoucherHdrID, _AccountID, _Narration, _exRate, _HomeCurrencyAmount, _TransactionCurrencyAmount, sComments, sRemarks, "", null);
        }
    public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks, string sNarration="",int? iSlNo = null)
    {
        try
        {
            VoucherDTL Vdtl = new VoucherDTL();
			
            Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
            Vdtl.FK_AccountID = _AccountID;
            Vdtl.Narration = _Narration; // = Particulars
            Vdtl.ExRate =( _exRate==0?1:_exRate);
            Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
            Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
            Vdtl.Comments = sComments;
            Vdtl.Remarks = sRemarks;
            Vdtl.Narration2 = sNarration;
			Vdtl.SlNo = iSlNo;
            entVoucherDtls.Add(Vdtl);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
	public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _Amount, int _DebitCredit, string sComments, string sRemarks)
	{
		//_DebitCredit = 1 for Debit, 
		//_DebitCredit = -1 from Credit
		decimal _HomeCurrencyAmount = _Amount * _exRate * _DebitCredit;
		decimal _TransactionCurrencyAmount = _Amount * _DebitCredit;
		AddVoucherDtl(entVoucherDtls, _FK_VoucherHdrID, _AccountID, _Narration, _exRate, _HomeCurrencyAmount, _TransactionCurrencyAmount,sComments,sRemarks);
	}
    private  void ValidateVoucher(VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDtl)
    {
        try
        {
            
            if (entVoucherHdr.VoucherNo.Trim() == "") { throw new Exception("Invalid Voucher No in VoucherHdr"); }
            if (entVoucherHdr.TransactionType.Trim() == "") { throw new Exception("Invalid Transaction Type in VoucherHdr"); }
            //if (entVoucherHdr.ReferenceNumber.Trim() == "") { throw new Exception("Invalid Reference Number in VoucherHdr"); }
            //if (entVoucherDtl.Count <= 0)
            //{
            //    throw new Exception("Voucher Dtl Must Contain More than 1 Record!");
            //}
            //if (entVoucherDtl.Sum(x => x.HomeCurrencyAmount).Round(5) != 0)
            //{
            //    throw new Exception("Sum of Voucher Dtls Home Curreny Must be Zero [Sum of Home Curreny=" + entVoucherDtl.Sum(x => x.HomeCurrencyAmount).ToString() + "]");
            //}
            //if (entVoucherDtl.Sum(x => x.TransactionCurrencyAmount).Round(5) != 0)
            //{
            //    throw new Exception("Sum of Voucher Dtls Transaction Curreny Must be Zero [Sum of Transaction Currency=" + entVoucherDtl.Sum(x=>x.TransactionCurrencyAmount) + "]" );
            //}
            if (entVoucherDtl != null)
            {
				    foreach (VoucherDTL vdtl in entVoucherDtl)
				    {
						//if (vdtl.TransactionCurrencyAmount != (vdtl.HomeCurrencyAmount / vdtl.ExRate))
						//{
						//    throw new Exception("Mismatch in Transaction Currency And Local Currency");
						//}
						if (entVoucherHdr.TransactionType != "OBP" && entVoucherHdr.TransactionType != "OBS")
						{
							CheckBudget(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id);

							CheckCreditLimitAndDayLimit(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id, entVoucherHdr.VoucherDate.ToDateTime());
						}
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public void CheckBudget(int iAccountID,decimal dcmAmount, int VoucherHdrID)
    {
        try
        {
            if (GlobalFunctions.strBudgetExceeded == "0")
            {
                return;
            }
            atACCContextEntities db1 = atContext.CreateContext();
			decimal dcmCurrentBalance = getAccountBalance(iAccountID, VoucherHdrID);
            string sLedgerName = getLedNameFromAccountID(iAccountID);
            decimal dcmNetBalance = dcmCurrentBalance + dcmAmount;
            string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            //var budgets=from hdr in db1.BudgetHDRs
            //            join dtl in db1.BudgetDTLs
            //            on hdr.id equals dtl.FK_BudgetHDRID
            //            where 
            decimal dcmBudgetedAmount = db1.BudgetDTLs.Where(x => x.FK_AccountID == iAccountID
                ).Sum(x => x.AllocatedAmount).ToDecimal();
            if (dcmBudgetedAmount == 0) { return; }
            if (dcmNetBalance > dcmBudgetedAmount)
            {                
                if (GlobalFunctions.strBudgetExceeded=="1")
                {
                    if (MessageBox.Show("Budget Exceeded for Account " + sLedgerName + " Budgeted Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmBudgetedAmount) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                         throw new Exception("");
                    }
                }
                else
                {
                    throw new Exception("Budget Exceeded for Account " + sLedgerName + " Budgeted Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmBudgetedAmount) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance));
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
        
    }
	public void CheckCreditLimitAndDayLimit(int iAccountID, decimal dcmAmount, int VoucherHdrID,DateTime dtVoucherDate)
	{
		try
		{
			if (GlobalFunctions.strCreditLimitExceeded == "0" &&
					!GlobalFunctions.blnUsrBlockDayLimitExceeded &&
					GlobalFunctions.strDayLimitExceeded == "0")
				return;

            atACCContextEntities db1 = atContext.CreateContext();
			decimal dcmCurrentBalance = getAccountBalance(iAccountID, VoucherHdrID);
            decimal dcmTodaysBalance = getToDaysBalance(iAccountID, VoucherHdrID, dtVoucherDate);
            string sLedgerName = getLedNameFromAccountID(iAccountID);
			decimal dcmNetBalance = dcmCurrentBalance + dcmAmount;
            decimal dcmNetTodaysBalance = dcmTodaysBalance + dcmAmount;
			decimal dcmCreditLimit = 0,dcmDayLimit=0;
            string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            if(db1.Suppliers.Where(x=>x.FK_Account==iAccountID).Any())
			{
                SupplierDTL _supplierDTL = (from s in db1.Suppliers
								  join sd in db1.SupplierDTLs on s.id equals sd.FK_SupplierID
								  where s.FK_Account == iAccountID
								  select sd).SingleOrDefault();
                if (_supplierDTL != null)
                {
                    dcmCreditLimit = _supplierDTL.CreditLimit.ToDecimal()*-1;
                    dcmDayLimit = _supplierDTL.DayLimit.ToDecimal()*-1;
                }
			}
			else if(db1.Parties.Where(x=>x.FK_Account==iAccountID).Any())
			{
				PartyDTL _partyDtl = (from p in db1.Parties
								  join pd in db1.PartyDTLs on p.id equals pd.FK_PartyID
								  where p.FK_Account == iAccountID
								  select pd).SingleOrDefault();
                if (_partyDtl != null)
                {
                    dcmCreditLimit = _partyDtl.CreditLimit.ToDecimal();
                    dcmDayLimit = _partyDtl.DayLimit.ToDecimal();
                }
			}
            // Check Credit Limit
            if((dcmCreditLimit > 0 ? dcmNetBalance > dcmCreditLimit : dcmNetBalance < dcmCreditLimit) && dcmCreditLimit!=0)
			{
                if(GlobalFunctions.strCreditLimitExceeded == "1")
				{
					if(MessageBox.Show("Credit Limit Exceeded for Account " + sLedgerName + " Credit Limit Amount: " +  GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
					{
						throw new Exception("");
					}
				}
				else if(GlobalFunctions.strCreditLimitExceeded == "2")
				{
                    throw new Exception("Credit Limit Exceeded for Account " + sLedgerName + " Credit Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance));
				}
			}
            //Check Day Limit
            if ((dcmDayLimit > 0 ? dcmNetTodaysBalance > dcmDayLimit : dcmNetTodaysBalance < dcmDayLimit) && dcmDayLimit!=0)
            {
                if (GlobalFunctions.blnUsrBlockDayLimitExceeded)
                {
                    throw new Exception("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance));
                }
                if (GlobalFunctions.strDayLimitExceeded == "1")
                {
                    if (MessageBox.Show("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        throw new Exception("");
                    }
                }
                else if (GlobalFunctions.strDayLimitExceeded == "2")
                {
                    throw new Exception("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance));
                }
            }
		}
		catch(Exception ex)
		{
			throw ex;
		}

	}
        public bool CheckSalesmanCreditLimit(int iSalesmanID, decimal dcmAmount, int VoucherHdrID, DateTime dtVoucherDate)
        {
            try
            {
                if (GlobalFunctions.strSalesmanCreditLimitExceeded == "0")
                    return true;

                atACCContextEntities db1 = atContext.CreateContext();
				string sSalesmanName = db1.Employees.Where(x=> x.id == iSalesmanID)
					.Select(x => x.Name)
					.FirstOrDefault();
				if (sSalesmanName == null) return true;
				decimal dcmCurrentBalance = 0;
				var accounsts = (from phdr in db1.Parties
								 join pdtl in db1.PartyDTLs on phdr.id equals pdtl.FK_PartyID
								 where pdtl.FK_EmployeeSalesRep == iSalesmanID
								 select phdr.FK_Account ?? 0
								 )
								.ToList();
				foreach (var iAccountID in accounsts)
				{
                    dcmCurrentBalance += getAccountBalance(iAccountID, VoucherHdrID);
                }
				
                decimal dcmNetBalance = dcmCurrentBalance + dcmAmount;
                decimal dcmCreditLimit = 0;
                string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                EmployeeDTL employeeDTL = db1.EmployeeDTLs.FirstOrDefault(x=> x.FK_EmployeeID == iSalesmanID);
                if (employeeDTL != null)
                {
                    dcmCreditLimit = employeeDTL.CreditLimit.ToDecimal();
                }
                // Check Credit Limit
                if ((dcmCreditLimit > 0 ? dcmNetBalance > dcmCreditLimit : dcmNetBalance < dcmCreditLimit) && dcmCreditLimit != 0)
                {
                    if (GlobalFunctions.strCreditLimitExceeded == "1")
                    {
                        if (MessageBox.Show("Credit Limit Exceeded for Salesman '" + sSalesmanName + "',\nDo You Want to Continue ? \n\nCredit Limit Amount:   " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " \nPosting Amount:   " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance) , MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                        {
							return false;
                        }
                    }
                    else if (GlobalFunctions.strCreditLimitExceeded == "2")
                    {
                        atMessageBox.Show("Credit Limit Exceeded for Salesman '" + sSalesmanName + "'. \n\nCredit Limit Amount:   " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " \nPosting Amount:   " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance));
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities db,List<AnalysisDTL> entAnalysisDTLs)
    {
        try
        {
            ValidateVoucher(entVoucherHdr, entVoucherDTLs);
            return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs)
    {
        try
        {
            ValidateVoucher(entVoucherHdr, entVoucherDTLs);
            return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs,decimal ValidateAmount)
    {
        try
        {
            if (entVoucherHdr.VoucherNo.Trim() == "") { throw new Exception("Invalid Voucher No in VoucherHdr"); }
            if (entVoucherHdr.TransactionType.Trim() == "") { throw new Exception("Invalid Transaction Type in VoucherHdr"); }
            if (entVoucherDTLs != null)
            {
                foreach (VoucherDTL vdtl in entVoucherDTLs)
                {
                    CheckBudget(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id);
                    CheckCreditLimitAndDayLimit(vdtl.FK_AccountID.toInt32(), ValidateAmount, entVoucherHdr.id, entVoucherHdr.VoucherDate.ToDateTime());
                }
            }
            return PostToDb(newRecord, entVoucherHdr, entVoucherDTLs, ref db, entAnalysisDTLs);
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
	
		public VoucherHDR GetVoucherHDR(atACCContextEntities db, bool newRec, int? iVoucherHDRID, out bool blnNewVoucher)
        {
			if (!newRec && (iVoucherHDRID ?? 0) != 0)
			{
				blnNewVoucher = false;
				return db.VoucherHDRs.Where(x => x.id == iVoucherHDRID).SingleOrDefault();
			}
			else
			{
				blnNewVoucher = true;
				return new VoucherHDR();
			}
		}
		public ENAccountGroups? GetAccountGroup(atACCContextEntities db, int iAccID)
	{
		int? iAccGroupID = db.AccountLedgers.Where(x => x.id == iAccID).Select(x => x.FK_AccountGroupID).FirstOrDefault();
		if(iAccGroupID != null)
			return (ENAccountGroups)iAccGroupID;
		else
			return null;
	}
    private VoucherHDR PostToDb(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities db, List<AnalysisDTL> entAnalysisDTLs)
    {
        try
        {
            #region Adding or Updating VoucherHdr
            if (newRecord)
            {
                entVoucherHdr.FK_SessionID = GlobalFunctions.LoginSessionID;
                db.VoucherHDRs.AddObject(entVoucherHdr);
            }
            #endregion
            #region Delete Existing Voucher Dtls
            if (!newRecord)
            {
                List<VoucherDTL> entOldVoucherDtl;
                entOldVoucherDtl = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entVoucherHdr.id).ToList();
                foreach (VoucherDTL dtlold in entOldVoucherDtl)
                {
                    db.VoucherDTLs.DeleteObject(dtlold);
                    List<VoucherAnalysisDTL> vaDtls = db.VoucherAnalysisDTLs.Where(x => x.FK_VoucherDTLID == dtlold.id).ToList();
                    if (vaDtls != null)
                    {
                        foreach (var dtls in vaDtls)
                        {
                            db.VoucherAnalysisDTLs.DeleteObject(dtls);
                        }
                    }
                }
            }
            #endregion
            #region Adding of VoucherDtls

            foreach (VoucherDTL dtl in entVoucherDTLs)
            {
                dtl.id = iAnalysisPostCounter;
                dtl.FK_SessionID = GlobalFunctions.LoginSessionID;
                dtl.FK_VoucherHDRID = entVoucherHdr.id;
                dtl.ContextID = entVoucherHdr.ContextID;
                db.VoucherDTLs.AddObject(dtl);
                if (entAnalysisDTLs != null)
                {

                    foreach (var aDtls in entAnalysisDTLs)
                    {
                        VoucherAnalysisDTL vaDTLs = new VoucherAnalysisDTL();
                        vaDTLs.LoginUserID = GlobalFunctions.LoginUserID;
                        vaDTLs.LocationID = GlobalFunctions.LoginLocationID;
                        vaDTLs.FK_FiscalPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                        vaDTLs.FK_VoucherDTLID = dtl.id;
                        vaDTLs.VoucherDate = entVoucherHdr.VoucherDate;
                        vaDTLs.FK_AnalysisTypeID = aDtls.AnalysisType;
                        vaDTLs.FK_AnalysisID = aDtls.AnalysisValue;
                        vaDTLs.Percentage = aDtls.Percentage;
                        vaDTLs.FK_AccountID = dtl.FK_AccountID;
                        vaDTLs.Narration = dtl.Narration;
                        vaDTLs.ExRate = dtl.ExRate;
                        vaDTLs.HomeCurrencyAmount = dtl.HomeCurrencyAmount * (aDtls.Percentage / 100);
                        vaDTLs.TransactionCurrencyAmount = dtl.TransactionCurrencyAmount * (aDtls.Percentage / 100);
                        vaDTLs.FK_SessionID = dtl.FK_SessionID;
                        vaDTLs.Comments = dtl.Comments;
                        vaDTLs.Remarks = dtl.Remarks;
                        db.VoucherAnalysisDTLs.AddObject(vaDTLs);

                    }

                }
                iAnalysisPostCounter--;
            }
            return entVoucherHdr;
            #endregion
        }
        catch (Exception ex)
        {
            throw ex;
        }
              
    }
    private VoucherHDR PostToDbMaintainLog(bool newRecord,VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities db)
    {
        try
        {
            List<VoucherDTL> entOldVoucherDtls;
            entOldVoucherDtls = db.VoucherDTLs.Where(x => x.FK_VoucherHDRID == entVoucherHdr.id).ToList();
            #region Adding or Updating VoucherHdr
            if (newRecord)
            {
                db.VoucherHDRs.AddObject(entVoucherHdr);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entVoucherHdr, System.Data.EntityState.Modified);
            }
            #endregion
            #region Removing DeletedVoucherDtls
            var vh1 = entOldVoucherDtls.Select(x => new { id = x.id });
            var vh2 = entVoucherDTLs.Select(y => new { id = y.id });
            var vhdeletedItems = vh1.Except(vh2);
            foreach (var vhdeletedItem in vhdeletedItems)
            {
                VoucherDTL andelItem = entOldVoucherDtls.Where(x => x.id == vhdeletedItem.id).First();
                db.VoucherDTLs.DeleteObject(andelItem);
                entVoucherDTLs.Remove(andelItem);
            }
            #endregion
            #region Adding or Updating of VoucherDtls
            foreach (VoucherDTL dtl in entVoucherDTLs)
            {
                dtl.FK_VoucherHDRID = entVoucherHdr.id;
                dtl.ContextID = entVoucherHdr.ContextID;
                if (db.VoucherDTLs.Where(x => x.id == dtl.id).ToList().Count == 0)
                {
                    db.VoucherDTLs.AddObject(dtl);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(dtl, System.Data.EntityState.Modified);
                }
            }
            return entVoucherHdr;
            #endregion
        }
        catch (Exception ex)
        {
            throw ex;
			}
		}
		#endregion
		#endregion
		#region DrillDown Functions
		public bool IsMenuVisible(EnContextID contextID)
		{
            MenuDetail menuDetail = GlobalFunctions.entMenuDetails.Where(x => x.id == (int)contextID).FirstOrDefault();
			if (menuDetail != null)
				return menuDetail.MenuVisible ?? false;
			return false;
        }
		public bool IsDateInFY(DateTime dt)
		{
			if (dt >= GlobalFunctions2.financialPeriod.FromDate && dt <= GlobalFunctions2.financialPeriod.ToDate.ToDateTime())
				return true;
			else
			{
				atMessageBox.Show("Voucher Date not in Current Financial Period");
				return false;
			}


        }
		public void DrillDownTransactionAsNewTab(EnContextID contextID, int iTransactionID)
		{
			if (!IsMenuVisible(contextID)) return;

			UIHelper uiHelper = new UIHelper();
			if (contextID == EnContextID.ANI_POSView)
			{
				Form frm = uiHelper.GetForm((int)EnContextID.ANI_POSView);
				atACC.UI.NewDash.CreateNewPage(frm);
				((IPOSView)frm).ReLoadData(iTransactionID);
			}
			else
			{
				SearchFormBase2 frm = (SearchFormBase2)uiHelper.GetForm((int)contextID);
				atACC.UI.NewDash.CreateNewPage(frm);
				frm.ReLoadData(iTransactionID);
				frm.onPopulate();
                frm.AfterOnPopulate();
			}
		}
		public void DrillDownTransaction(EnContextID contextID, int iTransactionID)
	    {
            if (!IsMenuVisible(contextID)) return;

            UIHelper uiHelper = new UIHelper();
            if (contextID == EnContextID.ANI_POSView)
            {
                Form frm = uiHelper.GetForm((int)EnContextID.ANI_POSView);
                frm.Show();
                ((IPOSView)frm).ReLoadData(iTransactionID);
            }
            else
            {
                SearchFormBase2 frm = (SearchFormBase2)uiHelper.GetForm((int)contextID);
                frm.FromOtherForm = true;
				frm.Icon = UI.UIClasses.UICommon.frmNewDashboard.Icon;
                frm.Show();
                frm.ReLoadData(iTransactionID);
                frm.onPopulate();
                frm.AfterOnPopulate();
            }
	    }
		public void DrillDownTransactionFromType(string sType, int iTransactionID)
		{
			using (atACCContextEntities db = atContext.CreateContext())
			{
				switch (sType)
				{
					case "CR":
						CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CashReceiptHDR != null)
						{
							if (!IsDateInFY(CashReceiptHDR.VoucherDate.Value)) return;
							DrillDownTransaction(EnContextID.ANI_CashReceiptView, CashReceiptHDR.id);
						}
						break;
					case "CP":
						CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CashPaymentHDR != null)
						{
                            if (!IsDateInFY(CashPaymentHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CashPaymentView, CashPaymentHDR.id);
						}
						break;
                    case "BR":
                        BankVoucherDTL bankrecVoucherdtl = db.BankVoucherDTLs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        int bankrecvouherhdrid = bankrecVoucherdtl.FK_BankVoucherHDRID.ToInt32();
                        BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == bankrecvouherhdrid).SingleOrDefault();
                        if (BankReceiptHDR != null)
                        {
                            if (!IsDateInFY(BankReceiptHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                        }
                        break;
                    case "BP":
                        BankVoucherDTL bankpayVoucherdtl = db.BankVoucherDTLs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        int bankpayvouherhdrid = bankpayVoucherdtl.FK_BankVoucherHDRID.ToInt32();
                        BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == bankpayvouherhdrid).SingleOrDefault();
                        if (BankPaymentHDR != null)
                        {
                            if (!IsDateInFY(BankPaymentHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                        }
                        break;
					case "JP":
						OpeningBalanceHDR OpeningBalanceHDR = db.OpeningBalanceHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (OpeningBalanceHDR != null)
						{
                            if (!IsDateInFY(OpeningBalanceHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_OpeningBalance, OpeningBalanceHDR.id);
						}
						break;
					case "JE":
						JournalEntryHDR JournalentryHDR = db.JournalEntryHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (JournalentryHDR != null)
						{
                            if (!IsDateInFY(JournalentryHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_JournalEntryView, JournalentryHDR.id);
						}
						break;
					case "CN":
						CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CreditnoteHDR != null)
						{
                            if (!IsDateInFY(CreditnoteHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CreditNoteView, CreditnoteHDR.id);
						}
						break;
					case "DR":
						DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (DebitNoteHDR != null)
						{
                            if (!IsDateInFY(DebitNoteHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_DebitNoteView, DebitNoteHDR.id);
						}
						break;
					case "PI":
						PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (PurchaseHDR != null)
						{
                            if (!IsDateInFY(PurchaseHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
						}
						break;
					case "PR":
						PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (PurchaseReturnHDR != null)
						{
                            if (!IsDateInFY(PurchaseReturnHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
						}
						break;
					case "SI":
						SalesHDR salesHdr = db.SalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salesHdr != null)
						{
                            if (!IsDateInFY(salesHdr.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesHdr.id);
						}
						break;
					case "SR":
						SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salesReturnHdr != null)
						{
                            if (!IsDateInFY(salesReturnHdr.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
						}
						break;
					case "FS":
						FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (FloorSalesHDR != null)
						{
                            if (!IsDateInFY(FloorSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
						}
						break;
					case "CS":
						CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CounterSalesHDR != null)
						{
                            if (!IsDateInFY(CounterSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
						}
						break;
					case "POS":
						POSHDR POSHDR = db.POSHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (POSHDR != null)
						{
                            if (!IsDateInFY(POSHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_POSView, POSHDR.id);
						}
						break;
					case "SVPI":
						ServicePurchaseHDR ServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (ServicePurchaseHDR != null)
						{
                            if (!IsDateInFY(ServicePurchaseHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_srvPurchaseInvoice, ServicePurchaseHDR.id);
						}
						break;
					case "SVSI":
						ServiceSalesHDR ServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (ServiceSalesHDR != null)
						{
                            if (!IsDateInFY(ServiceSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, ServiceSalesHDR.id);
						}
						break;

					case "PI-PAY":
						PurchaseHDR Purchasepay = db.PurchaseHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
						if (Purchasepay != null)
						{
                            if (!IsDateInFY(Purchasepay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchasepay.id);
						}
						break;
					case "PI-AG-COM":
						PurchaseHDR Purchaseagcom = db.PurchaseHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (Purchaseagcom != null)
						{
                            if (!IsDateInFY(Purchaseagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchaseagcom.id);
						}
						break;
					case "SI-PAY":
						SalesHDR salespay = db.SalesHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salespay != null)
						{
                            if (!IsDateInFY(salespay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salespay.id);
						}
						break;
					case "SI-AG-COM":
						SalesHDR salesagcom = db.SalesHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salesagcom != null)
						{
                            if (!IsDateInFY(salesagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesagcom.id);
						}
						break;
					case "SI-SM-COM":
						SalesHDR salescom = db.SalesHDRs.Where(x => x.FK_SalesmanCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salescom != null)
						{
                            if (!IsDateInFY(salescom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salescom.id);
						}
						break;

					case "ADV-PAY":
						AdvanceorLoanHDR advance = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (advance != null)
						{
                            if (!IsDateInFY(advance.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_AdvanceView, advance.id);
						}
						break;
					case "LON-PAY":
						AdvanceorLoanHDR loan = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (loan != null)
						{
                            if (!IsDateInFY(loan.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_LoanView, loan.id);
						}
						break;
					case "SAL_PRO":
						SalaryProcessingHDR salpro = db.SalaryProcessingHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salpro != null)
						{
                            if (!IsDateInFY(salpro.ProcessingDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_SalaryProcessingView, salpro.id);
						}
						break;
					case "SAL_PAY":
						SalaryPaymentHDR salpay = db.SalaryPaymentHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salpay != null)
						{
                            if (!IsDateInFY(salpay.PaymentDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_SalaryPaymentView, salpay.id);
						}
						break;
					case "CTR":
						ContraVoucher contravoucherfrom = db.ContraVouchers.Where(x => x.FK_FromVoucherID == iTransactionID).SingleOrDefault();
						ContraVoucher contravoucherto = db.ContraVouchers.Where(x => x.FK_ToVoucherID == iTransactionID).SingleOrDefault();
						if (contravoucherfrom != null)
						{
                            if (!IsDateInFY(contravoucherfrom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ContraVoucherView, contravoucherfrom.id);
						}
						if (contravoucherto != null)
						{
                            if (!IsDateInFY(contravoucherto.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ContraVoucherView, contravoucherto.id);
						}
						break;
					case "SRVE-PAY":
						ServiceEntry serviceentry = db.ServiceEntries.Where(x => x.FK_PaymentHDRID == iTransactionID).SingleOrDefault();
						if (serviceentry != null)
						{
                            if (!IsDateInFY(serviceentry.EntryDate.Value)) return;
                            DrillDownTransaction(EnContextID.SVS_ServiceEntryView, serviceentry.id);
						}
						break;
					case "SVDESP-PAY":
						ServiceDispatch servicedispatch = db.ServiceDispatches.Where(x => x.FK_PaymentHDRID == iTransactionID).SingleOrDefault();
						if (servicedispatch != null)
						{
                            if (!IsDateInFY(servicedispatch.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.SVS_FrmServiceDispatch, servicedispatch.id);
						}
						break;
					case "SI-AG-PAY":
						SalesHDR agentpay = db.SalesHDRs.Where(x => x.FK_AgentCommissionPaymentHDRID == iTransactionID).SingleOrDefault();
						if (agentpay != null)
						{
                            if (!IsDateInFY(agentpay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, agentpay.id);
						}
						break;
					case "SR-AG-COM":
						SalesReturnHDR salesReturnagcom = db.SalesReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salesReturnagcom != null)
						{
                            if (!IsDateInFY(salesReturnagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnagcom.id);
						}
						break;
					case "PR-AG-COM":
						PurchaseReturnHDR PurchaseReturnagcom = db.PurchaseReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (PurchaseReturnagcom != null)
						{
                            if (!IsDateInFY(PurchaseReturnagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnagcom.id);
						}
						break;
					case "OBS":
						Supplier sup = db.Suppliers.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (sup != null)
						{
							SupplierDTL supDtl = db.SupplierDTLs.FirstOrDefault(x => x.FK_SupplierID == sup.id);
                            if (!IsDateInFY(supDtl.OBDate.ToDateTime())) return;
                            DrillDownTransaction(EnContextID.ANI_Supplier, sup.id);
						}
						break;
					case "OBP":
						Party pty = db.Parties.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (pty != null)
						{
                            PartyDTL ptyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == pty.id);
                            if (!IsDateInFY(ptyDtl.OBDate.ToDateTime())) return;
                            DrillDownTransaction(EnContextID.ANI_Party, pty.id);
						}
						break;
				}
			}
		}
        public void DrillDownTransactionFromID(string sType, int iTransactionID)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                switch (sType)
                {
                    case "CR":
                        CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (CashReceiptHDR != null)
                        {
                            if (!IsDateInFY(CashReceiptHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CashReceiptView, CashReceiptHDR.id);
                        }
                        break;
                    case "CP":
                        CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (CashPaymentHDR != null)
                        {
                            if (!IsDateInFY(CashPaymentHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CashPaymentView, CashPaymentHDR.id);
                        }
                        break;
                    case "BR":                        
                        BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (BankReceiptHDR != null)
                        {
                            if (!IsDateInFY(BankReceiptHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                        }
                        break;
                    case "BP":                        
                        BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (BankPaymentHDR != null)
                        {
                            if (!IsDateInFY(BankPaymentHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                        }
                        break;
                    case "JP":
                        OpeningBalanceHDR OpeningBalanceHDR = db.OpeningBalanceHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        if (OpeningBalanceHDR != null)
                        {
                            if (!IsDateInFY(OpeningBalanceHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_OpeningBalance, OpeningBalanceHDR.id);
                        }
                        break;
                    case "JE":
                        JournalEntryHDR JournalentryHDR = db.JournalEntryHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        if (JournalentryHDR != null)
                        {
                            if (!IsDateInFY(JournalentryHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_JournalEntryView, JournalentryHDR.id);
                        }
                        break;
                    case "CN":
                        CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (CreditnoteHDR != null)
                        {
                            if (!IsDateInFY(CreditnoteHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CreditNoteView, CreditnoteHDR.id);
                        }
                        break;
                    case "DR":
                        DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (DebitNoteHDR != null)
                        {
                            if (!IsDateInFY(DebitNoteHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_DebitNoteView, DebitNoteHDR.id);
                        }
                        break;
                    case "PI":
                        PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (PurchaseHDR != null)
                        {
                            if (!IsDateInFY(PurchaseHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                        }
                        break;
                    case "PR":
                        PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (PurchaseReturnHDR != null)
                        {
                            if (!IsDateInFY(PurchaseReturnHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
                        }
                        break;
                    case "SI":
                        SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (salesHdr != null)
                        {
                            if (!IsDateInFY(salesHdr.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesHdr.id);
                        }
                        break;
                    case "SR":
                        SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (salesReturnHdr != null)
                        {
                            if (!IsDateInFY(salesReturnHdr.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
                        }
                        break;
                    case "FS":
                        FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (FloorSalesHDR != null)
                        {
                            if (!IsDateInFY(FloorSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
                        }
                        break;
                    case "CS":
                        CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (CounterSalesHDR != null)
                        {
                            if (!IsDateInFY(CounterSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
                        }
                        break;
                    case "POS":
                        POSHDR POSHDR = db.POSHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (POSHDR != null)
                        {
                            if (!IsDateInFY(POSHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_POSView, POSHDR.id);
                        }
                        break;
                    case "SVPI":
                        ServicePurchaseHDR ServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (ServicePurchaseHDR != null)
                        {
                            if (!IsDateInFY(ServicePurchaseHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_srvPurchaseInvoice, ServicePurchaseHDR.id);
                        }
                        break;
                    case "SVSI":
                        ServiceSalesHDR ServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (ServiceSalesHDR != null)
                        {
                            if (!IsDateInFY(ServiceSalesHDR.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, ServiceSalesHDR.id);
                        }
                        break;

                    case "PI-PAY":
                        PurchaseHDR Purchasepay = db.PurchaseHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (Purchasepay != null)
                        {
                            if (!IsDateInFY(Purchasepay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchasepay.id);
                        }
                        break;
                    case "PI-AG-COM":
                        PurchaseHDR Purchaseagcom = db.PurchaseHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (Purchaseagcom != null)
                        {
                            if (!IsDateInFY(Purchaseagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchaseagcom.id);
                        }
                        break;
                    case "SI-PAY":
                        SalesHDR salespay = db.SalesHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (salespay != null)
                        {
                            if (!IsDateInFY(salespay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salespay.id);
                        }
                        break;
                    case "SI-AG-COM":
                        SalesHDR salesagcom = db.SalesHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (salesagcom != null)
                        {
                            if (!IsDateInFY(salesagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesagcom.id);
                        }
                        break;
                    case "SI-SM-COM":
                        SalesHDR salescom = db.SalesHDRs.Where(x => x.FK_SalesmanCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (salescom != null)
                        {
                            if (!IsDateInFY(salescom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, salescom.id);
                        }
                        break;

                    case "ADV-PAY":
                        AdvanceorLoanHDR advance = db.AdvanceorLoanHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (advance != null)
                        {
                            if (!IsDateInFY(advance.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_AdvanceView, advance.id);
                        }
                        break;
                    case "LON-PAY":
                        AdvanceorLoanHDR loan = db.AdvanceorLoanHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (loan != null)
                        {
                            if (!IsDateInFY(loan.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_LoanView, loan.id);
                        }
                        break;
                    case "SAL_PRO":
                        SalaryProcessingHDR salpro = db.SalaryProcessingHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (salpro != null)
                        {
                            if (!IsDateInFY(salpro.ProcessingDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_SalaryProcessingView, salpro.id);
                        }
                        break;
                    case "SAL_PAY":
                        SalaryPaymentHDR salpay = db.SalaryPaymentHDRs.Where(x => x.id == iTransactionID).SingleOrDefault();
                        if (salpay != null)
                        {
                            if (!IsDateInFY(salpay.PaymentDate.Value)) return;
                            DrillDownTransaction(EnContextID.PRS_SalaryPaymentView, salpay.id);
                        }
                        break;
                    case "CTR":
                        ContraVoucher contravoucherfrom = db.ContraVouchers.Where(x => x.FK_FromVoucherID == iTransactionID).SingleOrDefault();
                        ContraVoucher contravoucherto = db.ContraVouchers.Where(x => x.FK_ToVoucherID == iTransactionID).SingleOrDefault();
                        if (contravoucherfrom != null)
                        {
                            if (!IsDateInFY(contravoucherfrom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ContraVoucherView, contravoucherfrom.id);
                        }
                        if (contravoucherto != null)
                        {
                            if (!IsDateInFY(contravoucherto.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_ContraVoucherView, contravoucherto.id);
                        }
                        break;
                    case "SRVE-PAY":
                        ServiceEntry serviceentry = db.ServiceEntries.Where(x => x.FK_PaymentHDRID == iTransactionID).SingleOrDefault();
                        if (serviceentry != null)
                        {
                            if (!IsDateInFY(serviceentry.EntryDate.Value)) return;
                            DrillDownTransaction(EnContextID.SVS_ServiceEntryView, serviceentry.id);
                        }
                        break;
                    case "SVDESP-PAY":
                        ServiceDispatch servicedispatch = db.ServiceDispatches.Where(x => x.FK_PaymentHDRID == iTransactionID).SingleOrDefault();
                        if (servicedispatch != null)
                        {
                            if (!IsDateInFY(servicedispatch.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.SVS_FrmServiceDispatch, servicedispatch.id);
                        }
                        break;
                    case "SI-AG-PAY":
                        SalesHDR agentpay = db.SalesHDRs.Where(x => x.FK_AgentCommissionPaymentHDRID == iTransactionID).SingleOrDefault();
                        if (agentpay != null)
                        {
                            if (!IsDateInFY(agentpay.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesInvoice, agentpay.id);
                        }
                        break;
                    case "SR-AG-COM":
                        SalesReturnHDR salesReturnagcom = db.SalesReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (salesReturnagcom != null)
                        {
                            if (!IsDateInFY(salesReturnagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnagcom.id);
                        }
                        break;
                    case "PR-AG-COM":
                        PurchaseReturnHDR PurchaseReturnagcom = db.PurchaseReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
                        if (PurchaseReturnagcom != null)
                        {
                            if (!IsDateInFY(PurchaseReturnagcom.VoucherDate.Value)) return;
                            DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnagcom.id);
                        }
                        break;
                    case "OBS":
                        Supplier sup = db.Suppliers.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        if (sup != null)
                        {
                            SupplierDTL supDtl = db.SupplierDTLs.FirstOrDefault(x => x.FK_SupplierID == sup.id);
                            if (!IsDateInFY(supDtl.OBDate.ToDateTime())) return;
                            DrillDownTransaction(EnContextID.ANI_Supplier, sup.id);
                        }
                        break;
                    case "OBP":
                        Party pty = db.Parties.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        if (pty != null)
                        {
                            PartyDTL ptyDtl = db.PartyDTLs.FirstOrDefault(x => x.FK_PartyID == pty.id);
                            if (!IsDateInFY(ptyDtl.OBDate.ToDateTime())) return;
                            DrillDownTransaction(EnContextID.ANI_Party, pty.id);
                        }
                        break;
                }
            }
        }
        public void ShowHistory(string sTableName,int iTransactionID)
    {
        HistoryView frm = new HistoryView(sTableName,iTransactionID);
        frm.ShowDialog();
    }
		public void ShowHistoryFromType(string sType, int iTransactionID)
		{
			using (atACCContextEntities db = atContext.CreateContext())
			{
				switch (sType)
				{
					case "CR":
						CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CashReceiptHDR != null)
						{
							ShowHistory("TB_ANI_CashHDR_Log", CashReceiptHDR.id);
						}
						break;
					case "CP":
						CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CashPaymentHDR != null)
						{
							ShowHistory("TB_ANI_CashHDR_Log", CashPaymentHDR.id);
						}
						break;
                    case "BR":
                        BankVoucherDTL bankrecVoucherdtl = db.BankVoucherDTLs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        int bankrecvouherhdrid = bankrecVoucherdtl.FK_BankVoucherHDRID.ToInt32();
                        BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == bankrecvouherhdrid).SingleOrDefault();
                        if (BankReceiptHDR != null)
                        {
                            ShowHistory("TB_ANI_BankVoucherHDR_Log", BankReceiptHDR.id);
                        }
                        break;
                    case "BP":
                        BankVoucherDTL bankpayVoucherdtl = db.BankVoucherDTLs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
                        int bankpayvouherhdrid = bankpayVoucherdtl.FK_BankVoucherHDRID.ToInt32();
                        BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == bankpayvouherhdrid).SingleOrDefault();
                        if (BankPaymentHDR != null)
                        {
                            ShowHistory("TB_ANI_BankVoucherHDR_Log", BankPaymentHDR.id);
                        }
                        break;
					case "JP":
						OpeningBalanceHDR OpeningBalanceHDR = db.OpeningBalanceHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (OpeningBalanceHDR != null)
						{
							ShowHistory("TB_ANI_OpeningBalanceHDR_Log", OpeningBalanceHDR.id);
						}
						break;
					case "JE":
						JournalEntryHDR JournalentryHDR = db.JournalEntryHDRs.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (JournalentryHDR != null)
						{
							ShowHistory("TB_ANI_JournalEntryHDR_Log", JournalentryHDR.id);
						}
						break;
					case "CN":
						CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CreditnoteHDR != null)
						{
							ShowHistory("TB_ANI_CreditNoteHDR_Log", CreditnoteHDR.id);
						}
						break;
					case "DR":
						DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (DebitNoteHDR != null)
						{
							ShowHistory("TB_ANI_DebitNoteHDR_Log", DebitNoteHDR.id);
						}
						break;
					case "PI":
						PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (PurchaseHDR != null)
						{
							ShowHistory("TB_ANI_PurchaseHDR_Log", PurchaseHDR.id);
						}
						break;
					case "PR":
						PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (PurchaseReturnHDR != null)
						{
							ShowHistory("TB_ANI_PurchaseReturnHDR_Log", PurchaseReturnHDR.id);
						}
						break;
					case "SI":
						SalesHDR salesHdr = db.SalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salesHdr != null)
						{
							ShowHistory("TB_ANI_SalesHDR_Log", salesHdr.id);
						}
						break;
					case "SR":
						SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salesReturnHdr != null)
						{
							ShowHistory("TB_ANI_SalesReturnHDR_Log", salesReturnHdr.id);
						}
						break;
					case "FS":
						FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (FloorSalesHDR != null)
						{
							ShowHistory("TB_ANI_FloorSalesHDR_Log", FloorSalesHDR.id);
						}
						break;
					case "CS":
						CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (CounterSalesHDR != null)
						{
							ShowHistory("TB_ANI_CounterSalesHDR_Log", CounterSalesHDR.id);
						}
						break;
					case "POS":
						POSHDR POSHDR = db.POSHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (POSHDR != null)
						{
							ShowHistory("TB_ANI_POSHDR_Log", POSHDR.id);
						}
						break;
					case "POS-P":
						POSHDR POSPHDR = db.POSHDRs.Where(x => x.FK_PaymentHDRID == iTransactionID).SingleOrDefault();
						if (POSPHDR != null)
						{
							ShowHistory("TB_ANI_POSPayment_Log", POSPHDR.id);
						}
						break;
					case "SVPI":
						ServicePurchaseHDR ServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (ServicePurchaseHDR != null)
						{
							ShowHistory("TB_ANI_ServicePurchaseHDR_Log", ServicePurchaseHDR.id);
						}
						break;
					case "SVSI":
						ServiceSalesHDR ServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (ServiceSalesHDR != null)
						{
							ShowHistory("TB_ANI_ServiceSalesHDR_Log", ServiceSalesHDR.id);
						}
						break;

					case "PI-PAY":
						PurchaseHDR Purchasepay = db.PurchaseHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
						if (Purchasepay != null)
						{
							ShowHistory("TB_ANI_PurchaseHDR_Log", Purchasepay.id);
						}
						break;
					case "PI-AG-COM":
						PurchaseHDR Purchaseagcom = db.PurchaseHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (Purchaseagcom != null)
						{
							ShowHistory("TB_ANI_PurchaseHDR_Log", Purchaseagcom.id);
						}
						break;
					case "SI-PAY":
						SalesHDR salespay = db.SalesHDRs.Where(x => x.FK_PaymentVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salespay != null)
						{
							ShowHistory("TB_ANI_SalesHDR_Log", salespay.id);
						}
						break;
					case "SI-AG-COM":
						SalesHDR salesagcom = db.SalesHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salesagcom != null)
						{
							ShowHistory("TB_ANI_SalesHDR_Log", salesagcom.id);
						}
						break;
					case "SI-SM-COM":
						SalesHDR salesmancom = db.SalesHDRs.Where(x => x.FK_SalesmanCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salesmancom != null)
						{
							ShowHistory("TB_ANI_SalesHDR_Log", salesmancom.id);
						}
						break;
					case "ADV-PAY":
						AdvanceorLoanHDR advance = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (advance != null)
						{
							ShowHistory("TB_PRS_AdvanceorLoanHDR_Log", advance.id);
						}
						break;
					case "LON-PAY":
						AdvanceorLoanHDR loan = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (loan != null)
						{
							ShowHistory("TB_PRS_AdvanceorLoanHDR_Log", loan.id);
						}
						break;
					case "SAL_PRO":
						SalaryProcessingHDR salpro = db.SalaryProcessingHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salpro != null)
						{
							ShowHistory("TB_PRS_SalaryProcessingHDR_Log", salpro.id);
						}
						break;
					case "SAL_PAY":
						SalaryPaymentHDR salpay = db.SalaryPaymentHDRs.Where(x => x.FK_VoucherHdrID == iTransactionID).SingleOrDefault();
						if (salpay != null)
						{
							ShowHistory("TB_PRS_SalaryPaymentHDR_Log", salpay.id);
						}
						break;
					case "CTR":
						ContraVoucher contravoucherfrom = db.ContraVouchers.Where(x => x.FK_FromVoucherID == iTransactionID).SingleOrDefault();
						ContraVoucher contravoucherto = db.ContraVouchers.Where(x => x.FK_ToVoucherID == iTransactionID).SingleOrDefault();
						if (contravoucherfrom != null)
						{
							ShowHistory("TB_ANI_ContraVoucher_Log", contravoucherfrom.id);
						}
						if (contravoucherto != null)
						{
							ShowHistory("TB_ANI_ContraVoucher_Log", contravoucherto.id);
						}
						break;
					case "SR-AG-COM":
						SalesReturnHDR salesReturnagcom = db.SalesReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (salesReturnagcom != null)
						{
							ShowHistory("TB_ANI_SalesReturnHDR_Log", salesReturnagcom.id);
						}
						break;
					case "PR-AG-COM":
						PurchaseReturnHDR PurchaseReturnagcom = db.PurchaseReturnHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == iTransactionID).SingleOrDefault();
						if (PurchaseReturnagcom != null)
						{
							ShowHistory("TB_ANI_PurchaseReturnHDR_Log", PurchaseReturnagcom.id);
						}
						break;
					case "OBS":
						Supplier sup = db.Suppliers.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (sup != null)
						{
							ShowHistory("TB_ADM_Supplier_Log", sup.id);
						}
						break;
					case "OBP":
						Party pty = db.Parties.Where(x => x.FK_VoucherHDRID == iTransactionID).SingleOrDefault();
						if (pty != null)
						{
							ShowHistory("TB_ADM_Party_Log", pty.id);
						}
						break;
				}
			}
		}

		
		#endregion
		#region Invoice Printing



		#endregion
		#region Session Management
		public int GetSessionID(int _userID)
    {
        int iSessionID;
        using (atACCContextEntities db = atContext.CreateContext())
        {
				List<Session> sessions = db.Sessions.Where(x => x.FK_LoginUserID == _userID
                && x.FK_MVStatus == (int)ENMVSessionStatus.Open).ToList();
            if (sessions.Any()) // Check for Any Open Session
            {				
                iSessionID = sessions.FirstOrDefault().id;
				foreach (Session s in sessions) // Remove duplcate open sessions
				{
					if (s.id != iSessionID)
					{
						db.Sessions.DeleteObject(s);
                        db.SaveChanges();
                    }
				}				
            }
            else // Create New Session
            {
                decimal dcmOpeningCashBalance = 0;
				List<SessionDenomination> entSessionDenominations = new List<SessionDenomination>();
                if (GlobalFunctions.blnOpeningCashWhileLogin)
                {                    
                    OpeningCashView frm = new OpeningCashView();
					frm.entDenominations = db.Denominations.OrderBy(x => x.Name).ToList();
					frm.entSessionDenominations = entSessionDenominations;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        dcmOpeningCashBalance = frm.dblOpeningCash;
                    }
                }
                Session _session = new Session();
                _session.FK_LoginUserID = _userID;
                _session.LocationID = GlobalFunctions.LoginLocationID;
                _session.DateFrom = DateTime.Now;
                _session.FK_MVStatus = (int)ENMVSessionStatus.Open;
                _session.OpeningCash = dcmOpeningCashBalance;
                db.Sessions.AddObject(_session);

                    foreach (SessionDenomination item in entSessionDenominations)
                    {
                        item.FK_OpeningSessionID = _session.id;
                        item.LoginUserID = _session.FK_LoginUserID;
                        item.LocationID = GlobalFunctions.LoginLocationID;
                        db.SessionDenominations.AddObject(item);
                    }
                    sessions = db.Sessions.Where(x => x.FK_LoginUserID == _userID
                && x.FK_MVStatus == (int)ENMVSessionStatus.Open).ToList();
					if (sessions.Any()) // Check for Any Open Session again
					{
						iSessionID = sessions.FirstOrDefault().id;
						atMessageBox.Show("Session already opened");
					}
					else
					{
						db.SaveChanges();
					}
                iSessionID = _session.id;

                
            }
        }
        return iSessionID; 
    }
    public void GetPeriodFromSessionID(int iSessionID,out DateTime? dtFrom,out DateTime? dtTo)
    {
        Session _session;
        using (atACCContextEntities db1 = atContext.CreateContext())
        {
            _session= db1.Sessions.Where(x => x.id == iSessionID).SingleOrDefault();
        }
        if (_session != null)
        {
            dtFrom = _session.DateFrom.ToDateTime();
            dtTo = _session.DateTo.ToDateTime();
        }
        else
        {
            dtFrom = null;
            dtTo = null;
        }

    }
   
    #endregion
    #region Common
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
        MemoryStream ms = new MemoryStream(byteArrayIn);
        Image returnImage = Image.FromStream(ms);
        return returnImage;
    }
	public static string ConvertDateCalendar(DateTime DateConv, string Calendar, string DateLangCulture)
	{
			System.Globalization.DateTimeFormatInfo DTFormat;
			DateLangCulture = DateLangCulture.ToLower();
			/// We can't have the hijri date writen in English. We will get a runtime error - LAITH - 11/13/2005 1:01:45 PM -

			if (Calendar == "Hijri" && DateLangCulture.StartsWith("en-"))
			{
				DateLangCulture = "ar-sa";
			}

			/// Set the date time format to the given culture - LAITH - 11/13/2005 1:04:22 PM -
			DTFormat = new System.Globalization.CultureInfo(DateLangCulture, false).DateTimeFormat;

			/// Set the calendar property of the date time format to the given calendar - LAITH - 11/13/2005 1:04:52 PM -
			switch (Calendar)
			{
				case "Hijri":
					DTFormat.Calendar = new HijriCalendar();
				//	((HijriCalendar)DTFormat.Calendar).HijriAdjustment = -1;
					string _dt = DateConv.ToString("yyyy/MM/dd", new CultureInfo("ar-sa"));
					return _dt;
					
				case "Gregorian":
					DTFormat.Calendar = new System.Globalization.GregorianCalendar();
					break;

				default:
					return "";
			}

			/// We format the date structure to whatever we want - LAITH - 11/13/2005 1:05:39 PM -
			DTFormat.ShortDatePattern = "dd/MM/yyyy";
			return (DateConv.ToString("f", DTFormat));
	}
		#endregion











	}
}
