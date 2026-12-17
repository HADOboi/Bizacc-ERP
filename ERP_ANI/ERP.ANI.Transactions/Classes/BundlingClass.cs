using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using atACC.Common;
using atACC.CommonExtensions;
using atACCORM;

namespace atACC.ANI.Transactions
{
	public class BundlingClass
	{
		public List<BundlingTransaction> bundlingTransactions { get; set; }
		string previousVoucherNo = "";
		public BundlingClass()
        {
			bundlingTransactions = new List<BundlingTransaction>();
		}

        #region Public Methods
        public void SaveProductRates(atACCContextEntities db, bool NewRecord, BundlingHDR entBundlingHDR, List<BundlingDTL> entBundlingDTLs, BundlingHDR entOldBundlingHDR, List<BundlingDTL> entOldBundlingDTLs)
		{
			ENMVMTTransactionType transTypeHdr, transTypeDtl, transTypeOldHdr, transTypeOldDtl;
			transTypeHdr = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
			transTypeDtl = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;
			transTypeOldHdr = (entOldBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
			transTypeOldDtl = (entOldBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;
			ANIHelper aniHelper = new ANIHelper();
			var a1 = entOldBundlingDTLs.Select(x => new { id = x.id });
			var a2 = entBundlingDTLs.Select(y => new { id = y.id });
			var deletedItems = a1.Except(a2);
			#region Add To Product Rates
			db = atContext.CreateContext();
			if (!NewRecord)
			{

				//if Unbundle status changed on edit , delete all barcode transactions, else delete only deleted dtls
				if (transTypeHdr != transTypeOldHdr)
				{
					if (!entOldBundlingHDR.UnBundling.toBool())
					{
						aniHelper.DeleteBarcodeTrans(ref db, entOldBundlingHDR.ContextID.toInt32(), entBundlingHDR.id, ENMVMTTransactionType.BundlingHDR);
						aniHelper.DeleteBarcodeTrans(ref db, entOldBundlingHDR.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.BundlingDTL);
					}
					else
					{
						aniHelper.DeleteBarcodeTrans(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.UnBundlingHDR);
						aniHelper.DeleteBarcodeTrans(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.UnBundlingDTL);
					}
				}
				else
				{
					if (!entOldBundlingHDR.UnBundling.toBool())
					{
						aniHelper.RevertPreviousQty(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.BundlingHDR);
						aniHelper.RevertPreviousQty(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.BundlingDTL);
					}
					else
					{
						aniHelper.RevertPreviousQty(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.UnBundlingHDR);
						aniHelper.RevertPreviousQty(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, ENMVMTTransactionType.UnBundlingDTL);
					}
					foreach (var deletedItem in deletedItems)
					{
						if (!entOldBundlingHDR.UnBundling.toBool())
						{
							aniHelper.DeleteCurrentBarcodeTrans(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, deletedItem.id, ENMVMTTransactionType.BundlingDTL);
						}
						else
						{
							aniHelper.DeleteCurrentBarcodeTrans(ref db, entBundlingHDR.ContextID.ToInt32(), entBundlingHDR.id, deletedItem.id, ENMVMTTransactionType.UnBundlingDTL);
						}
					}
				}
			}

			int i = 1;

			foreach (BundlingDTL bundlingDtl in entBundlingDTLs)
			{
				if (bundlingDtl.FK_ProductID != null)
				{
					IInventoryDTL2 inventoryDtl = (IInventoryDTL2)bundlingDtl;
					aniHelper.CreateNewBarcode(i, ref db, entBundlingHDR, inventoryDtl, transTypeDtl);
				}
				i++;
			}
			aniHelper.CreateNewBarcode(i, ref db, entBundlingHDR, entBundlingHDR, transTypeHdr);
			#endregion
		}
		
		public void DeleteProductRates(atACCContextEntities db, BundlingHDR entBundlingHDR, List<BundlingDTL> entBundlingDTLs)
        {
			ANIHelper aniHelper = new ANIHelper();
			int hdrid = entBundlingHDR.id;
			int iContextID = entBundlingHDR.ContextID.ToInt32();
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingHDR);
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.BundlingDTL);
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingHDR);
			aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.UnBundlingDTL);
			
		}
		
		public void SaveBundle(atACCContextEntities db, ENMVMTTransactionType transactionType, IInventoryHDR inventoryHDR, IInventoryDTL inventoryDTL, IInventoryDTL oldInventoryDTL, int iRowNo)
		{
			BundlingHDR bundlingHDR = new BundlingHDR() { id = iRowNo };
			List<BundlingDTL> bundlingDTLs = new List<BundlingDTL>();
			BundlingHDR oldBundlingHDR = new BundlingHDR() { id = iRowNo };
			List<BundlingDTL> oldBundlingDTLs = new List<BundlingDTL>();
			ANIHelper aniHelper = new ANIHelper();
			SalesBundlingMapping salesBundlingMapping = null;
			POSBundlingMapping posBundlingMapping = null;
			SalesReturnBundlingMapping salesReturnBundlingMapping = null;

            bool blnNewRec = true;

			if (transactionType == ENMVMTTransactionType.Sales)
			{
				salesBundlingMapping = db.SalesBundlingMappings
										.Where(x => x.FK_SalesHDRID == inventoryHDR.id && x.FK_SalesDTLID == inventoryDTL.id)
										.FirstOrDefault();
				if (salesBundlingMapping != null)
				{
					blnNewRec = false;
					bundlingHDR = db.BundlingHDRs.Where(x => x.id == salesBundlingMapping.FK_BundlingHDRID).SingleOrDefault();
					bundlingDTLs = db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == bundlingHDR.id).ToList();
					bundlingHDR.CopyTo(oldBundlingHDR, true);
					oldBundlingDTLs = new List<BundlingDTL>(bundlingDTLs);
				}
			}
			else if (transactionType == ENMVMTTransactionType.SalesReturn)
            {
                salesReturnBundlingMapping = db.SalesReturnBundlingMappings
                                        .Where(x => x.FK_SalesReturnHDRID == inventoryHDR.id && x.FK_SalesReturnDTLID == inventoryDTL.id)
                                        .FirstOrDefault();
                if (salesReturnBundlingMapping != null)
                {
                    blnNewRec = false;
                    bundlingHDR = db.BundlingHDRs.Where(x => x.id == salesReturnBundlingMapping.FK_BundlingHDRID).SingleOrDefault();
                    bundlingDTLs = db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == bundlingHDR.id).ToList();
                    bundlingHDR.CopyTo(oldBundlingHDR, true);
                    oldBundlingDTLs = new List<BundlingDTL>(bundlingDTLs);
                }
            }
            else if (transactionType == ENMVMTTransactionType.POS)
			{
				posBundlingMapping = db.POSBundlingMappings
											.Where(x => x.FK_POSHDRID == inventoryHDR.id && x.FK_POSDTLID == inventoryDTL.id)
											.FirstOrDefault();
				if (posBundlingMapping != null)
				{
					blnNewRec = false;
					bundlingHDR = db.BundlingHDRs.Where(x => x.id == posBundlingMapping.FK_BundlingHDRID).SingleOrDefault();
					bundlingDTLs = db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == bundlingHDR.id).ToList();
					bundlingHDR.CopyTo(oldBundlingHDR, true);
					oldBundlingDTLs = new List<BundlingDTL>(bundlingDTLs);
				}
			}
			BundleComponentHDR componentHDR = db.BundleComponentHDRs.Where(x =>
												x.FK_ProductID == inventoryDTL.FK_ProductID &&
												((x.FK_UnitID ?? 0) == (inventoryDTL.FK_UnitID ?? 0))
												).FirstOrDefault();
			if (componentHDR != null)
			{
				List<BundleComponentDTL> componentDTLs = db.BundleComponentDTLs
														.Where(x => x.FK_BundleComponentHDRID == componentHDR.id)
														.ToList();

				#region Assigning BundlinHDR
				bundlingHDR.ContextID = inventoryHDR.ContextID;
				bundlingHDR.LocationID = GlobalFunctions.LoginLocationID;
				bundlingHDR.LoginUserID = GlobalFunctions.LoginUserID;
				bundlingHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
				if (blnNewRec)
					bundlingHDR.VoucherNo = "";
				bundlingHDR.VoucherDate = inventoryHDR.VoucherDate;
				bundlingHDR.Remarks = (transactionType == ENMVMTTransactionType.Sales
										? CommonMessages.MessageKeys.MsgSalesInvoice 
										: (transactionType == ENMVMTTransactionType.SalesReturn 
											? CommonMessages.MessageKeys.MsgSalesReturn 
											: CommonMessages.MessageKeys.MsgPOS))
										+ " - " + inventoryHDR.VoucherNo;
				bundlingHDR.FK_DepoBranchID = inventoryHDR.FK_DepoBranchID;
				bundlingHDR.UnBundling = transactionType == ENMVMTTransactionType.SalesReturn;
				bundlingHDR.GrandTotal = 0;
				bundlingHDR.Sanctioned = true;
				bundlingHDR.FK_ProductID = inventoryDTL.FK_ProductID;
				bundlingHDR.FK_UnitID = inventoryDTL.FK_UnitID;
				bundlingHDR.FK_RateID = inventoryDTL.FK_RateID;
				bundlingHDR.FK_BatchID = inventoryDTL.FK_BatchID;
				bundlingHDR.UserType1 = inventoryDTL.UserType1;
				bundlingHDR.UserType2 = inventoryDTL.UserType2;
				bundlingHDR.UserType3 = inventoryDTL.UserType3;
				bundlingHDR.UserType4 = inventoryDTL.UserType4;
				bundlingHDR.Qty = (inventoryDTL.Qty + (inventoryDTL.FreeQty ?? 0));
				bundlingHDR.Amount = inventoryDTL.Amount;
				bundlingHDR.Rate = bundlingHDR.Amount / bundlingHDR.Qty;
				#endregion
				#region BundlingDTL
				int iSlNo = 0;
				bundlingDTLs = new List<BundlingDTL>();
				List<BundlingDTL> tmpOldBundlingDTLs = new List<BundlingDTL>(oldBundlingDTLs);
				foreach (BundleComponentDTL componentDTL in componentDTLs)
				{						
					BundlingDTL bundlingDTL = tmpOldBundlingDTLs.FirstOrDefault();
					if (bundlingDTL == null) 
					{
						bundlingDTL = new BundlingDTL();
					}
					else
					{
						tmpOldBundlingDTLs.Remove(bundlingDTL);
					}
					bundlingDTL.FK_BundlingHDRID = bundlingHDR.id;
					bundlingDTL.ContextID = bundlingHDR.ContextID;
					bundlingDTL.LocationID = GlobalFunctions.LoginLocationID;
					bundlingDTL.LoginUserID = GlobalFunctions.LoginUserID;
					bundlingDTL.SlNo = iSlNo + 1;
					bundlingDTL.FK_ProductID = componentDTL.FK_ProductID;
					bundlingDTL.FK_UnitID = componentDTL.FK_UnitID;
					bundlingDTL.Qty = componentDTL.Qty / componentHDR.Qty * bundlingHDR.Qty;
					if (componentHDR.FixedRate ?? false)
					{
						bundlingDTL.Rate = componentDTL.Rate;
                    }
					else
					{
						if (componentDTL.FK_UnitID == null)
						{
							bundlingDTL.Rate = aniHelper.GetDefaultRate(db, componentDTL.FK_ProductID.ToInt32()).PurchaseRate;
						}
						else
						{
							bundlingDTL.Rate = aniHelper.GetDefaultUnitRate(db, componentDTL.FK_ProductID, componentDTL.FK_UnitID).PurchaseRate;
						}
					}
					bundlingDTL.Amount = bundlingDTL.Qty * bundlingDTL.Rate;
					bundlingDTLs.Add(bundlingDTL);
					iSlNo++;
				}
				#endregion

				bundlingHDR.GrandTotal = bundlingDTLs.Sum(x => x.Amount);
				bundlingHDR.Cost = bundlingHDR.GrandTotal / bundlingHDR.Qty;

				Save(db, blnNewRec, bundlingHDR, bundlingDTLs, oldBundlingHDR, oldBundlingDTLs);
					

				#region Save Mapping
				if (blnNewRec)
				{
					if (transactionType == ENMVMTTransactionType.Sales)
					{
						salesBundlingMapping = new SalesBundlingMapping()
						{
							FK_BundlingHDRID = bundlingHDR.id,
							FK_SalesHDRID = inventoryHDR.id,
							FK_SalesDTLID = inventoryDTL.id
						};
						db.SalesBundlingMappings.AddObject(salesBundlingMapping);
					}
                    else if (transactionType == ENMVMTTransactionType.SalesReturn)
                    {
                        salesReturnBundlingMapping = new SalesReturnBundlingMapping()
                        {
                            FK_BundlingHDRID = bundlingHDR.id,
                            FK_SalesReturnHDRID = inventoryHDR.id,
                            FK_SalesReturnDTLID = inventoryDTL.id
                        };
                        db.SalesReturnBundlingMappings.AddObject(salesReturnBundlingMapping);
                    }
                    else if (transactionType == ENMVMTTransactionType.POS)
                    {
						posBundlingMapping = new POSBundlingMapping()
						{
							FK_BundlingHDRID = bundlingHDR.id,
							FK_POSHDRID = inventoryHDR.id,
							FK_POSDTLID = inventoryDTL.id
						};
						db.POSBundlingMappings.AddObject(posBundlingMapping);
					}
				}
				#endregion
			}
			else
			{
				//On Edit New product is not a bundle but old product is bundle, delete old Bundling Voucher
				if (!blnNewRec)
				{                    
                    if (salesBundlingMapping != null) 
						db.SalesBundlingMappings.DeleteObject(salesBundlingMapping);
                    if (posBundlingMapping != null)
                        db.POSBundlingMappings.DeleteObject(posBundlingMapping);
                    if (salesReturnBundlingMapping != null)
                        db.SalesReturnBundlingMappings.DeleteObject(salesReturnBundlingMapping);
                    Delete(db, bundlingHDR, bundlingDTLs, oldBundlingHDR, oldBundlingDTLs);
				}
			}
			
		}
		public void DeleteBundle(atACCContextEntities db, ENMVMTTransactionType transactionType, IInventoryHDR inventoryHDR, IInventoryDTL inventoryDTL)
		{
            BundlingHDR bundlingHDR = new BundlingHDR();
            List<BundlingDTL> bundlingDTLs = new List<BundlingDTL>();
            BundlingHDR oldBundlingHDR = new BundlingHDR();
            List<BundlingDTL> oldBundlingDTLs = new List<BundlingDTL>();

            if (transactionType == ENMVMTTransactionType.Sales)
			{				
				SalesBundlingMapping salesBundlingMapping = db.SalesBundlingMappings
										.Where(x => x.FK_SalesHDRID == inventoryHDR.id && x.FK_SalesDTLID == inventoryDTL.id)
										.FirstOrDefault();
				if (salesBundlingMapping != null)
				{
					bundlingHDR = db.BundlingHDRs.Where(x => x.id == salesBundlingMapping.FK_BundlingHDRID).SingleOrDefault();
					if (bundlingHDR != null)
					{
						bundlingDTLs = db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == bundlingHDR.id).ToList();
						bundlingHDR.CopyTo(oldBundlingHDR, true);
						oldBundlingDTLs = new List<BundlingDTL>(bundlingDTLs);
						db.SalesBundlingMappings.DeleteObject(salesBundlingMapping);
						Delete(db, bundlingHDR, bundlingDTLs, oldBundlingHDR, oldBundlingDTLs);
					}
				}
			}
			else if (transactionType == ENMVMTTransactionType.SalesReturn)
            {
                
                SalesReturnBundlingMapping salesReturnBundlingMapping = db.SalesReturnBundlingMappings
                                        .Where(x => x.FK_SalesReturnHDRID == inventoryHDR.id && x.FK_SalesReturnDTLID == inventoryDTL.id)
                                        .FirstOrDefault();
                if (salesReturnBundlingMapping != null)
                {
                    bundlingHDR = db.BundlingHDRs.Where(x => x.id == salesReturnBundlingMapping.FK_BundlingHDRID).SingleOrDefault();
                    if (bundlingHDR != null)
                    {
                        bundlingDTLs = db.BundlingDTLs.Where(x => x.FK_BundlingHDRID == bundlingHDR.id).ToList();
                        bundlingHDR.CopyTo(oldBundlingHDR, true);
                        oldBundlingDTLs = new List<BundlingDTL>(bundlingDTLs);
                        db.SalesReturnBundlingMappings.DeleteObject(salesReturnBundlingMapping);
                        Delete(db, bundlingHDR, bundlingDTLs, oldBundlingHDR, oldBundlingDTLs);
                    }
                }
            }
        }
		#endregion

		#region Private Methods
		private void Save(atACCContextEntities db, bool blnNewRecord, BundlingHDR entBundlingHDR, List<BundlingDTL> entBundlingDTLs, BundlingHDR entOldBundlingHDR, List<BundlingDTL> entOldBundlingDTLs)
		{

			if (blnNewRecord)
			{
				if(previousVoucherNo == "")
					GetSeqNo(entBundlingHDR);
				else
					entBundlingHDR.VoucherNo = GetNexID(previousVoucherNo);
				while(db.BundlingHDRs.Any(x=> x.VoucherNo == entBundlingHDR.VoucherNo))
					entBundlingHDR.VoucherNo = GetNexID(entBundlingHDR.VoucherNo);
				previousVoucherNo = entBundlingHDR.VoucherNo;
			}
			ENMVMTTransactionType transTypeHdr, transTypeDtl, transTypeOldHdr, transTypeOldDtl;
			transTypeHdr = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
			transTypeDtl = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;
			transTypeOldHdr = (entOldBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
			transTypeOldDtl = (entOldBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;

			ANIHelper aniHelper = new ANIHelper();
			#region Saving Bundling  Hdr Entity					
			if (blnNewRecord)
			{
				db.BundlingHDRs.AddObject(entBundlingHDR);
				aniHelper.SaveInventory(ref db, transTypeHdr, entBundlingHDR, entBundlingHDR);
			}
			else
			{
				db.ObjectStateManager.ChangeObjectState(entBundlingHDR, System.Data.EntityState.Modified);
				aniHelper.DeleteInventory(ref db, transTypeOldHdr, entBundlingHDR, entBundlingHDR);
				aniHelper.SaveInventory(ref db, transTypeHdr, entBundlingHDR, entBundlingHDR);
			}
			#endregion
			#region Removing Deleted Grid Items
			var a1 = entOldBundlingDTLs.Select(x => new { id = x.id });
			var a2 = entBundlingDTLs.Select(y => new { id = y.id });
			var deletedItems = a1.Except(a2);
			foreach (var deletedItem in deletedItems)
			{
				BundlingDTL delItem = entOldBundlingDTLs.Where(x => x.id == deletedItem.id).First();

				db.BundlingDTLs.DeleteObject(delItem);
				entBundlingDTLs.Remove(delItem);
				aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, delItem);
			}
			#endregion

			#region Adding or Updating BundlingDTLs
			foreach (BundlingDTL bundlingDTL in entBundlingDTLs)
			{
				if (bundlingDTL.FK_ProductID != null)
				{
					if (db.BundlingDTLs.Where(x => x.id == bundlingDTL.id).ToList().Count == 0)
					{
						db.BundlingDTLs.AddObject(bundlingDTL);
						aniHelper.SaveInventory(ref db, transTypeDtl, entBundlingHDR, bundlingDTL);
					}
					else
					{
						db.ObjectStateManager.ChangeObjectState(bundlingDTL, System.Data.EntityState.Modified);
						aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, bundlingDTL);
						aniHelper.SaveInventory(ref db, transTypeDtl, entBundlingHDR, bundlingDTL);
					}
				}
			}
			#endregion

			//Save to Update ProductRates
			BundlingTransaction bundlingTransaction = new BundlingTransaction
			{
				entBundlingHDR = entBundlingHDR,
				entBundlingDTLs = entBundlingDTLs,
				entOldBundlingHDR = entOldBundlingHDR,
				entOldBundlingDTLs = entOldBundlingDTLs,
				IsDelete = false,
				NewRecord = blnNewRecord
			};
			bundlingTransactions.Add(bundlingTransaction);
		}
		private void GetSeqNo(BundlingHDR bundlingHDR)
		{
			int iPurchaseTypeID = 0;
			bundlingHDR.VoucherNo = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Bundling, iPurchaseTypeID, bundlingHDR.FK_DepoBranchID.ToInt32(), bundlingHDR.VoucherNo, GlobalFunctions.CurrentFiscalPeriodID);
		}
		private string GetNexID(string ID)
		{
			if (Char.IsLetter(ID, ID.Length - 1))
			{
				return (ID + "1");

			}
			if (!Char.IsLetterOrDigit(ID, ID.Length - 1))
			{
				return (ID + "1");
			}
			else
			{
				int i;
				for (i = ID.Length - 1; i >= 0; i--)
				{

					if (!Char.IsNumber(ID, i))
					{
						break;
					}


				}
				string NumericPosition = ID.Substring(i + 1);
				string tmp = ID.Substring(0, i + 1) + (string.Format("{0:" + new string('0', NumericPosition.Length) + "}", int.Parse(NumericPosition) + 1));
				return tmp;
			}
		}
		private void Delete(atACCContextEntities db, BundlingHDR entBundlingHDR, List<BundlingDTL> entBundlingDTLs, BundlingHDR entOldBundlingHDR, List<BundlingDTL> entOldBundlingDTLs)
		{
			ENMVMTTransactionType transTypeOldHdr, transTypeOldDtl;
			transTypeOldHdr = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingHDR : ENMVMTTransactionType.BundlingHDR;
			transTypeOldDtl = (entBundlingHDR.UnBundling ?? false) ? ENMVMTTransactionType.UnBundlingDTL : ENMVMTTransactionType.BundlingDTL;

            ANIHelper aniHelper = new ANIHelper();
			foreach (BundlingDTL bundlingDTL in entBundlingDTLs)
			{
				if (bundlingDTL.FK_ProductID != null)
				{
					db.BundlingDTLs.DeleteObject(bundlingDTL);
					aniHelper.DeleteInventory(ref db, transTypeOldDtl, entBundlingHDR, bundlingDTL);
				}
			}
			aniHelper.DeleteInventory(ref db, transTypeOldHdr, entBundlingHDR, entBundlingHDR);
			aniHelper.DeleteVoucher(entBundlingHDR.FK_VoucherHdrID, ref db);

			db.BundlingHDRs.DeleteObject(entBundlingHDR);

			//Save to Update ProductRates
			BundlingTransaction bundlingTransaction = new BundlingTransaction()
			{
				entBundlingHDR = entOldBundlingHDR,
				entBundlingDTLs = entOldBundlingDTLs,
				IsDelete = true
			};
			bundlingTransactions.Add(bundlingTransaction);
		}
        #endregion
    }
    public class BundlingTransaction
    {
		public BundlingHDR entBundlingHDR;
		public List<BundlingDTL> entBundlingDTLs;
		public BundlingHDR entOldBundlingHDR;
		public List<BundlingDTL> entOldBundlingDTLs;
		public bool IsDelete;
		public bool NewRecord;
		//public BundlingTransaction()
		//{
		//	entBundlingHDR = new BundlingHDR();
		//	entBundlingDTLs = new List<BundlingDTL>();
		//	entOldBundlingHDR = new BundlingHDR();
		//	entOldBundlingDTLs = new List<BundlingDTL>();
		//	entDeletedBundlingHDR = new BundlingHDR();
		//	entDeletedBundlingDTLs = new List<BundlingDTL>();
		//}
	}
}
