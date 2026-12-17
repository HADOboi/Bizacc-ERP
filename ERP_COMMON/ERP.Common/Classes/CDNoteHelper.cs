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
using atACCFramework.UserControls;
using System.Data;
using System.Data.SqlClient;

namespace atACC.Common
{
	public class CDNoteHelper
	{
	#region Public Methods
		public void LoadInvoiceNumbers(
			atGridView dgDetails,
 			int iRowIndex,
			DataGridViewColumn col_TransactionID, 
			DataGridViewColumn col_TransactionTypeID, 
			ComboBoxExt cmbParty, 
			atACCContextEntities db)
		{
			try
			{
				if(dgDetails.Rows[iRowIndex] == null) { return; }
				dgDetails.Rows[iRowIndex].ErrorText = "";
				DataGridViewComboBoxCell comboCell = (DataGridViewComboBoxCell)dgDetails.Rows[iRowIndex].Cells[col_TransactionID.Name];
				comboCell.DisplayMember = "VoucherNo";
				comboCell.ValueMember = "id";
				if(dgDetails.Rows[iRowIndex].Cells[col_TransactionTypeID.Name].Value != null)
				{
					if(cmbParty.SelectedValue != null)
					{
						int iPartyID = cmbParty.SelectedValue.ToInt32();
						int iTransTypeID = dgDetails.Rows[iRowIndex].Cells[col_TransactionTypeID.Name].Value.ToInt32();
						if(iTransTypeID == (int)ENMVMTTransactionType.Purchase)
						{
							List<PurchaseHDR> purchases = db.PurchaseHDRs.Where(x => x.FK_CashAccountID == iPartyID).ToList();
							comboCell.DataSource = purchases;
						}
						else if(iTransTypeID == (int)ENMVMTTransactionType.OB_Purchase || iTransTypeID == (int)ENMVMTTransactionType.OB_Sales
							|| iTransTypeID ==(int)ENMVMTTransactionType.OB_PurchaseReturn
							|| iTransTypeID == (int) ENMVMTTransactionType.OB_SalesReturn
							)
						{
							List<BillWiseOpening> billwiseOpening = db.BillWiseOpenings
								.Where(x => x.FK_AccountID == iPartyID && x.FK_TransactionTypeID == iTransTypeID).ToList();
							comboCell.DataSource = billwiseOpening;
						}
						else if(iTransTypeID == (int)ENMVMTTransactionType.Sales)
						{
							List<SalesHDR> sales = db.SalesHDRs.Where(x => x.FK_CashAccountID == iPartyID).ToList();
							comboCell.DataSource = sales;
						}
						else if(iTransTypeID == (int)ENMVMTTransactionType.PurchaseReturn)
						{
							List<PurchaseReturnHDR> _purchaseReturn = db.PurchaseReturnHDRs.Where(x => x.FK_CashAccountID == iPartyID).OrderBy(x => x.id).ToList();
							comboCell.DataSource = _purchaseReturn;
						}
						else if(iTransTypeID==(int)ENMVMTTransactionType.SalesReturn)
						{
							List<SalesReturnHDR> _salesReturn = db.SalesReturnHDRs.Where(x => x.FK_CashAccountID == iPartyID).OrderBy(x => x.id).ToList();
							comboCell.DataSource = _salesReturn;
						}
						else if (iTransTypeID == (int)ENMVMTTransactionType.WAC)
						{
							var _wac = (from wh in db.WacHDRs
										join wa in db.WacAdjustments on wh.id equals wa.FK_WacHDRID
										where wa.FK_CashorPartyID == iPartyID
										orderby wh.id, wa.id
										select new { wa.id, wh.VoucherNo }).ToList();
							List<PurchaseHDR> _wacdtl = new List<PurchaseHDR>();
							_wac.ForEach(x =>
							{
								_wacdtl.Add(new PurchaseHDR() { id = x.id, VoucherNo = x.VoucherNo + "-" + x.id.ToString() });
							});
							comboCell.DataSource = _wacdtl;
						}
						else
						{
							comboCell.DataSource = null;
						}
					}
					else //Party Not Selected
					{
						dgDetails.Rows[iRowIndex].ErrorText = "Please select a Party / Supp Account";
						comboCell.DataSource = null;
						dgDetails.Rows[iRowIndex].Cells[col_TransactionTypeID.Name].Value = null;
					}
				}
				else //Invoice Type Not Selected
				{
					comboCell.DataSource = null;
				}
			}
			catch(Exception ex)
			{
				throw ex;
			}
		}
		
