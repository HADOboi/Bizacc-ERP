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
    public partial class frmAgentCommission : atReportFormBase
    {
        #region Constructor
        public frmAgentCommission()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            //Check for Updation
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        List<Branch> entBranches;
        Branch entBranch;
        List<Agent> entAgents;
        Agent entAgent;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateAgent()
        {
            try
            {
                entAgents = db.Agents.ToList();
                entAgent = new Agent();
                entAgent.id = 0;
                entAgent.Name = MessageKeys.MsgAll;
                entAgents.Insert(0, entAgent);
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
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
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbAgent.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            if (rbtAll.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll;
            }
            if (rbtSales.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgSales;
            }
            if (rbtPurchase.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgPurchase;
            }
            sFilterCriteria = (chkZeroCommission.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgConsiderZeroCommission) : sFilterCriteria;
            
        }
        #endregion

        #region Form Events
        private void frmAgentCommission_Load(object sender, EventArgs e)
        {
            PopulateAgent();
            PopulateBranch();
            ucrDatePicker.Initialise();
        }
        #endregion

        #region FrameWork Events
        private void frmAgentCommission_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAgentCommissionReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAgentCommissionReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgAgentCommissionReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("AgentID", cmbAgent.SelectedValue));
                sqlParameters.Add(new SqlParameter("Branch", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Sales", rbtSales.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SalesReturn", rbtSalesReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Purchase",rbtPurchase.Checked ? 1 :0));
                sqlParameters.Add(new SqlParameter("PurchaseReturn", rbtPurchaseReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("ZeroCommission", chkZeroCommission.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPAgentCommissionReport", sqlParameters);
                ds.Tables[0].TableName = "dsAgentCommissionReport";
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
        private void frmAgentCommission_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                        case "Sales%20Return":
                            SalesReturnHDR SalesReturnHDR = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (SalesReturnHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, SalesReturnHDR.id);
                            }
                            break;
                        case "Purchase%20Invoice":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                            }
                            break;
                        case "Purchase%20Return":
                            PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseReturnHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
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
        private void frmAgentCommission_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAgentCommissionReport.rdlc";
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
