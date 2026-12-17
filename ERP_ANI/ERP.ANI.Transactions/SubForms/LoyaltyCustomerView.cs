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
using System.Reflection;
using LocalORM;
using atACCFramework.ReportBases;
namespace atACC.ANI.Transactions
{
    public partial class LoyaltyCustomerView : SearchFormBase2
    {
        #region Constructor
        public LoyaltyCustomerView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            entLoyaltyCustomer = new LoyaltyCustomer();
            anihelper = new ANIHelper();
            FromOtherForm = false;
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
        }
        public LoyaltyCustomerView(string _sInputString, bool _blnFromMobile, int _iAccountID)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            entLoyaltyCustomer = new LoyaltyCustomer();
            anihelper = new ANIHelper();
            blnFromMobile = _blnFromMobile;
            FromOtherForm = true;
            sInputString = _sInputString;
            iAccountID = _iAccountID;
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
        }
        #endregion

        #region Private Variable
        LoyaltyCustomer entLoyaltyCustomer;
        List<LoyaltyCard> entLoyaltyCards;
        List<LoyaltyCard> entLoyaltyCardsOld;
        List<AccountLedger> entAccounts;
        List<MasterValue> entCardTypes;
        List<MasterValue> entCardStatus;
        ANIHelper anihelper;
        atACCContextEntities db;
        bool blnFromMobile;
        string sInputString;
        int iAccountID;
        List<MultiRate> entMultirates;
        #endregion

        #region Public Properties
        public int iCurrentCustomerID { get; set; }
        public int iCurrentCardID { get; set; }
        public string strCurrentMobileNumber { get; set; }
        public string strCurrentCustomerName { get; set; }
        #endregion

        #region Public Methods
        public override void ReLoadData(int _customerHdrID)
        {
            db = atContext.CreateContext();
            entLoyaltyCustomer = db.LoyaltyCustomers.Where(x => x.id == _customerHdrID).SingleOrDefault();
            if (entLoyaltyCustomer != null)
            {
                txtMobileNumber.Text = entLoyaltyCustomer.MobileNo;
                txtCustomerName.Text = entLoyaltyCustomer.CustomerName;
                txtAddress1.Text = entLoyaltyCustomer.Address1;
                txtAddress2.Text = entLoyaltyCustomer.Address2;
                txtAddress3.Text = entLoyaltyCustomer.Address3;
                chkActive.Checked = entLoyaltyCustomer.Status.toBool();
                if (entLoyaltyCustomer.FK_MultiRateID != null)
                {
                    cmbMultirate.SelectedValue = entLoyaltyCustomer.FK_MultiRateID;
                }
                if (entLoyaltyCustomer.FK_AccountID != null)
                {
                    cmbAccount.SelectedValue = entLoyaltyCustomer.FK_AccountID;
                }
                entLoyaltyCards = db.LoyaltyCards.Where(x => x.FK_LoyaltyCustomerID == _customerHdrID).ToList();
                entLoyaltyCardsOld = new List<LoyaltyCard>(entLoyaltyCards);
                fnBindGrid();
            }
        }
        #endregion

        #region Private Methods
        private void fnClearAll()
        {
            entLoyaltyCustomer = new LoyaltyCustomer();
            entLoyaltyCards = new List<LoyaltyCard>();
            entLoyaltyCardsOld = new List<LoyaltyCard>();
            cmbAccount.SelectedIndex = -1;
            cmbMultirate.SelectedIndex = -1;
            chkActive.Checked = true;
            fnBindGrid();
            txtMobileNumber.Focus();
            entLoyaltyCustomer = new LoyaltyCustomer();
        }
        private void fnBindGrid()
        {
            dgCards.AutoGenerateColumns = false;
            dgCards.DataSource = null;
            bindCard.DataSource = null;
            bindCard.DataSource = entLoyaltyCards;
            dgCards.DataSource = bindCard;
        }
        private void initEntities()
        {
            entLoyaltyCards = new List<LoyaltyCard>();
            entLoyaltyCardsOld = new List<LoyaltyCard>();
            entAccounts = anihelper.GetCashorPartyEntity(db);
            entCardTypes = db.MasterValues.Where(x => x.FK_MasterTypeID ==(int)ENMasterTypeT4.LoyaltyCardTypes).OrderBy(x => x.Name).ToList();
            entCardStatus = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LoyaltyCardStatus).OrderBy(x => x.Name).ToList();
            entMultirates = db.MultiRates.OrderBy(x => x.RateName).ToList();
        }
        private void fnPopulateCombos()
        {
            cmbAccount.DisplayMember = "LedgerName";
            cmbAccount.ValueMember = "id";
            cmbAccount.DataSource = entAccounts;

            colCardStatus.DisplayMember = "Name";
            colCardStatus.ValueMember = "id";
            colCardStatus.DataSource = entCardStatus;

            colCardTypes.DisplayMember = "Name";
            colCardTypes.ValueMember = "id";
            colCardTypes.DataSource = entCardTypes;

            cmbMultirate.DisplayMember = "RateName";
            cmbMultirate.ValueMember = "id";
            cmbMultirate.DataSource = entMultirates;
        }
        #endregion

        #region Form Events
        private void LoyaltyCustomerView_atInitialise()
        {
            initEntities();
            fnPopulateCombos();
            fnBindGrid();
            ShareButton.Visible = false;
            SettingsButton.Visible = false;
            MinimizeButton.Visible = false;
            MaximizeButton.Visible = false;
            btnGenerateCard.Enabled = false;
        }
        private void LoyaltyCustomerView_atAfterInitialise()
        {
            chkActive.Checked = true;
            if (blnFromMobile)
            {
                txtMobileNumber.Text = sInputString;
                txtMobileNumber.SelectionStart = txtMobileNumber.Text.Length;
                txtCustomerName.Focus();
            }
            else
            {
                txtCustomerName.Text = sInputString;
            }
            cmbAccount.SelectedValue = iAccountID;
            if (GlobalFunctions.blnMultirateInLoyaltyCustomer)
            {
                lblmultiratecap.Visible = cmbMultirate.Visible = true;
            }
            txtMobileNumber.SelectionStart = txtMobileNumber.Text.Length;
        }
        private void LoyaltyCustomerView_atNewClick(object source)
        {
            fnClearAll();
        }
        private bool LoyaltyCustomerView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                entLoyaltyCustomer = new LoyaltyCustomer();
            }
            entLoyaltyCustomer.CustomerName = txtCustomerName.Text;
            entLoyaltyCustomer.Address1 = txtAddress1.Text;
            entLoyaltyCustomer.Address2 = txtAddress2.Text;
            entLoyaltyCustomer.Address3 = txtAddress3.Text;
            entLoyaltyCustomer.MobileNo = txtMobileNumber.Text;
            entLoyaltyCustomer.LocationID = GlobalFunctions.LoginLocationID;
            entLoyaltyCustomer.LoginUserID = GlobalFunctions.LoginUserID;
            entLoyaltyCustomer.Status = chkActive.Checked;
            if(cmbMultirate.SelectedValue!=null)
            {
                entLoyaltyCustomer.FK_MultiRateID = cmbMultirate.SelectedValue.ToString().ToInt32();
            }
            if (cmbAccount.SelectedValue != null)
            {
                entLoyaltyCustomer.FK_AccountID = cmbAccount.SelectedValue.ToInt32();
            }
            if (NewRecord)
            {
                db.LoyaltyCustomers.AddObject(entLoyaltyCustomer);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entLoyaltyCustomer, System.Data.EntityState.Modified);
            }
            #region Removing Deleted Grid Items
            var a1 = entLoyaltyCardsOld.Select(x => new { id = x.id });
            var a2 = entLoyaltyCards.Select(y => new { id = y.id });
            var deletedItems = a1.Except(a2);
            foreach (var deletedItem in deletedItems)
            {
                LoyaltyCard delItem = entLoyaltyCardsOld.Where(x => x.id == deletedItem.id).First();
                db.LoyaltyCards.DeleteObject(delItem);
                entLoyaltyCards.Remove(delItem);
            }
            #endregion
            #region Adding or Updating LoyaltyCards
            foreach (LoyaltyCard loyaltyCard in bindCard.List)
            {
                if (loyaltyCard.CardNo!=null && loyaltyCard.CardNo != "" && loyaltyCard.FK_MVCardTypes != null && loyaltyCard.FK_MVCardStatus != null)
                {
                    loyaltyCard.LocationID = GlobalFunctions.LoginLocationID;
                    loyaltyCard.LoginUserID = GlobalFunctions.LoginUserID;
                    loyaltyCard.FK_LoyaltyCustomerID = entLoyaltyCustomer.id;
                    if (db.LoyaltyCards.Where(x => x.id == loyaltyCard.id).ToList().Count == 0)
                    {
                        db.LoyaltyCards.AddObject(loyaltyCard);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(loyaltyCard, System.Data.EntityState.Modified);
                    }
                }
            }
            #endregion
            db.SaveChanges();

            if (FromOtherForm)
            {
                iCurrentCustomerID = entLoyaltyCustomer.id;
                LoyaltyCard _loyaltyCard= entLoyaltyCards.Where(x => x.FK_MVCardStatus == (int)ENMVLoyaltyCardStatus.Open).OrderBy(x => x.id).FirstOrDefault();
                if (_loyaltyCard != null)
                {
                    iCurrentCardID = _loyaltyCard.id;
                }
                else
                {
                    iCurrentCardID = 0;
                }
                strCurrentCustomerName = txtCustomerName.Text;
                strCurrentMobileNumber = txtMobileNumber.Text;
                this.DialogResult = DialogResult.OK;
            }
            return true;
        }

        private bool LoyaltyCustomerView_atValidate(object source)
        {

            if (txtCustomerName.Text.Trim() == "") { errProvider.SetError(txtCustomerName, MessageKeys.MsgCustomerNameMustBeEntered); txtCustomerName.Focus(); return false; }
            if (txtMobileNumber.Text.Trim() == "") { errProvider.SetError(txtMobileNumber, MessageKeys.MsgMobileNumberMustBeEntered); txtMobileNumber.Focus(); return false; }
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                if (db1.LoyaltyCustomers.Where(x => x.MobileNo == txtMobileNumber.Text
                    && x.id != entLoyaltyCustomer.id).Any())
                {
                    errProvider.SetError(txtMobileNumber, MessageKeys.MsgCustomerWithSameMobileNumberAlreadyExists); txtMobileNumber.Focus(); return false; 
                }
            }
            return true;
        }
        private void LoyaltyCustomerView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.LoyaltyCustomer;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        private bool LoyaltyCustomerView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                fnClearAll();                
                LoyaltyCustomerSearch entLoyaltyCustomerSearch = new LoyaltyCustomerSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entLoyaltyCustomerSearch).Id);
                btnGenerateCard.Enabled = true;

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
            return true;
        }
        private bool LoyaltyCustomerView_atDelete(object source, DeleteClickEventArgs e)
        {
            foreach (LoyaltyCard loyaltyCard in entLoyaltyCards)
            {
                if (loyaltyCard.CardNo!= "")
                {
                    db.LoyaltyCards.DeleteObject(loyaltyCard);
                }
            }
            db.DeleteObject(entLoyaltyCustomer);
            db.SaveChanges();
            fnClearAll();
            return true;
        }
        private void LoyaltyCustomerView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && FromOtherForm)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void LoyaltyCustomerView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            txtMobileNumber.Focus();
            //btnGenerateCard.Enabled = false;
        }

        private void LoyaltyCustomerView_atAfterDelete(object source)
        {
            txtMobileNumber.Focus();
        }
        #endregion
         
        private void btnGenerateCard_Click(object sender, EventArgs e)
        {
            if (txtMobileNumber.Text.Trim() == string.Empty || txtCustomerName.Text.Trim() == string.Empty)
            {
                MessageBox.Show(MessageKeys.MsgEnterMobileNumber);
            }
            else
            {
                DataTable dt = new DataTable();
                DataColumn dcMobileNumber = new DataColumn("MobileNumber"); dt.Columns.Add(dcMobileNumber);
                DataColumn dcCustomerName = new DataColumn("CustomerName"); dt.Columns.Add(dcCustomerName);
                DataColumn dcAddress1 = new DataColumn("Address1"); dt.Columns.Add(dcAddress1);
                DataColumn dcAddress2 = new DataColumn("Address2"); dt.Columns.Add(dcAddress2);
                DataColumn dcAddress3 = new DataColumn("Address3"); dt.Columns.Add(dcAddress3);
                DataColumn dcAccount = new DataColumn("Account"); dt.Columns.Add(dcAccount);
                DataColumn dcCardNumber = new DataColumn("CardNo"); dt.Columns.Add(dcCardNumber);
                DataColumn dcCardTypes = new DataColumn("CardTypes"); dt.Columns.Add(dcCardTypes);
                DataColumn dcCardStatus = new DataColumn("CardStatus"); dt.Columns.Add(dcCardStatus);

                foreach (LoyaltyCard loyaltyCard in entLoyaltyCards)
                {
                    if (loyaltyCard.CardNo != "")
                    {
                        DataRow drow = dt.NewRow();
                        drow["MobileNumber"] = txtMobileNumber.Text;
                        drow["CustomerName"] = txtCustomerName.Text;
                        drow["Address1"] = txtAddress1.Text;
                        drow["Address2"] = txtAddress2.Text;
                        drow["Address3"] = txtAddress3.Text;
                        drow["Account"] = cmbAccount.Text;
                        drow["CardNo"] = loyaltyCard.CardNo;
                        switch (loyaltyCard.FK_MVCardTypes)
                        {
                            case (int)ENMVLoyaltyCardTypes.Platinum:
                                drow["CardTypes"] = "Platinum";
                                break;
                            case (int)ENMVLoyaltyCardTypes.Gold:
                                drow["CardTypes"] = "Gold";
                                break;
                            case (int)ENMVLoyaltyCardTypes.Silver:
                                drow["CardTypes"] = "Silver";
                                break;
                        }
                        switch (loyaltyCard.FK_MVCardStatus)
                        {
                            case (int)ENMVLoyaltyCardStatus.Close:
                                drow["CardStatus"] = "Close";
                                break;
                            case (int)ENMVLoyaltyCardStatus.Expired:
                                drow["CardStatus"] = "Expired";
                                break;
                            case (int)ENMVLoyaltyCardStatus.Lost:
                                drow["CardStatus"] = "Lost";
                                break;
                            case (int)ENMVLoyaltyCardStatus.Open:
                                drow["CardStatus"] = "Open";
                                break;
                            case (int)ENMVLoyaltyCardStatus.Stolen:
                                drow["CardStatus"] = "Stolen";
                                break;
                        }
                        dt.Rows.Add(drow);
                    }
                }
                DataSet ds = new DataSet();
                dt.TableName = "DataSetLoyaltyCustomer";
                ds.Tables.Add(dt);
                List<atReportParameter> entReportParameters = new List<atReportParameter>();
                entReportParameters.Add(new atReportParameter("Address2", GlobalFunctions.sCompanyAddress2));
                //entReportParameters.Add(new atReportParameter("Address3", GlobalFunctions.sCompanyAddress3));
                //entReportParameters.Add(new atReportParameter("City", GlobalFunctions.sCompanyCity));
                //entReportParameters.Add(new atReportParameter("State", GlobalFunctions.sCompanyState));
                //entReportParameters.Add(new atReportParameter("Country", GlobalFunctions.sCompanyCountry));
                //entReportParameters.Add(new atReportParameter("PostalCode", GlobalFunctions.sCompanyPostalCode));
                //entReportParameters.Add(new atReportParameter("Telephone", GlobalFunctions.sCompanyTelephone));
                //entReportParameters.Add(new atReportParameter("Mobile", GlobalFunctions.sCompanyMobile));
                //entReportParameters.Add(new atReportParameter("Fax", GlobalFunctions.sCompanyFax));
                //entReportParameters.Add(new atReportParameter("Email", GlobalFunctions.sCompanyEmail));
                //entReportParameters.Add(new atReportParameter("WebSite", GlobalFunctions.sCompanyWebSite));
                //entReportParameters.Add(new atReportParameter("GSTNumber", GlobalFunctions.sCompanyGSTNumber));
                //entReportParameters.Add(new atReportParameter("VATNumber", GlobalFunctions.sCompanyVATNumber));
                //entReportParameters.Add(new atReportParameter("Tax1Number", GlobalFunctions.sCompanyTax1Number));
                //entReportParameters.Add(new atReportParameter("Tax2Number", GlobalFunctions.sCompanyTax2Number));
                //entReportParameters.Add(new atReportParameter("Tax3Number", GlobalFunctions.sCompanyTax3Number));
                atReportViewer rptV = new atReportViewer();
                rptV.frmReportBase = null;
                rptV.Show();
                rptV.ShowReport(Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\LoyaltyCustomerCard.rdlc", ds, entReportParameters);
                
            }
        }
    }
}
