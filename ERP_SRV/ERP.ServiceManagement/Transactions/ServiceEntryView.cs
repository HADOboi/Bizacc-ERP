using atACC.Common;
using atACC.Common.SubForms;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework.UserControls;
using atACCFramework;
using System.Data.Entity;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Reflection;
using System.Data.SqlClient;
namespace atACC.ServiceManagement
{
    public partial class ServiceEntryView : SearchFormBase2
    {
        #region Private Varibales
        string NumberFormat;
        ServiceEntry m_ServiceEntryView;
        List<ServiceEntry> m_ServiceEntryViewList;
        ServiceEntryVRL m_ServiceEntryVrl;
        List<ServiceEntryVRL> m_ServiceEntryVrlList;
        List<ServiceEntryVRL> m_ServiceEntryVrlOldList;
        ServiceEntryPayment m_ServiceEntryPayment;
        List<ServiceEntryPayment> entServiceEntryPayments;
        List<ServiceEntryPayment> entOldServiceEntryPayments;
        atACCContextEntities db;
        ToolTip tooltip;
        List<AccountLedger> entCashorParty;
        CommonLibClasses objLib;
        List<Employee> entServiceMans;
        VoucherHDR entVoucherHdrPayment;
        private bool blnPartyUnderCashInHand = false;
        int iCurrencyID;
        int iDefaultCash, iDefaultBankAccount;
        int LanguageID;
        
        public atACCFramework.BaseClasses.BeforeSearchEventArgs Before_Search;
        public object S;
        ANIHelper aniHelper;
        #endregion Private Varibales

        #region Constructors
        public ServiceEntryView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
        }
        #endregion Constructors

