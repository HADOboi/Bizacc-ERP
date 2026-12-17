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

namespace atACC.ANI.Reports
{
    public partial class frmSerializedProductReport : atReportFormBase
    {
        #region Constructor
        public frmSerializedProductReport()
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
        List<Branch> mvBranchs;
		Branch mvDepot;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private void PopulateDepo()
        {
            try
            {
                List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot)).ToList();
                //List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot)).ToList();
                mvDepot = new Branch();                
                objLib.fnFillCombo(ref cmbDepot, mvDepots, "Name", "id");
                
            }
            catch (Exception)
            {
                throw;
            }
        }        
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (rbtGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtpAsOnDate.Text;
            
        }
        #endregion

        #region Form Events
        private void frmSerializedProductReport_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopulateDepo();
                grpGroupwise.Enabled = false;
                dtpAsOnDate.Value = DateTime.Now.ToEnd();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProductwise.Checked)
                {
                    grpProductwise.Enabled = true;
                    grpGroupwise.Enabled = false;
                    cmbProductGroup.SelectedValue = -1;
                    txtProductName.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtGroupwise.Checked)
                {
                    grpProductwise.Enabled = false;
                    grpGroupwise.Enabled = true;
                    txtProductName.Text = "";
                    cmbProductGroup.Focus();
                }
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
                if (rbtAll.Checked)
                {
                    grpProductwise.Enabled = false;
                    grpGroupwise.Enabled = false;
                    txtProductName.Text = "";
                    cmbProductGroup.SelectedValue = -1;
                }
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
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID ).Single();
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

        private void frmSerializedProductReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F10)
            {
                if (!GlobalFunctions.blnSerialNumberTracking) { return; }
                SearchSerialNumberView frm = new SearchSerialNumberView("");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    txtProductName.Text = frm.selectedProductName;
                }
            }
        }

        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F10)
            {
                if (!GlobalFunctions.blnSerialNumberTracking) { return; }
                SearchSerialNumberView frm = new SearchSerialNumberView("");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    txtProductName.Text = frm.selectedProductName;
                }
            }
        }
        #endregion

        #region Framework events
        private bool frmSerializedProductReport_atValidate(object source)
        {
            try
            {
                if (rbtProductwise.Checked == true && txtProductName.Text == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtGroupwise.Checked == true && cmbProductGroup.Text == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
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

        private void frmSerializedProductReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSerializedProductReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + MessageKeys.MsgSerializedProductReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgSerializedProductReport + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? 0 : txtProductName.Tag));
                sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text == "" ? 0 : cmbProductGroup.SelectedValue));
                sqlParameters.Add(new SqlParameter("AsOnDate", dtpAsOnDate.Value));
                sqlParameters.Add(new SqlParameter("DepotID", cmbDepot.SelectedValue));
                //sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPSerializedProductReport", sqlParameters);
                ds.Tables[0].TableName = "dsSerializedProductReport";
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

        private void frmSerializedProductReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {

                int sProductID = e.Parameters["ProductID"].Values[0].ToInt32();
                //int sBranchID = e.Parameters["BranchID"].Values[0].ToInt32();
                int sDepotID = e.Parameters["DepotID"].Values[0].ToInt32();
                DateTime sAsOnDate = e.Parameters["AsOnDate"].Values[0].toDateTime();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsSerializedProductReportSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("ProductID", sProductID));
                    //sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    sqlParameters.Add(new SqlParameter("DepotID", sDepotID));
                    sqlParameters.Add(new SqlParameter("AsOnDate", sAsOnDate));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSerializedProductReportSub", sqlParameters);
                    ds.Tables[0].TableName = "dsSerializedProductReportSub";
                    ReportDataSource rds = new ReportDataSource("dsSerializedProductReportSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        #endregion
    }
}
