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
    public partial class ServiceSalesSanctionView : DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        ServiceSalesHDR entServiceSalesHDR;
        VoucherHDR entVoucherHdr;
        List<ServiceSalesDTL> entServiceSalesDTLs;
        List<ServiceSalesAdjustment> entServiceSalesAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        #endregion
        #region Constructor
        public ServiceSalesSanctionView()
        {
            InitializeComponent();
            iContextID = 1103;
            db = atContext.CreateContext();
            entServiceSalesHDR = new ServiceSalesHDR();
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
                entSanctionLists = (from hdr in db.ServiceSalesHDRs
                                    join dtl in db.ServiceSalesDTLs
                                    on hdr.id equals dtl.FK_ServiceSalesHDRID into ghdrdtl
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
                entSanctionLists = (from hdr in db.ServiceSalesHDRs
                                    join dtl in db.ServiceSalesDTLs
                                    on hdr.id equals dtl.FK_ServiceSalesHDRID into ghdrdtl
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
                entServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == obj.Id).Single();
                ServiceSalesInvoiceView frm = new ServiceSalesInvoiceView();
                frm.Show();
                frm.ReLoadData(entServiceSalesHDR.id);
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
            this.Text = MessageKeys.MsgServiceSalesInvoice;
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
                    entServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            
            entServiceSalesDTLs = db.ServiceSalesDTLs.Where(x => x.FK_ServiceSalesHDRID == entServiceSalesHDR.id).ToList();
            entServiceSalesAdjustmentDtls = db.ServiceSalesAdjustments.Where(x => x.FK_ServiceSalesHDRID == entServiceSalesHDR.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iSalesAccountID =(int)entServiceSalesHDR.FK_ServiceSalesAccountID;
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
            decimal dcNetTotal=entServiceSalesDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entServiceSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entServiceSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entServiceSalesDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entServiceSalesHDR.ExRate;
            decimal dcTotTax1 = entServiceSalesDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entServiceSalesDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entServiceSalesDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entServiceSalesDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entServiceSalesDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entServiceSalesDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entServiceSalesDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entServiceSalesDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entServiceSalesDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entServiceSalesDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entServiceSalesDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entServiceSalesDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffSaleses.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entServiceSalesHDR.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entServiceSalesHDR.VoucherDate.ToDateTime()
                , entServiceSalesHDR.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entServiceSalesHDR.VoucherNo, "SI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) , dcmGrandTotal ,"","");
            //Credit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate) *(-1), dcTotGross*(-1),"","");
            //Tax1 Posting
            if (dcTotTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, sPartyName, dcExRate, (dcTotTax1 * dcExRate) *(-1), dcTotTax1*(-1),"","");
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
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate) , dcTotRoundoff ,"","");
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
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, sPartyName, dcExRate, (dcAdditionalTax * dcExRate)*(-1), dcAdditionalTax*(-1),"","");
            // Sales Adjustment
            foreach (ServiceSalesAdjustment adjustment in entServiceSalesAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate)*(-1), adjustment.Value.ToDecimal()*(-1),"","");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) , adjustment.Value.ToDecimal() ,"","");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<ServiceSalesAnalysisDTL> entSrvcPurAnalysisDTL = db.ServiceSalesAnalysisDTLs.Where(x => x.FK_ServiceSalesHDRID == entServiceSalesHDR.id).ToList();
            entAnalysisDTL = entSrvcPurAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value

            }).ToList();
            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            entServiceSalesHDR.FK_VoucherHdrID = entVoucherHdr.id;
            entServiceSalesHDR.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entServiceSalesHDR, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
        private string getPartyName()
        {
            if (entServiceSalesHDR.FK_CashAccountID != null)
            {
                return aniHelper.getLedNameFromAccountID(entServiceSalesHDR.FK_CashAccountID.toInt32());
            }
            else
            {
                if (db.Parties.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).ToList().Count > 0)
                {
                    return db.Parties.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
                else
                {
                    return db.Suppliers.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
            }
        }
        private int getCashorPartyAccountID()
        {
            if (entServiceSalesHDR.FK_CashAccountID != null)
            {
                return entServiceSalesHDR.FK_CashAccountID.toInt32();
            }
            else
            {
                if (db.Parties.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).ToList().Count > 0)
                {
                    return db.Parties.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).SingleOrDefault().FK_Account.toInt32();
                }
                else
                {
                    return db.Suppliers.Where(x => x.id == entServiceSalesHDR.FK_PartyHdrID).SingleOrDefault().FK_Account.toInt32();
                }
            }
        }
      
        #endregion

    }
}
