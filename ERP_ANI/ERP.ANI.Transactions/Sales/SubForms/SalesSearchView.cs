using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCORM;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using LocalORM;
namespace atACC.ANI.Transactions
{
    public partial class SalesSearchView : FormBase
    {
        #region Private Variables
        List<SalesDTL> entSalesdtl;
        public SalesDTL selectedItem;
        #endregion

        #region Constructor
        public SalesSearchView(List<SalesDTL> _posDtlS)
        {
            InitializeComponent();
            entSalesdtl = _posDtlS;
            BindGrid();
        }
        #endregion

        #region Form Events
        private void POSItemSearchView_Activated(object sender, EventArgs e)
        {
            txtsearch.Focus();
        }
        private void BindGrid()
        {
            grdDetails.AutoGenerateColumns = false;
            grdDetails.DataSource = null;
            bindPos.DataSource = null;
            bindPos.DataSource = entSalesdtl;
            grdDetails.DataSource = bindPos;
        }
        private SalesDTL getCurrent()
        {
            try
            {

                if (grdDetails.CurrentRow != null)
                {
                    SalesDTL posDTL = (SalesDTL)grdDetails.CurrentRow.DataBoundItem;
                    return posDTL;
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
        private void SelectItem()
        {
            SalesDTL _posdtl = getCurrent();
            selectedItem = _posdtl;
        }
        private void POSItemSearchView_Load(object sender, EventArgs e)
        {
            txtsearch.Focus();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void txtsearch_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.DialogResult = DialogResult.Cancel;
                    e.Handled = true;
                    break;
                case Keys.Return:
                    SelectItem();
                    e.Handled = true;
                    this.DialogResult = DialogResult.OK;
                    break;
                case Keys.Down:
                    bindPos.MoveNext();
                    e.Handled = true;
                    break;
                case Keys.Up:
                    bindPos.MovePrevious();
                    e.Handled = true;
                    break;
            }
        }
        private void grdDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectItem();
            this.DialogResult = DialogResult.OK;
        }
        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            bindPos.DataSource = entSalesdtl.Where(x => x.ProductCode.ToUpper().Contains(txtsearch.Text.ToUpper())
              || x.ProductName.ToUpper().Contains(txtsearch.Text.ToUpper())
            ).ToList();
        }
        private void txtsearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            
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