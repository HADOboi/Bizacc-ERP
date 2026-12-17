using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ANI.Transactions
{
    public partial class SheetView : Form
    {
        public SheetView(DataTable dtSheets)
        {
            InitializeComponent();
            cmbsheet.DataSource = dtSheets;
            cmbsheet.DisplayMember = "TABLE_NAME";
            cmbsheet.ValueMember = "TABLE_NAME";
        }
        public string SelectedSheetName { get; set; }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            SelectedSheetName = cmbsheet.Text;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
