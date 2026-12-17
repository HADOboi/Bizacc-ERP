using atACC.Common;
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
using System.Data.SqlClient;

namespace atACC.ServiceManagement
{
    public partial class ServiceEntryApprovalView : SearchFormBase2
    {
        #region Private Varibales
        ServiceEntry m_ServiceEntryView;
        List<ServiceEntry> m_ServiceEntryViewList;
        atACCContextEntities db;
        ToolTip tooltip;
        private CommonLibClasses objLib;
        public atACCFramework.BaseClasses.BeforeSearchEventArgs Before_Search;
        public object S;
        int LanguageID;
        bool onLoading;
        #endregion Private Varibales

        #region Constructors
        public ServiceEntryApprovalView()
        {
            InitializeComponent();
            objLib = new CommonLibClasses();
        }
        #endregion

        #region Populate Events
        public void PopulateServiceApproval()
        {
            try
            {
                m_ServiceEntryViewList = db.ServiceEntries.ToList();
                txtCustomer.Text = "";
                txtSerialNo.Text = "";
                cmbParty.SelectedIndex = -1;
                txtCustomer.Enabled = txtSerialNo.Enabled = cmbParty.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void LoadJobCardDetails(string id)
        {
            try 
            {
                m_ServiceEntryView = db.ServiceEntries.Where(x => x.JobCardNo == id ).SingleOrDefault();
                if (m_ServiceEntryView != null)
                {
                    txtCustomer.Text = m_ServiceEntryView.CustomerName;
                    txtSerialNo.Text = m_ServiceEntryView.SerialNo;
                    cmbParty.SelectedValue = m_ServiceEntryView.FK_CashorParty;
                }
            }
            catch
            {

            }
        }
        public void PopulateCombos()
        {
            try
            {
                onLoading = true;
                cmbApprovedBy.DataSource = db.Employees.Where(x=>x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).OrderBy(x => x.Name).ToList();
                cmbApprovedBy.DisplayMember = "Name";
                cmbApprovedBy.ValueMember = "id";
                cmbApprovedBy.SelectedIndex = -1;

                var entServiceEntries = db.ServiceEntries.Where(x => x.ApprovalDate == null).Select(x => new { JobCardNo = x.JobCardNo, id = x.id }).ToList();
                cmbJobCardNo.DataSource = entServiceEntries.OrderBy(x => x.id).ToList();
                cmbJobCardNo.DisplayMember = "JobCardNo";
                cmbJobCardNo.ValueMember = "id";
                cmbJobCardNo.SelectedIndex = -1;

                ANIHelper aniHelper = new ANIHelper();
                var entCashorParty = aniHelper.GetCashorPartyEntity(db);
                objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");
                cmbParty.SelectedIndex = -1;
                onLoading = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbJobCardNo, MessageKeys.MsgSelectJobCardNumber);
                tooltip.SetToolTip(cmbApprovedBy, MessageKeys.MsgSelectApprovedBy);
                tooltip.SetToolTip(dtpApprovedDate , MessageKeys.MsgApprovedDate);
                tooltip.SetToolTip(dtpDueDate , MessageKeys.MsgDueDate);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            try
            {
                cmbJobCardNo.Focus();
            }
            catch (Exception)
            {
                throw;
            }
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
                }
                else
                {
                    lblSerialNo.Text = item["SerialNo"].ToString2() + " :";
                }
            }
        }
        #endregion  Populate Events

        #region Form Event
        private void dtpDueDate_KeyDown(object sender, KeyEventArgs e)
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
        private void cmbJobCardNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(!onLoading)
                LoadJobCardDetails(cmbJobCardNo.Text);
        }
        private void cmbJobCardNo_Click(object sender, EventArgs e)
        {
            
        }
        #endregion

