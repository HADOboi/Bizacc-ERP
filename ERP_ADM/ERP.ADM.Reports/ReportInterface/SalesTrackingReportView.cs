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
    public partial class SalesTrackingReportView : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities db;
        List<Party> entParties;
        List<Branch> entdepoBranches;
        ANIHelper aniHelper;
        #endregion

        #region Constructor
        public SalesTrackingReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper=new ANIHelper();
            PopulateCombos();
        }
        #endregion

        #region Populate Events
        private void PopulateCombos()
        {
            entParties = new List<Party>();
            entParties = db.Parties
               .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
               .OrderBy(x => x.Name).ToList();
            cmbCashorParty.DataSource = entParties;
            cmbCashorParty.DisplayMember = "Name";
            cmbCashorParty.ValueMember = "id";
            int ibranchtype = (int)ENMVBranchType.Depot;
            entdepoBranches = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                        .Where(x => x.FK_BranchType == ibranchtype && (x.Status == true)).OrderBy(x => x.Name).ToList();
            
            cmbDepo.DataSource = entdepoBranches;
            cmbDepo.DisplayMember = "Name";
            cmbDepo.ValueMember = "id";
        }
        #endregion

        #region Form Events
        private void chkallcashparty_CheckedChanged(object sender, EventArgs e)
        {
            cmbCashorParty.Enabled = !chkallcashparty.Checked;
        }
        private void chkalldepo_CheckedChanged(object sender, EventArgs e)
        {
            cmbDepo.Enabled = !chkalldepo.Checked;
        }
        #endregion

        #region Framework Events
        private bool SalesTrackingReportView_atValidate(object source)
        {
            if (!chkallcashparty.Checked && cmbCashorParty.SelectedValue == null)
            {
                errProvider.SetError(cmbCashorParty, MessageKeys.MsgCashorPartyMustBeSelected);
                cmbCashorParty.Focus();
                return false;
            }
            if (!chkalldepo.Checked && cmbDepo.SelectedValue == null)
            {
                errProvider.SetError(cmbDepo, "Depo must be selected!");
                cmbDepo.Focus();
                return false;
            }
            return true;
        }
        private void SalesTrackingReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            string sReportCaption = "Sales Tracking Report between " + ucrDatePicker.FromDate.ToShortDateString() + " and " + ucrDatePicker.ToDate.ToShortDateString();
            int iCashorParty = 0;
            if (!chkallcashparty.Checked)
            {
               iCashorParty=cmbCashorParty.SelectedValue == null ? 0 : cmbCashorParty.SelectedValue.ToString().ToInt32();
            }
            int iDepo = 0;
            if (!chkalldepo.Checked)
            {
              iDepo=cmbDepo.SelectedValue == null ? 0 : cmbDepo.SelectedValue.ToString().ToInt32();
            }
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptTrackingReportSales.rdlc";

            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
            e.reportParameters.Add(new atReportParameter("FilterCriteria", ""));
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
            sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
            sqlParameters.Add(new SqlParameter("InvoiceType", radAll.Checked?0:(radCash.Checked?1:2)));
            sqlParameters.Add(new SqlParameter("CashOrParty", iCashorParty));
            sqlParameters.Add(new SqlParameter("JobCardNo", txtjobcardNo.Text.Trim()));
            sqlParameters.Add(new SqlParameter("CustomerName", txtcustomerName.Text.Trim()));
            sqlParameters.Add(new SqlParameter("Depo", iDepo));
            SqlHelper sqlh = new SqlHelper();
           
            ds = sqlh.ExecuteProcedure("spSalesTrackingReport2", sqlParameters);
            ds.Tables[0].TableName = "dtSalesTracking";
            if (ds.Tables[0].Rows.Count > 0)
            {
                e.DataSource = ds;
            }
        }
        #endregion
    }
}
