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
namespace atACC.ADM.Reports
{
	public partial class frmCheckListProductGroup : atReportFormBase
	{
        #region Constructor
        public frmCheckListProductGroup()
		{
			InitializeComponent();
            db = atContext.CreateContext();
		}
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                List<ProductGroup> m_ProductGroups;
                m_ProductGroups = db.ProductGroups.ToList();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbGroupUnder, m_ProductGroups, "Name", "id");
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
                tooltip.SetToolTip(cmbGroupUnder, MessageKeys.MsgChooseProductGroup);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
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
            sFilterCriteria = radGroupUnderWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgGroupName + " = " + cmbGroupUnder.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListProductGroup_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                ShowToolTip();
                cmbGroupUnder.Focus();
                radGroupUnderWise.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGroupUnderWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlMain.Enabled = true;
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
                pnlMain.Enabled = false;
                cmbGroupUnder.SelectedValue = -1;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListProductGroup_atValidate(object source)
        {
            try
            {
                if (radGroupUnderWise.Checked == true && cmbGroupUnder.SelectedValue == null)
                {
                    errProvider.SetError(cmbGroupUnder, MessageKeys.MsgGroupNameMustBeChoosen);
                    cmbGroupUnder.Focus();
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
        private void frmCheckListProductGroup_atPreviewClick(object source, PreviewClickEventArgs e)
		{
			try
			{
                FilterCriteria();
				e.ReportPath=Application.StartupPath + "\\ADM.Reports\\rptCheckListProductGroup.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgProductGroup + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgProductGroup;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

				List<SqlParameter> sqlParameters = new List<SqlParameter>();
				sqlParameters.Add( new SqlParameter("Under", cmbGroupUnder.Text ) );
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
				SqlHelper sqlh = new SqlHelper();
				DataSet ds = new DataSet();
				ds = sqlh.ExecuteProcedure( "SpCheckListProductGroup", sqlParameters );
				ds.Tables[0].TableName = "dsCheckListProductGroup";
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
        private void frmCheckListProductGroup_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_ProductGroup, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListProductGroup_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListProductGroup.rdlc";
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