		public List<Product> GetProductsFromInvoice(
			atGridView dgDetails, 
			DataGridViewColumn col_TransactionID, 
			DataGridViewColumn col_TransactionTypeID,  
			atACCContextEntities db)
		{ 
			List<Product> products = null;
			int iInvoiceID=dgDetails.CurrentRow.Cells[col_TransactionID.Name].Value.ToInt32();
			if(dgDetails.CurrentRow.Cells[col_TransactionTypeID.Name].Value.ToInt32() == (int)ENMVMTTransactionType.Purchase)
			{
				products = (from p in db.Products
							join pd in db.PurchaseDTLs on p.id equals pd.FK_ProductID
							where pd.FK_PurchaseHDRID == iInvoiceID
							select p).ToList(); 
			}
			else if(dgDetails.CurrentRow.Cells[col_TransactionTypeID.Name].Value.ToInt32() == (int)ENMVMTTransactionType.Sales)
			{
				products = (from p in db.Products
							join sd in db.SalesDTLs on p.id equals sd.FK_ProductID
							where sd.FK_SalesHDRID == iInvoiceID
							select p).ToList();
			}
			return products;
		}
		
		public void TaxCalculations(
			atGridView dgDetails, 
			ICDNoteDTL cdnoteDtl, 
			DateTime invoiceDate, 
			atACCContextEntities db, 
			DataGridViewColumn col_ProductName, 
			DataGridViewColumn col_Amount, 
			DataGridViewColumn col_InclusiveAmount, 
			DataGridViewColumn col_TransactionID, 
			DataGridViewColumn col_TransactionTypeID)
		{
			DataGridViewCell cell = dgDetails.CurrentCell;

			int iTransID = dgDetails.CurrentRow.Cells[col_TransactionID.Name].Value.ToInt32();
			ENMVMTTransactionType TransactionType = (ENMVMTTransactionType)dgDetails.CurrentRow.Cells[col_TransactionTypeID.Name].Value.ToInt32();
			int iPurchaseSalesType = 0;
			if(TransactionType == ENMVMTTransactionType.Purchase)
			{
				iPurchaseSalesType = db.PurchaseHDRs.Where(x => x.id == iTransID).Select(x => x.FK_PurchaseType).SingleOrDefault().toInt32();
			}
			else
			{
				iPurchaseSalesType = db.SalesHDRs.Where(x => x.id == iTransID).Select(x => x.FK_SalesType).SingleOrDefault().toInt32();
			}

			List<Slab> Slabs;
			Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab;
			ANIHelper aniHelper = new ANIHelper();
			
			if(cdnoteDtl != null)
			{
				if(cell != null && cdnoteDtl.FK_ProductID != null && cell.OwningColumn.Name == col_ProductName.Name)
				{
					

					int iProductID, iTransactionType;
					iProductID = cdnoteDtl.FK_ProductID.toInt32();
					iTransactionType = (int)TransactionType;
					initSlabPercentage(cdnoteDtl);
					Slabs = (from slab in db.Slabs
							 join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
							 where (EntityFunctions.TruncateTime(invoiceDate) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(invoiceDate) <= EntityFunctions.TruncateTime(slab.EndDate))
							 && prdSlab.FK_ProductID == iProductID
							 && prdSlab.FK_MasterValueTransactionType == iTransactionType
							 select slab).ToList();
					Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).FirstOrDefault();
					Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).FirstOrDefault();
					Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).FirstOrDefault();
					GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault();
					VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault();

