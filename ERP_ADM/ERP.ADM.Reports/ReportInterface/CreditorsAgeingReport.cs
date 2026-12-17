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
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using LocalORM;
namespace atACC.ADM.Reports
{
    public partial class CreditorsAgeingReport : atReportFormBase
    {
        #region Constructor
        public CreditorsAgeingReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            sdb = new SettingsDbEntities();
            objLib = new CommonLibClasses();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        SettingsDbEntities sdb;
        ANIHelper anihelper;
        List<AccountLedger> entdebtors;
        List<AccountGroup> accountGroups;
        List<MasterValue> entAgeingPeriodTypes;
        CommonLibClasses objLib;
        List<Branch> entBranch;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void initEntities()
        {
			entdebtors = anihelper.GetAccountLedgers((int)ENAccountGroups.Creditors);
			accountGroups = anihelper.GetAccountGroups((int)ENAccountGroups.Creditors);
            entAgeingPeriodTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AgeingPeriodTypes)
                 .Where(x=>x.id==(int)ENMVAgeingPeriodTypes.Days).ToList();
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbcreditors, entdebtors, "LedgerName", "id");
            objLib.fnFillCombo(ref cmbGroup, accountGroups, "GroupName", "id");
            objLib.fnFillCombo(ref cmbPeriodType, entAgeingPeriodTypes, "Name", "id");
        }
        private void PopulateBranch()
        {
            entBranch = ANIHelper.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranch, "Name", "id");
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = radAgeing.Checked ?  sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgAgeingReport : sFilterCriteria;
            sFilterCriteria = radBillwiseAgeing.Checked ? sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgBillwiseAgeingReport : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtAsonDate.Value.ToEnd().ToShortDateString();
            sFilterCriteria = radLed.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgLedgerName + " = " + cmbcreditors.Text : sFilterCriteria;
            sFilterCriteria = radGrp.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgGroupName + " = " + cmbGroup.Text : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + cmbBranch.Text;
            sFilterCriteria = chkIgnoreZero.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgApplyIgnoreZeroStock : sFilterCriteria;
        }
        private void PopulatePeriods()
        {
            List<ANIDefaultSetting> aNIDefaults = sdb.ANIDefaultSettings.ToList();
            foreach (ANIDefaultSetting item in aNIDefaults)
            {
                if (item.DefaultSettingsType == (int)ENMVMTDefault.Period1)
                    txtPeriod1.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period2)
                    txtPeriod2.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period3)
                    txtPeriod3.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period4)
                    txtPeriod4.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period5)
                    txtPeriod5.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period6)
                    txtPeriod6.Text = item.Value.ToString();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.PeriodType)
                    cmbPeriodType.SelectedIndex = item.Value.Value;
            }
        }
        private void SavePeriods()
        {
            List<ANIDefaultSetting> aNIDefaults = sdb.ANIDefaultSettings.ToList();
            foreach (ANIDefaultSetting item in aNIDefaults)
            {
                if (item.DefaultSettingsType == (int)ENMVMTDefault.Period1)
                    item.Value = txtPeriod1.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period2)
                    item.Value = txtPeriod2.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period3)
                    item.Value = txtPeriod3.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period4)
                    item.Value = txtPeriod4.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period5)
                    item.Value = txtPeriod5.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.Period6)
                    item.Value = txtPeriod6.Text.ToInt32();
                else if (item.DefaultSettingsType == (int)ENMVMTDefault.PeriodType)
                    item.Value = cmbPeriodType.SelectedIndex;
            }
            sdb.SaveChanges();

        }
        #endregion

        #region Form Events
        private void DebtorsAgeingReport_Load(object sender, EventArgs e)
        {
            initEntities();
            PopulateCombos();
            PopulateBranch();
            PopulatePeriods();
            grpAccGrp.Enabled = false;
            dtAsonDate.Value = DateTime.Now.ToEnd();
        }
        private void radLed_CheckedChanged(object sender, EventArgs e)
        {
            grpled.Enabled = radLed.Checked;
            grpAccGrp.Enabled = radGrp.Checked;
        }
        private void CreditorsAgeingReport_FormClosing(object sender, FormClosingEventArgs e)
        {
            SavePeriods();
        }
        #endregion

        #region Framework Events
        private bool DebtorsAgeingReport_atValidate(object source)
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                errProvider.RightToLeft = true;
            }
            if (radLed.Checked && cmbcreditors.SelectedValue == null)
            {
                errProvider.SetError(cmbcreditors, MessageKeys.MsgCreditorMustBeSelected);
                return false;
            }
            if (radGrp.Checked && cmbGroup.SelectedValue == null)
            {
                errProvider.SetError(cmbGroup, MessageKeys.MsgGroupMustBeSelected);
                return false;
            }
            if (cmbPeriodType.SelectedValue == null)
            {
                errProvider.SetError(cmbPeriodType, MessageKeys.MsgPeriodTypeMustBeSelected);
                return false;
            }
            if (txtPeriod1.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod1, MessageKeys.MsgPeriod1CannotBeBlank);
                return false;
            }
            if (txtPeriod2.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod2, MessageKeys.MsgPeriod2CannotBeBlank);
                return false;
            }
            if (txtPeriod3.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod3, MessageKeys.MsgPeriod3CannotBeBlank);
                return false;
            }
            if (txtPeriod4.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod4, MessageKeys.MsgPeriod4CannotBeBlank);
                return false;
            }
            if (txtPeriod5.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod5, MessageKeys.MsgPeriod5CannotBeBlank);
                return false;
            }
            if (txtPeriod6.Text.Trim() == "")
            {
                errProvider.SetError(txtPeriod6, MessageKeys.MsgPeriod6CannotBeBlank);
                return false;
            }
            return true;
        }
        private void DebtorsAgeingReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                int iAccountiD = radLed.Checked ? cmbcreditors.SelectedValue.ToString().ToInt32() : 0;
                int iGroupID = radGrp.Checked ? cmbGroup.SelectedValue.ToString().ToInt32() : 0;
                if (radAgeing.Checked)
                {

                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptDebtorsAgeing.rdlc";
                }
                else if (radBillwiseAgeing.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBillwiseAgeing.rdlc";
                }
                
                List<atReportParameter> entParameters = new List<atReportParameter>();
                if (radAgeing.Checked)
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = dtAsonDate.LocalizedDateString + " " + MessageKeys.MsgAsOn + " " + (iAccountiD == 0 ? cmbGroup.Text : cmbcreditors.Text) + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAgeingReport;
                        entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgAgeingReport + " " + MessageKeys.MsgOf + " " + (iAccountiD == 0 ? cmbGroup.Text : cmbcreditors.Text) + " " + MessageKeys.MsgAsOn + " " + dtAsonDate.LocalizedDateString;
                        entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                else if (radBillwiseAgeing.Checked)
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = dtAsonDate.LocalizedDateString + " " + MessageKeys.MsgAsOn + " " + (iAccountiD == 0 ? cmbGroup.Text : cmbcreditors.Text) + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBillwiseAgeingReport;
                        entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBillwiseAgeingReport + " " + MessageKeys.MsgOf + " " + (iAccountiD == 0 ? cmbGroup.Text : cmbcreditors.Text) + " " + MessageKeys.MsgAsOn + " " + dtAsonDate.LocalizedDateString;
                        entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                entParameters.Add(new atReportParameter("ParPeriod1", "< " + txtPeriod1.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod2", "< " + txtPeriod2.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod3", "< " + txtPeriod3.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod4", "< " + txtPeriod4.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod5", "< " + txtPeriod5.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod6", "< " + txtPeriod6.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("ParPeriod7", "> " + txtPeriod6.Value.ToInt32().ToString() + " Days"));
                entParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                e.reportParameters = entParameters;
                DataSet ds = new DataSet();

                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("AsonDate", dtAsonDate.Value));
                sqlParameters.Add(new SqlParameter("accountID", iAccountiD));
                sqlParameters.Add(new SqlParameter("groupID", iGroupID));
                sqlParameters.Add(new SqlParameter("Period1", txtPeriod1.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("Period2", txtPeriod2.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("Period3", txtPeriod3.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("Period4", txtPeriod4.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("Period5", txtPeriod5.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("Period6", txtPeriod6.Value.ToInt32()));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("IgnoreZero", chkIgnoreZero.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                if (radAgeing.Checked)
                {
                    ds = sqlh.ExecuteProcedure("spDebtorsAgeing", sqlParameters);
                    ds.Tables[0].TableName = "dtAgeing";
                }
                else if (radBillwiseAgeing.Checked)
                {
                    ds = sqlh.ExecuteProcedure("SPBillwiseAgeing", sqlParameters);
                    ds.Tables[0].TableName = "dtBillwiseAgeing";
                }
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void CreditorsAgeingReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sAsonDate = e.Parameters["AsonDate"].Values[0].ToString();
                int sTransactionTypeID = e.Parameters["TransactionTypeID"].Values[0].ToString().ToInt32();
                int sTransactionID = e.Parameters["TransactionID"].Values[0].ToString().ToInt32();
                int sBranchID = e.Parameters["BranchID"].Values[0].ToString().ToInt32();
                decimal sBillValue = e.Parameters["BillValue"].Values[0].ToString().ToDecimal();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsBillwiseAgeingSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("AsonDate", sAsonDate));
                    sqlParameters.Add(new SqlParameter("TransactionTypeID", sTransactionTypeID));
                    sqlParameters.Add(new SqlParameter("TransactionID", sTransactionID));
                    sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    sqlParameters.Add(new SqlParameter("BillValue", sBillValue));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBillwiseAgeingSub", sqlParameters);
                    ds.Tables[0].TableName = "dsBillwiseAgeingSub";
                    ReportDataSource rds = new ReportDataSource("dsBillwiseAgeingSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void CreditorsAgeingReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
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
                    aniHelper.DrillDownTransactionFromID(transtype, irowid);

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
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void CreditorsAgeingReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radAgeing.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptDebtorsAgeing.rdlc";
                }
                else if (radBillwiseAgeing.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBillwiseAgeing.rdlc";
                }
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
