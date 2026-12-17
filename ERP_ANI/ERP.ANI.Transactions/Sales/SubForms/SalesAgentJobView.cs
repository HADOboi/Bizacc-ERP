using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;

namespace atACC.ANI.Transactions.Sales.SubForms
{
    public partial class SalesAgentJobView : FormBase
    {
        int _iSalesID;
        int _iSalesType;
        public SalesAgentJobView(SalesHDR salesHDR, int salesType, List<SalesDTL> salesDTLs, List<Agent> entAgents)
        {
            InitializeComponent();

            col_Agent.DataSource = entAgents;
            col_Agent.DisplayMember = "Name";
            col_Agent.ValueMember = "id";

            col_FQty.Visible = GlobalFunctions.blnFreeIssues;
            col_Qty.DefaultCellStyle.Format = col_FQty.DefaultCellStyle.Format =
                "N" + GlobalFunctions.CompanyNoofDecimalsQty.ToString();
            col_Commission.DefaultCellStyle.Format =
                "N" + GlobalFunctions.CompanyNoofDecimals.ToString();
            dgProducts.AutoGenerateColumns = false;
            dgProducts.DataSource = salesDTLs;
            _iSalesID = salesHDR.id;
            _iSalesType = salesType;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            Print();
        }

        public void Print()
        {
            List<SalesDTL> salesDTLs = dgProducts.DataSource as List<SalesDTL>;
            if (_iSalesID == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            List<int?> agents = salesDTLs.Select(x => x.FK_AgentID).Distinct().ToList();
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            foreach (int? agent in agents)
            {
                if (agent.HasValue)
                {
                    printInvoice.PrintOut("Sales Agent Job", _iSalesID, _iSalesType, GlobalFunctions.blnPrintPreview, "", agent.Value);
                }
            }
        }

        private void dgProducts_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is DataGridViewComboBoxEditingControl)
            {
                DataGridViewComboBoxEditingControl cb = (DataGridViewComboBoxEditingControl)e.Control;
                if (cb != null)
                {
                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                    cb.AutoCompleteMode = AutoCompleteMode.Suggest;                    
                    cb.SelectedIndex = -1;
                    cb.Focus();
                }

            }
        }

        private void SalesAgentJobView_Shown(object sender, EventArgs e)
        {
            if (dgProducts.Rows.Count > 0)
                dgProducts.CurrentCell = dgProducts[col_Agent.Index, 0];
            dgProducts.Focus();
        }
    }
}
