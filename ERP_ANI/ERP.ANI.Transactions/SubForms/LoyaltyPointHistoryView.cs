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
    public partial class LoyaltyPointHistoryView : FormBase
    {

        int iCustomerID;
        atACCContextEntities db;
        DateTime dtVoucherDate;
        List<LoyaltyTransaction> entLoyaltyTransactions;
        public LoyaltyPointHistoryView(int _iCustomerID,DateTime _dtVoucherDate)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            iCustomerID = _iCustomerID;
            dtVoucherDate = _dtVoucherDate;
            fnPopulateHistory();
        }
        private void fnPopulateHistory()
        {
            entLoyaltyTransactions = db.LoyaltyTransactions.Where(x => x.FK_LoyaltyCustomerID == iCustomerID
                && (EntityFunctions.TruncateTime(x.PointExpiryDate)>=EntityFunctions.TruncateTime(dtVoucherDate))
                ).OrderBy(x=>x.id).ToList();
            dgPoints.AutoGenerateColumns = false;
            dgPoints.DataSource = null;
            bindHistory.DataSource = null;
            bindHistory.DataSource = entLoyaltyTransactions;
            dgPoints.DataSource = bindHistory ;
            lblTotPoints.Value = db.LoyaltyTransactions
                .Where(x => x.FK_LoyaltyCustomerID == iCustomerID && (EntityFunctions.TruncateTime(x.PointExpiryDate)>=EntityFunctions.TruncateTime(dtVoucherDate)))
                .Sum(x => x.Point).toInt32();
            lblRedemption.Value = db.LoyaltyTransactions
                .Where(x => x.FK_LoyaltyCustomerID == iCustomerID && (EntityFunctions.TruncateTime(x.PointExpiryDate) >= EntityFunctions.TruncateTime(dtVoucherDate)))
                .Sum(x => x.Redemption==null?0:x.Redemption).toInt32();
            lblBalance.Value = lblTotPoints.Value - lblRedemption.Value;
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

        private void LoyaltyPointHistoryView_Load(object sender, EventArgs e)
        {

        }

        
    }
}
