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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using System.Data.SqlClient;
using atACCFramework.ReportBases;
namespace atACC.ANI.Transactions
{
    public partial class BankReconciliationView : FormBase
    {
        #region Constructor
        public BankReconciliationView()
        {
            InitializeComponent();
            dgVouchers.sGridID = "E99CAB9A-5843-4EC1-B9DE-0CDE3C65FEBA";
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            anihelper = new ANIHelper();
            iContextID =(int)EnContextID.ANI_BankReceiptView;
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        List<Bank> entBanks;
        int iContextID;
        List<AccountLedger> entParties;
        List<MasterValue> entInstrumentStatuses;
        List<MasterValue> entInstrumentStatusesCopy;
        List<BankReconciliationDTL> entReconciliationDtls;
        CommonLibClasses objLib;
        ANIHelper anihelper;
        string NumberFormat;
        #endregion

        #region Private Methods
        private void fnPopulateEntities()
        {
            entReconciliationDtls = new List<BankReconciliationDTL>();
            entParties = anihelper.GetPartyorSuppierEntity(db);

            entBanks = db.Banks
                .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .OrderBy(x=>x.Name).ToList();
            entInstrumentStatuses = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentStatus
                ) // && x.id != (int)ENMVInstrumentStatus.None
                .OrderBy(x => x.Name).ToList();
            entInstrumentStatusesCopy = new List<MasterValue>(entInstrumentStatuses);
        }
        private void fnPopulateCombos()
        {
            objLib.fnFillCombo(ref cmbBank, entBanks, "Name", "id");
            objLib.fnFillCombo(ref cmbParty, entParties, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbStatus, entInstrumentStatuses, "Name", "id");
            colStatus.DisplayMember = "Name";
            colStatus.ValueMember = "id";
            colStatus.DataSource = entInstrumentStatusesCopy;

        }
        private BankReconciliationDTL getCurrent()
        {
            try
            {
                if (dgVouchers.CurrentRow != null)
                {
                    BankReconciliationDTL bankReconciliationDTL = (BankReconciliationDTL)dgVouchers.CurrentRow.DataBoundItem;
                    return bankReconciliationDTL;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void EnableOtherTrans()
        {
            chkOtherTransaction.Enabled = chkAllParty.Checked && chkAll.Checked && radAll.Checked;
        }
        private void fnShowReconciliation()
        {
            db = atContext.CreateContext();
            if (cmbBank.SelectedValue == null)
            {
                errPvdr.SetError(cmbBank, MessageKeys.MsgBankMustBeSelected);
                return;
            }
            if(!chkAllParty.Checked && cmbParty.SelectedValue==null)
            {
                errPvdr.SetError(cmbParty, MessageKeys.MsgPartyOrSupplier + MessageKeys.MsgMustbeSelected);
                return;
            }
            if(!chkAll.Checked && cmbStatus.SelectedValue==null)
            {
                    errPvdr.SetError(cmbParty, MessageKeys.MsgStatusMustBeSelected);
                    return;
            }
            int iCurrentMode;
            if(radAll.Checked)
            {
                iCurrentMode = 0;
            }
            else if(radReceipts.Checked)
            {
                iCurrentMode =(int)ENMVMTVoucherMode.Receipt;
            }
            else
            {
                iCurrentMode = (int)ENMVMTVoucherMode.Payment;
            }
            Bank bank = entBanks.Where(x=>x.id==cmbBank.SelectedValue.ToInt32()).SingleOrDefault();
            int iCurrentStatus =chkAll.Checked?0:cmbStatus.SelectedValue.ToInt32();
            int iBankAccountID=bank.FK_AccountID.ToInt32();
            int iPartyAccountID =chkAllParty.Checked?0:cmbParty.SelectedValue.ToInt32();
            DateTime FromDate, ToDate;
            FromDate = dtFrom.Value.Date;
            ToDate = dtTo.Value.Date;
            
            entReconciliationDtls = new List<BankReconciliationDTL>();
            entReconciliationDtls = (from hdr in db.BankVoucherHDRs
                      join dtl in db.BankVoucherDTLs on hdr.id equals dtl.FK_BankVoucherHDRID
                      join partyAcc in db.AccountLedgers on dtl.FK_AccountID equals partyAcc.id
                      where hdr.FK_BankAccountID == iBankAccountID
                      && !(hdr.Cancelled ?? false)
                      && (iCurrentMode==0?true:hdr.FK_MVMode == iCurrentMode)
                      && (iPartyAccountID==0?true:dtl.FK_AccountID == iPartyAccountID)
                     && ( //skip from date filter for not cleared
                        radTransactionDate.Checked ? ((EntityFunctions.TruncateTime(hdr.VoucherDate) >= FromDate || iCurrentStatus == 0 && (dtl.InstrumentStatus == (int)ENMVInstrumentStatus.Submitted || dtl.InstrumentStatus == (int)ENMVInstrumentStatus.None))
                                                      && EntityFunctions.TruncateTime(hdr.VoucherDate) <= ToDate)
                                                      : ((EntityFunctions.TruncateTime(dtl.InstrumentDate) >= FromDate || iCurrentStatus == 0 && (dtl.InstrumentStatus == (int)ENMVInstrumentStatus.Submitted || dtl.InstrumentStatus == (int)ENMVInstrumentStatus.None)) 
                                                      && EntityFunctions.TruncateTime(dtl.InstrumentDate) <= ToDate))
                      && (iCurrentStatus==0?true:dtl.InstrumentStatus==iCurrentStatus)
                      
                      //&& (dtl.InstrumentStatus!=(int)ENMVInstrumentStatus.None)
                     // && (dtl.FK_MVInstrumentType==(int)ENMVInstrumentType.Cheque)
                      select new BankReconciliationDTL
                      {
                          Id = dtl.id,
                          ChequeNo = dtl.InstrumentNo,
                          PartyName=partyAcc.LedgerName,
                          Chequedate = dtl.InstrumentDate,
                          ClearingDate=dtl.ClearingDate,
                          BouncedDate=dtl.BouncedDate,
                          DcmAmount = dtl.NetAmount * (iCurrentMode == 0 && hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment ? -1 : 1),
                          Istatus = dtl.InstrumentStatus,
                          IPreviousStatus = dtl.InstrumentStatus,
                          Voucherno = hdr.VoucherNo,
                          Vouchertype = hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt ? "Bank Receipt" : "Bank Payment",
                          SubmittedDate=dtl.SubmittedDate==null?DateTime.Now:dtl.SubmittedDate,
                          isPOSPayment = false,
                          isOtherTransaction = false,
                          FK_MVInstrumentTypeID=dtl.FK_MVInstrumentType,
                          VoucherDate = hdr.VoucherDate
                      }).ToList();
            if (chkOtherTransaction.Checked)
            {
                var posCC = (from dtl in db.VoucherDTLs
                             join hdr in db.VoucherHDRs on dtl.FK_VoucherHDRID equals hdr.id
                             where dtl.FK_AccountID == iBankAccountID
                             && hdr.TransactionType != "BR" && hdr.TransactionType != "BP"
                             && hdr.TransactionType != "BRB"
                         && 
                         (EntityFunctions.TruncateTime(hdr.VoucherDate) >= FromDate || (iCurrentStatus == 0 && dtl.InstrumentStatus == (int)ENMVInstrumentStatus.Submitted))
                                                          && EntityFunctions.TruncateTime(hdr.VoucherDate) <= ToDate
                        && (iCurrentStatus == 0 || (dtl.InstrumentStatus ??
                                    (GlobalFunctions.blnInstrumentStatusForOtherBankTransactions ?
                                        (int)ENMVInstrumentStatus.Submitted :
                                        (int)ENMVInstrumentStatus.Cleared)
                                    ) == iCurrentStatus)
                             select new BankReconciliationDTL
                             {
                                 Id = dtl.id,
                                 ChequeNo = "",
                                 PartyName = dtl.Narration,
                                 Chequedate = hdr.VoucherDate,
                                 ClearingDate = dtl.ClearingDate,
                                 BouncedDate = null,
                                 DcmAmount = dtl.HomeCurrencyAmount,
                                 Istatus = dtl.InstrumentStatus ?? 
                                    (GlobalFunctions.blnInstrumentStatusForOtherBankTransactions ?
                                        (int)ENMVInstrumentStatus.Submitted : 
                                        (int)ENMVInstrumentStatus.Cleared
                                    ),
                                 IPreviousStatus = null,
                                 Voucherno = hdr.ReferenceNumber,
                                 Vouchertype = hdr.TransactionType,
                                 SubmittedDate = hdr.VoucherDate,
                                 FK_MVInstrumentTypeID = null,
                                 isPOSPayment = true,
                                 isOtherTransaction = true,
                                 VoucherDate = hdr.VoucherDate
                             }).ToList();
                List<MasterValue> transTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterType.TransactionType).ToList();
                foreach (BankReconciliationDTL dtl in posCC)
                {
                    int iTransType = (int)anihelper.GetTransactionTypeFromChar(dtl.Vouchertype);
                    bool isDefaultValue = dtl.Vouchertype != "SI" && iTransType == (int)ENMVMTTransactionType.Sales;
                    MasterValue mv = transTypes.Where(x => x.id == iTransType).SingleOrDefault();
                    if (mv != null && !isDefaultValue) 
                        dtl.Vouchertype = mv.Description;
                    dtl.Chequedate = dtl.Chequedate.Value.Date;
                    if (dtl.ClearingDate != null) dtl.ClearingDate = dtl.ClearingDate.Value.Date;
                    dtl.SubmittedDate = dtl.SubmittedDate.Value.Date;
                    entReconciliationDtls.Add(dtl);
                }
                entReconciliationDtls = entReconciliationDtls.OrderBy(x =>
                    radTransactionDate.Checked ? x.VoucherDate : x.Chequedate).ToList();
            }
            else if (GlobalFunctions.blnCreditCardPaymentInReconcilation)
            {
                var posCC = (from pay in db.POSPayments
                             join hdr in db.POSHDRs on pay.FK_POSHDRID equals hdr.id
                             join partyAcc in db.AccountLedgers on hdr.FK_CashAccountID equals partyAcc.id
                             where pay.FK_AccountID == iBankAccountID
                             && pay.FK_MVInstrumentTypeID!=(int)ENMVInstrumentType.Cheque
                          && (iPartyAccountID == 0 ? true : hdr.FK_CashAccountID == iPartyAccountID)
                         && (EntityFunctions.TruncateTime(hdr.VoucherDate) >= FromDate
                                                          && EntityFunctions.TruncateTime(hdr.VoucherDate) <= ToDate)
                             select new BankReconciliationDTL
                             {
                                 Id = 0,
                                 ChequeNo = pay.InstrumentNo,
                                 PartyName = partyAcc.LedgerName,
                                 Chequedate = hdr.VoucherDate,
                                 ClearingDate = hdr.VoucherDate,
                                 BouncedDate = null,
                                 DcmAmount = pay.Payment,
                                 Istatus = (int)ENMVInstrumentStatus.Cleared,
                                 IPreviousStatus = null,
                                 Voucherno = hdr.VoucherNo,
                                 Vouchertype = "",
                                 SubmittedDate = hdr.VoucherDate,
                                 FK_MVInstrumentTypeID=pay.FK_MVInstrumentTypeID,
                                 isPOSPayment=true,
                                 isOtherTransaction = false
                             }).ToList();

                foreach (BankReconciliationDTL _ccRec in posCC)
                {
                    _ccRec.Vouchertype = getInstrumentNameFromID(_ccRec.FK_MVInstrumentTypeID.ToInt32());
                    entReconciliationDtls.Add(_ccRec);
                }
            }
            
            fnBindGrid();
            if(GlobalFunctions.blnInstrumentStatusForOtherBankTransactions && chkOtherTransaction.Checked)
                lblOpening.Value = anihelper.getBankOpeningBalance(iBankAccountID, dtFrom.Value.ToBegin());
            else
                lblOpening.Value = anihelper.getAccountBalance(iBankAccountID, dtFrom.Value.ToBegin(), false);
            lblBalanceasPerBankBookAmount.Value= anihelper.getAccountBalance(iBankAccountID, dtTo.Value.ToEnd(), true);
            lblOtherTransactionsAmount.Value = lblBalanceasPerBankBookAmount.Value - lblOpening.Value;
            CalcTotals();
            lblReconciliationDifference.Value = txtBalanceBankStatement.Value == 0 
                ? (lblOpening.Value + lblTotalClearedAmount.Value - lblBalanceasPerBankBookAmount.Text.ToDecimal())
                : (lblOpening.Value + lblTotalClearedAmount.Value - txtBalanceBankStatement.Value);
        }
        public string getInstrumentNameFromID(int iInstrumentTypeID)
        {
            string sInstrumentName = "";
            switch(iInstrumentTypeID)
            {
                case (int)ENMVInstrumentType.Cheque:
                    sInstrumentName = "Cheque";
                    break;
                case (int)ENMVInstrumentType.CreditCard:
                    sInstrumentName = "Credit Card";
                    break;
                case (int)ENMVInstrumentType.DD:
                    sInstrumentName = "DD";
                    break;
                case (int)ENMVInstrumentType.EWallet:
                    sInstrumentName = "EWallet";
                    break;
                case (int)ENMVInstrumentType.OnlineBanking:
                    sInstrumentName = "OnlineBanking";
                    break;
            }
            return sInstrumentName;
        }
        private void CalcTotals()
        {
            lblTotalCleared.Text = entReconciliationDtls.Where(x => x.Istatus == (int)ENMVInstrumentStatus.Cleared).ToList().Count.ToString();
            lblTotalNonCleared.Text = entReconciliationDtls.Where(x => x.Istatus == (int)ENMVInstrumentStatus.Submitted).ToList().Count.ToString();
            lblTotalBounced.Text = entReconciliationDtls.Where(x => x.Istatus == (int)ENMVInstrumentStatus.Bounced).ToList().Count.ToString();
            lblTotalClearedAmount.Value = entReconciliationDtls.Where(x => x.Istatus == (int)ENMVInstrumentStatus.Cleared).ToList().Sum(x=>x.DcmAmount).ToDecimal();
        }
        private void fnBindGrid()
        {
            dgVouchers.AutoGenerateColumns = false;
            bindVouchers.DataSource = null;
            dgVouchers.DataSource = null;
            bindVouchers.DataSource = entReconciliationDtls;
            dgVouchers.DataSource = bindVouchers;
        }
        private void LoadSettings()
        {
            NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            lblOtherTransactionsAmount.Format = NumberFormat;
            lblBalanceasPerBankBookAmount.Format = NumberFormat;
            lblTotalClearedAmount.Format = NumberFormat;
            lblReconciliationDifference.Format = NumberFormat;
            lblOpening.Format = NumberFormat;
            colAmount.DefaultCellStyle.Format = NumberFormat;
            ANISeting seting = db.ANISetings.Where(x => x.id == (int)ENANISettings.OtherTransactionDetailsInReconciliation).SingleOrDefault();
            if(seting!= null)
            {
                chkOtherTransaction.Checked = seting.Value.Value;
            }
        }
        #endregion

        #region Form Events
        private void BankReconciliationView_Load(object sender, EventArgs e)
        {
            fnPopulateEntities();
            fnPopulateCombos();
            dtFrom.MinDate = new DateTime(2000, 01, 01);
			dtFrom.MaxDate = DateTime.Now.ToEnd();
			dtTo.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
			dtTo.MaxDate = DateTime.Now.ToEnd();
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;
            entReconciliationDtls = new List<BankReconciliationDTL>();
            fnBindGrid();
            LoadSettings();
            lblOtherTransactionsAmount.Value = 0;
            lblBalanceasPerBankBookAmount.Value =0;
            lblTotalClearedAmount.Value =0;
            lblReconciliationDifference.Value =0;
            lblOpening.Value=0;
            if (GlobalFunctions.boolSubScriptionExpired)
            {
                btnSave.Visible = false;
            }
        }
        private void cmbBank_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnShow_Click(sender, e);
        }
        private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!chkAllParty.Checked)
            {
                btnShow_Click(sender, e);
            }
        }
        private void cmbBank_SelectedValueChanged(object sender, EventArgs e)
        {

        }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!chkAll.Checked)
            {
                btnShow_Click(sender, e);
            }
        }
        private void BankReconciliationView_Activated(object sender, EventArgs e)
        {
            LoadSettings();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                int icounter = -1;
                foreach (BankReconciliationDTL bankReconciliationDTL in entReconciliationDtls)
                {
                    if (bankReconciliationDTL.PartyName != "" && bankReconciliationDTL.isPOSPayment != true)
                    {
                        db = atContext.CreateContext();
                        BankVoucherHDR entBankVoucherHdr;
                        BankVoucherDTL bankVoucherDTL = db.BankVoucherDTLs.Where(x => x.id == bankReconciliationDTL.Id).SingleOrDefault();
                        bankVoucherDTL.InstrumentStatus = bankReconciliationDTL.Istatus;
                        bankVoucherDTL.ClearingDate = bankReconciliationDTL.ClearingDate;
                        bankVoucherDTL.BouncedDate = bankReconciliationDTL.BouncedDate;
                        bankVoucherDTL.SubmittedDate = bankReconciliationDTL.SubmittedDate;
                        if (bankVoucherDTL.InstrumentStatus == (int)ENMVInstrumentStatus.Bounced)
                        {
                            PostVoucher(bankVoucherDTL, ref db);
                        }
                        else
                        {
                            if (bankVoucherDTL.FK_BouncedVoucherHDRID != null)
                            {
                                anihelper.DeleteVoucher(bankVoucherDTL.FK_BouncedVoucherHDRID, ref db);
                                bankVoucherDTL.FK_BouncedVoucherHDRID = null;
                            }
                            if (bankReconciliationDTL.IPreviousStatus == (int)ENMVInstrumentStatus.None)
                            {
                                if (bankVoucherDTL.InstrumentStatus == (int)ENMVInstrumentStatus.Cleared || bankVoucherDTL.InstrumentStatus == (int)ENMVInstrumentStatus.Submitted)
                                {
                                    entBankVoucherHdr = db.BankVoucherHDRs.Where(x => x.id == bankVoucherDTL.FK_BankVoucherHDRID).SingleOrDefault();
                                    PostVoucherOtherthanBounce(entBankVoucherHdr, bankVoucherDTL, ref db, icounter);
                                    db.ObjectStateManager.ChangeObjectState(entBankVoucherHdr, System.Data.EntityState.Modified);
                                }
                            }
                            else
                            {
                                if (bankVoucherDTL.InstrumentStatus == (int)ENMVInstrumentStatus.None && bankVoucherDTL.FK_VoucherHDRID != null)
                                {
                                    anihelper.DeleteVoucher(bankVoucherDTL.FK_VoucherHDRID, ref db);
                                }
                            }
                        }
                        db.ObjectStateManager.ChangeObjectState(bankVoucherDTL, System.Data.EntityState.Modified);
                        db.SaveChanges();
                        icounter--;
                    }
                    else if (bankReconciliationDTL.isOtherTransaction)
                    {
                        db = atContext.CreateContext();
                        VoucherDTL voucherDTL = db.VoucherDTLs.FirstOrDefault(x => x.id == bankReconciliationDTL.Id);
                        voucherDTL.InstrumentStatus = bankReconciliationDTL.Istatus;
                        voucherDTL.ClearingDate = bankReconciliationDTL.ClearingDate;
                        db.ObjectStateManager.ChangeObjectState(voucherDTL, System.Data.EntityState.Modified);
                        db.SaveChanges();
                    }
                }
                Cursor = Cursors.Default;
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                atMessageBox.Show(MessageKeys.MsgBankReconciliationUpdated);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                ExceptionManager.Process(ex, ENOperation.Save);
            }
            fnShowReconciliation();
            LoadSettings();
        }

        private void PostVoucherOtherthanBounce(BankVoucherHDR entBankVoucherHdr, BankVoucherDTL entBankVoucherDTL, ref atACCContextEntities db,int icounter)
        {
            try
            {
                bool blnNewRecord;
                List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
                entSlabAccountSettings = db.SlabAccountSettings.ToList();
                List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
                int iTax1AccountID = anihelper.getAccountIDofTax1Receipt(entSlabAccountSettings);
                int iTax2AccountID = anihelper.getAccountIDofTax2Receipt(entSlabAccountSettings);
                int iTax3AccountID = anihelper.getAccountIDofTax3Receipt(entSlabAccountSettings);
                int iVatAccountID = anihelper.getAccountIDofVATReceipt(entSlabAccountSettings);
                int iCGSTAccountID = anihelper.getAccountIDofCGSTReceipt(entSlabAccountSettings);
                int iSGSTAccountID = anihelper.getAccountIDofSGSTReceipt(entSlabAccountSettings);
                int iIGSTAccountID = anihelper.getAccountIDofIGSTReceipt(entSlabAccountSettings);
                int iDiscountAccountID = anihelper.getAccountIDofDiscountReceipt(entSlabAccountSettings);
                int iBankID = cmbBank.SelectedValue.ToString2().ToInt32();
                Bank bank = db.Banks.Where(x => x.id == iBankID).SingleOrDefault();
                int iBankAccountID = bank.FK_AccountID.toInt32();
                VoucherHDR entVoucherHdr;
                string sTType;
                if (entBankVoucherDTL.FK_VoucherHDRID == null)
                {
                    blnNewRecord = true;
                    entVoucherHdr = new VoucherHDR();
                    entVoucherHdr.id = icounter;
                }
                else
                {
                    blnNewRecord = false;
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entBankVoucherDTL.FK_VoucherHDRID).SingleOrDefault();
                }
                int iBankAcc, iOther, iDiscount;
                if (entBankVoucherHdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment)
                {
                    iBankAcc = -1;
                    iOther = 1;
                    iDiscount = -1;
                    sTType = "BP";
                }
                else
                {
                    iBankAcc = 1;
                    iOther = -1;
                    iDiscount = 1;
                    sTType = "BR";
                }
                decimal dcmNetAmount = entBankVoucherDTL.NetAmount.ToDecimal();
                decimal dcExRate = entBankVoucherHdr.ExRate.ToDecimal() == 0 ? 1 : entBankVoucherHdr.ExRate.ToDecimal();
                //Voucher Hdr Entry
                DateTime dtVoucherDate = entBankVoucherDTL.SubmittedDate == null ? DateTime.Now : entBankVoucherDTL.SubmittedDate.ToDateTime();
                anihelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate
                    , entBankVoucherHdr.FK_CurrencyHDRID.toInt32(), dcmNetAmount, entBankVoucherHdr.VoucherNo, sTType);
                string sNarration = db.AccountLedgers.Where(x => x.id == entBankVoucherDTL.FK_AccountID).SingleOrDefault().LedgerName;
                sNarration += " (" + MessageKeys.MsgBouncedCheque + ")";
                //  Bank Account
                sNarration = cmbBank.Text;
                int iPartyAccountID = entBankVoucherDTL.FK_AccountID.toInt32();
                AccountLedger _partyAccount  = db.AccountLedgers.Where(x => x.id == iPartyAccountID).SingleOrDefault();
                string sPartyAccountName = "";
                if(_partyAccount!=null)
                {
                    sPartyAccountName = _partyAccount.LedgerName;
                }
                anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iBankAccountID, sPartyAccountName, dcExRate, entBankVoucherDTL.NetAmount.ToDecimal(), iBankAcc, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // Gross Amount to Grid Account (Party Account)
                anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, entBankVoucherDTL.FK_AccountID.toInt32(), sNarration, dcExRate, entBankVoucherDTL.Amount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // Tax1 Posting
                if (entBankVoucherDTL.TAX1Amount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax1AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX1Amount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // Tax2 Posting
                if (entBankVoucherDTL.TAX2Amount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax2AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX2Amount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // Tax3 Posting
                if (entBankVoucherDTL.TAX3Amount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iTax3AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX3Amount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                if (entBankVoucherDTL.Discount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iDiscountAccountID, sNarration, dcExRate, entBankVoucherDTL.Discount.ToDecimal(), iDiscount, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // Vat
                if (entBankVoucherDTL.VATAmount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iVatAccountID, sNarration, dcExRate, entBankVoucherDTL.VATAmount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // CGST
                if (entBankVoucherDTL.CGSTAmount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iCGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.CGSTAmount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // SGST
                if (entBankVoucherDTL.SGSTAmount != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iSGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.SGSTAmount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                // IGST
                if (entBankVoucherDTL.IGSTAmount.Value != 0)
                    anihelper.AddVoucherDtl(entVoucherDtls, entVoucherHdr.id, iIGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.IGSTAmount.ToDecimal(), iOther, entBankVoucherHdr.Comments, entBankVoucherDTL.Remarks);
                //Voucher Detail Entry
                List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
                List<BankVoucherAnalysisDTL> entBankVoucherAnalysisDTL = db.BankVoucherAnalysisDTLs.Where(x => x.FK_BankVoucherHDRID == entBankVoucherHdr.id).ToList();
                entAnalysisDTL = entBankVoucherAnalysisDTL.Select(x => new AnalysisDTL
                {
                    AnalysisType = x.FK_MTAnalysisType,
                    AnalysisValue = x.FK_MVAnalysisValue,
                    Percentage = x.Percentage,
                    Value = (entBankVoucherDTL.NetAmount * x.Percentage / 100)

                }).ToList();
                anihelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
                entBankVoucherDTL.FK_VoucherHDRID = entVoucherHdr.id;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            fnShowReconciliation();
            LoadSettings();
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataColumn dcPartyName = new DataColumn("PartyName"); dt.Columns.Add(dcPartyName);
            DataColumn dcChequeNo = new DataColumn("ChequeNo"); dt.Columns.Add(dcChequeNo);
            DataColumn dcChequedate = new DataColumn("Chequedate"); dt.Columns.Add(dcChequedate);
            DataColumn dcVouchertype = new DataColumn("Vouchertype"); dt.Columns.Add(dcVouchertype);
            DataColumn dcVoucherno = new DataColumn("Voucherno"); dt.Columns.Add(dcVoucherno);
            DataColumn dcClearingDate = new DataColumn("ClearingDate"); dt.Columns.Add(dcClearingDate);
            DataColumn dcBouncedDate = new DataColumn("BouncedDate"); dt.Columns.Add(dcBouncedDate);
            DataColumn dcAmount = new DataColumn("Amount"); dt.Columns.Add(dcAmount);
            DataColumn dcStatus = new DataColumn("Status"); dt.Columns.Add(dcStatus);
            DataColumn dcBankName = new DataColumn("BankName"); dt.Columns.Add(dcBankName);
            foreach (BankReconciliationDTL bankReconciliationDTL in entReconciliationDtls)
            {
                if (bankReconciliationDTL.PartyName != "")
                {
                    DataRow drow = dt.NewRow();
                    drow["PartyName"] = bankReconciliationDTL.PartyName;
                    drow["ChequeNo"] = bankReconciliationDTL.ChequeNo;
                    drow["Chequedate"] = bankReconciliationDTL.Chequedate;
                    drow["Vouchertype"] = bankReconciliationDTL.Vouchertype;
                    drow["Voucherno"] = bankReconciliationDTL.Voucherno;
                    drow["ClearingDate"] = bankReconciliationDTL.ClearingDate;
                    drow["BouncedDate"] = bankReconciliationDTL.BouncedDate;
                    drow["Amount"] = bankReconciliationDTL.DcmAmount;
                    switch (bankReconciliationDTL.Istatus)
                    {
                        case (int)ENMVInstrumentStatus.None:
                            drow["Status"] = "None";
                            break;
                        case (int)ENMVInstrumentStatus.Bounced:
                            drow["Status"] = "Bounced";
                            break;
                        case (int)ENMVInstrumentStatus.Cleared:
                            drow["Status"] = "Cleared";
                            break;
                        case (int)ENMVInstrumentStatus.Submitted:
                            drow["Status"] = "Submitted";
                            break;
                    }
                    drow["BankName"] = cmbBank.Text;
                    dt.Rows.Add(drow);
                }
            }
            DataSet ds = new DataSet();
            dt.TableName = "dtReconciliation";
            ds.Tables.Add(dt);
            List<atReportParameter> entReportParameters = new List<atReportParameter>();
            entReportParameters.Add(new atReportParameter("Address2", GlobalFunctions.sCompanyAddress2));
            entReportParameters.Add(new atReportParameter("Address3", GlobalFunctions.sCompanyAddress3));
            entReportParameters.Add(new atReportParameter("City", GlobalFunctions.sCompanyCity));
            entReportParameters.Add(new atReportParameter("State", GlobalFunctions.sCompanyState));
            entReportParameters.Add(new atReportParameter("Country", GlobalFunctions.sCompanyCountry));
            entReportParameters.Add(new atReportParameter("PostalCode", GlobalFunctions.sCompanyPostalCode));
            entReportParameters.Add(new atReportParameter("Telephone", GlobalFunctions.sCompanyTelephone));
            entReportParameters.Add(new atReportParameter("Mobile", GlobalFunctions.sCompanyMobile));
            entReportParameters.Add(new atReportParameter("Fax", GlobalFunctions.sCompanyFax));
            entReportParameters.Add(new atReportParameter("Email", GlobalFunctions.sCompanyEmail));
            entReportParameters.Add(new atReportParameter("WebSite", GlobalFunctions.sCompanyWebSite));
            entReportParameters.Add(new atReportParameter("GSTNumber", GlobalFunctions.sCompanyGSTNumber));
            entReportParameters.Add(new atReportParameter("VATNumber", GlobalFunctions.sCompanyVATNumber));
            entReportParameters.Add(new atReportParameter("Tax1Number", GlobalFunctions.sCompanyTax1Number));
            entReportParameters.Add(new atReportParameter("Tax2Number", GlobalFunctions.sCompanyTax2Number));
            entReportParameters.Add(new atReportParameter("Tax3Number", GlobalFunctions.sCompanyTax3Number));
            atReportViewer rptV = new atReportViewer();
            rptV.frmReportBase = null;
            rptV.Show();
            rptV.ShowReport(Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\BankReconciliationPrint.rdlc", ds, entReportParameters);

        }
        #endregion

        #region Grid Events
        private void dgVouchers_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            
            CalcTotals();
        }
        private void dgVouchers_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
           
            dgVouchers.CurrentCell.ErrorText = string.Empty;
            if (dgVouchers.CurrentCell.OwningColumn.Name == colStatus.Name)
            {
                if (dgVouchers.CurrentCell.Value.ToInt32() == (int)ENMVInstrumentStatus.None)
                {
                    if (e.FormattedValue.ToString() == "Bounced")
                    {
                        dgVouchers.CurrentRow.ErrorText = "You can't change the Instrument Status from [None] to Bounced";
                        e.Cancel = true;
                    }
                    else
                    {
                        return;
                    }
                }
                else
                {
                    //if (e.FormattedValue.ToString() == "[None]")
                    //{
                    //    dgVouchers.CurrentRow.ErrorText = "You can't change the Instrument Status from the current Status to [None]";
                    //    e.Cancel = true;
                    //}
                    //else
                    //{
                    //    return;
                    //}
                }
            }
        }
        #endregion

        #region Control Events
        private void BankReconciliationView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                dgVouchers.Focus();
            }
        }
        private void chkAllParty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkAllParty.Checked;
            EnableOtherTrans();
            btnShow_Click(sender, e);
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            cmbStatus.Enabled = !chkAll.Checked;
            EnableOtherTrans();
            btnShow_Click(sender, e);
        }
        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            pnlSelected.Left = radAll.Left;
            EnableOtherTrans();
        }
        private void radReceipts_CheckedChanged(object sender, EventArgs e)
        {
            pnlSelected.Left = radReceipts.Left;
        }
        private void radPayments_CheckedChanged(object sender, EventArgs e)
        {
            pnlSelected.Left = radPayments.Left;
        }
        private void radTransactionDate_CheckedChanged(object sender, EventArgs e)
        {
            if (radTransactionDate.Checked)
            {
                pnlSelected1.Left = radTransactionDate.Left;
            }
            else
            {
                pnlSelected1.Left = radChequeDate.Left;
            }
        }
        private void chkOtherTransaction_CheckedChanged(object sender, EventArgs e)
        {
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                ANISeting seting = db1.ANISetings.Where(x => x.id == (int)ENANISettings.OtherTransactionDetailsInReconciliation).SingleOrDefault();
                if (seting != null && seting.Value != chkOtherTransaction.Checked)
                {
                    seting.Value = chkOtherTransaction.Checked;
                    db1.SaveChanges();
                }
            }
        }
        #endregion

        #region Voucher Posting
        private void PostVoucher(BankVoucherDTL entBankVoucherDTL,ref atACCContextEntities db)
        {
            bool blnNewRecord;
            BankVoucherHDR entBankVoucherHdr=db.BankVoucherHDRs.Where(x=>x.id==entBankVoucherDTL.FK_BankVoucherHDRID).SingleOrDefault();
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int iTax1AccountID = anihelper.getAccountIDofTax1Receipt(entSlabAccountSettings);
            int iTax2AccountID = anihelper.getAccountIDofTax2Receipt(entSlabAccountSettings);
            int iTax3AccountID = anihelper.getAccountIDofTax3Receipt(entSlabAccountSettings);
            int iVatAccountID = anihelper.getAccountIDofVATReceipt(entSlabAccountSettings);
            int iCGSTAccountID = anihelper.getAccountIDofCGSTReceipt(entSlabAccountSettings);
            int iSGSTAccountID = anihelper.getAccountIDofSGSTReceipt(entSlabAccountSettings);
            int iIGSTAccountID = anihelper.getAccountIDofIGSTReceipt(entSlabAccountSettings);
            int iDiscountAccountID = anihelper.getAccountIDofDiscountReceipt(entSlabAccountSettings);
            int iBankID=cmbBank.SelectedValue.ToString2().ToInt32();
            Bank bank=db.Banks.Where(x=>x.id==iBankID).SingleOrDefault();
            int iBankAccountID = bank.FK_AccountID.toInt32();
            VoucherHDR entVoucherHdr;
            if (entBankVoucherDTL.FK_BouncedVoucherHDRID == null)
            {
                blnNewRecord=true;
                entVoucherHdr = new VoucherHDR();
            }
            else
            {
                blnNewRecord=false;
                entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entBankVoucherDTL.FK_BouncedVoucherHDRID).SingleOrDefault();
            }
            int iBankAcc,iOther,iDiscount;
            if (entBankVoucherHdr.FK_MVMode ==(int)ENMVMTVoucherMode.Receipt)
            {
                iBankAcc = -1;
                iOther = 1;
                iDiscount = -1;
            }
            else
            {
                iBankAcc = 1;
                iOther = -1;
                iDiscount = 1;
            }
            decimal dcmNetAmount = entBankVoucherDTL.NetAmount.ToDecimal();
            decimal dcExRate = entBankVoucherHdr.ExRate.ToDecimal()==0?1:entBankVoucherHdr.ExRate.ToDecimal();
            //Voucher Hdr Entry
            DateTime dtVdate =  DateTime.Now;
            anihelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVdate
                , entBankVoucherHdr.FK_CurrencyHDRID.toInt32(),dcmNetAmount,entBankVoucherHdr.VoucherNo, "BRB");
                string sNarration = db.AccountLedgers.Where(x => x.id == entBankVoucherDTL.FK_AccountID).SingleOrDefault().LedgerName;
				sNarration += " (" + MessageKeys.MsgBouncedCheque + ")";
                    //  Bank Account
                anihelper.AddVoucherDtl(entVoucherDtls, 0, iBankAccountID, sNarration, dcExRate, entBankVoucherDTL.NetAmount.ToDecimal(), iBankAcc, "", "");
				sNarration = cmbBank.Text + " (" + MessageKeys.MsgBouncedCheque + ")";
                    // Gross Amount to Grid Account (Party Account)
                anihelper.AddVoucherDtl(entVoucherDtls, 0, entBankVoucherDTL.FK_AccountID.toInt32(), sNarration, dcExRate, entBankVoucherDTL.Amount.ToDecimal(), iOther, "", "");
                    // Tax1 Posting
                    if (entBankVoucherDTL.TAX1Amount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX1Amount.ToDecimal(), iOther, "", "");
                    // Tax2 Posting
                    if (entBankVoucherDTL.TAX2Amount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX2Amount.ToDecimal(), iOther, "", "");
                    // Tax3 Posting
                    if (entBankVoucherDTL.TAX3Amount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, sNarration, dcExRate, entBankVoucherDTL.TAX3Amount.ToDecimal(), iOther, "", "");
                    if (entBankVoucherDTL.Discount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sNarration, dcExRate, entBankVoucherDTL.Discount.ToDecimal(), iDiscount, "", "");
                    // Vat
                    if (entBankVoucherDTL.VATAmount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sNarration, dcExRate, entBankVoucherDTL.VATAmount.ToDecimal(), iOther, "", "");
                    // CGST
                    if (entBankVoucherDTL.CGSTAmount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.CGSTAmount.ToDecimal(), iOther, "", "");
                    // SGST
                    if (entBankVoucherDTL.SGSTAmount != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.SGSTAmount.ToDecimal(), iOther, "", "");
                    // IGST
                    if (entBankVoucherDTL.IGSTAmount.Value != 0)
                        anihelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, sNarration, dcExRate, entBankVoucherDTL.IGSTAmount.ToDecimal(), iOther, "", "");
                    List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
                    List<BankVoucherAnalysisDTL> entBankVchrAnalysisDTL = db.BankVoucherAnalysisDTLs.Where(x => x.FK_BankVoucherHDRID == entBankVoucherHdr.id).ToList();
                    entAnalysisDTL = entBankVchrAnalysisDTL.Select(x => new AnalysisDTL
                    {
                        AnalysisType = x.FK_MTAnalysisType,
                        AnalysisValue = x.FK_MVAnalysisValue,
                        Percentage = x.Percentage,
                        Value = x.Value
                    }).ToList();
                 anihelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db,entAnalysisDTL);
                entBankVoucherDTL.FK_BouncedVoucherHDRID=entVoucherHdr.id;
        }
        #endregion

        private void dgVouchers_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgVouchers.CurrentRow == null) { return; }
            if (dgVouchers.CurrentRow.DataBoundItem == null) { return; }
            BankReconciliationDTL _reconcDtl= (BankReconciliationDTL)dgVouchers.CurrentRow.DataBoundItem;
            if(_reconcDtl!=null)
            {
                if(_reconcDtl.isPOSPayment && !_reconcDtl.isOtherTransaction)
                {
                    e.Cancel = true;
                }
            }
        }

        private void dgVouchers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
// Pending Works
// 
// Print Part
// Re check Calculations