					if(Tax1Slab != null) cdnoteDtl.FK_TAX1SlabID = Tax1Slab.id;
					if(Tax2Slab != null) cdnoteDtl.FK_TAX2SlabID = Tax2Slab.id;
					if(Tax3Slab != null) cdnoteDtl.FK_TAX3SlabID = Tax3Slab.id;
					if(VATSlab != null) cdnoteDtl.FK_VATSlabID = VATSlab.id;
					if(GSTSlab != null) cdnoteDtl.FK_GSTSlabID = GSTSlab.id;
				}
				else
				{
					Slabs = (from slab in db.Slabs
							 select slab).ToList();
					Tax1Slab = Slabs.Where(x => x.id == cdnoteDtl.FK_TAX1SlabID).SingleOrDefault();
					Tax2Slab = Slabs.Where(x => x.id == cdnoteDtl.FK_TAX2SlabID).SingleOrDefault();
					Tax3Slab = Slabs.Where(x => x.id == cdnoteDtl.FK_TAX3SlabID).SingleOrDefault();
					GSTSlab = Slabs.Where(x => x.id == cdnoteDtl.FK_GSTSlabID).SingleOrDefault();
					VATSlab = Slabs.Where(x => x.id == cdnoteDtl.FK_VATSlabID).SingleOrDefault();
				}

