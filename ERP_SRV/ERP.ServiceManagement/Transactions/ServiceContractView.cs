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
    public partial class ServiceContractView : SearchFormBase2
    {
        #region Private Varibales
        string NumberFormat;
        ServiceContract m_ServiceContractView;
        List<ServiceContract> m_ServiceContractViewList;
        
        atACCContextEntities db;
        ToolTip tooltip;
        List<AccountLedger> entCashorParty;
        CommonLibClasses objLib;
        
        public atACCFramework.BaseClasses.BeforeSearchEventArgs Before_Search;
        public object S;
        ANIHelper aniHelper;
        #endregion Private Varibales

        #region Constructors
        public ServiceContractView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            
        }
        #endregion Constructors

        #region Populate Events

        private void GetSeqNo()
        {
            try
            {
              txtContractNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AMCRegister, 0, 0, txtContractNo.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateServiceContract()
        {
            m_ServiceContractViewList = db.ServiceContracts.ToList();
        }
        public void PopulateCombos()
        {
            try
            {
                entCashorParty = aniHelper.GetCashorPartyEntity(db);
                objLib.fnFillCombo(ref cmbParty, entCashorParty, "LedgerName", "id");

                List<MasterValue> mvDays = new List<MasterValue>();
                for (int i = 1; i <= 31; i++)
                {
                    mvDays.Add(new MasterValue { id = i, Name = i.ToString() });
                }
                cmbAMCDay.DataSource = mvDays;
                cmbAMCDay.DisplayMember = "Name"; cmbAMCDay.ValueMember = "id";

                List<MasterValue> mvMonths = new List<MasterValue>();
                for (DateTime i = new DateTime(2000,1,1); i <= new DateTime(2000, 12, 1); i = i.AddMonths(1))
                {
                    mvMonths.Add(new MasterValue { id = i.Month, Name = i.ToMonthName() });
                }
                cmbAMCMonth.DataSource = mvMonths;
                cmbAMCMonth.DisplayMember = "Name"; cmbAMCMonth.ValueMember = "id";

                List<MasterValue> mvProjectTypes = new List<MasterValue>();
                foreach (var item in db.ServiceContracts.Select(x => x.ProjectType).Distinct())
                {
                    mvProjectTypes.Add(new MasterValue { Name = item });
                }
                cmbProjectType.DataSource = mvProjectTypes;
                cmbProjectType.DisplayMember = "Name"; cmbProjectType.ValueMember = "Name";

                List<MasterValue> mvStatuses = new List<MasterValue>();
                foreach (var item in db.ServiceContracts.Select(x => x.Status).Distinct())
                {
                    mvStatuses.Add(new MasterValue { Name = item });
                }
                cmbProjectStatus.DataSource = mvStatuses;
                cmbProjectStatus.DisplayMember = "Name"; cmbProjectStatus.ValueMember = "Name";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
      
        private void initEntities()
        {
            m_ServiceContractView = new ServiceContract();
        }
        private void ShowToolTip()
        {
            try
            {

            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            objLib = new CommonLibClasses();
            m_ServiceContractView = new ServiceContract();
            m_ServiceContractViewList = new List<ServiceContract>();
            cmbProjectType.SelectedIndex = -1;
            cmbProjectStatus.SelectedIndex = -1;
            cmbParty.SelectedIndex = -1;

            txtContractNo.Focus();

        }
        
        
        #endregion  Populate Events

        #region Public Function
        public override void LoadVouchers()
        {
            string sTempVno = txtContractNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceContracts.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                //.Where(x => x. == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.ContractNo }).ToList();
            txtContractNo.Items.Clear();
            txtContractNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtContractNo.SelectedIndex = 0; }
            txtContractNo.Text = sTempVno;
        }
        #endregion

        #region Form Event
        private void cmbParty_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
        
        
        #endregion

        #region Framework events
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
        }
        private void FrmAMCRegisterView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                m_ServiceContractView = new ServiceContract();
                initEntities();
                LoadSettings();
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                btnPayments.Visible = PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void FrmAMCRegisterView_atAfterInitialise()
        {
            try
            {
                cmbParty.Focus();
                GetSeqNo();
                ShowToolTip();
                PopulateCombos();
                PopulateServiceContract();
                FnClearAll();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }

        }
        private void FrmAMCRegisterView_atNewClick(object source)
        {
            try
            {
                m_ServiceContractView = new ServiceContract();
                db = atContext.CreateContext();
                cmbParty.Focus();                
                PopulateCombos();
                FnClearAll();
                ShowToolTip();
                initEntities();
                PopulateServiceContract();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool FrmAMCRegisterView_atValidate(object source)
        {
            try
            {
                if (txtContractNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtContractNo, MessageKeys.MsgJobCardNumberMustBeEntered);
                    txtContractNo.Focus();
                    return false;
                }
                
                if (cmbAMCMonth.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAMCMonth, "AMC Month must be selected.");
                    cmbAMCMonth.Focus();
                    return false;
                }
                if (cmbAMCDay.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAMCMonth, "AMC Day must be selected.");
                    cmbAMCMonth.Focus();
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
        private bool FrmAMCRegisterView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region Saving Service Entry  Hdr Entity
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    GetSeqNo();
                }

                

                m_ServiceContractView.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceContractView.LoginUserID = GlobalFunctions.LoginUserID;
                m_ServiceContractView.ContractNo = txtContractNo.Text.ToString();
                m_ServiceContractView.EntryDate = dtpEntryDate.Value;
                m_ServiceContractView.FK_CashorParty = cmbParty.SelectedValue.ToInt32();
                m_ServiceContractView.AMCDate = new DateTime(2000, cmbAMCMonth.SelectedValue.ToInt32(), cmbAMCDay.SelectedValue.ToInt32());
                m_ServiceContractView.AMCEndDate = dtpEndDate.Value.Date;
                m_ServiceContractView.Comments = txtComments.Text.ToString();
                m_ServiceContractView.ProjectName = txtProjectName.Text;
                m_ServiceContractView.ProjectType = cmbProjectType.Text;
                m_ServiceContractView.ProjectValue = txtProjectValue.Value;
                m_ServiceContractView.Status = cmbProjectStatus.Text;


                if (NewRecord)
                {
                    db.ServiceContracts.AddObject(m_ServiceContractView);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceContractView, System.Data.EntityState.Modified);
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
        private bool FrmAMCRegisterView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                initEntities();
                PopulateServiceContract();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void FrmAMCRegisterView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_ServiceContractViewList.Select(x => new { x.id, x.ContractNo, Party =x.TB_ANI_AccountLedger.LedgerName, x.ProjectName}).OrderByDescending(x => x.id);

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
             
                #region Reload Service Entry Data
                m_ServiceContractView = db.ServiceContracts.Where(x => x.id == id).SingleOrDefault();
                if (m_ServiceContractView != null)
                {
                    txtContractNo.Text = m_ServiceContractView.ContractNo.ToString();
                    //dtpEntryDate.Value = m_AMCRegisterView.EntryDate.ToDateTime();
                    cmbParty.SelectedValue = m_ServiceContractView.FK_CashorParty.toInt32();
                    cmbAMCDay.SelectedValue = m_ServiceContractView.AMCDate.Value.Day;
                    cmbAMCMonth.SelectedValue = m_ServiceContractView.AMCDate.Value.Month;
                    dtpEndDate.Value = m_ServiceContractView.AMCEndDate.Value;
                    txtComments.Text = m_ServiceContractView.Comments;
                    txtProjectName.Text = m_ServiceContractView.ProjectName;
                    cmbProjectType.Text = m_ServiceContractView.ProjectType;
                    txtProjectValue.Value = m_ServiceContractView.ProjectValue.ToDecimal();
                    cmbProjectStatus.Text = m_ServiceContractView.Status;
                    #endregion

                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool FrmAMCRegisterView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vLoan = new { id = 0, ContractNo = string.Empty, Party=string.Empty , ProjectName  = string.Empty};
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
        private void FrmAMCRegisterView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtContractNo.Focus();
              
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool FrmAMCRegisterView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {                
                db.ServiceContracts.DeleteObject(m_ServiceContractView);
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
        private void FrmAMCRegisterView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateServiceContract();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        private bool AMCRegisterView_atPrint(object source)
        {

            //if (m_AMCRegisterView.id == 0)
            //{
            //    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
            //PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            //printInvoice.PrintOut("Service Entry", m_AMCRegisterView.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }





        #endregion Framework events

    }
}
