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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACCFramework.ReportBases;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;

namespace atACC.ADM.Masters
{
    public partial class CloseCashView : atReportFormBase
    {
        #region Constructor
        public CloseCashView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        LoginUser _loginUser;
        List<LoginUser> entLoginUsers;
        Session entSession;
        List<MasterValue> entStatus;
        List<SessionDenomination> entSessionDenominations;
        List<SessionDenomination> entSessionDenominationsOld;
        List<Denomination> entDenominations;
        atACCContextEntities db;
        string sNumberFormat;
        bool blnSessionFound = false;
        #endregion

        #region Private Methods
        private void initEntities()
        {
            try
            {
                entSession = new Session();
                entSessionDenominations = new List<SessionDenomination>();
                entSessionDenominationsOld = new List<SessionDenomination>();
                entDenominations = db.Denominations.OrderBy(x => x.Name).ToList();
                _loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
                if (_loginUser.FK_RoleID == (int)ENUserRole.Administrators)
                {
                    entLoginUsers = db.LoginUsers
                        .Where(x => x.FK_RoleID != (int)ENUserRole.PowerUsers)
                        .OrderBy(x => x.UserName).ToList();
                }
                else if (_loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
                {
                    entLoginUsers = db.LoginUsers
                        .OrderBy(x => x.UserName).ToList();
                }
                else
                {
                    entLoginUsers = db.LoginUsers
                        .Where(x => (x.FK_RoleID != (int)ENUserRole.PowerUsers)
                            && (x.FK_RoleID != (int)ENUserRole.Administrators)
                            && (x.FK_RoleID != (int)ENUserRole.BuiltinAdmin))
                        .OrderBy(x => x.UserName).ToList();
                }
                entStatus = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.SessionStatus).OrderBy(x => x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                cmbUser.DisplayMember = "UserName";
                cmbUser.ValueMember = "id";
                cmbUser.DataSource = entLoginUsers;

                cmbStatus.DisplayMember = "Name";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = entStatus;

                coldnName.DisplayMember = "Name";
                coldnName.ValueMember = "id";
                coldnName.DataSource = entDenominations;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ClearAll()
        {
            try
            {
                db = atContext.CreateContext();
                btnUpdate.Enabled = false;
                cmbStatus.Enabled = true;
                btnShow.Enabled = false;
                txtOpeningCash.Value = 0;
                txtCashCollected.Value = 0;
                txtCard.Value = 0;
                txtDiscountCoupen.Value = 0;
                txtForeignCurrency.Value = 0;
                txtRemarks.Text = "";
                blnSessionFound = false;
                cmbStatus.SelectedIndex = -1;

                if (GlobalFunctions.blnEnablePrevilegeToCloseOtherUsersSession)
                {
                    cmbUser.Enabled = true;
                    btnSearch.Enabled = true;
                    btnClear.Enabled = true;
                    btnSettings.Enabled = true;
                    chkSendEmail.Enabled = GlobalFunctions.blnSendEmailWhileClosingSession;
                }
                else
                {
                    cmbUser.Enabled = false; // Check for Previlege
                    btnSearch.Enabled = false;
                    btnClear.Enabled = false;
                    btnSettings.Enabled = false;
                    chkSendEmail.Enabled = false;
                    cmbUser.SelectedValue = _loginUser.id;
                }

                chkSendEmail.Checked = GlobalFunctions.blnSendEmailWhileClosingSession;
                entSession = new Session();
                entSessionDenominations = new List<SessionDenomination>();
                entSessionDenominationsOld = new List<SessionDenomination>();
                fnBindGrid();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void EnableDetails(bool blnEnable)
        {
            try
            {
                txtOpeningCash.Enabled = blnEnable;
                pnlCollected.Enabled = blnEnable;
                pnlDenominations.Enabled = blnEnable;
                btnShow.Enabled = blnEnable;
                btnUpdate.Enabled = blnEnable;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnBindGrid()
        {
            try
            {
                dgDenominations.AutoGenerateColumns = false;
                bindDenomination.DataSource = null;
                dgDenominations.DataSource = null;
                bindDenomination.DataSource = entSessionDenominations;
                dgDenominations.DataSource = bindDenomination;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowSessionDetails(int _iUserID,int _iSessionID)
        {
            try
            {
                db = atContext.CreateContext();
                if (_iSessionID != 0)
                {
                    entSession = db.Sessions.Where(x => x.id == _iSessionID).SingleOrDefault();
                }
                else
                {
                    entSession = db.Sessions.Where(x => x.FK_LoginUserID == _iUserID
                        && x.FK_MVStatus == (int)ENMVSessionStatus.Open).SingleOrDefault();
                }
                if (entSession != null)
                {
                    int iSessionID = entSession.id;

                    EnableDetails(true);
                    blnSessionFound = true;
                    txtOpeningCash.Value = entSession.OpeningCash.ToDecimal();
                    txtCashCollected.Value = entSession.TotalCashCollected.ToDecimal();
                    txtCard.Value = entSession.TotalCardCollected.ToDecimal();
                    txtDiscountCoupen.Value = entSession.TotalDiscountCoupenCollected.ToDecimal();
                    txtForeignCurrency.Value = entSession.TotalForeignCurrencyCollected.ToDecimal();
                    txtRemarks.Text = entSession.Remarks;
                    cmbStatus.SelectedValue = entSession.FK_MVStatus.toInt32();
                    entSessionDenominations = db.SessionDenominations.Where(x => x.FK_SessionID == iSessionID).OrderBy(x => x.id).ToList();
                    entSessionDenominationsOld = new List<SessionDenomination>(entSessionDenominations);
                    fnBindGrid();
                    btnUpdate.Enabled = false;
                    btnShow.Enabled = true;
                }
                else
                {
                    ClearAll();
                    EnableDetails(false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnCalcDenominationAmount()
        {
            if (dgDenominations.CurrentRow == null) { return; }
            try
            {
                SessionDenomination _sessionDenomination = (SessionDenomination)dgDenominations.CurrentRow.DataBoundItem;
                if (_sessionDenomination != null)
                {
                    Denomination _denom;
                    using (atACCContextEntities db = atContext.CreateContext())
                    {
                        _denom = db.Denominations.Where(x => x.id == _sessionDenomination.FK_DenominationID).SingleOrDefault();
                    }
                    if (_denom != null)
                    {
                        _sessionDenomination.Value = _denom.Value;
                    }
                    _sessionDenomination.Amount = _sessionDenomination.Qty * _sessionDenomination.Value.ToDecimal();
                    txtCashCollected.Value = entSessionDenominations.Sum(x => x.Amount).ToDecimal();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        #endregion

        #region Update Close Cash
        private void fnUpdate()
        {
            try
            {
                if (cmbStatus.SelectedIndex == -1) { errPrvdr.SetError(cmbStatus, MessageKeys.MsgInvalidStatus); return; }

                entSession.FK_MVStatus = cmbStatus.SelectedValue.ToInt32();
                entSession.OpeningCash = txtOpeningCash.Value;
                entSession.TotalCashCollected = txtCashCollected.Value;
                entSession.TotalCardCollected = txtCard.Value;
                entSession.TotalDiscountCoupenCollected = txtDiscountCoupen.Value;
                entSession.TotalForeignCurrencyCollected = txtForeignCurrency.Value;
                entSession.Remarks = txtRemarks.Text;
                entSession.FK_ClosedBy = GlobalFunctions.LoginUserID;
                entSession.DateTo = DateTime.Now;

                #region Removing Deleted Grid Items
                var a1 = entSessionDenominationsOld.Select(x => new { id = x.id });
                var a2 = entSessionDenominations.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    SessionDenomination delItem = entSessionDenominationsOld.Where(x => x.id == deletedItem.id).First();
                    db.SessionDenominations.DeleteObject(delItem);
                    entSessionDenominations.Remove(delItem);
                }
                #endregion
                #region Adding or Updating Sessiondenominations
                foreach (SessionDenomination _sessionDenom in bindDenomination.List)
                {
                    if (_sessionDenom.FK_DenominationID != null)
                    {
                        _sessionDenom.FK_SessionID = entSession.id;
                        _sessionDenom.LoginUserID = entSession.FK_LoginUserID;
                        _sessionDenom.LocationID = GlobalFunctions.LoginLocationID;

                        if (db.SessionDenominations.Where(x => x.id == _sessionDenom.id).ToList().Count == 0)
                        {
                            db.SessionDenominations.AddObject(_sessionDenom);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(_sessionDenom, System.Data.EntityState.Modified);
                        }
                    }
                }
                #endregion
                db.SaveChanges();
                if (cmbStatus.SelectedValue.ToInt32() == (int)ENMVSessionStatus.Close)
                {
                    atMessageBox.Show(MessageKeys.MsgSessionClosed);
                }
                else if (cmbStatus.SelectedValue.ToInt32() == (int)ENMVSessionStatus.CloseAndLock)
                {
                    atMessageBox.Show(MessageKeys.MsgSessionLocked);
                }
                this.blnEmailReportAfterPreview = chkSendEmail.Checked;
              
                if (atMessageBox.Show(MessageKeys.MsgDoYouWantToShowTheCloseSessionReport, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PreviewClick(null, null);
                }
                else
                {
                    if (chkSendEmail.Checked)
                    {
                        this.blnHidePreview = true;
                        PreviewClick(null, null);
                    }
                }
                ANIHelper _anihelper = new ANIHelper();
                if (entSession.FK_LoginUserID == GlobalFunctions.LoginUserID)
                {
                    GlobalFunctions.AutoLogOut = true;
                    this.Close();
                }
                else
                {
                    GlobalFunctions.AutoLogOut = false;
                    ClearAll();
                    ShowSessionDetails(cmbUser.SelectedValue.ToInt32(), 0);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnEmail_Click(object sender, EventArgs e)
        {
            
        }
        #endregion

        #region Control Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void CloseCashView_Load(object sender, EventArgs e)
        {
            try
            {
                pnlBottom.Visible = false;
                sNumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                colAmount.DefaultCellStyle.Format = sNumberFormat;
                txtOpeningCash.Format = sNumberFormat;
                txtCashCollected.Format = sNumberFormat;
                txtCard.Format = sNumberFormat;
                txtDiscountCoupen.Format = sNumberFormat;
                txtForeignCurrency.Format = sNumberFormat;

                initEntities();
                PopulateCombos();
                ClearAll();
                if (cmbUser.SelectedIndex == -1 || cmbUser.SelectedValue == null)
                {
                    ClearAll();
                    EnableDetails(false);
                    return;
                }
                int iUserID = cmbUser.SelectedValue.ToInt32();
                ShowSessionDetails(iUserID, 0);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbUser.SelectedIndex == -1 || cmbUser.SelectedValue == null)
                {
                    ClearAll();
                    EnableDetails(false);
                    return;
                }
                int iUserID = cmbUser.SelectedValue.ToInt32();
                ShowSessionDetails(iUserID, 0);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void dgDenominations_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                fnCalcDenominationAmount();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                fnUpdate();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbStatus.SelectedValue.ToInt32() != (int)ENMVSessionStatus.Open && blnSessionFound)
                {
                    btnUpdate.Enabled = true;

                }
                else
                {
                    btnUpdate.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                SessionListView frm = new SessionListView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.SelectedSessionID != 0)
                    {
                        cmbUser.SelectedValue = frm.SelectedUserID;
                        ShowSessionDetails(0, frm.SelectedSessionID);
                        btnUpdate.Enabled = false;
                        if (cmbStatus.SelectedValue.ToInt32() == (int)ENMVSessionStatus.Open)
                        {
                            cmbStatus.Enabled = true;
                        }
                        else
                        {
                            cmbStatus.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAll();

                ShowSessionDetails(cmbUser.SelectedValue.ToInt32(), 0);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            try
            {
                SettingsView frm = new SettingsView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    GlobalFunctions.fnLoadANILocalSettings();
                    if (GlobalFunctions.blnSendEmailWhileClosingSession)
                    {
                        chkSendEmail.Enabled = true;
                        chkSendEmail.Checked = true;
                    }
                    else
                    {
                        chkSendEmail.Enabled = false;
                        chkSendEmail.Checked = false;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                PreviewClick(null, null);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CloseCashView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                SqlHelper _sqlhelper = new SqlHelper();
                ANIHelper _aniHelper = new ANIHelper();
                DataSet dsMain = new DataSet();
                e.ReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\CloseCash.rdlc";
                SqlParameter _paramSessionID = new SqlParameter("SessionID", entSession.id);
                List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                _sqlParameters.Add(_paramSessionID);
                dsMain = _sqlhelper.ExecuteProcedure("SP_GetSessionBasedTotals", _sqlParameters);
                DataSet dsHdr = new DataSet();
                dsHdr.Tables.Add(dsMain.Tables[0].Copy());
                dsHdr.Tables.Add(dsMain.Tables[1].Copy());
                dsHdr.Tables[0].TableName = "dtCloseCashHDR";
                dsHdr.Tables[1].TableName = "dtSessionDenomination";
                string sReportCaption = MessageKeys.MsgCloseSessionReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("UserName", cmbUser.Text));
                e.reportParameters.Add(new atReportParameter("DateFrom", entSession.DateFrom.ToDateTime().ToString()));
                e.reportParameters.Add(new atReportParameter("DateTo", entSession.DateTo.ToDateTime().ToString()));
                e.reportParameters.Add(new atReportParameter("CashCollected", txtCashCollected.Value.ToString()));
                e.reportParameters.Add(new atReportParameter("CoupenCollected", txtDiscountCoupen.Value.ToString()));
                e.reportParameters.Add(new atReportParameter("CardCollected", txtCard.Value.ToString()));
                e.reportParameters.Add(new atReportParameter("ForeignCurrencyCollected", txtForeignCurrency.Value.ToString()));
                e.reportParameters.Add(new atReportParameter("Remarks", txtRemarks.Text));
                e.reportParameters.Add(new atReportParameter("SessionID", entSession.id.ToString()));
                e.reportParameters.Add(new atReportParameter("OpeningCash", txtOpeningCash.Value.ToString()));
                e.blnFromPOS = true;
                e.DataSource = dsHdr;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhilePreviewClick);
                return;
            }
        }
       
        private void CloseCashView_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                DataSet dsSub = new DataSet();
                SqlHelper _sqlhelper = new SqlHelper();
                List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                SqlParameter _paramSessionID = new SqlParameter("SessionID", entSession.id);
                _sqlParameters.Add(_paramSessionID);
                if (e.DataSourceNames[0] == "dtCashSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 1);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashSales";
                    ReportDataSource rds = new ReportDataSource("dtCashSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCreditSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 2);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCreditSales";
                    ReportDataSource rds = new ReportDataSource("dtCreditSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                
                else if (e.DataSourceNames[0] == "dtSalesReturn")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 3);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtSalesReturn";
                    ReportDataSource rds = new ReportDataSource("dtSalesReturn", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtPurchaseReturn")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 4);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtPurchaseReturn";
                    ReportDataSource rds = new ReportDataSource("dtPurchaseReturn", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtPurchase")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 5);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtPurchase";
                    ReportDataSource rds = new ReportDataSource("dtPurchase", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtServicePurchase")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 6);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtServicePurchase";
                    ReportDataSource rds = new ReportDataSource("dtServicePurchase", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtServiceSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 7);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtServiceSales";
                    ReportDataSource rds = new ReportDataSource("dtServiceSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCashReceipt")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 8);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashReceipt";
                    ReportDataSource rds = new ReportDataSource("dtCashReceipt", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCashPayment")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 9);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashPayment";
                    ReportDataSource rds = new ReportDataSource("dtCashPayment", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtBankReceipt")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 10);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtBankReceipt";
                    ReportDataSource rds = new ReportDataSource("dtBankReceipt", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtBankPayment")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 11);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtBankPayment";
                    ReportDataSource rds = new ReportDataSource("dtBankPayment", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCardSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 12);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCardSales";
                    ReportDataSource rds = new ReportDataSource("dtCardSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtOnlineBankingSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 13);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtOnlineBankingSales";
                    ReportDataSource rds = new ReportDataSource("dtOnlineBankingSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtEWalletSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 14);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtEWalletSales";
                    ReportDataSource rds = new ReportDataSource("dtEWalletSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtChequeSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 15);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtChequeSales";
                    ReportDataSource rds = new ReportDataSource("dtChequeSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtDDSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 16);
                    _sqlParameters.Add(_paramType);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtDDSales";
                    ReportDataSource rds = new ReportDataSource("dtDDSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtSalesDetails" || e.DataSourceNames[0] == "dtSalesDetails2" || e.DataSourceNames[0] == "dtSalesDetails3")
                {
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesDetailsBySession", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtSalesDetails";
                    ReportDataSource rds = new ReportDataSource("dtSalesDetails", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileSubReportProcessing);
                return;
            }
        }
        private void CloseCashView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                ANIHelper aniHelper = new ANIHelper();
                string rowid; int irowid;string transtype;
                string result;
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    result = param[1];
                    var param2 = result.Split('Z');
                    rowid = param2[0];
                    irowid = rowid.ToInt32();
                    transtype = param2[1];
                    switch (transtype)
                    {
                        case "BP":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, rowid.ToInt32());
                            break;
                        case "BR":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, rowid.ToInt32());
                            break;
                        case "CP":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_CashPaymentView, rowid.ToInt32());
                            break;
                        case "CR":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_CashReceiptView, rowid.ToInt32());
                            break;
                        case "SI":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, rowid.ToInt32());
                            break;
                        case "PI":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                            break;
                        case "SR":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, rowid.ToInt32());
                            break;
                        case "PR":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, rowid.ToInt32());
                            break;
                        case "SRS":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, rowid.ToInt32());
                            break;
                    }
                }
                else if (link.Authority == "history")
                {
                     e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    result = param[1];
                    var param2 = result.Split('Z');
                    rowid = param2[0];
                    irowid = rowid.ToInt32();
                    transtype = param2[1];
                    switch (transtype)
                    {
                        case "BP":
                            aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", rowid.ToInt32());
                            break;
                        case "BR":
                            aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", rowid.ToInt32());
                            break;
                        case "CP":
                            aniHelper.ShowHistory("TB_ANI_CashHDR_Log", rowid.ToInt32());
                            break;
                        case "CR":
                            aniHelper.ShowHistory("TB_ANI_CashHDR_Log", rowid.ToInt32());
                            break;
                        case "SI":
                            aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", rowid.ToInt32());
                            break;
                        case "PI":
                            aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                            break;
                        case "SR":
                            aniHelper.ShowHistory("TB_ANI_SalesReturnHDR_Log", rowid.ToInt32());
                            break;
                        case "PR":
                            aniHelper.ShowHistory("TB_ANI_PurchaseReturnHDR_Log", rowid.ToInt32());
                            break;
                        case "SRS":
                            aniHelper.ShowHistory("TB_ANI_ServiceSalesHDR_Log", rowid.ToInt32());
                            break;
                    }
                }
                else if (link.Authority == "other")
                {
                    e.Cancel = true;
                    DataSet dsSub = new DataSet();
                    SqlHelper _sqlhelper = new SqlHelper();
                    List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    result = param[1];
                    atReportViewer rptV = new atReportViewer();
                    List<atReportParameter> _reportParameters;
                    SqlParameter _paramSessionID = new SqlParameter("SessionID", entSession.id.ToString());
                     SqlParameter _paramType;
                    string sReportPath;
                    switch (result)
                    {
                        case "CashSales":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\CashSales.rdlc";
                            _paramType = new SqlParameter("Type", 1);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtCashSales";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "CreditSales":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\CreditSales.rdlc";
                            _paramType = new SqlParameter("Type", 2);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtCreditSales";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "SalesReturn":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\SalesReturn.rdlc";
                            _paramType = new SqlParameter("Type", 3);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtSalesReturn";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "PurchaseReturn":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\PurchaseReturn.rdlc";
                            _paramType = new SqlParameter("Type", 4);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtPurchaseReturn";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "Purchase":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\Purchase.rdlc";
                            _paramType = new SqlParameter("Type", 5);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtPurchase";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "ServicePurchase":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\ServicePurchase.rdlc";
                            _paramType = new SqlParameter("Type", 6);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtServicePurchase";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "ServiceSales":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\ServiceSales.rdlc";
                            _paramType = new SqlParameter("Type", 7);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtServiceSales";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "CashReceipt":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\CashReceipt.rdlc";
                            _paramType = new SqlParameter("Type", 8);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtCashReceipt";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "CashPayment":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\CashPayment.rdlc";
                            _paramType = new SqlParameter("Type", 9);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtCashPayment";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "BankReceipt":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\BankReceipt.rdlc";
                            _paramType = new SqlParameter("Type", 10);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtBankReceipt";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                        case "BankPayment":
                            rptV.frmReportBase = this;
                            rptV.Show();
                            _reportParameters = new List<atReportParameter>();
                            sReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\BankPayment.rdlc";
                            _paramType = new SqlParameter("Type", 11);
                            _sqlParameters.Add(_paramType);
                            _sqlParameters.Add(_paramSessionID);
                            dsSub = _sqlhelper.ExecuteProcedure("SP_SalesBySession", _sqlParameters);
                            dsSub.Tables[0].TableName = "dtBankPayment";
                            rptV.ShowReport(sReportPath, dsSub, _reportParameters);
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredatHyperLinkClick);
                return;
            }
        }
        #endregion
    }
}
