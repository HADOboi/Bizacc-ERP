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
    public partial class PurchaseReturnSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        PurchaseReturnHDR entPurchaseReturnHdr;
        VoucherHDR entVoucherHdr;
        List<PurchaseReturnDTL> entPurchaseReturnDTLs;
        List<PurchaseReturnAdjustment> entPurchaseReturnAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public PurchaseReturnSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_PurchaseReturn;
            db = atContext.CreateContext();
            entPurchaseReturnHdr = new PurchaseReturnHDR();
            aniHelper = new ANIHelper();
            sanctionedVouchers = new StringBuilder();
            sanctionedVouchers.Length = 0;
        }
        #endregion
        #region private Methods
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
           
                entSanctionLists = (from hdr in db.PurchaseReturnHDRs
                                    join dtl in db.PurchaseReturnDTLs
                                    on hdr.id equals dtl.FK_PurchaseReturnHDRID into ghdrdtl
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
                entPurchaseReturnHdr = db.PurchaseReturnHDRs.Where(x => x.id == obj.Id).Single();
                PurchaseReturnInvoiceView frm = new PurchaseReturnInvoiceView();
                frm.Show();
                frm.ReLoadData(entPurchaseReturnHdr.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.PurchaseReturn).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgPurchaseReturn;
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
                    entPurchaseReturnHdr = db.PurchaseReturnHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            
            entPurchaseReturnDTLs = db.PurchaseReturnDTLs.Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHdr.id).ToList();
            entPurchaseReturnAdjustmentDtls = db.PurchaseReturnAdjustments.Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHdr.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iPurchaseAccountID =(int)entPurchaseReturnHdr.FK_PurchaseAccountID;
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
            decimal dcNetTotal=entPurchaseReturnDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entPurchaseReturnAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entPurchaseReturnAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entPurchaseReturnDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entPurchaseReturnHdr.ExRate;
            decimal dcTotTax1 = entPurchaseReturnDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entPurchaseReturnDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entPurchaseReturnDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entPurchaseReturnDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entPurchaseReturnDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entPurchaseReturnDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entPurchaseReturnDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entPurchaseReturnDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entPurchaseReturnDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entPurchaseReturnDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entPurchaseReturnDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entPurchaseReturnDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffPurchases != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffPurchases.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entPurchaseReturnHdr.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entPurchaseReturnHdr.VoucherDate.ToDateTime()
                , entPurchaseReturnHdr.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entPurchaseReturnHdr.VoucherNo, "PI");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) , dcmGrandTotal,"","");
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate)*(-1), dcTotGross*(-1),"","");
            //Tax1 Posting
            if (dcTotTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sPartyName, dcExRate, (dcTotTax1 * dcExRate)*(-1), dcTotTax1*(-1),"","");
            // Tax2 Posting
            if (dcTotTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, sPartyName, dcExRate, (dcTotTax2 * dcExRate)*(-1), dcTotTax2*(-1),"","");
            // Tax3 Posting
            if (dcTotTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, sPartyName, dcExRate, (dcTotTax3 * dcExRate)*(-1), dcTotTax3*(-1),"","");
            //Excise Duty
            if (dcTotExiseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, sPartyName, dcExRate, (dcTotExiseDuty * dcExRate)*(-1), dcTotExiseDuty*(-1),"","");
            // Credit Total Discount 
            if (dcTotDiscount != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sPartyName, dcExRate, (dcTotDiscount * dcExRate) , dcTotDiscount ,"","");
            // Round off Posting
            if (dcTotRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffPurchaseID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate), dcTotRoundoff ,"","");
            //Debit Vat
            if (dcVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sPartyName, dcExRate, (dcVat * dcExRate)*(-1), dcVat*(-1),"","");
            //Debit CGST
            if (dcCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, sPartyName, dcExRate, (dcCGST * dcExRate)*(-1), dcCGST*(-1),"","");
            //Debit SGST
            if (dcSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, sPartyName, dcExRate, (dcSGST * dcExRate)*(-1), dcSGST*(-1),"","");
            //Debit IGST
            if (dcIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, sPartyName, dcExRate, (dcIGST * dcExRate)*(-1), dcIGST*(-1),"","");
            //AddnlTax
            if (dcAdditionalTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, sPartyName, dcExRate, (dcAdditionalTax * dcExRate)*(-1), dcAdditionalTax *(-1),"","");
            // Purchase Adjustment
            foreach (PurchaseReturnAdjustment adjustment in entPurchaseReturnAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate)*(-1), adjustment.Value.ToDecimal()*(-1),"","");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) , adjustment.Value.ToDecimal(),"","");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<PurchaseReturnAnalysisDTL> entPurRtnAnalysisDTL = db.PurchaseReturnAnalysisDTLs.Where(x => x.FK_PurchaseReturnHDRID == entPurchaseReturnHdr.id).ToList();
            entAnalysisDTL = entPurRtnAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();

            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            entPurchaseReturnHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entPurchaseReturnHdr.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entPurchaseReturnHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
        private string getPartyName()
        {
                return aniHelper.getLedNameFromAccountID(entPurchaseReturnHdr.FK_CashAccountID.toInt32());  
        }
        private int getCashorPartyAccountID()
        {
            return entPurchaseReturnHdr.FK_CashAccountID.toInt32();
        }







        #endregion

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
