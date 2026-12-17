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
    public partial class CheckListChartOfAccounts : atReportFormBase
    {
        #region Constructor
        public CheckListChartOfAccounts()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        ToolTip tooltip;
        AccountGroup mvAccountGroup;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateAccountGroup()
        {
            try
            {
                List<AccountGroup> mvAccountGroups = db.AccountGroups.ToList();
                mvAccountGroup = new AccountGroup();
                mvAccountGroup.id = 0;
                mvAccountGroup.Code = "0";
                mvAccountGroup.GroupName = "All";
                mvAccountGroups.Insert(0, mvAccountGroup);
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbAccountGroup, mvAccountGroups, "GroupName", "id");
                cmbAccountGroup.SelectedValue = 0;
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
                tooltip.SetToolTip(cmbAccountGroup, MessageKeys.MsgChooseAccount.GetMsg());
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
            sFilterCriteria = rbtGroup.Checked && cmbAccountGroup.Text != MessageKeys.MsgAll ? sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccountGroup.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void CheckListChartOfAccounts_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateAccountGroup();
                ShowToolTip();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpGroup.Enabled = true;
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
                grpGroup.Enabled = false;
                cmbAccountGroup.SelectedValue = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void CheckListChartOfAccounts_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListChartOfAccounts.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgChartOfAccounts + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChartOfAccounts;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Group", cmbAccountGroup.Text == MessageKeys.MsgAll ? 0 : cmbAccountGroup.SelectedValue.ToString2().ToInt32()));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListChartOfAccount", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListChartOfAccounts";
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
        private void CheckListChartOfAccounts_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListChartOfAccounts.rdlc";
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
