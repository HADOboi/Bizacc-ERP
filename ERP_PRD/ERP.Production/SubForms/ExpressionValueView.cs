using atACC.Common;
using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ProductionORM;

namespace atACC.Production.SubForms
{
    public partial class ExpressionValueView : BFormBase
    {
        public ExpressionValueView(string sName, List<ExpressionDTL> expDTLs, List<ExpressionValueDTL> dTLs,  string sQtyFormat)
        {
            InitializeComponent();

            lblHeading.Text = sName;
            colName.DataSource = expDTLs;
            colName.DisplayMember = "Name";
            colName.ValueMember = "id";
            colValue.DefaultCellStyle.Format = sQtyFormat;

            grid.AutoGenerateColumns = false;
            grid.DataSource = dTLs;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void ExpressionValueView_Shown(object sender, EventArgs e)
        {
            grid.CurrentCell = grid[colValue.Index, 0];
        }

        private void grid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && grid.CurrentRow.Index == grid.Rows.Count - 1) 
                SendKeys.Send("{Tab}");
        }

        private void btnOK_Enter(object sender, EventArgs e)
        {
            btnOK_Click(sender, e);
        }

        
    }
}
