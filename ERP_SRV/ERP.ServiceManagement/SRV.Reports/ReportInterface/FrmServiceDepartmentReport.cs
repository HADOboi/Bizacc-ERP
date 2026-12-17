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
    public partial class FrmServiceDepartmentReport : atReportFormBase
    { 
        #region Constructor
        public FrmServiceDepartmentReport()
        {
            InitializeComponent();
              db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entBranch;
        Branch entDepot;
        List<AccountLedger> entCashorParty;
        List<Employee> entServiceMans;
        List<ServiceEntry> entServiceEntrys;
        List<MasterValue> entRepairConditions;
        List<MasterValue> entDamageTypes;
        List<MasterValue> entStatuses;
        List<ServiceDepartment> entServiceDepartments;
        ServiceDepartment entServiceDepartment;
        MasterValue entRepairCondition;
        MasterValue entDamageType;
        MasterValue entStatus;
        string sFilterCriteria;
        int LanguageID;
        #endregion

        #region Populate Events
        private void PopulateFrmServiceDepartmentReport()
        {
            try
            {
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");

                var entCashorParty = aniHelper.GetCashorPartyEntity(db).Select(x => new { id = x.id, LedgerName = x.LedgerName });
                var entAddLedger = new[] { new { id = 0, LedgerName = MessageKeys.MsgAll } };
                var entAccountLedger = entAddLedger.Union(entCashorParty).ToList();
                objLib.fnFillCombo(ref cmbCashOrParty, entAccountLedger, "LedgerName", "id");

                var entServiceEntry = db.ServiceEntries.Select(x => new { id = x.id, JobCardNo = x.JobCardNo, CustomerName = x.CustomerName, Mobile = x.MobileNumber, Complaint = x.Complaint }).ToList();
                var entAdd = new[] { new { id = 0, JobCardNo = MessageKeys.MsgAll, CustomerName = MessageKeys.MsgAll, Mobile = "", Complaint = MessageKeys.MsgAll } };
                var mvServiceEntry = entAdd.Union(entServiceEntry).ToList();

                objLib.fnFillCombo(ref cmbJobCard, mvServiceEntry, "JobCardNo", "id");
                objLib.fnFillCombo(ref cmbCustomer, mvServiceEntry, "CustomerName", "id");
                txtPhoneNumber.LoadSuggest(mvServiceEntry, "Mobile");
                objLib.fnFillCombo(ref cmbComplaint, mvServiceEntry.GroupBy(X => X.Complaint).Select(y => y.FirstOrDefault()).Where(X => X.Complaint != "").ToList(), "Complaint", "id");

                entRepairConditions = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.PreRepairCondition).OrderBy(x => x.Name).ToList();
                entRepairCondition = new MasterValue();
                entRepairCondition.id = 0;
                entRepairCondition.Description = MessageKeys.MsgAll;
                entRepairConditions.Insert(0, entRepairCondition);
                objLib.fnFillCombo(ref cmbRepairCondition, entRepairConditions, "Description", "id");

                entDamageTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.DamageType).OrderBy(x => x.Name).ToList();
                entDamageType = new MasterValue();
                entDamageType.id = 0;
                entDamageType.Description = MessageKeys.MsgAll;
                entDamageTypes.Insert(0, entDamageType);
                objLib.fnFillCombo(ref cmbDamageType, entDamageTypes, "Description", "id");

                entServiceMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
                Employee entServiceman = new Employee();
                entServiceman.id = 0;
                entServiceman.Name = MessageKeys.MsgAll;
                entServiceMans.Insert(0, entServiceman);
                objLib.fnFillCombo(ref cmbServiceman, entServiceMans, "Name", "id");

                entServiceDepartments = db.ServiceDepartments.OrderBy(x => x.DepartmentName).ToList();
                entServiceDepartment = new ServiceDepartment();
                entServiceDepartment.id = 0;
                entServiceDepartment.DepartmentName = MessageKeys.MsgAll;
                entServiceDepartments.Insert(0, entServiceDepartment);
                objLib.fnFillCombo(ref cmbDepartment, entServiceDepartments, "DepartmentName", "id");

                entStatuses = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.ServiceStatus
                && x.id != (int)ENMVServiceStatus.ServiceEntry
                ).OrderBy(x => x.Name).ToList();
                entStatus = new MasterValue();
                entStatus.id = 0;
                entStatus.Description = MessageKeys.MsgAll;
                entStatuses.Insert(0, entStatus);
                objLib.fnFillCombo(ref cmbStatus, entStatuses, "Description", "id");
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
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgDetail;
            }
            sFilterCriteria = (cmbJobCard.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgJobCardNumber + " = " + cmbJobCard.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCashOrParty.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashOrParty + " = " + cmbCashOrParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCustomer.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + cmbCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtPhoneNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtPhoneNumber.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDepartment.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepartmentName + " = " + cmbDepartment.Text) : sFilterCriteria;
            sFilterCriteria = (cmbServiceman.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceMan + " = " + cmbServiceman.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (txtProductName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRepairCondition.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPreRepairCondition + " = " + cmbRepairCondition.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDamageType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDamageType + " = " + cmbDamageType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbComplaint.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgComplaint + " = " + cmbComplaint.Text) : sFilterCriteria;
        }
        private void SetLanguageID()
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                LanguageID = 2;
            }
            else
            {
                LanguageID = 1;
            }
        }
        private void GetDisplayFields()
        {
            SetLanguageID();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LanguageID", LanguageID));
            SqlHelper sqlHelper = new SqlHelper();
            DataSet dsUnits = sqlHelper.ExecuteProcedure("SPSelectServiceCaption", sqlParameters);
            if (dsUnits.Tables.Count == 0) return;
            DataTable dt = dsUnits.Tables[0];
            List<string> entDisplay = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    lblComplaint.Text = item["Complaint"].ToString2();
                }
                else
                {
                    lblComplaint.Text = item["Complaint"].ToString2() + " :";
                }
            }
        }
        #endregion

        #region Form Events
        private void FrmServiceDepartmentReport_Load(object sender, EventArgs e)
        {
            try
            {
                aniHelper = new ANIHelper();
                db = atContext.CreateContext();
                PopulateFrmServiceDepartmentReport();
                ShowToolTip();
                cmbJobCard.Focus();
                GetDisplayFields();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radDepartment_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbServiceman.SelectedValue = -1;
                cmbJobCard.SelectedValue = -1;
                cmbCustomer.SelectedValue = -1;
                cmbDepartment.Focus();
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radJobCardNo_CheckedChanged(object sender, EventArgs e)
        {
            cmbCustomer.SelectedValue = -1;
            cmbServiceman.SelectedValue = -1;
            cmbDepartment.SelectedValue = -1;
            cmbJobCard.Focus();
            errProvider.Clear();
        }
        private void radCustomer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbServiceman.SelectedValue = -1;
                cmbJobCard.SelectedValue = -1;
                cmbDepartment.SelectedValue = -1;
                cmbCustomer.Focus();
                errProvider.Clear();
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
              
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radSalesMan_CheckedChanged(object sender, EventArgs e)
        {

            try
            {
                cmbServiceman.Focus();
                cmbJobCard.SelectedValue = -1;
                cmbCustomer.SelectedValue = -1;
                cmbDepartment.SelectedValue = -1;
                errProvider.Clear();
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

        #region Framework Events
        private bool FrmServiceDepartmentReport_atValidate(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void FrmServiceDepartmentReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptServiceDepartmentReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgServiceDepartmentSummaryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgServiceDepartmentSummaryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }

                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptServiceDepartmentReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgServiceDepartmentDetailedReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgServiceDepartmentDetailedReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@JobCardNo", cmbJobCard.Text != MessageKeys.MsgAll ? cmbJobCard.Text : ""));
                sqlParameters.Add(new SqlParameter("@CashOrParty", cmbCashOrParty.Text != MessageKeys.MsgAll ? cmbCashOrParty.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@CustomerName", cmbCustomer.Text != MessageKeys.MsgAll ? cmbCustomer.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("@MobileNumber", txtPhoneNumber.Text.Trim()));
                sqlParameters.Add(new SqlParameter("@Department",  cmbDepartment.Text != MessageKeys.MsgAll ? cmbDepartment.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@Serviceman", cmbServiceman.Text != MessageKeys.MsgAll ? cmbServiceman.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@Status", cmbStatus.Text != MessageKeys.MsgAll ? cmbStatus.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@BranchID", cmbBranchName.SelectedValue));
                sqlParameters.Add(new SqlParameter("@ProductID", txtProductName.Text != "" ? txtProductName.Tag : 0));
                sqlParameters.Add(new SqlParameter("@RepairCondition", cmbRepairCondition.Text != MessageKeys.MsgAll ? cmbRepairCondition.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@DamageType", cmbDamageType.Text != MessageKeys.MsgAll ? cmbDamageType.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@Complaint", cmbComplaint.Text != MessageKeys.MsgAll ? cmbComplaint.Text : ""));
                SqlHelper sqlh = new SqlHelper();
                if (rbtSummarised.Checked == true)
                {
                    ds = sqlh.ExecuteProcedure("SPServiceDepartmentReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "DataSetServiceDepartmentReport";
                }
                else if (rbtDetailed.Checked == true)
                {
                    ds = sqlh.ExecuteProcedure("SPServiceDepartmentReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "DataSetServiceDepartmentReportDetail";
                }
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_FrmServiceDepartmentView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalesReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                string sDepDetailsId = e.Parameters["HDRID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsDepartmentReportServiceSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sDepDetailsId));

                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceDepartmentReportServiceSub", sqlParameters);
                    ds.Tables[0].TableName = "dsDepartmentReportServiceSub";
                    ReportDataSource rds1 = new ReportDataSource("dsDepartmentReportServiceSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
                if (e.DataSourceNames[0] == "DataSetServiceDepartmentReportSalesSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sDepDetailsId));

                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceDepartmentReportSalesSub", sqlParameters);
                    ds.Tables[0].TableName = "DataSetServiceDepartmentReportSalesSub";
                    ReportDataSource rds1 = new ReportDataSource("DataSetServiceDepartmentReportSalesSub", ds.Tables[0]);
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
        private void FrmCheckListServiceDepartmentView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                { e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptServiceDepartmentReport.rdlc"; }
                else if (rbtDetailed.Checked == true)
                { e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptServiceDepartmentReportDetail.rdlc"; }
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
