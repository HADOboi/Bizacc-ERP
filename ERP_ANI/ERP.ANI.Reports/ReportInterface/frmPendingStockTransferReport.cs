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
    public partial class frmPendingStockTransferReport : atReportFormBase
    {
        #region Constructor
        public frmPendingStockTransferReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulateVouchers()
        {
            try
            {
                var mvStockTransfer = db.StockTransferHDRs.ToList();
                txtVoucherNo.LoadSuggest(mvStockTransfer, "VoucherNo");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateTransferedBy()
        {
            try
            {
                var Employee = db.Employees.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).Where(x => x.FK_MVEmployeeTypeID == 292).ToList();
                Employee Employe = new Employee();
                Employe.id = 0;
                Employe.Name = MessageKeys.MsgAll;
                Employee.Insert(0, Employe);
                cmbEmployee.DataSource = Employee.ToList();
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "id";
                cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateFromDepot()
        {
            try
            {
                db = atContext.CreateContext();
                List<Branch> mvBranchs = db.Branches.ToList().Where(x => x.FK_BranchType == 295).ToList();
                Branch AllBranch = new Branch();
                AllBranch.id = 0;
                AllBranch.Name = MessageKeys.MsgAll;
                mvBranchs.Insert(0, AllBranch);
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbFromDepot, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateToDepot()
        {
            try
            {
                db = atContext.CreateContext();
                List<Branch> mvBranchs = db.Branches.ToList().Where(x => x.FK_BranchType == 295).ToList();
                Branch AllBranch = new Branch();
                AllBranch.id = 0;
                AllBranch.Name = MessageKeys.MsgAll;
                mvBranchs.Insert(0, AllBranch);
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbToDepot, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmPendingStockTransferReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateVouchers();
                PopulateTransferedBy();
                PopulateFromDepot();
                PopulateToDepot();
                ucrDatePicker.Initialise();
                rbtAll.Checked = true;
                txtVoucherNo.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtVoucherNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtVoucherNo.Checked)
                {
                    txtVoucherNo.Enabled = true;
                    txtVoucherNo.Focus();
                }
                else if (rbtAll.Checked)
                {
                    txtVoucherNo.Enabled = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmPendingStockTransferReport_atValidate(object source)
        {
            try
            {
                if (rbtVoucherNo.Checked == true && txtVoucherNo.Text.Trim() == "")
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgEnterVoucherNumber);
                    return false;
                }
                if (cmbFromDepot.Text.Trim() == cmbToDepot.Text.Trim() && cmbToDepot.Text != MessageKeys.MsgAll)
                {
                    errProvider.SetError(cmbToDepot, MessageKeys.MsgFromDepotAndToDepotMustNotBeSame);
                    return false;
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
        private void frmPendingStockTransferReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingStockTransferReport.rdlc";
                string sReportCaption = MessageKeys.MsgPendingStockTransfer;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text.Trim() != "" ? txtVoucherNo.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("TransferedBy", cmbEmployee.Text != "" ? cmbEmployee.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("FromDepot", cmbFromDepot.SelectedValue));
                sqlParameters.Add(new SqlParameter("ToDepot", cmbToDepot.SelectedValue));
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPendingStockTransferReport", sqlParameters);
                ds.Tables[0].TableName = "dsPendingStockTransferReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = ds;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmPendingStockTransferReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingStockTransferReport.rdlc";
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
