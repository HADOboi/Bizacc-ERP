using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
namespace atACC.ANI.Transactions.WAC.SubForms
{
    public partial class WACAdjustment : FormBase
    {
        #region Private Variables
        List<WacAdjustment> entWACAdjustments;
        List<AccountLedger> entAccounts;
        List<MasterValue> entAddorLess;
        List<AccountLedger> entCashorParty;
        List<CurrencyClass> entCurrencys;
        string NumberFormat;
        ANIHelper aniHelper;
        atACCContextEntities db;
        DataGridViewTextBoxEditingControl textbox;
        DataGridViewComboBoxEditingControl cb;
        string sKeyChar = "";
        List<Slab> entVATSlabs;
        #endregion
        #region Cunstructor
        public WACAdjustment(List<WacAdjustment> _entWACAdjustments, string _NumberFormat, List<AccountLedger> _entAccounts, List<MasterValue> _entAddorLess)
        {
            InitializeComponent();
            dgAdjustment.sGridID = "60431B53-29C5-4985-8BF1-E438D96E790C";
            db = atContext.CreateContext();
           
           NumberFormat = _NumberFormat;
           entWACAdjustments = _entWACAdjustments;
           entAccounts = _entAccounts;
           entAddorLess = _entAddorLess;
           aniHelper = new ANIHelper();
           entCashorParty = aniHelper.GetCashorSuppierEntity(db);
           entCashorParty = entCashorParty.Union(aniHelper.GetAccountLedgers((int)ENAccountGroups.Banks)).ToList();
           entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
            entVATSlabs = db.Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).OrderBy(x => x.Name).ToList();
            PopulateCombos();
           InitGridColumns();
           BindGrid();
           CalcTotal();
           SelectLastRowOfGrid();
        }
        #endregion      
        #region Private Method
        private void CancelClick()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                entWACAdjustments.Clear();
                BindGrid();
                dgAdjustment.Focus();
                dgAdjustment.Rows[0].Cells[0].Selected = true;
                dgAdjustment.CurrentCell = dgAdjustment.Rows[0].Cells[0];

            }
        }
        private bool ValidateAdjustment()
        {
            try
            {
                foreach (DataGridViewRow drow in dgAdjustment.Rows)
                {
                    drow.ErrorText = string.Empty;
                    WacAdjustment WACAdjustment = (WacAdjustment)drow.DataBoundItem;
                    if (WACAdjustment != null)
                    {
                        if (WACAdjustment.FK_MVAddorLess == null) { drow.ErrorText = MessageKeys.MsgAddorLessMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[0]; return false; }
                        if (WACAdjustment.FK_AccountID == null) { drow.ErrorText = MessageKeys.MsgAccountMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[1]; return false; }
                        if (WACAdjustment.Value.ToDouble() == 0) { drow.ErrorText = MessageKeys.MsgValueMustBeEntered; dgAdjustment.CurrentCell = drow.Cells[2]; return false; }
                        if (WACAdjustment.FK_CashorPartyID == null) { drow.ErrorText = MessageKeys.MsgPartyorCashMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[1]; return false; }
                        if (GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                        {
                            if (WACAdjustment.FK_CurrencyHDRID == null) { drow.ErrorText = MessageKeys.MsgCurrencyMustBeSelected; dgAdjustment.CurrentCell = drow.Cells[1]; return false; }
                            if (WACAdjustment.ExRate.ToDouble() == 0) { drow.ErrorText = MessageKeys.MsgExchangeRate+MessageKeys.MsgMustBeEntered; dgAdjustment.CurrentCell = drow.Cells[2]; return false; }
                        }
                    }
                }
                return true;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private void OkClick()
        {
            if (ValidateAdjustment())
            {
                this.DialogResult = DialogResult.OK;
            }
        }
        private void PopulateCombos()
        {
            col_AddorLess.DataSource = null;
            col_AddorLess.DataSource = entAddorLess;
            col_AddorLess.DisplayMember = "Name";
            col_AddorLess.ValueMember = "id";
            col_Account.DataSource = null;
            col_Account.DataSource = entAccounts;
            col_Account.DisplayMember = "LedgerName";
            col_Account.ValueMember = "id";
            col_Party.DataSource = null;
            col_Party.DataSource = entCashorParty;
            col_Party.DisplayMember = "LedgerName";
            col_Party.ValueMember = "id";
            col_Currency.DataSource = null;
            col_Currency.DataSource = entCurrencys;
            col_Currency.DisplayMember = "CurrencyName";
            col_Currency.ValueMember = "id";

            col_VATSlab.DisplayMember = "Name"; col_VATSlab.ValueMember = "id"; col_VATSlab.DataSource = entVATSlabs;
        }
        private WacAdjustment getCurrent()
        {
            try
            {
                if (dgAdjustment.CurrentRow != null)
                {
                    WacAdjustment wacAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                    return wacAdj;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void CalcRowAmount()
        {
            WacAdjustment wacAdj = getCurrent();
            if (GlobalFunctions.blnInclusiveRateInWAC)
            {
                CalculateInclusiveAmount(wacAdj);
            }
            TaxCalculations(wacAdj);
        }
        private void CalculateInclusiveAmount(WacAdjustment wacAdj)
        {
            if (wacAdj == null) { return; }
            if (wacAdj.FK_AccountID == null) { return; }
            //Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab;
            Slab  VATSlab;
            decimal dcTotalTaxPercentage = 0;
            //Tax1Slab = entTAX1Slabs.Where(x => x.id == wacAdjustment.FK_TAX1SlabID).SingleOrDefault();
            //Tax2Slab = entTAX2Slabs.Where(x => x.id == wacAdjustment.FK_TAX2SlabID).SingleOrDefault();
            //Tax3Slab = entTAX3Slabs.Where(x => x.id == wacAdjustment.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == wacAdj.FK_VATSlabID).SingleOrDefault();
            //GSTSlab = entGSTSlabs.Where(x => x.id == wacAdjustment.FK_GSTSlabID).SingleOrDefault();
            //if (Tax1Slab != null && Tax1Slab.isInclusive.toInt32() == 1)
            //{
            //    dcTotalTaxPercentage = dcTotalTaxPercentage + Tax1Slab.Value.ToDecimal();
            //}
            //if (Tax2Slab != null && Tax2Slab.isInclusive.toInt32() == 1)
            //{
            //    dcTotalTaxPercentage = dcTotalTaxPercentage + Tax2Slab.Value.ToDecimal();
            //}
            //if (Tax3Slab != null && Tax3Slab.isInclusive.toInt32() == 1)
            //{
            //    dcTotalTaxPercentage = dcTotalTaxPercentage + Tax3Slab.Value.ToDecimal();
            //}
            if (VATSlab != null && VATSlab.isInclusive.toInt32() == 1)
            {
                dcTotalTaxPercentage = dcTotalTaxPercentage + VATSlab.Value.ToDecimal();
            }
            //if (GSTSlab != null && GSTSlab.isInclusive.toInt32() == 1)
            //{
            //    dcTotalTaxPercentage = dcTotalTaxPercentage + GSTSlab.Value.ToDecimal();
            //}
            if (dcTotalTaxPercentage > 0)
            {
                wacAdj.Value = (wacAdj.InclusiveValue * 100) / (100 + dcTotalTaxPercentage);
            }
        }
        private void TaxCalculations(WacAdjustment wacAdj)
        {
            decimal dcTaxableAmount;
            if (wacAdj == null) { return; }
            //if (cmbPaymentType.SelectedValue == null) { return; }
            initRowDTL(wacAdj);
            if (wacAdj.FK_AccountID == null) { return; }
            //Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab;
            Slab VATSlab;
            dcTaxableAmount = (wacAdj.Value).ToDecimal();
            //Tax1Slab = entTAX1Slabs.Where(x => x.id == wacAdj.FK_TAX1SlabID).SingleOrDefault();
            //Tax2Slab = entTAX2Slabs.Where(x => x.id == wacAdj.FK_TAX2SlabID).SingleOrDefault();
            //Tax3Slab = entTAX3Slabs.Where(x => x.id == wacAdj.FK_TAX3SlabID).SingleOrDefault();
            VATSlab = entVATSlabs.Where(x => x.id == wacAdj.FK_VATSlabID).SingleOrDefault();
            //GSTSlab = entGSTSlabs.Where(x => x.id == wacAdj.FK_GSTSlabID).SingleOrDefault();
            wacAdj.NetAmount = dcTaxableAmount;
            //if (Tax1Slab != null)
            //{
            //    wacAdj.TAX1Percentage = Tax1Slab.Value;
            //    wacAdj.TAX1Amount = dcTaxableAmount * wacAdj.TAX1Percentage / 100;
            //    wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.TAX1Amount;
            //}
            //if (Tax2Slab != null)
            //{
            //    wacAdj.TAX2Percentage = Tax2Slab.Value;
            //    wacAdj.TAX2Amount = dcTaxableAmount * wacAdj.TAX2Percentage / 100;
            //    wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.TAX2Amount;
            //}
            //if (Tax3Slab != null)
            //{
            //    wacAdj.TAX3Percentage = Tax2Slab.Value;
            //    wacAdj.TAX3Amount = dcTaxableAmount * wacAdj.TAX3Percentage / 100;
            //    wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.TAX3Amount;
            //}
            if (VATSlab != null)
            {
                wacAdj.VATPerc = VATSlab.Value;
                wacAdj.VATAmount = dcTaxableAmount * wacAdj.VATPerc / 100;
                wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.VATAmount;
            }
            //if (GSTSlab != null)
            //{
            //    if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTIntraStateB2BUnreg)
            //    {
            //        wacAdj.CGSTPercentage = GSTSlab.Value / 2;
            //        wacAdj.SGSTPercentage = GSTSlab.Value / 2;

            //        wacAdj.CGSTAmount = dcTaxableAmount * wacAdj.SGSTPercentage / 100;
            //        wacAdj.SGSTAmount = dcTaxableAmount * wacAdj.SGSTPercentage / 100;
            //        wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.CGSTAmount + wacAdj.SGSTAmount;
            //    }
            //    else if (cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2B || cmbPaymentType.SelectedValue.ToString().ToInt32() == (int)ENMVMTPaymentType.GSTInterStateB2BUnreg)
            //    {
            //        wacAdj.IGSTPercentage = GSTSlab.Value;
            //        wacAdj.IGSTAmount = dcTaxableAmount * wacAdj.IGSTPercentage / 100;
            //        wacAdj.NetAmount = wacAdj.NetAmount + wacAdj.IGSTAmount;
            //    }
            //}


        }
        private void initRowDTL(WacAdjustment wacAdj)
        {
            wacAdj.Tax1Perc = 0;
            wacAdj.Tax2Perc = 0;
            wacAdj.Tax3Perc = 0;
            wacAdj.VATPerc = 0;
            wacAdj.SGSTPerc = 0;
            wacAdj.IGSTPerc = 0;
            wacAdj.CGSTPerc = 0;
            wacAdj.NetAmount = 0;
            wacAdj.Tax1Amount = 0;
            wacAdj.Tax2Amount = 0;
            wacAdj.Tax3Amount = 0;
            wacAdj.VATAmount = 0;
            wacAdj.CGSTAmount = 0;
            wacAdj.SGSTAmount = 0;
            wacAdj.IGSTAmount = 0;


        }
        private void InitGridColumns()
        {
            col_VATSlab.Visible = col_NetAmount.Visible = GlobalFunctions.blnVAT;
            //col_InclusiveValue.Visible = GlobalFunctions.blnInclusiveRateInWAC;
            col_Currency.Visible = col_ExRate.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
            col_DueDays.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.DueDaysForPayables);

            foreach (DataGridViewColumn col in dgAdjustment.Columns)
            {
                if (col.Visible && col.Width < 100)
                    col.Width = 100;
            }
        }
        private void BindGrid()
        {
            col_Value.DefaultCellStyle.Format = NumberFormat;
            col_ExRate.DefaultCellStyle.Format = NumberFormat;
            col_InclusiveValue.DefaultCellStyle.Format = NumberFormat;
            col_NetAmount.DefaultCellStyle.Format = NumberFormat;
            dgAdjustment.AutoGenerateColumns = false;
            bindAdjustment.DataSource = null;
            bindAdjustment.DataSource = entWACAdjustments;
            dgAdjustment.DataSource = null;
            dgAdjustment.DataSource = bindAdjustment;
        }
        private void SelectLastRowOfGrid()
        {
            if (dgAdjustment.Rows.Count > 1)
            {
                dgAdjustment.ClearSelection();
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
                SendKeys.Send("{Tab}");
                dgAdjustment.Focus();
                dgAdjustment.Rows[0].Cells[0].Selected = true;
                dgAdjustment.CurrentCell = dgAdjustment.Rows[0].Cells[0];
            }

        }
        private void CalcTotal()
        {

            decimal dblAdd = (entWACAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => x.Value *( x.ExRate?? 1)).ToDecimal());
            decimal dblLess = entWACAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => x.Value *(x.ExRate?? 1)).ToDecimal();
            lbltotal.Value = dblAdd - dblLess;

            decimal dblNetAdd = (entWACAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Add).Sum(x => (x.NetAmount ?? x.Value) * (x.ExRate ?? 1)).ToDecimal());
            decimal dblNetLess = entWACAdjustments.Where(x => x.FK_MVAddorLess == (int)ENMVAddorLess.Less).Sum(x => (x.NetAmount ?? x.Value) * (x.ExRate ?? 1)).ToDecimal();
            lblNetTotal.Value = dblNetAdd - dblNetLess;
        }
        #endregion
        #region Form Event
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClick();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            OkClick();
        }
        private void dgAdjustment_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                 textbox = (DataGridViewTextBoxEditingControl)e.Control;
                 if (textbox != null)
                 {
                     textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                 }
            }
            else if (e.Control is DataGridViewComboBoxEditingControl)
            {
                cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDown;
                    cb.AutoCompleteMode = AutoCompleteMode.Suggest;

                }
            }
            
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Value.Name || dgAdjustment.CurrentCell.OwningColumn.Name == col_InclusiveValue.Name || dgAdjustment.CurrentCell.OwningColumn.Name == col_DueDays.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }            
        }
       
        
        private void bindAdjustment_AddingNew(object sender, AddingNewEventArgs e)
        {
            if (dgAdjustment.Rows.Count == bindAdjustment.Count)
            {
                bindAdjustment.RemoveAt(bindAdjustment.Count - 1);
            }
        }
        private void dgAdjustment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgAdjustment.CurrentCell.OwningColumn.Name == col_AddorLess.Name)
            {
                decimal dmlValue = 0M;
                WacAdjustment entWACAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (entWACAdj != null)
                {
                    entWACAdj.Value = dmlValue;
                    entWACAdj.DueDays = 0;
                    if (entWACAdj.VoucherDate == null)
                    {
                        entWACAdj.VoucherDate = DateTime.Now.Date;
                    }
                    dgAdjustment.Refresh();
                }
            }
            else if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Party.Name)
            {
                WacAdjustment entWACAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (entWACAdj != null)
                {
                    int iPartyAccountID = (int)entWACAdj.FK_CashorPartyID;
                    AccountLedger party = db.AccountLedgers.Where(x => x.id == iPartyAccountID).SingleOrDefault();
                    if (party != null)
                    {
                        if (party.id != 10)
                        {
                            int iselectedcurrency = (int)party.FK_CurrencyHDRID;
                            entWACAdj.FK_CurrencyHDRID = iselectedcurrency;
                            entWACAdj.ExRate = aniHelper.getExchangeRate(iselectedcurrency);
                        }
                        else
                        {
                            int iselectedcurrency = GlobalFunctions.CompanyCurrencyID;
                            entWACAdj.FK_CurrencyHDRID = iselectedcurrency;
                            entWACAdj.ExRate = aniHelper.getExchangeRate(iselectedcurrency);
                        }
                       
                        dgAdjustment.Refresh();

                    }
                }
            }
            else if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Currency.Name)
            {

                WacAdjustment entWACAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (entWACAdj != null)
                {
                    int iselectedcurrency = (int)entWACAdj.FK_CurrencyHDRID;
                    entWACAdj.ExRate = aniHelper.getExchangeRate(iselectedcurrency);
                    dgAdjustment.Refresh();
                }
            }
            if (dgAdjustment.CurrentCell.OwningColumn.Name == col_InclusiveValue.Name)
            {
                WacAdjustment entWACAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (entWACAdj != null)
                {
                    entWACAdj.Value = entWACAdj.InclusiveValue;
                }
            }
            if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Value.Name)
            {
                WacAdjustment entWACAdj = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (entWACAdj != null)
                {
                    entWACAdj.InclusiveValue = entWACAdj.Value;
                }
            }
            CalcRowAmount();
            CalcTotal();
        }
        private void dgAdjustment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgAdjustment.CurrentRow.DataBoundItem != null)
            {
                dgAdjustment.CurrentRow.ErrorText = string.Empty;
                WacAdjustment wacAdjustment = (WacAdjustment)dgAdjustment.CurrentRow.DataBoundItem;
                if (dgAdjustment.CurrentCell.OwningColumn.Name == col_Value.Name && !col_InclusiveValue.Visible)
                {
                    if (e.FormattedValue.ToString().ToDouble() == 0)
                    {
                        dgAdjustment.CurrentRow.ErrorText = MessageKeys.MsgValueMustBeEntered;
                        e.Cancel = true;
                    }
                }
                else if (dgAdjustment.CurrentCell.OwningColumn.Name == col_InclusiveValue.Name)
                {
                    if (e.FormattedValue.ToString().ToDouble() == 0)
                    {
                        dgAdjustment.CurrentRow.ErrorText = MessageKeys.MsgValueMustBeEntered;
                        e.Cancel = true;
                    }
                }
                else if (dgAdjustment.CurrentCell.OwningColumn.Name == col_VoucherDate.Name)
                {
                    if (e.FormattedValue.ToString() == string.Empty)
                    {
                        dgAdjustment.CurrentRow.ErrorText = MessageKeys.MsgVoucherDate + MessageKeys.MsgMustBeEntered;
                        e.Cancel = true;
                    }
                }
                if (GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                {
                    if (dgAdjustment.CurrentCell.OwningColumn.Name == col_ExRate.Name)
                    {
                        if (e.FormattedValue.ToString().ToDouble() == 0)
                        {
                            dgAdjustment.CurrentRow.ErrorText = MessageKeys.MsgValueMustBeEntered;
                            e.Cancel = true;
                        }
                    }
                }
            }
        }
        private void dgAdjustment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        private void WACAdjustment_FormClosing(object sender, FormClosingEventArgs e)
        {
            entWACAdjustments.RemoveAll(x => x.FK_MVAddorLess == null);
            entWACAdjustments.RemoveAll(x => x.FK_AccountID == null);
            entWACAdjustments.RemoveAll(x => x.Value == null);
            entWACAdjustments.RemoveAll(x => x.FK_CashorPartyID == null);
            entWACAdjustments.RemoveAll(x => x.DueDays == null);
            if (GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
            {
                entWACAdjustments.RemoveAll(x => x.FK_CurrencyHDRID == null);
                entWACAdjustments.RemoveAll(x => x.ExRate == null);
            }
            if (!ValidateAdjustment())
            {
                e.Cancel = true;
            }
            BindGrid();
        }
        private void dgAdjustment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcTotal();
        }
        #endregion
    }
}
