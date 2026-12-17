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
using atACC.Common.SubForms;
using atACC.CRM.Masters;

namespace atACC.CRM.Tasks
{
    public partial class frmProductChanges : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        ProductChange entProductChange;
        List<ProductChange> entProductChanges;
        CommonLibClasses objLib;
        bool onLoad = true;
        string AmountFormat;
        #endregion

        #region Constructor
        public frmProductChanges()
        {
            InitializeComponent();
        }
        #endregion

        #region Populate Methods
        private void PopulateChangeType() 
        {
            try
            {
                cmbChangeType.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbChangeType.ValueMember = "id";
                cmbChangeType.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.ChangeType)
                    .OrderBy(x => x.id).ToList(); 
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateRegisteredBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbRegisteredBy, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAssignedTo()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbAssignedTo, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateStatus()
        {
            try
            {
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.TaskStatus)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                PopulateChangeType();
                PopulateRegisteredBy();
                PopulateAssignedTo();
                PopulateStatus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void LoadSettings()
        {
            try
            {
                AmountFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                txtQuotedAmount.Format = AmountFormat;
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMProductChanges, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entProductChange = new ProductChange();
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtStartFrom.Value = dtClosingOn.Value = DateTime.Now;
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.ProductChanges.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.Items.Clear();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            dbCRM = atContext3.CreateContext();
            int _id = dbCRM.ProductChanges
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        #endregion

        #region Form Events
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(txtParty.Text + e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedPartyID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProduct.Text = frm.selectedProductName;
                    txtProduct.Tag = frm.selectedProductID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtProduct.Text = ""; txtProduct.Tag = null;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnChangeType_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.ChangeType;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgChangeType;
                mvView.ShowDialog();
                PopulateStatus();
                cmbStatus.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateRegisteredBy_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateRegisteredBy();
                        cmbRegisteredBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnAssignedTo_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateAssignedTo();
                        cmbAssignedTo.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void btnNewStatus_Click(object sender, EventArgs e)
        {
            try
            {
                int MasterType = (int)ENCRMMasterType.TaskStatus;
                atACC.CRM.Masters.MasterValueView mvView = new atACC.CRM.Masters.MasterValueView(MasterType);
                mvView.Text = MessageKeys.MsgTaskStatus;
                mvView.ShowDialog();
                PopulateStatus();
                cmbStatus.SelectedValue = mvView.CurrentID;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_KeyDown(object sender, KeyEventArgs e)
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
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVTaskStatus.Close)
            {
                dtClosingOn.Visible = true;
            }
            else
            {
                dtClosingOn.Visible = false;
            }
        }
        private void txtRequiredHour_Validated(object sender, EventArgs e)
        {
            if (txtRequiredHour.Value > 25)
            {
                txtRequiredHour.Value = 24;
            }
        }
        #endregion

        #region Framework Events
        private void frmProductChanges_atInitialise()
        {
           try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = false;
                SettingsButton.Visible = PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmProductChanges_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmProductChanges_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtParty.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmProductChanges_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtProduct.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProduct, MessageKeys.MsgProductNameMustBeEntered);
                    txtProduct.Focus();
                    return false;
                }
                if (cmbChangeType.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbChangeType, MessageKeys.MsgChangeTypeMustBeSpecified);
                    cmbChangeType.Focus();
                    return false;
                }
                if (cmbRegisteredBy.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbRegisteredBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbRegisteredBy.Focus();
                    return false;
                }
                if (cmbAssignedTo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAssignedTo, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbAssignedTo.Focus();
                    return false;
                }
                if (txtRequiredHour.Value > 24)
                {
                    errProvider.SetError(txtRequiredHour, MessageKeys.MsgDoNotExceed24Hours);
                    txtRequiredHour.Focus();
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
        private bool frmProductChanges_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entProductChange = new ProductChange();
                    entProductChange.CreatedDate = DateTime.Now;
                }

                #region Save Data into TB_CRM_ProductChanges
                entProductChange.ModifiedDate = DateTime.Now;
                entProductChange.ContextID = (int)EnContextID.CRM_frmProductChanges;
                entProductChange.LocationID = GlobalFunctions.LoginLocationID;
                entProductChange.LoginUserID = GlobalFunctions.LoginUserID;
                entProductChange.VoucherNo = txtVoucherNo.Text;
                entProductChange.VoucherDate = dtVoucherDate.Value;
                entProductChange.Customer = txtCustomer.Text;
                if (txtParty.Text.Trim() != string.Empty)
                    entProductChange.FK_PartyID = txtParty.Tag.ToInt32();
                else
                    entProductChange.FK_PartyID = null;
                if (txtProduct.Text.Trim() != string.Empty)
                    entProductChange.FK_ProductID = txtProduct.Tag.ToInt32();
                else
                    entProductChange.FK_ProductID = null;
                entProductChange.FK_ChangeType = cmbChangeType.SelectedValue.ToInt32();
                entProductChange.Change = txtChange.Text;
                entProductChange.QuotedAmount = txtQuotedAmount.Value;
                entProductChange.FK_RegisteredBy = cmbRegisteredBy.SelectedValue.ToInt32();
                entProductChange.FK_AssignedTo = cmbAssignedTo.SelectedValue.ToInt32();
                entProductChange.TimeRequiredDays = txtRequiredDays.Value.ToInt32();
                entProductChange.TimeRequiredHour = (byte)txtRequiredHour.Value;
                entProductChange.StartedFrom = dtStartFrom.Value;
                entProductChange.ClosingOn = dtClosingOn.Value;
                entProductChange.FK_ChangeStatus = cmbStatus.SelectedValue.ToInt32();
                entProductChange.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entProductChange.Cancelled = false;
                if (NewRecord)
                {
                    dbCRM.ProductChanges.AddObject(entProductChange);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entProductChange, EntityState.Modified);
                }
                #endregion

                dbCRM.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_CRMProductChangesVoucherNo"))
                    {
                        return frmProductChanges_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmProductChanges_atAfterSave(object source)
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
        private void frmProductChanges_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entProductChanges = dbCRM.ProductChanges.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entProductChanges.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Party = x.TB_ADM_Party.Name,
                    Change = x.Change
                }).OrderByDescending(x => x.id); 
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
            dbCRM = atContext3.CreateContext();
            entProductChange = dbCRM.ProductChanges.Where(x => x.id == ID).SingleOrDefault();
            if (entProductChange != null)
            {
                txtVoucherNo.Text = entProductChange.VoucherNo;
                dtVoucherDate.Value = entProductChange.VoucherDate;
                txtCustomer.Text = entProductChange.Customer;
                if (entProductChange.FK_PartyID != null)
                {
                    txtParty.Text = entProductChange.TB_ADM_Party.Name;
                    txtParty.Tag = entProductChange.TB_ADM_Party.id;
                }
                else
                {
                    txtParty.Text = string.Empty;
                    txtParty.Tag = null;
                }
                if (entProductChange.FK_ProductID != null)
                {
                    txtProduct.Text = entProductChange.TB_ADM_Product.Name;
                    txtProduct.Tag = entProductChange.TB_ADM_Product.id;
                }
                else
                {
                    txtProduct.Text = string.Empty;
                    txtProduct.Tag = null;
                }
                cmbChangeType.SelectedValue = entProductChange.FK_ChangeType;
                txtQuotedAmount.Value = entProductChange.QuotedAmount.ToDecimal();
                txtChange.Text = entProductChange.Change;
                cmbRegisteredBy.SelectedValue = entProductChange.FK_RegisteredBy;
                cmbAssignedTo.SelectedValue = entProductChange.FK_AssignedTo;
                txtRequiredDays.Value = entProductChange.TimeRequiredDays.ToInt32();
                txtRequiredHour.Value = entProductChange.TimeRequiredHour.ToInt32();
                dtStartFrom.Value = entProductChange.StartedFrom.ToDateTime();
                dtClosingOn.Value = entProductChange.ClosingOn.ToDateTime();
                cmbStatus.SelectedValue = entProductChange.FK_ChangeStatus;
            }
        }
        private bool frmProductChanges_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mProductChange = new { id = 0, VoucherNo = "", Party = "", Change = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mProductChange).id);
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
        private void frmProductChanges_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtParty.Focus(); 
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmProductChanges_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entProductChange.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entProductChange, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entProductChange);
                }
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmProductChanges_atAfterDelete(object source)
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
        #endregion
    }
}

        
