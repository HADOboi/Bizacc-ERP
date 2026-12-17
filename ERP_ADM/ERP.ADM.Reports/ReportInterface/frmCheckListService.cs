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
using atACC.Common.SubForms;
namespace atACC.ADM.Reports
{
    public partial class frmCheckListService : atReportFormBase
    {
        #region Constructor
        public frmCheckListService()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        List<ServiceGroup> m_ServiceGroups;
        ServiceGroup m_ServiceGroup;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                List<Service> mvService = db.Services.ToList();
                txtServiceName.LoadSuggest(mvService, "ServiceName");

                m_ServiceGroups = db.ServiceGroups.ToList();
                m_ServiceGroup = new ServiceGroup();
                m_ServiceGroup.id = 0;
                m_ServiceGroup.ServiceName = MessageKeys.MsgAll;
                m_ServiceGroups.Insert(0, m_ServiceGroup);
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbServiceGroup, m_ServiceGroups, "ServiceName", "id");
                cmbServiceGroup.SelectedValue = 0;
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
                tooltip.SetToolTip(txtServiceName, MessageKeys.MsgEnter+" "+MessageKeys.MsgServiceName);
                tooltip.SetToolTip(cmbServiceGroup, MessageKeys.MsgChooseServiceGroup);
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
            sFilterCriteria = rbtServiceWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgServiceName + " = " + txtServiceName.Text : sFilterCriteria;
            sFilterCriteria = rbtGroupWise.Checked && cmbServiceGroup.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup + " = " + cmbServiceGroup.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListService_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                ShowToolTip();
                txtServiceName.Focus();
                rbtServiceWise.Checked = true;
                GrpGroupWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtServiceWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpGroupWise.Enabled = false;
                GrpServiceWise.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpServiceWise.Enabled = false;
                GrpGroupWise.Enabled = true;
                txtServiceName.Text = "";
                if (rbtGroupWise.Checked == false)
                {
                    cmbServiceGroup.SelectedValue = 0;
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
                txtServiceName.Text = "";
                GrpServiceWise.Enabled = false;
                GrpGroupWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListService_atValidate(object source)
        {
            try
            {
                if (txtServiceName.Text == "" && rbtServiceWise.Checked == true)
                {
                    errProvider.SetError(txtServiceName, MessageKeys.MsgNameMustBeSpecified);
                    txtServiceName.Focus();
                    return false;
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
        private void frmCheckListService_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListService.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgService + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgService;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListService", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListService";
                StringBuilder strCondition = new StringBuilder();
                if (txtServiceName.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" ServiceName = '" + txtServiceName.Text + "'And");
                }
                if (cmbServiceGroup.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" ServiceGroup = '" + cmbServiceGroup.Text + "'And");
                }
                if (strCondition.ToString() != string.Empty)
                {
                    strCondition.Remove(strCondition.ToString().Length - 3, 3);
                }
                DataSet dsNew = new DataSet();
                DataTable dt = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                if (rows.Length > 0)
                {
                    dt = rows.CopyToDataTable();
                    dt.TableName = "dsCheckListService";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmCheckListService_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Service, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListService_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListService.rdlc";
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
