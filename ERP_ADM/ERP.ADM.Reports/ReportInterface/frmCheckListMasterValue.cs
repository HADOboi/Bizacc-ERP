using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using atACC.CommonMessages;
using atACCFramework.Common;
using System.Data.SqlClient;
using atACC.ADM.Reports;
namespace atACC.ADM.Reports
{
    public partial class frmCheckListMasterValue : atReportFormBase
    {
        #region Constructor
        public frmCheckListMasterValue()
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
        private void PopulateCommonSearchingValues()
        {
            try
            {
                List<MasterValue> mvMasterValues = db.MasterValues.ToList();
                txtName.LoadSuggest(mvMasterValues, "Name");

                cmbMasterType.DataSource = db.MasterTypes.ToList();
                cmbMasterType.DisplayMember = "Name";
                cmbMasterType.ValueMember = "id";
                cmbMasterType.SelectedValue = -1;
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterMasterValue);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(rbtName, MessageKeys.MsgEnableToSearchUsingNameOrCode);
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
            sFilterCriteria = rbtName.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgMasterValue + " = " + txtName.Text : sFilterCriteria;
            sFilterCriteria = rbtMasterType.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgMasterType + " = " + cmbMasterType.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListMasterValue_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                ShowToolTip();
                grpMasterTypewise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtName_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpNamewise.Enabled = true;
                grpMasterTypewise.Enabled = false;
                cmbMasterType.SelectedValue = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtMasterType_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpNamewise.Enabled = false;
                grpMasterTypewise.Enabled = true;
                txtName.Text = "";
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
                grpNamewise.Enabled = false;
                grpMasterTypewise.Enabled = false;
                txtName.Text = "";
                cmbMasterType.SelectedValue = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListMasterValue_atValidate(object source)
        {
            try
            {
                if (rbtName.Checked == true && txtName.Text == "")
                {
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtMasterType.Checked == true && cmbMasterType.Text == "")
                {
                    errProvider.SetError(cmbMasterType, MessageKeys.MsgMasterTypeMustBeSelected); return false;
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
        private void frmCheckListAnalysisCode_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListMasterValue.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgMasterValue + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgMasterValue;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Name", txtName.Text));
                sqlParameters.Add(new SqlParameter("Under", cmbMasterType.Text));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("spCheckListMasterValue", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListMasterValue";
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
        private void frmCheckListMasterValue_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ADM_MasterValue, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListMasterValue_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListMasterValue.rdlc";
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
