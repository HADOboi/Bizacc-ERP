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
namespace atACC.ADM.Reports
{
    public partial class DebtorsDueReportView : atReportFormBase
    {
        #region Private Methods
        atACCContextEntities db;
        List<Branch> entBranches;
        ANIHelper anihelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public DebtorsDueReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Populate Events
        private void fnPopulateBranches()
        {
            entBranches = ANIHelper.GetLoginBranches();
            cmbBranch.DataSource = entBranches;
            cmbBranch.DisplayMember = "Name";
            cmbBranch.ValueMember = "id";
        }
        private void fnPopulateGroup()
        {
            List<AccountGroup> entAccountGroups = anihelper.GetAccountGroups((int)ENAccountGroups.Debtors).ToList();
            entAccountGroups.Insert(0, new AccountGroup() { id = 0, GroupName = MessageKeys.MsgAll });
            cmbGroup.DataSource = entAccountGroups;
            cmbGroup.DisplayMember = "GroupName";
            cmbGroup.ValueMember = "id";
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = radDue.Checked ? sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDueDays : sFilterCriteria;
            sFilterCriteria = radOverDue.Checked ? sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgOverDue : sFilterCriteria;
            if (ucReportCriteria.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
            }
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + cmbBranch.Text;
            sFilterCriteria = chkIgnoreZeroDueDays.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgApplyIgnoreZeroDueDays : sFilterCriteria;
            sFilterCriteria = chkDeliveryDateBased.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgBasedOnDeliveryDate : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void DebtorsDueReportView_Load(object sender, EventArgs e)
        {
            fnPopulateBranches();
            fnPopulateGroup();
        }
        #endregion

        #region Framework Events
        private bool DebtorsDueReportView_atValidate(object source)
        {
            if (cmbBranch.SelectedValue == null)
            {
                errProvider.SetError(cmbBranch, MessageKeys.MsgBranchMustBeSelected);
                return false;
            }
            return true;
        }
        private void DebtorsDueReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptDebtorsDueReport.rdlc";
            string sReportCaption;
            if (radDue.Checked)
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = ucReportCriteria.ToDateString + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDebtorsDueReport;
                }
                else 
                {
                    sReportCaption = MessageKeys.MsgDebtorsDueReport + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDateString + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDateString;
                }
            }
            else
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    sReportCaption = ucReportCriteria.ToDateString + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDateString + " " + MessageKeys.MsgDebtorsOverDueReportBetween;
                }
                else 
                {
                    sReportCaption = MessageKeys.MsgDebtorsOverDueReportBetween + " "+ ucReportCriteria.FromDateString + " "+ MessageKeys.MsgAnd + " " + ucReportCriteria.ToDateString;
                }
            }
            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID",cmbBranch.SelectedValue.ToInt32()));
            sqlParameters.Add(new SqlParameter("FromDate",ucReportCriteria.FromDate));
            sqlParameters.Add(new SqlParameter("ToDate", ucReportCriteria.ToDate));
            sqlParameters.Add(new SqlParameter("Type", radDue.Checked?0:1)); // 0-Due 1-OverDue
            sqlParameters.Add(new SqlParameter("IgnoreZero",chkIgnoreZeroDueDays.Checked?1:0));
			sqlParameters.Add(new SqlParameter("DeliveryDate", chkDeliveryDateBased .Checked ? 1 : 0));
            sqlParameters.Add(new SqlParameter("GroupID", cmbGroup.SelectedValue.ToInt32()));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("sp_RptDebtorsDueReport", sqlParameters);
            ds.Tables[0].TableName = "dtRptDebtorsDueReport";
            if (ds.Tables[0].Rows.Count > 0)
            {
                e.DataSource = ds;
            }
        }
        private void DebtorsDueReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptDebtorsDueReport.rdlc";
        }
        #endregion
    }
}
