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
    public partial class frmCheckListSupplierView : atReportFormBase
    {
        #region Constructor
        public frmCheckListSupplierView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib;
        ToolTip tooltip;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateSuppliers()
        {
            try
            {
                List<Supplier> mvSuppliers = db.Suppliers.ToList();
                txtCode.LoadSuggest(mvSuppliers, "Code");
                txtName.LoadSuggest(mvSuppliers, "Name");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCreditorsGroup()
        {
            try
            {
                List<AccountGroup> m_ParentGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Creditors);
                objLib.fnFillCombo(ref cmbParentGroup, m_ParentGroups, "GroupName", "id");
                cmbParentGroup.SelectedIndex = -1;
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
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterSupplierName);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(radSupplierWise, MessageKeys.MsgEnableToSearchUsingNameOrCode);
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
            sFilterCriteria = radSupplierWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgSupplierName + " = " + txtName.Text : sFilterCriteria;
            sFilterCriteria = rbtGroupUnder.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + cmbParentGroup.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListSupplierView_Activated(object sender, EventArgs e)
        {
            try
            {
                txtCode.Focus();
                radSupplierWise.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmCheckListSupplierView_Load(object sender, EventArgs e)
        {
            try
            {
                objLib = new CommonLibClasses();
                aniHelper = new ANIHelper();
                PopulateSuppliers();
                PopulateCreditorsGroup();
                ShowToolTip();
                txtCode.Focus();
                grpGroupUnder.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radSupplierWise_CheckedChanged(object sender, EventArgs e)
        {
            if (radSupplierWise.Checked)
            {
                grpGroupUnder.Enabled = false;
                grpSupplierwise.Enabled = true;
                cmbParentGroup.SelectedIndex = -1;
                txtCode.Focus();
            }
        }
        private void rbtGroupUnder_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtGroupUnder.Checked)
            {
                grpSupplierwise.Enabled = false;
                grpGroupUnder.Enabled = true;
                cmbParentGroup.Focus();
                txtCode.Text = string.Empty;
                txtName.Text = string.Empty;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtAll.Checked)
                {
                    txtCode.Text = string.Empty;
                    txtName.Text = string.Empty;
                    cmbParentGroup.SelectedIndex = -1;
                    grpSupplierwise.Enabled = grpGroupUnder.Enabled = false;
                    errProvider.Clear();
                }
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
                List<Supplier> mSupplier = db.Suppliers.ToList();
                List<Supplier> mSuppliers = mSupplier.Where(x => x.Code == txtCode.Text).ToList();
                if (mSuppliers.Count > 0)
                {
                    txtName.Text = mSuppliers.Select(x => x.Name).Single();
                    txtName.Enabled = false;
                }
                else
                {
                    txtName.Enabled = true;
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
                List<Supplier> mSupplier = db.Suppliers.ToList();
                List<Supplier> mSuppliers = mSupplier.Where(x => x.Name == txtName.Text).ToList();
                if (mSuppliers.Count > 0)
                {
                    txtCode.Text = mSuppliers.Select(x => x.Code).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListSupplierView_atValidate(object source)
        {
            try
            {
                if (radSupplierWise.Checked == true && txtCode.Text == "" && txtName.Text == "")
                {
                    errProvider.SetError(radSupplierWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListSupplierView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListSupplier.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgSupplier + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgSupplier;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("SupplierCode", txtCode.Text));
                sqlParameters.Add(new SqlParameter("SupplierName", txtName.Text));
                sqlParameters.Add(new SqlParameter("Group", rbtGroupUnder.Checked ? cmbParentGroup.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListSupplier", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListSupplier";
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
        private void frmCheckListSupplierView_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Supplier, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListSupplierView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListSupplier.rdlc";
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
