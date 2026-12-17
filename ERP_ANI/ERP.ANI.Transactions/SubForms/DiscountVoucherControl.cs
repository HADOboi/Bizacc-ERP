using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCORM;
using atACC.ANI.Transactions.SubForms;

namespace atACC.ANI.Transactions
{
    public partial class DiscountVoucherControl : UserControl
    {
        #region Private Variables
        string _sNumberFormat;
        int? _TransTypeID;
        string _VoucherNo;
        #endregion
        public DiscountVoucherControl()
        {
            InitializeComponent();
        }

        #region Public Properties
        public int? DiscountVoucherID { get { return (int?)txtMobile.Tag; } set { txtMobile.Tag = value; } }
        public decimal? Discount { get { return txtDiscount.Value; } set { txtDiscount.Value = (decimal)value; } }
        public string Format { set { txtAvailableDiscount.Format = txtDiscount.Format = _sNumberFormat = value; } }
        public event KeyEventHandler DiscountChanged;
        #endregion

        #region Events
        private void txtMobile_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter || e.KeyChar == (char)Keys.Tab) { return; }
            e.Handled = true;
            DiscountVoucherSearchView frm = new DiscountVoucherSearchView(txtMobile.GetCharInsertText(e.KeyChar));
            frm.StartPosition = FormStartPosition.CenterScreen;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ReloadDiscountVoucherDetails(frm.SelectedDiscountVoucherID);
                txtDiscount.Focus();
            }
        }

        private void btnNewCustomer_Click(object sender, EventArgs e)
        {
            DiscountVoucherView discountVoucherView = new DiscountVoucherView("", false);
            if (discountVoucherView.ShowDialog() == DialogResult.OK)
            {
                ReloadDiscountVoucherDetails(discountVoucherView.iCurrentDiscountVoucherID);
                txtDiscount.Focus();
            }
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            DiscountVoucherHistoryView view = new DiscountVoucherHistoryView(txtMobile.Tag.ToInt32(), _sNumberFormat, _TransTypeID, _VoucherNo);
            view.ShowDialog();
        }
        private void txtDiscount_KeyUp(object sender, KeyEventArgs e)
        {
            DiscountChanged(sender, e);
        }
        #endregion

        #region Private Methods
        private void ReloadDiscountVoucherDetails(int iDiscountVoucherID)
        {
            using (atACCContextEntities db = atContext.CreateContext())
            {
                DiscountVoucher discountVoucher = db.DiscountVouchers.Where(x => x.id == iDiscountVoucherID).SingleOrDefault();
                if (discountVoucher != null)
                {
                    txtMobile.Text = discountVoucher.MobileNo;
                    txtMobile.Tag = iDiscountVoucherID;
                    txtAvailableDiscount.Value = discountVoucher.Value.ToDecimal();
                    List<DiscountVoucherTransaction> transactions =
                                                db.DiscountVoucherTransactions.Where(x =>
                                                    x.FK_DiscountVoucherID == iDiscountVoucherID &&
                                                    !(x.FK_TransactionTypeID == _TransTypeID && x.VoucherNo == _VoucherNo)).ToList();
                    if (transactions != null)
                    {
                        txtAvailableDiscount.Value += transactions.Sum(x => x.Value).ToDecimal();
                    }

                }
            }
        }
        #endregion

        #region Public Methods
        public void ReloadData(DiscountVoucherTransaction transaction)
        {
            if (transaction != null)
            {
                _TransTypeID = transaction.FK_TransactionTypeID ;
                _VoucherNo = transaction.VoucherNo;
                if (transaction.FK_DiscountVoucherID != null)
                {
                    ReloadDiscountVoucherDetails(transaction.FK_DiscountVoucherID.Value);
                    txtDiscount.Value = transaction.Value.ToDecimal()
                                    * (_TransTypeID == (int)ENMVMTTransactionType.SalesReturn ? 1 : -1);
                }
                else
                {
                    Clear();
                }
            }
        }
        public void Clear()
        {
            txtMobile.Tag = null;
            txtMobile.Clear();
            txtAvailableDiscount.Clear();
            txtDiscount.Clear();
            _TransTypeID = null;
            _VoucherNo = "";
        }
        public void SetFocus()
        {
            if(txtMobile.Enabled)
                txtMobile.Focus();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            foreach (Control control in this.Controls)
                control.Enabled = this.Enabled;

        }
        #endregion

    }
}
