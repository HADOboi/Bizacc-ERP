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
    public partial class CheckListBatchView : atReportFormBase
    {
        #region Constructor
        public CheckListBatchView()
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
        List<ProductBatch> m_ProductBatches;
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
                objLib.fnFillCombo(ref cmbGroupName, m_ProductGroups, "Name", "id");
                cmbGroupName.SelectedValue = 0;
                m_ProductBatches = db.ProductBatches.ToList();
                txtBatchName.LoadSuggest(m_ProductBatches, "BatchName");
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
                tooltip.SetToolTip(txtBatchName, MessageKeys.MsgEnterBatchName);
                tooltip.SetToolTip(txtProductName, MessageKeys.MsgEnterProductName);
                tooltip.SetToolTip(cmbGroupName, MessageKeys.MsgChoose + " " + MessageKeys.MsgGroupName);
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
            sFilterCriteria = rbtBatch.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgBatchName + " = " + txtBatchName.Text : sFilterCriteria;
            sFilterCriteria = rbtProduct.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text : sFilterCriteria;
            sFilterCriteria = rbtGroup.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgGroupName + " = " + cmbGroupName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void CheckListBatchView_Load(object sender, EventArgs e)
        {
            try
            {
                rbtBatch.Checked = true;
                grpBatch.Enabled = true;
                grpProduct.Enabled = false;
                grpGroup.Enabled = false;
                PopulateCommonSearchingValues();
                ShowToolTip();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtBatch_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtBatch.Checked == true)
                {
                    grpBatch.Enabled = true;
                    grpProduct.Enabled = false;
                    grpGroup.Enabled = false;
                    txtProductName.Clear();
                    cmbGroupName.SelectedValue = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtProduct.Checked == true)
                {
                    grpProduct.Enabled = true;
                    grpBatch.Enabled = false;
                    grpGroup.Enabled = false;
                    txtBatchName.Clear();
                    cmbGroupName.SelectedValue = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtGroup.Checked == true)
                {
                    grpGroup.Enabled = true;
                    grpProduct.Enabled = false;
                    grpBatch.Enabled = false;
                    txtBatchName.Clear();
                    txtProductName.Clear();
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
                if (rbtAll.Checked == true)
                {
                    grpBatch.Enabled = false;
                    grpProduct.Enabled = false;
                    grpGroup.Enabled = false;
                    txtBatchName.Clear();
                    txtProductName.Clear();
                    cmbGroupName.SelectedValue = 0;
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
        private bool CheckListBatchView_atValidate(object source)
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    errProvider.RightToLeft = true;
                }
                if (txtBatchName.Text.Trim() == "" && rbtBatch.Checked == true)
                {
                    errProvider.SetError(txtBatchName, MessageKeys.MsgEnterBatchName); return false;
                }
                if (txtProductName.Text.Trim() == "" && rbtProduct.Checked == true)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgEnterProductName); return false;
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
        private void CheckListBatchView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBatch.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgBatch + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBatch;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Batch", txtBatchName.Text.Trim()));
                sqlParameters.Add(new SqlParameter("Product", txtProductName.Text.Trim()));
                sqlParameters.Add(new SqlParameter("Group", cmbGroupName.Text == MessageKeys.MsgAll ? "" : cmbGroupName.Text));
                //sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBatch", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBatch";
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
        private void CheckListBatchView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.ANI_Batch, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void CheckListBatchView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListBatch.rdlc";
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
