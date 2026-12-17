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
using Microsoft.Reporting.WinForms;

namespace atACC.ANI.Reports
{
    public partial class frmProfitPredictionReport : atReportFormBase
    {
        #region Constructor
        public frmProfitPredictionReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        //Branch entBranch;
        //Employee entSalesman;
        #endregion

        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";            
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }

            sFilterCriteria = (txtProduct.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
            sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            
        }
        #endregion

        #region Form Events
        private void frmMarkupReport_Load(object sender, EventArgs e)
        {
            try
            {
                rbtProductWise.Checked = true;
                PopulateProductGroup();
                grpGroupWise.Enabled = false;
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProductWise.Checked)
                {
                    cmbProductGroup.SelectedIndex = -1;
                    grpGroupWise.Enabled = false;
                    grpProductwise.Enabled = true;
                }
                else
                {
                    grpGroupWise.Enabled = true;
                    grpProductwise.Enabled = false;
                    txtProduct.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProduct_KeyPress(object sender, KeyPressEventArgs e)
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
                    txtProduct.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProduct.Text = p.Name;
                    txtProduct.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmProfitPredictionReport_atValidate(object source)
        {
            try
            {
                if (rbtProductWise.Checked == true && txtProduct.Text == null)
                {
                    errProvider.SetError(txtProduct, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (rbtGroupwise.Checked == true && cmbProductGroup.Text == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
            return true;
        }
        private void frmProfitPredictionReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitPredictionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgProfitReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgProfitReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("DateFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("DateTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("Productid", txtProduct.Text.Trim() == "" ? -1 : txtProduct.Tag.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("Groupid", cmbProductGroup.Text.Trim() == "" ? 0 : cmbProductGroup.SelectedValue.ToString2().ToInt32()));
                sqlParameters.Add(new SqlParameter("Isgroup", rbtGroupwise.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPProfitPredictionReport", sqlParameters);
                ds.Tables[0].TableName = "dsProfitPredictionReport";
                if (ds.Tables[0].Rows.Count >= 1)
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
        private void frmProfitPredictionReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitPredictionReportProductwise.rdlc";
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
