using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class AdditionalChargeView : Form
    {
        ENAdditionalChargeType enumAdditionalChargeType;
        public decimal dcmPercentage { get; set; }
        public decimal dcmAmount { get; set; }
        public AdditionalChargeView(ENAdditionalChargeType _chargeType,decimal _dcmBillAmount, decimal _dcmPerc,decimal _dcmAmount,string sNumberFormat)
        {
            InitializeComponent();
            txtperc.Format = sNumberFormat;
            txtAmount.Format = sNumberFormat;
            enumAdditionalChargeType = _chargeType;
            txtperc.Tag = _dcmBillAmount;
            txtperc.Value = _dcmPerc;
            txtAmount.Value = _dcmAmount;
            
            switch(_chargeType)
            {
                case ENAdditionalChargeType.ServiceCharge:
                    lblhead.Text = "Service Charge";
                    lblperc.Text = "Service Charge %";
                    lblamount.Text = "Service Charge";
                    break;
                case ENAdditionalChargeType.PackingCharge:
                    lblhead.Text = "Packing Charge";
                    lblperc.Text = "Packing Charge %";
                    lblamount.Text = "Packing Charge";
                    break;
                case ENAdditionalChargeType.DeliveryCharge:
                    lblhead.Text = "Delivery Charge";
                    lblperc.Text = "Delivery Charge %";
                    lblamount.Text = "Delivery Charge";
                    break;
            }
            txtperc.Focus();
        }
        private void CalcAmount()
        {
            txtAmount.Value = txtperc.Tag.ToString().ToDecimal() * txtperc.Value / 100;
        }
        private void CalcPercentage()
        {
            if (txtperc.Value == 0) { txtAmount.Value = 0; }
            txtperc.Value = Math2.Round(((txtAmount.Value * 100) / txtperc.Tag.ToString().ToDecimal()), 2);
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            dcmAmount = txtAmount.Value;
            dcmPercentage = txtperc.Value;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCloseAdnlDisc_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }


        private void txtperc_KeyUp(object sender, KeyEventArgs e)
        {
            CalcAmount();
        }

        private void txtAmount_KeyUp(object sender, KeyEventArgs e)
        {
            CalcPercentage();
        }

        private void btnGetPercentage_Click(object sender, EventArgs e)
        {
            switch (enumAdditionalChargeType)
            {
                case ENAdditionalChargeType.ServiceCharge:
                    txtperc.Value = Properties.Settings.Default.ServiceChargePercentage;
                    break;
                case ENAdditionalChargeType.PackingCharge:
                    txtperc.Value = Properties.Settings.Default.PackingChargePercentage;
                    break;
                case ENAdditionalChargeType.DeliveryCharge:
                    txtperc.Value = Properties.Settings.Default.DeliveryChargePercentage;
                    break;
            }
            CalcAmount();
        }
    }
}
