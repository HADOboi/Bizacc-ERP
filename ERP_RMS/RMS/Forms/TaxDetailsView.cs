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
    public partial class TaxDetailsView : Form
    {
        public TaxDetailsView(string sNumberFormat,decimal dcmVat,decimal dcmCGST,decimal dcmSGST,decimal dcmIGST,decimal dcmTax1,decimal dcmTax2,decimal dcmTax3)
        {
            InitializeComponent();
            lbltotvat.Format = sNumberFormat;
            lblcgst.Format = sNumberFormat;
            lblsgst.Format = sNumberFormat;
            lbligst.Format = sNumberFormat;
            lbltotvat.Value = dcmVat;
            lblcgst.Value = dcmCGST;
            lblsgst.Value = dcmSGST;
            lbligst.Value = dcmIGST;
            lbltax1.Value = dcmTax1;
            lbltax2.Value = dcmTax2;
            lbltax3.Value = dcmTax3;
           

            lblcgst.Visible= Common.blnEnableGST;
            lblsgst.Visible = Common.blnEnableGST;
            lbligst.Visible = Common.blnEnableGST;
            lblcgstcap.Visible = Common.blnEnableGST;
            lblsgstcap.Visible = Common.blnEnableGST;
            lbligstcap.Visible = Common.blnEnableGST;
            lblvatcap.Visible = Common.blnEnableVAT;
            lbltotvat.Visible = Common.blnEnableVAT;
            lbltax1.Visible = Common.blnEnableTax1;
            lbltax1cap.Visible = Common.blnEnableTax1;
            lbltax2.Visible = Common.blnEnableTax2;
            lbltax2cap.Visible = Common.blnEnableTax2;
            lbltax3.Visible = Common.blnEnableTax3;
            lbltax3cap.Visible = Common.blnEnableTax3;


        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void skyPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void atNumericLabel2_Click(object sender, EventArgs e)
        {

        }

        private void atNumericLabel1_Click(object sender, EventArgs e)
        {

        }

        private void lbligst_Click(object sender, EventArgs e)
        {

        }

        private void lbltotvat_Click(object sender, EventArgs e)
        {

        }

        private void lblsgst_Click(object sender, EventArgs e)
        {

        }

        private void lblcgst_Click(object sender, EventArgs e)
        {

        }

        private void atNumericLabel3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbligstcap_Click(object sender, EventArgs e)
        {

        }

        private void lblvatcap_Click(object sender, EventArgs e)
        {

        }

        private void lblcgstcap_Click(object sender, EventArgs e)
        {

        }

        private void lblsgstcap_Click(object sender, EventArgs e)
        {

        }
    }
}
