using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using atACCFramework.Common;
using System.Data.SqlClient;
using System.Data.Entity;
using atACC.CommonMessages;

//****Created by Dinesh****

namespace atACC.ADM.Reports
{
    public partial class frmCheckListBranch : atReportFormBase
    {
        #region constructor
        public frmCheckListBranch()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                List<MasterValue> mvBranchTypes = db.MasterValues.ToList().Where(x => x.FK_MasterTypeID == 18).ToList();
                cmbBtype.DataSource = mvBranchTypes;
                cmbBtype.DisplayMember = "Name";
                cmbBtype.ValueMember = "id";
                List<Branch> mvBranches = db.Branches.ToList();
                txtCode.LoadSuggest(mvBranches, "Code");
                txtName.LoadSuggest(mvBranches, "Name");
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
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode.GetMsg());
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterBranchName.GetMsg());
                tooltip.SetToolTip(cmbBtype, MessageKeys.MsgChooseBranchType.GetMsg());
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgChecklist;
            sFilterCriteria = radBranchWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgBranchName + " = " + txtName.Text : sFilterCriteria;
            sFilterCriteria = radTypeWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgBranchType + " = " + cmbBtype.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListBranch_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                ShowToolTip();
                txtCode.Focus();
                GrpTypeWise.Enabled = false;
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
                txtName.Text = string.Empty;
                txtCode.Text = string.Empty;
                cmbBtype.Text = string.Empty;
                txtCode.Focus();
                GrpBranchWise.Enabled = false;
                GrpTypeWise.Enabled = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Branch> brn = db.Branches.ToList();
                List<Branch> brh = brn.Where(x => x.Code == txtCode.Text).ToList();
                List<Branch> brtype = db.Branches.Where(x => x.FK_BranchType == 295 || x.FK_Under == GlobalFunctions.LoginLocationID).ToList();
                List<Branch> brtype1 = brtype.Where(x => x.Code == txtCode.Text).ToList();
                if (brh.Count > 0)
                {
                    txtName.Text = brh.Select(x => x.Name).Single();
                    //txtName.Enabled = false;
                }
                else
                {
                    txtName.Enabled = true;
                }
                if (brtype.Count > 0)
                {
                    cmbBtype.SelectedValue = brtype1.Select(x => x.FK_BranchType).SingleOrDefault();
                    //cmbBtype.Enabled = false;
                }
                else
                {
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Branch> brn = db.Branches.ToList();
                List<Branch> brh = brn.Where(x => x.Name == txtName.Text).ToList();
                if (brh.Count > 0)
                {
                    txtCode.Text = brh.Select(x => x.Code).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radBranchWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpBranchWise.Enabled = true;
                GrpTypeWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radTypeWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpTypeWise.Enabled = true;
                GrpBranchWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmCheckListBranch_Activated(object sender, EventArgs e)
        {
            try
            {
                radBranchWise.Checked = true;
                GrpTypeWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListBranch_atValidate(object source)
        {
            try
            {
                if (radBranchWise.Checked == true && txtCode.Text == "" && txtName.Text == "")
                {
                    errProvider.SetError(radBranchWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
                }
                if (radTypeWise.Checked == true && cmbBtype.SelectedValue == null)
                {
                    errProvider.SetError(cmbBtype, MessageKeys.MsgBranchTypeMustBeChoosen); return false;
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
        private void frmCheckListBranch_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBranch.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgBranch + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBranch;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlparameters = new List<SqlParameter>();
                sqlparameters.Add(new SqlParameter("BranchName", txtName.Text));
                sqlparameters.Add(new SqlParameter("BranchType", cmbBtype.Text));
                sqlparameters.Add(new SqlParameter("Code", txtCode.Text));
                sqlparameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                sqlparameters.Add(new SqlParameter("TypeOnly", radTypeWise.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBranch", sqlparameters);
                ds.Tables[0].TableName = "dsCheckListBranch";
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
        private void frmCheckListBranch_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Branch, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListBranch_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBranch.rdlc";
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
