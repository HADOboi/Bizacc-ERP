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
    public partial class frmCheckListDebitNote : atReportFormBase
    {
        #region Constructor
        public frmCheckListDebitNote()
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
        private void PopulateVouchers()
        {
            try
            {
                var mvDebitNote = db.DebitNoteHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtVoucherNumber.LoadSuggest(mvDebitNote, "VoucherNo");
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
            
        }
        #endregion

        #region Form Events
        private void frmCheckListDebitNote_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateVouchers();
                txtVoucherNumber.Focus();
                ucrDatePicker.Initialise();

                //**ToolTip Section**//
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtVoucherNumber, MessageKeys.MsgEnterVoucherNumber);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Freamework Events
        private void frmCheckListDebitNote_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListDebitNoteSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDebitNote + " " + MessageKeys.MsgChecklist;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgDebitNote + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListDebitNoteSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListDebitNoteSummary";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (txtVoucherNumber.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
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
                        dt.TableName = "dsCheckListDebitNoteSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListDebitNoteDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDebitNote + " " + MessageKeys.MsgChecklist;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgDebitNote + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListDebitNoteDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListDebitNoteDetail";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (txtVoucherNumber.Text.Trim() != string.Empty)
                    {
                        strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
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
                        dt.TableName = "dsCheckListDebitNoteDetail";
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
        private void frmCheckListDebitNote_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsCheckListDebitNoteDetailSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListDebitNoteDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListDebitNoteDetailSub";
                    ReportDataSource rds = new ReportDataSource("dsCheckListDebitNoteDetailSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckListDebitNoteDetailAnalysisSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPCheckListDebitNoteDetailAnalysisSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckListDebitNoteDetailAnalysisSub";
                    ReportDataSource rds1 = new ReportDataSource("dsCheckListDebitNoteDetailAnalysisSub", ds.Tables[0]);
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
        private void frmCheckListDebitNote_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_DebitNoteView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_DebitNoteHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListDebitNote_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListDebitNoteSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListDebitNoteDetail.rdlc";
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
