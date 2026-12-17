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
    public partial class PurchaseSalesDataValidationView : FormBase
    {
        #region Private Variable
        List<PurchaseDTL> _purchaseDTLs;
        List<PurchaseSalesDataMapping> _purchaseSalesDatas;
        string NumberFormat;
        #endregion
        #region Constructor
        public PurchaseSalesDataValidationView(List<PurchaseDTL> purchaseDTLs, List<PurchaseSalesDataMapping> purchaseSalesDatas, string _NumberFormat)
        {
            InitializeComponent();
            _purchaseDTLs = purchaseDTLs;
            _purchaseSalesDatas = purchaseSalesDatas;
            NumberFormat = _NumberFormat;
            dgQtyDiff.AutoGenerateColumns = dgRateDiff.AutoGenerateColumns = false;
            InitGrid();
            ShowDiff();
        }
        #endregion

        #region Private Methods
        private void InitGrid()
        {
            col_PurchaseQty.DefaultCellStyle.Format = "N2";
            col_SalesQty.DefaultCellStyle.Format = "N2";
            col_SalesQty2.DefaultCellStyle.Format = "N2";

            col_PurchaseRate.DefaultCellStyle.Format = NumberFormat;
            col_SalesRate.DefaultCellStyle.Format = NumberFormat;
            col_Commission.DefaultCellStyle.Format = NumberFormat;

        }
        private void ShowDiff()
        {
            List<PurchaseSalesDataValidationClass> entQtyDiff = new List<PurchaseSalesDataValidationClass>();
            List<PurchaseSalesDataValidationClass> entRateDiff = new List<PurchaseSalesDataValidationClass>();
            ANIHelper aniHelper = new ANIHelper();
            atACCContextEntities db = atContext.CreateContext();
            foreach (PurchaseDTL pdtl in _purchaseDTLs)
            {
                List<PurchaseSalesDataMapping> currentSalesDatas = _purchaseSalesDatas
                                                                    .Where(x => x.FK_PurchaseDTLID == pdtl.id)
                                                                    .ToList();
                decimal dcSalesQty = currentSalesDatas.Sum(x => x.Qty).ToDecimal();
                if (dcSalesQty != pdtl.Qty)
                {
                    entQtyDiff.Add(new PurchaseSalesDataValidationClass()
                    { 
                        SlNo = pdtl.SlNo,
                        Code = pdtl.ProductCode,
                        Product = pdtl.ProductName,
                        PurchaseQty = aniHelper.GetMultiQty(pdtl.Qty),
                        SalesQty = aniHelper.GetMultiQty(dcSalesQty)
                    });
                }
                foreach(PurchaseSalesDataMapping psData in currentSalesDatas)
                {
                    if(psData.Commission + pdtl.Rate != psData.Rate)
                    {
                        entRateDiff.Add(new PurchaseSalesDataValidationClass()
                        {
                            SlNo = pdtl.SlNo,
                            Code = pdtl.ProductCode,
                            Product = pdtl.ProductName,
                            PurchaseRate = pdtl.Rate,
                            SalesRate = psData.Rate,
                            Commission = psData.Commission,
                            Party = aniHelper.getLedNameFromAccountID(psData.FK_AccountID.ToInt32()),
                            SalesQty = psData.MultiQty
                        }) ;
                    }
                }
            }
            dgQtyDiff.DataSource = entQtyDiff;
            dgRateDiff.DataSource = entRateDiff;
            //if(entQtyDiff.Count ==0 && entRateDiff.Count == 0)
            //{
            //    atMessageBox.Show(MessageKeys.MsgRecordNotFound);
            //    this.DialogResult = DialogResult.OK;
            //}
        }
        #endregion
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            this.DialogResult = DialogResult.OK;
        }
        
        #region Control Events
        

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
        #endregion

        private void PurchaseSalesDataValidationView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(null, null);
            }
        }
    }
}
