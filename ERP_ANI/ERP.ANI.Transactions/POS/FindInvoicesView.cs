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
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
namespace atACC.ANI.Transactions
{
    public partial class FindInvoicesView : FormBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<POSFind> entPOSFinds;
        EnSaveType saveType;
        string NumberFormat;
        #endregion
        #region Constructor
        public FindInvoicesView(EnSaveType _saveType)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            saveType = _saveType;
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            col_BillAmount.DefaultCellStyle.Format = NumberFormat;
            col_BillAmount.DefaultCellStyle.Alignment =DataGridViewContentAlignment.MiddleRight;
            col_Table.Visible = GlobalFunctions.blnPOSForRestaurants;
        }
        #endregion
        #region Public Properties
        public int SelectedID { get; set; }
        #endregion
        #region Private Methods
        private void FilterBinding()
        {
            decimal dcmBillAmount = txtItemSearch.Text.ToDecimal();
            bs.DataSource= entPOSFinds.Where(x => x.VoucherNo.ToUpper().Contains(txtItemSearch.Text.ToUpper())
                || x.PartyName.ToUpper().Contains(txtItemSearch.Text.ToUpper())
                || x.CashorParty.ToUpper().Contains(txtItemSearch.Text.ToUpper())
                || x.BillAmount==dcmBillAmount
                ).ToList();
        }
        private void BindGrid()
        {
            dgDetail.AutoGenerateColumns = false;
            dgDetail.DataSource = null;
            bs.DataSource = null;
            bs.DataSource = entPOSFinds;
            dgDetail.DataSource = bs;
        }
        private void LoadInvoices()
        {
            if (saveType == EnSaveType.Hold)
            {
                entPOSFinds = (from pos in db.POSHDRs
                               join cust in db.AccountLedgers on
                               pos.FK_CashAccountID equals cust.id
                               where (EntityFunctions.TruncateTime(pos.VoucherDate)
                       >= EntityFunctions.TruncateTime(dtFrom.Value) &&
                       EntityFunctions.TruncateTime(pos.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                       && ((GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)pos.LocationID)))
                       && (GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions == false || pos.LoginUserID == GlobalFunctions.LoginUserID)
                       && pos.HoldStatus == true
                       && pos.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                               select new POSFind
                               {
                                   id = pos.id,
                                   VoucherNo = pos.VoucherNo,
                                   VoucherDate = pos.VoucherDate,
                                   CashorParty = cust.LedgerName,
                                   PartyName = pos.PartysName,
                                   BillAmount = pos.GrandTotal,
                                   TableID = pos.FK_Table
                               }
                    ).OrderByDescending(x => x.id).ToList();
                if(GlobalFunctions.blnPOSForRestaurants)
                {
                    List<MasterValue> mvTables = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.POSTables).ToList();
                    var dtl = (from pos in entPOSFinds
                               join tbl in mvTables on pos.TableID equals tbl.id
                               select new { pos, tbl }).ToList();
                    dtl.ForEach(x => x.pos.TableName = x.tbl.Name);
                }
                this.Text = MessageKeys.MsgFindHoldedRecords;
            }
            else
            {
                entPOSFinds = (from pos in db.POSHDRs
                               join cust in db.AccountLedgers on
                               pos.FK_CashAccountID equals cust.id
                               where (EntityFunctions.TruncateTime(pos.VoucherDate)
                       >= EntityFunctions.TruncateTime(dtFrom.Value) &&
                       EntityFunctions.TruncateTime(pos.VoucherDate) <= EntityFunctions.TruncateTime(dtTo.Value))
                       && ((GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)pos.LocationID)))
                       && pos.HoldStatus == false
                       && pos.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                               select new POSFind
                               {
                                   id = pos.id,
                                   VoucherNo = pos.VoucherNo,
                                   VoucherDate = pos.VoucherDate,
                                   CashorParty = cust.LedgerName,
                                   PartyName = pos.PartysName,
                                   BillAmount = pos.GrandTotal
                               }
                    ).OrderByDescending(x => x.id).ToList();
                this.Text = MessageKeys.MsgFindInvoices;
            }
        }
        #endregion
        #region Form Events
        private void FindInvoicesView_Load(object sender, EventArgs e)
        {
            dtFrom.Value = DateTime.Now.AddMonths(-1);
            dtTo.Value = DateTime.Now;
           
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (dgDetail.CurrentRow.DataBoundItem != null)
            {
                if (GlobalFunctions.blnAdminVerificationForEditPOSInvoice && GlobalFunctions.LoginUserID != (int)ENLoginUser.Admin && saveType != EnSaveType.Hold)
                {
                    atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
                    if (frmAdm.ShowDialog() == DialogResult.OK)
                    {
                        if (frmAdm.blnSuccess)
                        {
                            POSFind posfind = (POSFind)dgDetail.CurrentRow.DataBoundItem;
                            SelectedID = posfind.id;
                            this.DialogResult = DialogResult.OK;
                        }
                        else
                        {
                            return;
                        }
                    }
                }
                else 
                {
                    POSFind posfind = (POSFind)dgDetail.CurrentRow.DataBoundItem;
                    SelectedID = posfind.id;
                    this.DialogResult = DialogResult.OK;
                }
              
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        #endregion

        private void dgDetail_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            btnOK_Click(sender, e);
        }

        private void txtItemSearch_TextChanged(object sender, EventArgs e)
        {
            FilterBinding();
        }

        private void FindInvoicesView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
        }

        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
            LoadInvoices();
            BindGrid();
        }

        private void dtTo_ValueChanged(object sender, EventArgs e)
        {
            LoadInvoices();
            BindGrid();
        }
    }
}
