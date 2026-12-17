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
    public partial class frmCheckListBakReceipt : atReportFormBase
    {
        #region Constructor
        public frmCheckListBakReceipt()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        Branch mvBranch;
        List<Branch> mvBranchs;
        CommonLibClasses objLib = new CommonLibClasses();
        #endregion

        #region Populate Events
        private void PopualteBranch()
        {
            List<Branch> mvBranchs = db.Branches.ToList();
            mvBranch = new Branch();
            mvBranch.id = 0;
            mvBranch.Code = "0";
            mvBranch.Name = "All";
            mvBranchs.Insert(0, mvBranch);
            objLib = new CommonLibClasses();
            objLib.fnFillCombo(ref cmbBranch, mvBranchs, "Name", "id");
        }
        private void PopulateVouchers()
        {
            List<BankVoucherHDR> mvCashReceipt = db.BankVoucherHDRs.Where(x => x.FK_MVMode == (int)ENMVMTVoucherMode.Receipt).ToList();
            txtVoucherNumber.LoadSuggest(mvCashReceipt, "VoucherNo");
        }
        #endregion

        #region Form Events
        private void frmCheckListBakReceipt_Load(object sender, EventArgs e)
        {
            PopualteBranch();
            PopulateVouchers();
            txtVoucherNumber.Focus();

            //**ToolTip Section**//
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtVoucherNumber, MessageKeys.MsgEnterVoucherNumber);
            tooltip.SetToolTip(cmbBranch, MessageKeys.MsgChooseDepot);
            tooltip.SetToolTip(dtTransFrm, MessageKeys.MsgChooseFromDate);
            tooltip.SetToolTip(dtTransTo, MessageKeys.MsgChooseToDate);
        }
        #endregion

        #region Framework Events
        private void frmCheckListBakReceipt_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            if (rbtSummarised.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListBankReceiptSummary.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", dtTransFrm.Value.ToString("yyyy-MM-dd")));
                sqlParameters.Add(new SqlParameter("TransactionTo", dtTransTo.Value.ToString("yyyy-MM-dd")));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBankReceiptSummary", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBankReceiptSummary";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (txtVoucherNumber.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
                }
                if (cmbBranch.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Branch = '" + cmbBranch.Text + "'And");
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
                    dt.TableName = "dsCheckListBankReceiptSummary";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
                else
                {
                    MessageBox.Show(MessageKeys.MsgRecordNotFound);
                }
            }

            else if (rbtDetailed.Checked == true)
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListBankReceiptDetail.rdlc";
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", dtTransFrm.Value.ToString("yyyy-MM-dd")));
                sqlParameters.Add(new SqlParameter("TransactionTo", dtTransTo.Value.ToString("yyyy-MM-dd")));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBankReceiptDetail", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBankReceiptDetail";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (txtVoucherNumber.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" VoucherNo = '" + txtVoucherNumber.Text + "'And");
                }
                if (cmbBranch.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" BranchName = '" + cmbBranch.Text + "'And");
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
                    dt.TableName = "dsCheckListBankReceiptDetail";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
                else
                {
                    MessageBox.Show(MessageKeys.MsgRecordNotFound);
                }
            }
        }

        private void frmCheckListBakReceipt_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters;
            SqlHelper sqlh;
            if (e.DataSourceNames[0] == "dsCheckListBankReceiptDetailSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBankReceiptDetailSub", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBankReceiptDetailSub";
                ReportDataSource rds = new ReportDataSource("dsCheckListBankReceiptDetailSub", ds.Tables[0]);
                e.DataSources.Add(rds);
            }
            if (e.DataSourceNames[0] == "dsCheckListBankReceiptDetailAnalysisSub")
            {
                sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBankReceiptDetailAnalysisSub", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBankReceiptDetailAnalysisSub";
                ReportDataSource rds1 = new ReportDataSource("dsCheckListBankReceiptDetailAnalysisSub", ds.Tables[0]);
                e.DataSources.Add(rds1);
            }
        }

        private void frmCheckListBakReceipt_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {

            }
        }
        #endregion
    }
}
