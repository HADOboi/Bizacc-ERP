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
    public partial class OpeningStockSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<InventorySanctionClass> entSanctionLists;
        OpeningStockHDR entOpeningStockHdr;
        VoucherHDR entVoucherHdr;
        StringBuilder sanctionedVouchers;
        ANIHelper aniHelper;
        string NumberFormat;
        #endregion
        #region Constructor
        public OpeningStockSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_OpeningStockView;
            db = atContext.CreateContext();
            entOpeningStockHdr = new OpeningStockHDR();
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
                entSanctionLists = (from hdr in db.OpeningStockHDRs
                                    join dtl in db.OpeningStockDTLs
                                    on hdr.id equals dtl.FK_OpeningStockHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                      && hdr.VoucherNo==txtVoucherNo.Text
                                      && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    select new InventorySanctionClass()
                                    {
                                        Id = hdr.id,
                                        VoucherNo = hdr.VoucherNo,
                                        VoucherDate = hdr.VoucherDate,
                                        DcVoucherAmount = hdr.GrandTotal,
                                        Sanctioned = hdr.Sanctioned
                                    }).ToList();
            }
            else
            {
                entSanctionLists = (from hdr in db.OpeningStockHDRs
                                    join dtl in db.OpeningStockDTLs
                                    on hdr.id equals dtl.FK_OpeningStockHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && hdr.Sanctioned == false
                                   && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    select new InventorySanctionClass()
                                         {
                                             Id = hdr.id,
                                             VoucherNo = hdr.VoucherNo,
                                             VoucherDate = hdr.VoucherDate,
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
            InventorySanctionClass obj=(InventorySanctionClass)dgDetails.CurrentRow.DataBoundItem;
            if(obj!=null)
            {
                entOpeningStockHdr = db.OpeningStockHDRs.Where(x => x.id == obj.Id).Single();
                OpeningStockView frm = new OpeningStockView();
                frm.Show();
                frm.ReLoadData(entOpeningStockHdr.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.OpeningStock).Single().NoofDecimals.ToString2();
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
            foreach (InventorySanctionClass sanClass in entSanctionLists)
            {
                if (sanClass.Sanctioned.toBool())
                {
                    entOpeningStockHdr = db.OpeningStockHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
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
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
            }
            else
            {
                if (entOpeningStockHdr.FK_VoucherHdrID != null && entOpeningStockHdr.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entOpeningStockHdr.FK_VoucherHdrID).SingleOrDefault();
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                }
            }
            
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();
            decimal dcmGrandTotal = entOpeningStockHdr.GrandTotal.ToDecimal();
            DateTime dtVDate=entOpeningStockHdr.VoucherDate.ToDateTime();
            string sVNo=entOpeningStockHdr.VoucherNo;
            // VoucherHdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVDate
                , GlobalFunctions.CompanyCurrencyID, dcmGrandTotal,sVNo, "OS");
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, GlobalFunctions.accOpeningStock, "Opening Stock", 1, (dcmGrandTotal), dcmGrandTotal,"","");

            List<AnalysisDTL> entAnalysisDTL = new List<AnalysisDTL>();
            List<OpeningStockAnalysisDTL> entOpStckAnanlysisDTL = db.OpeningStockAnalysisDTLs.Where(x => x.FK_OpeningStockHDRID == entOpeningStockHdr.id).ToList();
            entAnalysisDTL = entOpStckAnanlysisDTL.Select(x => new AnalysisDTL
            {
                AnalysisType = x.FK_MTAnalysisType,
                AnalysisValue = x.FK_MVAnalysisValue,
                Percentage = x.Percentage,
                Value = x.Value
            }).ToList();
            VoucherHDR vhdr = aniHelper.PostVoucher(NewRecord, entVoucherHdr, entVoucherDtls, ref db, true, entAnalysisDTL);
            entOpeningStockHdr.FK_VoucherHdrID = entVoucherHdr.id;
            entOpeningStockHdr.Sanctioned = true;
            db.ObjectStateManager.ChangeObjectState(entOpeningStockHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
            sanctionedVouchers.Append(vhdr.VoucherNo + ",");

        }
       
        
      
        #endregion
       
    }
}
