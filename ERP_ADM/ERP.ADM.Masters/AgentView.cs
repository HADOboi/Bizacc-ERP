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
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
namespace atACC.ADM.Masters
{
    public partial class AgentView : SearchFormBase2
    {
        #region Constructor
        ToolTip tooltip;
        public AgentView()
        {
            InitializeComponent();
            iContextID = 1130;
         //   lenin 2
         // lenin 3 hi naseeb jhjhj
            // lenin
            // Agent Constructor
            // chane 123
            // Hi Dinesh
        }
        public AgentView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 1130;
        }
        #endregion

        #region Private Variables
        Agent m_Agent;
        List<Agent> m_Agents;
        AgentDTL m_AgentDTL;
        AccountLedger Ledger;
        List<CurrencyClass> entCurrencys;
        ANIHelper aniHelper;
        atACCContextEntities db;
        string m_NumberFormat;
        bool onLoad = true;
        #endregion
        
        #region Public Properties
        public Agent CurrentAget { get; set; }
        #endregion
        
        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Agent, 0, 0,txtCode.Text);
              
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateAgents()
        {
            try
            {
                m_Agents = db.Agents.Where(x=>(GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x=>x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCountry()
        {
            try
            {
                entCurrencys = (List<CurrencyClass>)db.CurrencyHDRs.ToList().Select(x => new CurrencyClass { Id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).OrderBy(x=>x.CurrencyName).ToList();
                cmbCurrency.DisplayMember = "CurrencyName";
                cmbCurrency.ValueMember = "Id";
                cmbCurrency.DataSource = entCurrencys;
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAgentGroup()
        {
            try
            {
                var AgentGroup = db.AgentDTLs.ToList();
                CmbAgentGroup.DataSource = AgentGroup
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .GroupBy(x => x.AgentGroup).Select(y => y.FirstOrDefault()).Where(x => x.AgentGroup != "").OrderBy(x => x.AgentGroup).ToList();
                CmbAgentGroup.DisplayMember = "AgentGroup";
                CmbAgentGroup.ValueMember = "id";
                CmbAgentGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowMulticurrencyBasedOnSettings()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency))
                {
                    cmbCurrency.Visible = false;
                    txtExRate.Visible = false;
                    lblCurrency.Visible = false;
                    lblExRate.Visible = false;
                    lblMandatory4.Visible = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectCompanyCurrencyExRate()
        {
            try
            {
                if (cmbCurrency.SelectedValue.ToString2().ToInt32() == GlobalFunctions.CompanyCurrencyID)
                {
                    txtExRate.Enabled = false;
                    return;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(cmbCurrency, MessageKeys.MsgChooseCurrency);
                tooltip.SetToolTip(txtExRate, MessageKeys.MsgEnterExchangeRate);
                tooltip.SetToolTip(rbtActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(rbtInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtContPerson, MessageKeys.MsgEnterContactPerson);
                tooltip.SetToolTip(txtAdd1, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtAdd2, MessageKeys.MsgEnterAddress2);
                tooltip.SetToolTip(txtAdd3, MessageKeys.MsgEnterAddress3);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPcode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(CmbAgentGroup, MessageKeys.MsgEnterAgentGroup); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtExRate.Format = m_NumberFormat;
                txtCommissionPercentage.Format = m_NumberFormat;

                lblAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
                txtAccountDescription.Visible = GlobalFunctions.blnArabicAccountNameAndGroupName;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Agent agent = db.Agents.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (agent != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(agent.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAccount.Text = txtName.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    txtContPerson.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtInactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    txtContPerson.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtContPerson_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == true && e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    if (rbtActive.Checked)
                    {
                        rbtActive.Focus();
                    }
                    else 
                    {
                        rbtInactive.Focus();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.SelectedValue != null)
                {
                    int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                    CurrencyClass entCurrency = entCurrencys.Where(x => x.Id == iCurrencyID).SingleOrDefault();
                    Company company = db.Companies.Single();
                    int _sourcecurrencyId = company.FK_Currency.toInt32();
                    int _destinationCurrencyID = entCurrency.Id;
                    txtExRate.Value = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCurrency_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                SelectCompanyCurrencyExRate();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbAgentGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameWork Events
        private void AgentView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                m_Agent = new Agent();
                Ledger = new AccountLedger();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void AgentView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                rbtActive.Checked = true;
                GetSeqNo();
                LoadSettings();
                ShowToolTip();
                PopulateAgents();
                PopulateCountry();
                PopulateAgentGroup();
                ShowMulticurrencyBasedOnSettings();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                cmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void AgentView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_Agent = new Agent();
                rbtActive.Checked = true;
                txtCode.Focus();
                GetSeqNo();
                onLoad = true;
                PopulateAgents();
                PopulateAgentGroup();
                ShowMulticurrencyBasedOnSettings();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                cmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool AgentView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cmbCurrency.Text.Trim() == "") { errProvider.SetError(cmbCurrency, MessageKeys.MsgChooseCurrency); cmbCurrency.Focus(); return false; }
                if (txtExRate.Text.Trim() == "") { errProvider.SetError(txtExRate, MessageKeys.MsgEnterExchangeRate); txtExRate.Focus(); return false; }
                if (txtCommissionPercentage.Text.Trim() == "") { errProvider.SetError(txtCommissionPercentage, MessageKeys.MsgPercentageMustBeEntered);txtCommissionPercentage.Focus();return false; }
                if (!GlobalFunctions.IsValidPincode(txtPcode.Text))
                {
                    errProvider.SetError(txtPcode, MessageKeys.MsgInvalidPincode);
                    txtPcode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    txtMobile.Focus();
                    return false;
                }
                if( !GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {
                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    txtEmail.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool AgentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                 if (NewRecord)
                {
                    GetSeqNo();
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = cmbCurrency.SelectedValue.ToString().ToInt32();
                    Ledger = objHelper.CreateAccount(ref db, (int)EnContextID.ANI_AgentView, txtCode.Text, txtAccount.Text, 40, CurrencyID, rbtActive.Checked ? 1 : 0,txtAccountDescription.Text); //**Create Account From Agent** Using Common Solution From atACCCommon.sln//
                }
                else if (!NewRecord)
                {
                    ANIHelper objHelper = new ANIHelper();
                    int CurrencyID = cmbCurrency.SelectedValue.ToString().ToInt32();
                    objHelper.UpdateAccount(ref db, (int)EnContextID.ANI_AgentView, txtAccount.Text, 40, CurrencyID, rbtActive.Checked ? 1 : 0, Ledger, txtAccountDescription.Text); //**To Update the AccountCreateion**Using Common Solution from atACCCommon.sln**//
                }
                if (NewRecord)
                {
                    m_Agent = new Agent();
                    m_AgentDTL = new AgentDTL();
                }

                //** Main Details ** Table = TB_ADM_Agent//
                m_Agent.ContextID = iContextID;
                m_Agent.LocationID = GlobalFunctions.LoginLocationID;
                m_Agent.LoginUserID = GlobalFunctions.LoginUserID;
                m_Agent.Code = txtCode.Text;
                m_Agent.Name = txtName.Text;
                m_Agent.FK_Account = Ledger.id;
                m_Agent.FK_CurrencyHDRID = cmbCurrency.SelectedValue.ToString2().ToInt32();
                if (txtExRate.Text.ToDecimal() == 0)
                {
                    txtExRate.Text = "1";
                }
                else
                {
                    m_Agent.ExRate = txtExRate.Text.ToDecimal();
                }
                m_Agent.CommissionPercentage = txtCommissionPercentage.Text.ToDecimal();
                m_Agent.Status = rbtActive.Checked ? 1 : 0;

                //** Contact Details ** Table = TB_ADM_AgentDTL**//
                m_AgentDTL.ContextID = iContextID;
                m_AgentDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_AgentDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_AgentDTL.ContactPerson = txtContPerson.Text;
                m_AgentDTL.Address1 = txtAdd1.Text;
                m_AgentDTL.Address2 = txtAdd2.Text;
                m_AgentDTL.Address3 = txtAdd3.Text;
                m_AgentDTL.City = txtCity.Text;
                m_AgentDTL.State = txtState.Text;
                m_AgentDTL.Country = CmbCountry.Text;
                m_AgentDTL.PostalCode = txtPcode.Text;
                m_AgentDTL.TelephoneNumber = txtTelephone.Text;
                m_AgentDTL.MobileNumber = txtMobile.Text;
                m_AgentDTL.Email = txtEmail.Text;
                m_AgentDTL.AgentGroup = CmbAgentGroup.Text;
                m_AgentDTL.FK_AgentID = m_Agent.id;
                m_AgentDTL.AgentImage = atImageframe.ImageData;

                if(NewRecord)
                {
                    db.Agents.AddObject(m_Agent);
                    db.AgentDTLs.AddObject(m_AgentDTL);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Agent, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_AgentDTL, EntityState.Modified);
                }

                aniHelper.UpdateExchangeRate(db, iContextID, cmbCurrency.SelectedValue.ToString2().ToInt32(), txtExRate.Text.ToDecimal());
                db.SaveChanges();
                CurrentAget = m_Agent;
                if (FromOtherForm)
                {
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_AgentCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence,MessageBoxButtons.YesNo)== DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return AgentView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("IX_TB_ADM_Agent_name"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgAgent + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_LedgerName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgLedger + " (" + txtAccount.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool AgentView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void AgentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vAgent = m_Agents.Select(x => new { id = x.id, Code = x.Code, AgentName = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vAgent;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                m_Agent = db.Agents.Where(x => x.id == ID).SingleOrDefault();
                if (m_Agent != null)
                {
                    //**Main Details**//
                    txtCode.Text = m_Agent.Code;
                    txtName.Text = m_Agent.Name;
                    Ledger = db.AccountLedgers.ToList().Where(x => x.id == m_Agent.FK_Account).First();
                    txtAccount.Text = Ledger.LedgerName;
                    txtAccountDescription.Text = Ledger.LedgerName2;
                    cmbCurrency.SelectedValue = m_Agent.FK_CurrencyHDRID;
                    rbtActive.Checked = m_Agent.Status == 1 ? true : false;
                    rbtInactive.Checked = m_Agent.Status == 1 ? false : true;
                    txtCommissionPercentage.Value = m_Agent.CommissionPercentage.Value;
                    m_AgentDTL = db.AgentDTLs.Where(x => x.FK_AgentID == m_Agent.id).Single();

                    //**Contact Details**//
                    txtContPerson.Text = m_AgentDTL.ContactPerson;
                    txtAdd1.Text = m_AgentDTL.Address1;
                    txtAdd2.Text = m_AgentDTL.Address2;
                    txtAdd3.Text = m_AgentDTL.Address3;
                    txtCity.Text = m_AgentDTL.City;
                    txtState.Text = m_AgentDTL.State;
                    CmbCountry.Text = m_AgentDTL.Country;
                    txtPcode.Text = m_AgentDTL.PostalCode;
                    txtTelephone.Text = m_AgentDTL.TelephoneNumber;
                    txtMobile.Text = m_AgentDTL.MobileNumber;
                    txtEmail.Text = m_AgentDTL.Email;
                    CmbAgentGroup.Text = m_AgentDTL.AgentGroup;
                    atImageframe.ImageData = m_AgentDTL.AgentImage;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool AgentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vAgent = new { id = 0, Code = "", AgentName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vAgent).id);
                    
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool AgentView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void AgentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
                SelectCompanyCurrencyExRate();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool AgentView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(Ledger);         //**Delete First Ledger from Table AccountLedger**
                db.DeleteObject(m_AgentDTL);     //**Delete AgentDetails from Table AgentDTL**
                db.DeleteObject(m_Agent);        //**Delete Agent from Table Agent**
                db.SaveChanges();
                PopulateAgents();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void AgentView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion
    }
}
