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
    public partial class frmLeadStatus : FormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadHDR entLeadHDR;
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
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.LeadStatus)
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
                cmbClosedBy.DisplayMember ="Name";
                cmbClosedBy.ValueMember = "id";
                cmbClosedBy.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadLeadInfo(int LeadHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("LeadHDRID", LeadHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetLeadDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atLeadInfo.LeadName = row["LeadName"].ToString();
                atLeadInfo.MobileNo = row["MobileNumber"].ToString();
                atLeadInfo.LeadSource = row["LeadSource"].ToString();
                atLeadInfo.LeadMode = row["LeadMode"].ToString();
                atLeadInfo.LeadStatus = row["LeadStatus"].ToString();
                atLeadInfo.LeadRating = row["RatingOfLead"].ToInt32();
            }
        }
        private void fnClearAll()
        {
            txtLeadVoucherNo.Text = string.Empty;
            txtLeadVoucherNo.Tag = null;
            txtLeadName.Text = txtCustomer.Text = string.Empty;
            cmbStatus.SelectedIndex = -1;
            atLeadInfo.LeadRating = ratLead.Rating = 0;
            atLeadInfo.LeadName = atLeadInfo.MobileNo = atLeadInfo.LeadSource = atLeadInfo.LeadMode = atLeadInfo.LeadStatus = string.Empty;
        }
        private bool Validation()
        {
            try
            {
                if (txtLeadVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                    txtLeadVoucherNo.Focus();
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
        #endregion

        #region Constructor
        public frmLeadStatus()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void frmUpdateLeadStatus_Load(object sender, EventArgs e)
        {
            dbCRM = atContext3.CreateContext();
            objLib = new CommonLibClasses();
            PopulateStatus();
            PopulateClosedBy();
            fnClearAll();
            atLeadInfo.Visible = false;
            cmbClosedBy.Enabled = false;
            txtLeadVoucherNo.Focus();
        }
        private void txtLeadVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchLeadView frm = new SearchLeadView(txtLeadVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVLeadStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtLeadVoucherNo.Tag = frm.SelectedLeadID;
                    txtLeadVoucherNo.Text = frm.SelectedVoucherNo;
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == frm.SelectedLeadID).SingleOrDefault();
                    int iSalutation = entLeadHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtLeadName.Text = entLeadHDR.LeadName;
                    txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                    txtLeadVoucherNo.SelectAll();
                    cmbClosedBy.SelectedValue = entLeadHDR.FK_HandledOrClosedBy;
                    cmbStatus.SelectedValue = entLeadHDR.FK_LeadStatus;
                    ratLead.Rating = entLeadHDR.RatingOfLead.ToInt32();
                    e.Handled = true;
                    if (txtLeadVoucherNo.Text != string.Empty)
                    {
                        LoadLeadInfo(frm.SelectedLeadID);
                        atLeadInfo.Visible = true;
                    }
                    else
                    {
                        atLeadInfo.Visible = false;
                    }
                }
                else
                {
                    txtLeadName.Text = txtLeadName.Text = txtCustomer.Text = "";
                    txtLeadName.SelectionStart = txtLeadName.Text.Length;
                    txtLeadName.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLeadVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_Leave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void txtLeadVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Validation() == true)
            {
                int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == iLeadHDRID).SingleOrDefault();
                entLeadHDR.FK_LeadStatus = cmbStatus.SelectedValue.ToInt32();
                entLeadHDR.RatingOfLead = Convert.ToByte(ratLead.Rating);
                dbCRM.ObjectStateManager.ChangeObjectState(entLeadHDR, EntityState.Modified);
                dbCRM.SaveChanges();
                atMessageBox.Show(MessageKeys.MsgUpdated);
                CRMGlobalProperties.RefreshDashboard = true;
                fnClearAll();
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        #endregion
    }
}
