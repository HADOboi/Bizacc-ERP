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
using atACC.Common;
namespace atACC.ADM.Masters
{
    public partial class Party_View : SearchFormBase2
    {

        public Party_View()
        {
            InitializeComponent();
        }
        #region Private Variable
        Party P_Party;
        List<Party> P_Parties;
        List<AccountLedger> accountLedgers;
        PartyContactDTL P_PartyContactDTL;
        atACCContextEntities db;
        #endregion
        #region Framework Events
        private void Party_View_atInitialise()
        {
            db = new atACCContextEntities();
            P_Party = new Party();
            accountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 1).ToList();
            cmbAccount.DataSource = accountLedgers;
            cmbAccount.DisplayMember = "LedgerName";
            cmbAccount.ValueMember = "id";
            PopulateParties();
            txtCode.Focus();      
        }
        
        private void Party_View_atAfterInitialise()
        {
            txtCode.Focus();
        }

        private void Party_View_atNewClick(object source)
        {
            P_Party = new Party();
            rbtActive.Checked = true;
            txtCode.Focus();             
        }

        private bool Party_View_atValidate(object source)
        {
            if(txtCode.Text==""){errProvider.SetError(txtCode, "Party Code Must be Entered !");return false;}
            if(txtName.Text== ""){ errProvider.SetError(txtName, "Party Name Must Be Entered !"); return false; }
            if(cmbAccount.Text == "") { errProvider.SetError(cmbAccount, "Account Should Be Selected !"); return false;}  
            return true;
        }

        private bool Party_View_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                P_Party = new Party();
                P_Party.ContextID = 40;
                P_Party.LocationID = GlobalFunctions.LoginLocationID;
                P_Party.LoginUserID = GlobalFunctions.LoginUserID;
                P_Party.Code = txtCode.Text;
                P_Party.Name = txtName.Text;
                P_Party.FK_Account = cmbAccount.SelectedValue.ToString().ToInt32();
                P_Party.Status=rbtActive.Checked?1:0;
                db.Parties.AddObject(P_Party);

                P_PartyContactDTL = new PartyContactDTL();
                P_PartyContactDTL.ContactPerson = txtContactPerson.Text;
                P_PartyContactDTL.Address1 = txtAdd1.Text;
                P_PartyContactDTL.Address2 = txtAdd2.Text;
                P_PartyContactDTL.Address3 = txtAdd3.Text;
                P_PartyContactDTL.City = txtCity.Text;
                P_PartyContactDTL.PostalCode = txtPostalcode.Text;
                P_PartyContactDTL.TelephoneNumber = txtTelephone.Text;
                P_PartyContactDTL.MobileNumber = txtMobile.Text;
                P_PartyContactDTL.Email = txtEmail.Text;
                P_PartyContactDTL.FK_PartyID = P_Party.id;               
                db.PartyContactDTLs.AddObject(P_PartyContactDTL);
                db.SaveChanges();
            }
            else
            {
                P_Party.ContextID = 40;
                P_Party.LocationID = GlobalFunctions.LoginLocationID;
                P_Party.LoginUserID = GlobalFunctions.LoginUserID;
                P_Party.Code = txtCode.Text;
                P_Party.Name = txtName.Text;
                P_Party.FK_Account = cmbAccount.SelectedValue.ToString().ToInt32();
                P_Party.Status = rbtActive.Checked?1:0;
                db.ObjectStateManager.ChangeObjectState(P_Party, EntityState.Modified);
               
                P_PartyContactDTL.ContactPerson = txtContactPerson.Text;
                P_PartyContactDTL.Address1 = txtAdd1.Text;
                P_PartyContactDTL.Address2 = txtAdd2.Text;
                P_PartyContactDTL.Address3 = txtAdd3.Text;
                P_PartyContactDTL.City = txtCity.Text;
                P_PartyContactDTL.PostalCode = txtPostalcode.Text;
                P_PartyContactDTL.TelephoneNumber = txtTelephone.Text;
                P_PartyContactDTL.MobileNumber = txtMobile.Text;
                P_PartyContactDTL.Email = txtEmail.Text;
                P_PartyContactDTL.FK_PartyID = P_Party.id;
                db.ObjectStateManager.ChangeObjectState(P_PartyContactDTL, EntityState.Modified);
                db.SaveChanges();
            }
            PopulateParties();
            return true;
        }

        private void Party_View_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            e.SearchEntityList = P_Parties;
        }

        private bool Party_View_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            P_Party = (Party)e.GetSelectedEntity();
            if (P_Party != null)
            {
                txtCode.Text = P_Party.Code;
                txtName.Text = P_Party.Name;
                cmbAccount.SelectedValue = P_Party.FK_Account;
                P_PartyContactDTL = db.PartyContactDTLs.Where(x => x.FK_PartyID == P_Party.id).Single();
                txtContactPerson.Text = P_PartyContactDTL.ContactPerson;
                txtAdd1.Text = P_PartyContactDTL.Address1;
                txtAdd2.Text = P_PartyContactDTL.Address2;
                txtAdd3.Text = P_PartyContactDTL.Address3;
                txtCity.Text = P_PartyContactDTL.City;
                txtPostalcode.Text = P_PartyContactDTL.PostalCode;
                txtTelephone.Text = P_PartyContactDTL.TelephoneNumber;
                txtMobile.Text = P_PartyContactDTL.MobileNumber;
                txtEmail.Text = P_PartyContactDTL.Email;
            }
            return true;
        }

    
        private bool Party_View_atDelete(object source, DeleteClickEventArgs e)
        {
            db.DeleteObject(P_PartyContactDTL);
            db.DeleteObject(P_Party);
            db.SaveChanges();
            PopulateParties();
            return true;
        }
        #endregion
        #region Private Variables
        public void PopulateParties()
        {
            P_Parties = db.Parties.ToList();
        }
        #endregion

        private void Party_View_Load(object sender, EventArgs e)
        {
            txtCode.Focus();
            rbtActive.Checked = true;
        }

        private void txtEmail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SaveClick(); }
        }

    }
}
