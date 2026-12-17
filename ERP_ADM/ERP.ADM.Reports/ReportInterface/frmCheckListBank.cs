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

//****Created by Dinesh****

namespace atACC.ADM.Reports
{
    public partial class frmCheckListBank : atReportFormBase
    {
        #region Constructor
        public frmCheckListBank()
        {
           InitializeComponent();
           db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBank()
        {
            try
            {
                List<AccountLedger> mvAccount = db.AccountLedgers.ToList().Where(x => x.FK_AccountGroupID == 26).ToList();
                List<Bank> mvBanks = db.Banks.ToList();
                txtCode.LoadSuggest(mvBanks, "Code");
                txtName.LoadSuggest(mvBanks, "Name");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterBankName);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(radBankWise, MessageKeys.MsgEnableToSearchUsingNameOrCode);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgChecklist;
            sFilterCriteria = radBankWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgBankName + " = " + txtName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListBank_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBank();
                ShowToolTip();
                txtCode.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Bank> bak = db.Banks.ToList();
                List<Bank> bnk = bak.Where(x => x.Code == txtCode.Text).ToList();
                if (bnk.Count > 0)
                {
                    txtName.Text = bnk.Select(x => x.Name).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Bank> bak = db.Banks.ToList();
                List<Bank> bnk = bak.Where(x => x.Name == txtName.Text).ToList();
                if (bnk.Count > 0)
                {
                    txtCode.Text = bnk.Select(x => x.Code).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtCode.Enabled = !rbtAll.Checked;
                txtName.Enabled = !rbtAll.Checked;
                txtCode.Text = string.Empty;
                txtName.Text = string.Empty;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmCheckListBank_Activated(object sender, EventArgs e)
        {
            try
            {
                radBankWise.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListBank_atValidate(object source)
        {
            try
            {
                if (radBankWise.Checked == true && txtCode.Text == "" && txtName.Text == "")
                {
                    errProvider.SetError(radBankWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListBank1_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBankView.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgBank + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBank;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("BankName", txtName.Text));
                sqlParameters.Add(new SqlParameter("Code", txtCode.Text));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBank", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBank";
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
        private void frmCheckListBank_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Bank, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListBank_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBankView.rdlc";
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
