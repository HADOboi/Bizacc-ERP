using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using atACC.CommonMessages;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;

//****Created by Dinesh****

namespace atACC.ADM.Reports
{
    public partial class frmCheckListParty : atReportFormBase
    {
        #region Constructor
        public frmCheckListParty()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateParty()
        {
            try
            {
                List<Party> mvParties = db.Parties.ToList();
                txtCode.LoadSuggest(mvParties, "Code");
                txtName.LoadSuggest(mvParties, "Name");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateDebtorsGroup()
        {
            try
            {
                List<AccountGroup>  m_ParentGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors);
                objLib.fnFillCombo(ref cmbParentGroup, m_ParentGroups, "GroupName", "id");
                cmbParentGroup.SelectedIndex = -1;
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
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode.GetMsg());
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterPartyName.GetMsg());
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(rbtPartyWise, MessageKeys.MsgEnableToSearchUsingNameOrCode.GetMsg());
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
            sFilterCriteria = rbtPartyWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgPartyName + " = " + txtName.Text : sFilterCriteria;
            sFilterCriteria = rbtGroupUnder.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbParentGroup.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListParty_Load(object sender, EventArgs e)
        {
            try
            {
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                PopulateParty();
                PopulateDebtorsGroup();
                ShowToolTip();
                txtCode.Focus();
                grpGroupUnder.Enabled = false;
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
                List<Party> pty = db.Parties.ToList();
                List<Party> prt = pty.Where(x => x.Code == txtCode.Text).ToList();
                if (prt.Count > 0)
                {
                    txtName.Text = prt.Select(x => x.Name).Single();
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
                List<Party> pty = db.Parties.ToList();
                List<Party> prt = pty.Where(x => x.Name == txtName.Text).ToList();
                if (prt.Count > 0)
                {
                    txtCode.Text = prt.Select(x => x.Code).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPartyWise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtPartyWise.Checked)
            {
                grpGroupUnder.Enabled = false;
                grpPartyWise.Enabled = true;
                cmbParentGroup.SelectedIndex = -1;
                txtCode.Focus();
            }
        }
        private void rbtGroupUnder_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtGroupUnder.Checked)
            {
                grpPartyWise.Enabled = false;
                grpGroupUnder.Enabled = true;
                cmbParentGroup.Focus();
                txtCode.Text = string.Empty;
                txtName.Text = string.Empty;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAll.Checked)
                {
                    txtCode.Text = string.Empty;
                    txtName.Text = string.Empty;
                    cmbParentGroup.SelectedIndex = -1;
                    grpPartyWise.Enabled = grpGroupUnder.Enabled = false;
                    errProvider.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmCheckListParty_Activated(object sender, EventArgs e)
        {
            try
            {
                rbtPartyWise.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListParty_atValidate(object source)
        {
            try
            {
                if (rbtPartyWise.Checked == true && txtCode.Text == "" && txtName.Text == "")
                {
                    errProvider.SetError(rbtPartyWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListParty_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListParty.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgParty + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgParty;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("PartyName", txtName.Text));
                sqlParameters.Add(new SqlParameter("Code", txtCode.Text));
                sqlParameters.Add(new SqlParameter("Group", rbtGroupUnder.Checked ? cmbParentGroup.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListParty", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListParty";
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
        private void frmCheckListParty_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Party, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListParty_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListParty.rdlc";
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
