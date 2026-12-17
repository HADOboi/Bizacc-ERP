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
    public partial class frmCheckListSlab : atReportFormBase
    {
        #region Constructor
        public frmCheckListSlab()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        ToolTip tooltip;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateSlabs()
        {
            try
            {
                List<Slab> nSlab = db.Slabs.ToList();
                txtName.LoadSuggest(nSlab, "Name");
                txtValue.LoadSuggest(nSlab, "Value");
                List<MasterValue> entMasterValue = db.MasterValues.ToList();
                var valuetype = entMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterType.MTValueType).ToList();
                txtValueType.LoadSuggest(valuetype, "Name");
                var SlabType = entMasterValue.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSlabType).ToList();
                txtSlabType.LoadSuggest(SlabType, "Name");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ClearTextBox()
        {
            try
            {
                foreach (Control c in pnlMain.Controls)
                {
                    if (c is TextBoxExt)
                    {
                        TextBoxExt textbox = c as TextBoxExt;
                        if (textbox != null)
                        {
                            textbox.Text = "";
                        }
                    }
                }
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName.GetMsg());
                tooltip.SetToolTip(txtValue, MessageKeys.MsgValue.GetMsg());
                tooltip.SetToolTip(txtSlabType, MessageKeys.MsgChooseSlabType.GetMsg());
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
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
            sFilterCriteria = radSlabWise.Checked && txtName.Text != "" ? sFilterCriteria + "\n" + MessageKeys.MsgSlab + " = " + txtName.Text : sFilterCriteria;
            sFilterCriteria = radSlabWise.Checked && txtValue.Text != "" ? sFilterCriteria + "\n" + MessageKeys.MsgValue + " = " + txtValue.Text : sFilterCriteria;
            sFilterCriteria = radSlabWise.Checked && txtValueType.Text != "" ? sFilterCriteria + "\n" + MessageKeys.MsgValueType + " = " + txtValueType.Text : sFilterCriteria;
            sFilterCriteria = radSlabWise.Checked && txtSlabType.Text != "" ? sFilterCriteria + "\n" + MessageKeys.MsgSlabType + " = " + txtSlabType.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListSlab_Load(object sender, EventArgs e)
        {
            try
            {
                radSlabWise.Checked = true;
                ShowToolTip();
                PopulateSlabs();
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
                if (rbtAll.Checked == true)
                {
                    pnlMain.Enabled = false;
                    ClearTextBox();
                    errProvider.Clear();
                }
                else
                {
                    pnlMain.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListSlab_atValidate(object source)
        {
            try
            {
                if (txtName.Text == "" && txtValue.Text == "" && txtValueType.Text == "" && txtSlabType.Text == "" && radSlabWise.Checked == true)
                {
                    errProvider.SetError(radSlabWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListSlab_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListSlab.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgSlab + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgSlab;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Name", txtName.Text));
                sqlParameters.Add(new SqlParameter("Value", txtValue.Text.Trim() != "" ? txtValue.Text : (object)DBNull.Value));
                sqlParameters.Add(new SqlParameter("ValueType", txtValueType.Text));
                sqlParameters.Add(new SqlParameter("SlabType", txtSlabType.Text));
                sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListSlab", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListSlab";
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
        private void frmCheckListSlab_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Slab, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListSlab_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListSlab.rdlc";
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
 