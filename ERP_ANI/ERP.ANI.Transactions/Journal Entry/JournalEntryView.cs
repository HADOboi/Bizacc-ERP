using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.ANI.Transactions.SubForms;

namespace atACC.ANI.Transactions
{
    public partial class JournalEntryView : SearchFormBase2
    {
        #region private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<AccountLedger> entAccounts;
        JournalEntryHDR entJournalEntryHdr;
        List<JournalEntryDTL> entJournalEntryDTLs;
        List<JournalEntryHDR> entJournalEntryHdrs;
        List<JournalEntryClass> entJournalEntryDTLsView;
        List<JournalEntryDTL> entOldJournalEntryDTLs;
		List<JournalEntryAnalysisDTL> entJournalEntryAnalysisDTLs;
		List<JournalEntryAnalysisDTL> entOldJournalEntryAnalysisDTLs;
		List<MasterType> entAnalysisTypes;
		List<MasterValue> entAnalysisValues;
        List<CurrencyClass> entCurrencys;
        DataGridViewTextBoxEditingControl textbox;
        ANIHelper aniHelper;
        decimal previousExRate;
        string NumberFormat;
        int iCurrencyID;
		bool blnSanctioningRequired = false;
        private bool blnBlockGrid = false;
        #endregion

        #region constructor
        public JournalEntryView()
        {
            db = atContext.CreateContext();
            
            objLib = new CommonLibClasses();
            InitializeComponent();
            dgDetails.sGridID = "206A03E4-22A7-4959-A2E9-A29A56B1F5E2";
            iContextID = 75;
            aniHelper = new ANIHelper();
        }
        #endregion

