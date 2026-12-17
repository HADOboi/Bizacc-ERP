using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework;
using System.Data.SqlClient;
using atACCFramework.ReportBases;

namespace atACC.ANI.Transactions
{
    public partial class DiscountVoucherView : SearchFormBase2
    {
        #region Constructor
        public DiscountVoucherView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            entDiscountVoucher = new DiscountVoucher();
            anihelper = new ANIHelper();
            FromOtherForm = false;
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
        }
        public DiscountVoucherView(string _sInputString, bool _blnFromMobile)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            entDiscountVoucher = new DiscountVoucher();
            anihelper = new ANIHelper();
            blnFromMobile = _blnFromMobile;
            FromOtherForm = true;
            sInputString = _sInputString;
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
        }
        #endregion

        #region Private Variable
        DiscountVoucher entDiscountVoucher;
        List<AccountLedger> entAccounts;

        ANIHelper anihelper;
        atACCContextEntities db;
        bool blnFromMobile;
        string sInputString;
        #endregion

        #region Public Properties
        public int iCurrentDiscountVoucherID { get; set; }      
        public string strCurrentMobileNo { get; set; }
        public string strCurrentCustomerName { get; set; }
        #endregion

        #region Public Methods
        public override void ReLoadData(int _customerHdrID)
        {
            db = atContext.CreateContext();
            entDiscountVoucher = db.DiscountVouchers.Where(x => x.id == _customerHdrID).SingleOrDefault();
            if (entDiscountVoucher != null)
            {
                txtMobileNo.Text = entDiscountVoucher.MobileNo;
                txtCustomerName.Text = entDiscountVoucher.CustomerName;
                txtValue.Value = entDiscountVoucher.Value.ToDecimal();
                chkExpiryDate.Checked = entDiscountVoucher.ExpiryDate != null;
                dtExpiryDate.Value = (entDiscountVoucher.ExpiryDate ?? dtExpiryDate.Value);
                txtRemarks.Text = entDiscountVoucher.Remarks;
                chkActive.Checked = entDiscountVoucher.Status.toBool();
                cmbDiscountAccount.SelectedValue = entDiscountVoucher.FK_DiscountAccountID;                

                
            }
        }
        #endregion

        #region Private Methods
        private void fnClearAll()
        {
            entDiscountVoucher = new DiscountVoucher();          
            cmbDiscountAccount.SelectedIndex = -1;
            chkExpiryDate.Checked = false;
            dtExpiryDate.Enabled = false;
            chkActive.Checked = true;            
            txtMobileNo.Focus();
        }
        
        private void initEntities()
        {           
            entAccounts = db.AccountLedgers.Where(x=> x.FK_AccountGroupID == (int) ENAccountGroups.DiscountGiven).ToList();            
        }
        private void fnPopulateCombos()
        {
            cmbDiscountAccount.DisplayMember = "LedgerName";
            cmbDiscountAccount.ValueMember = "id";
            cmbDiscountAccount.DataSource = entAccounts;   
        }
        #endregion

        #region Form Events
        private void DiscountVoucherView_atInitialise()
        {
            initEntities();
            fnPopulateCombos();
            ShareButton.Visible = false;
            SettingsButton.Visible = false;
            MinimizeButton.Visible = false;
            MaximizeButton.Visible = false;
            PrintButton.Visible = false;
            txtValue.Format= GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
        }
        private void DiscountVoucherView_atAfterInitialise()
        {
            chkActive.Checked = true;
            if (blnFromMobile)
            {
                txtMobileNo.Text = sInputString;
                txtCustomerName.Focus();
            }
            else
            {
                txtCustomerName.Text = sInputString;
            }
            dtExpiryDate.Enabled = false;
        }
        private void DiscountVoucherView_atNewClick(object source)
        {
            fnClearAll();
        }
        private bool DiscountVoucherView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                entDiscountVoucher = new DiscountVoucher();
            }
            entDiscountVoucher.MobileNo = txtMobileNo.Text;
            entDiscountVoucher.CustomerName = txtCustomerName.Text;
            entDiscountVoucher.Value = txtValue.Value;            
            entDiscountVoucher.Remarks = txtRemarks.Text;
            entDiscountVoucher.ExpiryDate = (chkExpiryDate.Checked ? (DateTime?)dtExpiryDate.Value : null);
            entDiscountVoucher.LocationID = GlobalFunctions.LoginLocationID;
            entDiscountVoucher.LoginUserID = GlobalFunctions.LoginUserID;
            entDiscountVoucher.Status = chkActive.Checked;
            entDiscountVoucher.FK_DiscountAccountID = cmbDiscountAccount.SelectedValue.ToInt32();
            if (NewRecord)
            {
                db.DiscountVouchers.AddObject(entDiscountVoucher);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entDiscountVoucher, System.Data.EntityState.Modified);
            }
            
            
            db.SaveChanges();

            if (FromOtherForm)
            {
                iCurrentDiscountVoucherID = entDiscountVoucher.id;
                
                strCurrentCustomerName = txtCustomerName.Text;
                strCurrentMobileNo = txtMobileNo.Text;
                this.DialogResult = DialogResult.OK;
            }
            return true;
        }

        private bool DiscountVoucherView_atValidate(object source)
        {
           
            if (txtMobileNo.Text.Trim() == "") { errProvider.SetError(txtMobileNo, MessageKeys.MsgMobileNumberMustBeEntered); txtMobileNo.Focus(); return false; }
            if (cmbDiscountAccount.SelectedValue == null) { errProvider.SetError(cmbDiscountAccount, "Discount Account must be selected"); cmbDiscountAccount.Focus(); return false; }
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                if (db1.DiscountVouchers.Where(x => x.MobileNo == txtMobileNo.Text
                    && x.id != entDiscountVoucher.id).Any())
                {
                    errProvider.SetError(txtMobileNo, MessageKeys.MsgCustomerWithSameMobileNumberAlreadyExists); txtMobileNo.Focus(); return false; 
                }
            }
            return true;
        }
        private void DiscountVoucherView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.MVTransactionType = (int)ENMVMTTransactionType.DiscountVoucher;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
        }
        private bool DiscountVoucherView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() == null) { return false; }
                fnClearAll();
                DiscountVoucherSearch entDiscountVoucherSearch = new DiscountVoucherSearch();
                ReLoadData(e.GetSelectedEntity().Cast(entDiscountVoucherSearch).id);
                btnGenerateCard.Enabled = true;

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
            }
            return true;
        }
        private bool DiscountVoucherView_atDelete(object source, DeleteClickEventArgs e)
        {            
            db.DeleteObject(entDiscountVoucher);
            db.SaveChanges();
            fnClearAll();
            return true;
        }
        private void DiscountVoucherView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && FromOtherForm)
            {
                this.DialogResult = DialogResult.Cancel;
            }
        }
        private void DiscountVoucherView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            txtMobileNo.Focus();
            //btnGenerateCard.Enabled = false;
        }
        private bool DiscountVoucherView_atPrint(object source)
        {
            if (entDiscountVoucher.id == 0)
            {
                atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("HDRID", entDiscountVoucher.id));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SP_PrintDiscountVoucher", sqlParameters);
            ds.Tables[0].TableName = "dsPrintDiscountVoucher";
            //atReportViewer rptV = new atReportViewer();
            //rptV.frmReportBase = null;
            //rptV.Show();
            //rptV.ShowReport(Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\DiscountVoucherCard.rdlc", ds, sqlParameters);
            
            return true;
        }
        private void DiscountVoucherView_atAfterDelete(object source)
        {
            txtMobileNo.Focus();
        }
        #endregion
         
        private void btnGenerateCard_Click(object sender, EventArgs e)
        {
            if (txtMobileNo.Text.Trim() == string.Empty)
            {
                atMessageBox.Show(MessageKeys.MsgEnterMobileNumber);
            }
            else
            {
                DataTable dt = new DataTable();
                DataColumn dcCustomerName = new DataColumn("CustomerName"); dt.Columns.Add(dcCustomerName);
                DataColumn dcMobileNumber = new DataColumn("MobileNo"); dt.Columns.Add(dcMobileNumber);
                DataColumn dcValue = new DataColumn("Value"); dt.Columns.Add(dcValue);
                DataColumn dcExpiryDate = new DataColumn("ExpiryDate"); dt.Columns.Add(dcExpiryDate);
                DataColumn dcLedgerCode = new DataColumn("LedgerCode"); dt.Columns.Add(dcLedgerCode);
                DataColumn dcLedgerName = new DataColumn("LedgerName"); dt.Columns.Add(dcLedgerName);
                DataColumn dcStatus = new DataColumn("Status"); dt.Columns.Add(dcStatus);
                DataColumn dcRemarks = new DataColumn("Remarks"); dt.Columns.Add(dcRemarks);
                DataColumn dcBranch = new DataColumn("Branch"); dt.Columns.Add(dcBranch);
                DataColumn dcLoginUser = new DataColumn("LoginUser"); dt.Columns.Add(dcLoginUser);

                DiscountVoucher disc = entDiscountVoucher;
                if(disc != null)
                {
                    if (disc.CustomerName != "")
                    {
                        int AccID = cmbDiscountAccount.SelectedValue.ToInt32();
                        string ledgerCode = db.AccountLedgers.Where(x => x.id == AccID).SingleOrDefault().LedgerCode;
                        string Branch = db.Branches.Where(x => x.id == GlobalFunctions.LoginLocationID).SingleOrDefault().Name;
                        string LoginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault().UserName;

                        DataRow drow = dt.NewRow();
                        drow["CustomerName"] = txtCustomerName.Text;
                        drow["MobileNo"] = txtMobileNo.Text;
                        drow["Value"] = txtValue.Text;
                        drow["ExpiryDate"] = dtExpiryDate.Value.ToShortDateString();
                        drow["LedgerCode"] = ledgerCode;
                        drow["LedgerName"] = cmbDiscountAccount.Text;
                        drow["Status"] = chkActive.Checked ? "Active" : "Inactive";
                        drow["Remarks"] = txtRemarks.Text;
                        drow["Branch"] = Branch;
                        drow["LoginUser"] = LoginUser;
                        dt.Rows.Add(drow);
                    }
                }
                DataSet ds = new DataSet();
                dt.TableName = "dsDiscountVoucher";
                ds.Tables.Add(dt);
                List<atReportParameter> entReportParameters = new List<atReportParameter>();
                entReportParameters.Add(new atReportParameter("Address2", GlobalFunctions.sCompanyAddress2));
                entReportParameters.Add(new atReportParameter("Address3", GlobalFunctions.sCompanyAddress3));
                entReportParameters.Add(new atReportParameter("City", GlobalFunctions.sCompanyCity));
                entReportParameters.Add(new atReportParameter("State", GlobalFunctions.sCompanyState));
                entReportParameters.Add(new atReportParameter("Country", GlobalFunctions.sCompanyCountry));
                entReportParameters.Add(new atReportParameter("PostalCode", GlobalFunctions.sCompanyPostalCode));
                entReportParameters.Add(new atReportParameter("Telephone", GlobalFunctions.sCompanyTelephone));
                entReportParameters.Add(new atReportParameter("Mobile", GlobalFunctions.sCompanyMobile));
                entReportParameters.Add(new atReportParameter("Fax", GlobalFunctions.sCompanyFax));
                entReportParameters.Add(new atReportParameter("Email", GlobalFunctions.sCompanyEmail));
                entReportParameters.Add(new atReportParameter("WebSite", GlobalFunctions.sCompanyWebSite));
                entReportParameters.Add(new atReportParameter("GSTNumber", GlobalFunctions.sCompanyGSTNumber));
                entReportParameters.Add(new atReportParameter("VATNumber", GlobalFunctions.sCompanyVATNumber));
                entReportParameters.Add(new atReportParameter("Tax1Number", GlobalFunctions.sCompanyTax1Number));
                entReportParameters.Add(new atReportParameter("Tax2Number", GlobalFunctions.sCompanyTax2Number));
                entReportParameters.Add(new atReportParameter("Tax3Number", GlobalFunctions.sCompanyTax3Number));
                atReportViewer rptV = new atReportViewer();
                rptV.frmReportBase = null;
                rptV.Show();
                rptV.ShowReport(Application.StartupPath + "\\ANI.PrintFormats\\MasFormats\\DiscountVoucherCard.rdlc", ds, entReportParameters);
            }
        }
        private void chkExpiryDate_CheckedChanged(object sender, EventArgs e)
        {
            dtExpiryDate.Enabled = chkExpiryDate.Checked;
        }
        private void DiscountVoucherView_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = false;
        }
    }
}
