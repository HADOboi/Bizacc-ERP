using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using System.IO;
using System.Drawing;

namespace atACC.ProductionORM
{
    public class ANIHelper2
    {
		public static int iAnalysisPostCounter = -1;
		public void AddVoucherDtl(List<VoucherDTL> entVoucherDtls, int _FK_VoucherHdrID, int _AccountID, string _Narration, decimal _exRate, decimal _HomeCurrencyAmount, decimal _TransactionCurrencyAmount, string sComments, string sRemarks)
        {
            try
            {
                VoucherDTL Vdtl = new VoucherDTL();

                Vdtl.FK_VoucherHDRID = _FK_VoucherHdrID;
                Vdtl.FK_AccountID = _AccountID;
                Vdtl.Narration = _Narration;
                Vdtl.ExRate = (_exRate == 0 ? 1 : _exRate);
                Vdtl.HomeCurrencyAmount = _HomeCurrencyAmount;
                Vdtl.TransactionCurrencyAmount = _TransactionCurrencyAmount;
                Vdtl.Comments = sComments;
                Vdtl.Remarks = sRemarks;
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
            AddVoucherDtl(entVoucherDtls, _FK_VoucherHdrID, _AccountID, _Narration, _exRate, _HomeCurrencyAmount, _TransactionCurrencyAmount, sComments, sRemarks);
        }
		public void DecorateVoucherHdr(VoucherHDR entVoucherHdr, int _ContextID, string _VoucherNo, DateTime dtVoucherDate, int _TransactionCurrencyID, decimal _dcVoucherTotal, string _referenceNumber, string _TransactionType, int? iLocationID = null)
		{
			try
			{
				string sVoucherNo = "";
				entVoucherHdr.LoginUserID = GlobalFunctions.LoginUserID;
				if (iLocationID != null)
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
		public void DeleteVoucher(int? _VoucherID, ref atACCContextEntities2 db)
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
		public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities2 db, List<AnalysisDTL> entAnalysisDTLs)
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
		public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities2 db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs)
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
		public VoucherHDR PostVoucher(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities2 db, bool NoValidate, List<AnalysisDTL> entAnalysisDTLs, decimal ValidateAmount)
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
		private VoucherHDR PostToDb(bool newRecord, VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDTLs, ref atACCContextEntities2 db, List<AnalysisDTL> entAnalysisDTLs)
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
		private void ValidateVoucher(VoucherHDR entVoucherHdr, List<VoucherDTL> entVoucherDtl)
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
						CheckBudget(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id);
						CheckCreditLimitAndDayLimit(vdtl.FK_AccountID.toInt32(), vdtl.HomeCurrencyAmount.ToDecimal(), entVoucherHdr.id, entVoucherHdr.VoucherDate.ToDateTime());
					}
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}
		public void CheckBudget(int iAccountID, decimal dcmAmount, int VoucherHdrID)
		{
			try
			{
				//atACCContextEntities2 db1 = atContext2.CreateContext();
				//decimal dcmCurrentBalance = getAccountBalance(iAccountID, VoucherHdrID);
				//string sLedgerName = getLedNameFromAccountID(iAccountID);
				//decimal dcmNetBalance = dcmCurrentBalance + dcmAmount;
				//string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
				////var budgets=from hdr in db1.BudgetHDRs
				////            join dtl in db1.BudgetDTLs
				////            on hdr.id equals dtl.FK_BudgetHDRID
				////            where 
				//decimal dcmBudgetedAmount = db1.BudgetDTLs.Where(x => x.FK_AccountID == iAccountID
				//	).Sum(x => x.AllocatedAmount).ToDecimal();
				//if (dcmBudgetedAmount == 0) { return; }
				//if (dcmNetBalance > dcmBudgetedAmount)
				//{

				//	if (GlobalFunctions.strBudgetExceeded == "0")
				//	{
				//		return;
				//	}
				//	else if (GlobalFunctions.strBudgetExceeded == "1")
				//	{
				//		if (MessageBox.Show("Budget Exceeded for Account " + sLedgerName + " Budgeted Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmBudgetedAmount) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				//		{
				//			throw new Exception("");
				//		}
				//	}
				//	else
				//	{
				//		throw new Exception("Budget Exceeded for Account " + sLedgerName + " Budgeted Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmBudgetedAmount) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance));
				//	}
				//}
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}
		public void CheckCreditLimitAndDayLimit(int iAccountID, decimal dcmAmount, int VoucherHdrID, DateTime dtVoucherDate)
		{
			try
			{
				//atACCContextEntities2 db1 = atContext2.CreateContext();
				//decimal dcmCurrentBalance = getAccountBalance(iAccountID, VoucherHdrID);
				//decimal dcmTodaysBalance = getToDaysBalance(iAccountID, VoucherHdrID, dtVoucherDate);
				//string sLedgerName = getLedNameFromAccountID(iAccountID);
				//decimal dcmNetBalance = dcmCurrentBalance + dcmAmount;
				//decimal dcmNetTodaysBalance = dcmTodaysBalance + dcmAmount;
				//decimal dcmCreditLimit = 0, dcmDayLimit = 0;
				//string sFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
				//if (db1.Suppliers.Where(x => x.FK_Account == iAccountID).Any())
				//{
				//	SupplierDTL _supplierDTL = (from s in db1.Suppliers
				//								join sd in db1.SupplierDTLs on s.id equals sd.FK_SupplierID
				//								where s.FK_Account == iAccountID
				//								select sd).SingleOrDefault();
				//	if (_supplierDTL != null)
				//	{
				//		dcmCreditLimit = _supplierDTL.CreditLimit.ToDecimal() * -1;
				//		dcmDayLimit = _supplierDTL.DayLimit.ToDecimal() * -1;
				//	}
				//}
				//else if (db1.Parties.Where(x => x.FK_Account == iAccountID).Any())
				//{
				//	PartyDTL _partyDtl = (from p in db1.Parties
				//						  join pd in db1.PartyDTLs on p.id equals pd.FK_PartyID
				//						  where p.FK_Account == iAccountID
				//						  select pd).SingleOrDefault();
				//	if (_partyDtl != null)
				//	{
				//		dcmCreditLimit = _partyDtl.CreditLimit.ToDecimal();
				//		dcmDayLimit = _partyDtl.DayLimit.ToDecimal();
				//	}
				//}
				//// Check Credit Limit
				//if ((dcmCreditLimit > 0 ? dcmNetBalance > dcmCreditLimit : dcmNetBalance < dcmCreditLimit) && dcmCreditLimit != 0)
				//{
				//	if (GlobalFunctions.strCreditLimitExceeded == "1")
				//	{
				//		if (MessageBox.Show("Credit Limit Exceeded for Account " + sLedgerName + " Credit Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				//		{
				//			throw new Exception("");
				//		}
				//	}
				//	else if (GlobalFunctions.strCreditLimitExceeded == "2")
				//	{
				//		throw new Exception("Credit Limit Exceeded for Account " + sLedgerName + " Credit Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmCreditLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetBalance));
				//	}
				//}
				////Check Day Limit
				//if ((dcmDayLimit > 0 ? dcmNetTodaysBalance > dcmDayLimit : dcmNetTodaysBalance < dcmDayLimit) && dcmDayLimit != 0)
				//{
				//	if (GlobalFunctions.blnUsrBlockDayLimitExceeded)
				//	{
				//		throw new Exception("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance));
				//	}
				//	if (GlobalFunctions.strDayLimitExceeded == "1")
				//	{
				//		if (MessageBox.Show("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance) + " Do You Want to Continue ?", MessageKeys.MsgApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				//		{
				//			throw new Exception("");
				//		}
				//	}
				//	else if (GlobalFunctions.strDayLimitExceeded == "2")
				//	{
				//		throw new Exception("Day Limit Exceeded for Account " + sLedgerName + " Day Limit Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmDayLimit) + " Posting Amount: " + GlobalFunctions.getFormattedValue(sFormat, dcmNetTodaysBalance));
				//	}
				//}
			}
			catch (Exception ex)
			{
				throw ex;
			}

		}
		public List<AccountLedger> GetAccountLedgers(int iGrpID)
		{
			atACCContextEntities2 db = atContext2.CreateContext();
			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("GroupID", iGrpID));
			DataSet ds = sqlh.ExecuteProcedure("sp_GetLedgers", sqlParameters);
			List<AccountLedger> entAccountLedgers = db.AccountLedgers.ToList();
			List<DataRow> drows = ds.Tables[0].AsEnumerable().ToList();
			List<AccountLedger> entFilteredProducts = (from prd in entAccountLedgers
													   join row in drows on prd.id equals row["id"].ToString().ToInt32()
													   select prd).OrderBy(x => x.LedgerName).ToList();
			return entFilteredProducts;
		}
		public void DeleteCurrentBarcodeTrans(ref atACCContextEntities2 db, int iContextID, int HdrID, int dtlid, ENMVMTTransactionType TransactionType)
		{
			//List<BarcodeTransaction> entbarcodeTransactions = db.BarcodeTransactions.Where(
			//	x => x.FK_TransactionID == HdrID
			//	&& x.FK_TransactionDTLID == dtlid
			//	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entbarcodeTransactions)
			//{
			//	db.DeleteObject(barcodeTrans);
			//}

			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", HdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", dtlid));

			sqlh.ExecuteProcedure("sp_DeleteCurrentBarcodeTransaction", sqlParameters);
		}
		public void DeleteBarcodeTrans(ref atACCContextEntities2 db, int iContextID, int HdrID, ENMVMTTransactionType TransactionType)
		{
			//RevertPreviousQty(ref db, iContextID, HdrID, TransactionType);
			//List<BarcodeTransaction> entbarcodeTransactions = db.BarcodeTransactions.Where(x => x.FK_TransactionID == HdrID
			//	&& x.FK_TransactionTypeID == (int)TransactionType).ToList();
			//foreach (BarcodeTransaction barcodeTrans in entbarcodeTransactions)
			//{
			//	db.DeleteObject(barcodeTrans);
			//}
			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", HdrID));

			sqlh.ExecuteProcedure("sp_DeleteBarcodeTransaction", sqlParameters);
		}
		public void RevertPreviousQty(ref atACCContextEntities2 db, int iContextID, int iHdrID, ENMVMTTransactionType TransactionType)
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

			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));

			sqlh.ExecuteProcedure("sp_RevertPreviousQty", sqlParameters);
		}
		public void RevertCurrentPreviousQty(ref atACCContextEntities2 db, int iContextID, int iHdrID, int iDtlID, ENMVMTTransactionType TransactionType)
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

			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", iDtlID));

			sqlh.ExecuteProcedure("sp_RevertCurrentPreviousQty", sqlParameters);
		}
		public void UpdateReferenceBarcodeRates(int iHdrID, int iDtlID, ENMVMTTransactionType TransactionType, bool IsDelete)
		{
			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();

			sqlParameters.Add(new SqlParameter("TransTypeID", (int)TransactionType));
			sqlParameters.Add(new SqlParameter("TransID", iHdrID));
			sqlParameters.Add(new SqlParameter("TransDtlID", iDtlID));
			sqlParameters.Add(new SqlParameter("IsDelete", IsDelete));

			sqlh.ExecuteProcedure("sp_UpdateReferenceBarcodeRates", sqlParameters);
		}
        public void CreateNewBarcode(int RowCount, ref atACCContextEntities2 db, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL, ENMVMTTransactionType transType, bool blnUpdateRate, bool blnUpdateBundleCost)
		{


			bool blnIsInventoryPosted = IsInventoryAlreadyPosted(transType, invtDTL);
			decimal dcmCost = 0;

            if (transType == ENMVMTTransactionType.ProductionReceiptProduct)
            {
                dcmCost = ((ProductionReceiptProductDTL)invtDTL).Cost.ToDecimal();
            }

			SqlHelper2 sqlh = new SqlHelper2();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("ContextID", invtHDR.ContextID.ToInt32()));
			sqlParameters.Add(new SqlParameter("LoginUserID", invtHDR.LoginUserID.ToInt32()));
			sqlParameters.Add(new SqlParameter("LocationID", invtHDR.LocationID.ToInt32()));
			sqlParameters.Add(new SqlParameter("DepoBranchID", invtHDR.FK_DepoBranchID.ToInt32()));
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
            sqlParameters.Add(new SqlParameter("UpdateBundleCost", blnUpdateBundleCost));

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
		public List<BarcodeTransaction> GetBarcodes(atACCContextEntities2 db, ENMVMTTransactionType transType, int? iTransHDRID, int? iTransDTLID)
		{
			return db.BarcodeTransactions.Where(x =>
												x.FK_TransactionDTLID == iTransDTLID &&
												x.FK_TransactionID == iTransHDRID &&
												x.FK_TransactionTypeID == (int)transType
												).ToList();
		}
		public bool IsBarcodeIsProductRateID(atACCContextEntities2 db, int? iBarcode)
		{
			return db.ProductRates.Where(x => x.id == iBarcode).Any();
		}
		public void SaveInventory(ref atACCContextEntities2 db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			if (IsInventoryAlreadyPosted(transType, invtDTL)) { return; }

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
						FK_DepoID = invtHDR.FK_DepoBranchID,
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


			//         SqlHelper2 sqlh = new SqlHelper2();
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
		public void DeleteInventory(ref atACCContextEntities2 db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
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

			//         SqlHelper2 sqlh = new SqlHelper2();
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
		public void UpdateInventory(ref atACCContextEntities2 db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			DeleteInventory(ref db, transType, invtHDR, invtDTL);
			SaveInventory(ref db, transType, invtHDR, invtDTL);
		}
		private bool IsInventoryAlreadyPosted(ENMVMTTransactionType transType, IInventoryDTL2 invtDTL)
		{
			//if (transType == ENMVMTTransactionType.Sales)
			//{
			//	SalesDTL dtl = (SalesDTL)invtDTL;
			//	return dtl.DeliveryNoteDTLID != null;
			//}
			//else if (transType == ENMVMTTransactionType.DeliveryNote)
			//{
			//	DeliveryNoteDTL dtl = (DeliveryNoteDTL)invtDTL;
			//	return dtl.SalesDTLID != null;
			//}
			//else if (transType == ENMVMTTransactionType.Purchase)
			//{
			//	PurchaseDTL dtl = (PurchaseDTL)invtDTL;
			//	return dtl.MaterialReceiptDTLID != null;
			//}
			//else if (transType == ENMVMTTransactionType.MaterialReceipt)
			//{
			//	MaterialReceiptDTL dtl = (MaterialReceiptDTL)invtDTL;
			//	return dtl.PurchaseDTLID != null;
			//}
			//else { return false; }
			return false;
		}
		private int? GetSupplierAccID(ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			if (transType == ENMVMTTransactionType.Purchase || transType == ENMVMTTransactionType.PurchaseReturn)
			{
				return invtHDR.FK_CashAccountID;
			}
			else { return null; }
		}
		private Inventory GetInventoryMatched(ref atACCContextEntities2 db, ENMVMTTransactionType transType, IInventoryHDR invtHDR, IInventoryDTL2 invtDTL)
		{
			int? iSuppAccID = GetSupplierAccID(transType, invtHDR, invtDTL);
			Inventory inventory = db.Inventories.Where(x =>
						x.InvDate == EntityFunctions.TruncateTime(invtHDR.VoucherDate) &&
						x.FK_DepoID == invtHDR.FK_DepoBranchID &&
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
			atACCContextEntities2 oldDb = atContext2.CreateContext();
			switch (transType)
			{				
				case ENMVMTTransactionType.ProductionReceiptProduct:
					invtHDR = oldDb.ProductionReceiptHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.ProductionReceiptProductDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					invtHDR.FK_DepoBranchID = ((ProductionReceiptProductDTL)invtDTL).FK_DepoBranchID;
					break;
				case ENMVMTTransactionType.ProductionReceiptComponent:
					invtHDR = oldDb.ProductionReceiptHDRs.Where(x => x.id == iTransID).SingleOrDefault();
					invtDTL = oldDb.ProductionReceiptComponentDTLs.Where(x => x.id == iTransDtlID).SingleOrDefault();
					invtHDR.FK_DepoBranchID = ((ProductionReceiptComponentDTL)invtDTL).FK_DepoBranchID;
					invtDTL.FreeQty = ((ProductionReceiptComponentDTL)invtDTL).AddnlQty;
					break;
				default:
					invtHDR = null;
					invtDTL = null;
					break;
			}
		}
		public decimal GetUnitCF(atACCContextEntities2 db, int? iProductID, int? iUnitID)
		{
			if (iUnitID == null) { return 1; }
			ProductUnit productUnit = db.ProductUnits.Where(x => x.id == iUnitID && x.FK_ProductID == iProductID).SingleOrDefault();
			return productUnit != null ? productUnit.CF.ToDecimal() : 1;
		}
		public decimal? SelectRateFromProduct(IInventoryDTL2 invtDTL, atACCContextEntities2 db, ENMVMTTransactionType transType, int? iPartyID)
		{

			decimal? Result = 0;
			DataSet dsResult = new DataSet();
			dsResult = GetRateFromProductProcedure(invtDTL, db, transType, GlobalFunctions.blnFinalRateBilling, iPartyID);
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
				if (GlobalFunctions.blnFinalRateBilling)
				{
					dsResult = new DataSet();
					dsResult = GetRateFromProductProcedure(invtDTL, db, transType, false, iPartyID);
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
		private DataSet GetRateFromProductProcedure(IInventoryDTL2 invtDTL, atACCContextEntities2 db, ENMVMTTransactionType transType, bool blnFinalRateBilling, int? iPartyID)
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
			SqlHelper2 sqlHelper = new SqlHelper2();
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
			parPartyID.Value = iPartyID == null ? 0 : iPartyID;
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
		public bool ValidateNegetiveStock(IInventoryDTL2 invtDTL, bool blnNewRecord, int iDepotID, decimal? dcmOldQty)
		{
			try
			{
				atACCContextEntities2 db = atContext2.CreateContext();
				string strNegativeStock = "";
				decimal dcmCurrentBaseQty, dcmCurrentStock, dcmCF;
				string sFormat = "N" + GlobalFunctions.CompanyNoofDecimalsQty;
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
						dcmCurrentStock = GetStock(invtDTL.FK_ProductID.toInt32(), iDepotID);
						if (Math.Round((dcmCurrentStock - dcmCurrentBaseQty), GlobalFunctions.CompanyNoofDecimalsQty) < 0)
						{
							strNegativeStock += " [ Product: " + _product.Code + "-" + _product.Name
								+ " , Stock: " + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentStock)
								+ ", Current Qty: " + GlobalFunctions.getFormattedValue(sFormat, dcmCurrentBaseQty) + "]" + "\n";
							if (GlobalFunctions.blnUsrBlockNegetiveStock || GlobalFunctions.strNegetiveStock == "2")
							{
								throw new Exception("There are Negative stock for product " + strNegativeStock);
							}
							else if (GlobalFunctions.strNegetiveStock == "1")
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
							if (GlobalFunctions.blnUsrBlockNegetiveStock || GlobalFunctions.strNegetiveStock == "2")
							{
								throw new Exception("There are Negative stock for product " + strNegativeStock);
							}
							else if (GlobalFunctions.strNegetiveStock == "1")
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
		public decimal GetStock(int _productID)
		{
			atACCContextEntities2 db = atContext2.CreateContext();
			return db.Inventories.Where(x => x.FK_ProductID == _productID)
				 .Sum(x => x.Stock).ToDecimal();
		}
		public decimal GetStock(int _productID, int _depotID)
		{
			atACCContextEntities2 db = atContext2.CreateContext();
			return db.Inventories.Where(x => x.FK_ProductID == _productID && x.FK_DepoID == _depotID)
				 .Sum(x => x.Stock).ToDecimal();
		}
        public void DrillDownTransaction(EnContextID contextID, int iTransactionID)
        {
            UIHelper uiHelper = new UIHelper();
            if (contextID == EnContextID.ANI_POSView)
            {
                //Form frm = uiHelper.GetForm((int)EnContextID.ANI_POSView);
                //frm.Show();
                //((IPOSView)frm).ReLoadData(iTransactionID);
            }
            else
            {
                SearchFormBase2 frm = (SearchFormBase2)uiHelper.GetForm((int)contextID);
                frm.FromOtherForm = true;
                frm.Show();
                frm.ReLoadData(iTransactionID);
                frm.onPopulate();
                frm.AfterOnPopulate();
            }
        }
        public List<Branch> GetBranchs(int iUnderID)
        {
            atACCContextEntities2 db = atContext2.CreateContext();
            SqlHelper2 sqlh = new SqlHelper2();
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
            atACCContextEntities2 db = atContext2.CreateContext();
            List<Branch> entBranches = new List<Branch>();
            entBranches = db.Branches
                        .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.id)))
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
        public decimal GetLastSalesRate(atACCContextEntities2 db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
        {
            SqlHelper2 sqlh = new SqlHelper2();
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
        public decimal GetLastPurchaseRate(atACCContextEntities2 db, int? iProductID, int? iBatchID, int? iRateID, int? iUnitID, string sUserType1, string sUserType2, string sUserType3, string sUserType4)
        {
            SqlHelper2 sqlh = new SqlHelper2();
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
        public ProductRates GetDefaultRate(atACCContextEntities2 db, int iProductID, int? iBatchID, int? iUnitID, int? iRateID)
        {
            ProductRates productRate = db.ProductRates.Where(x =>
                    x.FK_ProductID == iProductID &&
                    (x.FK_BatchID == null && iBatchID == null || x.FK_BatchID == iBatchID) &&
                    (x.FK_RateID == null && iRateID == null || x.FK_RateID == iRateID) &&
                    (x.FK_UnitID == null && iUnitID == null || x.FK_UnitID == iUnitID) &&
                    x.isDefault == true
                    ).SingleOrDefault();
            return productRate;
        }
        public ProductRates GetDefaultRate(atACCContextEntities2 db, int iProductID)
        {
            ProductRates productRate = db.ProductRates.Where(x =>
                    x.FK_ProductID == iProductID &&
                    x.FK_BatchID == null &&
                    x.FK_RateID == null &&
                    x.FK_UnitID == null &&
                    x.isDefault == true
                    ).SingleOrDefault();
            return productRate;
        }
        public string GetMaxBatchBarcode()
        {
            decimal dcmMaxCode = 1;
            string BarcodeString;
            string BarcodeDecimal;
            string Barcode;
            using (atACCContextEntities2 db = atContext2.CreateContext())
            {
                List<string> barcodes = (from bach in db.ProductBatches
                                         join pr in db.ProductRates on bach.FK_ProductID equals pr.FK_ProductID
                                         where bach.id == pr.FK_BatchID && pr.isDefault == true
                                         select pr.BatchBarcode).ToList();
                if (barcodes.Count <= 0) { barcodes.Add("0"); }
                Barcode = barcodes.Max(x => x.ToString2());
                BarcodeString = string.Concat(Barcode.Where(char.IsLetter));
                BarcodeDecimal = string.Concat(Barcode.Where(char.IsNumber));
                dcmMaxCode = BarcodeDecimal.ToDecimal() + 1;
            }
            return BarcodeString + dcmMaxCode.ToString();
            //return dcmMaxCode.ToString();
        }
        public static Image byteArrayToImage(byte[] byteArrayIn)
        {
            if (byteArrayIn == null) { return null; }
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms);
            return returnImage;
        }
	}
}