        #region Framework events
        private void FrmServiceEntryApprovalView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_ServiceEntryView = new ServiceEntry();
                ShareButton.Visible = false;
                PrintButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void FrmServiceEntryApprovalView_atAfterInitialise()
        {
            try
            {
                cmbJobCardNo.Focus();
                ShowToolTip();
                PopulateCombos();
                PopulateServiceApproval();
                GetDisplayFields();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void FrmServiceEntryApprovalView_atNewClick(object source)
        {
            try
            {
                m_ServiceEntryView = new ServiceEntry();
                db = atContext.CreateContext();
                cmbJobCardNo.Focus();

                FnClearAll();
                PopulateCombos();
                ShowToolTip();
                PopulateServiceApproval();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool FrmServiceEntryApprovalView_atValidate(object source)
        {
            try
            {
                if (cmbJobCardNo.Text.Trim() == string.Empty)
                {
                errProvider.SetError(cmbJobCardNo, MessageKeys.MsgJobCardNumberMustBeChosen);
                cmbJobCardNo.Focus();
                return false;
                }
                if (cmbApprovedBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbApprovedBy, MessageKeys.MsgServicemanMustBeChosen);
                    cmbApprovedBy.Focus();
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
        private bool FrmServiceEntryApprovalView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                m_ServiceEntryView.id = cmbJobCardNo.SelectedValue.ToInt32();
                m_ServiceEntryView.FK_ApprovedBy = cmbApprovedBy.SelectedValue.ToInt32();
                m_ServiceEntryView.ApprovalDate = dtpApprovedDate.Value;
                m_ServiceEntryView.Dueon = dtpDueDate.Value;

                db.ObjectStateManager.ChangeObjectState(m_ServiceEntryView, EntityState.Modified);
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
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
        private bool FrmServiceEntryApprovalView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateServiceApproval();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void FrmServiceEntryApprovalView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_ServiceEntryViewList.Where(y => y.ApprovalDate != null).Select(x => new { x.id, x.JobCardNo, x.SerialNo, x.CustomerName, x.MobileNumber, ApprovalDate = (x.ApprovalDate.Value.ToShortDateString()) }).ToList();
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                onLoading = true;
                var entServiceEntries = db.ServiceEntries.Where(x => x.ApprovalDate != null).Select(x => new { JobCardNo = x.JobCardNo, id = x.id }).ToList();
                cmbJobCardNo.DataSource = entServiceEntries.OrderBy(x => x.id).ToList();
                cmbJobCardNo.DisplayMember = "JobCardNo";
                cmbJobCardNo.ValueMember = "id";
                onLoading = false;
                 m_ServiceEntryView = db.ServiceEntries.Where(x => x.id == id).SingleOrDefault();
                if (m_ServiceEntryView != null)
                {
                    cmbJobCardNo.Text = m_ServiceEntryView.JobCardNo;
                    cmbApprovedBy.SelectedValue = m_ServiceEntryView.FK_ApprovedBy.ToInt32();
                    dtpApprovedDate.Value = m_ServiceEntryView.ApprovalDate.ToDateTime();
                    dtpDueDate.Value = m_ServiceEntryView.Dueon.ToDateTime();
                    LoadJobCardDetails(m_ServiceEntryView.JobCardNo.ToString());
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
                    var vLoan = new { id = 0, JobCardNo = string.Empty, SerialNo = string.Empty, CustomerName = string.Empty, MobileNumber = string.Empty, ApprovalDate = string.Empty };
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
        private void FrmServiceEntryApprovalView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCustomer.Enabled = txtSerialNo.Enabled = cmbParty.Enabled = false;
                cmbJobCardNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ServiceEntryApprovalView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                m_ServiceEntryView.id = cmbJobCardNo.SelectedValue.ToInt32();
                m_ServiceEntryView.FK_ApprovedBy = null;
                m_ServiceEntryView.ApprovalDate = null;
                m_ServiceEntryView.Dueon = null;

                db.ObjectStateManager.ChangeObjectState(m_ServiceEntryView, EntityState.Modified);
                db.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ServiceEntryApprovalView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion Framework events

        
    }
}
