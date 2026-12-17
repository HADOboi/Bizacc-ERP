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
namespace atACC.ADM.Reports
{
	public partial class frmCheckListProduct : atReportFormBase
	{
        #region Constructor
        public frmCheckListProduct()
		{
			InitializeComponent();
            db = atContext.CreateContext();
		}
        #endregion

        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        List<ProductGroup> m_ProductGroups;
        ProductGroup m_ProductGroup;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                m_ProductGroups = db.ProductGroups.ToList();
                m_ProductGroup = new ProductGroup();
                m_ProductGroup.id = 0;
                m_ProductGroup.Code = "0";
                m_ProductGroup.Name = MessageKeys.MsgAll;
                m_ProductGroups.Insert(0, m_ProductGroup);
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbProductGroup, m_ProductGroups, "Name", "id");
                cmbProductGroup.SelectedValue = 0;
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
                tooltip.SetToolTip(txtProductName, MessageKeys.MsgEnterProductName);
                tooltip.SetToolTip(cmbProductGroup, MessageKeys.MsgChooseProductGroup);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(radProductWise, MessageKeys.MsgEnableToSearchUsingNameOrCode);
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
            sFilterCriteria = radProductWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text : sFilterCriteria;
            sFilterCriteria = radGroupWise.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckListProduct_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                ShowToolTip();
                radProductWise.Checked = true;
                GrpGroupWise.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProductWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpProductWise.Enabled = true;
                GrpGroupWise.Enabled = false;
                cmbProductGroup.SelectedValue = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGroupWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                GrpProductWise.Enabled = false;
                GrpGroupWise.Enabled = true;
                txtProductName.Text = "";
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
                txtProductName.Enabled = !rbtAll.Checked;
                cmbProductGroup.Enabled = !rbtAll.Checked;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = 0;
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
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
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
        #endregion

        #region Framework Events
        private bool frmCheckListProduct_atValidate(object source)
        {
            try
            {
                if (radProductWise.Checked == true && txtProductName.Text == "")
                {
                    errProvider.SetError(radProductWise, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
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
        private void frmCheckListProduct_atPreviewClick(object source, PreviewClickEventArgs e)
		{
			try
			{
                FilterCriteria();
                e.ReportPath=Application.StartupPath + "\\ADM.Reports\\rptCheckListProduct.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgProduct + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgProduct;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListProduct", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListProduct";
                StringBuilder strCondition = new StringBuilder();
                if (txtProductName.Text.Trim() != string.Empty)
                {
                    strCondition.Append(" ProductName = '" + txtProductName.Text + "'And");
                }
                if (cmbProductGroup.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" ProductGroup = '" + cmbProductGroup.Text + "'And");
                }
                if (strCondition.ToString() != string.Empty)
                {
                    strCondition.Remove(strCondition.ToString().Length - 3, 3);
                }
                DataSet dsNew = new DataSet();
                DataTable dt = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                if (rows.Length > 0)
                {
                    dt = rows.CopyToDataTable();
                    dt.TableName = "dsCheckListProduct";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
			}
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
		}
        private void frmCheckListProduct_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Product, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmCheckListProduct_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListProduct.rdlc";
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
