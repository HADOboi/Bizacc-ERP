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
    public partial class frmSupportStatus : FormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        SupportHDR entSupportHDR;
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
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStatus)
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
        private void fnClearAll()
        {
            txtSupportVoucherNo.Text = string.Empty;
            txtSupportVoucherNo.Tag = null;
            txtParty.Text = txtTokenNumber.Text = string.Empty;
            cmbStatus.SelectedIndex = -1;
            dtClosingDate.Value = DateTime.Now;
            dtClosingDate.Visible = lblClosingDate.Visible = false;
        }
        private bool Validation()
        {
            try
            {
                if (txtSupportVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtSupportVoucherNo, MessageKeys.MsgSupportVoucherMustBeSpecified);
                    txtSupportVoucherNo.Focus();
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
        public frmSupportStatus()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void frmUpdateSupportStatus_Load(object sender, EventArgs e)
        {
            dbCRM = atContext3.CreateContext();
            objLib = new CommonLibClasses();
            PopulateStatus();
            PopulateClosedBy();
            cmbClosedBy.Enabled = false;
            fnClearAll();
            txtSupportVoucherNo.Focus();
        }
        private void txtSupportVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchSupportView frm = new SearchSupportView(txtSupportVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVSupportStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtSupportVoucherNo.Tag = frm.SelectedSupportID;
                    txtSupportVoucherNo.Text = frm.SelectedVoucherNo;
                    txtParty.Text = frm.SelectedParty;
                    txtTokenNumber.Value = frm.SelectedTokenNumber;
                    txtSupportVoucherNo.SelectAll();
                    cmbClosedBy.SelectedValue = dbCRM.SupportHDRs.Where(x => x.id == frm.SelectedSupportID).SingleOrDefault().FK_HandledOrClosedBy;
                    e.Handled = true;

                }
                else
                {
                    txtSupportVoucherNo.Text = txtParty.Text = txtTokenNumber.Text = "";
                    txtSupportVoucherNo.SelectionStart = txtSupportVoucherNo.Text.Length;
                    cmbClosedBy.SelectedIndex = -1;
                    txtSupportVoucherNo.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
            {
                dtClosingDate.Visible = lblClosingDate.Visible = true;
            }
            else
            {
                dtClosingDate.Visible = lblClosingDate.Visible = false;
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (Validation() == true)
            {
                int iSupportHDRID = txtSupportVoucherNo.Tag.ToInt32();
                entSupportHDR = dbCRM.SupportHDRs.Where(x => x.id == iSupportHDRID).SingleOrDefault();
                entSupportHDR.FK_Status = cmbStatus.SelectedValue.ToInt32();
                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVSupportStatus.Close)
                {
                    entSupportHDR.ClosingDate = dtClosingDate.Value;
                }
                else
                {
                    entSupportHDR.ClosingDate = null;
                }
                dbCRM.ObjectStateManager.ChangeObjectState(entSupportHDR, EntityState.Modified);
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
