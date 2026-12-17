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
namespace atACC.ANI.Transactions
{
    public partial class SalesInvoiceSanctionView : DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        SalesHDR entSalesHdr;
        VoucherHDR entVoucherHdr;
        List<SalesDTL> entSalesDTLs;
        List<SalesAdjustment> entSalesAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        int iDefaultBankAccount;
        Bank entDefaultBank;
        int iDefaultBankAccountID;
        int AgentLedgerID;
        int SalesmanLedgerID;
        string AgentName;
        string SalesmanName;
        decimal AgentCommissionValue;
        decimal SalesmanCommissionValue = 0;
        VoucherHDR entVoucherHdrAgentCommission;
        VoucherHDR entVoucherHdrSalesmanCommission;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public SalesInvoiceSanctionView()
        {
            InitializeComponent();
            
            iContextID = (int)EnContextID.ANI_SalesInvoice;
            db = atContext.CreateContext();
            iContextID = (int)EnContextID.ANI_SalesSanctioning;
            entSalesHdr = new SalesHDR();
            aniHelper = new ANIHelper();
            sanctionedVouchers = new StringBuilder();
            sanctionedVouchers.Length = 0;
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();
            if (entDefaultBank == null)
            {
                iDefaultBankAccountID = 0;
                return;
            }
            iDefaultBankAccountID = entDefaultBank.FK_AccountID.ToInt32();
        }
        #endregion
        #region private Methods
        private void CalculateAgentCommission()
        {
            if (AgentLedgerID != 0)
            {
                Agent _AgentList = db.Agents.Where(x => x.id == AgentLedgerID).ToList().SingleOrDefault();
                Decimal CommissionPerc = _AgentList.CommissionPercentage.ToDecimal();
                AgentCommissionValue = (entSalesHdr.GrandTotal.Value * entSalesHdr.ExRate.Value) * CommissionPerc / 100;
            }
            else
            {
                AgentCommissionValue = 0;
            }
        }
        private void PopulateVouchers()
        {
            this.Cursor = Cursors.WaitCursor;
                int iPartyID = 0;
                if(!chkallparty.Checked)
                {
                    if(cmbParty.SelectedValue==null)
                    {
                        errProvider.SetError(cmbParty, MessageKeys.MsgPartyMustBeSelected);
                        return;
                    }
                    iPartyID = cmbParty.SelectedValue.ToString().ToInt32();
                }
                else
                {
                    iPartyID = 0;
                }
                entSanctionLists = (from hdr in db.SalesHDRs
                                    join dtl in db.SalesDTLs
                                    on hdr.id equals dtl.FK_SalesHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                      && (iPartyID!=0?(hdr.FK_CashAccountID==iPartyID):true)
                                       && (txtVoucherNo.Text!=""? (hdr.VoucherNo == txtVoucherNo.Text):true)
                                   && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    join cash in db.AccountLedgers on hdr.FK_CashAccountID equals cash.id 
                                    select new SanctionClass()
                                         {
                                             Id = hdr.id,
                                             VoucherNo = hdr.VoucherNo,
                                             VoucherDate = hdr.VoucherDate,
                                             Party = cash.LedgerName ,
                                             PartyName = hdr.PartysName,
                                             DcVoucherAmount = hdr.GrandTotal,
                                             Sanctioned = hdr.Sanctioned
                                         }).ToList();
            
           BindGrid();
           ApplyGridStyle();
           this.Cursor = Cursors.Arrow;
        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            bindDtl.DataSource = null;
            dgDetails.DataSource = null;
            bindDtl.DataSource = entSanctionLists;
            dgDetails.DataSource = bindDtl;
        }
        private void DrillDownInvoice()
        {
            SanctionClass obj=(SanctionClass)dgDetails.CurrentRow.DataBoundItem;
            if(obj!=null)
            {
                entSalesHdr = db.SalesHDRs.Where(x => x.id == obj.Id).Single();
				UIHelper uiHelper = new UIHelper();
				SearchFormBase2 frm = (SearchFormBase2)uiHelper.GetForm((int)EnContextID.ANI_SalesInvoice);
				frm.Show();
				frm.ReLoadData(entSalesHdr.id);
				frm.onPopulate();
            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            col_VoucherAmount.DefaultCellStyle.Format = NumberFormat;
        }
        private void SelectAll(bool blnSelect)
        {
            entSanctionLists.ForEach(x => x.Sanctioned = blnSelect);
            BindGrid();
        }
        #endregion
        #region Control Events
        private void btnShow_Click(object sender, EventArgs e)
        {
            PopulateVouchers();
        }
        private void txtVoucherNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                 PopulateVouchers();
            }
        }
        private void imgSearch_Click(object sender, EventArgs e)
        {
             PopulateVouchers();
        }
        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            SelectAll(chkSelectAll.Checked);
        }
        #endregion
        #region Form Events
        private void PurchaseInvoiceSanctionView_atInitialise()
        {
            dtFrom.Value = DateTime.Now;
            dtTo.Value = DateTime.Now;
            this.Text = MessageKeys.MsgSalesInvoice;
            entCashorParty = aniHelper.GetCashorPartyEntity(db);
            CommonLibClasses objLib = new CommonLibClasses();
            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            chkallparty.Checked = true;
        }
        private bool PurchaseInvoiceSanctionView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                SanctionVouchers();
                PopulateVouchers();
                return true;
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                ExceptionManager.Publish(ex);
                return false;
            }
        }
        private void PurchaseInvoiceSanctionView_atCancelClick(object source, CancelClickEventArgs e)
        {

        }
        #endregion
        #region Grid Events
        private void dgDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DrillDownInvoice();
        }
        #endregion

        #region SanctionVouchers
        private void SanctionVouchers()
        {
            foreach (SanctionClass sanClass in entSanctionLists)
            {
                if (sanClass.Sanctioned.toBool())
                {
                    entSalesHdr = db.SalesHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
                    PostVoucher();
                }
            }
            if (sanctionedVouchers.Length > 0)
            {
                atMessageBox.Show(MessageKeys.MsgSanctionedVouchers + sanctionedVouchers.ToString());
            }
            sanctionedVouchers = new StringBuilder();
            sanctionedVouchers.Length = 0;
        }
        #endregion
        #region AccountPosting
        private void PostVoucher()
        {
            List<SlabAccountSetting> entSlabAccountSettings = new List<SlabAccountSetting>();
            entSlabAccountSettings = db.SlabAccountSettings.ToList();
            int iPartyAccountID = entSalesHdr.FK_CashAccountID.ToInt32();
            bool blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            LoyaltyTransaction entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                  && x.VType == "SI").SingleOrDefault();
            List<SalesPayment> entSalesPayments = db.SalesPayments.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
            entSalesDTLs = db.SalesDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
            entSalesAdjustmentDtls = db.SalesAdjustments.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iSalesAccountID = (int)entSalesHdr.FK_SalesAccountID;
            int iTax1AccountID = aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
            int iTax2AccountID = aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
            int iTax3AccountID = aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
            int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
            int iCGSTAccountID = aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
            int iSGSTAccountID = aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
            int iIGSTAccountID = aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcNetTotal = entSalesDTLs.Sum(x => x.NetAmount).ToDecimal();
            decimal dcAdd = entSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;

            decimal dcTotGross = entSalesDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate = (decimal)entSalesHdr.ExRate;
            decimal dcTotTax1 = entSalesDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entSalesDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entSalesDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entSalesDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entSalesDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entSalesDTLs.Sum(x => x.AddnlDiscount).ToDecimal() + entSalesDTLs.Sum(x => x.SlabDiscount).ToDecimal();
            decimal dcVat = entSalesDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entSalesDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entSalesDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entSalesDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entSalesDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffSaleses.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entSalesHdr.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            bool isOtherPaymentFound = entSalesPayments.Where(x => x.isCash == false).Any();
            decimal dcmPartyAmount, dcmOtherPaymentSum;
            dcmGrandTotal = entSalesHdr.GrandTotal.ToDecimal();
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entSalesPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = dcmGrandTotal;
            }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entSalesHdr.VoucherDate.ToDateTime()
                , entSalesHdr.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entSalesHdr.VoucherNo, "SI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate), dcmPartyAmount, "", "");
            //Credit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate) * (-1), dcTotGross * (-1), "", "");
            //Tax1 Posting
            if (dcTotTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sPartyName, dcExRate, (dcTotTax1 * dcExRate) * (-1), dcTotTax1 * (-1), "", "");
            // Tax2 Posting
            if (dcTotTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, sPartyName, dcExRate, (dcTotTax2 * dcExRate) * (-1), dcTotTax2 * (-1), "", "");
            // Tax3 Posting
            if (dcTotTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, sPartyName, dcExRate, (dcTotTax3 * dcExRate) * (-1), dcTotTax3 * (-1), "", "");
            //Excise Duty
            if (dcTotExiseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, sPartyName, dcExRate, (dcTotExiseDuty * dcExRate) * (-1), dcTotExiseDuty * (-1), "", "");
            // Credit Total Discount 
            if (dcTotDiscount != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sPartyName, dcExRate, (dcTotDiscount * dcExRate), dcTotDiscount, "", "");
            // Round off Posting
            if (dcTotRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate), dcTotRoundoff, "", "");
            //Debit Vat
            if (dcVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sPartyName, dcExRate, (dcVat * dcExRate) * (-1), dcVat * (-1), "", "");
            //Debit CGST
            if (dcCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, sPartyName, dcExRate, (dcCGST * dcExRate) * (-1), dcCGST * (-1), "", "");
            //Debit SGST
            if (dcSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, sPartyName, dcExRate, (dcSGST * dcExRate) * (-1), dcSGST * (-1), "", "");
            //Debit IGST
            if (dcIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, sPartyName, dcExRate, (dcIGST * dcExRate) * (-1), dcIGST * (-1), "", "");
            //AddnlTax
            if (dcAdditionalTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, sPartyName, dcExRate, (dcAdditionalTax * dcExRate) * (-1), dcAdditionalTax * (-1), "", "");
            // Sales Adjustment
            foreach (SalesAdjustment adjustment in entSalesAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1), "", "");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(), "", "");
                }
            }
            // Credit Total Discount 
            if (entLoyaltyTransaction != null && entLoyaltyTransaction.LoyaltyDiscount > 0)
            {
                int iDiscountOnLoyalty = (int)ENAccountLedgers.DiscountOnLoyalty_39;
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountOnLoyalty, sPartyName, dcExRate, (entLoyaltyTransaction.LoyaltyDiscount.ToDecimal() * dcExRate), entLoyaltyTransaction.LoyaltyDiscount.ToDecimal(), "", "");
            }
           
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<SalesAnalysisDTL> entSalesAnalysisDTL = db.SalesAnalysisDTLs.Where(x => x.FK_SalesHDRID == entSalesHdr.id).ToList();
            entAnalysisDTL = entSalesAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();

            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTL);

            #region Payment Posting
            if (entSalesHdr.FK_PaymentVoucherHDRID != null && entSalesHdr.FK_PaymentVoucherHDRID != 0)
            {
                aniHelper.DeleteVoucher(entSalesHdr.FK_PaymentVoucherHDRID, ref db);
            }
            int iCurrencyID = entSalesHdr.FK_CurrencyHdrID.ToInt32();
            VoucherHDR entVoucherHdrPayment = new VoucherHDR();
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entSalesPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", entSalesHdr.VoucherDate.ToDateTime()
                    , iCurrencyID, dcmGrandTotal, entSalesHdr.VoucherNo, "SI-PAY");

            }
            foreach (SalesPayment payment in entSalesPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                        string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                        // Debit to Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, sPartyName, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
                #region Non Cash
                else
                {
                    int iSelectedBankAccount = payment.FK_AccountID == null ? iDefaultBankAccountID : (int)payment.FK_AccountID;
                    string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Debit to Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Cheque Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                        || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Other Payment", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
            }
            VoucherHDR payHdr = new VoucherHDR();
            if (entVoucherDtlsPayment.Count > 0)
            {
                payHdr = aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, entAnalysisDTL);
            }
            #endregion

            #region Agent Commission
            if (entSalesHdr.FK_AgentCommissionVoucherHDRID != null && entSalesHdr.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                aniHelper.DeleteVoucher(entSalesHdr.FK_AgentCommissionVoucherHDRID, ref db);
            }
            if (entSalesHdr.FK_AgentID != null)
            {
                AgentLedgerID = db.Agents.Where(x => x.id == entSalesHdr.FK_AgentID).Select(x => x.FK_Account).SingleOrDefault();
                AgentName = db.Agents.Where(x => x.id == entSalesHdr.FK_AgentID).Select(x => x.Name).SingleOrDefault();
                CalculateAgentCommission();
            }
            else
            {
                AgentCommissionValue = 0;
            }
            int CommissionExpenceAccID = (int)ENAccountLedgers.ProvisionforAgentCommission_45;

            if (AgentCommissionValue != 0  && AgentLedgerID != 0 && GlobalFunctions.blnAgentCommissionInSalesInvoice)
            {
                entVoucherHdrAgentCommission = new VoucherHDR();
                List<VoucherDTL> entVoucherDtlAgentCommission = new List<VoucherDTL>();
                if (entVoucherHdrAgentCommission.id == 0)
                {
                    entVoucherHdrAgentCommission.id = -2;
                }
                aniHelper.DecorateVoucherHdr(entVoucherHdrAgentCommission, iContextID, "", entSalesHdr.VoucherDate.Value
                   , iCurrencyID, entSalesHdr.GrandTotal.Value, txtVoucherNo.Text, "SI-AG-COM");

                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", "");
                aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, AgentName, dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", "");

                if (entVoucherDtlAgentCommission.Count > 0)
                {
                    aniHelper.PostVoucher(true, entVoucherHdrAgentCommission, entVoucherDtlAgentCommission, ref db, false, entAnalysisDTL);
                }
            }
            #endregion

            #region Salesman Commission
            if (entSalesHdr.FK_SalesmanCommissionVoucherHDRID != null && entSalesHdr.FK_SalesmanCommissionVoucherHDRID != 0 && GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                aniHelper.DeleteVoucher(entSalesHdr.FK_SalesmanCommissionVoucherHDRID, ref db);
            }
            if (entSalesHdr.FK_SalesmanID != null)
            {
                SalesmanLedgerID = db.Employees.Where(x => x.id == entSalesHdr.FK_SalesmanID).Select(x => x.FK_Account).SingleOrDefault().toInt32();
                SalesmanName = db.Employees.Where(x => x.id == entSalesHdr.FK_SalesmanID).Select(x => x.Name).SingleOrDefault();
                int saleman = entSalesHdr.FK_SalesmanID.ToInt32();
                DateTime VoucherDate = entSalesHdr.VoucherDate.ToDateTime();
                decimal GrandTotal = entSalesHdr.GrandTotal.Value;
                SalesmanCommissionValue = aniHelper.CalculateSalesmanCommission(db, saleman, VoucherDate, GrandTotal);
            }
            else
            {
                SalesmanCommissionValue = 0;
            }

            int SalesmanCommissionAccID = 51;
            if (SalesmanCommissionValue != 0 && entSalesHdr.FK_SalesmanID != null && GlobalFunctions.blnEnableSalesmanCommissionInSales)
            {
                entVoucherHdrSalesmanCommission = new VoucherHDR();
                List<VoucherDTL> entVoucherDtlSalesmanCommission = new List<VoucherDTL>();
                if (entVoucherHdrSalesmanCommission.id == 0)
                {
                    entVoucherHdrSalesmanCommission.id = -3;
                }
                aniHelper.DecorateVoucherHdr(entVoucherHdrSalesmanCommission, iContextID, "", entSalesHdr.VoucherDate.Value
                   , iCurrencyID, entSalesHdr.GrandTotal.Value, txtVoucherNo.Text, "SI-SM-COM");

                aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -3, SalesmanLedgerID, "Salesman Commission", dcExRate, (SalesmanCommissionValue * dcExRate) * (-1), SalesmanCommissionValue * (-1), "", "");
                aniHelper.AddVoucherDtl(entVoucherDtlSalesmanCommission, -3, SalesmanCommissionAccID, SalesmanName, dcExRate, (SalesmanCommissionValue * dcExRate), SalesmanCommissionValue, "", "");
                if (entVoucherDtlSalesmanCommission.Count > 0)
                {
                    aniHelper.PostVoucher(true, entVoucherHdrSalesmanCommission, entVoucherDtlSalesmanCommission, ref db, false, entAnalysisDTL);
                }
            }
            #endregion

            entSalesHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entSalesHdr.Sanctioned = true;
            if (entSalesPayments.Count() > 0)
            {
                entSalesHdr.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
            }
            if (AgentCommissionValue != 0)
            {
                entSalesHdr.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
            }
            if (SalesmanCommissionValue != 0)
            {
                entSalesHdr.FK_SalesmanCommissionVoucherHDRID = entVoucherHdrSalesmanCommission.id;
            }
            db.ObjectStateManager.ChangeObjectState(entSalesHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");
            if (payHdr != null && payHdr.VoucherNo != null)
            {
                sanctionedVouchers.Append(payHdr.VoucherNo + ",");
            }
        }
        private string getPartyName()
        {
            
                return aniHelper.getLedNameFromAccountID(entSalesHdr.FK_CashAccountID.toInt32());
            
           
        }
        private int getCashorPartyAccountID()
        {
            
                return entSalesHdr.FK_CashAccountID.toInt32();
           
        }
      
        #endregion

        private void btnOK_Click(object sender, EventArgs e)
        {

        }

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
