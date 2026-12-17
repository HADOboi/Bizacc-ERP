using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;

namespace atACC.ANI.Reports
{
    public partial class frmAccountBalance : atReportFormBase
    {
        #region Constructor
        public frmAccountBalance()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        ToolTip tooltip;
        AccountGroup mvAccountGroup;
        Branch mvBranch;
        List<Branch> mvBranches;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulateAccountGroup()
        {
            try
            {
                List<AccountGroup> mvAccountGroups = db.AccountGroups.OrderBy(x => x.GroupName).ToList();
                if (GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin)
                {
                    mvAccountGroups = mvAccountGroups.Where(x => GlobalFunctions.entCurrentUserAccountGroups.Contains(x.id)).ToList();
                }
                else
                {
                    objLib = new CommonLibClasses();
                    mvAccountGroup = new AccountGroup();
                    mvAccountGroup.id = 0;
                    mvAccountGroup.GroupName = MessageKeys.MsgAll;
                    mvAccountGroups.Insert(0, mvAccountGroup);
                }
                objLib.fnFillCombo(ref cmbAccGrp, mvAccountGroups, "GroupName", "id");
                cmbAccGrp.SelectedValue = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccountLedger()
        {
            try
            {
                List < AccountLedger > entAccountLedgers = aniHelper.GetAllAccounts();
                if (GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin)
                {
                    entAccountLedgers = entAccountLedgers.Where(x => GlobalFunctions.entCurrentUserAccountGroups.Contains(x.FK_AccountGroupID)).ToList();
                }
                objLib.fnFillCombo(ref cmbLedgerName, entAccountLedgers, "LedgerName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranch()
        {
            try
            {
                mvBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbLedgerName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbLedgerName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAccGrp.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccGrp.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmAccountBalance_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAccountGroup();
                PopulateAccountLedger();
                PopulateBranch();
                
                cmbFormats.DataSource= GlobalFunctions.getReportFormats();
                cmbFormats.DisplayMember = "Name";
                cmbFormats.ValueMember = "id";
                cmbFormats.SelectedIndex = 0;

                grpled.Enabled = true;
                grpAccGrp.Enabled = false;
                ucrDatePicker.Initialise();

                //**ToolTip Section**//
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbLedgerName, MessageKeys.MsgChooseAccount.GetMsg());
                tooltip.SetToolTip(cmbAccGrp, MessageKeys.MsgAccountGroup.GetMsg());
                tooltip.SetToolTip(radAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting.GetMsg());

                radAll.Enabled = !(GlobalFunctions.blnLoginUserWiseAccountGroup && !GlobalFunctions.blnIsAdmin);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpled.Enabled = false;
                grpAccGrp.Enabled = false;
                cmbAccGrp.SelectedValue = 0;
                cmbLedgerName.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGrp_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpled.Enabled = false;
                cmbLedgerName.SelectedIndex = -1;
                grpAccGrp.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radLed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpled.Enabled = true;
                cmbAccGrp.SelectedValue = 0;
                grpAccGrp.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmAccountBalance_atValidate(object source)
        {
            try
            {
                if (radLed.Checked == true && cmbLedgerName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbLedgerName, MessageKeys.MsgLedgerNameMustBeChoosen); return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void frmAccountBalance_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAccountBalance" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAccountBalanceReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgAccountBalanceReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("AccountID", radLed.Checked ? cmbLedgerName.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("GroupID", cmbAccGrp.Text == "" ? 0 : cmbAccGrp.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SP_RptAccountBalance", sqlParameters);
                ds.Tables[0].TableName = "dsAccountBalance";
                e.DataSource = ds;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmAccountBalance_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        {

            Uri link = new Uri(e.Hyperlink);
            if (link.Authority == "ledger")
            {
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                string rowid = param[1];
                if (rowid == "") { return; }
                string sLedgerID = "", sLedgerName = "";
                AccountLedger ledger = db.AccountLedgers.Where(x => x.LedgerCode == rowid).FirstOrDefault();
                if (ledger != null)
                {
                    sLedgerID = ledger.id.ToString();
                    sLedgerName = ledger.LedgerName;
                    sFilterCriteria = MessageKeys.MsgLedgerName + " = " + ledger.LedgerName;
                }
                if (sLedgerID == "") { return; }
                ANIHelper aniHelper = new ANIHelper();
                try
                {
                    List<atReportParameter> reportParameters = new List<atReportParameter>();
                    string sReportPath;
                    sReportPath = Application.StartupPath + "\\ANI.Reports\\rptLedgerReportLedgerwise.rdlc";

                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + sLedgerName + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgLedgerReport;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgLedgerReport + " " + MessageKeys.MsgOf + " " + sLedgerName + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate + " " + MessageKeys.MsgPeriod;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("AccountID", sLedgerID));
                    sqlParameters.Add(new SqlParameter("ManualOB", "0"));
                    sqlParameters.Add(new SqlParameter("ManualOBAmount", "0"));
                    sqlParameters.Add(new SqlParameter("LedgerCurrency", "0"));
                    sqlParameters.Add(new SqlParameter("StrOBCaption", MessageKeys.MsgOpeningBalance));
                    sqlParameters.Add(new SqlParameter("PDC", "0"));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPLedgerReport", sqlParameters);
                    ds.Tables[0].TableName = "dsLedgerReportLedgerwise";
                    ds.Tables[1].TableName = "dsLedgerPDC";
                    if (GlobalFunctions.GetANISettings((int)ENANISettings.ModernDashboard))
                    {
                        atReportViewer rptV = new atReportViewer();
                        rptV.frmReportBase = this;
                        //rptV.Show();
                        rptV.Text = this.Text;
                        rptV.ShowReport(sReportPath, ds, reportParameters);
                        atACC.UI.NewDash.CreateNewPage(rptV);
                        this.Cursor = Cursors.Arrow;
                    }
                    else
                    {
                        atReportViewer rptV = new atReportViewer();
                        rptV.frmReportBase = this;
                        rptV.Show();
                        rptV.ShowReport(sReportPath, ds, reportParameters);
                        this.Cursor = Cursors.Arrow;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else if (link.Authority == "ataccplus")
            {
                atACCContextEntities db = atContext.CreateContext();
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                string result = param[1];
                var param2 = result.Split('Z');
                string rowid = param2[0];
                int irowid = rowid.ToInt32();
                string transtype = param2[1];
                ANIHelper aniHelper = new ANIHelper();
                aniHelper.DrillDownTransactionFromType(transtype, irowid);

            }
            else if (link.Authority == "history")
            {
                e.Cancel = true;
                char[] sep = new char[] { '=' };
                var param = link.Query.Split(sep);
                string result = param[1];
                var param2 = result.Split('Z');
                string rowid = param2[0];
                int irowid = rowid.ToInt32();
                string History = param2[1];
                ANIHelper aniHelper = new ANIHelper();
                aniHelper.ShowHistoryFromType(History, irowid);
            }
        }
        private void frmAccountBalance_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAccountBalance" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion
    }
}
