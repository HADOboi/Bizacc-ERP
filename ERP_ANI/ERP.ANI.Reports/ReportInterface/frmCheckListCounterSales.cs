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
    public partial class frmCheckListCounterSales : atReportFormBase
    {
        #region Constructor
        public frmCheckListCounterSales()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        Branch entDepot;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopualteBranch()
        {
            List<Branch> entDepots = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).ToList();
            entDepot = new Branch();
            entDepot.id = 0;
            entDepot.Code = "0";
            entDepot.Name = MessageKeys.MsgAll;
            entDepots.Insert(0, entDepot);
            objLib.fnFillCombo(ref cmbDepotName, entDepots, "Name", "id");
        }
        private void PopulateVouchers()
        {
            var mvCounterSales = db.CounterSalesHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
            txtVoucherNumber.LoadSuggest(mvCounterSales, "VoucherNo");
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
        private void frmCheckListCounterSales_Load(object sender, EventArgs e)
        {
            PopualteBranch();
            PopulateVouchers();
            txtVoucherNumber.Focus();
            ucrDatePicker.Initialise();

            //**ToolTip Section**//
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtVoucherNumber, MessageKeys.MsgEnterVoucherNumber);
            tooltip.SetToolTip(cmbDepotName, MessageKeys.MsgChooseDepot);
        }
        #endregion

        #region Framework Events
        private void frmCheckListCounterSales_atPreviewClick(object source, PreviewClickEventArgs e)
        {
			try
			{
                FilterCriteria();
				if(rbtSummarised.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListCounterSalesSummary.rdlc";
					if(GlobalFunctions.LanguageCulture == "ar-QA")
					{
						string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCounterSales + " " + MessageKeys.MsgChecklist;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
					else
					{
						string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgCounterSales + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
					DataSet ds = new DataSet();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
					SqlHelper sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("SPCheckListCounterSalesSummary", sqlParameters);
					ds.Tables[0].TableName = "dsCheckListCounterSalesSummary";
					StringBuilder strCondition = new StringBuilder();
					//**CommonSearchingItems**//
					if(txtVoucherNumber.Text.Trim() != string.Empty)
					{
						strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
					}
					if(cmbDepotName.Text.Trim() != MessageKeys.MsgAll)
					{
						strCondition.Append(" DepotName = '" + cmbDepotName.Text + "'And");
					}
					if(strCondition.ToString() != string.Empty)
					{
						strCondition.Remove(strCondition.ToString().Length - 3, 3);
					}
					DataSet dsNew = new DataSet();
					DataTable dt = new DataTable();
					DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
					if(rows.Length > 0)
					{
						dt = rows.CopyToDataTable();
						dt.TableName = "dsCheckListCounterSalesSummary";
						dsNew.Tables.Add(dt);
						e.DataSource = dsNew;
					}
					else
					{
						atMessageBox.Show(MessageKeys.MsgRecordNotFound);
					}
				}
				else if(rbtDetailed.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListCounterSalesDetail.rdlc";
					if(GlobalFunctions.LanguageCulture == "ar-QA")
					{
						string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCounterSales + " " + MessageKeys.MsgChecklist;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
					else
					{
						string sReportCaption = MessageKeys.MsgChecklist + " " + MessageKeys.MsgCounterSales + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
					DataSet ds = new DataSet();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
					SqlHelper sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("SPCheckListCounterSalesDetail", sqlParameters);
					ds.Tables[0].TableName = "dsCheckListCounterSalesDetail";
					StringBuilder strCondition = new StringBuilder();
					//**CommonSearchingItems**//
					if(txtVoucherNumber.Text.Trim() != string.Empty)
					{
						strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
					}
					if(cmbDepotName.Text.Trim() != MessageKeys.MsgAll)
					{
						strCondition.Append(" DepotName = '" + cmbDepotName.Text + "'And");
					}
					if(strCondition.ToString() != string.Empty)
					{
						strCondition.Remove(strCondition.ToString().Length - 3, 3);
					}
					DataSet dsNew = new DataSet();
					DataTable dt = new DataTable();
					DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
					if(rows.Length > 0)
					{
						dt = rows.CopyToDataTable();
						dt.TableName = "dsCheckListCounterSalesDetail";
						dsNew.Tables.Add(dt);
						e.DataSource = dsNew;
					}
					else
					{
						atMessageBox.Show(MessageKeys.MsgRecordNotFound);
					}
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Preview);
				return;
			}
        }
        private void frmCheckListCounterSales_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
			try
			{
				string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
				DataSet ds = new DataSet();
				List<SqlParameter> sqlParameters;
				SqlHelper sqlh;
				if(e.DataSourceNames[0] == "dsCheckListCounterSalesDetailSub")
				{
					sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
					sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("SPCheckListCounterSalesDetailSub", sqlParameters);
					ds.Tables[0].TableName = "dsCheckListCounterSalesDetailSub";
					ReportDataSource rds = new ReportDataSource("dsCheckListCounterSalesDetailSub", ds.Tables[0]);
					e.DataSources.Add(rds);
				}
				if(e.DataSourceNames[0] == "dsCheckListCounterSalesDetailAdjustmentSub")
				{
					sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
					sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("SPCheckListCounterSalesDetailAdjustmentSub", sqlParameters);
					ds.Tables[0].TableName = "dsCheckListCounterSalesDetailAdjustmentSub";
					ReportDataSource rds = new ReportDataSource("dsCheckListCounterSalesDetailAdjustmentSub", ds.Tables[0]);
					e.DataSources.Add(rds);

				}
				if(e.DataSourceNames[0] == "dsCheckListCounterSalesDetailAnalysisSub")
				{
					sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
					sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("SPCheckListCounterSalesDetailAnalysisSub", sqlParameters);
					ds.Tables[0].TableName = "dsCheckListCounterSalesDetailAnalysisSub";
					ReportDataSource rds1 = new ReportDataSource("dsCheckListCounterSalesDetailAnalysisSub", ds.Tables[0]);
					e.DataSources.Add(rds1);
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.SubReportProcess);
				return;
			}
        }
        private void frmCheckListCounterSales_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_CounterSalesHDR_Log", rowid.ToInt32());
                }
            }
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.HyperLinkClick);
				return;
			}
        }
        private void frmCheckListCounterSales_atDesignClick(object source, DesignClickEventArgs e)
        {
			try
			{
				if(rbtSummarised.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListCounterSalesSummary.rdlc";
				}
				else if(rbtDetailed.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListCounterSalesDetail.rdlc";
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.DesignClick);
				return;
			}
        }
        #endregion

    }
}
