using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using atACC.Common;
using atACC.CommonMessages;
using Microsoft.Reporting.WinForms;

namespace atACC.ServiceManagement
{
    public partial class FrmCheckListServiceInsurance : atReportFormBase
    {
        #region Constructor
        public FrmCheckListServiceInsurance()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateServiceInsurance()
        {
            try
            {
               
                List<ServiceInsurance> m_ServiceInsuranceList = db.ServiceInsurances.ToList();
                txtInsuranceCode.LoadSuggest(m_ServiceInsuranceList, "InsuranceCode");
                txtInsuranceName.LoadSuggest(m_ServiceInsuranceList, "InsuranceName");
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
                tooltip.SetToolTip(txtInsuranceCode, MessageKeys.MsgEnterInsuranceCode);
                tooltip.SetToolTip(txtInsuranceName, MessageKeys.MsgEnterInsuranceName);
                tooltip.SetToolTip(radAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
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
            sFilterCriteria = radServiceInsurance.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgInsuranceName + " = " + txtInsuranceName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void FrmCheckListServiceInsurance_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateServiceInsurance();
                ShowToolTip();
                txtInsuranceCode.Focus();
                tooltip = new ToolTip();
                rbtAll_CheckedChanged(sender, e);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtInsuranceCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<ServiceInsurance> Sd = db.ServiceInsurances.ToList();
                List<ServiceInsurance> SDp = Sd.Where(x => x.InsuranceCode == txtInsuranceCode.Text).ToList();
                if (SDp.Count > 0)
                {
                    txtInsuranceName.Text = SDp.Select(x => x.InsuranceName).Single();
                    txtInsuranceName.Tag = SDp.Select(x => x.id).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtInsuranceName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<ServiceInsurance> Sd = db.ServiceInsurances.ToList();
                List<ServiceInsurance> SDp = Sd.Where(x => x.InsuranceName == txtInsuranceName.Text).ToList();
                if (SDp.Count > 0)
                {
                    txtInsuranceCode.Text = SDp.Select(x => x.InsuranceCode).Single();
                    txtInsuranceName.Tag = SDp.Select(x => x.id).Single();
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
                txtInsuranceCode.Enabled = !radAll.Checked;
                txtInsuranceName.Enabled = !radAll.Checked;
                txtInsuranceCode.Text = string.Empty;
                txtInsuranceName.Text = string.Empty;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }

        }
        private void frmCheckListServiceInsurance_Activated(object sender, EventArgs e)
        {
            try
            {
                radServiceInsurance.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radServiceInsurance_CheckedChanged(object sender, EventArgs e)
        {
            if (radServiceInsurance.Checked == true)
            {
                txtInsuranceCode.Focus();
            }
        } 
        #endregion

        #region Framework Events
        private bool frmCheckListServiceInsurance_atValidate(object source)
        {
            try
            {
                if (radServiceInsurance.Checked == true && txtInsuranceCode.Text == "" && txtInsuranceName.Text == "")
                {
                    errProvider.SetError(radServiceInsurance, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListServiceInsurance_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceInsurance.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgService + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + "Service Insurance";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();

                sqlParameters.Add(new SqlParameter("InsuranceName", txtInsuranceName.Text != "" ? txtInsuranceName.Tag : ""));
                sqlParameters.Add(new SqlParameter("All", radAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListServiceInsurance", sqlParameters);
                ds.Tables[0].TableName = "DataSetCheckListServiceInsurance";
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
        private void FrmCheckListServiceInsurance_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_ServiceInsuranceView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListServiceInsurance_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radAll.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceInsurance.rdlc";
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
