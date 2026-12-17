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
using atACC.ProductionORM;
using System.Data.SqlClient;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
using atACC.Production.SubForms;

namespace atACC.Production.Reports
{
    public partial class ProductionOrderReportView : atReportFormBase
    {
        #region Constructor
        public ProductionOrderReportView()
        {
            InitializeComponent();
            db = atContext2.CreateContext();
            aniHelper = new ANIHelper2();
        }
        #endregion

        #region Private Variables
        atACCContextEntities2 db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper2 aniHelper;
        List<Branch> mvBranchs;
        Branch mvDepot;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                var entProdOrderHDR = db.ProductionOrderHDRs.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();

                #region Voucher Number
                txtVoucherNumber.LoadSuggest(entProdOrderHDR, "VoucherNo");
                #endregion

                #region Remarks
                var Remarks = entProdOrderHDR.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");
                #endregion

                #region AnalysisType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    var entAnalysisTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                    var entAnalysisType = new MasterValue();
                    entAnalysisType.id = 0;
                    entAnalysisType.Description = MessageKeys.MsgAll;
                    entAnalysisTypes.Insert(0, entAnalysisType);
                    objLib.fnFillCombo(ref cmbAnalysisValue, entAnalysisTypes, "Description", "id");
                }
                #endregion

                #region OrderStatus
                var items = new[] {
                      new { Text = MessageKeys.MsgAll, Value = "0" },
                      new { Text = MessageKeys.MsgReceipted, Value = "1" },
                      new { Text = MessageKeys.MsgPending, Value = "2" }
                       };
                cmbOrderStatus.DisplayMember = "Text";
                cmbOrderStatus.ValueMember = "Value";
                cmbOrderStatus.DataSource = items;
                #endregion

                #region DueDays
                var items1 = new[] {
                      new { Text = MessageKeys.MsgAll, Value = "0" },
                      new { Text = MessageKeys.MsgDue, Value = "1" },
                      new { Text = MessageKeys.MsgOverDue, Value = "2" }
                       };
                cmbDueType.DisplayMember = "Text";
                cmbDueType.ValueMember = "Value";
                cmbDueType.DataSource = items1; 
                #endregion

                #region ProductGroup
                cmbProductGroup.DataSource = db.ProductGroups.ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
                #endregion

