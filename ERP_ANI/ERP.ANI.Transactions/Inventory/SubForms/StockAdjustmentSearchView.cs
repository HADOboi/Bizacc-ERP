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
namespace atACC.ANI.Transactions.Inventory.SubForms
{
    public partial class StockAdjustmentSearchView : FormBase
    {
        #region PrivateVariables
        List<StockAdjustmentSearch> sAdjSearch;
        #endregion
        #region Public Properties
        public string strVoucherNo { get; set; }
        #endregion

        #region constructor
        public StockAdjustmentSearchView(List<StockAdjustmentSearch> _sAdjSearch)
        {
            InitializeComponent();
            sAdjSearch = _sAdjSearch;
        }
        #endregion
        #region public methods
        #endregion

        #region form events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void pnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }
       

        private void StockAdjustmentSearchView_Load(object sender, EventArgs e)
        {
            bindingSource.DataSource = sAdjSearch;
            dgSearch.DataSource = bindingSource;
            cmbFields.SelectedIndex = 0;
        }

        private void dgSearch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgSearch.CurrentRow != null)
            {
                StockAdjustmentSearch sAdjSrch = (StockAdjustmentSearch)dgSearch.CurrentRow.DataBoundItem;
                strVoucherNo = sAdjSrch.VoucherNo;
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }
            this.Close();
        }

        private void imgSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text != string.Empty)
            {
                if (cmbFields.Text != string.Empty)
                {
                    StockAdjustmentSearch entSrch;
                    switch (cmbFields.SelectedIndex)
                    {
                        case 0:
                            entSrch = sAdjSearch.Where(x => x.VoucherNo == txtSearch.Text).SingleOrDefault();
                            break;
                        case 1:
                            entSrch = sAdjSearch.Where(x => x.VoucherDate == txtSearch.Text.toDateTime()).SingleOrDefault();
                            break;
                        default:
                            entSrch = sAdjSearch.Where(x => x.Depot == txtSearch.Text).SingleOrDefault();

                            break;
                    }
                    bindingSource.DataSource = entSrch;
                    dgSearch.DataSource = bindingSource;
                }
                else
                {
                    bindingSource.DataSource = sAdjSearch;
                    dgSearch.DataSource = bindingSource;
                }
            }
            else
            {
                bindingSource.DataSource = sAdjSearch;
                dgSearch.DataSource = bindingSource;
            }
        }
        private void dgSearch_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (dgSearch.CurrentRow != null)
            {
                StockAdjustmentSearch sAdjSrch = (StockAdjustmentSearch)dgSearch.CurrentRow.DataBoundItem;
                strVoucherNo = sAdjSrch.VoucherNo;
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.Cancel;
            }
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
