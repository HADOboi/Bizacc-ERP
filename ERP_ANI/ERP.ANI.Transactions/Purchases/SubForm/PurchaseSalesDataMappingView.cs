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
    public partial class PurchaseSalesDataMappingView : FormBase
    {

        #region Private Variable
        string NumberFormat;
        string QtyNumberFormat;
        SqlHelper sqlHelper;
        ANIHelper aniHelper;
        PurchaseDTL _purchaseDTL;
        List<PurchaseSalesDataMapping> _purchaseSalesDatas;
        atACCContextEntities _db;
        #endregion
        #region Constructor
        public PurchaseSalesDataMappingView(atACCContextEntities db, PurchaseDTL purchaseDTL, List<PurchaseSalesDataMapping> purchaseSalesDatas, string _NumberFormat, string _QtyNumberFormat)
        {
            InitializeComponent();
            sqlHelper = new SqlHelper();
            aniHelper = new ANIHelper();
            NumberFormat = _NumberFormat;
            QtyNumberFormat = _QtyNumberFormat;
            _db = db;
            _purchaseSalesDatas = purchaseSalesDatas;
            _purchaseDTL = purchaseDTL;

            lblTotalQty.Format = lblTotal.Format = lblProfit.Format = NumberFormat;
            PopulateCombo();
            PopulateHeader();
            InitGrid();
            BindGrid();
            CalcTotal();
        }
        #endregion
        #region Public Properties
        public DataTable dtMappDTL { get; set; }
        public DataTable dtMappHDR { get; set; }
        #endregion
        #region Private Methods
        private void CalcTotal()
        {
            decimal? dcTotalQty = _purchaseSalesDatas.Sum(x => x.Qty).ToDecimal();
            lblTotalQty.Value = aniHelper.GetMultiQty(dcTotalQty).ToDecimal(); 
            lblTotal.Value = _purchaseSalesDatas.Sum(x => x.Amount).ToDecimal();
            lblProfit.Value = lblTotal.Value - txtAmount.Value;
        }
        private void PopulateHeader()
        {
            txtQty.Format = txtRate.Format = txtAmount.Format = NumberFormat;
            txtProductName.Text = _purchaseDTL.ProductName;
            txtQty.Value = _purchaseDTL.MultiQty.ToDecimal();
            int iUnitID = _purchaseDTL.FK_UnitID.ToInt32();
            ProductUnit unit = _db.ProductUnits.Where(x => x.id == iUnitID).SingleOrDefault();
            if (unit != null)
            {
                txtUnit.Text = unit.Name;
            }
            txtRate.Value = _purchaseDTL.Rate.ToDecimal();
            txtAmount.Value = _purchaseDTL.Amount.ToDecimal();
            
        }
        private void PopulateCombo()
        {
            col_Customer.DataSource = aniHelper.GetPartyAccounts(_db);
            col_Customer.DisplayMember = "LedgerName";
            col_Customer.ValueMember = "id";
        }

        private void InitGrid()
        {
            col_Qty.DefaultCellStyle.Format = QtyNumberFormat;
            col_Rate.DefaultCellStyle.Format = NumberFormat;

            col_Amount.DefaultCellStyle.Format = NumberFormat;
            col_Commission.DefaultCellStyle.Format = NumberFormat;
            col_MultiQty.DefaultCellStyle.Format = "N2";
        }

        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            bindDetails.DataSource = null;
            bindDetails.DataSource = _purchaseSalesDatas;
            dgDetails.DataSource = bindDetails;

        }
        private void FillSlNo()
        {
            for (int i = 0; i < dgDetails.RowCount; i++)
                dgDetails.Rows[i].Cells[col_SlNo.Index].Value = i + 1;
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
        #region Grid Events

        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDown;
                    cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                }
            }
            else if (e.Control is DataGridViewTextBoxEditingControl)
            {
                DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                if (textbox != null)
                {
                    textbox.KeyPress -= new KeyPressEventHandler(textbox_KeyPress);
                    textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);

                }
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name
                )
            {
                GlobalFunctions.AllowNumericCharOnly(sender, e);
            }
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            PurchaseSalesDataMapping purchaseSalesData = (PurchaseSalesDataMapping) dgDetails.CurrentRow.DataBoundItem;
            if(purchaseSalesData != null)
            {
                if(e.ColumnIndex == col_Customer.Index)
                {
                    int iAccID = purchaseSalesData.FK_AccountID.ToInt32();
                    purchaseSalesData.Commission = (from p in _db.Parties
                                    join pd in _db.PartyDTLs on p.id equals pd.FK_PartyID
                                    where p.FK_Account == iAccID
                                    select pd.Commission).SingleOrDefault().ToDecimal();
                    purchaseSalesData.Rate = txtRate.Value + purchaseSalesData.Commission;
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_MultiQty.Name)
                {
                    decimal? dcMultiQty = purchaseSalesData.MultiQty;
                    purchaseSalesData.Qty = aniHelper.CalcMultiQty(_db, _purchaseDTL.FK_ProductID, _purchaseDTL.FK_UnitID, ref dcMultiQty);
                    purchaseSalesData.MultiQty = dcMultiQty;

                    purchaseSalesData.Amount = purchaseSalesData.Qty * purchaseSalesData.Rate;
                    CalcTotal();
                }
                else if (dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
                {
                    purchaseSalesData.Amount = purchaseSalesData.Qty * purchaseSalesData.Rate;
                    CalcTotal();
                }
            }
        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            FillSlNo();
        }

        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            FillSlNo();
        }
        #endregion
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

        private void PurchaseSalesDataMappingView_Shown(object sender, EventArgs e)
        {
            dgDetails.Focus();
            dgDetails.CurrentCell = dgDetails.Rows[0].Cells[col_Customer.Index];
        }

        private void PurchaseSalesDataMappingView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F8)
            {
                btnOK_Click(null, null);
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(null, null);
                e.SuppressKeyPress = true;
            }
        }
    }
}
