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
using atACC.Common.SubForms;

namespace atACC.CRM.Transactions
{
    public partial class frmOpeningWarranty : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        OpeningWarrantyHDR entOpeningWarrantyHDR;
        List<OpeningWarrantyHDR> entOpeningWarrantyHDRs;
        List<OpeningWarrantyDTL> entOpeningWarrantyDTLs;
        List<OpeningWarrantyDTL> entOldOpeningWarrantyDTLs;
        CommonLibClasses objLib;
        ANIHelper3 aniHelper;
        bool onLoad = false;
        string NumberFormat;
        DataGridViewComboBoxEditingControl cb;
        DataGridViewTextBoxEditingControl textbox;
        string sKeyChar = "";
        #endregion

        #region Constructor
        public frmOpeningWarranty()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Methods
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMOpeningWarranty, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductOrService()
        {
            var items = new[] {
                      new { Text = "Product", Value = 1 },
                      new { Text = "Service", Value = 2 },
            };
            col_ProductOrService.DisplayMember = "Text";
            col_ProductOrService.ValueMember = "Value";
            col_ProductOrService.DataSource = items;
        }
        private void LoadSettings()
        {
            try
            {
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
                Col_SerialNo1.Visible = GlobalFunctions.blnSerialNumberTracking;
                Col_SerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true;
            entOpeningWarrantyHDR = new OpeningWarrantyHDR();
            entOpeningWarrantyDTLs = new List<OpeningWarrantyDTL>();
            entOldOpeningWarrantyDTLs = new List<OpeningWarrantyDTL>();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper3();
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            sKeyChar = string.Empty;
        }
        private void BindWarrantyOpeningDTL()
        {
            try
            {
                dgOpeningWarrantyDeatils.AutoGenerateColumns = false;
                dgOpeningWarrantyDeatils.DataSource = null;
                bindOpeningWarrantyDTL.DataSource = null;
                bindOpeningWarrantyDTL.DataSource = entOpeningWarrantyDTLs;
                dgOpeningWarrantyDeatils.DataSource = bindOpeningWarrantyDTL;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadCurrentSerialNo()
        {
            if (dgOpeningWarrantyDeatils.CurrentRow == null) { return; }
            if (!bindOpeningWarrantyDTL.AllowNew) { return; }
            if (dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_StartDate.Name].Value == null)
            {
                dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_StartDate.Name].Value = DateTime.Now;
            }
            if (dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_EndDate.Name].Value == null)
            {
                dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_EndDate.Name].Value = DateTime.Now;
            }
            dgOpeningWarrantyDeatils.CurrentRow.Cells[col_SlNo.Name].Value = dgOpeningWarrantyDeatils.CurrentRow.Cells[col_SlNo.Name].RowIndex + 1;
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgOpeningWarrantyDeatils.Rows)
            {
                row.Cells[col_SlNo.Name].Value = i;
                i = i + 1; 
            }
        }
        private OpeningWarrantyDTL getCurrentRow()
        {
            try
            {
                if (dgOpeningWarrantyDeatils.CurrentRow != null)
                {
                    OpeningWarrantyDTL dtl = (OpeningWarrantyDTL)dgOpeningWarrantyDeatils.CurrentRow.DataBoundItem;
                    return dtl;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.OpeningWarrantyHDRs.OrderByDescending(x => x.id)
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
            int _id = dbCRM.OpeningWarrantyHDRs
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

        #region Grid Events
        private void dgOpeningWarrantyDeatils_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgOpeningWarrantyDeatils.CurrentCell.OwningColumn.Name == Col_Party.Name)
            {
                dgOpeningWarrantyDeatils.NotifyCurrentCellDirty(true);
                dgOpeningWarrantyDeatils.BeginEdit(true);
            }
        }
        private void dgOpeningWarrantyDeatils_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

        }
        private void dgOpeningWarrantyDeatils_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        private void dgOpeningWarrantyDeatils_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    DataGridViewTextBoxEditingControl textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                    }
                }
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = ComboBoxStyle.DropDownList;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.SelectedIndex = -1;
                        cb.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        private void dgOpeningWarrantyDeatils_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
        }
        private void dgOpeningWarrantyDeatils_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (onLoad) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgOpeningWarrantyDeatils.CurrentCell.OwningColumn.Name == Col_Party.Name)
            {
                if (e.KeyChar == (char)(Keys.Return)) { return; }
                if (e.KeyChar == (char)(Keys.Escape)) { return; }
                if (e.KeyChar == (char)(Keys.Back)) { return; }
                if (sKeyChar == string.Empty) { return; }
                e.Handled = true;
                dgOpeningWarrantyDeatils.CurrentRow.ErrorText = "";
                OpeningWarrantyDTL openingwarrantydtl = getCurrentRow();
                PartySearch frm = new PartySearch(sKeyChar, 0, 1, 0);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    openingwarrantydtl.FK_AccountID = frm.SelectedAccountID;
                    openingwarrantydtl.Party = frm.SelectedPartyName;
                    dgOpeningWarrantyDeatils.CurrentCell = dgOpeningWarrantyDeatils.CurrentRow.Cells[col_ProductOrService.Name];
                    e.Handled = true;
                }
                else
                {
                    textbox.Text = "";
                }
            }
            if (dgOpeningWarrantyDeatils.CurrentCell.OwningColumn.Name == Col_Name.Name)
            {
                if (e.KeyChar == (char)(Keys.Return)) { return; }
                if (e.KeyChar == (char)(Keys.Escape)) { return; }
                if (e.KeyChar == (char)(Keys.Back)) { return; }
                if (sKeyChar == string.Empty) { return; }
                e.Handled = true;
                dgOpeningWarrantyDeatils.CurrentRow.ErrorText = "";
                OpeningWarrantyDTL openingwarrantydtl = getCurrentRow();
                if (openingwarrantydtl.ProductOrServiceType == null)
                {
                    dgOpeningWarrantyDeatils.CurrentRow.ErrorText = MessageKeys.MsgTypeMustBeSpecified;
                    return;
                }
                if (openingwarrantydtl.ProductOrServiceType == 1)
                {
                    ProductSearchView frm = new ProductSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        openingwarrantydtl.FK_ProductID = frm.selectedProductID;
                        openingwarrantydtl.FK_serviceID = null;
                        dgOpeningWarrantyDeatils.CurrentCell = dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_ItemNote.Name];
                        openingwarrantydtl.Name = frm.selectedProductName;
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
                else
                {
                    ServiceSearchView frm = new ServiceSearchView(sKeyChar);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        openingwarrantydtl.FK_ProductID = null;
                        openingwarrantydtl.FK_serviceID = frm.selectedServiceID;
                        openingwarrantydtl.Name = frm.selectedServiceName;
                        dgOpeningWarrantyDeatils.CurrentCell = dgOpeningWarrantyDeatils.CurrentRow.Cells[Col_ItemNote.Name];
                        e.Handled = true;
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
            }
        }
        #endregion

        #region Framework Events
        private void frmOpeningWarranty_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper3();
                ShareButton.Visible = false; 
                SettingsButton.Visible = false;
                PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmOpeningWarranty_atAfterInitialise()
        {
            try
            {
                LoadSettings();
                FnClearAll();
                GetSeqNo();
                PopulateProductOrService();
                BindWarrantyOpeningDTL();
                txtRemarks.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmOpeningWarranty_atNewClick(object source)
        {
            try
            {
                LoadSettings();
                FnClearAll();
                GetSeqNo();
                PopulateProductOrService();
                BindWarrantyOpeningDTL();
                txtRemarks.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmOpeningWarranty_atValidate(object source)
        {
             try
            {
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (entOpeningWarrantyDTLs.Count == 0) 
                {
                    atMessageBox.Show(MessageKeys.MsgAtleastOneRowMustBeEntered);
                    return false;
                }
                foreach (DataGridViewRow drow in dgOpeningWarrantyDeatils.Rows)  
                {
                    OpeningWarrantyDTL wdtl = (OpeningWarrantyDTL)drow.DataBoundItem;
                    if (wdtl != null && wdtl.EndDate < wdtl.StartDate)
                    {
                        drow.ErrorText = MessageKeys.MsgEndDateCanotBeLessThanStartDate;
                        dgOpeningWarrantyDeatils.CurrentCell = drow.Cells[Col_EndDate.Name];
                        return false;
                    }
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
        private bool frmOpeningWarranty_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    entOpeningWarrantyHDR = new OpeningWarrantyHDR();
                    entOpeningWarrantyHDR.CreatedDate = DateTime.Now;
                }

                #region Save Data into TB_CRM_OpeningWarrantyHDR
                entOpeningWarrantyHDR.ModifiedDate = DateTime.Now;
                entOpeningWarrantyHDR.ContextID = (int)EnContextID.CRM_frmOpeningWarranty;
                entOpeningWarrantyHDR.LocationID = GlobalFunctions.LoginLocationID;
                entOpeningWarrantyHDR.LoginUserID = GlobalFunctions.LoginUserID;
                entOpeningWarrantyHDR.VoucherNo = txtVoucherNo.Text;
                entOpeningWarrantyHDR.VoucherDate = dtVoucherDate.Value;
                entOpeningWarrantyHDR.Remarks = txtRemarks.Text.ToString();
                entOpeningWarrantyHDR.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entOpeningWarrantyHDR.Cancelled = false;
                if (NewRecord)
                {
                    dbCRM.OpeningWarrantyHDRs.AddObject(entOpeningWarrantyHDR);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entOpeningWarrantyHDR, EntityState.Modified);
                }
                #endregion

                #region Removing Deleted DTLs
                var d1 = entOldOpeningWarrantyDTLs.Select(x => new { id = x.id });
                var d2 = entOpeningWarrantyDTLs.Select(y => new { id = y.id });
                var deleteddetails = d1.Except(d2);
                foreach (var deletedItem in deleteddetails)
                {
                    OpeningWarrantyDTL delt = entOldOpeningWarrantyDTLs.Where(x => x.id == deletedItem.id).First();
                    dbCRM.OpeningWarrantyDTLs.DeleteObject(delt);
                }
                #endregion

                #region Adding or Updating DTLs
                foreach (OpeningWarrantyDTL entOpeningWarrantyDTL in entOpeningWarrantyDTLs)
                {
                    if (entOpeningWarrantyDTL.EndDate != null)
                    {
                        entOpeningWarrantyDTL.FK_OpeningWarrantyHDRID = entOpeningWarrantyHDR.id;
                        entOpeningWarrantyDTL.ProductOrService = (byte)entOpeningWarrantyDTL.ProductOrServiceType;
                        if (dbCRM.OpeningWarrantyDTLs.Where(x => x.id == entOpeningWarrantyDTL.id).ToList().Count == 0)
                        {
                            dbCRM.OpeningWarrantyDTLs.AddObject(entOpeningWarrantyDTL);
                        }
                        else
                        {
                            dbCRM.ObjectStateManager.ChangeObjectState(entOpeningWarrantyDTL, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion

                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_OpeningWarrantyVoucherNo"))
                    {
                        return frmOpeningWarranty_atSaveClick(source, e);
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
        private bool frmOpeningWarranty_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginWarranty)
                {
                    PrintClick();
                }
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
        private void frmOpeningWarranty_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                entOpeningWarrantyHDRs = dbCRM.OpeningWarrantyHDRs.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList();
                e.SearchEntityList = entOpeningWarrantyHDRs.Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    Remarks = x.Remarks,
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
            onLoad = true;
            entOpeningWarrantyHDR = dbCRM.OpeningWarrantyHDRs.Where(x => x.id == ID).SingleOrDefault();
            if (entOpeningWarrantyHDR != null)
            {
                txtVoucherNo.Text = entOpeningWarrantyHDR.VoucherNo;
                dtVoucherDate.Value = entOpeningWarrantyHDR.VoucherDate;
                txtRemarks.Text = entOpeningWarrantyHDR.Remarks;

                entOpeningWarrantyDTLs = dbCRM.OpeningWarrantyDTLs.Where(x => x.FK_OpeningWarrantyHDRID == ID).ToList();
                foreach (OpeningWarrantyDTL dtl in entOpeningWarrantyDTLs)
                {
                    dtl.Party = dbCRM.Parties.Where(x => x.FK_Account == dtl.FK_AccountID).SingleOrDefault().Name;
                    if (dtl.ProductOrService == 1)
                    {
                        dtl.Name = dbCRM.Products.Where(x => x.id == dtl.FK_ProductID).SingleOrDefault().Name;
                    }
                    else
                    {
                        dtl.Name = dbCRM.Services.Where(x => x.id == dtl.FK_serviceID).SingleOrDefault().ServiceName;
                    }
                    dtl.ProductOrServiceType = dtl.ProductOrService;
                }
                entOldOpeningWarrantyDTLs = new List<OpeningWarrantyDTL>(entOpeningWarrantyDTLs);
                BindWarrantyOpeningDTL();
                onLoad = false;
            }
        }
        private bool frmOpeningWarranty_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mWarrantyOpening = new { id = 0, VoucherNo = "", Remarks = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mWarrantyOpening).id);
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
        private void frmOpeningWarranty_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = false;
                txtRemarks.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmOpeningWarranty_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entOpeningWarrantyHDR.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entOpeningWarrantyHDR, EntityState.Modified);
                }
                else
                {
                    foreach (OpeningWarrantyDTL dtl in entOpeningWarrantyDTLs) //**Delete Details** 
                    {
                        dbCRM.OpeningWarrantyDTLs.DeleteObject(dtl);
                    }
                    dbCRM.DeleteObject(entOpeningWarrantyHDR);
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
        private void frmOpeningWarranty_atAfterDelete(object source)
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
