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
    public partial class frmSalesmanCommisssionReport : atReportFormBase
    {
        #region Constructor
        public frmSalesmanCommisssionReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        List<Branch> entBranches;
        Branch entBranch;
        List<Employee> entSalesmans;
        Employee entSalesman;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateSalesman()
        {
            try
            {
                int iUserSalesmanID = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault().FK_EmployeeID ?? 0;
                entSalesmans = db.Employees.Where(x => 
                            x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan &&
                           (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions || x.id == iUserSalesmanID)).ToList();
                if (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions)
                {
                    entSalesman = new Employee();
                    entSalesman.id = 0;
                    entSalesman.Name = MessageKeys.MsgAll;
                    entSalesmans.Insert(0, entSalesman);
                }

                objLib.fnFillCombo(ref cmbSalesman, entSalesmans, "Name", "id");
                if (cmbSalesman.Items.Count == 1) cmbSalesman.SelectedIndex = 0;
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
                entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtAll.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll;
            }
            if (rbtSales.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgSales;
            }
            if (rbtPOS.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgPOS;
            }

            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbSalesman.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesman + " = " + cmbSalesman.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
        }
        #endregion

        #region Form Events
        private void frmSalesmanCommisssionReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateSalesman();
                PopulateBranch();
                ucrDatePicker.Initialise();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
                return;
            }
        }
        #endregion

        #region Framework Events
        private bool frmSalesmanCommisssionReport_atValidate(object source)
        {
            if (cmbSalesman.Items.Count == 0)
            {
                errProvider.SetError(cmbSalesman, "The user is not a salesman, and user does not have the privilege to see other salesman's transactions"); return false;
            }
            return true;
        }
        private void frmSalesmanCommisssionReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesmanCommissionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesmanCommissionReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgSalesmanCommissionReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("SalesmanID", cmbSalesman.SelectedValue));
                sqlParameters.Add(new SqlParameter("Branch", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("Sales", rbtSales.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("POS", rbtPOS.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPSalesmanCommissionReport", sqlParameters);
                ds.Tables[0].TableName = "dsSalesmanCommissionReport";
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
        private void frmSalesmanCommisssionReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities db = atContext.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (transtype)
                    {
                        case "Sales%20Invoice":
                            SalesHDR SalesHDR = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (SalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, SalesHDR.id);
                            }
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalesmanCommisssionReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesmanCommissionReport.rdlc";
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