                #region Depot
                List<Branch> entDepots = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                Branch entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref cmbDepot, entDepots, "Name", "id");
                #endregion

                #region Stage
                List<ProductionStage> entStages = db.ProductionStages.ToList();
                ProductionStage entStage = new ProductionStage();
                entStage.id = 0;
                entStage.Name = MessageKeys.MsgAll;
                entStages.Insert(0, entStage);
                objLib.fnFillCombo(ref cmbStage, entStages, "Name", "id");
                #endregion

                #region Machine
                List<ProductionMachine> entMachines = db.ProductionMachines.ToList();
                ProductionMachine entMachine = new ProductionMachine();
                entMachine.id = 0;
                entMachine.Name = MessageKeys.MsgAll;
                entMachines.Insert(0, entMachine);
                objLib.fnFillCombo(ref cmbMachine, entMachines, "Name", "id"); 
                #endregion

                #region Resources
                List<ProductionResource> entProductionResources = db.ProductionResources.ToList();
                ProductionResource entProductionResource = new ProductionResource();
                entProductionResource.id = 0;
                entProductionResource.Name = MessageKeys.MsgAll;
                entProductionResources.Insert(0, entProductionResource);
                objLib.fnFillCombo(ref cmbResource, entProductionResources, "Name", "id");
                #endregion

                #region BOM
                List<BillofMaterialHDR> entBOMs = db.BillofMaterialHDRs.ToList();
                BillofMaterialHDR entBOM = new BillofMaterialHDR();
                entBOM.id = 0;
                entBOM.Name = MessageKeys.MsgAll;
                entBOMs.Insert(0, entBOM);
                objLib.fnFillCombo(ref cmbBOM, entBOMs, "Name", "id");
                #endregion

                #region Branch
                List<Branch> mvBranchs = ANIHelper2.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranchs, "Name", "id");
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    lblAnalysisValue.Visible = true;
                    cmbAnalysisValue.Visible = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            try
            {
                sFilterCriteria = "";
                sFilterCriteria = (rbtVoucherwise.Checked) ? (sFilterCriteria + "\n" + rbtVoucherwise.Text) : sFilterCriteria;
                sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + rbtProductwise.Text) : sFilterCriteria;
                sFilterCriteria = (rbtSummary.Checked) ? (sFilterCriteria + "\n" + rbtSummary.Text) : sFilterCriteria;
                sFilterCriteria = (rbtDetail.Checked) ? (sFilterCriteria + "\n" + rbtDetail.Text) : sFilterCriteria;
                if (ucrDatePicker.isTime)
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
                }
                else
                {
                    sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
                }
                if (rbtVoucherwise.Checked)
                {
                    sFilterCriteria = (txtVoucherNumber.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
                    sFilterCriteria = (txtRemarks.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbOrderStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + lblOrderStatus.Text + " = " + cmbOrderStatus.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbDueType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + lblDueType.Text + " = " + cmbDueType.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbAnalysisValue.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysis + " = " + cmbAnalysisValue.Text) : sFilterCriteria;
                    sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
                }
                if (rbtProductwise.Checked)
                {
                    sFilterCriteria = (rbtMainProduct.Checked) ? (sFilterCriteria + "\n" + rbtMainProduct.Text) : sFilterCriteria;
                    sFilterCriteria = (rbtByProduct.Checked) ? (sFilterCriteria + "\n" + rbtByProduct.Text) : sFilterCriteria;
                    sFilterCriteria = (rbtComponents.Checked) ? (sFilterCriteria + "\n" + rbtComponents.Text) : sFilterCriteria;
                    sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
                    sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                    sFilterCriteria = (rbtGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                    sFilterCriteria = (rbtResourceWise.Checked) ? (sFilterCriteria + "\n" + lblResourceName.Text + " = " + cmbResource.Text) : sFilterCriteria;

                    sFilterCriteria = (txtProductName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);
                    sFilterCriteria = (cmbStage.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStage + " = " + cmbStage.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbMachine.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgMachine + " = " + cmbMachine.Text) : sFilterCriteria;
                    sFilterCriteria = (cmbResource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgResource + " = " + cmbResource.Text) : sFilterCriteria;
                }
                sFilterCriteria = (cmbBOM.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBillOfMaterialsName + " = " + cmbBOM.Text) : (sFilterCriteria);
                sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void ProductionOrderReportView_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            VisibilityPropertyBasedonSettings();
            rbtVoucherwise.Checked = true;
            rbtAllProducts.Checked = rbtAll.Checked = true;
            grpProductwise.Enabled = false;
            grpResourcewise.Enabled = false;
            pnlSearchBylist.Visible = pnlSearchBylist1.Visible = false;
            ucrDatePicker.Initialise();
        }
        private void rbtVoucherwise_CheckedChanged(object sender, EventArgs e)
        {
            TabProductionOrderReport.SelectedTab = tabVoucherWise;
            pnlSearchBylist.Visible = pnlSearchBylist1.Visible = false;
            rbtAll.Checked = rbtAllProducts.Checked = true;
        }
        private void rbtProductwiseReport_CheckedChanged(object sender, EventArgs e)
        {
            TabProductionOrderReport.SelectedTab = tabProductwise;
            pnlSearchBylist.Visible = pnlSearchBylist1.Visible = true;
        }
        private void rbtSummary_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtVoucherwise.Checked && rbtSummary.Checked)
            {
                cmbAnalysisValue.Enabled = false;
            }
            if (rbtVoucherwise.Checked && rbtDetail.Checked)
            {
                cmbAnalysisValue.Enabled = true;
            }
        }
        private void rbtAllProducts_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpResourcewise.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = -1;
                cmbResource.SelectedValue = 0;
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
                grpProductwise.Enabled = true;
                grpResourcewise.Enabled = false;
                cmbProductGroup.Enabled = false; txtProductName.Enabled = true;
                cmbProductGroup.SelectedValue = -1; cmbResource.SelectedValue = 0;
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
                grpProductwise.Enabled = true;
                cmbProductGroup.Enabled = true; txtProductName.Enabled = false;
                grpResourcewise.Enabled = false;
                txtProductName.Text = "";
                cmbResource.SelectedValue = 0;
            }
            catch (Exception)
            {
                throw;
            } 
        }
        private void rbtResourceWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpResourcewise.Enabled = true;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = -1;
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
                ItemSearchReportView frm = new ItemSearchReportView(txtProductName.Text + e.KeyChar.ToString());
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

        #region Framework Events
        private bool ProductionOrderReportView_atValidate(object source)
        {
            try
            {
                if (rbtProductwise.Checked == true && txtProductName.Text == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtGroupwise.Checked == true && cmbProductGroup.Text == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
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
        private void ProductionOrderReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtVoucherwise.Checked)
                {
                    string sReportCaption = "";
                    if (rbtSummary.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportSummary.rdlc";
                        sReportCaption = MessageKeys.MsgProductionOrderReportSummary;
                    }
                    if (rbtDetail.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportDetail.rdlc";
                        sReportCaption = MessageKeys.MsgProductionOrderReportDetail;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNumber.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("OrderStatus", cmbOrderStatus.SelectedValue));
                    sqlParameters.Add(new SqlParameter("DueType", cmbDueType.SelectedValue));
                    sqlParameters.Add(new SqlParameter("AnalysisValue", cmbAnalysisValue.Text != "" ? cmbAnalysisValue.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("BOM", cmbBOM.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    SqlHelper2 sqlh = new SqlHelper2();
                    ds = sqlh.ExecuteProcedure("SPPRD_ProductionOrderReportHDR", sqlParameters);
                    ds.Tables[0].TableName = "dsProductionOrderReportHDR";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtProductwiseReport.Checked) 
                {
                    string sReportCaption = "";
                    if (rbtSummary.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportProductWiseSummary.rdlc";
                        sReportCaption = MessageKeys.MsgProductionOrderReportSummary;
                    }
                    if (rbtDetail.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportProductWiseDetail.rdlc";
                        sReportCaption = MessageKeys.MsgProductionOrderReportDetail;
                    }
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text != ""? txtProductName.Tag : 0));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepot.SelectedValue));
                    sqlParameters.Add(new SqlParameter("StageID", cmbStage.SelectedValue));
                    sqlParameters.Add(new SqlParameter("MachineID", cmbMachine.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ResourceID", cmbResource.SelectedValue));
                    sqlParameters.Add(new SqlParameter("AllProduct", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("MainProduct", rbtMainProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ByProduct", rbtByProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Components", rbtComponents.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Resource", rbtResourceWise.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BOM", cmbBOM.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    SqlHelper2 sqlh = new SqlHelper2();
                    ds = sqlh.ExecuteProcedure("SPPRD_ProductionOrderReportProductWise", sqlParameters);
                    ds.Tables[0].TableName = "dsProductionOrderReportProductWise";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void ProductionOrderReportView_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                string sHDRID = e.Parameters["HDRID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper2 sqlh;
                if (e.DataSourceNames[0] == "dsProductionOrderReportDTL")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlh = new SqlHelper2();
                    ds = sqlh.ExecuteProcedure("SPPRD_ProductionOrderReportDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsProductionOrderReportDTL";
                    ReportDataSource rds1 = new ReportDataSource("dsProductionOrderReportDTL", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
                else if (e.DataSourceNames[0] == "dsProductionOrderReportAnalysisDTL")
                {
                    string sAnalysisValue = e.Parameters["AnalysisValue"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));
                    sqlParameters.Add(new SqlParameter("AnalysisValue", sAnalysisValue));
                    sqlh = new SqlHelper2();
                    ds = sqlh.ExecuteProcedure("SPPRD_ProductionOrderReportAnalysisDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsProductionOrderReportAnalysisDTL";
                    ReportDataSource rds1 = new ReportDataSource("dsProductionOrderReportAnalysisDTL", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void ProductionOrderReportView_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    ANIHelper2 aniHelper = new ANIHelper2();
                    aniHelper.DrillDownTransaction(EnContextID.PRD_ProductionOrderView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    //e.Cancel = true;
                    //char[] sep = new char[] { '=' };
                    //var param = link.Query.Split(sep);
                    //string rowid = param[1];
                    //ANIHelper2 aniHelper = new ANIHelper2();
                    //aniHelper.ShowHistory("TB_PRD_BillofMaterialHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void ProductionOrderReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtVoucherwise.Checked)
                {
                    if (rbtSummary.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportSummary.rdlc";
                    }
                    if (rbtDetail.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportDetail.rdlc";
                    }
                }
                if (rbtProductwise.Checked)
                {
                    if (rbtSummary.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportProductWiseSummary.rdlc";
                    }
                    if (rbtDetail.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptProductionOrderReportProductWiseDetail.rdlc";
                    }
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
