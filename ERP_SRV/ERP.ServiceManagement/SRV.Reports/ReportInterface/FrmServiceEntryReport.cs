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
    public partial class FrmServiceEntryReport : atReportFormBase
    {
        #region Constructor
        public FrmServiceEntryReport()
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
        MasterValue entRepairCondition;
        MasterValue entDamageType;
        ServiceEntry serviceentry;
        string sFilterCriteria;
        int LanguageID;
        #endregion

        #region Populate Events
        private void PopulateFrmServiceEntryReport()
        {
            try
            {
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");

                var entCashorParty = aniHelper.GetCashorPartyEntity(db).Select(x => new { id = x.id, LedgerName = x.LedgerName});
                var entAddLedger = new[] { new { id = 0,LedgerName = MessageKeys.MsgAll}};
                var entAccountLedger =  entAddLedger.Union(entCashorParty).ToList();
                objLib.fnFillCombo(ref cmbCashOrParty, entAccountLedger, "LedgerName", "id");

                var entServiceEntry = db.ServiceEntries.Select(x => new { id = x.id, JobCardNo = x.JobCardNo, CustomerName = x.CustomerName, Mobile = x.MobileNumber, Complaint = x.Complaint }).ToList();
                var entAdd = new[] { new { id = 0, JobCardNo = MessageKeys.MsgAll, CustomerName = MessageKeys.MsgAll, Mobile = "", Complaint = MessageKeys.MsgAll } };
                var mvServiceEntry = entAdd.Union(entServiceEntry).ToList();

                objLib.fnFillCombo(ref cmbJobCard,mvServiceEntry,"JobCardNo", "id");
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
                objLib.fnFillCombo(ref cmbEnteredBy, entServiceMans, "Name", "id");
                objLib.fnFillCombo(ref cmbApprovedBy, entServiceMans, "Name", "id");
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
            if (dtEntryDate.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + dtEntryDate.FromDate + " " + MessageKeys.MsgAnd + " " + dtEntryDate.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + dtEntryDate.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtEntryDate.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbJobCard.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgJobCardNumber + " = " + cmbJobCard.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCashOrParty.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashOrParty + " = " + cmbCashOrParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbCustomer.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + cmbCustomer.Text) : sFilterCriteria;
            sFilterCriteria = (txtPhoneNumber.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtPhoneNumber.Text) : sFilterCriteria;
            sFilterCriteria = (cmbEnteredBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgEnteredBy + " = " + cmbEnteredBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbApprovedBy.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgApprovedBy + " = " + cmbApprovedBy.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (txtProductName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRepairCondition.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgPreRepairCondition + " = " + cmbRepairCondition.Text) : sFilterCriteria;
            sFilterCriteria = (cmbDamageType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDamageType + " = " + cmbDamageType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbComplaint.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgComplaint + " = " + cmbComplaint.Text) : sFilterCriteria;

            sFilterCriteria = (rbtApproved.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + rbtApproved.Text) : sFilterCriteria;
            sFilterCriteria = (rbtDisapproved.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + rbtDisapproved.Text) : sFilterCriteria;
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
        private void FrmCheckListServiceEntryReport_Load(object sender, EventArgs e)
        {
            try
            {
                aniHelper = new ANIHelper();
                db = atContext.CreateContext();
                PopulateFrmServiceEntryReport();
                dtEntryDate.Initialise();
                cmbJobCard.Focus();
                GetDisplayFields();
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
        private bool FrmServiceEntryReport_atValidate(object source)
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
        private void FrmServiceEntryReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                string sReportCaption = "";
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptServiceEntryReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + dtEntryDate.ToDateString + " " + MessageKeys.MsgAnd + " " + dtEntryDate.FromDateString + " " + MessageKeys.MsgBetween + " "  + MessageKeys.MsgServiceEntrySummaryReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgServiceEntrySummaryReport + " " + " " + MessageKeys.MsgBetween + " " + dtEntryDate.FromDateString + " " + MessageKeys.MsgAnd + " " + dtEntryDate.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptServiceEntryReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        sReportCaption = MessageKeys.MsgPeriod + " " + dtEntryDate.ToDateString + " " + MessageKeys.MsgAnd + " " + dtEntryDate.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgServiceEntryDetailedReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        sReportCaption = MessageKeys.MsgServiceEntryDetailedReport + " " + " " + MessageKeys.MsgBetween + " " + dtEntryDate.FromDateString + " " + MessageKeys.MsgAnd + " " + dtEntryDate.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@FromDate", dtEntryDate.FromDate));
                sqlParameters.Add(new SqlParameter("@ToDate", dtEntryDate.ToDate));
                sqlParameters.Add(new SqlParameter("@JobCardNo", cmbJobCard.Text != MessageKeys.MsgAll ? cmbJobCard.Text : ""));
                sqlParameters.Add(new SqlParameter("@CashOrParty", cmbCashOrParty.Text != MessageKeys.MsgAll ? cmbCashOrParty.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@CustomerName", cmbCustomer.Text != MessageKeys.MsgAll ? cmbCustomer.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("@MobileNumber", txtPhoneNumber.Text.Trim()));
                sqlParameters.Add(new SqlParameter("@EnteredBy", cmbEnteredBy.Text != MessageKeys.MsgAll ? cmbEnteredBy.SelectedValue: 0));
                sqlParameters.Add(new SqlParameter("@ApprovedBy", cmbApprovedBy.Text != MessageKeys.MsgAll ? cmbApprovedBy.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@BranchID", cmbBranchName.SelectedValue));
                sqlParameters.Add(new SqlParameter("@ProductID", txtProductName.Text != "" ? txtProductName.Tag : 0));
                sqlParameters.Add(new SqlParameter("@RepairCondition", cmbRepairCondition.Text != MessageKeys.MsgAll ? cmbRepairCondition.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@DamageType", cmbDamageType.Text != MessageKeys.MsgAll ? cmbDamageType.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("@Complaint", cmbComplaint.Text != MessageKeys.MsgAll ? cmbComplaint.Text : ""));
                sqlParameters.Add(new SqlParameter("@Approved", rbtApproved.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("@DisApproved", rbtDisapproved.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPServiceEntryReport", sqlParameters);
                if (rbtDetailed.Checked == true)
                { 
                    ds.Tables[0].TableName = "DataSetServiceEntryReportDetail"; 
                }
                else if (rbtSummarised.Checked == true)
                {
                    ds.Tables[0].TableName = "DataSetServiceEntryReport";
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
        private void FrmServiceEntryReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {

                string sHDRID = e.Parameters["HDRID"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "DataSetServiceEntryReportDetailSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("HDRID", sHDRID));

                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPServiceEntryReportSub", sqlParameters);
                    ds.Tables[0].TableName = "DataSetServiceEntryReportDetailSub";
                    ReportDataSource rds1 = new ReportDataSource("DataSetServiceEntryReportDetailSub", ds.Tables[0]);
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_ServiceEntryView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void FrmServiceEntryReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptServiceEntryReport.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptServiceEntryReportDetailSub.rdlc";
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
