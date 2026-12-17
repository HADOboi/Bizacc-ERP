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
namespace atACC.ANI.Reports
{
    public partial class PartyClassificationReport : atReportFormBase
    {
        #region Constructor
        public PartyClassificationReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            anihelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        ANIHelper anihelper;
        List<AccountLedger> entdebtors;
        List<AccountGroup> accountGroups;
        List<MasterValue> entAgeingPeriodTypes;
        List<Branch> entBranch;
        CommonLibClasses objLib;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void initEntities()
        {
            entdebtors = anihelper.GetAccountLedgers((int)ENAccountGroups.Debtors);
            accountGroups = anihelper.GetAccountGroups((int)ENAccountGroups.Debtors);
            entAgeingPeriodTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.AgeingPeriodTypes)
                .Where(x=>x.id==(int)ENMVAgeingPeriodTypes.Days).ToList();    
        }
        private void PopulateCombos()
        {
            objLib.fnFillCombo(ref cmbGroup, accountGroups, "GroupName", "id");
        }
        private void PopulateBranch()
        {
            entBranch = ANIHelper.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranch, "Name", "id");
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgGroupName + " = " + cmbGroup.Text;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + cmbBranch.Text;
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
        }
        #endregion

        #region Form Events
        private void PartyClassificationReport_Load(object sender, EventArgs e)
        {
            initEntities();
            PopulateCombos();
            PopulateBranch();
            ucrDatePicker.Initialise();
        }
        
        #endregion

        #region Framework Events
        private bool PartyClassificationReport_atValidate(object source)
        {

            if (cmbGroup.SelectedValue == null)
            {
                errProvider.SetError(cmbGroup, MessageKeys.MsgGroupMustBeSelected);
                return false;
            }
            
            return true;
        }
        private void PartyClassificationReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            FilterCriteria();
            int iGroupID = cmbGroup.SelectedValue.ToString().ToInt32();

            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyClassification.rdlc";

            List<atReportParameter> entParameters = new List<atReportParameter>();
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + "Customer Classification Report";
                entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            }
            else
            {
                string sReportCaption = "Customer Classification Report" + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                entParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            }

            entParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
            e.reportParameters=entParameters;
            DataSet ds = new DataSet();
            
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
            sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
            sqlParameters.Add(new SqlParameter("groupID", iGroupID));
            sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue.ToString2().ToInt32()));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("spPartyClassification", sqlParameters);
            ds.Tables[0].TableName = "dsPartyClassification";
            if (ds.Tables[0].Rows.Count > 0)
            {
                e.DataSource = ds;
            }
        }
        private void PartyClassificationReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            
        }
        private void PartyClassificationReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            
        }
        private void PartyClassificationReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyClassification.rdlc";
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
