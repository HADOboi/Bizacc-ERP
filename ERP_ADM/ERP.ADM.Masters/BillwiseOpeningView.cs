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
using System.Data.Objects;
using atACCFramework;
using System.Data.SqlClient;
using System.IO;
namespace atACC.ADM.Masters
{
    public partial class BillwiseOpeningView : FormBase
    {
        #region Constructor
        public BillwiseOpeningView(List<BillWiseOpening> _entBillWiseOpening,string sPartyName)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _anihelper = new ANIHelper();
            PopulateEntities();
            entBillwiseOpenings = _entBillWiseOpening;
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            lblName.Text = sPartyName;
            foreach (BillWiseOpening open in _entBillWiseOpening)
            {
                open.DebitCredit = _DebitTransactionTypes.Contains((int)open.FK_TransactionTypeID)
                                    ? MessageKeys.MsgDebit
                                    : MessageKeys.MsgCredit;
            }
            PopulateCombos();
            initGrid();
            BindGrid();
            CalcTotals();
        }
        #endregion

        #region Private Variable
        atACCContextEntities db;
        ANIHelper _anihelper;
        List<BillWiseOpening> entBillwiseOpenings;
        List<MasterValue> entTransactionTypes;
        List<int> _AvailableTransactionTypes;
        List<int> _DebitTransactionTypes;
        string m_NumberFormat;
        #endregion

        #region Public Properties
        public decimal dcmTotalBalance { get { return lblBalanceAmount.Value; } }
        public string strDebitCredit { get { return lblDebitCredit.Text; } }
        #endregion

        #region Private Methods
        private void initGrid()
        {
            colBillAmount.DefaultCellStyle.Format = m_NumberFormat;
            colBalanceAmount.DefaultCellStyle.Format = m_NumberFormat;
            lblBillAmount.Format = m_NumberFormat;
            lblBalanceAmount.Format = m_NumberFormat;

        }
     
        private void PopulateEntities()
        {
            try
            {
                _AvailableTransactionTypes = new List<int>();
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_Purchase);
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_PurchaseReturn);
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_Sales);
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_SalesReturn);
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_ServicePurchase);
                _AvailableTransactionTypes.Add((int)ENMVMTTransactionType.OB_ServiceSales);

                _DebitTransactionTypes = new List<int>();
                _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_PurchaseReturn);
                _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_Sales);
                _DebitTransactionTypes.Add((int)ENMVMTTransactionType.OB_ServiceSales);
                entTransactionTypes = db.MasterValues.Where(x => _AvailableTransactionTypes.Contains(x.id)).OrderBy(x => x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                colTransaction.DisplayMember = "Name";
                colTransaction.ValueMember = "id";
                colTransaction.DataSource = entTransactionTypes;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                dgDetails.DataSource = null;
                bindBillwise.DataSource = null;
                bindBillwise.DataSource = entBillwiseOpenings;
                dgDetails.DataSource = bindBillwise;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcTotals()
        {
            try
            {
                lblBillAmount.Value = entBillwiseOpenings.Sum(x => (x.DebitCredit == MessageKeys.MsgCredit? -1 : 1) * x.BillAmount).ToDecimal();
                lblBalanceAmount.Value = entBillwiseOpenings.Sum(x => (x.DebitCredit == MessageKeys.MsgCredit ? -1 : 1) * x.BalanceAmount).ToDecimal();
                lblDebitCredit.Text = (lblBalanceAmount.Value < 0 ? MessageKeys.MsgCredit : MessageKeys.MsgDebit);
                lblBalanceAmount.Value = Math.Abs(lblBalanceAmount.Value);
                lblBillAmount.Value = Math.Abs(lblBillAmount.Value);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ValidateSave()
        {
            try
            {
                foreach (DataGridViewRow dgrow in dgDetails.Rows)
                {
                    dgrow.ErrorText = "";
                    BillWiseOpening _opening = (BillWiseOpening)dgrow.DataBoundItem;
                    if (_opening != null && _opening.FK_TransactionTypeID!= null)
                    {
                        string sCurrentVNo = _opening.VoucherNo;
                        if (_opening.BillAmount.ToDecimal() == 0)
                        {
                            dgrow.ErrorText = MessageKeys.MsgBillAmountCannotBeZero;
                            return false;
                        }
                        if (_opening.BalanceAmount.ToDecimal() == 0)
                        {
                            dgrow.ErrorText = MessageKeys.MsgBalanceAmountCannotBeZero;
                            return false;
                        }
                        if (_opening.VoucherNo == "" || _opening.VoucherNo == null)
                        {
                            dgrow.ErrorText = MessageKeys.MsgVoucherNumberCannotBeBlank;
                            return false;
                        }

                        int iTransactionTypeid = _opening.FK_TransactionTypeID.toInt32();
                        int iCount = entBillwiseOpenings.Where(x => x.VoucherNo == sCurrentVNo
                            && x.FK_TransactionTypeID == iTransactionTypeid).ToList().Count;
                        if (iCount > 1)
                        {
                            dgrow.ErrorText = MessageKeys.MsgDuplicateVoucherNumberNotAllowed;
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateSave()) { return; }
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            try
            {
                this.DialogResult = DialogResult.Cancel;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex == -1) { return; }
				BillWiseOpening billopen = (BillWiseOpening) dgDetails.CurrentRow.DataBoundItem;
				if(billopen != null)
				{
					if(billopen.VoucherDate == null)
					{
						billopen.VoucherDate = DateTime.Now.Date;
					}
				}
                if (dgDetails.CurrentCell.OwningColumn.Name == colBillAmount.Name)
                {
                    dgDetails.CurrentRow.Cells[colBalanceAmount.Name].Value = dgDetails.CurrentRow.Cells[colBillAmount.Name].Value;
                }
                if (dgDetails.CurrentCell.OwningColumn.Name == colTransaction.Name)
                {
                    dgDetails.CurrentRow.Cells[colDebitCredit.Name].Value = _DebitTransactionTypes.Contains(dgDetails.CurrentRow.Cells[colTransaction.Name].Value.ToInt32()) ? 
                                                                            MessageKeys.MsgDebit : MessageKeys.MsgCredit;
                }
                CalcTotals();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            try
            {
                dgDetails.CurrentRow.ErrorText = "";
                if (dgDetails.CurrentCell.OwningColumn.Name == colBalanceAmount.Name)
                {
                    if (e.FormattedValue.ToString().ToDecimal() == 0) { return; }
                    
                    if (e.FormattedValue.ToString().ToDecimal() > dgDetails.CurrentRow.Cells[colBillAmount.Name].Value.ToString().ToDecimal())
                    {
                        dgDetails.CurrentRow.ErrorText = MessageKeys.MsgBalanceAmountShouldNotBeGreaterThanBillAmount;
                        e.Cancel = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
			dgDetails.NotifyCurrentCellDirty(true);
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
            if (dgDetails.CurrentCell.OwningColumn.Name == colBalanceAmount.Name ||
                dgDetails.CurrentCell.OwningColumn.Name == colBillAmount.Name)
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
             (e.KeyChar != '.') && (e.KeyChar != '-'))
                {
                    e.Handled = true;
                }

                // only allow one decimal point
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
                {
                    e.Handled = true;
                }
                var textBox = (TextBox)sender;

                if (e.KeyChar == '-' && (textBox.SelectionStart != 0 || textBox.Text.Contains("-")))
                {
                    e.Handled = true;
                }
            }
        }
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
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            CalcTotals();
        }
        #endregion

        
    }
}
