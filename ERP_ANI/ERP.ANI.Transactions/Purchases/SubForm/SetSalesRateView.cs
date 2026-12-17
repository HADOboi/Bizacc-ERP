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
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class SetSalesRateView : FormBase
    {
        #region Private Variables
        PurchaseDTL entpurchaseDTL;
        string NumberFormat;
        decimal dcmExRate;
        atACCContextEntities db;
        #endregion

        #region Constructor
        public SetSalesRateView(PurchaseDTL _purchaseDTL,string _NumberFormat,decimal _exrate)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            NumberFormat = _NumberFormat;
            dcmExRate = _exrate;
            entpurchaseDTL = _purchaseDTL;
            lblpurchaseRate.Format = NumberFormat;
            txtSalesRate.Format = NumberFormat;
            txtMRP.Format = NumberFormat;
            txtSalesRate1.Format = NumberFormat;
            txtSalesRate2.Format = NumberFormat;
            txtSalesRate3.Format = NumberFormat;
            txtSalesRate4.Format = NumberFormat;
            txtSalesRatePerc.Format = NumberFormat;
            txtSalesRatePerc1.Format = NumberFormat;
            txtSalesRatePerc2.Format = NumberFormat;
            txtSalesRatePerc3.Format = NumberFormat;
            txtSalesRatePerc4.Format = NumberFormat;
            txtSalesRate1.Visible = GlobalFunctions.blnMultiRate;
            txtSalesRate2.Visible = GlobalFunctions.blnMultiRate;
            txtSalesRate3.Visible = GlobalFunctions.blnMultiRate;
            txtSalesRate4.Visible = GlobalFunctions.blnMultiRate;
            lblRateCap1.Text = db.MultiRates.Where(x => x.id == 1).Select(x => x.RateName).First().ToString2();
            lblRateCap2.Text = db.MultiRates.Where(x => x.id == 2).Select(x => x.RateName).First().ToString2();
            lblRateCap3.Text = db.MultiRates.Where(x => x.id == 3).Select(x => x.RateName).First().ToString2();
            lblRateCap4.Text = db.MultiRates.Where(x => x.id == 4).Select(x => x.RateName).First().ToString2();
            if(GlobalFunctions.blnMultiRate)
            {
                this.Height = 318;
            }
            else
            {
                this.Height = 189;
            }
            txtSalesRatePerc1.Visible = lblRateCap1.Visible=lblPerce1.Visible= GlobalFunctions.blnMultiRate;
            txtSalesRatePerc2.Visible = lblRateCap2.Visible = lblPerce2.Visible = GlobalFunctions.blnMultiRate;
            txtSalesRatePerc3.Visible = lblRateCap3.Visible= lblPerce3.Visible = GlobalFunctions.blnMultiRate;
            txtSalesRatePerc4.Visible = lblRateCap4.Visible= lblPerce4.Visible = GlobalFunctions.blnMultiRate;
            fillRates();
        }
        #endregion

        #region Form Events
        public void fillRates()
        {
            lblpurchaseRate.Value = entpurchaseDTL.Rate.ToDecimal();
            txtSalesRate.Value = entpurchaseDTL.SalesRate.ToDecimal();
            txtSalesRate1.Value = entpurchaseDTL.SalesRate1.ToDecimal();
            txtSalesRate2.Value = entpurchaseDTL.SalesRate2.ToDecimal();
            txtSalesRate3.Value = entpurchaseDTL.SalesRate3.ToDecimal();
            txtSalesRate4.Value = entpurchaseDTL.SalesRate4.ToDecimal();
            txtMRP.Value = entpurchaseDTL.MRPRate.ToDecimal();
            if (lblpurchaseRate.Value != 0)
            {
                txtSalesRatePerc.Value=((txtSalesRate.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
                txtSalesRatePerc1.Value = ((txtSalesRate1.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
                txtSalesRatePerc2.Value = ((txtSalesRate2.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
                txtSalesRatePerc3.Value = ((txtSalesRate3.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
                txtSalesRatePerc4.Value = ((txtSalesRate4.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            entpurchaseDTL.SalesRate = txtSalesRate.Value;
            entpurchaseDTL.SalesRate1 = txtSalesRate1.Value;
            entpurchaseDTL.SalesRate2 = txtSalesRate2.Value;
            entpurchaseDTL.SalesRate3 = txtSalesRate3.Value;
            entpurchaseDTL.SalesRate4 = txtSalesRate4.Value;
            entpurchaseDTL.MRPRate = txtMRP.Value;
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void txtSalesRate_KeyUp(object sender, KeyEventArgs e)
        {
            if (lblpurchaseRate.Value == 0) { return; }
            txtSalesRatePerc.Value = ((txtSalesRate.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
        }
        private void txtSalesRate1_KeyUp(object sender, KeyEventArgs e)
        {
            if (lblpurchaseRate.Value == 0) { return; }
            txtSalesRatePerc1.Value = ((txtSalesRate1.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
        }
        private void txtSalesRate2_KeyUp(object sender, KeyEventArgs e)
        {
            if (lblpurchaseRate.Value == 0) { return; }
            txtSalesRatePerc2.Value = ((txtSalesRate2.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
        }
        private void txtSalesRate3_KeyUp(object sender, KeyEventArgs e)
        {
            if (lblpurchaseRate.Value == 0) { return; }
            txtSalesRatePerc3.Value = ((txtSalesRate3.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
        }
        private void txtSalesRate4_KeyUp(object sender, KeyEventArgs e)
        {
            if (lblpurchaseRate.Value == 0) { return; }
            txtSalesRatePerc4.Value = ((txtSalesRate4.Value - lblpurchaseRate.Value) * 100) / lblpurchaseRate.Value;
        }
        private void txtSalesRatePerc_KeyUp(object sender, KeyEventArgs e)
        {
            txtSalesRate.Value = lblpurchaseRate.Value + ( lblpurchaseRate.Value * txtSalesRatePerc.Value / 100);
        }
        private void txtSalesRatePerc1_KeyUp(object sender, KeyEventArgs e)
        {
            txtSalesRate1.Value = lblpurchaseRate.Value + (lblpurchaseRate.Value * txtSalesRatePerc1.Value / 100);
        }
        private void txtSalesRatePerc2_KeyUp(object sender, KeyEventArgs e)
        {
            txtSalesRate2.Value = lblpurchaseRate.Value + (lblpurchaseRate.Value * txtSalesRatePerc2.Value / 100);
        }
        private void txtSalesRatePerc3_KeyUp(object sender, KeyEventArgs e)
        {
            txtSalesRate3.Value = lblpurchaseRate.Value + (lblpurchaseRate.Value * txtSalesRatePerc3.Value / 100);
        }
        private void txtSalesRatePerc4_KeyUp(object sender, KeyEventArgs e)
        {
            txtSalesRate4.Value = lblpurchaseRate.Value + (lblpurchaseRate.Value * txtSalesRatePerc4.Value / 100);
        }
        private void txtSalesRate4_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                btnOK_Click(sender, e);
            }
        }
        private void txtSalesRate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if (!GlobalFunctions.blnMultiRate)
                {
                    btnOK_Click(sender, e);
                }
            }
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
