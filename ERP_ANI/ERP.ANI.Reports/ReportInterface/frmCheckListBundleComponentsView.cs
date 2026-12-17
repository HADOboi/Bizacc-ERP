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
    public partial class frmCheckListBundleComponentsView : atReportFormBase
    {
        #region Constructor
        public frmCheckListBundleComponentsView()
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
        
           
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (rbtGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            
        }
        #endregion

        #region Form Events
        private void BundleComponentsView_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                grpGroupwise.Enabled = false;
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

        private void BundleComponentsView_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {
            
        }
        #endregion

        #region Framework events
        private bool BundleComponentsView_atValidate(object source)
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

        private void BundleComponentsView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListBundleComponents.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = "Bundle Components";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = "Bundle Components";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? 0 : txtProductName.Tag));
                sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text == "" ? 0 : cmbProductGroup.SelectedValue));

                //sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListBundleComponents", sqlParameters);
                ds.Tables[0].TableName = "dsCheckListBundleComponents";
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

        #endregion

        private void frmCheckListBundleComponentsView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptCheckListBundleComponents.rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
    }
}
