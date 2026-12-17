using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class CashPaymentView : Form
    {
        RMSPayment entCashPayment;
        string NumberFormat;
        public decimal dcChangeAmount = 0;
        public CashPaymentView(string _NumberFormat,decimal dcmGrandAmount,RMSPayment _cashPayment)
        {
            InitializeComponent();
            NumberFormat = _NumberFormat;
            entCashPayment = _cashPayment;
            PopulateCurrencies();
            lblNetAmount.Format = NumberFormat;
            txtTendered.Format= NumberFormat;
            lblChangeAmount.Format = NumberFormat;
            lblNetAmount.Value = dcmGrandAmount;
            txtTendered.Value = _cashPayment.TenderedAmount.ToDecimal(); 
            txtpaidfromhotel.Value = Common.getHotelPaidAmount(_cashPayment.FK_KOTHDRID);
            lblChangeAmount.Value = dcmGrandAmount - (txtTendered.Value+txtpaidfromhotel.Value);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtTendered.Value = 0;
            lblChangeAmount.Value = 0;
            txtTendered.Focus();
        }
        private void PopulateCurrencies()
        {
            flowCurrency.Controls.Clear();
            string sql = @"select Value from TB_ADM_Denomination order by id asc";
            DataTable dt = new DataTable();
            dt= DbHelper.FillData(sql);
            foreach(DataRow drow in dt.Rows)
            {
                AddNumber(drow["Value"].ToString().ToDecimal());
            }  
        }
        private void AddNumber(decimal dcmNumber)
        {
            atExButton btnNumber = new atExButton();
            btnNumber.Text = dcmNumber.ToString(NumberFormat);
            btnNumber.TextAlign = ContentAlignment.MiddleCenter;
            btnNumber.Size = new Size(100, 40);
            btnNumber.FlatStyle = FlatStyle.Flat;
            btnNumber.FlatAppearance.BorderSize = 0;
            btnNumber.ForeColor = Color.White;
            btnNumber.BackColor = Color.FromArgb(0, 115, 198);
            btnNumber.Font = new System.Drawing.Font("Open Sans", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            btnNumber.Tag = dcmNumber;
            btnNumber.Click += (sndd, ee) =>
            {
                txtTendered.Value += btnNumber.Tag.ToString().ToDecimal();
            };
            flowCurrency.Controls.Add(btnNumber);
        }
        private void txtTendered_TextChanged(object sender, EventArgs e)
        {
            lblChangeAmount.Value = lblNetAmount.Value - (txtTendered.Value+txtpaidfromhotel.Value);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            entCashPayment.isCash = true;
            entCashPayment.TenderedAmount = txtTendered.Value;
            if (txtTendered.Value> lblNetAmount.Value)
            {
                entCashPayment.Payment = lblNetAmount.Value;
            }
            else
            {
                entCashPayment.Payment = txtTendered.Value;
            }
            
            entCashPayment.FK_AccountID = Properties.Settings.Default.DefaultCashAccount;
            this.DialogResult = DialogResult.OK;
            dcChangeAmount = lblChangeAmount.Value;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
