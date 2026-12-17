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
namespace atACC.ANI.Transactions
{
    public partial class SelectBankView : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        List<AccountLedger> entBankAccounts;
        #endregion
        #region Constructor
        public SelectBankView()
        {
            InitializeComponent();
            db = atContext.CreateContext();

            entBankAccounts = (from ac in db.AccountLedgers
                               join bnk in db.Banks on ac.id equals bnk.FK_AccountID
                               select ac
                            ).OrderBy(x=>x.LedgerName).ToList();
        }
        #endregion
        #region Private Methods
        private void BindGrid()
        {
            dgDetail.AutoGenerateColumns = false;
            dgDetail.DataSource = null;
            bindSearch.DataSource = null;
            bindSearch.DataSource = entBankAccounts;
            dgDetail.DataSource = bindSearch;
        }
        private void SelectData()
        {
            try
            {
                if (dgDetail.CurrentRow.DataBoundItem != null)
                {
                    AccountLedger al = (AccountLedger)dgDetail.CurrentRow.DataBoundItem;
                    SelectedID = al.id;
                    sLedgerName = al.LedgerName;
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        #endregion
        #region Public Properties
        public int? SelectedID { get; set; }
        public string sLedgerName { get; set; }
        #endregion
        #region Form Events
        private void SelectCustomerView_Load(object sender, EventArgs e)
        {
            BindGrid();
        }
        #endregion
        #region Control Events
        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            bindSearch.DataSource = entBankAccounts.Where(x => x.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
               ).OrderBy(x=>x.LedgerName).ToList();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                e.SuppressKeyPress = true;
                bindSearch.MovePrevious();
            }
            else if (e.KeyCode == Keys.Down)
            {
                e.SuppressKeyPress = true;
                bindSearch.MoveNext();
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActiveControl = dgDetail;
                SelectData();
               
            }

        }
        private void dgDetail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ActiveControl = txtSearch;
                dgDetail.ClearSelection();

            }

        }
        #endregion

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void dgDetail_MouseClick(object sender, MouseEventArgs e)
        {
            SelectData();
        }

        private void SelectCardView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
        }

        private void dgDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

      
    }
}
