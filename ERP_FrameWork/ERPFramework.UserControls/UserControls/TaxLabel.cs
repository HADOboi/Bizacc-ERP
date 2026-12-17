using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
namespace atACCFramework.UserControls
{
    public class TaxLabel:LinkLabel
    {
        #region Constructor

        public TaxLabel()
        {
            this.Text = "Total Tax";
            this.DisabledLinkColor = System.Drawing.Color.Red;
            this.VisitedLinkColor = System.Drawing.Color.Blue;
            this.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.LinkColor = System.Drawing.Color.Navy;
        }
        #endregion
        #region public Methods
        public void Clear()
        {
            lblExciseDuty = 0;
            lblVAT = 0;
            lblAddnlTax = 0;
            lblTax1 = 0;
            lblTax2 = 0;
            lblTax3 = 0;
            lblCGST = 0;
            lblSGST = 0;
            lblIGST = 0;
        }
        #endregion
        #region Public Properties
        public string Format { get; set; }
        public decimal TotalTax
        {
            get
            {
                return lblTax1 + lblTax2 + lblTax3 + lblVAT + lblCGST + lblSGST + lblIGST + lblAddnlTax + lblExciseDuty;
            }
        }
        #endregion
        #region Overide Method
        protected override void InitLayout()
        {
            base.InitLayout();
        }
        protected override void OnLinkClicked(LinkLabelLinkClickedEventArgs e)
        {
            base.OnLinkClicked(e);
            TaxDetailsView tax = new TaxDetailsView(Format);
            tax.lblExciseDuty.Value = lblExciseDuty;
            tax.lblVAT.Value = lblVAT;
            tax.lblAddnlTax.Value = lblAddnlTax;
            tax.lblTax1.Value = lblTax1;
            tax.lblTax2.Value = lblTax2;
            tax.lblTax3.Value = lblTax3;
            tax.lblCGST.Value = lblCGST;
            tax.lblSGST.Value = lblSGST;
            tax.lblIGST.Value = lblIGST;
            tax.ShowDialog();
        }
        #endregion
        #region Public Properties
        public decimal lblExciseDuty { get; set; }
        public decimal lblVAT { get; set; }
        public decimal lblAddnlTax { get; set; }
        public decimal lblTax1 { get; set; }
        public decimal lblTax2 { get; set; }
        public decimal lblTax3 { get; set; }
        public decimal lblCGST { get; set; }
        public decimal lblSGST { get; set; }
        public decimal lblIGST { get; set; }
        #endregion


    }
}
