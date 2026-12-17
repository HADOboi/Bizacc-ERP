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
    public partial class ServicePurchaseOrderSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        ServicePurchaseOrderHDR entServicePurchaseOrderHDR;
        ANIHelper aniHelper;
        string NumberFormat;
        #endregion
        #region Constructor
        public ServicePurchaseOrderSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_ServicePurchaseOrderView;
            db = atContext.CreateContext();
            entServicePurchaseOrderHDR = new ServicePurchaseOrderHDR();
            aniHelper = new ANIHelper();
           
        }
        #endregion
        #region private Methods
        private void PopulateVouchers()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtVoucherNo.Text != "")
            {
                entSanctionLists = (from hdr in db.ServicePurchaseOrderHDRs
                                    join dtl in db.ServicePurchaseOrderDTLs
                                    on hdr.id equals dtl.FK_ServicePurchaseOrderHDRID into ghdrdtl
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
                entSanctionLists = (from hdr in db.ServicePurchaseOrderHDRs
                                    join dtl in db.ServicePurchaseOrderDTLs
                                    on hdr.id equals dtl.FK_ServicePurchaseOrderHDRID into ghdrdtl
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
                entServicePurchaseOrderHDR = db.ServicePurchaseOrderHDRs.Where(x => x.id == obj.Id).Single();
                ServicePurchaseOrderView frm = new ServicePurchaseOrderView();
                frm.Show();
                frm.ReLoadData(entServicePurchaseOrderHDR.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.PurchaseOrder).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgServicePurchaseOrder;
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
                    entServicePurchaseOrderHDR = db.ServicePurchaseOrderHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
                    entServicePurchaseOrderHDR.Sanctioned = true;
                    db.ObjectStateManager.ChangeObjectState(entServicePurchaseOrderHDR, System.Data.EntityState.Modified);
                    db.SaveChanges();
                }
            }
           
        }
        #endregion
        #region AccountPosting
       
        private string getPartyName()
        {
            if (entServicePurchaseOrderHDR.FK_CashAccountID != null)
            {
                return aniHelper.getLedNameFromAccountID(entServicePurchaseOrderHDR.FK_CashAccountID.toInt32());
            }
            else
            {
                if (db.Parties.Where(x => x.id == entServicePurchaseOrderHDR.FK_PartyHdrID).ToList().Count > 0)
                {
                    return db.Parties.Where(x => x.id == entServicePurchaseOrderHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
                else
                {
                    return db.Suppliers.Where(x => x.id == entServicePurchaseOrderHDR.FK_PartyHdrID).SingleOrDefault().Name;
                }
            }
        }
        
      
        #endregion
       
    }
}
