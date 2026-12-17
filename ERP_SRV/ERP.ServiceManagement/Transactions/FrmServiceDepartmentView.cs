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
using System.Reflection;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using atACC.ANI.Transactions;
using System.Net.Mail;
using System.Data.SqlClient;

namespace atACC.ServiceManagement
{
    public partial class FrmServiceDepartmentView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        ServiceEntry entServiceEntry;
        ServiceDepartmentHDR entServiceDepartmentHdr;
        ServiceDepartmentDTL entServiceDepartmentDTL;
        List<ServiceDepartmentHDR> entServiceDepartmentHdrs;
        List<ServiceDepartmentSalesInvoiceDTL> entSalesInvoiceDTLs;
        List<ServiceDepartmentServiceInvoiceDTL> entServiceInvoiceDTLs;
        List<ServiceDepartmentSalesInvoiceDTL> entSalesInvoiceDTLsOld;
        List<ServiceDepartmentServiceInvoiceDTL> entServiceInvoiceDTLsOld;
        List<Employee> entServiceMans;
        int entAccountLedgerID;
        int LanguageID;
        #endregion

        #region Constructor
        public FrmServiceDepartmentView()
        {
            InitializeComponent();

            iContextID = 1364;
            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = "Send Email";
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);
        }
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (cmbJobCardNo.SelectedValue == null)
                {
                    errProvider.SetError(cmbJobCardNo, MessageKeys.MsgPartySupplierMustBeSelected);
                    return;
                }
                string sTo = "";
                Party _party = db.Parties.Where(x => x.FK_Account == entAccountLedgerID).FirstOrDefault();
                if (_party != null)
                {
                    PartyDTL _partyDtl = db.PartyDTLs.Where(x => x.FK_PartyID == _party.id).FirstOrDefault();
                    if (_partyDtl != null)
                    {
                        sTo = _partyDtl.Email;
                    }
                }
                if (sTo.Trim() == "")
                {
                    MessageBox.Show(MessageKeys.MsgEmailAddressOfPartyOrSupplierMustBeSet);
                    return;
                }
                string sBody = "";
                MailHelper _mailHelper = new MailHelper();
                _mailHelper.sTo = sTo;
                _mailHelper.sSubject = "Service Status of Your  Job Card No: " + cmbJobCardNo.Text;
                sBody = atLocalSettings.Default.PurchaseEmailTemplate;
                sBody = sBody.Replace("@VoucherNo", cmbJobCardNo.Text)
                    //.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                .Replace("@CompanyAddress", GlobalFunctions.sCompanyAddress)
                .Replace("@CompanyName", GlobalFunctions.sCompanyName)
                .Replace("@CompanyEmail", GlobalFunctions.sCompanyEmail)
                .Replace("@CompanyMobile", GlobalFunctions.sCompanyMobile);
                //.Replace("@VoucherNo", txtVoucherNo.Text)
                //.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                //.Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));
                _mailHelper.sBody = sBody;
                _mailHelper.SendEmail();
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        #endregion

        #region Public Methods
        public void PopulateServiceDepartments()
        {
            entServiceDepartmentHdrs = db.ServiceDepartmentHDRs.OrderBy(x=>x.id).ToList();
        }
        public void PopulateJobCards()
        {
            if (NewRecord)
            {
                List<string> despatchedIds = db.ServiceDispatches.OrderBy(x => x.id).Select(x => x.JobCardNo).ToList();
                cmbJobCardNo.DataSource = db.ServiceEntries.Where(x => x.FK_ApprovedBy != null
                && (!despatchedIds.Contains(x.JobCardNo))
              ).ToList();
            }
            else
            {
                cmbJobCardNo.DataSource = db.ServiceEntries.Where(x => x.FK_ApprovedBy != null
               ).ToList();
            }
            cmbJobCardNo.DisplayMember = "JobCardNo";
            cmbJobCardNo.ValueMember = "id";
            cmbJobCardNo.SelectedIndex = -1;
            txtComplaintItem.Text = "";
            txtComplaint.Text = "";
            txtCashOrParty.Text = "";
        }
        public void PopulateCombos()
        {
            try
            {
                
                entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
               
                CmbHdrStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ServiceStatus
                && x.id!=(int)ENMVServiceStatus.ServiceEntry
                ).OrderBy(x => x.Name).ToList();
                CmbHdrStatus.DisplayMember = "Name";
                CmbHdrStatus.ValueMember = "id";
                CmbHdrStatus.SelectedIndex = -1;

                cmbDepartment.DataSource = db.ServiceDepartments.OrderBy(x => x.DepartmentName).ToList();
                cmbDepartment.DisplayMember = "DepartmentName";
                cmbDepartment.ValueMember = "id";
                cmbDepartment.SelectedIndex = -1;

                cmbEmployee.DataSource = entServiceMans.ToList();
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "id";
                cmbEmployee.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void FnClearAll()
        {
            db = atContext.CreateContext();
            entServiceDepartmentHdr = new ServiceDepartmentHDR();
            entServiceDepartmentDTL = new ServiceDepartmentDTL();
            entSalesInvoiceDTLs = new List<ServiceDepartmentSalesInvoiceDTL>();
            entServiceInvoiceDTLs = new List<ServiceDepartmentServiceInvoiceDTL>();
            entSalesInvoiceDTLsOld = new List<ServiceDepartmentSalesInvoiceDTL>();
            entServiceInvoiceDTLsOld = new List<ServiceDepartmentServiceInvoiceDTL>();
            PopulateJobCards();
        }
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ServiceDepartmentHDR, 0, 0, txtVoucherNo.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void getMaxVoucherNumber()
        {
            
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
                    lblUserField1.Text = item["UserField1"].ToString2();
                    lblUserField2.Text = item["UserField2"].ToString2();
                    lblUserField3.Text = item["UserField3"].ToString2();
                    lblUserField4.Text = item["UserField4"].ToString2();
                }
                else
                {
                    lblUserField1.Text = item["UserField1"].ToString2() + " :";
                    lblUserField2.Text = item["UserField2"].ToString2() + " :";
                    lblUserField3.Text = item["UserField3"].ToString2() + " :";
                    lblUserField4.Text = item["UserField4"].ToString2() + " :";
                }
            }
        }
        #endregion

        #region Public Function
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            List<UpDownData> _Vouchers = db.ServiceDepartmentHDRs.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                //.Where(x => x. == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        #endregion

        #region Form Event
        private void txtUserField4_KeyDown(object sender, KeyEventArgs e)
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
            try
            {
                if (cmbJobCardNo.Text != "")
                {
                    getServiceEntryData(cmbJobCardNo.Text);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void btNewServiceInvoice_Click(object sender, EventArgs e)
        {
           

            int? iServiceHdrID = null;
            
            atACC.ANI.Transactions.ServiceSalesInvoiceView frm = new ANI.Transactions.ServiceSalesInvoiceView(iServiceHdrID);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            frm.FromOtherForm = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedVoucherID != 0)
                {
                    AddServiceInvoice(frm.SelectedVoucherID);
                }
            }

        }
        private void btnNewSalesInvoice_Click(object sender, EventArgs e)
        {
            int? iSalesHdrID = null;
            atACC.ANI.Transactions.SalesInvoiceView frm = new ANI.Transactions.SalesInvoiceView(iSalesHdrID);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            frm.FromOtherForm = true;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.SelectedVoucherID != 0)
                {
                    AddSalesInvoice(frm.SelectedVoucherID);
                }
            }
            
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                #region  Reload Service Department Hdr
                entServiceDepartmentHdr = db.ServiceDepartmentHDRs.Where(x => x.id == id).SingleOrDefault();
                if (entServiceDepartmentHdr != null)
                {
                    NewRecord = false;
                    PopulateJobCards();
                    txtVoucherNo.Text = entServiceDepartmentHdr.VoucherNo;
                    cmbJobCardNo.Text = entServiceDepartmentHdr.JobCardNo.ToString();
                    txtHdrRemarks.Text = entServiceDepartmentHdr.Remarks.ToString();
                    CmbHdrStatus.SelectedValue = entServiceDepartmentHdr.FK_MVServiceStatus.ToInt32();
                    getServiceEntryData(cmbJobCardNo.Text);
                    #region Reload Service Department Dtl Data
                    entServiceDepartmentDTL = db.ServiceDepartmentDTLs.Where(x => x.FK_ServiceDepartmentHDRID == id).SingleOrDefault();
                    if (entServiceDepartmentDTL != null)
                    {
                        cmbDepartment.SelectedValue = entServiceDepartmentDTL.FK_DepartmentID.ToInt32();
                        cmbEmployee.SelectedValue = entServiceDepartmentDTL.FK_ServiceManID.ToInt32();
                        txtDtlRemarks.Text = entServiceDepartmentDTL.Remarks.ToString();
                        txtUserField1.Text = entServiceDepartmentDTL.UserField1.ToString();
                        txtUserField2.Text = entServiceDepartmentDTL.UserField2.ToString();
                        txtUserField3.Text = entServiceDepartmentDTL.UserField3.ToString();
                        txtUserField4.Text = entServiceDepartmentDTL.UserField4.ToString();
                        #region Reload Sales Invoice  Data
                        if (entServiceDepartmentDTL != null)
                        {
                            entSalesInvoiceDTLs = db.ServiceDepartmentSalesInvoiceDTLs.Where(x => x.FK_ServiceDepartmentDTLID == entServiceDepartmentDTL.id).ToList();
                            entSalesInvoiceDTLsOld = new List<ServiceDepartmentSalesInvoiceDTL>(entSalesInvoiceDTLs);
                            foreach(ServiceDepartmentSalesInvoiceDTL sales in entSalesInvoiceDTLs)
                            {
                                string sVoucherNo = db.SalesHDRs.Where(x => x.id == sales.FK_SalesInvoiceHDRID).Select(x=>x.VoucherNo).SingleOrDefault();
                                sales.VoucherNo = sVoucherNo;
                            }
                            FnBindSalesGrid();
                            LoadSalesInvoiceFullSerialNo();
                        }
                        #endregion
                        #region Reload Service Invoice  Data
                        if (entServiceInvoiceDTLs != null)
                        {
                            entServiceInvoiceDTLs = db.ServiceDepartmentServiceInvoiceDTLs.Where(x => x.FK_ServiceDepartmentDTLID == entServiceDepartmentDTL.id).ToList();
                            entServiceInvoiceDTLsOld = new List<ServiceDepartmentServiceInvoiceDTL>(entServiceInvoiceDTLs);
                            foreach (ServiceDepartmentServiceInvoiceDTL service in entServiceInvoiceDTLs)
                            {
                                string sVoucherNo = db.ServiceSalesHDRs.Where(x => x.id == service.FK_ServiceInvoiceHDRID).Select(x => x.VoucherNo).SingleOrDefault();
                                service.VoucherNo = sVoucherNo;
                            }
                            FnBindServiceGrid();
                            LoadServiceInvoiceFullSerialNo();
                        }
                        #endregion
                    }
                    #endregion

                }
                #endregion

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        public void getServiceEntryData(string id)
        {
            try
            {
               atACCContextEntities db1 = atContext.CreateContext();
                entServiceEntry = db1.ServiceEntries.Where(x => x.JobCardNo == id).SingleOrDefault();
                if (entServiceEntry != null)
                {
                    
                    Product p = db1.Products.Where(x => x.id == entServiceEntry.FK_ProductID).Single();
                    AccountLedger al = db1.AccountLedgers.Where(x => x.id == entServiceEntry.FK_CashorParty).Single();
                    entAccountLedgerID = al.id;
                    txtCashOrParty.Text = al.LedgerName;
                    txtComplaintItem.Text = p.Name;
                    txtComplaint.Text = entServiceEntry.Complaint.ToString();
                    dtpDeliveryDate.Text = entServiceEntry.Dueon.ToString();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region GridMethods
        private void LoadSalesInvoiceFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgSalesInvoice.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }
        private void LoadServiceInvoiceFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgServiceInvoice.Rows)
            {
                row.Cells[Colslno.Name].Value = i;
                i = i + 1;
            }

        }
        private ServiceDepartmentSalesInvoiceDTL getCurrentOfSalesDetails()
        {
            try
            {

                if (dgSalesInvoice.CurrentRow != null)
                {
                    ServiceDepartmentSalesInvoiceDTL serviceDepartmentSalesInvoice = (ServiceDepartmentSalesInvoiceDTL)dgSalesInvoice.CurrentRow.DataBoundItem;
                    return serviceDepartmentSalesInvoice;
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
        private ServiceDepartmentServiceInvoiceDTL getCurrentOfServiceInvoice()
        {
            try
            {

                if (dgServiceInvoice.CurrentRow != null)
                {
                    ServiceDepartmentServiceInvoiceDTL serviceDepartmentServiceInvoice = (ServiceDepartmentServiceInvoiceDTL)dgServiceInvoice.CurrentRow.DataBoundItem;
                    return serviceDepartmentServiceInvoice;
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
        private void FnBindSalesGrid()
        {
            dgSalesInvoice.AutoGenerateColumns = false;
            dgSalesInvoice.EndEdit();
            bindSalesInvoice.DataSource = null;
            bindSalesInvoice.DataSource = entSalesInvoiceDTLs;
            dgSalesInvoice.DataSource = bindSalesInvoice;

        }
        private void FnBindServiceGrid()
        {
         
            dgServiceInvoice.AutoGenerateColumns = false;
            dgServiceInvoice.EndEdit();
            bindServiceInvoice.DataSource = null;
            bindServiceInvoice.DataSource = entServiceInvoiceDTLs;
            dgServiceInvoice.DataSource = bindServiceInvoice;
        }
        private void AddSalesInvoice(int _salesid)
        {
            ServiceDepartmentSalesInvoiceDTL pdtl = new ServiceDepartmentSalesInvoiceDTL();
            SalesHDR _salesHDR = db.SalesHDRs.Where(x => x.id == _salesid).SingleOrDefault();
            if(_salesHDR!=null)
            {
                pdtl.FK_SalesInvoiceHDRID = _salesid;
                pdtl.VoucherNo = _salesHDR.VoucherNo;
                pdtl.slno = entSalesInvoiceDTLs.Count + 1;
                entSalesInvoiceDTLs.Add(pdtl);
            }
            FnBindSalesGrid();
            
        }
        public void AddServiceInvoice(int ServiceId)
        {
            ServiceDepartmentServiceInvoiceDTL pdtl = new ServiceDepartmentServiceInvoiceDTL();
            ServiceSalesHDR service = db.ServiceSalesHDRs.Where(x => x.id == ServiceId).SingleOrDefault();
            if (service != null)
            {
                pdtl.FK_ServiceInvoiceHDRID = ServiceId;
                pdtl.VoucherNo = service.VoucherNo;
                pdtl.slno = entServiceInvoiceDTLs.Count + 1;
                entServiceInvoiceDTLs.Add(pdtl);
            }
            FnBindServiceGrid();
        }
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgSalesInvoice.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;

            }
            else
            {
                return MoveForward(cell);
            }
        }
        private DataGridViewCell ServiceGridMoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgServiceInvoice.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
                return ServiceGridMoveForward(cell);
            }
        }
        #endregion

        #region Framework events
        private void FrmServiceDepartmentView_atInitialise()
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                ShareButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void FrmServiceDepartmentView_atAfterInitialise()
        {
            try
            {
                txtVoucherNo.Focus();
                txtCashOrParty.Enabled = txtComplaint.Enabled = txtComplaintItem.Enabled  = dtpDeliveryDate.Enabled = false;
                GetSeqNo();
                PopulateCombos();
                PopulateServiceDepartments();
                GetDisplayFields();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }

        }
        private void FrmServiceDepartmentView_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                FnBindSalesGrid();
                FnBindServiceGrid();
                cmbJobCardNo.Focus();
                txtCashOrParty.Enabled = txtComplaint.Enabled = txtComplaintItem.Enabled = dtpDeliveryDate.Enabled = false;
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool FrmServiceDepartmentView_atValidate(object source)
        {
            try
            {
                if(txtVoucherNo.Text.Trim()==string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberCannotBeBlank);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (cmbJobCardNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbJobCardNo, MessageKeys.MsgJobCardNumberMustBeChosen);
                    cmbJobCardNo.Focus();
                    return false;
                }
                if (CmbHdrStatus.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(CmbHdrStatus, MessageKeys.MsgStatusMustBeChosen);
                    CmbHdrStatus.Focus();
                    return false;
                }
                if (cmbDepartment.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbDepartment,MessageKeys.MsgDepartmentMustBeChosen);
                    cmbDepartment.Focus();
                    return false;
                }
                if (cmbEmployee.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbEmployee, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbEmployee.Focus();
                    return false;
                }
                if(NewRecord)
                {
                   // if(db.ServiceDepartmentHDRs.Where(x=>
                   // x.JobCardNo==cmbJobCardNo.Text
                   //&& x.FK_MVServiceStatus==(int)ENMVServiceStatus.Dispatched).Any())
                   // {
                   //     MessageBox.Show(MessageKeys.MsgStatusAlreadyUpdatedForDispatch);
                   //     return false;
                   // }

                    if (db.ServiceDispatches.Where(x => x.JobCardNo == cmbJobCardNo.Text).Any())
                    {
                        MessageBox.Show(MessageKeys.MsgJobCardAlreadyDispatched);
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
        private bool FrmServiceDepartmentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                #region Header Service Department HDR
                if (NewRecord)
                {
                    entServiceDepartmentHdr = new ServiceDepartmentHDR();
                    GetSeqNo();
                }
                entServiceDepartmentHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entServiceDepartmentHdr.LocationID = GlobalFunctions.LoginLocationID;
                entServiceDepartmentHdr.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entServiceDepartmentHdr.VoucherNo = txtVoucherNo.Text;
                entServiceDepartmentHdr.JobCardNo = cmbJobCardNo.Text.ToString();
                entServiceDepartmentHdr.Remarks = txtHdrRemarks.Text;
                entServiceDepartmentHdr.FK_MVServiceStatus = Convert.ToInt32(CmbHdrStatus.SelectedValue);
                if (NewRecord)
                {
                    db.ServiceDepartmentHDRs.AddObject(entServiceDepartmentHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServiceDepartmentHdr, System.Data.EntityState.Modified);
                }
                #endregion Header
                #region  Details Service Department DTL
                if (NewRecord)
                {
                    entServiceDepartmentDTL = new ServiceDepartmentDTL();
                }
                entServiceDepartmentDTL.FK_ServiceDepartmentHDRID = entServiceDepartmentHdr.id;
                entServiceDepartmentDTL.FK_DepartmentID = Convert.ToInt32(cmbDepartment.SelectedValue);
                entServiceDepartmentDTL.FK_ServiceManID = Convert.ToInt32(cmbEmployee.SelectedValue);
                entServiceDepartmentDTL.FK_MVServiceStatus = Convert.ToInt32(CmbHdrStatus.SelectedValue);
                entServiceDepartmentDTL.Remarks = txtDtlRemarks.Text;
                entServiceDepartmentDTL.UserField1 = txtUserField1.Text;
                entServiceDepartmentDTL.UserField2 = txtUserField2.Text;
                entServiceDepartmentDTL.UserField3 = txtUserField3.Text;
                entServiceDepartmentDTL.UserField4 = txtUserField4.Text;
                if (db.ServiceDepartmentDTLs.Where(x => x.id == entServiceDepartmentDTL.id).ToList().Count == 0)
                {
                    db.ServiceDepartmentDTLs.AddObject(entServiceDepartmentDTL);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entServiceDepartmentDTL, System.Data.EntityState.Modified);
                }
                #endregion Details
                #region Removing Grid Items of Sales
                var ad1 = entSalesInvoiceDTLsOld.Select(x => new { id = x.id });
                var ad2 = entSalesInvoiceDTLs.Select(y => new { id = y.id });
                var adjdeletedItems = ad1.Except(ad2);
                foreach (var addeletedItem in adjdeletedItems)
                {
                    ServiceDepartmentSalesInvoiceDTL addelItem = entSalesInvoiceDTLsOld.Where(x => x.id == addeletedItem.id).First();
                    db.ServiceDepartmentSalesInvoiceDTLs.DeleteObject(addelItem);
                    entSalesInvoiceDTLs.Remove(addelItem);
                }
                #endregion
                #region Removing Grid Items of Service
                var ad3 = entSalesInvoiceDTLsOld.Select(x => new { id = x.id });
                var ad4 = entSalesInvoiceDTLs.Select(y => new { id = y.id });
                var deletedItems = ad3.Except(ad4);
                foreach (var addeletedItem in deletedItems)
                {
                    ServiceDepartmentServiceInvoiceDTL addelItem = entServiceInvoiceDTLsOld.Where(x => x.id == addeletedItem.id).First();
                    db.ServiceDepartmentServiceInvoiceDTLs.DeleteObject(addelItem);
                    entServiceInvoiceDTLs.Remove(addelItem);
                }
                #endregion
                #region  Details Service Department Sales Invoice
                foreach (ServiceDepartmentSalesInvoiceDTL serviceDepartmentSalesInvoice in bindSalesInvoice.List)
                {
                     serviceDepartmentSalesInvoice.FK_ServiceDepartmentDTLID = entServiceDepartmentDTL.id;
                    if (!db.ServiceDepartmentSalesInvoiceDTLs.Any(x => x.id == serviceDepartmentSalesInvoice.id))
                    {
                        db.ServiceDepartmentSalesInvoiceDTLs.AddObject(serviceDepartmentSalesInvoice);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(serviceDepartmentSalesInvoice, System.Data.EntityState.Modified);
                    }
                }
                #endregion Details
                #region  Details Service Department Service Invoice
                foreach (ServiceDepartmentServiceInvoiceDTL serviceDepartmentServiceInvoiceDTL in bindServiceInvoice.List)
                {
                    serviceDepartmentServiceInvoiceDTL.FK_ServiceDepartmentDTLID = entServiceDepartmentDTL.id;
                    if (!db.ServiceDepartmentServiceInvoiceDTLs.Any(x => x.id == serviceDepartmentServiceInvoiceDTL.id))
                    {
                        db.ServiceDepartmentServiceInvoiceDTLs.AddObject(serviceDepartmentServiceInvoiceDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(serviceDepartmentServiceInvoiceDTL, System.Data.EntityState.Modified);
                    }
                }
                db.SaveChanges();
                #endregion Details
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
        private bool FrmServiceInsuranceView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                FnClearAll();
                PopulateServiceDepartments();
                
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void FrmServiceDepartmentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                PopulateServiceDepartments();
                e.SearchEntityList = entServiceDepartmentHdrs.Select(x => new { x.id, JobCardNo = x.JobCardNo }).OrderByDescending(x => x.id);

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
           
        }
        private bool FrmServiceDepartmentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    PopulateCombos();
                    var vLoan = new { id = 0, JobCardNo = string.Empty };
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
        private void FrmServiceDepartmentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtVoucherNo.Focus();
                txtCashOrParty.Enabled = txtComplaint.Enabled = txtComplaintItem.Enabled = dtpDeliveryDate.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool FrmServiceDepartmentView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (ServiceDepartmentSalesInvoiceDTL dtl in entSalesInvoiceDTLs)
                {
                    db.ServiceDepartmentSalesInvoiceDTLs.DeleteObject(dtl);
                }
                foreach (ServiceDepartmentServiceInvoiceDTL dtl in entServiceInvoiceDTLs)
                {
                    db.ServiceDepartmentServiceInvoiceDTLs.DeleteObject(dtl);
                }
                db.ServiceDepartmentDTLs.DeleteObject(entServiceDepartmentDTL);
                db.ServiceDepartmentHDRs.DeleteObject(entServiceDepartmentHdr);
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
        private void FrmServiceDepartmentView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
                PopulateServiceDepartments();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        private bool FrmServiceDepartmentView_atPrint(object source)
        {
            if (entServiceDepartmentHdr.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
            printInvoice.PrintOut("Service Department", entServiceDepartmentHdr.id, 0, GlobalFunctions.blnPrintPreview);
            return true;
        }
        #endregion Framework events

        #region Grid Events
        private void dgServiceInvoice_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {

        }
        private void dgSalesInvoice_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
          
        }
        private void dgServiceInvoice_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int? iServiceHdrID = null;
                if (dgServiceInvoice.CurrentRow.Cells[Col_Comments.Name].Value != null)
                {

                    iServiceHdrID = dgServiceInvoice.CurrentRow.Cells[ColFK_ServiceInvoiceHDRID.Name].Value.ToInt32();

                    atACC.ANI.Transactions.ServiceSalesInvoiceView frm = new ANI.Transactions.ServiceSalesInvoiceView(iServiceHdrID);
                    frm.EditButton.Enabled = false;
                    frm.NewButton.Enabled = false;
                    frm.DeleteButton.Enabled = false;
                    frm.SearchButton.Enabled = false;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (frm.SelectedVoucherID != 0)
                        {
                            

                        }
                    }
                }
            }
            catch { }
        }
        private void dgSalesInvoice_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadSalesInvoiceFullSerialNo();
        }
        private void dgServiceInvoice_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
        }
        private void dgSalesInvoice_DataSourceChanged(object sender, EventArgs e)
        {
         
        }
        private void dgSalesInvoice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ServiceDepartmentSalesInvoiceDTL entSalesDTL = getCurrentOfSalesDetails();
            if(entSalesDTL!=null)
            {
                int? iSalesHdrID = entSalesDTL.FK_SalesInvoiceHDRID;
                atACC.ANI.Transactions.SalesInvoiceView frm = new ANI.Transactions.SalesInvoiceView(iSalesHdrID);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.FromOtherForm = true;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                  
                }
            }
        }
        private void dgServiceInvoice_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ServiceDepartmentServiceInvoiceDTL entServiceDTL = getCurrentOfServiceInvoice();
            if (entServiceDTL != null)
            {
                int? iServiceHdrID = entServiceDTL.FK_ServiceInvoiceHDRID;
                atACC.ANI.Transactions.ServiceSalesInvoiceView frm = new ANI.Transactions.ServiceSalesInvoiceView(iServiceHdrID);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                frm.FromOtherForm = true;
                if (frm.ShowDialog() == DialogResult.OK)
                {

                }
            }
        }
        private bool FrmServiceDepartmentView_atEditClick(object source, EditClickEventArgs e)
        {
            atACCContextEntities db2 = atContext.CreateContext();
            if(db2.ServiceDispatches.Where(x => x.JobCardNo == cmbJobCardNo.Text).Any())
            {
                MessageBox.Show(MessageKeys.MsgYouCannotEditServiceAlreadyDispatched);
                return false;
            }
            return true;
        }
        #endregion
    }
}