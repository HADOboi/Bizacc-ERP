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
using atACC.HTL.UI;
using atACCFramework.UserControls;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.HTL.ORM;

namespace atACC.HTL.Reports
{
    public partial class frmDailyCollectionReport : atReportFormBase
    {
        #region Constructor
        public frmDailyCollectionReport()
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCHotelEntities dbh;
        ANIHelper aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucReportCriteria.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
            }
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text;
            sFilterCriteria = (cmbEmployee.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmployee + " = " + cmbEmployee.Text) : sFilterCriteria;
        }
        private void PopulateCombos()
        {
            #region Branch Popup
            var entBranches = ANIHelper.GetLoginBranches();
            cmbBranch.DataSource = entBranches;
            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "id";
            #endregion

            #region Employee
            List<Employee> entEmployees = dbh.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Receptionist).ToList();
            Employee entEmployee = new Employee();
            entEmployee.id = 0;
            entEmployee.Code = "0";
            entEmployee.Name = MessageKeys.MsgAll;
            entEmployees.Insert(0, entEmployee);
            objLib.fnFillCombo(ref cmbEmployee, entEmployees, "Name", "id");
            #endregion
        }
        #endregion

        #region Form Events
        private void frmDailyCollectionReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCombos();
                ucReportCriteria.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framwework Events
        private void frmDailyCollectionReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptDailyCollectionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDailyCollectionReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgDailyCollectionReport + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() +" "+ MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucReportCriteria.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucReportCriteria.ToDate));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("EmployeeID", cmbEmployee.SelectedValue));
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPHTL_DailyCollectionReport", sqlParameters);
                DataSet dsHdr = new DataSet();
                dsHdr.Tables.Add(ds.Tables[0].Copy());
                dsHdr.Tables[0].TableName = "dsDailyCollectionReport";
                if (ds.Tables[0].Rows.Count > 0)
                {
                    e.DataSource = dsHdr;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void frmDailyCollectionReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptDailyCollectionReportReport.rdlc";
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
