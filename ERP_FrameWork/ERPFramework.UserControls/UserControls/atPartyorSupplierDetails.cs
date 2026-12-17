using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using System.Data.Entity;
namespace atACCFramework.UserControls.UserControls
{
    public partial class atPartyorSupplierDetails : UserControl
    {
        atACCContextEntities db;
        PartyDTL partyDTL;
        SupplierDTL supplierDTL;
        public string NumberFormat { get; set; }

        public atPartyorSupplierDetails()
        {
            InitializeComponent();
             
            
        }
        public bool ShowDetails(int iAccountID)
        {
            db = atContext.CreateContext();
			if(db.Parties.Where(x => x.FK_Account == iAccountID).Any()) 
            {
                if (GlobalFunctions2.blnGST)
                {
                    lblGSTNumberCap.Visible = lblGSTNumber.Visible = true;
                }
                if (GlobalFunctions2.blnVAT)
                {
                    lblVATNumberCap.Visible = lblVATNumber.Visible = true;
                }
				Party party = db.Parties.Where(x => x.FK_Account == iAccountID).SingleOrDefault();
				ShowPartyDetails(party.id);
                return true;
            }
			else if(db.Suppliers.Where(x => x.FK_Account == iAccountID).Any())
			{
                if (GlobalFunctions2.blnGST)
                {
                    lblGSTNumberCap.Visible = lblGSTNumber.Visible = true;
                }
                if (GlobalFunctions2.blnVAT)
                {
                    lblVATNumberCap.Visible = lblVATNumber.Visible = true;
                }
				Supplier supplier = db.Suppliers.Where(x => x.FK_Account == iAccountID).SingleOrDefault();
				ShowSupplierDetails(supplier.id);
                return true;
			}
			else
			{
                return false;
			}

        }
        private void ShowPartyDetails(int PartyID)
        {
            int AccountID = db.Parties.Where(x => x.id == PartyID).Single().FK_Account.toInt32();
            decimal dcAccountBalance = GlobalFunctions2.getAccountBalance(AccountID);
            if (NumberFormat == null)
            {
                NumberFormat = "N" + GlobalFunctions2.CompanyNoofDecimals;
            }
            lblAccountBalance.Format = NumberFormat;
            lblCreditLimit.Format = NumberFormat;
            lblDayLimit.Format = NumberFormat;
            lblDiscPercentage.Format = NumberFormat;
            lblDueDays.Format = NumberFormat;
            partyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == PartyID).SingleOrDefault();
            lblAddress1.Text = partyDTL.Address1;
            lblAddress2.Text = partyDTL.Address2;
            lblAddress3.Text = partyDTL.Address3;
            lblAccountBalance.Value = dcAccountBalance;
            lblMobileNumber.Text = partyDTL.MobileNumber;
            lblContactPerson.Text = partyDTL.ContactPerson;
            lblCreditLimit.Value = partyDTL.CreditLimit.ToDecimal();
            lblDueDays.Value = partyDTL.DueDays.toInt32();
            lblDiscPercentage.Value = partyDTL.DiscountPercentage.ToDecimal();
            lblDayLimit.Value = partyDTL.DayLimit.ToDecimal();
            lblGSTNumber.Text = partyDTL.Tax1No;
            lblVATNumber.Text = partyDTL.Tax2No;
        }
        private void ShowSupplierDetails(int SupplierID)
        {
            int AccountID = db.Suppliers.Where(x => x.id == SupplierID).Single().FK_Account.toInt32();
            decimal dcAccountBalance = GlobalFunctions2.getAccountBalance(AccountID);
            lblAccountBalance.Format = NumberFormat;
            lblCreditLimit.Format = NumberFormat;
            lblDayLimit.Format = NumberFormat;
            lblDiscPercentage.Format = NumberFormat;
            lblDueDays.Format = NumberFormat;
            supplierDTL = db.SupplierDTLs.Where(x => x.FK_SupplierID == SupplierID).SingleOrDefault();
             lblAddress1.Text = supplierDTL.Address1;
             lblAddress2.Text = supplierDTL.Address2;
             lblAddress3.Text = supplierDTL.Address3;
             lblAccountBalance.Value = dcAccountBalance;
             lblMobileNumber.Text = supplierDTL.MobileNumber;
             lblContactPerson.Text = supplierDTL.ContactPerson;
             lblCreditLimit.Value = supplierDTL.CreditLimit.ToDecimal();
             lblDueDays.Value = supplierDTL.DueDays.toInt32();
             lblDiscPercentage.Value = supplierDTL.DiscountPercentage.ToDecimal();
             lblDayLimit.Value = supplierDTL.DayLimit.ToDecimal();
             lblGSTNumber.Text = supplierDTL.Tax1No;
             lblVATNumber.Text = supplierDTL.Tax2No;
        }
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        #endregion
    }
}
