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
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.HTL.ORM;
using atACC.HTL.UI;
namespace atACC.HTL.Reports
{
    public partial class frmContactBookReport : atReportFormBase
    {
        #region Constructor
        public frmContactBookReport()
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCHotelEntities dbh;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void PopulateValues()
        {
            try
            {
                var Category = dbh.ContactBooks.GroupBy(x => x.Category).Select(y => y.FirstOrDefault()).Where(x => x.Category != "").OrderBy(x => x.Category).ToList();
                cmbCategory.DataSource = Category;
                cmbCategory.DisplayMember = "Category";
                cmbCategory.ValueMember = "id";

                List<ContactBook> entContactBooks = dbh.ContactBooks.ToList();
                txtName.LoadSuggest(entContactBooks, "Name");
                txtReferenceName.LoadSuggest(entContactBooks, "ReferenceName"); 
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(txtReferenceName, MessageKeys.MsgEnterReferenceName);
                tooltip.SetToolTip(cmbCategory, MessageKeys.MsgCategory);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmContactBookReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateValues();
                ShowToolTip();
                cmbCategory.SelectedIndex = -1;
                txtName.Text = txtReferenceName.Text = string.Empty;
                grpCategory.Enabled = grpName.Enabled = false;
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
                cmbCategory.SelectedIndex = -1;
                txtName.Text = txtReferenceName.Text = string.Empty;
                grpCategory.Enabled = grpName.Enabled = false;
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtName_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpName.Enabled = true;
                grpCategory.Enabled = false;
                cmbCategory.SelectedIndex = -1;
                txtName.Focus();
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCategory_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtName.Text = txtReferenceName.Text = string.Empty;
                grpName.Enabled = false;
                grpCategory.Enabled = true;
                cmbCategory.Focus();
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmContactBookReport_atValidate(object source)
        {
            try
            {
                if (rbtName.Checked == true && (txtName.Text == string.Empty || txtReferenceName.Text == string.Empty))
                {
                    errProvider.SetError(txtName, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified);
                    txtName.Focus();
                    return false;
                }
                if (rbtCategory.Checked == true && cmbCategory.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbCategory, MessageKeys.MsgCategoryMustBeChosen);
                    cmbCategory.Focus();
                    return false;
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
        private void frmContactBookReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptContactBookReport.rdlc";
                string sReportCaption = MessageKeys.MsgContactBookReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();

                sqlParameters.Add(new SqlParameter("Name", txtName.Text));
                sqlParameters.Add(new SqlParameter("ReferenceName", txtReferenceName.Text));
                sqlParameters.Add(new SqlParameter("Category", cmbCategory.Text));
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPHTLContactBookReport", sqlParameters);
                ds.Tables[0].TableName = "dsContactBookReport";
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
        private void frmContactBookReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptContactBookReport.rdlc";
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
