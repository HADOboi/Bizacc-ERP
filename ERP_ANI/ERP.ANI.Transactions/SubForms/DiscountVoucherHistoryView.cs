using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
namespace atACC.ANI.Transactions
{
    public partial class DiscountVoucherHistoryView : FormBase
    {

        int _iDiscVoucherID;
        atACCContextEntities db;        
        List<DiscountVoucherHistoryClass> entDiscountVoucherHistory;
        int? _TransTypeID;
        string _VoucherNo;
        public DiscountVoucherHistoryView(int discVoucherID, string sNumberFormat, int? iTransTypeID, string sVoucherNo)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            _iDiscVoucherID = discVoucherID;
            _TransTypeID = iTransTypeID;
            _VoucherNo = sVoucherNo;
            fnPopulateHistory();
            fnBindGrid();
            colValue.DefaultCellStyle.Format = sNumberFormat;
            lblAvailable.Format = sNumberFormat;
        }
        private void fnPopulateHistory()
        {
            bool blnExludeTrans = false;
            List<DiscountVoucherHistoryClass> opening = (from dt in db.DiscountVouchers                                                                                                        
                                                    where dt.id == _iDiscVoucherID
                                                    select new DiscountVoucherHistoryClass()
                                                    {
                                                        TransactionType = MessageKeys.MsgOpeningBalance,
                                                        VoucherNo = "",
                                                        VoucherDate = GlobalFunctions.dtFinancialFromDate,
                                                        Value = dt.Value.Value,
                                                    }).ToList();

            blnExludeTrans = _TransTypeID == (int)ENMVMTTransactionType.Sales;
            List<DiscountVoucherHistoryClass> salesHist = (from dt in db.DiscountVoucherTransactions
                                                      join m in db.MasterValues on dt.FK_TransactionTypeID equals m.id
                                                      join h in db.SalesHDRs on dt.VoucherNo equals h.VoucherNo
                                                      where m.id == (int)ENMVMTTransactionType.Sales
                                                      && dt.FK_DiscountVoucherID == _iDiscVoucherID
                                                      && !(blnExludeTrans && dt.VoucherNo == _VoucherNo)
                                                      select new DiscountVoucherHistoryClass()
                                                      {
                                                          TransactionType = m.Description,
                                                          VoucherNo = h.VoucherNo,
                                                          VoucherDate = h.VoucherDate.Value,
                                                          Value = dt.Value.Value,
                                                      }).ToList();

            blnExludeTrans = _TransTypeID == (int)ENMVMTTransactionType.SalesReturn;
            List<DiscountVoucherHistoryClass> salesRetHist = (from dt in db.DiscountVoucherTransactions
                                                         join m in db.MasterValues on dt.FK_TransactionTypeID equals m.id
                                                         join h in db.SalesReturnHDRs on dt.VoucherNo equals h.VoucherNo
                                                         where m.id == (int)ENMVMTTransactionType.SalesReturn
                                                         && dt.FK_DiscountVoucherID == _iDiscVoucherID
                                                         && !(blnExludeTrans && dt.VoucherNo == _VoucherNo)
                                                         select new DiscountVoucherHistoryClass()
                                                         {
                                                             TransactionType = m.Description,
                                                             VoucherNo = h.VoucherNo,
                                                             VoucherDate = h.VoucherDate.Value,
                                                             Value = dt.Value.Value,
                                                         }).ToList();

            blnExludeTrans = _TransTypeID == (int)ENMVMTTransactionType.POS;
            List<DiscountVoucherHistoryClass> posHist = (from dt in db.DiscountVoucherTransactions
                                                    join m in db.MasterValues on dt.FK_TransactionTypeID equals m.id
                                                    join h in db.POSHDRs on dt.VoucherNo equals h.VoucherNo
                                                    where m.id == (int)ENMVMTTransactionType.POS
                                                    && dt.FK_DiscountVoucherID == _iDiscVoucherID
                                                    && !(blnExludeTrans && dt.VoucherNo == _VoucherNo)
                                                    select new DiscountVoucherHistoryClass()
                                                    {
                                                        TransactionType = m.Description,
                                                        VoucherNo = h.VoucherNo,
                                                        VoucherDate = h.VoucherDate.Value,
                                                        Value = dt.Value.Value,
                                                    }).ToList();

            entDiscountVoucherHistory = opening.Union(salesHist).Union(salesRetHist).Union(posHist).OrderBy(x => x.VoucherDate).ToList();
            fnBindGrid();
            lblAvailable.Value = entDiscountVoucherHistory.Sum(x => x.Value);
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;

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
        private void fnBindGrid()
        {
            dgHistory.AutoGenerateColumns = false;
            dgHistory.DataSource = null;
            bindHistory.DataSource = null;
            bindHistory.DataSource = entDiscountVoucherHistory;
            dgHistory.DataSource = bindHistory;
        }
        private void DiscountVoucherHistoryView_Load(object sender, EventArgs e)
        {

        }

        
    }
}
