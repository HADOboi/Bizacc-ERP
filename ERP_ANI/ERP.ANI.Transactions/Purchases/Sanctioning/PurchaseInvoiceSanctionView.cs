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
    public partial class PurchaseInvoiceSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        PurchaseHDR entPurchaseHdr;
        VoucherHDR entVoucherHdr;
        List<PurchaseDTL> entPurchaseDTLs;
        List<PurchaseAdjustment> entPurchaseAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        bool blnPartyUnderCashInHand;
        Bank entDefaultBank;
        int iDefaultBankAccount;
        int iDefaultBankAccountID;
        int AgentLedgerID;
        string AgentName;
        decimal AgentCommissionValue;
        VoucherHDR entVoucherHdrAgentCommission;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public PurchaseInvoiceSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_PurchaseInvoice;
            db = atContext.CreateContext();
            entPurchaseHdr = new PurchaseHDR();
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
                AgentCommissionValue = (entPurchaseHdr.GrandTotal.Value * entPurchaseHdr.ExRate.Value) * CommissionPerc / 100;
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
            if (!chkallparty.Checked)
            {
                if (cmbParty.SelectedValue == null)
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
          
                entSanctionLists = (from hdr in db.PurchaseHDRs
                                    join dtl in db.PurchaseDTLs
                                    on hdr.id equals dtl.FK_PurchaseHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                        && (iPartyID != 0 ? (hdr.FK_CashAccountID == iPartyID) : true)
                                       && (txtVoucherNo.Text != "" ? (hdr.VoucherNo == txtVoucherNo.Text) : true)
                                  && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    join cash in db.AccountLedgers on hdr.FK_CashAccountID equals cash.id 
                                    select new SanctionClass()
                                         {
                                             Id = hdr.id,
                                             VoucherNo = hdr.VoucherNo,
                                             VoucherDate = hdr.VoucherDate,
                                             Party =  cash.LedgerName ,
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
                entPurchaseHdr = db.PurchaseHDRs.Where(x => x.id == obj.Id).Single();
                PurchaseInvoiceView frm = new PurchaseInvoiceView();
                frm.Show();
                frm.ReLoadData(entPurchaseHdr.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Purchase).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgPurchaseInvoice;
            entCashorParty = aniHelper.GetCashorSuppierEntity(db);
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
                    entPurchaseHdr = db.PurchaseHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            List<PurchasePayment> entPurchasePayments = db.PurchasePayments.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
            entPurchaseDTLs = db.PurchaseDTLs.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
            entPurchaseAdjustmentDtls = db.PurchaseAdjustments.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iPurchaseAccountID =(int)entPurchaseHdr.FK_PurchaseAccountID;
            int iTax1AccountID = aniHelper.getAccountIDofTax1Purchase(entSlabAccountSettings);
            int iTax2AccountID = aniHelper.getAccountIDofTax2Purchase(entSlabAccountSettings);
            int iTax3AccountID = aniHelper.getAccountIDofTax3Purchase(entSlabAccountSettings);
            int iAddnlTaxAccountID = aniHelper.getAccountIDofAdditionalTaxPurchase(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATPurchase(entSlabAccountSettings);
            int iCGSTAccountID = aniHelper.getAccountIDofCGSTPurchase(entSlabAccountSettings);
            int iSGSTAccountID = aniHelper.getAccountIDofSGSTPurchase(entSlabAccountSettings);
            int iIGSTAccountID = aniHelper.getAccountIDofIGSTPurchase(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountPurchase(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExcisePurchase(entSlabAccountSettings);
            int iRoundoffPurchaseID = aniHelper.getAccountIDofRoundoffPurchase(entSlabAccountSettings);
            AccountLedger entPurchaseAccount = db.AccountLedgers.Where(x => x.id == iPurchaseAccountID).SingleOrDefault();
            decimal dcNetTotal=entPurchaseDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entPurchaseAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entPurchaseAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entPurchaseDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entPurchaseHdr.ExRate;
            decimal dcTotTax1 = entPurchaseDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entPurchaseDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entPurchaseDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entPurchaseDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entPurchaseDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entPurchaseDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entPurchaseDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entPurchaseDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entPurchaseDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entPurchaseDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entPurchaseDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entPurchaseDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffPurchases != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffPurchases.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entPurchaseHdr.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            decimal dcmPartyAmount, dcmOtherPaymentSum;
            int iPartyAccountID = entPurchaseHdr.FK_CashAccountID.ToInt32();
            blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            bool isOtherPaymentFound = entPurchasePayments.Where(x => x.isCash == false).Any();
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entPurchasePayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = dcmGrandTotal;
            }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entPurchaseHdr.VoucherDate.ToDateTime()
                , entPurchaseHdr.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entPurchaseHdr.VoucherNo, "PI");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmPartyAmount * dcExRate) * (-1), dcmPartyAmount * (-1),"","");
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate), dcTotGross, "", "");
            //Tax1 Posting
            if (dcTotTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sPartyName, dcExRate, (dcTotTax1 * dcExRate), dcTotTax1, "", "");
            // Tax2 Posting
            if (dcTotTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, sPartyName, dcExRate, (dcTotTax2 * dcExRate), dcTotTax2, "", "");
            // Tax3 Posting
            if (dcTotTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, sPartyName, dcExRate, (dcTotTax3 * dcExRate), dcTotTax3, "", "");
            //Excise Duty
            if (dcTotExiseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, sPartyName, dcExRate, (dcTotExiseDuty * dcExRate), dcTotExiseDuty, "", "");
            // Credit Total Discount 
            if (dcTotDiscount != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sPartyName, dcExRate, (dcTotDiscount * dcExRate) * (-1), dcTotDiscount * (-1), "", "");
            // Round off Posting
            if (dcTotRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffPurchaseID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate) * (-1), dcTotRoundoff * (-1), "", "");
            //Debit Vat
            if (dcVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sPartyName, dcExRate, (dcVat * dcExRate), dcVat, "", "");
            //Debit CGST
            if (dcCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, sPartyName, dcExRate, (dcCGST * dcExRate), dcCGST, "", "");
            //Debit SGST
            if (dcSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, sPartyName, dcExRate, (dcSGST * dcExRate), dcSGST, "", "");
            //Debit IGST
            if (dcIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, sPartyName, dcExRate, (dcIGST * dcExRate), dcIGST, "", "");
            //AddnlTax
            if (dcAdditionalTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, sPartyName, dcExRate, (dcAdditionalTax * dcExRate), dcAdditionalTax, "", "");
            // Purchase Adjustment
            foreach (PurchaseAdjustment adjustment in entPurchaseAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(), "", "");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1), "", "");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<PurchaseAnalysisDTL> entPurAnalysisDTL = db.PurchaseAnalysisDTLs.Where(x => x.FK_PurchaseHDRID == entPurchaseHdr.id).ToList();
            entAnalysisDTL = entPurAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();

            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, false, entAnalysisDTL);

           #region Payment Posting
           if (entPurchaseHdr.FK_PaymentVoucherHDRID != null && entPurchaseHdr.FK_PaymentVoucherHDRID != 0)
           {
               aniHelper.DeleteVoucher(entPurchaseHdr.FK_PaymentVoucherHDRID, ref db);
           }
           VoucherHDR entVoucherHdrPayment = new VoucherHDR();
           List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
           if (entPurchasePayments.Count() > 0) // Payment Found
           {
               if (entVoucherHdrPayment.id == 0)
               {
                   entVoucherHdrPayment.id = -1;
               }
               //Voucher Hdr Entry
               aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", entPurchaseHdr.VoucherDate.ToDateTime()
                   , entPurchaseHdr.FK_CurrencyHdrID.toInt32(),dcmGrandTotal, txtVoucherNo.Text, "PI-PAY");

           }
           foreach (PurchasePayment payment in entPurchasePayments)
           {
               #region isCash
               if (payment.isCash.toBool()) // Cash Payment
               {
                   if (!blnPartyUnderCashInHand)
                   {
                       // Credit from Cash Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CashAccount_10, sPartyName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       // Debit To Supplier Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Cash Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                   }
               }
               #endregion
               #region Non Cash
               else
               {
                   if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                   {
                       // Credit from Credit Card Received
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Purchase Account", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       if (!blnPartyUnderCashInHand)
                       {
                           // Debit To Party Account
                           aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                       }
                       //Credit to Bank Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iDefaultBankAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       //Debit To Credit Card Received
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                   }
                   else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                   {
                       //Credit from Cheque Received
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Purchase Account", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       if (!blnPartyUnderCashInHand)
                       {
                           // Debit From Party Account
                           aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                       }
                       //Credit from Bank Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iDefaultBankAccountID, "Cheque Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       //Debit To Cheque Received
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                   }
                   else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                       || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                   {
                       //Credit From Bank Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iDefaultBankAccountID, "Other Payment", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                       //Debit To Party Account
                       aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                   }
               }
               #endregion
           }
           VoucherHDR payhdr=new VoucherHDR();
           if (entVoucherDtlsPayment.Count > 0)
           {
               payhdr = aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false, entAnalysisDTL);
           }
           #endregion

           #region Agent Commission
           if (entPurchaseHdr.FK_AgentCommissionVoucherHDRID != null && entPurchaseHdr.FK_AgentCommissionVoucherHDRID != 0 && GlobalFunctions.blnAgentCommissionInPurchaseInvoice)
           {
               aniHelper.DeleteVoucher(entPurchaseHdr.FK_AgentCommissionVoucherHDRID, ref db);
           }
           if (entPurchaseHdr.FK_AgentID != null)
           {
               AgentLedgerID = db.Agents.Where(x => x.id == entPurchaseHdr.FK_AgentID).Select(x => x.FK_Account).SingleOrDefault();
               AgentName = db.Agents.Where(x => x.id == entPurchaseHdr.FK_AgentID).Select(x => x.Name).SingleOrDefault();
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
               aniHelper.DecorateVoucherHdr(entVoucherHdrAgentCommission, iContextID, "", entPurchaseHdr.VoucherDate.Value
                  , entPurchaseHdr.FK_CurrencyHdrID.toInt32(), entPurchaseHdr.GrandTotal.Value, txtVoucherNo.Text, "PI-AG-COM");

               aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, AgentLedgerID, "Agent Commission", dcExRate, (AgentCommissionValue * dcExRate) * (-1), AgentCommissionValue * (-1), "", "");
               aniHelper.AddVoucherDtl(entVoucherDtlAgentCommission, -2, CommissionExpenceAccID, AgentName, dcExRate, (AgentCommissionValue * dcExRate), AgentCommissionValue, "", "");

               if (entVoucherDtlAgentCommission.Count > 0)
               {
                   aniHelper.PostVoucher(true, entVoucherHdrAgentCommission, entVoucherDtlAgentCommission, ref db, false, entAnalysisDTL);
               }
           }
           #endregion

            entPurchaseHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entPurchaseHdr.Sanctioned = true;
            if (entPurchasePayments.Count() > 0)
            {
                entPurchaseHdr.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
            }
            if (AgentCommissionValue != 0)
            {
                entPurchaseHdr.FK_AgentCommissionVoucherHDRID = entVoucherHdrAgentCommission.id;
            }
            db.ObjectStateManager.ChangeObjectState(entPurchaseHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");
            if (payhdr != null && payhdr.VoucherNo != null)
            {
                sanctionedVouchers.Append(payhdr.VoucherNo + ",");
            }

        }
        private string getPartyName()
        {
          
                return aniHelper.getLedNameFromAccountID(entPurchaseHdr.FK_CashAccountID.toInt32());
           
        }
        private int getCashorPartyAccountID()
        {
           
                return entPurchaseHdr.FK_CashAccountID.toInt32();
           
           
        }







        #endregion

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
