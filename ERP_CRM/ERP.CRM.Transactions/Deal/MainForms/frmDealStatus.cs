using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Masters;
using atACC.CRM.Transactions.User_Controls;
using atACC.ADM.Masters;
using atACC.CRM.Masters.Forms;
namespace atACC.CRM.Transactions
{
    public partial class frmDealStatus : FormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        DealHDR entDealHDR;
        CommonLibClasses objLib;
        bool onLoad = true;
        #endregion

        #region Private Methods
        private void PopulateStatus()
        {
            try
            {
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.DealStatus)
                    .OrderBy(x => x.id).ToList();
                cmbStatus.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateClosedBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                cmbClosedBy.DataSource = entEmployees;
                cmbClosedBy.DisplayMember = "Name";
                cmbClosedBy.ValueMember = "id";
                cmbClosedBy.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadDealInfo(int DealHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("DealHDRID", DealHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetDealDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atDealInfo.DealName = row["DealName"].ToString();
                atDealInfo.MobileNo = row["MobileNumber"].ToString();
                atDealInfo.DealSource = row["DealSource"].ToString();
                atDealInfo.DealMode = row["DealMode"].ToString();
                atDealInfo.DealStatus = row["DealStatus"].ToString();
                atDealInfo.DealStage = row["DealStage"].ToString();
                atDealInfo.DealRating = row["RatingOfDeal"].ToInt32();
            }
        }
        private void fnClearAll()
        {
            txtDealVoucherNo.Text = string.Empty;
            txtDealVoucherNo.Tag = null;
            txtDealName.Text = txtCustomer.Text = string.Empty;
            cmbStatus.SelectedIndex = -1;
            dtClosingDate.Value = DateTime.Now;
            atDealInfo.DealRating = ratDeal.Rating = 0;
            atDealInfo.DealName = atDealInfo.MobileNo = atDealInfo.DealSource = atDealInfo.DealMode = atDealInfo.DealStatus = atDealInfo.DealStage = string.Empty;
            dtClosingDate.Visible = lblClosingDate.Visible = false;
        }
        private bool Validation()
        {
            try
            {
                if (txtDealVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtDealVoucherNo, MessageKeys.MsgDealMustBeSpecified);
                    txtDealVoucherNo.Focus();
                    return false;
                }
                if (cmbStatus.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgStatusMustBeChosen);
                    cmbStatus.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
           
        }
        private void CreateParty(int _DealHDRID)
        {
            CRMPartyDTL pty = dbCRM.CRMPartyDTLs.Where(x => x.FK_DealHDRID == _DealHDRID).SingleOrDefault();
            if (pty == null)
            {
                DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == _DealHDRID).SingleOrDefault();
                DealAdditionalHDR entDealAddHDR = dbCRM.DealAdditionalHDRs.Where(x => x.FK_DealHDRID == _DealHDRID).SingleOrDefault();
                Party entParty = new Party();
                PartyDTL entPartyDTL = new PartyDTL();
                CRMPartyDTL entCRMPartyDTL = new CRMPartyDTL();
                ANIHelper3 objHelper = new ANIHelper3();
                

                entParty.Code = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Party, 0, 0, "");
                entParty.Name = entDealHDR.DealOwner;
                AccountLedger entLedger = objHelper.CreateAccount(ref dbCRM, (int)EnContextID.ANI_Party, entParty.Code, entParty.Name, (int)ENAccountGroups.Debtors, GlobalFunctions.CompanyCurrencyID, 1, entParty.Name);
                entParty.FK_Account = entLedger.id;
                entParty.Status = 1;
                entParty.FK_CurrencyHDRID = GlobalFunctions.CompanyCurrencyID;
                entParty.ExRate = 1;
                entParty.FK_AccountGroupID = (int)ENAccountGroups.Debtors;
                entPartyDTL.PartyGroup = "Debtors";

                entCRMPartyDTL.CompanyName = entDealAddHDR.CompanyName;
                entPartyDTL.Address1 = entDealAddHDR.Address1;
                entPartyDTL.Address2 = entDealAddHDR.Address2;
                entPartyDTL.Address3 = entDealAddHDR.Address3;
                entPartyDTL.City = entDealAddHDR.City;
                entPartyDTL.State = entDealAddHDR.State;
                entPartyDTL.Country = entDealAddHDR.Country;
                entPartyDTL.ShippingCountry = entDealAddHDR.Country;
                entPartyDTL.PostalCode = entDealAddHDR.PostalCode;
                entPartyDTL.TelephoneNumber = entDealAddHDR.Phone;
                entPartyDTL.MobileNumber = entDealAddHDR.MobileCountryCode.Trim() + entDealAddHDR.MobileNumber;
                entCRMPartyDTL.SocialMediaNumber = entDealAddHDR.SocialMediaCountryCode.Trim() + entDealAddHDR.SocialMediaNumber;
                entPartyDTL.Email = entDealAddHDR.Email;
                entCRMPartyDTL.WebsiteLink = entDealAddHDR.WebsiteLink;
                entPartyDTL.FK_MVOBType = (int)ENMVMTDebitOrCredit.Debit;
                entPartyDTL.OBDate = DateTime.Now;
                entPartyDTL.CreditLimit = 0;
                entPartyDTL.DayLimit = 0;
                entPartyDTL.DueDays = 0;
                entPartyDTL.MinimumBalance = 0;
                entPartyDTL.DiscountPercentage = 0;


                if (entDealHDR.FK_Agent != null)
                    entPartyDTL.FK_AgentID = entDealHDR.FK_Agent;
                else
                    entPartyDTL.FK_AgentID = null;
                if (entDealHDR.FK_LeadMode != null)
                    entCRMPartyDTL.FK_LeadMode = entDealHDR.FK_LeadMode;
                else
                    entCRMPartyDTL.FK_LeadMode = null;
                if (entDealHDR.FK_LeadSource != null)
                    entCRMPartyDTL.FK_LeadSource = entDealHDR.FK_LeadSource;
                else
                    entCRMPartyDTL.FK_LeadSource = null;
                if (entDealHDR.FK_IndustryType != null)
                    entCRMPartyDTL.FK_IndustryType = entDealHDR.FK_IndustryType;
                else
                    entCRMPartyDTL.FK_IndustryType = null;

                entCRMPartyDTL.FK_DealHDRID = _DealHDRID;
                entPartyDTL.FK_PartyID = entParty.id;
                entCRMPartyDTL.FK_PartyID = entParty.id;
                dbCRM.Parties.AddObject(entParty);
                dbCRM.PartyDTLs.AddObject(entPartyDTL);
                dbCRM.CRMPartyDTLs.AddObject(entCRMPartyDTL);
            }
            else
            {
                return;
            }
        }
        #endregion

        #region Constructor
        public frmDealStatus()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void frmUpdateDealStatus_Load(object sender, EventArgs e)
        {
            dbCRM = atContext3.CreateContext();
            objLib = new CommonLibClasses();
            PopulateStatus();
            PopulateClosedBy();
            atDealInfo.Visible = false;
            cmbClosedBy.Enabled = false;
            fnClearAll();
            txtDealVoucherNo.Focus();
        }
        private void txtDealVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchDealView frm = new SearchDealView(txtDealVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVDealStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtDealVoucherNo.Tag = frm.SelectedDealID;
                    txtDealVoucherNo.Text = frm.SelectedVoucherNo;
                    DealHDR entDealHDR = dbCRM.DealHDRs.Where(x => x.id == frm.SelectedDealID).SingleOrDefault();
                    int iSalutation = entDealHDR.FK_Salutation.ToInt32();
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtDealName.Text = entDealHDR.DealName;
                    txtCustomer.Text = Saluation + entDealHDR.DealOwner;
                    txtDealVoucherNo.SelectAll();
                    cmbStatus.SelectedValue = entDealHDR.FK_DealStatus;
                    cmbClosedBy.SelectedValue = entDealHDR.FK_HandledOrClosedBy;
                    ratDeal.Rating = entDealHDR.RatingOfDeal.ToInt32();
                    e.Handled = true;
                    if (txtDealVoucherNo.Text != string.Empty)
                    {
                        LoadDealInfo(frm.SelectedDealID);
                        atDealInfo.Visible = true;
                    }
                    else
                    {
                        atDealInfo.Visible = false;
                    }
                }
                else
                {
                    txtDealName.Text = txtDealName.Text = txtCustomer.Text = "";
                    txtDealName.SelectionStart = txtDealName.Text.Length;
                    txtDealName.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
            {
                dtClosingDate.Visible = lblClosingDate.Visible = true;
            }
            else
            {
                dtClosingDate.Visible = lblClosingDate.Visible = false;
            }
        }
        private void txtDealVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_Leave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        private void txtDealVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtDealVoucherNo.Text != string.Empty)
            {
                atDealInfo.Visible = true;
            }
        }
        private void txtDealVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atDealInfo.Visible = false;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Validation() == true)
            {
                int iDealHDRID = txtDealVoucherNo.Tag.ToInt32();
                entDealHDR = dbCRM.DealHDRs.Where(x => x.id == iDealHDRID).SingleOrDefault();
                entDealHDR.FK_DealStatus = cmbStatus.SelectedValue.ToInt32();
                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
                {
                    entDealHDR.ClosingDate = dtClosingDate.Value;
                }
                else
                {
                    entDealHDR.ClosingDate = null;
                }
                entDealHDR.RatingOfDeal = Convert.ToByte(ratDeal.Rating);
                dbCRM.ObjectStateManager.ChangeObjectState(entDealHDR, EntityState.Modified);
                if (entDealHDR.FK_PartyID == null && cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVDealStatus.Close)
                {
                    CreateParty(iDealHDRID);
                }
                dbCRM.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgUpdated);
                fnClearAll();
                CRMGlobalProperties.RefreshDashboard = true;
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
