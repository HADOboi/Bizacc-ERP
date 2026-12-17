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
    public partial class CounterSalesInvoiceSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
       CounterSalesHDR entCounterSalesHdr;
        VoucherHDR entVoucherHdr;
        List<CounterSalesDTL> entCounterSalesDTLs;
        List<CounterSalesAdjustment> entCounterSalesAdjustmentDtls;
        ANIHelper aniHelper;
        StringBuilder sanctionedVouchers;
        string NumberFormat;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public CounterSalesInvoiceSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_CounterSales;
            db = atContext.CreateContext();
            entCounterSalesHdr = new CounterSalesHDR();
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
           
                entSanctionLists = (from hdr in db.CounterSalesHDRs
                                    join dtl in db.CounterSalesDTLs
                                    on hdr.id equals dtl.FK_CounterSalesHdRID into ghdrdtl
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
                entCounterSalesHdr = db.CounterSalesHDRs.Where(x => x.id == obj.Id).Single();
                CounterSalesView frm = new CounterSalesView();
                frm.Show();
                frm.ReLoadData(entCounterSalesHdr.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.CounterSales).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgCounterSales;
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
                    entCounterSalesHdr = db.CounterSalesHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            
            entCounterSalesDTLs = db.CounterSalesDTLs.Where(x => x.FK_CounterSalesHdRID == entCounterSalesHdr.id).ToList();
            entCounterSalesAdjustmentDtls = db.CounterSalesAdjustments.Where(x => x.FK_CounterSalesHDRID == entCounterSalesHdr.id).ToList();
            entVoucherHdr = new VoucherHDR();
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            int CashorPartyAccountID = getCashorPartyAccountID();
            int iSalesAccountID =(int)entCounterSalesHdr.FK_SalesAccountID;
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
            decimal dcNetTotal=entCounterSalesDTLs.Sum(x=>x.NetAmount).ToDecimal();
            decimal dcAdd = entCounterSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value).ToDecimal();
            decimal dcLess = entCounterSalesAdjustmentDtls.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value).ToDecimal();
            decimal dcTotalAdjustment = dcAdd - dcLess;
            decimal dcmGrandTotal = dcNetTotal + dcTotalAdjustment;
            decimal dcTotGross = entCounterSalesDTLs.Sum(x => x.Amount).ToDecimal();
            decimal dcExRate =(decimal)entCounterSalesHdr.ExRate;
            decimal dcTotTax1 = entCounterSalesDTLs.Sum(x => x.Tax1Amount).ToDecimal();
            decimal dcTotTax2 = entCounterSalesDTLs.Sum(x => x.Tax2Amount).ToDecimal();
            decimal dcTotTax3 = entCounterSalesDTLs.Sum(x => x.Tax3Amount).ToDecimal();
            decimal dcTotExiseDuty = entCounterSalesDTLs.Sum(x => x.ExciseAmount).ToDecimal();
            decimal dcTotDiscount = entCounterSalesDTLs.Sum(x => x.SpcialDiscount).ToDecimal() + entCounterSalesDTLs.Sum(x=>x.AddnlDiscount).ToDecimal() + entCounterSalesDTLs.Sum(x=>x.SlabDiscount).ToDecimal();
            decimal dcVat = entCounterSalesDTLs.Sum(x => x.VATAmount).ToDecimal();
            decimal dcCGST = entCounterSalesDTLs.Sum(x => x.CGSTAmount).ToDecimal();
            decimal dcSGST = entCounterSalesDTLs.Sum(x => x.SGSTAmount).ToDecimal();
            decimal dcIGST = entCounterSalesDTLs.Sum(x => x.IGSTAmount).ToDecimal();
            decimal dcAdditionalTax = entCounterSalesDTLs.Sum(x => x.AddnlTaxAmount).ToDecimal();
            decimal dcTotRoundoff = 0;
            if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = dcmGrandTotal;
                dcmGrandTotal = Math2.Round(dcmGrandTotal, GlobalFunctions.strRoundoffSaleses.ToInt32());
                dcTotRoundoff = dcBeforeRoundOff - dcmGrandTotal;
            }
            decimal dcAdnlRoundoff = entCounterSalesHdr.AddnlRoundoff.ToDecimal();
            dcmGrandTotal = dcmGrandTotal + dcAdnlRoundoff;
            dcTotRoundoff = dcTotRoundoff - dcAdnlRoundoff;
            string sPartyName = getPartyName();
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", entCounterSalesHdr.VoucherDate.ToDateTime()
                , entCounterSalesHdr.FK_CurrencyHdrID.toInt32(), dcmGrandTotal, entCounterSalesHdr.VoucherNo, "SI");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, (dcmGrandTotal * dcExRate) , dcmGrandTotal,"","" );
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
            foreach (CounterSalesAdjustment adjustment in entCounterSalesAdjustmentDtls)
            {
                if (adjustment.FK_MVAddorLess == (int)ENMVAddorLess.Add)
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate)*(-1), adjustment.Value.ToDecimal()*(-1),"","");
                }
                else
                {
                    aniHelper.AddVoucherDtl(entVoucherDtls, 0, adjustment.FK_AccountID.toInt32(), sPartyName, dcExRate, (adjustment.Value.ToDecimal() * dcExRate), adjustment.Value.ToDecimal(),"","");
                }
            }
            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<CounterSalesAnalysisDTL> entCounterSlsAnalysisDTL = db.CounterSalesAnalysisDTLs.Where(x => x.FK_CounterSalesHDRID == entCounterSalesHdr.id).ToList();
            entAnalysisDTL = entCounterSlsAnalysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue= x.FK_MVAnalysisValue,
                Percentage=x.Percentage,
                Value=x.Value
            }).ToList();
            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, entAnalysisDTL);
            entCounterSalesHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entCounterSalesHdr.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entCounterSalesHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
        private string getPartyName()
        {
                return aniHelper.getLedNameFromAccountID(entCounterSalesHdr.FK_CashAccountID.toInt32());  
        }
        private int getCashorPartyAccountID()
        {
                return entCounterSalesHdr.FK_CashAccountID.toInt32();
        }







        #endregion

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
