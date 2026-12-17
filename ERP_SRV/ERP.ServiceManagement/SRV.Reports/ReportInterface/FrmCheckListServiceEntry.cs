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

namespace atACC.ServiceManagement
{
    public partial class FrmCheckListServiceEntry : atReportFormBase
    {
        #region Constructor
        public FrmCheckListServiceEntry()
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
        private void PopulateCheckListServiceEntry()
        {
            try
            {
                List<ServiceEntry> mvServiceEntry = db.ServiceEntries.ToList();
                txtJobCardNo.LoadSuggest(mvServiceEntry, "JobCardNo");
                txtSerialNo.LoadSuggest(mvServiceEntry, "SerialNo");

                #region Customer
                var Company = db.ServiceEntries.GroupBy(x => x.CustomerName).Select(y => y.FirstOrDefault()).Where(x => x.CustomerName != "").ToList();
                cmbCustomer.DataSource = Company.ToList();
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "FK_CashorParty";
                cmbCustomer.SelectedIndex = -1;
                #endregion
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
                tooltip.SetToolTip(txtJobCardNo, MessageKeys.MsgEnterJobCardNumber);
                tooltip.SetToolTip(cmbCustomer,MessageKeys.MsgSelectCustomer);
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
            sFilterCriteria = radJobCardNo.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgJobCardNumber + " = " + txtJobCardNo.Text : sFilterCriteria;
            sFilterCriteria = radCustomer.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + cmbCustomer.Text : sFilterCriteria;
            sFilterCriteria = radSerialNo.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgSerialNumber + " = " + txtSerialNo.Text : sFilterCriteria;
        }
        private void SetLanguageID()
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                LanguageID = 2;
            }
            else
            {
                LanguageID = 1;
            }
        }
        private void GetDisplayFields()
        {
            SetLanguageID();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LanguageID", LanguageID));
            SqlHelper sqlHelper = new SqlHelper();
            DataSet dsUnits = sqlHelper.ExecuteProcedure("SPSelectServiceCaption", sqlParameters);
            if (dsUnits.Tables.Count == 0) return;
            DataTable dt = dsUnits.Tables[0];
            List<string> entDisplay = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblSerialNo.Text = item["SerialNo"].ToString2();
                    radSerialNo.Text = item["SerialNo"].ToString2();
                }
                else
                {
                    lblSerialNo.Text = item["SerialNo"].ToString2() + " :";
                    radSerialNo.Text = item["SerialNo"].ToString2();
                }
            }
        }
        #endregion

        #region Form Events
        private void FrmCheckListServiceEntry_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCheckListServiceEntry();
                ShowToolTip();
                txtJobCardNo.Focus();
                rbtAll_CheckedChanged(sender, e);
                GetDisplayFields();
                txtJobCardNo.Enabled = cmbCustomer.Enabled = txtSerialNo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        } 
        private void txtJobCardNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
               
                List<ServiceEntry> m_ServiceEntryView = db.ServiceEntries.ToList();
                List<ServiceEntry> m_ServiceEntryViewList = m_ServiceEntryView.Where(x => x.JobCardNo == txtJobCardNo.Text).ToList();
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radJobCardNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
              
                txtJobCardNo.Text = string.Empty;
                txtJobCardNo.Focus();
                errProvider.Clear();
                txtJobCardNo.Enabled = true;
                cmbCustomer.Enabled = txtSerialNo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radCustomer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                cmbCustomer.SelectedValue = -1;
                cmbCustomer.Focus();
                errProvider.Clear();
                cmbCustomer.Enabled = true;
                txtJobCardNo.Enabled =  txtSerialNo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radSerialNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
               
                txtSerialNo.Text = string.Empty;
                txtSerialNo.Focus();
                errProvider.Clear();
                txtSerialNo.Enabled = true;
                txtJobCardNo.Enabled = cmbCustomer.Enabled  = false;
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
                cmbCustomer.Text = string.Empty;
                txtJobCardNo.Text = string.Empty;
                txtSerialNo.Text = string.Empty;
                txtJobCardNo.Enabled = cmbCustomer.Enabled = txtSerialNo.Enabled = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSerialNo_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<ServiceEntry> Sd = db.ServiceEntries.ToList();
                List<ServiceEntry> SDp = Sd.Where(x => x.SerialNo == txtSerialNo.Text).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmCheckListServiceEntry_Activated(object sender, EventArgs e)
        {
            try
            {
                radJobCardNo.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListServiceEntry_atValidate(object source)
        {
            try
            {
                if (radJobCardNo.Checked == true && txtJobCardNo.Text.Trim() == "" && txtJobCardNo.Text.Trim() == "")
                {
                    errProvider.SetError(txtJobCardNo, MessageKeys.MsgEnterJobCardNumber); return false;
                }

                if (radCustomer.Checked == true && cmbCustomer.Text == "")
                {
                    errProvider.SetError(cmbCustomer, MessageKeys.MsgSelectCustomer); return false;
                }
                if (radSerialNo.Checked == true && txtSerialNo.Text.Trim() == "" && txtSerialNo.Text.Trim() == "")
                {
                    errProvider.SetError(txtSerialNo, MessageKeys.MsgEnterSerialNumber); return false;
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
        private void frmCheckListServiceEntry_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceEntry.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgServiceEntry + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgServiceEntry;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@JobCardNo", txtJobCardNo.Text != "" ? txtJobCardNo.Text : ""));
                sqlParameters.Add(new SqlParameter("@CustomerName", cmbCustomer.Text != "" ? cmbCustomer.Text : ""));
                sqlParameters.Add(new SqlParameter("@SerialNo", txtSerialNo.Text.Trim()));
                sqlParameters.Add(new SqlParameter("@All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListServiceEntry", sqlParameters);
                ds.Tables[0].TableName = "DataSetCheckListServiceEntry";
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
        private void frmCheckListServiceDepartment_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_ServiceEntryView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListServiceEntry_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptCheckListServiceEntry.rdlc";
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
