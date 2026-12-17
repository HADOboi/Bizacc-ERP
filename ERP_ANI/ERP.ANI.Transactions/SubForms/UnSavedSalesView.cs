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
using System.Reflection;
using LocalORM;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class UnSavedSalesView : FormBase
    {
        List<SalesSerialize> entSalesSerializes;
        public SalesSerialize SelectedItem { get; set; }
        public UnSavedSalesView()
        {
            InitializeComponent();
        }
        public UnSavedSalesView(List<SalesSerialize> _entSalesSerializes)
        {
            InitializeComponent();
            entSalesSerializes = _entSalesSerializes;
            BindGrid();

        }
        private void BindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            dgDetails.DataSource = entSalesSerializes;
        }

        private void dgDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgDetails.CurrentRow == null) { return; }
            if (dgDetails.CurrentRow.DataBoundItem == null) { return; }
            SalesSerialize salesSer = (SalesSerialize)dgDetails.CurrentRow.DataBoundItem;
            SelectedItem = salesSer;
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
