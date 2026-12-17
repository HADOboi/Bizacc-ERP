using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Globalization;
using System.Data.Objects;
using atACC.ANI.Transactions.SubForms;
using System.Data.SqlClient;

namespace atACC.ANI.Transactions
{
	public partial class CreditNoteView : SearchFormBase2
	{
		#region Private Variables
		atACCContextEntities db;
		CommonLibClasses objLib;
		ANIHelper aniHelper;
		CDNoteHelper cdnHelper;
		SqlHelper sqlHelper;
		CreditNoteHDR entCreditNoteHDR;
		List<CreditNoteDTL> entCreditNoteDTLs;
		List<CreditNoteDTL> entOldCreditNoteDTLs;
		List<CreditNoteAnalysisDTL> entCreditNoteAnalysisDTLs;
		List<CreditNoteAnalysisDTL> entOldCreditNoteAnalysisDTLs;
		List<CreditNoteAllocationDTL> entCreditNoteAllocationDTLs;
		List<AccountLedger> entAccountLedgers;
		List<MasterType> entAnalysisTypes;
		List<MasterValue> entAnalysisValues;
		VoucherHDR entVoucherHdr;
		decimal decPreviousExRate;
        string sNumberFormat;
		int iCompanyCurrency;
		bool blnSanctioningRequired = false;
		ComboBox cb = new ComboBox();
		ENMVMTTransactionType transType;
		List<Slab> entGSTSlabs, entVATSlabs, entTAX1Slabs, entTAX2Slabs, entTAX3Slabs;
		private bool blnBlockGrid = false;
		#endregion

		#region Constructor
		public CreditNoteView()
		{
			InitializeComponent();
			dgDetails.sGridID = "57F958A9-F81D-4FF0-9A65-2A97951D912C";
			db = atContext.CreateContext();
			objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
			cdnHelper = new CDNoteHelper();
			sqlHelper = new SqlHelper();
			iContextID = (int)EnContextID.ANI_CreditNoteView;
			transType = ENMVMTTransactionType.CreditNote;
			bindCreditNoteDTL.AddingNew += new AddingNewEventHandler(bindCreditNoteDTL_AddingNew);
		}

		void bindCreditNoteDTL_AddingNew(object sender, AddingNewEventArgs e)
		{
			if(dgDetails.Rows.Count == bindCreditNoteDTL.Count)
			{
				bindCreditNoteDTL.RemoveAt(bindCreditNoteDTL.Count - 1);
			}
		}
		#endregion

