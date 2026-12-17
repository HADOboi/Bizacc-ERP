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
    public partial class SelectCustomerView : FormBase
    {
        #region Private Variable
        atACCContextEntities db;
        List<AccountLedger> entCustomers;
        
        #endregion
        #region Constructor
        public SelectCustomerView(List<AccountLedger> _entCustomers)
        {
            InitializeComponent();
            entCustomers = _entCustomers;
            db = atContext.CreateContext();
        }
        #endregion
        #region Private Methods
        private void BindGrid()
        {
            dgDetail.AutoGenerateColumns = false;
            dgDetail.DataSource = null;
            bindSearch.DataSource = null;
            bindSearch.DataSource = entCustomers;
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
                    this.DialogResult = DialogResult.OK;
                }
            }
            catch (Exception) { }
        }
        private void SelectNewCustomer(int id)
        {
            SelectedID = id;
            this.DialogResult = DialogResult.OK;
        }
        #endregion
        #region Public Properties
        public int? SelectedID { get; set; }
        #endregion
        #region Form Events
        private void SelectCustomerView_Load(object sender, EventArgs e)
        {            
            List<PartyDTL> partyDTLs = db.PartyDTLs.ToList();
            List<Party> partys = db.Parties.ToList();
            var accs = (from a in entCustomers
                        join p in partys on a.id equals p.FK_Account
                        join pd in partyDTLs on p.id equals pd.FK_PartyID
                        select new { a, pd }).ToList();
            foreach (var item in accs)
            {
                item.a.Mobile = item.pd.MobileNumber;
            }
            BindGrid();
        }
        #endregion
        #region Control Events
        private void txtCustomer_TextChanged(object sender, EventArgs e)
        {
            bindSearch.DataSource = entCustomers.Where(x => x.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper()) || (x.Mobile ?? "").ToUpper().Contains(txtSearch.Text.ToUpper())).OrderBy(x=>x.LedgerName).ToList();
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

        private void btnNew_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.PartyView frm = new ADM.Masters.PartyView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentParty != null)
                {
                    AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentParty.FK_Account).SingleOrDefault();
                    if (accountLedger != null)
                    {
                        entCustomers.Add(accountLedger);
                    }
                    BindGrid();
                    SelectNewCustomer(frm.CurrentParty.FK_Account.toInt32());
                    
                }
            }
        }

        private void SelectCustomerView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                btnCancel_Click(sender, e);
            }
        }

      
    }
}
