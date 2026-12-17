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
    public partial class SalesReturnSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        SalesReturnHDR entSalesReturnHdr;
        VoucherHDR entVoucherHdr;
        List<SalesReturnDTL> entSalesReturnDTLs;
        List<SalesReturnAdjustment> entSalesReturnAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public SalesReturnSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_SalesReturn;
            db = atContext.CreateContext();
            entSalesReturnHdr = new SalesReturnHDR();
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
                entSanctionLists = (from hdr in db.SalesReturnHDRs
                                    join dtl in db.SalesReturnDTLs
                                    on hdr.id equals dtl.FK_SalesReturnHDRID into ghdrdtl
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
                entSalesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == obj.Id).Single();
                SalesReturnView frm = new SalesReturnView();
                frm.Show();
                frm.ReLoadData(entSalesReturnHdr.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.SalesReturn).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgSalesReturn;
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
                    entSalesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
                    PostVoucher();
                }
            }
            if (sanctionedVouchers.Length > 0)
            {
                atMessageBox.Show("Sanctioned Vouchers:" + sanctionedVouchers.ToString());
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
            
            entSalesReturnDTLs = db.SalesReturnDTLs.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHdr.id).ToList();
            entSalesReturnAdjustmentDtls = db.SalesReturnAdjustments.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHdr.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iSalesReturnAccountID =(int)entSalesReturnHdr.FK_SalesAccountID;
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
            AccountLedger entSalesReturnAccount = db.AccountLedgers.Where(x => x.id == iSalesReturnAccountID).SingleOrDefault();
            decimal dcNetTotal=entSalesReturnDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entSalesReturnAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entSalesReturnAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entSalesReturnDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entSalesReturnHdr.ExRate;
            decimal dcTotTax1 = entSalesReturnDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entSalesReturnDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entSalesReturnDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entSalesReturnDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entSalesReturnDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entSalesReturnDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entSalesReturnDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entSalesReturnDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entSalesReturnDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entSalesReturnDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entSalesReturnDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entSalesReturnDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffSaleses.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entSalesReturnHdr.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entSalesReturnHdr.VoucherDate.ToDateTime()
                , entSalesReturnHdr.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entSalesReturnHdr.VoucherNo, "SI");
            // Credit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesReturnAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) *(-1) , dcmGrandTotal *(-1),"","");
            //Debit Gross Amount to SalesReturn Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesReturnAccountID, sPartyName, dcExRate, (dcTotGross * dcExRate) , dcTotGross,"","");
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
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, sPartyName, dcExRate, (dcTotDiscount * dcExRate)*(-1) , dcTotDiscount *(-1),"","");
            // Round off Posting
            if (dcTotRoundoff != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, sPartyName, dcExRate, (dcTotRoundoff * dcExRate)*(-1) , dcTotRoundoff *(-1),"","");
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
            // SalesReturn Adjustment
            foreach (SalesReturnAdjustment adjustment in entSalesReturnAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(),"","");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate) *(-1), adjustment.Value.ToDecimal() *(-1),"","");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<SalesReturnAnalysisDTL> entSalesRtnAnalysisDTL = db.SalesReturnAnalysisDTLs.Where(x => x.FK_SalesReturnHDRID == entSalesReturnHdr.id).ToList();
            entAnalysisDTL = entSalesRtnAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            entSalesReturnHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entSalesReturnHdr.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entSalesReturnHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
        private string getPartyName()
        {
           
                return aniHelper.getLedNameFromAccountID(entSalesReturnHdr.FK_CashAccountID.toInt32());
         
        }
        private int getCashorPartyAccountID()
        {
                return entSalesReturnHdr.FK_CashAccountID.toInt32();
           
        }







        #endregion

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