		#region Form Events
		private void CreditNoteView_atBeforeSearch(object source, BeforeSearchEventArgs e)
		{
			try
			{
				e.MVTransactionType = (int)ENMVMTTransactionType.CreditNote;
			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex, ENOperation.BeforeSearch);
			}
		}
		private bool CreditNoteView_atAfterSearch(object source, AfterSearchEventArgs e)
		{
			try
			{
				if(e.GetSelectedEntity() == null) { return false; }
				Clear();
				CreditDebitNoteSearch entCreditNoteSearch = new CreditDebitNoteSearch();
				ReLoadData(e.GetSelectedEntity().Cast(entCreditNoteSearch).Id);

			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex, ENOperation.AfterSearch);
			}
			return true;
		}
		private bool CreditNoteView_atDelete(object source, DeleteClickEventArgs e)
		{
			try
			{
				if(GlobalFunctions.blnVoucherCancelling)
				{
					CancelInvoice();
				}
				else
				{
					DeleteInvoice();
				}
				NewClick();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }

				return true;
			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex, ENOperation.Delete);
				return false;
			}
		}
		private void CreditNoteView_atAfterDelete(object source)
		{
			NewClick();
		}
		private void CreditNoteView_atAfterInitialise()
		{
			NewClick();
		}
		private void CreditNoteView_Load(object sender, EventArgs e)
		{

		}
		private void CreditNoteView_atInitialise()
		{
			InitEntities();
			LoadSettings();
			InitGridColumns();
			PopulateCombos();
			dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
			dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            ShareButton.Visible = false;
		}
        private bool CreditNoteView_atPrint(object source)
        {
            if (entCreditNoteHDR.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint);
                return false;
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Credit Note", entCreditNoteHDR.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
		private void CreditNoteView_atNewClick(object source)
		{
			InitEntities();
            PopulateCombos();
			BindGrid();
			Clear();
			GetSeqNo("");
			cmbParty.Focus();
		}
		private bool CreditNoteView_atValidate(object source)
		{
			try
			{
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
				if(txtVoucherNo.Text.Trim() == "")
				{
					errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg());
					txtVoucherNo.Focus();
					return false;
				}
				if(entCreditNoteDTLs.Where(x => x.FK_AccountID != null).ToList().Count <= 0)
				{
					errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg());
					dgDetails.Focus();
					return false;
				}
				if(cmbParty.SelectedValue == null)
				{
					errProvider.SetError(cmbParty, MessageKeys.MsgPartySupplierMustBeSelected);
					cmbParty.Focus();
					return false;
				}
				if(GlobalFunctions.blnMultiCurrency)
				{
					if(cmbCurrency.SelectedValue == null)
					{
						errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected);
						cmbCurrency.Focus();
						return false;
					}
				}
				foreach(DataGridViewRow drow in dgDetails.Rows)
				{
					CreditNoteDTL creditNoteDTL = (CreditNoteDTL)drow.DataBoundItem;
					if(creditNoteDTL != null && creditNoteDTL.FK_AccountID != null)
					{
						if(creditNoteDTL.Amount <= 0)
						{
                            drow.ErrorText = MessageKeys.MsgAmountMustBeGreaterThanZero;
							dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
							return false;
						}
						if(creditNoteDTL.Amount == null)
						{
							drow.ErrorText = MessageKeys.MsgAmountMustBeEntered;
							dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
							return false;
						}
					}
				}
				return true;
			}
			catch(IndexOutOfRangeException)
			{
				return false;
			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex, ENOperation.Validate);
				return false;
			}
		}

		private bool CreditNoteView_atSaveClick(object source, SaveClickEventArgs e)
		{
			try
			{
				if(NewRecord)
				{
					db = atContext.CreateContext();
					GetSeqNo(txtVoucherNo.Text);
					if(txtVoucherNo.Text.Trim() == "") { txtVoucherNo.Text = "NA"; }
				}
				#region Saving Credit Note Hdr
				entCreditNoteHDR.ContextID = iContextID;
				entCreditNoteHDR.LocationID = GlobalFunctions.LoginLocationID;
				entCreditNoteHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entCreditNoteHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
				entCreditNoteHDR.VoucherNo = txtVoucherNo.Text;
				entCreditNoteHDR.VoucherDate = dtVoucherDate.Value;
				entCreditNoteHDR.FK_PartyorSupplierID = cmbParty.SelectedValue.ToString2().ToInt32();
				entCreditNoteHDR.Remarks = txtRemarks.Text;
				entCreditNoteHDR.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
				entCreditNoteHDR.ExRate = txtExRate.Text.ToDecimal();
				entCreditNoteHDR.PartysVoucherNo = txtPartyVNo.Text;
				entCreditNoteHDR.PartysVoucherDate = dtpPartyVDate.Value;
				entCreditNoteHDR.Note1 = txtNote1.Text;
				entCreditNoteHDR.Note2 = txtNote2.Text;
				entCreditNoteHDR.GrandTotal = lblGrandTotal.Value;
				entCreditNoteHDR.Sanctioned = !blnSanctioningRequired;
				if(!blnSanctioningRequired)
				{
					PostVoucher();
					entCreditNoteHDR.FK_VoucherHdrID = entVoucherHdr.id;
				}
				entCreditNoteHDR.Cancelled = false;				
				entCreditNoteHDR.FK_ForexVoucherHdrID = 0;
				if(NewRecord)
				{
					db.CreditNoteHDRs.AddObject(entCreditNoteHDR);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entCreditNoteHDR, System.Data.EntityState.Modified);
				}
				#endregion
				#region Saving Credit Note Dtl
				#region Removing Deleted item from CrediNoteDTL
				var aOld = entOldCreditNoteDTLs.Select(x => new { id = x.id });
				var aNew = entCreditNoteDTLs.Select(x => new { id = x.id });
				var aDeletedItems = aOld.Except(aNew);
				foreach(var aDeletedItem in aDeletedItems)
				{
					CreditNoteDTL deletedCreditNoteDtl = entOldCreditNoteDTLs.Where(x => x.id == aDeletedItem.id).First();
					db.CreditNoteDTLs.DeleteObject(deletedCreditNoteDtl);
					entCreditNoteDTLs.Remove(deletedCreditNoteDtl);
				}
				#endregion
				#region Adding Or Updating CreditNoteDtl
				foreach(CreditNoteDTL creditNoteDtl in bindCreditNoteDTL.List)
				{
					if(IsValidDTL(creditNoteDtl))
					{
						creditNoteDtl.FK_CreditNotHDRID = entCreditNoteHDR.id;
						creditNoteDtl.ContextID = iContextID;
						creditNoteDtl.LocationID = GlobalFunctions.LoginLocationID;
						creditNoteDtl.LoginUserID = GlobalFunctions.LoginUserID;
						if(db.CreditNoteDTLs.Where(x => x.id == creditNoteDtl.id).ToList().Count == 0)
						{
							db.CreditNoteDTLs.AddObject(creditNoteDtl);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(creditNoteDtl, System.Data.EntityState.Modified);
						}
					}
				}
				#endregion
				#endregion
				#region Saving Credit Note Analysis Dtl
				#region Removing Grid Items of Analysis
				var an1 = entOldCreditNoteAnalysisDTLs.Select(x => new { id = x.id });
				var an2 = entCreditNoteAnalysisDTLs.Select(y => new { id = y.id });
				var andeletedItems = an1.Except(an2);
				foreach(var andeletedItem in andeletedItems)
				{
					CreditNoteAnalysisDTL andelItem = entOldCreditNoteAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
					db.CreditNoteAnalysisDTLs.DeleteObject(andelItem);
					entCreditNoteAnalysisDTLs.Remove(andelItem);
				}
				#endregion				
				#region Adding or Updating of Analysis
				foreach(CreditNoteAnalysisDTL anlysisdtl in entCreditNoteAnalysisDTLs)
				{
					anlysisdtl.FK_CreditNoteHDRID = entCreditNoteHDR.id;
					anlysisdtl.ContextID = iContextID;
					anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
					anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
					if(db.CreditNoteAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
					{
						db.CreditNoteAnalysisDTLs.AddObject(anlysisdtl);
					}
					else
					{
						db.ObjectStateManager.ChangeObjectState(anlysisdtl, System.Data.EntityState.Modified);
					}
				}
				#endregion
				#endregion
				#region Edit Unlock
				if (!NewRecord)
				{
					aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.CreditNote, entCreditNoteHDR.id);
				}
				#endregion
				db.SaveChanges();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }

				return true;
			}
			catch(UpdateException updEx)
			{
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_CreditNoteVoucherNo"))
					{
						return CreditNoteView_atSaveClick(source, e);
					}
				}

				ExceptionManager.Process(updEx, ENOperation.Save);
				return false;
			}
			catch(Exception ex)
			{
				db.DetachAllEntities();
				ExceptionManager.Process(ex, ENOperation.Save);
				return false;
			}
		}
		private bool CreditNoteView_atEditClick(object source, EditClickEventArgs e)
		{
			if (entCreditNoteHDR.LocationID != GlobalFunctions.LoginLocationID)
			{
				atMessageBox.Show("You can't edit transactions of other branch!");
				return false;
			}
			if (aniHelper.IsEditLocked(ENMVMTTransactionType.CreditNote, dtVoucherDate.Value, entCreditNoteHDR.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
			blnBlockGrid = false;
			return true;
		}
		private void CreditNoteView_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.Control)
			{
				switch(e.KeyCode)
				{
					case Keys.F3:
						SelectSlabView slabView = new SelectSlabView();
						if (slabView.ShowDialog() == DialogResult.OK)
						{
							int iSlabTypeID = slabView.SelectedSlabTypeID;
							int? iSlabID = slabView.SelectedSlabID;
                            if (atMessageBox.Show(MessageKeys.MsgDoYouWantToApplySlabForTheEntireRow, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								foreach (DataGridViewRow drow in dgDetails.Rows)
								{
									CreditNoteDTL invDtl = (CreditNoteDTL)drow.DataBoundItem;
									if(invDtl != null)
									{
										cdnHelper.ApplySlabID(iSlabTypeID, iSlabID, invDtl);
										if(GlobalFunctions.blnInclusiveRateInCreditDebitNote)
										{
											dgDetails.CurrentCell = drow.Cells[col_InclusiveAmount.Name];
										}
										else
										{
											dgDetails.CurrentCell = drow.Cells[col_Amount.Name];
										}
										CalcRowAmount();
									}
								}
                            
							}
							else
							{
								ICDNoteDTL invDtl = getCurrent(dgDetails);
								if (invDtl != null)
								{
									cdnHelper.ApplySlabID(iSlabTypeID, iSlabID, invDtl);
									CalcRowAmount();
								}
							}
							CalcGrandTotal();
						}
						break;
					default:
						break;
				}
			}
			else
			{
				if(e.KeyCode == Keys.F5 && btnAnalysis.Visible)
				{
					btnAnalysis_Click(sender, e);
				}
				else if(e.KeyCode == Keys.F3 && btnAllocation.Visible)
				{
					btnAllocation_Click(sender, e);
				}
			}
		}

        private void CreditNoteView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        #endregion

        #region Control Events
        private void cmbCurrency_SelectedValueChanged(object sender, EventArgs e)
		{
			if(cmbCurrency.SelectedValue == null) { return; }
			int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();
			txtExRate.Value2 = aniHelper.getExchangeRate(iCurrencyID).Value;
			ApplyExRate();
		}
		private void btnAnalysis_Click(object sender, EventArgs e)
		{
			try
			{
				frmCreditNoteAnalysis frm = new frmCreditNoteAnalysis(entCreditNoteAnalysisDTLs, entAnalysisTypes, entAnalysisValues, sNumberFormat, lblGrandTotal.Value);
				if(frm.ShowDialog() == DialogResult.OK)
				{

				}
			}
			catch(ArgumentOutOfRangeException)
			{

			}
			catch(IndexOutOfRangeException)
			{

			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex);
			}
		}
		private void btnAllocation_Click(object sender, EventArgs e)
		{
			ShowAllocations();
		}
		#endregion

		#region Private Methods
		private void ResizeForm(Form frm)
		{
			frm.Width = Screen.PrimaryScreen.Bounds.Width - 5;
			frm.Height = Screen.PrimaryScreen.Bounds.Height - 115;
		}
		private void GenerateAllocations()
		{
			entCreditNoteAllocationDTLs = new List<CreditNoteAllocationDTL>();
			
			SqlParameter paramFromDate = new SqlParameter("FromDate", new DateTime(2000,1,1));
			SqlParameter paramToDate = new SqlParameter("ToDate", DateTime.Now.ToEnd());
			SqlParameter paramAccountID = new SqlParameter("FK_AccountID", cmbParty.SelectedValue.ToInt32());
			SqlParameter paramIncludePDC = new SqlParameter("IncludePDC", false);
			SqlParameter paramTransactionTypeID = new SqlParameter("TransactionTypeID", (int)transType);
			SqlParameter paramTransactionID = new SqlParameter("TransactionID", entCreditNoteHDR.id);
            SqlParameter paramBranch = new SqlParameter("BranchID", GlobalFunctions.LoginLocationID);
            SqlParameter paramExRate = new SqlParameter("ExRate", txtExRate.Value2);

            List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(paramFromDate);
			sqlParameters.Add(paramToDate);
			sqlParameters.Add(paramAccountID);
			sqlParameters.Add(paramIncludePDC);
			sqlParameters.Add(paramTransactionTypeID);
			sqlParameters.Add(paramTransactionID);
            sqlParameters.Add(paramBranch);
            sqlParameters.Add(paramExRate);

            DataTable dtAllocations = sqlHelper.ExecuteProcedure("Sp_GetAllPendingBillsForCDNote", sqlParameters).Tables[0];

			foreach(DataRow drow in dtAllocations.Rows)
			{				
				CreditNoteAllocationDTL allocDtl = new CreditNoteAllocationDTL();
				allocDtl.TransactionChar = drow["TransactionChar"].ToString();
				allocDtl.VoucherNo = drow["VoucherNo"].ToString();
				allocDtl.VoucherDate = drow["VoucherDate"].ToString().toDateTime();
				allocDtl.Amount = drow["Amount"].ToString().ToDecimal();
				allocDtl.ReturnAmount = drow["Returned"].ToString().ToDecimal();
				allocDtl.CreditNote = drow["CreditNote"].ToString().ToDecimal();
				allocDtl.Discount = drow["Discount"].ToString().ToDecimal();
				allocDtl.Paid = drow["Paid"].ToString().ToDecimal();
				allocDtl.Balance = drow["Balance"].ToString().ToDecimal();
				allocDtl.FK_MVTransactionTypeID = (int)aniHelper.GetTransactionTypeFromChar(allocDtl.TransactionChar.Trim());				
				allocDtl.FK_TransactionID = drow["FK_TransactionID"].ToString().ToInt32();

				//Calc Amount Already enterd against this Transaction
				List<CreditNoteDTL> dtlsMatched = entCreditNoteDTLs.Where(x => x.FK_MVTransactionTypeID == allocDtl.FK_MVTransactionTypeID && x.FK_TransactionID == allocDtl.FK_TransactionID).ToList();
				if(dtlsMatched.Any())
				{
					if(GlobalFunctions.blnInclusiveRateInCreditDebitNote)
					{
						allocDtl.Allocation = dtlsMatched.Sum(x => x.InclusiveAmount);
					}
					else
					{
						allocDtl.Allocation = dtlsMatched.Sum(x => x.Amount);
					}
				}
				else
				{
					allocDtl.Allocation = 0;
				}
				allocDtl.Selected = allocDtl.Allocation == allocDtl.Balance;
				entCreditNoteAllocationDTLs.Add(allocDtl);

			}
		}
		private void ShowAllocations()
		{
			if(cmbParty.SelectedValue == null)
			{
				errProvider.SetError(cmbParty, MessageKeys.MsgPartySupplierMustBeSelected);
				cmbParty.Focus();
				return;
			}
			if(dgDetails.CurrentRow == null)
			{
				atMessageBox.Show(MessageKeys.MsgPleaseSelectARow);
				return;
			}
			CreditNoteDTL currentDtl = getCurrent(dgDetails);
			if(currentDtl == null || currentDtl.FK_AccountID == null)
			{
				atMessageBox.Show(MessageKeys.MsgPleaseChooseAccountName);
				return;
			}
			GenerateAllocations();
			if(!entCreditNoteAllocationDTLs.Any())
			{
				atMessageBox.Show(MessageKeys.MsgThereisNoPendingBills);
				return;
			}
			CreditNoteAllocationDTLView frm = new CreditNoteAllocationDTLView(ref entCreditNoteAllocationDTLs, entCreditNoteDTLs, sNumberFormat);
			if(frm.ShowDialog() == DialogResult.OK)
			{
				List<CreditNoteAllocationDTL> validAllocations = entCreditNoteAllocationDTLs.Where(x => (x.Allocation ?? 0) > 0).ToList();
				if(validAllocations.Any())
				{
					foreach(CreditNoteAllocationDTL alloDtl in validAllocations)
					{
						List<CreditNoteDTL> oldDtls = entCreditNoteDTLs
											.Where(x => x.FK_MVTransactionTypeID == alloDtl.FK_MVTransactionTypeID
												&& x.FK_TransactionID == alloDtl.FK_TransactionID
												&& x.FK_AccountID == currentDtl.FK_AccountID).ToList();
						foreach(CreditNoteDTL dtl in oldDtls)
						{
							entCreditNoteDTLs.Remove(dtl);
						}
						CreditNoteDTL newDtl = new CreditNoteDTL();
						newDtl.FK_AccountID = currentDtl.FK_AccountID;
						newDtl.FK_MVTransactionTypeID = alloDtl.FK_MVTransactionTypeID;
						newDtl.FK_TransactionID = alloDtl.FK_TransactionID;
						newDtl.FK_TransactionDTLID = alloDtl.FK_TransactionDTLID;
						newDtl.FK_ProductID = alloDtl.FK_ProductID;
						newDtl.Amount = alloDtl.Allocation;
						entCreditNoteDTLs.Add(newDtl);
					}
					if(!IsValidDTL(currentDtl))
					{
						entCreditNoteDTLs.Remove(currentDtl);
					}
				}
				BindGrid();
				foreach(DataGridViewRow  drow in dgDetails.Rows)
				{
					CreditNoteDTL creditNoteDtl = (CreditNoteDTL)drow.DataBoundItem;
					if(creditNoteDtl != null)
					{
						if(creditNoteDtl.FK_ProductID != null)
						{

							creditNoteDtl.ProductName = db.Products.Where(x => x.id == creditNoteDtl.FK_ProductID).Select(x => x.Name).SingleOrDefault();
							dgDetails.CurrentCell = drow.Cells[col_ProductName.Name];
							CalcRowAmount();
						}
						if(GlobalFunctions.blnInclusiveRateInCreditDebitNote)
						{
							creditNoteDtl.InclusiveAmount = creditNoteDtl.Amount;
							dgDetails.CurrentCell = drow.Cells[col_InclusiveAmount.Index];
							CalcRowAmount();
						}
						else
						{
							dgDetails.CurrentCell = drow.Cells[col_Amount.Index];
							CalcRowAmount();
						}
					}
				}				
				CalcGrandTotal();
			}
			
			
		}
		private void LoadFullSerialNoCombos()
		{
			int i = 1;
			foreach(DataGridViewRow row in dgDetails.Rows)
			{
				//SlNos
				row.Cells[Col_slno.Name].Value = i;
				i = i + 1;

				//Combos
				cdnHelper.LoadInvoiceNumbers(dgDetails, row.Index, col_TransactionID, col_TransactionTypeID, cmbParty, db);
			}
			
		}
		private void LoadCurrentSerialNo()
		{
			if(dgDetails.CurrentRow == null) { return; }
            if (!bindCreditNoteDTL.AllowNew) { return; }  
			dgDetails.CurrentRow.Cells[Col_slno.Name].Value = dgDetails.CurrentRow.Cells[Col_slno.Name].RowIndex + 1;

		}
		private CreditNoteDTL getCurrent(atGridView dgDetails)
		{
			try
			{
				if(dgDetails.CurrentRow != null)
				{
					CreditNoteDTL cdnoteDtl = (CreditNoteDTL)dgDetails.CurrentRow.DataBoundItem;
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
		private void ApplyExRate()
		{
			decimal dcCurrentExRate = txtExRate.Value2;
			foreach(CreditNoteDTL dtl in entCreditNoteDTLs)
			{
				if(dtl.FK_AccountID != null)
				{
					dtl.Amount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Amount;
					dtl.OldBalance = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.OldBalance;
					dtl.InclusiveAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.InclusiveAmount;
					dtl.Tax1Amount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax1Amount;
					dtl.Tax2Amount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax2Amount;
					dtl.Tax3Amount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Tax3Amount;
					dtl.CGSTAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.CGSTAmount;
					dtl.SGSTAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.SGSTAmount;
					dtl.IGSTAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.IGSTAmount;
					dtl.VATAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.VATAmount;
					dtl.NetAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.NetAmount;
				}
			}
            foreach (CreditNoteAllocationDTL dtl in entCreditNoteAllocationDTLs)
            {
                if (dtl.FK_TransactionID != null)
                {
                    dtl.Amount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Amount;
                    dtl.ReturnAmount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.ReturnAmount;
                    dtl.Discount = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Discount;
                    dtl.CreditNote = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.CreditNote;
                    dtl.Paid = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Paid;
                    dtl.Balance = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Balance;
                    dtl.Allocation = ((decPreviousExRate == 0 ? 1 : decPreviousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Allocation;
                }
            }
            CalcGrandTotal();
			decPreviousExRate = txtExRate.Value2;
		}
		private void CalcRowAmount()
		{
			CreditNoteDTL dtl = (CreditNoteDTL) dgDetails.CurrentRow.DataBoundItem;
			if(dtl != null)
			{
				dtl.NetAmount = dtl.Amount;
				cdnHelper.CalcRowAmount(dgDetails, dtVoucherDate.Value, db, col_ProductName, col_Amount, col_InclusiveAmount, col_TransactionID, col_TransactionTypeID);
				CalcGrandTotal();
			}
		}
		private void CalcGrandTotal()
		{
			lblTotalTax.lblTax1 = entCreditNoteDTLs.Sum(x => x.Tax1Amount).ToDecimal();
			lblTotalTax.lblTax2 = entCreditNoteDTLs.Sum(x => x.Tax2Amount).ToDecimal();
			lblTotalTax.lblTax3 = entCreditNoteDTLs.Sum(x => x.Tax3Amount).ToDecimal();
			lblTotalTax.lblVAT = entCreditNoteDTLs.Sum(x => x.VATAmount).ToDecimal();
			lblTotalTax.lblCGST = entCreditNoteDTLs.Sum(x => x.CGSTAmount).ToDecimal();
			lblTotalTax.lblSGST = entCreditNoteDTLs.Sum(x => x.SGSTAmount).ToDecimal();
			lblTotalTax.lblIGST = entCreditNoteDTLs.Sum(x => x.IGSTAmount).ToDecimal();
			txtTotalTax.Value = lblTotalTax.TotalTax;
			lblGross.Value = entCreditNoteDTLs.Sum(x => x.Amount).ToDecimal();
			lblGrandTotal.Value = entCreditNoteDTLs.Sum(x => x.NetAmount).ToDecimal();
			RecalculateAnalysis();
		}
		private bool IsValidDTL(CreditNoteDTL dtl)
		{
			return dtl.FK_AccountID != null && dtl.Amount != null && dtl.Amount != 0;
		}

		private void InitEntities()
		{

			entCreditNoteHDR = new CreditNoteHDR();
			entCreditNoteDTLs = new List<CreditNoteDTL>();
			entOldCreditNoteDTLs = new List<CreditNoteDTL>();
            entCreditNoteAllocationDTLs = new List<CreditNoteAllocationDTL>();
            entCreditNoteAnalysisDTLs = new List<CreditNoteAnalysisDTL>();
			entOldCreditNoteAnalysisDTLs = new List<CreditNoteAnalysisDTL>();
			entVoucherHdr = new VoucherHDR(); 
			List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
			entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
			entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
			
		}
		
		
		private void PopulateCombos()
		{
			//Currency
			List<CurrencyHDR> entCurrencyHDRs = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
			objLib.fnFillCombo(ref cmbCurrency, entCurrencyHDRs, "Description", "id");

			//Party
			var vPartiesAndSuppliers = aniHelper.GetPartyorSuppierEntity(db);
			objLib.fnFillCombo(ref cmbParty, vPartiesAndSuppliers.ToList(), "LedgerName", "id");

			//Account in Grid
			entAccountLedgers = db.AccountLedgers.Where(x => x.Status == 1 && (x.Visible ?? true)).OrderBy(x => x.LedgerName).ToList();
			Col_Account.DataSource = entAccountLedgers;
			Col_Account.DisplayMember = "LedgerName";
			Col_Account.ValueMember = "id";

			//Invoice Type in Grid
			List<MasterValue> entMasterValues = db.MasterValues.ToList();
			var vInvoiceType = entMasterValues
							.Where(x => (x.id == (int)ENMVMTTransactionType.Purchase) || (x.id == (int)ENMVMTTransactionType.Sales
							|| x.id == (int)ENMVMTTransactionType.OB_Purchase) || x.id == (int)ENMVMTTransactionType.OB_Sales
							|| x.id==(int)ENMVMTTransactionType.PurchaseReturn 
							|| x.id==(int)ENMVMTTransactionType.OB_PurchaseReturn
							|| x.id == (int)ENMVMTTransactionType.WAC
							);
			objLib.fnFillCombo(ref col_TransactionTypeID, vInvoiceType.ToList(), "Name", "id");

			entGSTSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).OrderBy(x => x.Name).ToList();
			entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
			entTAX1Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX1).OrderBy(x => x.Name).ToList();
			entTAX2Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX2).OrderBy(x => x.Name).ToList();
			entTAX3Slabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.TAX3).OrderBy(x => x.Name).ToList();

			col_GSTSlabID.DisplayMember = "Name"; col_GSTSlabID.ValueMember = "id"; col_GSTSlabID.DataSource = entGSTSlabs;
			col_VATSlabID.DisplayMember = "Name"; col_VATSlabID.ValueMember = "id"; col_VATSlabID.DataSource = entVATSlabs;
			col_TAX1SlabID.DisplayMember = "Name"; col_TAX1SlabID.ValueMember = "id"; col_TAX1SlabID.DataSource = entTAX1Slabs;
			col_TAX2SlabID.DisplayMember = "Name"; col_TAX2SlabID.ValueMember = "id"; col_TAX2SlabID.DataSource = entTAX2Slabs;
			col_TAX3SlabID.DisplayMember = "Name"; col_TAX3SlabID.ValueMember = "id"; col_TAX3SlabID.DataSource = entTAX3Slabs;
		}
		private void InitGridColumns()
		{
			col_InclusiveAmount.Visible = GlobalFunctions.blnInclusiveRateInCreditDebitNote;
			col_GSTSlabID.Visible = GlobalFunctions.blnGST;			
			col_TAX1SlabID.Visible = GlobalFunctions.blnTax1;
			col_TAX2SlabID.Visible = GlobalFunctions.blnTax2;
			col_TAX3SlabID.Visible = GlobalFunctions.blnTax3;
			col_VATSlabID.Visible = GlobalFunctions.blnVAT;
			col_NetAmount.Visible = GlobalFunctions.blnGST || GlobalFunctions.blnTax1 || GlobalFunctions.blnTax2
									|| GlobalFunctions.blnTax3 || GlobalFunctions.blnVAT;
			col_Amount.DefaultCellStyle.Format = sNumberFormat;
			col_CGSTAmount.DefaultCellStyle.Format = sNumberFormat;
			col_CGSTPerc.DefaultCellStyle.Format = sNumberFormat;
			col_SGSTAmount.DefaultCellStyle.Format = sNumberFormat;
			col_SGSTPerc.DefaultCellStyle.Format = sNumberFormat;
			col_IGSTAmount.DefaultCellStyle.Format = sNumberFormat;
			col_IGSTPerc.DefaultCellStyle.Format = sNumberFormat;
			col_Tax1Amount.DefaultCellStyle.Format = sNumberFormat;
			col_Tax2Amount.DefaultCellStyle.Format = sNumberFormat;
			col_Tax3Amount.DefaultCellStyle.Format = sNumberFormat;
			col_VATAmount.DefaultCellStyle.Format = sNumberFormat;
			col_NetAmount.DefaultCellStyle.Format = sNumberFormat;            
		}		
		private void LoadSettings()
		{
			sNumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == 
								(int)ENMVMTTransactionType.CreditNote).Single().NoofDecimals.ToString2();
            iCompanyCurrency = aniHelper.GetCompanyCurrency();
			blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInCreditNote);
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
			ApplySettings();
		}
		private void ApplySettings()
		{
			txtExRate.Format = sNumberFormat;
			lblTotalTax.Format = sNumberFormat;
			txtTotalTax.Format = sNumberFormat;
			lblGross.Format = sNumberFormat;
			lblGrandTotal.Format = sNumberFormat;
            lblCurrency.Enabled = lblExRate.Enabled = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Enabled = GlobalFunctions.blnMultiCurrency;
            txtExRate.Enabled = GlobalFunctions.blnMultiCurrency;
			btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
			btnAllocation.Visible = GlobalFunctions.blnBillWiseAllocationinCreditAndDebitNote;
		}
		private void Clear()
		{
			cmbCurrency.SelectedValue = iCompanyCurrency;
            //SaveButton.Visible = EditButton.Visible = true;
			blnBlockGrid = false;
			ApplyLoginUserSettings();

        }
		private void BindGrid()
		{
			try
			{
				dgDetails.AutoGenerateColumns = false;
				bindCreditNoteDTL.DataSource = null;
				bindCreditNoteDTL.DataSource = entCreditNoteDTLs;
				dgDetails.DataSource = bindCreditNoteDTL;
				LoadFullSerialNoCombos();
			}
			catch(Exception)
			{

				throw;
			}
		}
        private void GetSeqNo(string svno)
		{
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CreditNote, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
		}
		private void PostVoucher()
		{
			bool NewVoucher ;
			List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
			entSlabAccountSettings = db.SlabAccountSettings.ToList();
			if(NewRecord)
			{
				entVoucherHdr = new VoucherHDR();
				NewVoucher = true;
			}
			else
			{
				if(entCreditNoteHDR.FK_VoucherHdrID != null && entCreditNoteHDR.FK_VoucherHdrID != 0)
				{
					entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entCreditNoteHDR.FK_VoucherHdrID).SingleOrDefault();
					NewVoucher = false;
				}
				else
				{
					entVoucherHdr = new VoucherHDR();
					NewVoucher = true;
				}
			}
			List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
			
			int iCashAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
			decimal dcmGrandTotal = lblGrandTotal.Value;
			decimal dcExRate = txtExRate.Value2;
			//Voucher Hdr Entry
			aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
				, cmbCurrency.SelectedValue.ToString().ToInt32(), lblGrandTotal.Value, txtVoucherNo.Text, "CN");
			foreach(CreditNoteDTL dtl in entCreditNoteDTLs)
			{
				if(IsValidDTL(dtl))
				{
					string sNarration = db.AccountLedgers.Where(x => x.id == dtl.FK_AccountID).SingleOrDefault().LedgerName;
					int iTax1AccountID, iTax2AccountID ,iTax3AccountID ,iVatAccountID , iCGSTAccountID , iSGSTAccountID , iIGSTAccountID ;
					if(dtl.FK_MVTransactionTypeID == (int) ENMVMTTransactionType.Purchase)
					{
						iTax1AccountID = aniHelper.getAccountIDofTax1Purchase(entSlabAccountSettings);
						iTax2AccountID = aniHelper.getAccountIDofTax2Purchase(entSlabAccountSettings);
						iTax3AccountID = aniHelper.getAccountIDofTax3Purchase(entSlabAccountSettings);
						iVatAccountID = aniHelper.getAccountIDofVATPurchase(entSlabAccountSettings);
						iCGSTAccountID = aniHelper.getAccountIDofCGSTPurchase(entSlabAccountSettings);
						iSGSTAccountID = aniHelper.getAccountIDofSGSTPurchase(entSlabAccountSettings);
						iIGSTAccountID = aniHelper.getAccountIDofIGSTPurchase(entSlabAccountSettings);
					}
					else if(dtl.FK_MVTransactionTypeID == (int)ENMVMTTransactionType.Sales)
					{
						iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
						iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
						iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
						iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
						iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
						iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
						iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
					}
					else
					{
						iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
						iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
						iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
						iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
						iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
						iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
						iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
					}
					// Credit Amount to Party/Supplier Account
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCashAccountID, sNarration, dcExRate, (dtl.NetAmount.ToDecimal() * dcExRate) * (-1), dtl.NetAmount.ToDecimal() * (-1), dtl.Comments, txtRemarks.Text);

					//Debit Amount to Grid Account (Party Account)
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID.toInt32(), cmbParty.Text, dcExRate, (dtl.Amount.ToDecimal() * dcExRate), dtl.Amount.ToDecimal(), dtl.Comments, txtRemarks.Text);

					//Debit Tax1 Posting
					if((dtl.Tax1Amount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, cmbParty.Text, dcExRate, (dtl.Tax1Amount.ToDecimal() * dcExRate), dtl.Tax1Amount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					// Tax2 Posting
					if((dtl.Tax2Amount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, cmbParty.Text, dcExRate, (dtl.Tax2Amount.ToDecimal() * dcExRate), dtl.Tax2Amount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					// Tax3 Posting
					if((dtl.Tax3Amount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, cmbParty.Text, dcExRate, (dtl.Tax3Amount.ToDecimal() * dcExRate), dtl.Tax3Amount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					
					//Debit Vat
					if((dtl.VATAmount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, cmbParty.Text, dcExRate, (dtl.VATAmount.ToDecimal() * dcExRate), dtl.VATAmount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					//Debit CGST
					if((dtl.CGSTAmount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, cmbParty.Text, dcExRate, (dtl.CGSTAmount.ToDecimal() * dcExRate), dtl.CGSTAmount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					//Debit SGST
					if((dtl.SGSTAmount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, cmbParty.Text, dcExRate, (dtl.SGSTAmount.ToDecimal() * dcExRate), dtl.SGSTAmount.ToDecimal(), dtl.Comments, txtRemarks.Text);
					//Debit IGST
					if((dtl.IGSTAmount ?? 0) != 0)
                        aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, cmbParty.Text, dcExRate, (dtl.IGSTAmount.ToDecimal() * dcExRate), dtl.IGSTAmount.ToDecimal(), dtl.Comments, txtRemarks.Text);
				}

			}
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entCreditNoteAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value

            }).ToList();
            aniHelper.PostVoucher(NewVoucher, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);

		}
		private void CancelInvoice()
		{
			entCreditNoteHDR.Cancelled = true;
			aniHelper.DeleteVoucher(entCreditNoteHDR.FK_VoucherHdrID, ref db);
			db.ObjectStateManager.ChangeObjectState(entCreditNoteHDR, System.Data.EntityState.Modified);
			db.SaveChanges();
		}
		private void DeleteInvoice()
		{
			int hdrid = entCreditNoteHDR.id;
			foreach(CreditNoteDTL dtl in entCreditNoteDTLs)
			{
				if(IsValidDTL(dtl))
					db.CreditNoteDTLs.DeleteObject(dtl);
			}
			foreach(CreditNoteAnalysisDTL creditNoteAnalysis in entCreditNoteAnalysisDTLs)
			{
				db.CreditNoteAnalysisDTLs.DeleteObject(creditNoteAnalysis);
			}
			aniHelper.DeleteVoucher(entCreditNoteHDR.FK_VoucherHdrID, ref db);
			db.CreditNoteHDRs.DeleteObject(entCreditNoteHDR);
			db.SaveChanges();
		}
		private void cmbParty_SelectedValueChanged(object sender, EventArgs e)
		{
			cdnHelper.ValidateInvoiceNoAgainstParty(dgDetails, col_TransactionID, col_TransactionTypeID,cmbParty, db);
		}
		private void RecalculateAnalysis()
		{
			if(lblGrandTotal.Value <= 0) { return; }
			if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entCreditNoteAnalysisDTLs.Count == 0)
			{
				entCreditNoteAnalysisDTLs.Add(new CreditNoteAnalysisDTL
				{
					FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
					FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
					Percentage = 100,
					Value = lblGrandTotal.Value
				});
				return;
			}
			foreach (CreditNoteAnalysisDTL dtl in entCreditNoteAnalysisDTLs)
			{
				dtl.Value = (lblGrandTotal.Value * dtl.Percentage / 100).ToDecimal();
			}
		}
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            LoadFullSerialNoCombos();
        }
        private void ApplyLoginUserSettings()
        {
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.CreditNoteHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0){ txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.CreditNoteHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
				AfterOnPopulate();
			}
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
		public override void AfterOnPopulate()
		{
			base.AfterOnPopulate();
			if (entCreditNoteHDR.Cancelled.toBool())
			{
				EditButton.Enabled = false;
				DeleteButton.Enabled = false;
			}
			dgDetails.Enabled = true;
			blnBlockGrid = true;
		}
		public override void ReLoadData(int iHDRID)
		{
			db = atContext.CreateContext();
            entCreditNoteHDR = db.CreditNoteHDRs.Where(x => x.id == iHDRID).SingleOrDefault();

			if(entCreditNoteHDR != null)
			{
                #region Party
                var vPartiesAndSuppliers = aniHelper.GetPartyorSuppierEntity(db);
                if (vPartiesAndSuppliers.Where(x => x.id == entCreditNoteHDR.FK_PartyorSupplierID).ToList().Count == 0)
                {
                    AccountLedger _Party = new AccountLedger();
                    _Party = db.AccountLedgers.Where(x => x.id == entCreditNoteHDR.FK_PartyorSupplierID).SingleOrDefault();
                    vPartiesAndSuppliers.Add(_Party);
                    objLib.fnFillCombo(ref cmbParty, vPartiesAndSuppliers, "LedgerName", "id");
                }
                #endregion

				txtVoucherNo.Text = entCreditNoteHDR.VoucherNo;
				cmbParty.SelectedValue = entCreditNoteHDR.FK_PartyorSupplierID;
				txtPartyVNo.Text = entCreditNoteHDR.PartysVoucherNo;
				dtpPartyVDate.Value = entCreditNoteHDR.PartysVoucherDate.Value;
				cmbCurrency.SelectedValue = entCreditNoteHDR.FK_CurrencyHdrID;
				dtVoucherDate.Value = entCreditNoteHDR.VoucherDate.Value;
				txtRemarks.Text = entCreditNoteHDR.Remarks;
				txtNote1.Text = entCreditNoteHDR.Note1;
				txtNote2.Text = entCreditNoteHDR.Note2;
				if(!entCreditNoteHDR.Sanctioned.toBool())
				{
                    lblStatus.Text = MessageKeys.MsgSanctioningRequired;
					lblStatus.Visible = true;
				}
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                }
				if(entCreditNoteHDR.Cancelled.toBool())
				{
                    lblStatus.Text = MessageKeys.MsgCancelledVoucher;
					lblStatus.Visible = true;
                    //SaveButton.Visible = EditButton.Visible = false;
				}
                else
                {
                    lblStatus.Text = "--";
                    lblStatus.Visible = false;
                    //SaveButton.Visible = EditButton.Visible = true;
                }
				entCreditNoteDTLs = db.CreditNoteDTLs.Where(x => x.FK_CreditNotHDRID == iHDRID).OrderBy(x => x.SlNo).ToList();
				List<Product> products = db.Products.ToList();
				
				entCreditNoteDTLs.ForEach(x =>
					{
						x.ProductName = products.Where(y => y.id == x.FK_ProductID).Select(z => z.Name).SingleOrDefault();
						if(!entAccountLedgers.Where(y=>y.id==x.FK_AccountID).Any())
						{
							AccountLedger al = db.AccountLedgers.Where(z => z.id == x.FK_AccountID).SingleOrDefault();
							if(al!=null)
							{
								entAccountLedgers.Add(al);
								Col_Account.DataSource = entAccountLedgers;
								Col_Account.DisplayMember = "LedgerName";
								Col_Account.ValueMember = "id";
							}
						}
					}
				);
				entOldCreditNoteDTLs = new List<CreditNoteDTL>(entCreditNoteDTLs);
				entCreditNoteAnalysisDTLs = db.CreditNoteAnalysisDTLs.Where(x => x.FK_CreditNoteHDRID == entCreditNoteHDR.id).ToList();
				entOldCreditNoteAnalysisDTLs = new List<CreditNoteAnalysisDTL>(entCreditNoteAnalysisDTLs);
				BindGrid();
				CalcGrandTotal();
				
			}
		}
		#endregion

		#region Grid Events
		private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
		{
			if(e.RowIndex == -1) { return; }
			LoadCurrentSerialNo();
			
		}
		private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if(dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name || dgDetails.CurrentCell.OwningColumn.Name == col_InclusiveAmount.Name
				|| dgDetails.CurrentCell.OwningColumn.Name == col_GSTSlabID.Name || dgDetails.CurrentCell.OwningColumn.Name == col_VATSlabID.Name
				|| dgDetails.CurrentCell.OwningColumn.Name == col_TAX1SlabID.Name || dgDetails.CurrentCell.OwningColumn.Name == col_TAX2SlabID.Name
				|| dgDetails.CurrentCell.OwningColumn.Name == col_TAX3SlabID.Name)
			{
				CalcRowAmount();
			}
			else if(dgDetails.CurrentCell.OwningColumn.Name == col_TransactionTypeID.Name) //clear TransactionID and Product after changing type
			{
				CreditNoteDTL dtl = (CreditNoteDTL)dgDetails.CurrentRow.DataBoundItem;
				if(dtl != null)
				{
					dtl.FK_TransactionID = null;
					dtl.FK_ProductID = null;
					dtl.ProductName = null;
				}
			}
			else if(dgDetails.CurrentCell.OwningColumn.Name == col_TransactionID.Name)  //clear Product after changing TransactionID
			{
				CreditNoteDTL dtl = (CreditNoteDTL)dgDetails.CurrentRow.DataBoundItem;
				if(dtl != null)
				{
					dtl.FK_ProductID = null;
					dtl.ProductName = null;
				}
			}

		}
		private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
		{
			if(dgDetails.CurrentCell.OwningColumn.Name == col_TransactionID.Name)
			{
				if(dgDetails.CurrentRow != null)
				{
					cdnHelper.LoadInvoiceNumbers(dgDetails, dgDetails.CurrentRow.Index, col_TransactionID, col_TransactionTypeID, cmbParty, db);
				}
			}
			if (blnBlockGrid) { e.Cancel = true; }
		}
		private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			if(e.Control is DataGridViewComboBoxEditingControl)
			{
				dgDetails.NotifyCurrentCellDirty(true);
				DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
				GlobalFunctions.ApplyComboBoxStyle(cb);
				
			}
			else if(e.Control is DataGridViewTextBoxEditingControl)
			{
				DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
				if(textbox != null)
				{
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
					textbox.KeyUp -= new KeyEventHandler(dgDetails_textbox_KeyUp);
					textbox.KeyUp += new KeyEventHandler(dgDetails_textbox_KeyUp);
				}
			}		
		}

		

		void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
		private void dgDetails_textbox_KeyUp(object sender, KeyEventArgs e)
		{

			if(dgDetails.CurrentCell.OwningColumn.Name == col_ProductName.Name)
			{
				if(e.KeyCode == Keys.Return) { return; }
				if(e.KeyCode == Keys.Escape) { return; }
				e.Handled = true;
				List<Product> products = cdnHelper.GetProductsFromInvoice(dgDetails,col_TransactionID,col_TransactionTypeID, db);

                ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString(), ENMVMTTransactionType.CreditNote,ENMVMTTransactionType.CreditNote, products );
				if(frm.ShowDialog() == DialogResult.OK)
				{
					CreditNoteDTL dtl = (CreditNoteDTL)dgDetails.CurrentRow.DataBoundItem;
					if(dtl != null)
					{
						dtl.FK_ProductID = frm.selectedProductID;
						dtl.ProductName = frm.selectedProductName;
						CalcRowAmount();						
					}
					dgDetails.MoveForward();
				}
				else
				{
					CreditNoteDTL dtl = (CreditNoteDTL)dgDetails.CurrentRow.DataBoundItem;
					if(dtl != null)
					{
						dtl.FK_ProductID = null;
						dtl.ProductName = null;
					}
				}
			}

		}  
		private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
		{

		}
		private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			//For GST calculation Transaction Type and Transaction ID is mandatory,
			//Block GST Slab selection if they are not selected
			if(dgDetails.CurrentCell.OwningColumn.Name == col_GSTSlabID.Name)
			{
				DebitNoteDTL dtl = (DebitNoteDTL)dgDetails.CurrentRow.DataBoundItem;
				if(dtl != null)
				{
					if(dtl.FK_MVTransactionTypeID == null || dtl.FK_TransactionID == null)
						dgDetails.CurrentCell.ReadOnly = true;
					else
						dgDetails.CurrentCell.ReadOnly = false;
				}
				else
					dgDetails.CurrentCell.ReadOnly = false;
			}
		}
		#endregion
	}
}
