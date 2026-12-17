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
    public partial class SalesEstimationSanctionView :DialogBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<SanctionClass> entSanctionLists;
        SalesEstimationHDR entSalesEstimationHDR;
        ANIHelper aniHelper;
        string NumberFormat;
        List<AccountLedger> entCashorParty;
        #endregion
        #region Constructor
        public SalesEstimationSanctionView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.ANI_SalesEstimation;
            db = atContext.CreateContext();
            entSalesEstimationHDR = new SalesEstimationHDR();
            aniHelper = new ANIHelper();
          
        }
        #endregion
        #region private Methods
        private void PopulateStatus()
        {
            List<SanctionClass> masterValues = new List<SanctionClass>
            {
                new SanctionClass{ NewStatus = (int)ENSanctioningStatus.Pending, NewStatusName = "Pending"},
                new SanctionClass{ NewStatus = (int)ENSanctioningStatus.Approved, NewStatusName = "Approved"},
                new SanctionClass{ NewStatus = (int)ENSanctioningStatus.Rejected, NewStatusName = "Rejected"},
                new SanctionClass{ NewStatus = (int)ENSanctioningStatus.None, NewStatusName = "None"}
            };
            col_SanctionStatus.DataSource = masterValues;
            col_SanctionStatus.DisplayMember = "NewStatusName";
            col_SanctionStatus.ValueMember = "NewStatus";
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
            short iUsrLevel = (short)GlobalFunctions.iUsrSanctionLevel;
            entSanctionLists = (from hdr in db.SalesEstimationHDRs
                                    join dtl in db.SalesEstimationDTLs
                                    on hdr.id equals dtl.FK_SalesEstimationHDRID into ghdrdtl
                                    where (EntityFunctions.TruncateTime(hdr.VoucherDate) >= EntityFunctions.TruncateTime(dtFrom.Value)
                                     && EntityFunctions.TruncateTime(hdr.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                                      && ((col_Sanctioned.Visible && hdr.Sanctioned == false) ||
                                                (!col_Sanctioned.Visible && (
                                                hdr.SanctioningStatus == (short)ENSanctioningStatus.Pending && hdr.SanctioningLevel == iUsrLevel || 
                                                hdr.SanctioningStatus == (short)ENSanctioningStatus.Approved && hdr.SanctioningLevel == iUsrLevel - 1 ||
                                                hdr.SanctioningStatus == (short)ENSanctioningStatus.Rejected && hdr.SanctioningLevel == iUsrLevel + 1))
                                                )
                                        && (iPartyID != 0 ? (hdr.FK_CashAccountID == iPartyID) : true)
                                       && (txtVoucherNo.Text != "" ? (hdr.VoucherNo == txtVoucherNo.Text) : true)
                                   && (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)hdr.LocationID))
                                    join cash in db.AccountLedgers on hdr.FK_CashAccountID equals cash.id 
                                    join usr in db.LoginUsers on hdr.LoginUserID equals usr.id
                                    select new SanctionClass()
                                         {
                                             Id = hdr.id,
                                             VoucherNo = hdr.VoucherNo,
                                             VoucherDate = hdr.VoucherDate,
                                             Party = cash.LedgerName ,
                                             PartyName = hdr.PartysName,
                                             DcVoucherAmount = hdr.GrandTotal,
                                             Sanctioned = hdr.Sanctioned,
                                             CurrentStatus = (short)hdr.SanctioningStatus,
                                             CurrentUser = usr.UserName,
                                             NewStatus = (short)ENSanctioningStatus.None
                                    }).ToList();
            entSanctionLists.ForEach(x =>
            {
                x.CurrentStatusName = aniHelper.GetSanctioningStatusName((ENSanctioningStatus)x.CurrentStatus);
            });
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
                entSalesEstimationHDR = db.SalesEstimationHDRs.Where(x => x.id == obj.Id).Single();
                SalesEstimationView frm = new SalesEstimationView();
                frm.Show();
                frm.ReLoadData(entSalesEstimationHDR.id);
                frm.onPopulate();

            }
        }
        private void ApplyGridStyle()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.SalesEstimation).Single().NoofDecimals.ToString2();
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
            this.Text = MessageKeys.MsgSalesEstimation;
            entCashorParty = aniHelper.GetCashorPartyEntity(db);
            CommonLibClasses objLib = new CommonLibClasses();
            objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
            PopulateStatus();
            chkallparty.Checked = true;
            col_Sanctioned.Visible = true;// !GlobalFunctions.blnMultiSanctioningLevel;
            col_SanctionStatus.Visible = !col_Sanctioned.Visible;
            col_CurrentStatus.Visible = !col_Sanctioned.Visible;
            col_CurrentUser.Visible = !col_Sanctioned.Visible;
            chkSelectAll.Visible = col_Sanctioned.Visible;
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
                if (col_Sanctioned.Visible)
                {
                    if (sanClass.Sanctioned.toBool())
                    {
                        entSalesEstimationHDR = db.SalesEstimationHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
                        entSalesEstimationHDR.Sanctioned = true;
                        entSalesEstimationHDR.LoginUserID = GlobalFunctions.LoginUserID;

                        db.ObjectStateManager.ChangeObjectState(entSalesEstimationHDR, System.Data.EntityState.Modified);
                        db.SaveChanges();
                    }
                }
                else
                {
                    if (sanClass.NewStatus != (short)ENSanctioningStatus.None)// data changed
                    {
                        entSalesEstimationHDR = db.SalesEstimationHDRs.Where(x => x.id == sanClass.Id).SingleOrDefault();
                        entSalesEstimationHDR.SanctioningStatus = sanClass.NewStatus;
                        entSalesEstimationHDR.SanctioningLevel = (short)GlobalFunctions.iUsrSanctionLevel;
                        entSalesEstimationHDR.Sanctioned = entSalesEstimationHDR.SanctioningStatus == (short)ENSanctioningStatus.Approved
                                && entSalesEstimationHDR.SanctioningLevel == GlobalFunctions.strSanctioningLevelLimit.ToInt16();
                        entSalesEstimationHDR.LoginUserID = GlobalFunctions.LoginUserID;
                        db.ObjectStateManager.ChangeObjectState(entSalesEstimationHDR, System.Data.EntityState.Modified);
                        db.SaveChanges();
                    }
                }
                
            }
           
        }





        #endregion

        #region AccountPosting




        #endregion

        private void chkallparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbParty.Enabled = !chkallparty.Checked;
        }
    }
}
