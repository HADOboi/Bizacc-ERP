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
    public partial class ServicePurchaseSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        ServicePurchaseHDR entServicePurchaseHDR;
        VoucherHDR entVoucherHdr;
        List<ServicePurchaseDTL> entServicePurchaseDTLs;
        List<ServicePurchaseAdjustment> entServicePurchaseAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        #endregion
        #region Constructor
        public ServicePurchaseSanctionView()
        {
            InitializeComponent();
            iContextID = 1103;
            db = atContext.CreateContext();
            entServicePurchaseHDR = new ServicePurchaseHDR();
            aniHelper = new ANIHelper();
            sanctionedVouchers = new StringBuilder();
            sanctionedVouchers.Length = 0;
        }
        #endregion
        #region private Methods
        private void PopulateVouchers()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtVoucherNo.Text != "")
            {
                entSanctionLists = (from hdr in db.ServicePurchaseHDRs
                                    join dtl in db.ServicePurchaseDTLs
                                    on hdr.id equals dtl.FK_ServicePurchaseHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                      && hdr.VoucherNo==txtVoucherNo.Text
                                      && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gparty
                                    from par in gparty.DefaultIfEmpty()
                                    join supp in db.Suppliers on hdr.FK_PartyHdrID equals supp.id into gsupp
                                    from sup in gsupp.DefaultIfEmpty()
                                    join cash in db.AccountLedgers on hdr.FK_CashAccountID equals cash.id into gcash
                                    from cas in gcash.DefaultIfEmpty()
                                    select new SanctionClass()
                                    {
                                        Id = hdr.id,
                                        VoucherNo = hdr.VoucherNo,
                                        VoucherDate = hdr.VoucherDate,
                                        Party = (par == null ? (sup == null ? cas.LedgerName : sup.Name) : par.Name),
                                        PartyName = hdr.PartysName,
                                        DcVoucherAmount = hdr.GrandTotal,
                                        Sanctioned = hdr.Sanctioned
                                    }).ToList();
            }
            else
            {
                entSanctionLists = (from hdr in db.ServicePurchaseHDRs
                                    join dtl in db.ServicePurchaseDTLs
                                    on hdr.id equals dtl.FK_ServicePurchaseHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                      && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gparty
                                    from par in gparty.DefaultIfEmpty()
                                    join supp in db.Suppliers on hdr.FK_PartyHdrID equals supp.id into gsupp
                                    from sup in gsupp.DefaultIfEmpty()
                                    join cash in db.AccountLedgers on hdr.FK_CashAccountID equals cash.id into gcash
                                    from cas in gcash.DefaultIfEmpty()
                                    select new SanctionClass()
                                         {
                                             Id = hdr.id,
                                             VoucherNo = hdr.VoucherNo,
                                             VoucherDate = hdr.VoucherDate,
                                             Party = (par == null ? (sup == null ? cas.LedgerName : sup.Name) : par.Name),
                                             PartyName = hdr.PartysName,
                                             DcVoucherAmount = hdr.GrandTotal,
                                             Sanctioned = hdr.Sanctioned
                                         }).ToList();
            }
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
                entServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == obj.Id).Single();
                ServicePurchaseInvoiceView frm = new ServicePurchaseInvoiceView();
                frm.Show();
                frm.ReLoadData(entServicePurchaseHDR.id);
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
            this.Text = MessageKeys.MsgServicePurchaseInvoice;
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
                    entServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            
            entServicePurchaseDTLs = db.ServicePurchaseDTLs.Where(x => x.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id).ToList();
            entServicePurchaseAdjustmentDtls = db.ServicePurchaseAdjustments.Where(x => x.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iPurchaseAccountID =(int)entServicePurchaseHDR.FK_ServicePurchaseAccountID;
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
            decimal dcNetTotal=entServicePurchaseDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entServicePurchaseAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entServicePurchaseAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entServicePurchaseDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entServicePurchaseHDR.ExRate;
            decimal dcTotTax1 = entServicePurchaseDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entServicePurchaseDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entServicePurchaseDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entServicePurchaseDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entServicePurchaseDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entServicePurchaseDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entServicePurchaseDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entServicePurchaseDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entServicePurchaseDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entServicePurchaseDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entServicePurchaseDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entServicePurchaseDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffPurchases != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffPurchases.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entServicePurchaseHDR.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entServicePurchaseHDR.VoucherDate.ToDateTime()
                , entServicePurchaseHDR.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entServicePurchaseHDR.VoucherNo, "PI");
            // Credit Bill Amount to Supplier or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entPurchaseAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) * (-1), dcmGrandTotal * (-1),"","");
            //Debit Gross Amount to Purchase Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iPurchaseAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate), dcTotGross,"","");
            //Tax1 Posting
            if (dcTotTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sPartyName, dcExRate, (dcTotTax1 * dcExRate), dcTotTax1,"","");
            // Tax2 Posting
            if (dcTotTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, sPartyName, dcExRate, (dcTotTax2 * dcExRate), dcTotTax2,"","");
            // Tax3 Posting
            if (dcTotTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, sPartyName, dcExRate, (dcTotTax3 * dcExRate), dcTotTax3,"","");
            //Excise Duty
            if (dcTotExiseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, sPartyName, dcExRate, (dcTotExiseDuty * dcExRate), dcTotExiseDuty,"","");
            // Credit Total Discount 
            if (dcTotDiscount != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sPartyName, dcExRate, (dcTotDiscount * dcExRate) * (-1), dcTotDiscount * (-1),"","");
            // Round off Posting
            if (dcTotRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffPurchaseID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate) * (-1), dcTotRoundoff * (-1),"","");
            //Debit Vat
            if (dcVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, sPartyName, dcExRate, (dcVat * dcExRate), dcVat,"","");
            //Debit CGST
            if (dcCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, sPartyName, dcExRate, (dcCGST * dcExRate), dcCGST,"","");
            //Debit SGST
            if (dcSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, sPartyName, dcExRate, (dcSGST * dcExRate), dcSGST,"","");
            //Debit IGST
            if (dcIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, sPartyName, dcExRate, (dcIGST * dcExRate), dcIGST,"","");
            //AddnlTax
            if (dcAdditionalTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, sPartyName, dcExRate, (dcAdditionalTax * dcExRate), dcAdditionalTax,"","");
            // Purchase Adjustment
            foreach (ServicePurchaseAdjustment adjustment in entServicePurchaseAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(),"","");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) * (-1), adjustment.Value.ToDecimal() * (-1),"","");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<ServicePurchaseAnalysisDTL> entSrvcPurAnalysisDTL = db.ServicePurchaseAnalysisDTLs.Where(x => x.FK_ServicePurchaseHDRID == entServicePurchaseHDR.id).ToList();
            entAnalysisDTL = entSrvcPurAnalysisDTL.Select(x => new AnalysisDTL
            { 
                AnalysisType=x.FK_MTAnalysisType,
                AnalysisValue=x.FK_MVAnalysisValue,
                Percentage=x.Percentage,
                Value=x.Value

            }).ToList();
            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            entServicePurchaseHDR.FK_VoucherHdrID = entVoucherHdr.id;
            entServicePurchaseHDR.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entServicePurchaseHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
        private string getPartyName()
        {
            if (entServicePurchaseHDR.FK_CashAccountID != null)
            {
                return aniHelper.getLedNameFromAccountID(entServicePurchaseHDR.FK_CashAccountID.toInt32());
            }
            else
            {
                if (db.Parties.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).ToList().Count > 0)
                {
                    return db.Parties.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
                else
                {
                    return db.Suppliers.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
            }
        }
        private int getCashorPartyAccountID()
        {
            if (entServicePurchaseHDR.FK_CashAccountID != null)
            {
                return entServicePurchaseHDR.FK_CashAccountID.toInt32();
            }
            else
            {
                if (db.Parties.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).ToList().Count > 0)
                {
                    return db.Parties.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).SingleOrDefault().FK_Account.toInt32();
                }
                else
                {
                    return db.Suppliers.Where(x => x.id == entServicePurchaseHDR.FK_PartyHdrID).SingleOrDefault().FK_Account.toInt32();
                }
            }
        }
      
        #endregion
    }
}