        #region Populate Events
        private void loadSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            int iBankID = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            Bank entDefaultBank = db.Banks.Where(x => x.id == iBankID).SingleOrDefault();
            if (entDefaultBank != null)
            {
                iDefaultBankAccount = entDefaultBank.FK_AccountID.ToInt32();
            }
        }
        private void GetSeqNo()
        {
            try
            {
              txtJobCardNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServiceEntry, 0, 0, txtJobCardNo.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateServiceEntry()
        {
            m_ServiceEntryViewList = db.ServiceEntries.ToList();
        }
        public void PopulateCombos()
        {
            try
            {
                entCashorParty = aniHelper.GetCashorPartyEntity(db);
                objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");

                cmbRepair.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.PreRepairCondition).OrderBy(x => x.Name).ToList();
                cmbRepair.DisplayMember = "Description";
                cmbRepair.ValueMember = "id";
                cmbRepair.SelectedIndex = -1;

                cmbDamageType.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.DamageType).OrderBy(x => x.Name).ToList();
                cmbDamageType.DisplayMember = "Description";
                cmbDamageType.ValueMember = "id";
                cmbDamageType.SelectedIndex = -1;

                objLib.fnFillCombo(ref cmbEnteredBy, entServiceMans, "Name", "id");

                var Complaints = db.ServiceEntries.GroupBy(x => x.Complaint).Select(y => y.FirstOrDefault()).Where(x => x.Complaint != "").ToList();
                cmbComplaints.DataSource = Complaints;
                cmbComplaints.DisplayMember = "Complaint";
                cmbComplaints.ValueMember = "id";
                cmbComplaints.SelectedIndex = -1;

                cmbCustomer.DataSource = db.ServiceEntries.GroupBy(x => x.CustomerName).Select(y=>y.FirstOrDefault()).Where(x=>x.CustomerName != "").ToList();
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "";
                cmbCustomer.SelectedIndex = -1;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
      
        private void initEntities()
        {
            m_ServiceEntryView = new ServiceEntry();
            entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
            m_ServiceEntryVrlList = db.ServiceEntryVRLs.Where("1=2").ToList();
            m_ServiceEntryVrlOldList = new List<ServiceEntryVRL>(m_ServiceEntryVrlList);
            entServiceEntryPayments = new List<ServiceEntryPayment>();
            entOldServiceEntryPayments = new List<ServiceEntryPayment>(entServiceEntryPayments);
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtJobCardNo, MessageKeys.MsgEnterJobCardNumber);
                tooltip.SetToolTip(txtSerialNo, MessageKeys.MsgEnterSeatNumber);
                tooltip.SetToolTip(cmbCustomer, MessageKeys.MsgCustomerName);
                tooltip.SetToolTip(txtAddress,MessageKeys.MsgEnterAddress);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(cmbEnteredBy,MessageKeys.MsgSelectEnteredBy);
                tooltip.SetToolTip(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                tooltip.SetToolTip(cmbRepair,MessageKeys.MsgSelectRepairCondition);
                tooltip.SetToolTip(cmbDamageType,MessageKeys.MsgDamageType);
                tooltip.SetToolTip(cmbComplaints,MessageKeys.MsgSelectComplaints);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            objLib = new CommonLibClasses();
            m_ServiceEntryView = new ServiceEntry();
            m_ServiceEntryViewList = new List<ServiceEntry>();
            entServiceEntryPayments = new List<ServiceEntryPayment>();
            txtJobCardNo.Focus();

            atAttachFrame1.ImageData = null;
            atAttachFrame2.ImageData = null;
            atAttachFrame3.ImageData = null;
            atAttachFrame4.ImageData = null;
            atDigitalSignature.ImageData = null;
        }
        private void SetLanguageID()
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                LanguageID = 2;
            }
            else
            {
                LanguageID = 1;
            }
        }
        private void GetDisplayFields()
        {
            SetLanguageID();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LanguageID", LanguageID));
            SqlHelper sqlHelper = new SqlHelper();
            DataSet dsUnits = sqlHelper.ExecuteProcedure("SPSelectServiceCaption", sqlParameters);
            if (dsUnits.Tables.Count == 0) return;
            DataTable dt = dsUnits.Tables[0];
            List<string> entDisplay = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblSerialNo.Text = item["SerialNo"].ToString2();
                    lblProductVoucherNo.Text = item["ProductVoucherNo"].ToString2();
                    lblComplaint.Text = item["Complaint"].ToString2();
                    lblComments.Text = item["Comments"].ToString2();
                }
                else
                {
                    lblSerialNo.Text = item["SerialNo"].ToString2() + " :";
                    lblProductVoucherNo.Text = item["ProductVoucherNo"].ToString2() + " :";
                    lblComplaint.Text = item["Complaint"].ToString2() + " :";
                    lblComments.Text = item["Comments"].ToString2() + " :";
                }
            }
        }
        #endregion  Populate Events

        #region Public Function
        public override void LoadVouchers()
        {
            string sTempVno = txtJobCardNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceEntries.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                //.Where(x => x. == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.JobCardNo }).ToList();
            txtJobCardNo.Items.Clear();
            txtJobCardNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtJobCardNo.SelectedIndex = 0; }
            txtJobCardNo.Text = sTempVno;
        }
        #endregion

        #region Form Event
        private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbParty.SelectedValue != null && cmbParty.SelectedValue.ToInt32() != 0 && NewRecord)
            {
                int entLedger = cmbParty.SelectedValue.ToInt32();
                int entPartyID = db.Parties.Where(x => x.FK_Account == entLedger).Select(x => x.id).SingleOrDefault();
                PartyDTL m_PartyDTL = db.PartyDTLs.Where(x => x.FK_PartyID == entPartyID).SingleOrDefault();

                if (m_PartyDTL != null)
                {
                    txtAddress.Text = m_PartyDTL.Address1;
                    txtCity.Text = m_PartyDTL.City;
                    txtState.Text = m_PartyDTL.State;
                    txtPostalCode.Text = m_PartyDTL.PostalCode;
                    txtPhone.Text = m_PartyDTL.TelephoneNumber;
                    txtMobile.Text = m_PartyDTL.MobileNumber;
                }
                else
                {
                    txtAddress.Text = string.Empty;
                    txtCity.Text = string.Empty;
                    txtState.Text = string.Empty;
                    txtPostalCode.Text = string.Empty;
                    txtPhone.Text = string.Empty;
                    txtMobile.Text = string.Empty;
                }
                
            }
            if (cmbParty.SelectedValue != null)
            {
                if (aniHelper.isUnderCashInHand(cmbParty.SelectedValue.ToInt32()))
                {
                    blnPartyUnderCashInHand = true;
                }
                else
                {
                    blnPartyUnderCashInHand = false;
                }
            }
        }
        private void txtDigitalSignature1_KeyDown(object sender, KeyEventArgs e)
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
        private void btnNewParty_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.PartyView frm = new ADM.Masters.PartyView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentParty != null)
                {
                    AccountLedger accountLedger = db.AccountLedgers.Where(x => x.id == frm.CurrentParty.FK_Account).SingleOrDefault();
                    if (accountLedger != null)
                    {
                        entCashorParty.Add(accountLedger);
                    }
                    objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                    cmbParty.SelectedValue = frm.CurrentParty.FK_Account;
                }
            }
        }
        private void btnPayments_Click(object sender, EventArgs e)
        {
            int iPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
			blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iPartyAccountID);
            ServiceEntryPaymentView payment = new ServiceEntryPaymentView(entServiceEntryPayments, NumberFormat, blnPartyUnderCashInHand);
            if (payment.ShowDialog() == DialogResult.OK)
            {

            }

        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                atACC.Common.SubForms.ItemSearchView frm = new atACC.Common.SubForms.ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID ).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
        }
        private void FrmServiceEntryView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                m_ServiceEntryView = new ServiceEntry();
                initEntities();
                LoadSettings();
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                loadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void FrmServiceEntryView_atAfterInitialise()
        {
            try
            {
                cmbParty.Focus();
                GetSeqNo();
                ShowToolTip();
                PopulateCombos();
                PopulateServiceEntry();
                GetDisplayFields();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }

        }
        private void FrmServiceEntryView_atNewClick(object source)
        {
            try
            {
                m_ServiceEntryView = new ServiceEntry();
                db = atContext.CreateContext();
                cmbParty.Focus();
                FnClearAll();
                PopulateCombos();
                ShowToolTip();
                initEntities();
                PopulateServiceEntry();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool FrmServiceEntryView_atValidate(object source)
        {
            try
            {
                if (txtJobCardNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtJobCardNo, MessageKeys.MsgJobCardNumberMustBeEntered);
                    txtJobCardNo.Focus();
                    return false;
                }
                if (txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                    txtProductName.Focus();
                    return false;
                }
                if (txtSerialNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSerialNo, MessageKeys.MsgEnterSerialNumber);
                    txtSerialNo.Focus();
                    return false;
                }
                if (txtMobile.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgMobileNumberMustBeEntered);
                    txtMobile.Focus();
                    return false;
                }
                if (cmbRepair.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRepair, MessageKeys.MsgSelectRepairCondition);
                    cmbRepair.Focus();
                    return false;
                }
                if (cmbDamageType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDamageType, MessageKeys.MsgSelectDamageType);
                    cmbDamageType.Focus();
                    return false;
                }
                if (cmbEnteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbEnteredBy, MessageKeys.MsgServicemanMustBeChosen);
                    cmbEnteredBy.Focus();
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
        private bool FrmServiceEntryView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region Saving Service Entry  Hdr Entity
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo();
                }
                PostVoucher();
                if (entVoucherHdrPayment.id != 0)
                {
                    m_ServiceEntryView.FK_PaymentHDRID = entVoucherHdrPayment.id;
                }

                m_ServiceEntryView.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceEntryView.LoginUserID = GlobalFunctions.LoginUserID;
                m_ServiceEntryView.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                m_ServiceEntryView.JobCardNo = txtJobCardNo.Text.ToString();
                m_ServiceEntryView.EntryDate = dtpEntryDate.Value;
                m_ServiceEntryView.SerialNo = txtSerialNo.Text.ToString();
                m_ServiceEntryView.FK_CashorParty = cmbParty.SelectedValue.ToInt32();

                m_ServiceEntryView.CustomerName = cmbCustomer.Text.ToString();
                m_ServiceEntryView.Address = txtAddress.Text.ToString();
                m_ServiceEntryView.City = txtCity.Text.ToString();
                m_ServiceEntryView.State = txtState.Text.ToString();
                m_ServiceEntryView.PhoneNumber = txtPhone.Text.ToString();
                m_ServiceEntryView.MobileNumber = txtMobile.Text.ToString();
                m_ServiceEntryView.PINCode = txtPostalCode.Text.ToString();

                m_ServiceEntryView.FK_ProductID = txtProductName.Tag.ToInt32();
                m_ServiceEntryView.ProductVoucherNo = txtProductVNo.Text.ToString();
                m_ServiceEntryView.FK_MVPreRepairCondition = cmbRepair.SelectedValue.ToInt32();
                m_ServiceEntryView.FK_MVDamageType = cmbDamageType.SelectedValue.ToInt32();
                m_ServiceEntryView.Complaint = cmbComplaints.Text.ToString();
                m_ServiceEntryView.Comments = txtComments.Text.ToString();
                m_ServiceEntryView.FK_EnteredBy = cmbEnteredBy.SelectedValue.ToInt32();

                // m_ServiceEntryView.FK_ApprovedBy = null;
                //   m_ServiceEntryView.ApprovalDate = null;
                //    m_ServiceEntryView.Dueon = null;
                

                if (NewRecord)
                {
                    db.ServiceEntries.AddObject(m_ServiceEntryView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceEntryView, System.Data.EntityState.Modified);
                }
                #endregion
                #region Adding and Updating of VRL Data
                if (NewRecord)
                {
                    m_ServiceEntryVrl = new ServiceEntryVRL();
                }
                m_ServiceEntryVrl.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceEntryVrl.LoginUserID = GlobalFunctions.LoginUserID;
                m_ServiceEntryVrl.FK_ServiceEntryID = m_ServiceEntryView.id;
                m_ServiceEntryVrl.DocumentName1 = txtDocumentName1.Text;
                m_ServiceEntryVrl.DocumentNo1 = txtDocumentNo1.Text;
                m_ServiceEntryVrl.Attachment1 = atAttachFrame1.ImageData;
                m_ServiceEntryVrl.DocumentName2 = txtDocumentName2.Text;
                m_ServiceEntryVrl.DocumentNo2 = txtDocumentNo2.Text;
                m_ServiceEntryVrl.Attachment2 = atAttachFrame2.ImageData;
                m_ServiceEntryVrl.DocumentName3 = txtDocumentName3.Text;
                m_ServiceEntryVrl.DocumentNo3 = txtDocumentNo3.Text;
                m_ServiceEntryVrl.Attachment3 = atAttachFrame3.ImageData;
                m_ServiceEntryVrl.DocumentName4 = txtDocumentName4.Text;
                m_ServiceEntryVrl.DocumentNo4 = txtDocumentNo4.Text;
                m_ServiceEntryVrl.Attachment4 = atAttachFrame4.ImageData;
                m_ServiceEntryVrl.CustomerSignature = atDigitalSignature.ImageData;
                if (db.ServiceEntryVRLs.Where(x => x.id == m_ServiceEntryVrl.id).ToList().Count == 0)
                {
                    db.ServiceEntryVRLs.AddObject(m_ServiceEntryVrl);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceEntryVrl, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Payments
                var p1 = entOldServiceEntryPayments.Select(x => new { id = x.id });
                var p2 = entServiceEntryPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    ServiceEntryPayment delItPay = entOldServiceEntryPayments.Where(x => x.id == deletedItem.id).First();
                    db.ServiceEntryPayments.DeleteObject(delItPay);
                }
                #endregion
                #region Adding or Updating Payments
                foreach (ServiceEntryPayment serPayment in entServiceEntryPayments)
                {
                    if (serPayment.Payment != 0)
                    {
                        serPayment.FK_ServiceEntryID = m_ServiceEntryView.id;
                        if (serPayment.FK_MVInstrumentTypeID == 0)
                        {
                            serPayment.FK_MVInstrumentTypeID = null;
                        }
                        if (db.ServiceEntryPayments.Where(x => x.id == serPayment.id).ToList().Count == 0)
                        {
                            db.ServiceEntryPayments.AddObject(serPayment);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(serPayment, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                db.SaveChanges();
                return true;
            }
            catch(UpdateException updEx)
            {

                db.DetachAllEntities();

                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);

                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }

        }
        private bool FrmServiceEntryView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                initEntities();
                PopulateServiceEntry();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void FrmServiceEntryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_ServiceEntryViewList.Select(x => new { x.id, x.JobCardNo,x.SerialNo,x.CustomerName,x.MobileNumber}).OrderByDescending(x => x.id);

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        //private void EnabledCtrl(bool val)
        //{
        //    #region
        //    atAttachFrame1.Enabled = val;
        //    atAttachFrame2.Enabled = val;
        //    atAttachFrame3.Enabled = val;
        //    atAttachFrame4.Enabled = val;
        //    atDigitalSignature.Enabled = val;
        //    txtDocumentName1.Enabled = val;
        //    txtDocumentName2.Enabled = val;
        //    txtDocumentName3.Enabled = val;
        //    txtDocumentName4.Enabled = val;
        //    txtDocumentNo1.Enabled = val;
        //    txtDocumentNo2.Enabled = val;
        //    txtDocumentNo3.Enabled = val;
        //    txtDocumentNo4.Enabled = val;
        //    lblAttachment1.Enabled = val;
        //    lblAttachment2.Enabled = val;
        //    lblAttachment3.Enabled = val;
        //    lblAttachment4.Enabled = val;
        //    lblDigitalSignature.Enabled = val;
        //    #endregion
        //}
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
             
                #region Reload Service Entry Data
                m_ServiceEntryView = db.ServiceEntries.Where(x => x.id == id).SingleOrDefault();
                if (m_ServiceEntryView != null)
                {
                    txtJobCardNo.Text = m_ServiceEntryView.JobCardNo.ToString();
                    dtpEntryDate.Value = m_ServiceEntryView.EntryDate.ToDateTime();
                    cmbParty.SelectedValue = m_ServiceEntryView.FK_CashorParty.toInt32();
                    txtSerialNo.Text = m_ServiceEntryView.SerialNo.ToString();
                    //cmbCustomer.SelectedValue = m_ServiceEntryView.FK_CashorParty.toInt32();
                    cmbCustomer.Text = m_ServiceEntryView.CustomerName.ToString();
                    txtAddress.Text = m_ServiceEntryView.Address.ToString();
                    txtCity.Text = m_ServiceEntryView.City.ToString();
                    txtState.Text = m_ServiceEntryView.State.ToString();
                    txtPostalCode.Text = m_ServiceEntryView.PINCode.ToString();
                    txtMobile.Text = m_ServiceEntryView.MobileNumber.ToString();
                    txtPhone.Text = m_ServiceEntryView.PhoneNumber.ToString();

                    txtProductName.Tag = m_ServiceEntryView.FK_ProductID;
                    txtProductVNo.Text = m_ServiceEntryView.ProductVoucherNo;
                    cmbRepair.SelectedValue = m_ServiceEntryView.FK_MVPreRepairCondition.ToInt32();
                    cmbDamageType.SelectedValue = m_ServiceEntryView.FK_MVDamageType.ToInt32();
                    cmbComplaints.Text = m_ServiceEntryView.Complaint.ToString();
                    txtComments.Text = m_ServiceEntryView.Comments.ToString();
                    cmbEnteredBy.SelectedValue = m_ServiceEntryView.FK_EnteredBy.ToInt32();
                    Product p = db.Products.Where(x => x.id == m_ServiceEntryView.FK_ProductID).Single();
                    txtProductName.Text = p.Name;


                    #endregion
                #region Reload Service VRL Data
                    m_ServiceEntryVrl = db.ServiceEntryVRLs.Where(x => x.FK_ServiceEntryID == id).SingleOrDefault();
                 
                    if (m_ServiceEntryVrl != null)
                    {
                        txtDocumentName1.Text = m_ServiceEntryVrl.DocumentName1;
                        txtDocumentNo1.Text = m_ServiceEntryVrl.DocumentNo1;
                        atAttachFrame1.ImageData = m_ServiceEntryVrl.Attachment1;

                        txtDocumentName2.Text = m_ServiceEntryVrl.DocumentName2;
                        txtDocumentNo2.Text = m_ServiceEntryVrl.DocumentNo2;
                        atAttachFrame2.ImageData = m_ServiceEntryVrl.Attachment2;

                        txtDocumentName3.Text = m_ServiceEntryVrl.DocumentName3;
                        txtDocumentNo3.Text = m_ServiceEntryVrl.DocumentNo3;
                        atAttachFrame3.ImageData = m_ServiceEntryVrl.Attachment3;

                        txtDocumentName4.Text = m_ServiceEntryVrl.DocumentName4;
                        txtDocumentNo4.Text = m_ServiceEntryVrl.DocumentNo4;
                        atAttachFrame4.ImageData = m_ServiceEntryVrl.Attachment4;

                        atDigitalSignature.ImageData = m_ServiceEntryVrl.CustomerSignature;




                    }

                    #endregion
                #region Reload Service Entry Payment Data
                entServiceEntryPayments = db.ServiceEntryPayments.Where(x => x.FK_ServiceEntryID == m_ServiceEntryView.id).ToList();
                entOldServiceEntryPayments = new List<ServiceEntryPayment>(entServiceEntryPayments);
                #endregion
               
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool FrmServiceEntryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLoan = new { id = 0, JobCardNo = string.Empty, SerialNo=string.Empty,CustomerName=string.Empty,MobileNumber=string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vLoan).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void FrmServiceEntryView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtJobCardNo.Focus();
              
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool FrmServiceEntryView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if(db.ServiceDepartmentHDRs.Where(x=>x.JobCardNo==txtJobCardNo.Text).Any())
                {
                    MessageBox.Show(MessageKeys.MsgServiceMovedToDepartmentYouCannotDelete);
                    return false;
                }

                foreach (ServiceEntryPayment serPayment in entServiceEntryPayments)
                {
                    db.ServiceEntryPayments.DeleteObject(serPayment);
                }
                aniHelper.DeleteVoucher(m_ServiceEntryView.FK_PaymentHDRID, ref db);
                db.ServiceEntries.DeleteObject(m_ServiceEntryView);
                db.SaveChanges();
                PopulateCombos();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void FrmServiceEntryView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateServiceEntry();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        private bool ServiceEntryView_atPrint(object source)
        {

            if (m_ServiceEntryView.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Entry", m_ServiceEntryView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }

        private void ServiceEntryView_Shown(object sender, EventArgs e)
        {
            if (iDefaultCash == 0)
            {
                MessageBox.Show(MessageKeys.MsgDefaultCashAccountNotSet);
                Close();
            }
            if (iDefaultBankAccount == 0)
            {
                MessageBox.Show(MessageKeys.MsgDefaultBankAccountNotSet);
                Close();
            }
        }

        private bool ServiceEntryView_atEditClick(object source, EditClickEventArgs e)
        {
            atACCContextEntities db2 = atContext.CreateContext();
            if (db2.ServiceDispatches.Where(x => x.JobCardNo == txtJobCardNo.Text).Any())
            {
                MessageBox.Show(MessageKeys.MsgYouCannotEditServiceAlreadyDispatched);
                return false;
            }
            return true;
        }

        private void btnAdditional_Click(object sender, EventArgs e)
        {
            frmServiceEntryAdditional frm = new frmServiceEntryAdditional(m_ServiceEntryView);
            frm.ShowDialog();
        }

        private void ServiceEntryView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F3) { btnAdditional_Click(null, null); }
        }
        #endregion Framework events

        #region PostVoucher
        private void PostVoucher()
        {
            
            if (m_ServiceEntryView.FK_PaymentHDRID != null && m_ServiceEntryView.FK_PaymentHDRID != 0)
            {
                aniHelper.DeleteVoucher(m_ServiceEntryView.FK_PaymentHDRID, ref db);
            }
            entVoucherHdrPayment = new VoucherHDR();
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entServiceEntryPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                decimal dcmPaymentTotal = entServiceEntryPayments.Sum(x => x.Payment).ToDecimal();
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtpEntryDate.Value
                    , iCurrencyID, dcmPaymentTotal, txtJobCardNo.Text, "SRVE-PAY");

            }
            int CashorPartyAccountID = cmbParty.SelectedValue.ToString2().ToInt32();
            decimal dcExRate = 1;
            foreach (ServiceEntryPayment payment in entServiceEntryPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        int iCashAccountID = iDefaultCash;
                        string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                        // Debit to Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, cmbParty.Text, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
                #region Non Cash
                else
                {
                    int iSelectedBankAccount = iDefaultBankAccount;
                    string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);
                    if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }

                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Credit Card Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                    {
                        //Debit to Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                        }
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Cheque Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Cheque Received
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                    else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                        || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {
                        //Debit to Bank Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, "Other Payment", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal(), "", "");
                        //Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1), "", "");
                    }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false,null);
            }
        }
        #endregion
    }
}