				decimal dcTotalInclusiveTaxPerc = aniHelper.getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab);

				// Exclusive Amount From Inclusive Amount
				if(cell != null && (cell.OwningColumn.Name == col_InclusiveAmount.Name
					|| cell.OwningColumn.Name.Contains("VAT") && (cdnoteDtl.InclusiveAmount?? 0) > 0))
				{
					if(GlobalFunctions.blnInclusiveRateInCreditDebitNote)
					{
						cdnoteDtl.Amount = (cdnoteDtl.InclusiveAmount * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
					}
				}

				// Applying Slab
				cdnoteDtl.NetAmount = cdnoteDtl.Amount;
				ApplyTax1(Tax1Slab, cdnoteDtl);
				ApplyTax2(Tax2Slab, cdnoteDtl, db);
				ApplyTax3(Tax3Slab, cdnoteDtl, db);
				ApplyVAT(VATSlab, cdnoteDtl, db);
				ApplyGST(GSTSlab, cdnoteDtl, db, TransactionType, iPurchaseSalesType);

				// Inclusive Amount From Exclusive Amount
				if(cell != null && cell.OwningColumn.Name == col_Amount.Name)
				{
					if(GlobalFunctions.blnInclusiveRateInCreditDebitNote)
					{
						cdnoteDtl.InclusiveAmount = (cdnoteDtl.Amount * (100 + dcTotalInclusiveTaxPerc)) / 100;
					}
				}

			}
		}
		public void ApplySlabID(int iSlabTypeID, int? iSlabID, ICDNoteDTL invDtl)
		{
			switch(iSlabTypeID)
			{				
				case (int)ENMVMTSlabType.GST:
					invDtl.FK_GSTSlabID = iSlabID;
					break;
				case (int)ENMVMTSlabType.TAX1:
					invDtl.FK_TAX1SlabID = iSlabID;
					break;
				case (int)ENMVMTSlabType.TAX2:
					invDtl.FK_TAX2SlabID = iSlabID;
					break;
				case (int)ENMVMTSlabType.TAX3:
					invDtl.FK_TAX3SlabID = iSlabID;
					break;
				case (int)ENMVMTSlabType.VAT:
					invDtl.FK_VATSlabID = iSlabID;
					break;
			}
		}
		public void CalcRowAmount(
			atGridView dgDetails,  
			DateTime invoiceDate, 
			atACCContextEntities db, 
			DataGridViewColumn col_ProductName, 
			DataGridViewColumn col_Amount, 
			DataGridViewColumn col_InclusiveAmount, 
			DataGridViewColumn col_TransactionID, 
			DataGridViewColumn col_TransactionTypeID)
		{
			ICDNoteDTL cdnDtl =  getCurrent(dgDetails);
			TaxCalculations(
				dgDetails, 
				cdnDtl, 
				invoiceDate, 
				db, 
				col_ProductName, 
				col_Amount, 
				col_InclusiveAmount, 
				col_TransactionID, 
				col_TransactionTypeID);
		}

		public void ValidateInvoiceNoAgainstParty(
			atGridView dgDetails,
			DataGridViewColumn col_TransactionID,
			DataGridViewColumn col_TransactionTypeID,
			ComboBoxExt cmbParty,
			atACCContextEntities db)
		{
			if(cmbParty.SelectedValue != null)
			{
				foreach(DataGridViewRow item in dgDetails.Rows)
				{
					if(cmbParty.SelectedValue != null && (item.Cells[col_TransactionTypeID.Name].Value ?? "").ToString2() != "" && (item.Cells[col_TransactionID.Name].Value ?? "").ToString2() != "")
					{
						int iTransID = item.Cells[col_TransactionID.Name].Value.ToInt32();
						int iPartyID = cmbParty.SelectedValue.ToInt32();
						item.ErrorText = "Invalid Invoice No";
						if(item.Cells[col_TransactionTypeID.Name].Value.ToInt32() == (int)ENMVMTTransactionType.Purchase)
						{
							if(db.PurchaseHDRs.Where(x => x.id == iTransID && x.FK_CashAccountID == iPartyID).Count() != 0)
							{
								item.ErrorText = "";
							}
						}
						else if(item.Cells[col_TransactionTypeID.Name].Value.ToInt32() == (int)ENMVMTTransactionType.Sales)
						{
							if(db.SalesHDRs.Where(x => x.id == iTransID && x.FK_CashAccountID == iPartyID).Count() != 0)
							{
								item.ErrorText = "";
							}
						}
						else if (item.Cells[col_TransactionTypeID.Name].Value.ToInt32() == (int)ENMVMTTransactionType.WAC)
						{
							if (db.WacAdjustments.Where(x => x.id == iTransID && x.FK_CashorPartyID == iPartyID).Count() != 0)
							{
								item.ErrorText = "";
							}
						}

					}
					else
					{
						item.ErrorText = "";
					}
				}
			}
		}
		
	#endregion
	#region Private Methods
		private void initSlabPercentage(ICDNoteDTL cdnoteDtl)
		{
			cdnoteDtl.FK_TAX1SlabID = null;
			cdnoteDtl.FK_TAX2SlabID = null;
			cdnoteDtl.FK_TAX3SlabID = null;
			cdnoteDtl.FK_VATSlabID = null;
			cdnoteDtl.FK_GSTSlabID = null;

			cdnoteDtl.Tax1Amount = 0;
			cdnoteDtl.Tax1Perc = 0;
			cdnoteDtl.Tax2Amount = 0;
			cdnoteDtl.Tax2Perc = 0;
			cdnoteDtl.Tax3Amount = 0;
			cdnoteDtl.Tax3Perc = 0;

			cdnoteDtl.VATAmount = 0;
			cdnoteDtl.VATPerc = 0;
			cdnoteDtl.CGSTAmount = 0;
			cdnoteDtl.CGSTPerc = 0;
			cdnoteDtl.SGSTAmount = 0;
			cdnoteDtl.SGSTPerc = 0;
			cdnoteDtl.IGSTAmount = 0;
			cdnoteDtl.IGSTPerc = 0;
		}
		private void ApplyTax1(Slab Tax1Slab, ICDNoteDTL cdnoteDtl)
		{
			if(Tax1Slab == null) { return; }
			if(Tax1Slab.Value == 0) { return; }
			if(Tax1Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				cdnoteDtl.Tax1Perc = Tax1Slab.Value;
				cdnoteDtl.Tax1Amount = (cdnoteDtl.Amount * cdnoteDtl.Tax1Perc / 100);
				if(Tax1Slab.AddorLess == 1)
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + cdnoteDtl.Tax1Amount;
				}
				else
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - cdnoteDtl.Tax1Amount;
				}
			}

		}
		private void ApplyTax2(Slab Tax2Slab, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			if(Tax2Slab == null) { return; }
			decimal? dcanotherSlabAmount = 0;
			if(Tax2Slab.Value == 0) { return; }
			if(Tax2Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				cdnoteDtl.Tax2Perc = Tax2Slab.Value;
				if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					cdnoteDtl.Tax2Amount = (cdnoteDtl.Amount * cdnoteDtl.Tax2Perc / 100);
				}
				else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					cdnoteDtl.Tax2Amount = (cdnoteDtl.Amount * cdnoteDtl.Tax2Perc / 100);
				}
				else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					cdnoteDtl.Tax2Amount = ((cdnoteDtl.Amount +  cdnoteDtl.Tax1Amount) * cdnoteDtl.Tax2Perc / 100);
				}
				else if(Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherSlabAmount(Tax2Slab.FK_AnotherSlab, cdnoteDtl, db);
					cdnoteDtl.Tax2Amount = (dcanotherSlabAmount * cdnoteDtl.Tax2Perc / 100);
				}
				if(Tax2Slab.AddorLess == 1)
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + cdnoteDtl.Tax2Amount;
				}
				else
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - cdnoteDtl.Tax2Amount;
				}
			}
		}
		private void ApplyTax3(Slab Tax3Slab, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			if(Tax3Slab == null) { return; }
			decimal? dcanotherSlabAmount = 0;
			if(Tax3Slab.Value == 0) { return; }
			if(Tax3Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				cdnoteDtl.Tax3Perc = Tax3Slab.Value;
				if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					cdnoteDtl.Tax3Amount = (cdnoteDtl.Amount * cdnoteDtl.Tax3Perc / 100);
				}
				else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					cdnoteDtl.Tax3Amount = (cdnoteDtl.Amount * cdnoteDtl.Tax3Perc / 100);
				}
				else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					cdnoteDtl.Tax3Amount = ((cdnoteDtl.Amount + cdnoteDtl.Tax1Amount + cdnoteDtl.Tax2Amount) * cdnoteDtl.Tax3Perc / 100);
				}
				else if(Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherSlabAmount(Tax3Slab.FK_AnotherSlab, cdnoteDtl, db);
					cdnoteDtl.Tax3Amount = (dcanotherSlabAmount * cdnoteDtl.Tax3Perc / 100);
				}
				if(Tax3Slab.AddorLess == 1)
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + cdnoteDtl.Tax3Amount;
				}
				else
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - cdnoteDtl.Tax3Amount;
				}
			}
		}
		private void ApplyVAT(Slab VATSlab, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			if(VATSlab == null) { return; }
			decimal? dcanotherSlabAmount = 0;
			if(VATSlab.Value == 0) { return; }
			if(VATSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				cdnoteDtl.VATPerc = VATSlab.Value;
				if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					cdnoteDtl.VATAmount = (cdnoteDtl.Amount * cdnoteDtl.VATPerc / 100);
				}
				else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					cdnoteDtl.VATAmount = (cdnoteDtl.Amount * cdnoteDtl.VATPerc / 100);
				}
				else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					cdnoteDtl.VATAmount = ((cdnoteDtl.Amount +  cdnoteDtl.Tax1Amount) * cdnoteDtl.VATPerc / 100);
				}
				else if(VATSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherSlabAmount(VATSlab.FK_AnotherSlab, cdnoteDtl, db);
					cdnoteDtl.VATAmount = (dcanotherSlabAmount * cdnoteDtl.VATPerc / 100);
				}
				if(VATSlab.AddorLess == 1)
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + cdnoteDtl.VATAmount;
				}
				else
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - cdnoteDtl.VATAmount;
				}
			}
		}
		private decimal? getAnotherSlabAmount(int? slabid, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			decimal? dcAmount = 0;
			Slab Slab = db.Slabs.Where(x => x.id == slabid).FirstOrDefault();
			switch(Slab.FK_MasterValueSlabType)
			{
				case (int)ENMVMTSlabType.TAX1:
					dcAmount = cdnoteDtl.Tax1Amount;
					break;
				case (int)ENMVMTSlabType.TAX2:
					dcAmount = cdnoteDtl.Tax2Amount;
					break;
				case (int)ENMVMTSlabType.TAX3:
					dcAmount = cdnoteDtl.Tax3Amount;
					break;
				case (int)ENMVMTSlabType.VAT:
					dcAmount = cdnoteDtl.VATAmount;
					break;
			}

			return dcAmount;
		}
		private void ApplyGST(Slab GSTSlab, ICDNoteDTL cdnoteDtl, atACCContextEntities db, ENMVMTTransactionType TransactionType, int? PurchaseSalesType)
		{
			if(GSTSlab == null) { return; }
			if(PurchaseSalesType == null) { return; }
			if(GSTSlab.Value == 0) { return; }
			ANIHelper aniHelper = new ANIHelper();
			if(GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				bool? blnInterState = aniHelper.IsInterStateGST(TransactionType, PurchaseSalesType.Value);
				if(blnInterState != null)
				{
					if(!blnInterState.Value)
					{
						cdnoteDtl.CGSTPerc = GSTSlab.Value / 2;
						cdnoteDtl.SGSTPerc = GSTSlab.Value / 2;
						ApplyCGSTAndSGST(GSTSlab, cdnoteDtl, db);
					}
					else
					{
						cdnoteDtl.IGSTPerc = GSTSlab.Value;
						ApplyIGST(GSTSlab, cdnoteDtl, db);
					}
				}
			}
		}
		private void ApplyCGSTAndSGST(Slab GSTSlab, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			decimal? dcanotherSlabAmount = 0;

			if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
			{
				cdnoteDtl.CGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.CGSTPerc / 100);
				cdnoteDtl.SGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.SGSTPerc / 100);
			}
			else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
			{
				cdnoteDtl.CGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.CGSTPerc / 100);
				cdnoteDtl.SGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.SGSTPerc / 100);
			}
			else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
			{
				cdnoteDtl.CGSTAmount = ((cdnoteDtl.Amount +  cdnoteDtl.Tax1Amount) * cdnoteDtl.CGSTPerc / 100);
				cdnoteDtl.SGSTAmount = ((cdnoteDtl.Amount +  cdnoteDtl.Tax1Amount) * cdnoteDtl.SGSTPerc / 100);
			}
			else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
			{
				dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, cdnoteDtl, db);
				cdnoteDtl.CGSTAmount = (dcanotherSlabAmount * cdnoteDtl.CGSTPerc / 100);
				cdnoteDtl.SGSTAmount = (dcanotherSlabAmount * cdnoteDtl.SGSTPerc / 100);
			}
			if(GSTSlab.AddorLess == 1)
			{
				cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + (cdnoteDtl.CGSTAmount + cdnoteDtl.SGSTAmount);
			}
			else
			{
				cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - (cdnoteDtl.CGSTAmount + cdnoteDtl.SGSTAmount);
			}
		}
		private void ApplyIGST(Slab GSTSlab, ICDNoteDTL cdnoteDtl, atACCContextEntities db)
		{
			decimal? dcanotherSlabAmount = 0;
			if(GSTSlab.Value == 0) { return; }
			if(GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
			{
				cdnoteDtl.IGSTPerc = GSTSlab.Value;
				if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
				{
					cdnoteDtl.IGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
				{
					cdnoteDtl.IGSTAmount = (cdnoteDtl.Amount * cdnoteDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
				{
					cdnoteDtl.IGSTAmount = ((cdnoteDtl.Amount + cdnoteDtl.Tax1Amount) * cdnoteDtl.IGSTPerc / 100);
				}
				else if(GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
				{
					dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, cdnoteDtl, db);
					cdnoteDtl.IGSTAmount = (dcanotherSlabAmount * cdnoteDtl.IGSTPerc / 100);
				}
				if(GSTSlab.AddorLess == 1)
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount + cdnoteDtl.IGSTAmount;
				}
				else
				{
					cdnoteDtl.NetAmount = cdnoteDtl.NetAmount - cdnoteDtl.IGSTAmount;
				}
			}
		}
		private ICDNoteDTL getCurrent(atGridView dgDetails)
		{
			try
			{
				if(dgDetails.CurrentRow != null)
				{
					ICDNoteDTL cdnoteDtl = (ICDNoteDTL)dgDetails.CurrentRow.DataBoundItem;
					return cdnoteDtl;
				}
				else
				{
					return null;
				}
			}
			catch(IndexOutOfRangeException)
			{
				return null;
			}
			catch(Exception ex)
			{
				throw ex;
			}
		}
	#endregion
	}
}
