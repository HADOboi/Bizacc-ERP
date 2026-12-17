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

//****Created by Dinesh****
namespace atACC.ADM.Reports
{
    public partial class frmCheckListManufacturer : atReportFormBase
    {
        #region Constructor
        public frmCheckListManufacturer()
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
        private void PopualteManufacturer()
        {
            try
            {
                List<Manufacturer> mvManufacturers = db.Manufacturers.ToList();
                txtCode.LoadSuggest(mvManufacturers, "Code");
                txtManfName.LoadSuggest(mvManufacturers, "Name");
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
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtManfName, MessageKeys.MsgEnterManufacturer);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(rbtManufacturerWise, MessageKeys.MsgEnableToSearchUsingNameOrCode);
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
            sFilterCriteria = rbtManufacturerWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgManufacturer + " = " + txtManfName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListManufacturer_Load(object sender, EventArgs e)
        {
            try
            {
                PopualteManufacturer();
                ShowToolTip();
                rbtManufacturerWise.Checked = true;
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
                List<Manufacturer> man = db.Manufacturers.ToList();
                List<Manufacturer> manu = man.Where(x => x.Code == txtCode.Text).ToList();
                if (manu.Count > 0)
                {
                    txtManfName.Text = manu.Select(x => x.Name).Single();
                }
                else
                {
                    txtManfName.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtManfName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Manufacturer> man = db.Manufacturers.ToList();
                List<Manufacturer> manu = man.Where(x => x.Name == txtManfName.Text).ToList();
                if (manu.Count > 0)
                {
                    txtCode.Text = manu.Select(x => x.Code).Single();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtManufacturerWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlMain.Enabled = true;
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
                pnlMain.Enabled = false;
                ClearTextBox();
                errProvider.Clear();
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckListManufacturer_atValidate(object source)
        {
            try
            {
                if (rbtManufacturerWise.Checked == true && txtCode.Text == "" && txtManfName.Text == "")
                {
                    errProvider.SetError(rbtManufacturerWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListManufacturer_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListManufacturer.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgManufacturer + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgManufacturer;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlparameters = new List<SqlParameter>();
                sqlparameters.Add(new SqlParameter("Code", txtCode.Text));
                sqlparameters.Add(new SqlParameter("Manufacturer", txtManfName.Text));
                sqlparameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListManufacturer", sqlparameters);
                ds.Tables[0].TableName = "dsCheckListManufacturer";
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
        private void frmCheckListManufacturer_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Manufacturer, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListManufacturer_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListManufacturer.rdlc";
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