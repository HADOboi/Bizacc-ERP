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
namespace atACC.ANI.Reports
{
    public partial class frmCheckListPurchase : atReportFormBase
    {
        #region Constructor
        public frmCheckListPurchase()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariables
        ToolTip tooltip;
        atACCContextEntities db;
        Branch entDepot;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulateBranch()
        {
            try
            {
                List<Branch> entDepots = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).ToList();
                entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref cmbDepotName, entDepots, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateVouchers()
        {
            try
            {
                var mvPurchase = db.PurchaseHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtVoucherNumber.LoadSuggest(mvPurchase, "VoucherNo");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummarised.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }

            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (txtVoucherNumber.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepotName.Text) : (sFilterCriteria);
        }
        #endregion

        #region FormEvents
        private void frmCheckListPurchase_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                PopulateVouchers();
                txtVoucherNumber.Focus();
                ucrDatePicker.Initialise();

                //**ToolTip Section**//
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtVoucherNumber, MessageKeys.MsgEnterVoucherNumber.GetMsg());
                tooltip.SetToolTip(cmbDepotName, MessageKeys.MsgChooseDepot.GetMsg());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmCheckListPurchase_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListPurchaseSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseReportSummary + " " + MessageKeys.MsgChecklist;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgPurchaseReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListPurchaseSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListPurchaseSummary";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (txtVoucherNumber.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
                    }
                    if (cmbDepotName.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" DepotName = '" + cmbDepotName.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsCheckListPurchaseSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListPurchaseDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPurchaseReportDetail + " " + MessageKeys.MsgChecklist;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgPurchaseReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListPurchaseDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListPurchaseDetail";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (txtVoucherNumber.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
                    }
                    if (cmbDepotName.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" DepotName = '" + cmbDepotName.Text + "'And");
                    }
                    if (strCondition.ToString() != string.Empty)
                    {
                        strCondition.Remove(strCondition.ToString().Length - 3, 3);
                    }
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsCheckListPurchaseDetail";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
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
        private void frmCheckListPurchase_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsCheckListPurchaseDetailSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListPurchaseDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListPurchaseDetailSub";
                    ReportDataSource rds = new ReportDataSource("dsCheckListPurchaseDetailSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckListPurchaseDetailAdjustmentSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListPurchaseDetailAdjustmentSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListPurchaseDetailAdjustmentSub";
                    ReportDataSource rds = new ReportDataSource("dsCheckListPurchaseDetailAdjustmentSub", ds.Tables[0]);
                    e.DataSources.Add(rds);

                }
                if (e.DataSourceNames[0] == "dsCheckListPurchaseDetailAnalysisSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListPurchaseDetailAnalysisSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListPurchaseDetailAnalysisSub";
                    ReportDataSource rds1 = new ReportDataSource("dsCheckListPurchaseDetailAnalysisSub", ds.Tables[0]);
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
        private void frmCheckListPurchase_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                }
                else if(link.Authority=="history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListPurchase_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListPurchaseSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListPurchaseDetail.rdlc";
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
