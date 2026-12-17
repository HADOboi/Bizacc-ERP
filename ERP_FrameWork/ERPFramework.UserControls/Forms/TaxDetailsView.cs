using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonMessages;
using atACC.CommonExtensions;
namespace atACCFramework.UserControls
{
    public partial class TaxDetailsView : Form
    {
        public string Format { get; set; }
       
        public TaxDetailsView(string _Format)
        {
            InitializeComponent();
            Format = _Format;
            lblVAT.Visible = GlobalFunctions2.blnVAT;
            vatCap.Visible = GlobalFunctions2.blnVAT;
            lblExciseDuty.Visible = GlobalFunctions2.blnExiseDuty;
            exiseDutyCap.Visible = GlobalFunctions2.blnExiseDuty;
            lblAddnlTax.Visible = GlobalFunctions2.blnAddnlTax;
            addnlTaxCap.Visible = GlobalFunctions2.blnAddnlTax;
            lblTax1.Visible = GlobalFunctions2.blnTax1;
            tax1Cap.Visible = GlobalFunctions2.blnTax1;
            lblTax2.Visible = GlobalFunctions2.blnTax2;
            tax2Cap.Visible = GlobalFunctions2.blnTax2;
            lblTax3.Visible = GlobalFunctions2.blnTax3;
            tax3Cap.Visible = GlobalFunctions2.blnTax3;
            lblCGST.Visible=GlobalFunctions2.blnGST;
            lblSGST.Visible = GlobalFunctions2.blnGST;
            lblIGST.Visible = GlobalFunctions2.blnGST;
            cgstcap.Visible = GlobalFunctions2.blnGST;
            sgstcap.Visible = GlobalFunctions2.blnGST;
            igstcap.Visible = GlobalFunctions2.blnGST;
            tax1Cap.Text = GlobalFunctions2.Tax1Caption ;
            tax2Cap.Text = GlobalFunctions2.Tax2Caption ;
            tax3Cap.Text = GlobalFunctions2.Tax3Caption ;

            lblTax1.Format = Format;
            lblTax2.Format = Format;
            lblTax3.Format = Format;
            lblAddnlTax.Format = Format;
            lblExciseDuty.Format = Format;
            lblVAT.Format = Format;
            lblCGST.Format = Format;
            lblSGST.Format = Format;
            lblIGST.Format = Format;
        }

        private void TaxDetailsView_Load(object sender, EventArgs e)
        {
            if (GlobalFunctions2.blnKeralaFloodCess)
            {
                addnlTaxCap.Text = " Addl.Tax / " + MessageKeys.MsgKFC;
            }
        }
    }
}
