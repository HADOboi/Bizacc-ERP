using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACCFramework.ReportBases;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
namespace atACC.ADM.Masters
{
    public partial class POSReportView : atReportFormBase
    {
        #region Private Variable
        CommonLibClasses objLib;
        List<Employee> entSalesMans;
        int iSalesman = 0;
        int iBranch = 0;
        #endregion

        #region Constructor
        public POSReportView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void POSReportView_Load(object sender, EventArgs e)
        {
            ucReportCriteria.Initialise();
            atACCContextEntities db = atContext.CreateContext();
            LoginUser loginUser = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault();
            if (loginUser.issupervisor == true || loginUser.FK_RoleID == (int)ENUserRole.Administrators
                || loginUser.FK_RoleID == (int)ENUserRole.BuiltinAdmin || loginUser.FK_RoleID == (int)ENUserRole.PowerUsers)
            {
                entSalesMans = db.Employees
               .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
               .ToList()
               .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
                objLib = new CommonLibClasses();
                Employee entSalesman = new Employee();
                entSalesman.id = 0;
                entSalesman.Name = MessageKeys.MsgAll;
                entSalesMans.Insert(0, entSalesman);
                objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
            }
            else
            {
                int entLoginUsrEmp = loginUser.FK_EmployeeID.ToInt32();
                if (db.POSHDRs.Any(x => x.LoginUserID == GlobalFunctions.LoginUserID))
                {
                    entSalesMans = (from emp in db.Employees
                                    join hdr in db.POSHDRs on emp.id equals hdr.FK_SalesmanID
                                    where hdr.LoginUserID == GlobalFunctions.LoginUserID
                                    && (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)emp.LocationID))
                                    select emp).Distinct().ToList();
                    Employee entSalesman = new Employee();
                    entSalesman.id = 0;
                    entSalesman.Name = MessageKeys.MsgAll;
                    entSalesMans.Insert(0, entSalesman);

                }
                else
                {
                    entSalesMans = db.Employees
                   .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                   .ToList()
                   .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan && x.id == entLoginUsrEmp).OrderBy(x => x.Name).ToList();
                }
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbSalesMan, entSalesMans, "Name", "id");
            }
            

            //**Branch*//
            List<Branch> entBranches = ANIHelper.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
        }
        #endregion

        #region Framework Events
        private void POSReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                iSalesman = cmbSalesMan.SelectedValue.ToInt32();//for subreports
                iBranch = cmbBranchName.SelectedValue.ToInt32();//for subreports
                SqlHelper _sqlhelper = new SqlHelper();
                ANIHelper _aniHelper = new ANIHelper();
                DataSet dsMain = new DataSet();
                e.ReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\POSReport.rdlc";
                if(chkSummary.Checked) e.ReportPath = Application.StartupPath + "\\ADM.Masters.Reports\\POSReportSummary.rdlc";
                List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                SqlParameter _paramFromDate = new SqlParameter("DateFrom", ucReportCriteria.FromDate);
                _sqlParameters.Add(_paramFromDate);
                SqlParameter _paramToDate = new SqlParameter("DateTo", ucReportCriteria.ToDate);
                _sqlParameters.Add(_paramToDate);
                SqlParameter _paramSalesMan;
                _paramSalesMan = new SqlParameter("SalesMan", iSalesman);
                _sqlParameters.Add(_paramSalesMan);
                SqlParameter _paramBranch;
                _paramBranch = new SqlParameter("Branch", cmbBranchName.SelectedValue.ToInt32());
                _sqlParameters.Add(_paramBranch);
                dsMain = _sqlhelper.ExecuteProcedure("SP_POSReport", _sqlParameters);
                DataSet dsHdr = new DataSet();
                dsHdr.Tables.Add(dsMain.Tables[0].Copy());
                dsHdr.Tables[0].TableName = "dtCloseCashHDR";
                string sReportCaption = MessageKeys.MsgCloseCash; //MessageKeys.MsgPOSReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("DateFrom", ucReportCriteria.FromDate.ToString()));
                e.reportParameters.Add(new atReportParameter("DateTo", ucReportCriteria.ToDate.ToString()));
                e.blnFromPOS = true;
                e.DataSource = dsHdr;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhilePreviewClick);
                return;
            }
        }
        private void POSReportView_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                DataSet dsSub = new DataSet();
                SqlHelper _sqlhelper = new SqlHelper();
                List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                SqlParameter _paramFromDate = new SqlParameter("FromDate", ucReportCriteria.FromDate);
                _sqlParameters.Add(_paramFromDate);
                SqlParameter _paramToDate = new SqlParameter("ToDate", ucReportCriteria.ToDate);
                _sqlParameters.Add(_paramToDate);

                if (e.DataSourceNames[0] == "dtCashSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 1);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtCashSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCreditSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 2);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCreditSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtCreditSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCardSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 12);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCardSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtCardSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtOnlineBankingSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 13);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtOnlineBankingSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtOnlineBankingSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtEWalletSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 14);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtEWalletSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtEWalletSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtChequeSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 15);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtChequeSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtChequeSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtDDSalesEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 16);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtDDSalesEmployee";
                    ReportDataSource rds = new ReportDataSource("dtDDSalesEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtSalesReturnEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 3);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtSalesReturnEmployee";
                    ReportDataSource rds = new ReportDataSource("dtSalesReturnEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtPurchaseReturnEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 4);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtPurchaseReturnEmployee";
                    ReportDataSource rds = new ReportDataSource("dtPurchaseReturnEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtPurchaseEmployee")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 5);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtPurchaseEmployee";
                    ReportDataSource rds = new ReportDataSource("dtPurchaseEmployee", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtServicePurchase")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 6);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtServicePurchase";
                    ReportDataSource rds = new ReportDataSource("dtServicePurchase", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtServiceSales")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 7);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtServiceSales";
                    ReportDataSource rds = new ReportDataSource("dtServiceSales", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCashReceipt")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 8);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashReceipt";
                    ReportDataSource rds = new ReportDataSource("dtCashReceipt", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtCashPayment")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 9);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtCashPayment";
                    ReportDataSource rds = new ReportDataSource("dtCashPayment", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtBankReceipt")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 10);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtBankReceipt";
                    ReportDataSource rds = new ReportDataSource("dtBankReceipt", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtBankPayment")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 11);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtBankPayment";
                    ReportDataSource rds = new ReportDataSource("dtBankPayment", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtJEDebit")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 17);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtJEDebit";
                    ReportDataSource rds = new ReportDataSource("dtJEDebit", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtJECredit")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 18);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtJECredit";
                    ReportDataSource rds = new ReportDataSource("dtJECredit", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtSalary")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 19);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtSalary";
                    ReportDataSource rds = new ReportDataSource("dtSalary", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtSalarySummary")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 19);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtSalary";
                    ReportDataSource rds = new ReportDataSource("dtSalary", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dtContraVoucher")
                {
                    SqlParameter _paramType = new SqlParameter("Type", 20);
                    _sqlParameters.Add(_paramType);
                    SqlParameter _paramSalesman = new SqlParameter("SalesMan", iSalesman);
                    _sqlParameters.Add(_paramSalesman);
                    SqlParameter _paramBranch = new SqlParameter("Branch", iBranch);
                    _sqlParameters.Add(_paramBranch);
                    dsSub = _sqlhelper.ExecuteProcedure("SP_SalesByPeriod", _sqlParameters);
                    dsSub.Tables[0].TableName = "dtContraVoucher";
                    ReportDataSource rds = new ReportDataSource("dtContraVoucher", dsSub.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileSubReportProcessing);
                return;
            }
        }
        #endregion
    }
}
