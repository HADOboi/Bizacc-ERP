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
    public partial class frmCheckListCompanyDocuments : atReportFormBase
    {
        #region Constructor
        public frmCheckListCompanyDocuments()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        ToolTip tooltip;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        public void PopulateDocumentTypes()
        {
            try
            {
                cmbDocType.DisplayMember = "DocumentType";
                cmbDocType.ValueMember = "DocumentType";
                cmbDocType.DataSource = db.CompanyDocuments.Select(x => new { x.DocumentType }).Distinct().ToList();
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
            sFilterCriteria = radDocumentTypeWise.Checked ? sFilterCriteria + "\n" + "Document Type" + " = " + cmbDocType.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListCompanyDocument_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateDocumentTypes();
                cmbDocType.Focus();
                radDocumentTypeWise.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radCompanyDocumentWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlMain.Enabled = true;
                pnlExpiry.Enabled = false;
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
                pnlExpiry.Enabled = false;
                cmbDocType.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        #endregion

        #region Framework Events
        private bool frmCheckListCompanyDocument_atValidate(object source)
        {
            try
            {
                if (radDocumentTypeWise.Checked == true && cmbDocType.Text == "")
                {
                    errProvider.SetError(radDocumentTypeWise, "Document Type must be selected"); return false;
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
        private void frmCheckListCompanyDocument_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListCompanyDocument.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = "Company Documents" + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + "Company Documents";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("DocumentType",cmbDocType.Text));
                sqlParameters.Add(new SqlParameter("ExpiryDays", txtExpiryDays.Text.ToInt32()));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : (radExpiryDays.Checked ? 2 : 3)));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListCompanyDocument", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListCompanyDocument";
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
        private void frmCheckListCompanyDocument_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ADM_CompanyDocumentsView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListCompanyDocument_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListCompanyDocument.rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        #endregion

        private void txtCode_TextChanged(object sender, EventArgs e)
        {

        }

        private void radExpiryDays_CheckedChanged(object sender, EventArgs e)
        {
            pnlMain.Enabled = false;
            pnlExpiry.Enabled = true;
            cmbDocType.Text = "";
        }
    }
}
