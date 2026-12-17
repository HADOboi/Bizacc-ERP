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
namespace atACC.ServiceManagement
{
    public partial class FrmServiceContractReport : atReportFormBase
    {
        #region Constructor
        public FrmServiceContractReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;

        string sFilterCriteria;
        int LanguageID;
        #endregion

        #region Populate Events
        
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            
            if (dtAMCDate.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + dtAMCDate.FromDate + " " + MessageKeys.MsgAnd + " " + dtAMCDate.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + dtAMCDate.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtAMCDate.ToDate.ToShortDateString();
            }
            
        }
        
        #endregion

        #region Form Events
        private void FrmCheckListAMCRegisterReport_Load(object sender, EventArgs e)
        {
            try
            {
                db = atContext.CreateContext();
                dtAMCDate.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        } 
        
        #endregion

        #region Framework Events
        private bool FrmAMCRegisterReport_atValidate(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void FrmAMCRegisterReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                string sReportCaption = "";
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptServiceContractReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = MessageKeys.MsgPeriod + " " + dtAMCDate.ToDateString + " " + MessageKeys.MsgAnd + " " + dtAMCDate.FromDateString + " " + MessageKeys.MsgBetween + " " + "Service Contract Report";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    sReportCaption = "Service Contract Report" + " " + " " + MessageKeys.MsgBetween + " " + dtAMCDate.FromDateString + " " + MessageKeys.MsgAnd + " " + dtAMCDate.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@FromDate", dtAMCDate.FromDate));
                sqlParameters.Add(new SqlParameter("@ToDate", dtAMCDate.ToDate));
                
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPServiceContractReport", sqlParameters);
                ds.Tables[0].TableName = "DataSetServiceContractReport";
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
        private void FrmAMCRegisterReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {

                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmCheckListServiceDepartment_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        {
            try
            {
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void FrmAMCRegisterReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptAMCRegisterReport.rdlc";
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
