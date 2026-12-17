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
    public partial class POSTaxDetailsView : Form
    {
        List<POSDTL> entPOSDtls;
        public POSTaxDetailsView(List<POSDTL> _entPOSDtls)
        {
            InitializeComponent();
            entPOSDtls = _entPOSDtls;
            fillPOSDtls();
        }
        private void fillPOSDtls()
        {
            lblVAT.Visible = GlobalFunctions.blnVAT;
            vatCap.Visible = GlobalFunctions.blnVAT;
            lblExciseDuty.Visible = GlobalFunctions.blnExiseDuty;
            exiseDutyCap.Visible = GlobalFunctions.blnExiseDuty;
            lblAddnlTax.Visible = GlobalFunctions.blnAddnlTax;
            addnlTaxCap.Visible = GlobalFunctions.blnAddnlTax;
            lblTax1.Visible = GlobalFunctions.blnTax1;
            tax1Cap.Visible = GlobalFunctions.blnTax1;
            lblTax2.Visible = GlobalFunctions.blnTax2;
            tax2Cap.Visible = GlobalFunctions.blnTax2;
            lblTax3.Visible = GlobalFunctions.blnTax3;
            tax3Cap.Visible = GlobalFunctions.blnTax3;

            tax1Cap.Text = GlobalFunctions.Tax1Caption;
            tax2Cap.Text = GlobalFunctions.Tax2Caption;
            tax3Cap.Text = GlobalFunctions.Tax3Caption;
            if (GlobalFunctions.blnKeralaFloodCess)
            {
                addnlTaxCap.Text = MessageKeys.MsgKFC;
            }
            
            if (entPOSDtls.Count > 0)
            {
                lblGross.Value = entPOSDtls.Sum(x => x.Amount).ToDecimal();
                lblTotQty.Value = entPOSDtls.Sum(x => x.Qty+x.FreeQty.ToDecimal()).ToDecimal();
                lblTotDiscount.Value = (entPOSDtls.Sum(x => x.SlabDiscount).ToDecimal() + entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal() + entPOSDtls.Sum(x => x.SpcialDiscount).ToDecimal());
                lblTax1.Value = entPOSDtls.Sum(x => x.Tax1Amount).ToDecimal();
                lblTax2.Value = entPOSDtls.Sum(x => x.Tax2Amount).ToDecimal();
                lblTax3.Value = entPOSDtls.Sum(x => x.Tax3Amount).ToDecimal();
                lblAddnlTax.Value = entPOSDtls.Sum(x => x.AddnlTaxAmount).ToDecimal();
                lblExciseDuty.Value = entPOSDtls.Sum(x => x.ExciseAmount).ToDecimal();
                lblVAT.Value = entPOSDtls.Sum(x => x.VATAmount).ToDecimal();
                lblCGST.Value = entPOSDtls.Sum(x => x.CGSTAmount).ToDecimal();
                lblSGST.Value = entPOSDtls.Sum(x => x.SGSTAmount).ToDecimal();
                lblIGST.Value = entPOSDtls.Sum(x => x.IGSTAmount).ToDecimal();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

    }
}
