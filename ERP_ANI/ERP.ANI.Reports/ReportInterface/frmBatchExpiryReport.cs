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
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;
using atACC.Common.SubForms;

namespace atACC.ANI.Reports
{
    public partial class frmBatchExpiryReport : atReportFormBase
    {
        #region Constructor
        public frmBatchExpiryReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                //**ProductGroup**//
                cmbGroupName.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbGroupName.DisplayMember = "Name";
                cmbGroupName.ValueMember = "id";
                cmbGroupName.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductBatch()
        {
            try
            {
                var mvProductBatches = db.ProductBatches.Select(x => new { BatchName = x.BatchName }).ToList();
                txtBatchName.LoadSuggest(mvProductBatches, "BatchName");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectDateRange()
        {
            try
            {
                TabSearchPeriodRange.SelectedTab = tabDate;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectDayRange()
        {
            try
            {
                TabSearchPeriodRange.SelectedTab = tabDays;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtPeriod.Checked)
            {
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
            }
            if (rbtDay.Checked)
            {
                sFilterCriteria = "\n" + MessageKeys.MsgWithin + " = " + txtDays;
            }
            sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbGroupName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbGroupName.Text) : sFilterCriteria;
            sFilterCriteria = (txtBatchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch + " = " + txtBatchName.Text) : sFilterCriteria;
            
        }
        #endregion

        #region Form Events
        private void frmBatchExpiryReport_Load(object sender, EventArgs e)
        {
            try
            {
                rbtProductwise.Checked = true;
                rbtPeriod.Checked = true;
                grpGroupWise.Enabled = false;
                grpBatchWise.Enabled = false;
                PopulateProductGroup();
                PopulateProductBatch();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductWise.Enabled = true;
                grpGroupWise.Enabled = false;
                grpBatchWise.Enabled = false;
                cmbGroupName.SelectedIndex = -1;
                txtBatchName.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductWise.Enabled = false;
                grpGroupWise.Enabled = true;
                grpBatchWise.Enabled = false;
                txtProductName.Text = "";
                txtBatchName.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtBatchwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductWise.Enabled = false;
                grpGroupWise.Enabled = false;
                grpBatchWise.Enabled = true;
                txtProductName.Text = "";
                cmbGroupName.SelectedIndex = -1;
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
                grpProductWise.Enabled = false;
                grpGroupWise.Enabled = false;
                grpBatchWise.Enabled = false;
                txtProductName.Text = "";
                cmbGroupName.SelectedIndex = -1;
                txtBatchName.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPeriod_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SelectDateRange();
                txtDays.Text = "";
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtDay_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SelectDayRange();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Text = p.Name;
                    txtProductName.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameworkEvents
        private bool frmBatchExpiryReport_atValidate(object source)
        {
            try
            {
                FilterCriteria();
                if (rbtProductwise.Checked && txtProductName.Text.Trim() == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered);
                    return false;
                }
                if (rbtGroupwise.Checked && cmbGroupName.Text.Trim() == "")
                {
                    errProvider.SetError(cmbGroupName, MessageKeys.MsgGroupNameMustBeEntered);
                    return false;
                }
                if (rbtBatchwise.Checked && txtBatchName.Text.Trim() == "")
                {
                    errProvider.SetError(txtBatchName, MessageKeys.MsgBatchName + " " + MessageKeys.MsgMustBeEntered);
                    return false;
                }
                if (rbtDay.Checked && txtDays.Text.Trim() == "")
                {
                    errProvider.SetError(txtDays, MessageKeys.MsgDays + " " + MessageKeys.MsgMustBeEntered); return false;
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
        private void frmBatchExpiryReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                if (rbtDay.Checked == true)
                {
                    DateTime dt = DateTime.Today;
                    DateTime dt1 = dt.AddDays(txtDays.Value.ToInt32());
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBatchExpiryReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + dt1.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dt.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgBatchExpiryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBatchExpiryReport + " " + MessageKeys.MsgBetween + " " + dt.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dt1.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                else if (rbtPeriod.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBatchExpiryReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgBatchExpiryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgBatchExpiryReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                if (rbtBatchwise.Checked)
                {
                    int BatchID = db.ProductBatches.Where(x => x.BatchName == txtBatchName.Text.Trim()).FirstOrDefault().id.ToString2().ToInt32();
                    txtBatchName.Tag = BatchID;
                }
                sqlParameters.Add(new SqlParameter("Product", txtProductName.Text.Trim() == "" ? "" : txtProductName.Tag));
                sqlParameters.Add(new SqlParameter("Group", cmbGroupName.Text.Trim() == "" ? "" : cmbGroupName.SelectedValue));
                sqlParameters.Add(new SqlParameter("Batch", txtBatchName.Text.Trim() == "" ? "" : txtBatchName.Tag));
                sqlParameters.Add(new SqlParameter("FromDate",ucrDatePicker.FromDate ));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("Day", txtDays.Value == 0 ? "" : txtDays.Text));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPBatchExpiryReport", sqlParameters);
                ds.Tables[0].TableName = "dsBatchExpiryReport";
                e.DataSource = ds;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmBatchExpiryReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBatchExpiryReport.rdlc";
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
