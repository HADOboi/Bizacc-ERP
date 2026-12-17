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

namespace atACC.ANI.Transactions.Sales.SubForms
{
    public partial class AgentCommissionView : FormBase
    {
        #region Constructor
        public AgentCommissionView(int AgentID, decimal BillValue, string _NumberFormat,decimal AgentCommission,int payment)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            entAgent = db.Agents.Where(x => x.id == AgentID).SingleOrDefault();
            txtBillValue.Text = BillValue.ToString();
            AgentName = entAgent.Name;
            BillAmount = BillValue;
            if (AgentCommission == 0)
            {
                CommissionPerc = entAgent.CommissionPercentage.Value;
                CommissionAmount = 0;
            }
            else 
            {
                CommissionPerc = 0;
                CommissionAmount = AgentCommission;
            }
            NumberFormat = _NumberFormat;
            if (payment == 1)
            {chkPaymentThroughCash.Checked = true; }
            else { chkPaymentThroughCash.Checked = false; }
        }
        #endregion

        #region PrivateVariable
        Agent entAgent;
        atACCContextEntities db;
        string NumberFormat;
        string AgentName;
        decimal BillAmount;
        decimal CommissionPerc;
        decimal CommissionAmount;
        public decimal CommissionValue { get; set; }
        public int AgentPayment { get; set; }
        #endregion

        #region Populate Events
        private void CalculateAgentCommission()
        {
            if (txtPercentage.Value != 0)
            {
                txtAmount.Value = txtBillValue.Value * txtPercentage.Value / 100;
                CommissionValue = txtAmount.Value;
            }
            else
            {
                txtAmount.Value = 0;
                CommissionValue = txtAmount.Value;
            }
        }
        private void CalcCommissionPercFromAmount()
        {
            try
            {
                if ( txtAmount.Value > 0)
                {
                    txtPercentage.Value = txtAmount.Value / txtBillValue.Value * 100;
                }
                else
                {
                    txtPercentage.Value = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                txtBillValue.Format = NumberFormat;
                txtPercentage.Format = NumberFormat;
                txtAmount.Format = NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void AgentCommissionView_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSettings();
                lblAgentName.Text = AgentName;
                txtBillValue.Value = BillAmount.ToString().ToDecimal();
                txtPercentage.Value = CommissionPerc.ToString().ToDecimal();
                txtAmount.Value = CommissionAmount;
                if (txtAmount.Value != 0)
                {
                    CalcCommissionPercFromAmount();
                }
                else
                {
                    CalculateAgentCommission();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void txtPercentage_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtPercentage.isValueChanged)
            {
                CalculateAgentCommission();
            }
        }
        private void txtAmount_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtAmount.isValueChanged)
            {
                CalcCommissionPercFromAmount();
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if(txtPercentage.Value >0)
            {
                this.CommissionValue = txtAmount.Value;
                this.AgentPayment = chkPaymentThroughCash.Checked ? 1 : 0;
                this.DialogResult = DialogResult.OK;
            }
            else 
            {
                atMessageBox.Show(MessageKeys.MsgAmountMustBeGreaterThanZero);
                return;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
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
        #endregion
    }
}
