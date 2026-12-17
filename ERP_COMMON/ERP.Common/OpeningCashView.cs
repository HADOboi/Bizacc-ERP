using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Objects;
using atACCFramework;
using atACCFramework.BaseClasses;
using System.Data.SqlClient;
using atACC.CommonMessages;
using LocalORM;
namespace atACC.Common
{
    public partial class OpeningCashView : FormBase
    {
        string sNumberFormat;
        public OpeningCashView()
        {
            InitializeComponent();            
        }
        public decimal dblOpeningCash { get; set; }
        public List<SessionDenomination> entSessionDenominations { get; set; }
        public List<Denomination> entDenominations { get; set; }
        private void PopulateCombos()
        {
            try
            {
                coldnName.DisplayMember = "Name";
                coldnName.ValueMember = "id";
                coldnName.DataSource = entDenominations;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrid()
        {
            try
            {
                dgDenominations.AutoGenerateColumns = false;
                bindDenomination.DataSource = null;
                dgDenominations.DataSource = null;
                bindDenomination.DataSource = entSessionDenominations;
                dgDenominations.DataSource = bindDenomination;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnCalcDenominationAmount()
        {
            if (dgDenominations.CurrentRow == null) { return; }
            try
            {
                SessionDenomination _sessionDenomination = (SessionDenomination)dgDenominations.CurrentRow.DataBoundItem;
                if (_sessionDenomination != null)
                {
                    Denomination _denom;
                    using (atACCContextEntities db = atContext.CreateContext())
                    {
                        _denom = db.Denominations.Where(x => x.id == _sessionDenomination.FK_DenominationID).SingleOrDefault();
                    }
                    if (_denom != null)
                    {
                        _sessionDenomination.Value = _denom.Value;
                    }
                    _sessionDenomination.Amount = _sessionDenomination.Qty * _sessionDenomination.Value.ToDecimal();
                    txtOpeningCash.Value = entSessionDenominations.Sum(x => x.Amount).ToDecimal();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            dblOpeningCash = txtOpeningCash.Value;
            this.DialogResult = DialogResult.OK;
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

        private void OpeningCashView_Load(object sender, EventArgs e)
        {
            sNumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            txtOpeningCash.Format = sNumberFormat;
            colAmount.DefaultCellStyle.Format = sNumberFormat;
            colqty.DefaultCellStyle.Format = "N0";

            PopulateCombos();
            fnBindGrid();

            if (coldnName.Items.Count > 0)
            {
                txtOpeningCash.Enabled = false;
                pnlDenominations.TabIndex = 0;
            }
        }

        private void dgDenominations_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                fnCalcDenominationAmount();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
