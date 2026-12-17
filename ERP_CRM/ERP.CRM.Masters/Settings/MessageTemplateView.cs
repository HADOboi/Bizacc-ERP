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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;
using System.Data.SqlClient;

namespace atACC.CRM.Masters
{
    public partial class MessageTemplateView : DialogBase
    {
        #region Constructor
        public MessageTemplateView()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        MessageTemplate entEmailTemplate;
        MessageTemplate entSMSTemplate;
        String UseKey;
        #endregion

        #region Populate Events
        private void PopulateEmailUseKeys(String Transaction,String Type)
        {
            if (Transaction == "Lead")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@LeadName@" +
                         "\n" + "@LeadOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@LeadSource@" +
                         "\n" + "@LeadMode@" +
                         "\n" + "@LeadStatus@" +
                         "\n" + "@LeadRegisteredBy@" +
                         "\n" + "@Agent@" +
                         "\n" + "@ReferenceParty@"+
                         "\n" + "@Remarks@";
            }
            if (Transaction == "Lead Demo")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@LeadName@" +
                         "\n" + "@LeadOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@DemoMode@" +
                         "\n" + "@AssignedTo@" +
                         "\n" + "@DemoFrom@" +
                         "\n" + "@DemoTo@" +
                         "\n" + "@DemoCount@" +
                         "\n" + "@DemoStatus@"+
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Lead Meeting")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@LeadName@" +
                         "\n" + "@LeadOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@MeetingSubject@" +
                         "\n" + "@MeetingMode@" +
                         "\n" + "@AssignedTo@" +
                         "\n" + "@MeetingFrom@" +
                         "\n" + "@MeetingTo@" +
                         "\n" + "@MeetingStatus@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Lead Transfer")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@LeadName@" +
                         "\n" + "@LeadOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@FromEmployee@" +
                         "\n" + "@ToEmployee@" +
                         "\n" + "@TransferingReason@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Deal")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@DealSource@" +
                         "\n" + "@DealMode@" +
                         "\n" + "@DealStatus@" +
                         "\n" + "@DealRegisteredBy@" +
                         "\n" + "@Agent@" +
                         "\n" + "@ReferenceParty@" +
                         "\n" + "@Remarks@";
            }
            if (Transaction == "Deal Demo")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@DemoMode@" +
                         "\n" + "@AssignedTo@" +
                         "\n" + "@DemoFrom@" +
                         "\n" + "@DemoTo@" +
                         "\n" + "@DemoCount@" +
                         "\n" + "@DemoStatus@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Deal Meeting")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@MeetingSubject@" +
                         "\n" + "@MeetingMode@" +
                         "\n" + "@AssignedTo@" +
                         "\n" + "@MeetingFrom@" +
                         "\n" + "@MeetingTo@" +
                         "\n" + "@MeetingStatus@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Deal Transfer")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@FromEmployee@" +
                         "\n" + "@ToEmployee@" +
                         "\n" + "@TransferingReason@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Deal Advance Payment")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@TotalPayment@" +
                         "\n" + "@Comments@";
            }
            if (Transaction == "Sales")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@PartyName" +
                         "\n" + "@DealName@" +
                         "\n" + "@DealOwner@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@GrandTotal@" +
                         "\n" + "@Payment@" +
                         "\n" + "@Advance@" +
                         "\n" + "@Balance@" +
                         "\n" + "@Comments@";
            }
            if (Transaction == "Support Entry")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@PartyName" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@ReportedPerson" +
                         "\n" + "@TypeOfSupport" +
                         "\n" + "@Complaint" +
                         "\n" + "@Remarks@" +
                         "\n" + "@Product@" +
                         "\n" + "@RegisteredBy@" +
                         "\n" + "@SupportMode@" +
                         "\n" + "@SupportStage@" +
                         "\n" + "@SupportStatus@" +
                         "\n" + "@SupportResponse@" +
                         "\n" + "@RegisteredDate@" +
                         "\n" + "@ExpectingClosingDate@" +
                         "\n" + "@ClosingDate@" +
                         "\n" + "@TokenNumber@" +
                         "\n" + "@DaysToTaken@";
            }
            if (Transaction == "Support Transfer")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@SupportVoucherNo@" +
                         "\n" + "@TokenNumber@" +
                         "\n" + "@PartyName@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@FromEmployee@" +
                         "\n" + "@ToEmployee@" +
                         "\n" + "@TransferingReason@" +
                         "\n" + "@Note1@" +
                         "\n" + "@Note2@";
            }
            if (Transaction == "Support Payment")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@SupportVoucherNo@" +
                         "\n" + "@TokenNumber@" +
                         "\n" + "@PartyName@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@TotalPayment@" +
                         "\n" + "@Comments@";
            }
            if (Transaction == "Warranty Renewal")
            {
                UseKey = "";
                UseKey = "@VoucherNo@" +
                         "\n" + "@VoucherDate@" +
                         "\n" + "@PartyName@" +
                         "\n" + "@CompanyName@" +
                         "\n" + "@Remarks@";
            }

            if(Type == "Email")
                txtEmailMsgKeys.Text = UseKey;
            else
                txtSMSMsgKeys.Text = UseKey;
        }
        private void PopulateEmailTemplates()
        {
            entEmailTemplate = dbCRM.MessageTemplates.Where(x => x.id == 1).SingleOrDefault();
            if (entEmailTemplate != null)
            {
                txtLeadEmailContent.Text = entEmailTemplate.Lead;
                txtLeadDemoEmailContent.Text = entEmailTemplate.LeadDemo;
                txtLeadMeetingEmailContent.Text = entEmailTemplate.LeadMeeting;
                txtLeadTransferEmailContent.Text = entEmailTemplate.LeadTransfer;
                txtDealEmailContent.Text = entEmailTemplate.Deal;
                txtDealDemoEmailContent.Text = entEmailTemplate.DealDemo;
                txtDealMeetingEmailContent.Text = entEmailTemplate.DealMeeting;
                txtDealTransferEmailContent.Text = entEmailTemplate.DealTransfer;
                txtDealAdvancePaymentEmailContent.Text = entEmailTemplate.DealAdvancePayment;
                txtSalesEmailContent.Text = entEmailTemplate.Sales;
                txtSupportEntryEmailContent.Text = entEmailTemplate.SupportEntry;
                txtSupportTransferEmailContent.Text = entEmailTemplate.SupportTransfer;
                txtSupportPaymentEmailContent.Text = entEmailTemplate.SupportPayment;
                txtWarrantyRenewalEmailContent.Text = entEmailTemplate.WarrantyRenewal;
            }
        }
        private void PopulateSMSTemplates()
        {
            entSMSTemplate = dbCRM.MessageTemplates.Where(x => x.id == 2).SingleOrDefault();
            if (entSMSTemplate != null)
            {
                txtLeadSMSContent.Text = entSMSTemplate.Lead;
                txtLeadDemoSMSContent.Text = entSMSTemplate.LeadDemo;
                txtLeadMeetingSMSContent.Text = entSMSTemplate.LeadMeeting;
                txtLeadTransferSMSContent.Text = entSMSTemplate.LeadTransfer;
                txtDealSMSContent.Text = entSMSTemplate.Deal;
                txtDealDemoSMSContent.Text = entSMSTemplate.DealDemo;
                txtDealMeetingSMSContent.Text = entSMSTemplate.DealMeeting;
                txtDealTransferSMSContent.Text = entSMSTemplate.DealTransfer;
                txtDealAdvancePaymentSMSContent.Text = entSMSTemplate.DealAdvancePayment;
                txtSalesSMSContent.Text = entSMSTemplate.Sales;
                txtSupportEntrySMSContent.Text = entSMSTemplate.SupportEntry;
                txtSupportTransferSMSContent.Text = entSMSTemplate.SupportTransfer;
                txtSupportPaymentSMSContent.Text = entSMSTemplate.SupportPayment;
                txtWarrantyRenewalSMSContent.Text = entSMSTemplate.WarrantyRenewal;
            }
        }
        #endregion

        #region Form Events
        private void txtLeadEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead", "Email");
        }
        private void txtLeadDemoEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Demo", "Email");
        }
        private void txtLeadMeetingEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Meeting", "Email");
        }
        private void txtLeadTransferEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Transfer", "Email");
        }
        private void txtDealEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal", "Email");
        }
        private void txtDealDemoEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Demo", "Email");
        }
        private void txtDealMeetingEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Meeting", "Email");
        }
        private void txtDealTransferEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Transfer", "Email");
        }
        private void txtDealAdvancePaymentEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Advance Payment", "Email");
        }
        private void txtSalesEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Sales", "Email");
        }
        private void txtSupportEntryEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Entry", "Email");
        }
        private void txtSupportTransferEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Transfer", "Email");
        }
        private void txtSupportPaymentEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Payment", "Email");
        }
        private void txtWarrantyRenewalEmailContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Warranty Renewal", "Email");
        }
        private void txtLeadSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead", "SMS");
        }
        private void txtLeadDemoSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Demo", "SMS");
        }
        private void txtLeadMeetingSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Meeting", "SMS");
        }
        private void txtLeadTransferSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Lead Transfer", "SMS");
        }
        private void txtDealSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal", "SMS");
        }
        private void txtDealDemoSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Demo", "SMS");
        }
        private void txtDealMeetingSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Meeting", "SMS");
        }
        private void txtDealTransferSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Transfer", "SMS");
        }
        private void txtDealAdvancePaymentSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Deal Advance Payment", "SMS");
        }
        private void txtSalesSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Sales", "SMS");
        }
        private void txtSupportEntrySMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Entry", "SMS");
        }
        private void txtSupportTransferSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Transfer", "SMS");
        }
        private void txtSupportPaymentSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Support Payment", "SMS");
        }
        private void txtWarrantyRenewalSMSContent_Enter(object sender, EventArgs e)
        {
            PopulateEmailUseKeys("Warranty Renewal", "SMS");
        }
        private void SettingsView_Load(object sender, EventArgs e)
        {
            TabSettings.SelectedTab = tabEmailTemplate;
            btnSelected.Left = btnEmailTemplate.Left;
        }
        private void btnEmailTemplate_Click(object sender, EventArgs e)
        {
            TabSettings.SelectedTab = tabEmailTemplate;
            btnSelected.Left = btnEmailTemplate.Left;
        }
        private void btnSMSTemplate_Click(object sender, EventArgs e)
        {
            TabSettings.SelectedTab = tabSMSTemplate;
            btnSelected.Left = btnSMSTemplate.Left;
        }
        #endregion

        #region Framework Events
        private void MessageTemplateView_atInitialise()
        {
            try
            {
                objLib = new CommonLibClasses();
                dbCRM = atContext3.CreateContext();
                PopulateEmailTemplates();
                PopulateSMSTemplates();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private bool MessageTemplateView_atValidate(object source)
        {
            return true;
        }
        private bool MessageTemplateView_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                #region Email
                    #region Lead
                    entEmailTemplate.Lead = txtLeadEmailContent.Text;
                    entEmailTemplate.LeadDemo = txtLeadDemoEmailContent.Text;
                    entEmailTemplate.LeadMeeting = txtLeadMeetingEmailContent.Text;
                    entEmailTemplate.LeadTransfer = txtLeadTransferEmailContent.Text;
                    #endregion

                    #region Deal
                    entEmailTemplate.Deal = txtDealEmailContent.Text;
                    entEmailTemplate.DealDemo = txtDealDemoEmailContent.Text;
                    entEmailTemplate.DealMeeting = txtDealMeetingEmailContent.Text;
                    entEmailTemplate.DealTransfer = txtDealTransferEmailContent.Text;
                    entEmailTemplate.DealAdvancePayment = txtDealAdvancePaymentEmailContent.Text;
                    #endregion

                    #region Sales, Support, Warranty
                    entEmailTemplate.Sales = txtSalesEmailContent.Text;
                    entEmailTemplate.SupportEntry = txtSupportEntryEmailContent.Text;
                    entEmailTemplate.SupportTransfer = txtSupportTransferEmailContent.Text;
                    entEmailTemplate.SupportPayment = txtSupportPaymentEmailContent.Text;
                    entEmailTemplate.WarrantyRenewal = txtWarrantyRenewalEmailContent.Text;
                    #endregion

                    dbCRM.ObjectStateManager.ChangeObjectState(entEmailTemplate, EntityState.Modified);
                #endregion

                #region SMS
                    #region Lead
                    entSMSTemplate.Lead = txtLeadSMSContent.Text;
                    entSMSTemplate.LeadDemo = txtLeadDemoSMSContent.Text;
                    entSMSTemplate.LeadMeeting = txtLeadMeetingSMSContent.Text;
                    entSMSTemplate.LeadTransfer = txtLeadTransferSMSContent.Text;
                    #endregion

                    #region Deal
                    entSMSTemplate.Deal = txtDealSMSContent.Text;
                    entSMSTemplate.DealDemo = txtDealDemoSMSContent.Text;
                    entSMSTemplate.DealMeeting = txtDealMeetingSMSContent.Text;
                    entSMSTemplate.DealTransfer = txtDealTransferSMSContent.Text;
                    entSMSTemplate.DealAdvancePayment = txtDealAdvancePaymentSMSContent.Text;
                    #endregion

                    #region Sales, Support, Warranty
                    entSMSTemplate.Sales = txtSalesSMSContent.Text;
                    entSMSTemplate.SupportEntry = txtSupportEntrySMSContent.Text;
                    entSMSTemplate.SupportTransfer = txtSupportTransferSMSContent.Text;
                    entSMSTemplate.SupportPayment = txtSupportPaymentSMSContent.Text;
                    entSMSTemplate.WarrantyRenewal = txtWarrantyRenewalSMSContent.Text;
                    #endregion

                dbCRM.ObjectStateManager.ChangeObjectState(entSMSTemplate, EntityState.Modified);
                #endregion
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
                return false;
            }
        }
        private void MessageTemplateView_atCancelClick(object source, CancelClickEventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
