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
using System.Reflection;
using System.Data.SqlClient;

namespace atACC.ServiceManagement
{
    public partial class FrmServiceDispatchPayment : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        List<MasterValue> entPaymentModes;
        List<MasterValue> entCardTypes;
        List<MasterValue> entInstrumentStatus;
        bool blnPartyUnderCashInHand;
        List<ServiceDispatchPayment> entDispatchPayments;
        decimal dcmGrandAmount;
        string NumberFormat;
        #endregion

        #region Constructor
        public FrmServiceDispatchPayment(List<ServiceDispatchPayment> _entDispatchPayments, decimal _dcmGrandAmount, string _NumberFormat, bool _blnPartyUnderCashInHand)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _entDispatchPayments.RemoveAll(x => x.Payment == null);
            entDispatchPayments = _entDispatchPayments;
            NumberFormat = _NumberFormat;
            dcmGrandAmount = _dcmGrandAmount;
            blnPartyUnderCashInHand = _blnPartyUnderCashInHand;
            LoadSettings();
            PopulateEntities();
            PopulateCombos();
            ApplyZeroToInstrumentTypeID();
            BindGrid();
            
            CalcTotals();
          
        }
        #endregion

        #region private Methods
        private void ApplyZeroToInstrumentTypeID()
        {
            foreach (ServiceDispatchPayment _DispatchPay in entDispatchPayments)
            {
                if (_DispatchPay.FK_MVInstrumentTypeID == null)
                {
                    _DispatchPay.FK_MVInstrumentTypeID = 0;
                }
            }
        }
        private void LoadSettings()
        {
            colAmount.DefaultCellStyle.Format = NumberFormat;
            lblPayments.Format = NumberFormat;
        }
        private void PopulateEntities()
        {


            List<int> excludeModes = new List<int>();
            excludeModes.Add((int)ENMVInstrumentType.DD);
            excludeModes.Add((int)ENMVInstrumentType.OnlineBanking);
            excludeModes.Add((int)ENMVInstrumentType.EWallet);
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CardTypes).OrderBy(x => x.Name).ToList();
         
            entInstrumentStatus = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentStatus).OrderBy(x => x.Name).ToList();
          
            
            entPaymentModes = new List<MasterValue>();
            if (blnPartyUnderCashInHand)
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType
                    && (!excludeModes.Contains(x.id))
                    ).OrderBy(x => x.Name).ToList();
            }
            else
            {
                entPaymentModes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentType).OrderBy(X => X.Name).ToList();
                MasterValue mvCash = new MasterValue();
                mvCash.Name = mvCash.Description = MessageKeys.MsgCash;
                mvCash.id = 0;
                entPaymentModes.Add(mvCash);
            }

        }
        private void PopulateCombos()
        {
            colCardType.DisplayMember = "Description";
            colCardType.ValueMember = "id";
            colCardType.DataSource = entCardTypes;
            colMode.DisplayMember = "Description";
            colMode.ValueMember = "id";
            colMode.DataSource = entPaymentModes;
            colInstrumentStatus.DataSource = entInstrumentStatus;
            colInstrumentStatus.DisplayMember = "Description";
            colInstrumentStatus.ValueMember = "id";
        }
        private void BindGrid()
        {
            dgPayment.AutoGenerateColumns = false;
            dgPayment.DataSource = null;
            bindPayment.DataSource = null;
            bindPayment.DataSource = entDispatchPayments;
            dgPayment.DataSource = bindPayment;
        }
        private void CalcTotals()
        {
            lblBillAmount.Value = dcmGrandAmount;
            if (entDispatchPayments!=null )
            lblPayments.Value = entDispatchPayments.Sum(x => x.Payment).ToDecimal();
            lblBalance.Value = lblBillAmount.Value - lblPayments.Value;

        }
        private bool ValidatePayment()
        {
            foreach (DataGridViewRow dgRow in dgPayment.Rows)
            {
                dgRow.ErrorText = "";
                ServiceDispatchPayment _PurchasePay = (ServiceDispatchPayment)dgRow.DataBoundItem;
                if (_PurchasePay != null && _PurchasePay.FK_MVInstrumentTypeID != null)
                {
                    if (_PurchasePay.Payment == null || _PurchasePay.Payment == 0)
                    {
                        dgRow.ErrorText = MessageKeys.MsgPaymentAmountCannotBeZero; dgPayment.CurrentCell = dgRow.Cells[colAmount.Name]; return false;
                    }
                    if (_PurchasePay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        if (_PurchasePay.InstrumentNo == null || _PurchasePay.InstrumentNo == "") { dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name]; return false; }
                    }
                    else if (_PurchasePay.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        if (_PurchasePay.InstrumentNo == null || _PurchasePay.InstrumentNo == "") { dgRow.ErrorText = MessageKeys.MsgInstrumentNumberMustBeEntered; dgPayment.CurrentCell = dgRow.Cells[colInstrumentNo.Name]; return false; }
                        if (_PurchasePay.FK_MVCardType == null) { dgRow.ErrorText = MessageKeys.MsgCardTypeMustBeSelected; dgPayment.CurrentCell = dgRow.Cells[colCardType.Name]; return false; }
                    }
                }
            }
            var grpResult = (from sp in entDispatchPayments
                             group sp by new
                             {
                                 sp.FK_MVInstrumentTypeID,
                                 sp.InstrumentNo
                             } into result
                             select new
                             {
                                 result.Key.FK_MVInstrumentTypeID,
                                 result.Key.InstrumentNo,
                                 result.ToList().Count
                             }).ToList();
            var Result2 = grpResult.Where(x => x.Count > 1).FirstOrDefault();
            if (Result2 != null)
            {
                atMessageBox.Show(MessageKeys.MsgInstrumentNumber + Result2.InstrumentNo + MessageKeys.MsgCannotBeDuplicated);
                return false;
            }
            return true;
        }
        #endregion

        #region Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OKClick();
           // if (!ValidatePayment()) { return; }
            this.DialogResult = DialogResult.OK;
        }

        private void OKClick()
        {
            dgPayment.EndEdit();
            foreach (ServiceDispatchPayment DispatchPay in entDispatchPayments)
            {
                if (DispatchPay.FK_MVInstrumentTypeID == 0)
                {
                    DispatchPay.isCash = true;
                    DispatchPay.FK_MVInstrumentTypeID = null;
                }
                else
                {
                    DispatchPay.isCash = false;
                }
            }
        }
        #endregion

        #region Form Event
        private void dgPayment_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void dgPayment_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
            {
                CalcTotals();
            }
            else if (dgPayment.CurrentCell.OwningColumn.Name == colMode.Name)
            {
                DataGridViewComboBoxCell cb = (DataGridViewComboBoxCell)dgPayment.Rows[e.RowIndex].Cells["colMode"];
            
                ServiceDispatchPayment pPayment = (ServiceDispatchPayment)dgPayment.CurrentRow.DataBoundItem;
                if (pPayment != null)
                {
                    if (pPayment.InstrumentDate == null)
                    {
                        pPayment.InstrumentDate = DateTime.Now.Date;
                    }
                  
                  

                }
            }
        }
        private void dgPayment_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void dgPayment_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (dgPayment.CurrentRow.DataBoundItem == null) { return; }
            ServiceDispatchPayment _PurchasePayment = (ServiceDispatchPayment)dgPayment.CurrentRow.DataBoundItem;
            if (dgPayment.CurrentCell.OwningColumn.Name == colCardType.Name)
            {
                if (_PurchasePayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
                {
                    e.Cancel = true;
                }
            }
            if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentDate.Name)
            {
                if (_PurchasePayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.Cheque)
                {
                    e.Cancel = true;
                }
            }
            if (dgPayment.CurrentCell.OwningColumn.Name == colInstrumentNo.Name)
            {
                if (_PurchasePayment.FK_MVInstrumentTypeID == 0)
                {
                    e.Cancel = true;
                }
            }
            if(dgPayment.CurrentCell.OwningColumn.Name==colInstrumentStatus.Name)
            {
                if (_PurchasePayment.FK_MVInstrumentTypeID != (int)ENMVInstrumentType.Cheque)
                {
                    e.Cancel = true;
                }
            }
        }
        private void dgPayment_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
            {
                decimal dcmPayments = 0;
             
                foreach (DataGridViewRow dgRow in dgPayment.Rows)
                {
                    if (dgRow.Cells[colMode.Name].Value != null)
                    {
                        if (dgRow.Index != dgPayment.CurrentRow.Index && dgRow.Cells[colAmount.Name].Value != null)
                        {
                            dcmPayments += dgRow.Cells[colAmount.Name].Value.ToString().ToDecimal();
                        }
                    }
                }
                decimal dcmNetPayment = dcmPayments + e.FormattedValue.ToString().ToDecimal();
                if (dcmNetPayment > dcmGrandAmount)
                {
                    dgPayment.CurrentRow.ErrorText = MessageKeys.MsgPaymentCannotBeGreaterThanBillAmount;
                    e.Cancel = true;
                }
            }

        }
        private void dgPayment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcTotals();
        }
        private void dgPayment_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                }
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgPayment.CurrentCell.OwningColumn.Name == colAmount.Name)
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
      
        private void btnClose_Click(object sender, EventArgs e)
        {
            OKClick();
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
        #endregion
    }
}