		#region Public methods
        public override void LoadVouchers()
        {
            string sTempVno = txtJournalNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.JournalEntryHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtJournalNo.Items.Clear();
            txtJournalNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0)
            {
                txtJournalNo.SelectedIndex = 0;
            }
            txtJournalNo.Text = sTempVno;
        }
        public override void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.JournalEntryHDRs.Where(x => x.VoucherNo == sVNo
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
                string sEnteredVNO = txtJournalNo.Text;
                NewClick();
                txtJournalNo.Text = sEnteredVNO;
            }
        }
        public override void AfterOnPopulate()
        {
            base.AfterOnPopulate();
            if (entJournalEntryHdr.Cancelled.toBool())
            {
                EditButton.Enabled = false;
                DeleteButton.Enabled = false;
            }
            dgDetails.Enabled = true;
            blnBlockGrid = true;
        }
        public override void ReLoadData(int id)
		{
			db = atContext.CreateContext();
			entJournalEntryHdr = db.JournalEntryHDRs.Where(x => x.id == id).FirstOrDefault();
			if(entJournalEntryHdr != null)
			{
				txtJournalNo.Text = entJournalEntryHdr.VoucherNo;
				dtVoucherDate.Value = entJournalEntryHdr.VoucherDate.Value;
				cmbCurrency.SelectedValue = entJournalEntryHdr.FK_CurrencyHdrID.toInt32();
				txtExRate.Value2 = entJournalEntryHdr.ExRate.ToDecimal();
				txtRemarks.Text = entJournalEntryHdr.Remarks.ToString2();
				entJournalEntryDTLs = db.JournalEntryDTLs.Where(x => x.FK_JournalEntryHdrID == entJournalEntryHdr.id).OrderBy(x => x.SlNo).ToList();
				entOldJournalEntryDTLs = new List<JournalEntryDTL>(entJournalEntryDTLs);
				entJournalEntryAnalysisDTLs = db.JournalEntryAnalysisDTLs.Where(x => x.FK_JournalEntryHDRID == entJournalEntryHdr.id).ToList();
				entOldJournalEntryAnalysisDTLs = new List<JournalEntryAnalysisDTL>(entJournalEntryAnalysisDTLs);
				BindGrids();
				CalcTotals();

                if (entJournalEntryHdr.Cancelled.toBool())
                {
                    lblCancelledStatus.Text = MessageKeys.MsgCancelledVoucher;
                    lblCancelledStatus.Visible = true;
                    EditButton.Visible = SaveButton.Visible = false;
                }
                else
                {
                    lblCancelledStatus.Text = "";
                    lblCancelledStatus.Visible = false;
                    EditButton.Visible = SaveButton.Visible = true;
                }
			}
		}
        #endregion

        #region private Methods
        private void ApplyLoginUserSettings()
        {
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtJournalNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
        }
        private void GetSeqNo(string svno)
        {
            txtJournalNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.JournalEntry, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
            
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value2;
            foreach (JournalEntryDTL dtl in entJournalEntryDTLs)
            {
                if (dtl.FK_AccountID != 0)
            {
                    dtl.Debit = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Debit;
                    dtl.Credit = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate)) * dtl.Credit;
                }
            }
            CalcTotals();
            previousExRate = txtExRate.Value2;
        }
        public void fnComboPopulations()
        {
			
            entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            cmbCurrency.DataSource = entCurrencys;
            cmbCurrency.DisplayMember = "CurrencyName";
            cmbCurrency.ValueMember = "id";
        }
        private void initEntities()
        {

			entAccounts = db.AccountLedgers.Where(x => x.Status == 1 && (x.Visible ?? true) && (chkAllowCashAcc.Checked || x.FK_AccountGroupID != (int)ENAccountGroups.CashinHand)).OrderBy(x => x.LedgerName).ToList();
            entJournalEntryHdrs = db.JournalEntryHDRs.ToList();
            entJournalEntryDTLs = db.JournalEntryDTLs.Where("1 = 2").ToList();
            entOldJournalEntryDTLs = new List<JournalEntryDTL>(entJournalEntryDTLs);
            entJournalEntryDTLsView = new List<JournalEntryClass>();
			entJournalEntryAnalysisDTLs = new List<JournalEntryAnalysisDTL>();
			entOldJournalEntryAnalysisDTLs = new List<JournalEntryAnalysisDTL>();
			List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
			entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
			entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
            lblCancelledStatus.Visible = false;
            //SaveButton.Visible = EditButton.Visible = true;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
        }
        private void CalcTotals()
        {
            decimal dblTotalDebit = 0, dblTotalCredit = 0, dblTotalDifference = 0;
            int i = 1;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                drow.Cells[Col_slno.Name].Value = i;
                dblTotalDebit = dblTotalDebit + (drow.Cells[col_Debit.Name].Value == null ? 0 : drow.Cells[col_Debit.Name].Value.ToString().ToDecimal());
                dblTotalCredit = dblTotalCredit + (drow.Cells[col_Credit.Name].Value == null ? 0 : drow.Cells[col_Credit.Name].Value.ToString().ToDecimal());
                dblTotalDifference = dblTotalDebit - dblTotalCredit;
                i++;
            }
            lbltotdebit.Value = dblTotalDebit;
            lbltotcredit.Value = dblTotalCredit;
            lbltotDiff.Value = dblTotalDifference;
			RecalculateAnalysis();
        }
        private void BindGrids()
        {
            dgDetails.AutoGenerateColumns = false;
            Col_Account.DataSource = entAccounts;
            Col_Account.DisplayMember = "LedgerName";
            Col_Account.ValueMember = "id";
            bindJournalEntryDTL.DataSource = null;
            dgDetails.DataSource = null;
            bindJournalEntryDTL.DataSource = entJournalEntryDTLs;
            dgDetails.DataSource = bindJournalEntryDTL;
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
        }
        private void LoadSettings()
        {

            cmbCurrency.SelectedValue = iCurrencyID;
            NumberFormat=GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            txtExRate.Format = ANICommon.ExRateFormat;
            col_Debit.DefaultCellStyle.Format = NumberFormat;
            col_Credit.DefaultCellStyle.Format = NumberFormat;
            lblCurrency.Visible = lblExRate.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;
			blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInJournalEntry);
			btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lbltotdebit.Format = NumberFormat;
            lbltotcredit.Format = NumberFormat;
            lbltotDiff.Format = NumberFormat;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
        }
		private bool IsValidDtl(JournalEntryDTL dtl)
		{
			return dtl.FK_AccountID != 0 && ((dtl.Debit ?? 0) != 0 || (dtl.Credit ?? 0) != 0);
		}
		private VoucherHDR PostVoucher()
		{
			bool NewVoucher;
			VoucherHDR entVoucherHdr;

			if(NewRecord)
			{
				entVoucherHdr = new VoucherHDR();
				NewVoucher = true;
			}
			else
			{
				if(entJournalEntryHdr.FK_VoucherHDRID != null && entJournalEntryHdr.FK_VoucherHDRID != 0)
				{
					entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entJournalEntryHdr.FK_VoucherHDRID).SingleOrDefault();
					NewVoucher = false;
				}
				else
				{
					entVoucherHdr = new VoucherHDR();
					NewVoucher = true;
				}
			}
			aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
				, cmbCurrency.SelectedValue.ToInt32(), lbltotdebit.Value, txtJournalNo.Text, "JE");

			List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
			foreach(JournalEntryDTL dtl in entJournalEntryDTLs)
			{
				if(IsValidDtl(dtl))
				{
					if((dtl.Debit ?? 0) != 0)
					{
						aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID, "[" + MessageKeys.MsgJournalEntry + "]", txtExRate.Value2, dtl.Debit.ToDecimal(), 1,dtl.Comments,txtRemarks.Text);
					}
					if((dtl.Credit ?? 0) != 0)
					{
						aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID, "[" + MessageKeys.MsgJournalEntry + "]", txtExRate.Value2, dtl.Credit.ToDecimal(), -1,dtl.Comments,txtRemarks.Text);
					}
				}
			}
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entJournalEntryAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            aniHelper.PostVoucher(NewVoucher, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
			return entVoucherHdr;
		}
		private void RecalculateAnalysis()
		{
			if(lbltotdebit.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entJournalEntryAnalysisDTLs.Count == 0)
            {
                entJournalEntryAnalysisDTLs.Add(new JournalEntryAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lbltotdebit.Value
                });
                return;
            }
            foreach (JournalEntryAnalysisDTL dtl in entJournalEntryAnalysisDTLs)
			{
				dtl.Value = (lbltotdebit.Value * dtl.Percentage / 100).ToDecimal();
			}
		}
		private void EnableorDisableAllowCashAccountUsed()
		{
			List<int> cashAccIds = aniHelper.GetCashAccounts(db).Select(x => x.id).ToList();
			List<JournalEntryDTL> cashJournalDTLs = db.JournalEntryDTLs.Where(x => cashAccIds.Contains(x.FK_AccountID)).ToList();
			chkAllowCashAcc.Checked = cashJournalDTLs.Count > 0;
			chkAllowCashAcc.Enabled = !(cashJournalDTLs.Count > 0);
		}
        #endregion

        #region Form Events
        private void JournalEntryView_atInitialise()
        {
            entJournalEntryHdrs = db.JournalEntryHDRs.ToList();
            initEntities();
            fnComboPopulations();
            BindGrids();
            LoadDefaultSettings();
            LoadSettings();
            GetSeqNo("");
			dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            ShareButton.Visible = false;
        }
        private void JournalEntryView_atNewClick(object source)
        {
            initEntities();
            BindGrids();
            LoadDefaultSettings();
            LoadSettings();
			EnableorDisableAllowCashAccountUsed();
            lbltotdebit.Value = 0;
            lbltotcredit.Value = 0;
            lbltotDiff.Value = 0;
            blnBlockGrid = false;
            GetSeqNo("");
            ApplyLoginUserSettings();
            this.SelectNextControl(txtJournalNo, true, true, true, true);
            
        }
        private bool JournalEntryView_atValidate(object source)
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                errProvider.RightToLeft = true;
            }
            if (txtJournalNo.Text.Trim() == "" || txtJournalNo.Text == "0") { errProvider.SetError(txtJournalNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); return false; }
            if (entJournalEntryDTLs.ToList().Count <= 0) { errProvider.SetError(txtJournalNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); return false; }
            if (cmbCurrency.Text.Trim() == "") { errProvider.SetError(cmbCurrency, MessageKeys.MsgChooseCurrency.GetMsg()); return false; }
            if (txtExRate.Value2 == 0) {errProvider.SetError(txtExRate, MessageKeys.MsgExchangeRateMustBeSelected); return false;}
            //if (entJournalEntryDTLs.ToList().Count <= 0)
            //{
            //    dgDetails.CurrentRow.ErrorText = MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg();
            //    return false;
            //}
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                JournalEntryDTL journaldtl = (JournalEntryDTL)drow.DataBoundItem;
                if (journaldtl != null)
                {
                    drow.ErrorText = string.Empty;

                    //if ((journaldtl.Debit == 0) && (journaldtl.Credit == 0))
                    //{
                    //    drow.ErrorText = MessageKeys.MsgAtleastDebitorCreditMustBeEntered.GetMsg();
                    //    return false;
                    //}
                    if ((journaldtl.Debit == null || journaldtl.Debit.ToString().ToDecimal() == 0) && (journaldtl.Credit == null || journaldtl.Credit.ToString().ToDecimal() == 0))
                    {
                        dgDetails.CurrentRow.ErrorText = MessageKeys.MsgAtleastDebitOrCreditAmountShouldBeEntered.GetMsg();
                        return false;
                    }
                }
                if (lbltotDiff.Value != 0)
                {
                    dgDetails.CurrentRow.ErrorText = MessageKeys.MsgjournalEntryDifferenceIsNotZeroVoucherCannotBeSaved.GetMsg();
                    return false;
                }   
            }           
            return true;
        }
        private bool JournalEntryView_atSaveClick(object source, SaveClickEventArgs e)
        {
			try
			{
				if(NewRecord)
				{
					entJournalEntryHdr = new JournalEntryHDR();
					GetSeqNo(txtJournalNo.Text);
				}
				#region Saving Journal Entry Hdr Entity
				entJournalEntryHdr.ContextID = 75;
				entJournalEntryHdr.LocationID = GlobalFunctions.LoginLocationID;
				entJournalEntryHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entJournalEntryHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
				entJournalEntryHdr.VoucherNo = txtJournalNo.Text;
				entJournalEntryHdr.VoucherDate = dtVoucherDate.Value;
				entJournalEntryHdr.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToInt32();
				entJournalEntryHdr.ExRate = txtExRate.Value2;
				entJournalEntryHdr.Sanctioned = !blnSanctioningRequired;
				entJournalEntryHdr.Remarks = txtRemarks.Text;
                entJournalEntryHdr.Cancelled = false;
				if(!blnSanctioningRequired)
				{
					VoucherHDR voucherHdr = PostVoucher();
					entJournalEntryHdr.FK_VoucherHDRID = voucherHdr.id;
				}
				if(NewRecord)
				{
					db.JournalEntryHDRs.AddObject(entJournalEntryHdr);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entJournalEntryHdr, System.Data.EntityState.Modified);
				}
				#endregion
				#region Saving Journal Entry Dtls
				#region Removing Deleted Grid Items
				var a1 = entOldJournalEntryDTLs.Select(x => new { id = x.id });
				var a2 = entJournalEntryDTLs.Select(y => new { id = y.id });
				var deletedItems = a1.Except(a2);
				foreach(var deletedItem in deletedItems)
				{
					JournalEntryDTL delItem = entOldJournalEntryDTLs.Where(x => x.id == deletedItem.id).First();
					db.JournalEntryDTLs.DeleteObject(delItem);
					entJournalEntryDTLs.Remove(delItem);
				}
				#endregion
				#region Adding or Updating JournalEntryDTL
				foreach(JournalEntryDTL JournalEntryDtl in bindJournalEntryDTL.List)
				{
					if(IsValidDtl(JournalEntryDtl))
					{
						JournalEntryDtl.FK_JournalEntryHdrID = entJournalEntryHdr.id;
						JournalEntryDtl.ContextID = 75;
						JournalEntryDtl.LocationID = GlobalFunctions.LoginLocationID;
						JournalEntryDtl.LoginUserID = GlobalFunctions.LoginUserID;

						if(db.JournalEntryDTLs.Where(x => x.id == JournalEntryDtl.id).ToList().Count == 0)
						{
							db.JournalEntryDTLs.AddObject(JournalEntryDtl);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(JournalEntryDtl, System.Data.EntityState.Modified);
						}
					}
				}
				#endregion
				#endregion
				#region Saving Journal Entry Analysis Dtl
				#region Removing Grid Items of Analysis
				var an1 = entOldJournalEntryAnalysisDTLs.Select(x => new { id = x.id });
				var an2 = entJournalEntryAnalysisDTLs.Select(y => new { id = y.id });
				var andeletedItems = an1.Except(an2);
				foreach(var andeletedItem in andeletedItems)
				{
					JournalEntryAnalysisDTL andelItem = entOldJournalEntryAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
					db.JournalEntryAnalysisDTLs.DeleteObject(andelItem);
					entJournalEntryAnalysisDTLs.Remove(andelItem);
				}
				#endregion
				#region Adding or Updating of Analysis
				foreach(JournalEntryAnalysisDTL anlysisdtl in entJournalEntryAnalysisDTLs)
				{
					anlysisdtl.FK_JournalEntryHDRID = entJournalEntryHdr.id;
					anlysisdtl.ContextID = iContextID;
					anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
					anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
					if(db.JournalEntryAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
					{
						db.JournalEntryAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.JournalEntry, entJournalEntryHdr.id);
                }
                #endregion
                db.SaveChanges();
				JournalEntryView_atNewClick(source);
				entJournalEntryHdrs = db.JournalEntryHDRs.ToList();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
				return true;
			}
			catch(UpdateException updEx)
			{
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_JournalEntryVoucherNo"))
					{
						return JournalEntryView_atSaveClick(source, e);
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
        public void ViewToOLTP()
        {
            if (NewRecord)
            {
                entJournalEntryDTLs = new List<JournalEntryDTL>();
            }
            foreach (var dtl in entJournalEntryDTLsView)
            {
                JournalEntryDTL objd;
                if (NewRecord == false && entJournalEntryDTLs.Where(x => x.id == dtl.Id).ToList().Count > 0)
                {
                    objd = entJournalEntryDTLs.Where(x => x.id == dtl.Id).Single();
                    objd.id = dtl.Id;
                    objd.FK_AccountID = dtl.FK_AccountID.toInt32();
                    objd.Debit = dtl.Debit;
                    objd.Credit = dtl.Credit;
                    objd.Comments = dtl.Comments;
                    
                }
                else
                {
                    objd = new JournalEntryDTL();
                    objd.id = dtl.Id;
                    objd.FK_AccountID = dtl.FK_AccountID.toInt32();
                    objd.Debit = dtl.Debit;
                    objd.Credit = dtl.Credit;
                    objd.Comments = dtl.Comments;
                    
                    entJournalEntryDTLs.Add(objd);
                }



            }
        }
        public void OLTPToView()
        {
            entJournalEntryDTLsView = new List<JournalEntryClass>();
            foreach (var dtl in entJournalEntryDTLs)
            {
                JournalEntryClass objd = new JournalEntryClass();
                objd.Id = dtl.id;
                objd.FK_AccountID = dtl.FK_AccountID;
                objd.Debit = dtl.Debit;
                objd.Credit = dtl.Credit;
                //objd.Currency = db.CurrencyHDRs.ToList().Where(x => x.id == dtl.FK_CurrencyHdrID).First().Name;
                entJournalEntryDTLsView.Add(objd);
            }

        }
        private void JournalEntryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            var _JournalEntryHdr = entJournalEntryHdrs.Select(x => new { id = x.id, VoucherNo = x.VoucherNo, VoucherDate = x.VoucherDate.ToDateTime().ToShortDateString(), x.Remarks}).OrderByDescending(x => x.id);
            e.SearchEntityList = _JournalEntryHdr;
        }
        private bool JournalEntryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
				if(e.GetSelectedEntity() == null) { return false; }

                var _JournalEntryHdr = new { id = 0, VoucherNo = "", VoucherDate ="" , Remarks ="" };
				ReLoadData(e.GetSelectedEntity().Cast(_JournalEntryHdr).id);                
                return true;
            }
            catch (Exception) { return false; }
        }
        private bool JournalEntryView_atDelete(object source, DeleteClickEventArgs e)
        {
            if (GlobalFunctions.blnVoucherCancelling)
            {
                entJournalEntryHdr.Cancelled = true;
                aniHelper.DeleteVoucher(entJournalEntryHdr.FK_VoucherHDRID, ref db);
                db.ObjectStateManager.ChangeObjectState(entJournalEntryHdr, System.Data.EntityState.Modified);
                db.SaveChanges();
            }
            else
            {
                aniHelper.DeleteVoucher(entJournalEntryHdr.FK_VoucherHDRID, ref db);
                foreach (JournalEntryDTL cvDtl in entJournalEntryDTLs)
                {
                    db.DeleteObject(cvDtl);
                }
				foreach(JournalEntryAnalysisDTL journalEntryAnalysis in entJournalEntryAnalysisDTLs)
				{
					db.JournalEntryAnalysisDTLs.DeleteObject(journalEntryAnalysis);
				}
                db.DeleteObject(entJournalEntryHdr);
            }
            db.SaveChanges();
            JournalEntryView_atNewClick(source);
            entJournalEntryHdrs = db.JournalEntryHDRs.ToList();
            if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
            return true;
        }
		private void JournalEntryView_atAfterInitialise()
		{
			EnableorDisableAllowCashAccountUsed();
			LoadSettings();
			GetSeqNo("");
		}
		private void JournalEntryView_atAfterEditClick(object source, EditClickEventArgs e)
		{
            ApplyLoginUserSettings();
        }
		private bool JournalEntryView_atPrint(object source)
		{
			if(entJournalEntryHdr.id == 0)
			{
                atMessageBox.Show(MessageKeys.MsgSaveJournalEntryBeforePrint);
                return false;
			}
			PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
			printInvoice.PrintOut("Journal Entry", entJournalEntryHdr.id, 0, GlobalFunctions.blnPrintPreview);
			return true;
		}
		private bool JournalEntryView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entJournalEntryHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.JournalEntry, dtVoucherDate.Value, entJournalEntryHdr.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            blnBlockGrid = false;
            return true;
		}
		private void JournalEntryView_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.F5 && btnAnalysis.Visible)
			{
				btnAnalysis_Click(null, null);
			}
		}
        #endregion

        #region GridView Events
        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Debit.Name)
            {
                if (dgDetails.CurrentRow.Cells[col_Credit.Name].Value != null && dgDetails.CurrentRow.Cells[col_Credit.Name].Value.ToString().ToDecimal() != 0)
                {
                    e.Cancel = true;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Credit.Name)
            {
                if (dgDetails.CurrentRow.Cells[col_Debit.Name].Value != null && dgDetails.CurrentRow.Cells[col_Debit.Name].Value.ToString().ToDecimal() != 0)
                {
                    e.Cancel = true;
                }
            }
            if (blnBlockGrid) { e.Cancel = true; }
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                CalcTotals();
            }
            catch (Exception) { }
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            try
            {
                CalcTotals();
            }
            catch (Exception) { }
        }
        private void dgDetails_RowValidating(object sender, DataGridViewCellCancelEventArgs e)
        {
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                JournalEntryDTL journaldtl = (JournalEntryDTL)drow.DataBoundItem;
                if (journaldtl != null)
                {
                    drow.ErrorText = string.Empty;
                    if (Convert.ToString(drow.Cells[Col_Account.Name].Value) == string.Empty)
                    {
                        dgDetails.CurrentRow.ErrorText = MessageKeys.MsgAccountMustBeSelected.GetMsg();
                    }
                }
            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Debit.Name)
            {
                if (e.FormattedValue.ToString() != "" && e.FormattedValue.ToString().isNumeric() == false)
                {
                    dgDetails.CurrentRow.ErrorText = MessageKeys.MsgDebitMustBeNumeric.GetMsg();
                    e.Cancel = true;
                    return;
                }
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Credit.Name)
            {
                if (e.FormattedValue.ToString() != "" && e.FormattedValue.ToString().isNumeric() == false)
                {
                    dgDetails.CurrentRow.ErrorText = MessageKeys.MsgCreditMustBeNumeric.GetMsg();
                    e.Cancel = true;
                    return;
                }
            }
        }
        private void SetExRateFromCurrency(int _CurrencyID)
        {
            var CompanyCurrency = (from cmp in db.Companies
                                   join cur in db.CurrencyHDRs on cmp.FK_Currency equals cur.id
                                   select new { CurrencyName = cur.Name, CurrencyID = cur.id, ExRate = 1 }).FirstOrDefault();

            var ExchangeRate = (from cdtl in db.CurrencyDTLs
                                join cur in db.CurrencyHDRs on cdtl.FK_CurrencyHdrID equals cur.id
                                select new { CurrencyName = cur.Name, CurrencyID = cur.id, Exrate = cdtl.ExRate }).ToList().Where(x => x.CurrencyID == _CurrencyID).FirstOrDefault();

            if (CompanyCurrency != null)
            {
                txtExRate.Value2 = ExchangeRate.Exrate.ToDecimal();
            }
        }
        private void btnAddAccount_Click(object sender, EventArgs e)
        {
            atACC.ANI.Masters.ChartofAccountView frm = new atACC.ANI.Masters.ChartofAccountView(1);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentAccountLedger != null)
                {
                    entAccounts.Add(frm.CurrentAccountLedger);
                }
            }
        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
		private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			try
			{
				if(e.Control is DataGridViewComboBoxEditingControl)
				{
					DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
					GlobalFunctions.ApplyComboBoxStyle(cb);
				}
				else if(e.Control is DataGridViewTextBoxEditingControl)
				{
					textbox = (DataGridViewTextBoxEditingControl)e.Control;
					if(textbox != null)
					{
						textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
					}
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Process(ex);
			}
		}
		void textbox_KeyPress(object sender, KeyPressEventArgs e)
		{
			if(dgDetails.CurrentCell.OwningColumn.Name == col_Debit.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Credit.Name)
			{
				if(Char.IsDigit(e.KeyChar)) return;
				if(Char.IsControl(e.KeyChar)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
				if((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
				e.Handled = true;
			}
		}
        #endregion

		#region Control Events
		private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.ValueMember == "") { return; }
                if (cmbCurrency.SelectedValue == null) { return; }
                int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();

                CurrencyClass entCurrency = entCurrencys.Where(x => x.id == iCurrencyID).Single();
                Company company = db.Companies.Single();
                int _sourcecurrencyId = company.FK_Currency.toInt32();
                int _destinationCurrencyID = entCurrency.id;
                if (_sourcecurrencyId == _destinationCurrencyID)
                {
                    txtExRate.Enabled = false;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
                txtExRate.Value2 = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                previousExRate = txtExRate.Value2;
            }
            catch (Exception) { }
        }
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void txtExRate_Enter(object sender, EventArgs e)
        {
            previousExRate = txtExRate.Value2;
        }        
		private void btnAnalysis_Click(object sender, EventArgs e)
		{
			try
			{
				frmJournalEntryAnalysis frm = new frmJournalEntryAnalysis(entJournalEntryAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lbltotdebit.Value);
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
		private void chkAllowCashAcc_CheckedChanged(object sender, EventArgs e)
		{
			entAccounts = db.AccountLedgers.Where(x => (chkAllowCashAcc.Checked || x.FK_AccountGroupID != (int)ENAccountGroups.CashinHand)).OrderBy(x => x.LedgerName).ToList();
			Col_Account.DataSource = entAccounts;
		}
		#endregion
	}
}