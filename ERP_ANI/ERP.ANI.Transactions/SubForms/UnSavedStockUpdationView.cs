using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class UnSavedStockUpdationView : FormBase
    {
        List<StockUpdationSerialize> entStockUpdationSerializes;
        public StockUpdationSerialize SelectedItem { get; set; }
        public UnSavedStockUpdationView()
        {
            InitializeComponent();
        }
        public UnSavedStockUpdationView(List<StockUpdationSerialize> _entStockUpdationSerializes)
        {
            InitializeComponent();
            entStockUpdationSerializes = _entStockUpdationSerializes;
            BindGrid();

        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            dgDetails.DataSource = entStockUpdationSerializes;
        }

        private void dgDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (dgDetails.CurrentRow.DataBoundItem == null) { return; }
            StockUpdationSerialize StockUpdationSer = (StockUpdationSerialize)dgDetails.CurrentRow.DataBoundItem;
            SelectedItem = StockUpdationSer;
            this.DialogResult = DialogResult.OK;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {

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
    }
}
