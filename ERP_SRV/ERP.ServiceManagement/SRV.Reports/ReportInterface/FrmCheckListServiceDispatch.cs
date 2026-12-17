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
    public partial class FrmCheckListServiceDispatch : atReportFormBase
    {
        #region Constructor
        public FrmCheckListServiceDispatch()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            CommonLibClasses objLib = new CommonLibClasses();
        }
        #endregion Constructor

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateFrmCheckListServiceDispatch()
        {
            try
            {
                List<ServiceDispatch> mvServiceDispatch = db.ServiceDispatches.ToList();
                txtVoucherNo.LoadSuggest(mvServiceDispatch, "VoucherNo");
               
                cmbJobCardNo.DataSource = db.ServiceEntries.ToList();
                cmbJobCardNo.DisplayMember = "JobCardNo";
                cmbJobCardNo.ValueMember = "Id";
                cmbJobCardNo.SelectedValue = -1;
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
                tooltip.SetToolTip(cmbJobCardNo, MessageKeys.MsgSelectJobCardNumber);
                tooltip.SetToolTip(txtVoucherNo, MessageKeys.MsgEnterVoucherNumber);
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
            sFilterCriteria = radVoucherNo.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgVoucherNo + " = " + txtVoucherNo.Text : sFilterCriteria;
            sFilterCriteria = radJobCardwise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgJobCardNumber + " = " + cmbJobCardNo.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void FrmCheckListServiceServiceDispatch_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateFrmCheckListServiceDispatch();
                ShowToolTip();
                cmbJobCardNo.Enabled = txtVoucherNo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtVoucherNo_TextChanged(object sender, EventArgs e)
        {

            try
            {
                List<ServiceDispatch> Sd = db.ServiceDispatches.ToList();
                List<ServiceDispatch> SDp = Sd.Where(x => x.VoucherNo == txtVoucherNo.Text).ToList();
                if (SDp.Count > 0)
                {
                    txtVoucherNo.Text = SDp.Select(x => x.VoucherNo).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            cmbJobCardNo.Enabled = txtVoucherNo.Enabled = false;
            cmbJobCardNo.SelectedIndex = -1;
            txtVoucherNo.Text = "";
        }
        private void radVoucherNo_CheckedChanged(object sender, EventArgs e)
        {
            cmbJobCardNo.Enabled = false;
            cmbJobCardNo.SelectedIndex = -1;
            txtVoucherNo.Enabled = true;
            txtVoucherNo.Focus();
        }
        private void radJobCardwise_CheckedChanged(object sender, EventArgs e)
        {
            cmbJobCardNo.Enabled = true;
            txtVoucherNo.Enabled = false;
            txtVoucherNo.Text = "";
            cmbJobCardNo.Focus();
        }
        #endregion

        #region Framework Events
        private bool FrmCheckListServiceDispatch_atValidate(object source)
        {
            if (radJobCardwise.Checked && cmbJobCardNo.Text == string.Empty)
            {
                errProvider.SetError(cmbJobCardNo, MessageKeys.MsgJobCardNumberMustBeChosen);
                cmbJobCardNo.Focus();
                return false;
            }
            if (radVoucherNo.Checked && txtVoucherNo.Text == string.Empty)
            {
                errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeSelected);
                txtVoucherNo.Focus();
                return false;
            }
            return true;
        }
        private void FrmCheckListServiceDispatch_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceDispatch.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgServiceDispatch + " " + MessageKeys.MsgOf  + " " + MessageKeys.MsgChecklist;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgServiceDispatch;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@JobCardNo", cmbJobCardNo.Text));
                sqlParameters.Add(new SqlParameter("@VoucherNo", txtVoucherNo.Text.Trim()));
                sqlParameters.Add(new SqlParameter("@All", radAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListServiceDispatch", sqlParameters);
                ds.Tables[0].TableName = "DataSetCheckListServiceDispatch";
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_FrmServiceDispatch, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void FrmCheckListServiceDispatch_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptCheckListServiceDispatch.rdlc";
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
