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
    public partial class OpeningBalanceView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        List<AccountLedger> entAccounts;
        OpeningBalanceHDR entOpeningBalanceHdr;
        List<OpeningBalanceDTL> entOpeningBalanceDTLs;
        List<OpeningBalanceHDR> entOpeningBalanceHdrs;
        List<OpeningBalanceDTL> entOldOpeningBalanceDTLs;
        List<OpeningBalanceClass> entOpeningBalanceDTLsView;
		List<OpeningBalanceAnalysisDTL> entOpeningBalanceAnalysisDTLs;
		List<OpeningBalanceAnalysisDTL> entOldOpeningBalanceAnalysisDTLs;
		List<MasterType> entAnalysisTypes;
		List<MasterValue> entAnalysisValues;
        DataGridViewTextBoxEditingControl textbox;
        string NumberFormat;
		bool blnSanctioningRequired = false;
		ANIHelper aniHelper;
        private bool blnBlockGrid = false;
        #endregion

        #region Constructor
        public OpeningBalanceView()
        {
            
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
			aniHelper = new ANIHelper();
            InitializeComponent();
            iContextID = (int) EnContextID.ANI_OpeningBalance;
            dgDetails.sGridID = "4F29B49C-1A79-474C-861C-87A5E7578404";
        }
        #endregion

        #region private Methods
        private void ApplyLoginUserSettings()
        {
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
        }
        private void initEntities()
        {
            entAccounts = db.AccountLedgers.Where(x=> x.Status == 1 && (x.Visible ?? true)).OrderBy(x=>x.LedgerName).ToList();
            entOpeningBalanceHdrs = db.OpeningBalanceHDRs.ToList();
            entOpeningBalanceDTLs = db.OpeningBalanceDTLs.Where("1 = 2").ToList();
            entOldOpeningBalanceDTLs = new List<OpeningBalanceDTL>(entOpeningBalanceDTLs);
            entOpeningBalanceDTLsView = new List<OpeningBalanceClass>();
			entOpeningBalanceAnalysisDTLs = new List<OpeningBalanceAnalysisDTL>();
			entOldOpeningBalanceAnalysisDTLs = new List<OpeningBalanceAnalysisDTL>();
			List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
			entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
			entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            //SaveButton.Visible = EditButton.Visible = true;
            lblCancelledStatus.Visible = false;
        }
        private void CalcTotals()
        {
            decimal dblTotalDebit = 0, dblTotalCredit = 0;
            int i = 1;
            foreach (DataGridViewRow drow in dgDetails.Rows)
            {
                drow.Cells[col_slno.Name].Value = i;
                dblTotalDebit = dblTotalDebit + (drow.Cells[col_Debit.Name].Value == null ? 0 : drow.Cells[col_Debit.Name].Value.ToString().ToDecimal());
                dblTotalCredit = dblTotalCredit + (drow.Cells[col_Credit.Name].Value == null ? 0 : drow.Cells[col_Credit.Name].Value.ToString().ToDecimal());
                i++;
            }
            lbltotdebit.Value = dblTotalDebit;
            lbltotcredit.Value = dblTotalCredit;
			RecalculateAnalysis();
        }
        
        private void BindGrids()
        {
            dgDetails.AutoGenerateColumns = false;
            col_Account.DataSource = entAccounts;
            col_Account.DisplayMember = "LedgerName";
            col_Account.ValueMember = "id";
            bindOpeningBalanceDTL.DataSource = entOpeningBalanceDTLsView;
            dgDetails.DataSource = bindOpeningBalanceDTL;
        }
        private void GetSeqNo(string svno)
        {
            txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.OpeningBalance, 0, 0, svno, GlobalFunctions.CurrentFiscalPeriodID);
        }
        private void fnLoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            col_Debit.DefaultCellStyle.Format = NumberFormat;
            col_Credit.DefaultCellStyle.Format = NumberFormat;
            col_ExRate.DefaultCellStyle.Format = NumberFormat;
            col_ExRate.Visible = GlobalFunctions.blnMultiCurrency;
            col_Currency.Visible = GlobalFunctions.blnMultiCurrency;
			blnSanctioningRequired = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInOpeningBalance);
			btnAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
            lbltotdebit.Format = NumberFormat;
            lbltotcredit.Format = NumberFormat;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = "Cancel"; }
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
				if(entOpeningBalanceHdr.FK_VoucherHDRID != null && entOpeningBalanceHdr.FK_VoucherHDRID != 0)
				{
					entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entOpeningBalanceHdr.FK_VoucherHDRID).SingleOrDefault();
					NewVoucher = false;
				}
				else
				{
					entVoucherHdr = new VoucherHDR();
					NewVoucher = true;
				}
			}
			aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
				, aniHelper.GetCompanyCurrency(), 0, txtVoucherNo.Text, "JP");

			List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
			foreach(OpeningBalanceDTL dtl in entOpeningBalanceDTLs)
			{
				if(IsValidDtl(dtl))
				{
					if((dtl.Debit ?? 0) != 0)
					{
						aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID.toInt32(), "[" + MessageKeys.MsgOpeningBalance + "]", dtl.ExRate.Value, dtl.Debit.ToDecimal(), 1,dtl.Comments,"");
					}
					if((dtl.Credit ?? 0) != 0)
					{
						aniHelper.AddVoucherDtl(entVoucherDtls, 0, dtl.FK_AccountID.toInt32(), "[" + MessageKeys.MsgOpeningBalance + "]", dtl.ExRate.Value, dtl.Credit.ToDecimal(), -1,dtl.Comments,"");
					}
				}
			}
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            entAnalysisDTL = entOpeningBalanceAnalysisDTLs.Select(x => new AnalysisDTL
            {
                AnalysisType=x.FK_MTAnalysisType,
                AnalysisValue=x.FK_MVAnalysisValue,
                Percentage=x.Percentage,
                Value=x.Value
            }).ToList();
            aniHelper.PostVoucher(NewVoucher, entVoucherHdr, entVoucherDtls, ref db, true, entAnalysisDTL);
			return entVoucherHdr;
		}
		private bool IsValidDtl(OpeningBalanceDTL dtl)
		{
			return dtl.FK_AccountID != null && ((dtl.Debit ?? 0) != 0 || (dtl.Credit ?? 0) != 0);
		}
		private void RecalculateAnalysis()
		{
			if(lbltotdebit.Value <= 0) { return; }
            if (GlobalFunctions.iLoginBranchAnalysisValue > 0 && entOpeningBalanceAnalysisDTLs.Count == 0)
            {
                entOpeningBalanceAnalysisDTLs.Add(new OpeningBalanceAnalysisDTL
                {
                    FK_MTAnalysisType = GlobalFunctions.iLoginBranchAnalysisType,
                    FK_MVAnalysisValue = GlobalFunctions.iLoginBranchAnalysisValue,
                    Percentage = 100,
                    Value = lbltotdebit.Value
                });
                return;
            }
            foreach (OpeningBalanceAnalysisDTL dtl in entOpeningBalanceAnalysisDTLs)
			{
				dtl.Value = (lbltotdebit.Value * dtl.Percentage / 100).ToDecimal();
			}
		}
        #endregion

		#region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.OpeningBalanceHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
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
            int _id = db.OpeningBalanceHDRs.Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Select(x => x.id).FirstOrDefault();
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
            if (entOpeningBalanceHdr.Cancelled.toBool())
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
			entOpeningBalanceHdr = db.OpeningBalanceHDRs.Where(x => x.id == id).FirstOrDefault();
			if(entOpeningBalanceHdr != null)
			{
				txtVoucherNo.Text = entOpeningBalanceHdr.VoucherNo;
				dtVoucherDate.Value = entOpeningBalanceHdr.VoucherDate.Value;
				entOpeningBalanceDTLs = db.OpeningBalanceDTLs.Where(x => x.FK_OpeningBalanceHDRID == entOpeningBalanceHdr.id).OrderBy(x => x.SlNo).ToList();
				entOldOpeningBalanceDTLs = new List<OpeningBalanceDTL>(entOpeningBalanceDTLs);
				entOpeningBalanceAnalysisDTLs = db.OpeningBalanceAnalysisDTLs.Where(x => x.FK_OpeningBalanceHDRID == entOpeningBalanceHdr.id).ToList();
				entOldOpeningBalanceAnalysisDTLs = new List<OpeningBalanceAnalysisDTL>(entOpeningBalanceAnalysisDTLs);
				OLTPToView();
				BindGrids();
				CalcTotals();
                if (entOpeningBalanceHdr.Cancelled.toBool())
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

        #region FormEvents
        private void OpeningBalanceView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            ApplyLoginUserSettings();
        }
        private void OpeningBalanceView_Load(object sender, EventArgs e)
        {

        }
        private void OpeningBalanceView_atInitialise()
        {
            initEntities();
            BindGrids();
            fnLoadSettings();
            GetSeqNo("");
			dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
			this.SelectNextControl(txtVoucherNo, true, true, true, true);
            ShareButton.Visible = false;
        }
        private void OpeningBalanceView_atNewClick(object source)
        {
            initEntities();
            BindGrids();
            lbltotdebit.Value = 0;
            lbltotcredit.Value = 0;
            GetSeqNo("");
            this.SelectNextControl(txtVoucherNo, true, true, true, true);
            if (dgDetails.Rows.Count > 0)
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Account.Name];
                dgDetails.Focus();
            }
            //SaveButton.Visible = EditButton.Visible = true;
            ApplyLoginUserSettings();
            blnBlockGrid = false;
        }
        private bool OpeningBalanceView_atValidate(object source)
        {
            if (txtVoucherNo.Text == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected.GetMsg()); return false; }
            if (entOpeningBalanceDTLsView.ToList().Count <= 0) { errProvider.SetError(txtVoucherNo, MessageKeys.MsgAtleastOneRowMustBeEntered.GetMsg()); return false; }
            if (NewRecord)
            {
                foreach (OpeningBalanceClass obj in entOpeningBalanceDTLsView)
                {
                    var openingDtls = db.OpeningBalanceDTLs.ToList()
                        .Where(X=>X.LocationID==GlobalFunctions.LoginLocationID)
                        .Join(db.AccountLedgers.ToList(), x => x.FK_AccountID, y => y.id
                        , (openingbalance,account) => new {id=openingbalance.FK_AccountID,AccountName=account.LedgerName }).ToList();
                        
                    if (openingDtls.Where(x => x.id== obj.FK_AccountID).ToList().Count > 0)
                    {
                         var openingDtl = openingDtls.Where(x => x.id == obj.FK_AccountID).FirstOrDefault();
                         dgDetails.CurrentRow.ErrorText = MessageKeys.MsgOpeningBalanceOf.GetMsg() + " " + openingDtl.AccountName + MessageKeys.MsgAlreadyExist.GetMsg();
                        return false;
                    }
                }
            }
            foreach (OpeningBalanceClass obj in entOpeningBalanceDTLsView)
            {
                if (obj.FK_AccountID != null)
                {
                    if ((obj.Debit == null || obj.Debit.ToString().ToDecimal() == 0) && (obj.Credit == null || obj.Credit.ToString().ToDecimal() == 0))
                    {
                        dgDetails.CurrentRow.ErrorText = MessageKeys.MsgAtleastDebitOrCreditAmountShouldBeEntered.GetMsg();
                        return false;
                    }
                    var openingbalanceGroup = from grp in
                                                  (from opb in entOpeningBalanceDTLsView
                                                   join acc in db.AccountLedgers.ToList() on opb.FK_AccountID equals acc.id
                                                   select new { AccountID = opb.FK_AccountID, AccountName = acc.LedgerName }).ToList()
                                              group grp by grp.AccountID
                                                 ;
                    foreach (var group in openingbalanceGroup)
                    {
                        if (group.Count() > 1)
                        {
                            dgDetails.CurrentRow.ErrorText = MessageKeys.MsgOpeningBalanceOf.GetMsg() + " " + group.First().AccountName + " " + MessageKeys.MsgAlreadyExist.GetMsg();
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        private bool OpeningBalanceView_atSaveClick(object source, SaveClickEventArgs e)
        {
			try
			{
				ViewToOLTP();
				if(NewRecord)
				{
					entOpeningBalanceHdr = new OpeningBalanceHDR();
					GetSeqNo(txtVoucherNo.Text);
				}
				#region Saving Opening Balance Hdr Entity
				entOpeningBalanceHdr.ContextID = iContextID;

				entOpeningBalanceHdr.ContextID = iContextID;
				entOpeningBalanceHdr.LocationID = GlobalFunctions.LoginLocationID;
				entOpeningBalanceHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entOpeningBalanceHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
				entOpeningBalanceHdr.VoucherNo = txtVoucherNo.Text;
				entOpeningBalanceHdr.VoucherDate = dtVoucherDate.Value;
				entOpeningBalanceHdr.Sanctioned = !blnSanctioningRequired;
                entOpeningBalanceHdr.Cancelled = false;
				if(!blnSanctioningRequired)
				{
					VoucherHDR voucherHdr = PostVoucher();
					entOpeningBalanceHdr.FK_VoucherHDRID = voucherHdr.id;
				}
				if(NewRecord)
				{
					db.OpeningBalanceHDRs.AddObject(entOpeningBalanceHdr);
				}
				else
				{
					db.ObjectStateManager.ChangeObjectState(entOpeningBalanceHdr, System.Data.EntityState.Modified);
				}
				#endregion
				#region Saving Opening Balance DTL
				#region Removing Deleted Grid Items
				var a1 = entOldOpeningBalanceDTLs.Select(x => new { id = x.id });
				var a2 = entOpeningBalanceDTLsView.Select(y => new { id = y.Id });
				var deletedItems = a1.Except(a2);
				//List<OpeningBalanceDTL> entDeletedOpeningBalanceDtls = entOldOpeningBalanceDTLs.Where(c => !entOpeningBalanceDTLsView.Select(b => b.id).Contains(c.id)).ToList();
				foreach(var deletedItem in deletedItems)
				{
					OpeningBalanceDTL delItem = entOldOpeningBalanceDTLs.Where(x => x.id == deletedItem.id).First();
					db.OpeningBalanceDTLs.DeleteObject(delItem);
					entOpeningBalanceDTLs.Remove(delItem);
				}
				#endregion
				#region Adding or Updating OpeningBalanceDTL
				foreach(OpeningBalanceDTL openingBalanceDtl in entOpeningBalanceDTLs)
				{
					if(IsValidDtl(openingBalanceDtl))
					{
						openingBalanceDtl.FK_OpeningBalanceHDRID = entOpeningBalanceHdr.id;
						openingBalanceDtl.ContextID = iContextID;
						openingBalanceDtl.LocationID = GlobalFunctions.LoginLocationID;
						openingBalanceDtl.LoginUserID = GlobalFunctions.LoginUserID;

						if(db.OpeningBalanceDTLs.Where(x => x.id == openingBalanceDtl.id).ToList().Count == 0)
						{
							db.OpeningBalanceDTLs.AddObject(openingBalanceDtl);
						}
						else
						{
							db.ObjectStateManager.ChangeObjectState(openingBalanceDtl, System.Data.EntityState.Modified);
						}
					}
				}
				#endregion
				#endregion
				#region Saving Opening Balance Analysis
				#region Removing Grid Items of Analysis
				var an1 = entOldOpeningBalanceAnalysisDTLs.Select(x => new { id = x.id });
				var an2 = entOpeningBalanceAnalysisDTLs.Select(y => new { id = y.id });
				var andeletedItems = an1.Except(an2);
				foreach(var andeletedItem in andeletedItems)
				{
					OpeningBalanceAnalysisDTL andelItem = entOldOpeningBalanceAnalysisDTLs.Where(x => x.id == andeletedItem.id).First();
					db.OpeningBalanceAnalysisDTLs.DeleteObject(andelItem);
					entOpeningBalanceAnalysisDTLs.Remove(andelItem);
				}
				#endregion
				#region Adding or Updating of Analysis
				foreach(OpeningBalanceAnalysisDTL anlysisdtl in entOpeningBalanceAnalysisDTLs)
				{
					anlysisdtl.FK_OpeningBalanceHDRID = entOpeningBalanceHdr.id;
					anlysisdtl.ContextID = iContextID;
					anlysisdtl.LocationID = GlobalFunctions.LoginLocationID;
					anlysisdtl.LoginUserID = GlobalFunctions.LoginUserID;
					if(db.OpeningBalanceAnalysisDTLs.Where(x => x.id == anlysisdtl.id).ToList().Count == 0)
					{
						db.OpeningBalanceAnalysisDTLs.AddObject(anlysisdtl);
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
                    aniHelper.UpdateEditUnlock(db, ENMVMTTransactionType.OpeningBalance, entOpeningBalanceHdr.id);
                }
                #endregion
                db.SaveChanges();
				OpeningBalanceView_atNewClick(source);
                entOpeningBalanceHdrs = db.OpeningBalanceHDRs.ToList(); 
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
			}
			catch(UpdateException updEx)
			{
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_OpeningBalanceVoucherNo"))
					{
						return OpeningBalanceView_atSaveClick(source, e);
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
                entOpeningBalanceDTLs = new List<OpeningBalanceDTL>();
            }
            int i = -1;
            foreach (var dtl in entOpeningBalanceDTLsView)
            {
                OpeningBalanceDTL objd;
                if (NewRecord==false && entOpeningBalanceDTLs.Where(x => x.id == dtl.Id).ToList().Count > 0)
                {
                    objd = entOpeningBalanceDTLs.Where(x => x.id == dtl.Id).Single();
                    objd.id = dtl.Id;
                    objd.FK_AccountID = dtl.FK_AccountID;
                    objd.Debit = dtl.Debit;
                    objd.Credit = dtl.Credit;
                    objd.Comments = dtl.Comments;
                    objd.FK_CurrencyHdrID = dtl.FK_CurrencyID;
                    objd.ExRate = dtl.ExRate;
                }
                else
                {
                    objd = new OpeningBalanceDTL();
                    objd.id = i;
                    objd.FK_AccountID = dtl.FK_AccountID;
                    objd.Debit = dtl.Debit;
                    objd.Credit = dtl.Credit;
                    objd.Comments = dtl.Comments;
                    objd.FK_CurrencyHdrID = dtl.FK_CurrencyID;
                    objd.ExRate = dtl.ExRate;
                    entOpeningBalanceDTLs.Add(objd);
                    i--;
                }
                
               

            }
        }
        public void OLTPToView()
        {
            entOpeningBalanceDTLsView = new List<OpeningBalanceClass>();
            foreach (var dtl in entOpeningBalanceDTLs)
            {
                OpeningBalanceClass objd = new OpeningBalanceClass();
                objd.Id = dtl.id;
                objd.FK_AccountID = dtl.FK_AccountID;
                objd.Debit = dtl.Debit;
                objd.Credit = dtl.Credit;
                objd.Comments = dtl.Comments;
                objd.Currency = db.CurrencyHDRs.ToList().Where(x => x.id == dtl.FK_CurrencyHdrID).First().Name;
                objd.FK_CurrencyID = dtl.FK_CurrencyHdrID;
                objd.ExRate = dtl.ExRate;
                entOpeningBalanceDTLsView.Add(objd);
            }

        }
        private void OpeningBalanceView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            var _openingBalanceHdr = entOpeningBalanceHdrs.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).Select(x => new { id = x.id, VoucherNo = x.VoucherNo }).OrderByDescending(x => x.id);
            e.SearchEntityList = _openingBalanceHdr;
        }
        private bool OpeningBalanceView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
				if(e.GetSelectedEntity() == null) { return false; }

                var _openingBalanceHdr = new { id = 0, VoucherNo = "" };
				ReLoadData(e.GetSelectedEntity().Cast(_openingBalanceHdr).id);
                return true;
            }
            catch (Exception) { return false; }
        }
        private bool OpeningBalanceView_atDelete(object source, DeleteClickEventArgs e)
        {
            ViewToOLTP();
            if (GlobalFunctions.blnVoucherCancelling)
            {
                entOpeningBalanceHdr.Cancelled = true;
                aniHelper.DeleteVoucher(entOpeningBalanceHdr.FK_VoucherHDRID, ref db);
                db.ObjectStateManager.ChangeObjectState(entOpeningBalanceHdr, System.Data.EntityState.Modified);
                db.SaveChanges();
            }
            else
            {
                aniHelper.DeleteVoucher(entOpeningBalanceHdr.FK_VoucherHDRID, ref db);
                foreach (OpeningBalanceDTL cvDtl in entOpeningBalanceDTLs)
                {
                    db.DeleteObject(cvDtl);
                }
				foreach(OpeningBalanceAnalysisDTL OpeningBalanceAnalysis in entOpeningBalanceAnalysisDTLs)
				{
					db.OpeningBalanceAnalysisDTLs.DeleteObject(OpeningBalanceAnalysis);
				}
                db.DeleteObject(entOpeningBalanceHdr);
                db.SaveChanges();
            }
            OpeningBalanceView_atNewClick(source);
            entOpeningBalanceHdrs = db.OpeningBalanceHDRs.ToList();
            if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
            return true;
        }
        private void OpeningBalanceView_atAfterInitialise()
        {
            GetSeqNo("");
        }
		private bool OpeningBalanceView_atPrint(object source)
		{
			if(entOpeningBalanceHdr.id == 0)
			{
				atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint );
                return false;
			}
			PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
			printInvoice.PrintOut("Opening Balance", entOpeningBalanceHdr.id, 0, GlobalFunctions.blnPrintPreview);
			return true;
		}
		private bool OpeningBalanceView_atEditClick(object source, EditClickEventArgs e)
		{
            if (entOpeningBalanceHdr.LocationID != GlobalFunctions.LoginLocationID)
            {
                atMessageBox.Show("You can't edit transactions of other branch!");
                return false;
            }
            if (aniHelper.IsEditLocked(ENMVMTTransactionType.OpeningBalance, dtVoucherDate.Value, entOpeningBalanceHdr.id))
			{
				atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
				return false;
			}
            blnBlockGrid = false;
            return true;
		}
		private void OpeningBalanceView_KeyDown(object sender, KeyEventArgs e)
		{
			if(e.KeyCode == Keys.F5 && btnAnalysis.Visible)
			{
				btnAnalysis_Click(null, null);
			}
		}
        private void OpeningBalanceView_Shown(object sender, EventArgs e)
        {
            if (dgDetails.Rows.Count > 0)
            {
                dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Account.Name];
                dgDetails.Focus();
            }

        }
        #endregion
        
        #region GridView Events
        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex == -1) { return; }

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
                
            }
            catch (Exception)
            {

            }
        }
        private void dgDetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1) { return; }
                dgDetails.EndEdit();
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Debit.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Credit.Name)
                {
                    int _AccID = dgDetails.CurrentRow.Cells[col_Account.Name].Value.ToString().ToInt32();
                    SelectCurrencyFromAccount(_AccID);
                    CalcTotals();
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
                {
                    
                }
            }
            catch (Exception)
            {

            }
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            try
            { if (e.RowIndex == -1) { return; }
                CalcTotals();
            }
            catch (Exception) { }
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
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Account.Name)
            {
                
            }
            if (dgDetails.CurrentRow != null) { dgDetails.CurrentRow.ErrorText = string.Empty; }
        }
        private void SelectCurrencyFromAccount(int _AccountID)
        {
            OpeningBalanceClass opdtlsView = (OpeningBalanceClass)dgDetails.CurrentRow.DataBoundItem;
            var accountCurrency = (from cur in db.CurrencyHDRs
                                   join acc in db.AccountLedgers on cur.id equals acc.FK_CurrencyHDRID
                                   select new { AccountID = acc.id,CurrencyID=cur.id, CurrencyName = cur.Name, ExRate = acc.ExRate }).ToList().Where(x => x.AccountID == _AccountID).FirstOrDefault();


            if (accountCurrency != null)
            {
                opdtlsView.Currency = accountCurrency.CurrencyName;
                opdtlsView.ExRate=accountCurrency.ExRate;
                opdtlsView.FK_CurrencyID = accountCurrency.CurrencyID;
            }
            else
            {
                var companyCurrency = (from cmp in db.Companies
                                       join cur in db.CurrencyHDRs
                                       on cmp.FK_Currency equals cur.id
                                       select new { CurrencyName = cur.Name,CurrencyID=cur.id, ExRate = 1 }).FirstOrDefault();

                if (companyCurrency != null)
                {
                    opdtlsView.Currency = companyCurrency.CurrencyName;
                    opdtlsView.ExRate = "1".ToDecimal();
                    opdtlsView.FK_CurrencyID = companyCurrency.CurrencyID;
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
				if(e.Control is DataGridViewTextBoxEditingControl)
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

		#region Control Evets
		private void btnAddAccount_Click(object sender, EventArgs e)
		{
			atACC.ANI.Masters.ChartofAccountView frm = new atACC.ANI.Masters.ChartofAccountView(1);
			frm.EditButton.Enabled = false;
			frm.NewButton.Enabled = false;
			frm.DeleteButton.Enabled = false;
			frm.SearchButton.Enabled = false;

			if(frm.ShowDialog() == DialogResult.OK)
			{
				if(frm.CurrentAccountLedger != null)
				{
					entAccounts.Add(frm.CurrentAccountLedger);
				}
			}
		}
		private void btnAnalysis_Click(object sender, EventArgs e)
		{
			try
			{
				frmOpeningBalanceAnalysis frm = new frmOpeningBalanceAnalysis(entOpeningBalanceAnalysisDTLs, entAnalysisTypes, entAnalysisValues, NumberFormat, lbltotdebit.Value);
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


        #endregion

        
    }
}
#region Pending Works
// Account Posting
#endregion