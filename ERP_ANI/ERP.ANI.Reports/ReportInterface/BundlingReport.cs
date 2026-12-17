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
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;

namespace atACC.ANI.Reports
{
    public partial class BundlingReport : atReportFormBase
    {
        #region Constructor
        public BundlingReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch mvBranch;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateVoucher()
        {
            try
            {
                if (rbtBundling.Checked == true)
                {
                    var mvBundle = db.BundlingHDRs.Where(x => x.UnBundling == false).Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                    txtVoucherNumber.LoadSuggest(mvBundle, "VoucherNo");
                }
                else 
                {
                    var mvUnbundle = db.BundlingHDRs.Where(x => x.UnBundling == true).Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                    txtVoucherNumber.LoadSuggest(mvUnbundle, "VoucherNo");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranch()
        {
            try
            {
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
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
        private void DisableVoucherNumer()
        {
            txtVoucherNumber.Clear();
            lblVoucherNumber.Enabled = false;
            txtVoucherNumber.Enabled = false;
        }
        private void DisableProduct()
        {
            txtProduct.Clear();
            lblProduct.Enabled = false;
            txtProduct.Enabled = false;
        }
        private void DisableProductGroup()
        {
            cmbProductGroup.SelectedIndex = -1;
            lblProductGroup.Enabled = false;
            cmbProductGroup.Enabled = false;
        }
        private void DisableGroupProductSection()
        {
            DisableProduct();
            DisableProductGroup();
            grpProduct.Enabled = false;
        }
        private void EnableVoucherNmber()
        {
            lblVoucherNumber.Enabled = true;
            txtVoucherNumber.Enabled = true;
        }
        private void EnableProduct()
        {
            lblProduct.Enabled = true;
            txtProduct.Enabled = true;
        }
        private void EnableProductGroup()
        {
            lblProductGroup.Enabled = true;
            cmbProductGroup.Enabled = true;
        }
        private void EnableGroupProductSection()
        {
            grpProduct.Enabled = true;
        }
        private void FilterCriteria()
        {
            try
            {
                sFilterCriteria = ""; 
                sFilterCriteria = (rbtBundling.Checked) ? ("\n" + MessageKeys.MsgBundling + " " + MessageKeys.MsgReport) : ("\n" + MessageKeys.MsgUnbundling + " " + MessageKeys.MsgReport);
                sFilterCriteria = (rbtSummarised.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSummary + " " + MessageKeys.MsgReport) : (sFilterCriteria + "\n" + MessageKeys.MsgDetail + " " + MessageKeys.MsgReport);
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                sFilterCriteria = (txtVoucherNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
                sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
                sFilterCriteria = (txtProduct.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
                sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                               
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void BundlingReport_Load(object sender, EventArgs e)
        {
            PopulateVoucher();
            PopulateBranch();
            PopulateProductGroup();
            rbtAll.Checked = true;
            ucrDatePicker.Initialise();
            DisableGroupProductSection();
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
        private void rbtBundling_CheckedChanged(object sender, EventArgs e)
        {
            PopulateVoucher();
            txtVoucherNumber.Clear();
        }
        private void rbtUnbundling_CheckedChanged(object sender, EventArgs e)
        {
            PopulateVoucher();
            txtVoucherNumber.Clear();
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAll.Checked == true)
                {
                    DisableGroupProductSection();
                    EnableVoucherNmber();
                }
                else
                {
                    EnableGroupProductSection();
                    DisableVoucherNumer();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProduct.Checked == true)
                {
                    EnableProduct();

                }
                else
                {
                    DisableProduct();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProductGroup.Checked == true)
                {
                    EnableProductGroup();
                }
                else
                {
                    DisableProductGroup();
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework events
        private void BundlingReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBundlingReportSummary.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        if (rbtBundling.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgBundling;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgUnbundling;
                        }
                    }
                    else
                    {
                        if (rbtBundling.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgBundling + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgUnbundling + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("Bundling", rbtBundling.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Enabled ? txtVoucherNumber.Text : ""));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != "" ? txtProduct.Tag : ""));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", rbtProductGroup.Checked ? cmbProductGroup.SelectedValue : ""));
                    sqlParameters.Add(new SqlParameter("DateFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("DateTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBundlingReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsBundlingReportSummary";
                    if (ds.Tables[0].Rows.Count >= 1)
                    {
                        e.DataSource = ds;
                    }
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBundlingReportDetail.rdlc";
                    string sReportCaption;
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        if (rbtBundling.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgBundling;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgUnbundling;
                        }
                    }
                    else
                    {
                        if (rbtBundling.Checked == true)
                        {
                            sReportCaption = MessageKeys.MsgBundling + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                        else
                        {
                            sReportCaption = MessageKeys.MsgUnbundling + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        }
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("Bundling", rbtBundling.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Enabled ? txtVoucherNumber.Text : ""));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != "" ? txtProduct.Tag : ""));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", rbtProductGroup.Checked ? cmbProductGroup.SelectedValue : ""));
                    sqlParameters.Add(new SqlParameter("DateFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("DateTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBundlingReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsBundlingReportDetail";
                    if (ds.Tables[0].Rows.Count >= 1)
                    {
                        e.DataSource = ds;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void BundlingReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                int sHDRID = e.Parameters["HDRID"].Values[0].ToInt32();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsBundlingReportDetailSub")
                {
                    int sProductID = e.Parameters["ProductID"].Values[0].ToInt32();
                    int sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToInt32();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("ProductID", sProductID));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBundlingReportDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsBundlingReportDetailSub";
                    ReportDataSource rds = new ReportDataSource("dsBundlingReportDetailSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }

        private void BundlingReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBundlingReportSummary.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBundlingReportDetail.rdlc";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }

        private bool BundlingReport_atValidate(object source)
        {
             try
            {
                if (rbtProduct.Checked == true && txtProduct.Text.Trim() == "")
                {
                    errProvider.SetError(txtProduct, MessageKeys.MsgEnterProductName); return false;
                }
                if (rbtProductGroup.Checked == true && cmbProductGroup.Text.Trim() == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgChooseProductGroup); return false;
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
        #endregion

        
        
    }
}
