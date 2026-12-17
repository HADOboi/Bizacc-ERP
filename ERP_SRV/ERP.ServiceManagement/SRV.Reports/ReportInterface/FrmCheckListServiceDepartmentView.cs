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

namespace atACC.ServiceManagement
{
    public partial class FrmCheckListServiceDepartmentView : atReportFormBase
    { 
        #region Constructor
        public FrmCheckListServiceDepartmentView()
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
        private void PopulateCheckListServiceDepartmentView()
        {
            try
            {
             // List<ServiceEntry> mvServiceEntry = db.ServiceEntries.ToList();
                List<ServiceDepartment> mvServiceDm = db.ServiceDepartments.ToList();
               
                cmbJobCard.DataSource = db.ServiceEntries.ToList();
                cmbJobCard.DisplayMember = "JobCardNo";
                cmbJobCard.ValueMember = "Id";
                cmbJobCard.SelectedValue = -1;

                #region Customer
                var Company = db.ServiceEntries.GroupBy(x => x.CustomerName).Select(y => y.FirstOrDefault()).Where(x => x.CustomerName != "").ToList();
                cmbCustomer.DataSource = Company.ToList();
                cmbCustomer.DisplayMember = "CustomerName";
                cmbCustomer.ValueMember = "FK_CashorParty";
                cmbCustomer.SelectedIndex = -1;
                #endregion
             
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
                tooltip.SetToolTip(cmbJobCard,MessageKeys.MsgEnterJobCardNumber);
                tooltip.SetToolTip(cmbCustomer,MessageKeys.MsgSelectCustomer);
                tooltip.SetToolTip(txtProductName,MessageKeys.MsgEnterProductName);
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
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
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgChecklist;
            sFilterCriteria = radJobCardNo.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgJobCardNumber + " = " + cmbJobCard.Text : sFilterCriteria;
            sFilterCriteria = radCustomer.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgCustomerName + " = " + cmbCustomer.Text : sFilterCriteria;
            sFilterCriteria = radProduct.Checked ? sFilterCriteria + "\n" + MessageKeys.MsgProductName + " = " + txtProductName.Text : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void FrmCheckListServiceDepartmentView_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCheckListServiceDepartmentView();
                ShowToolTip();
                cmbJobCard.Focus();
                rbtAll_CheckedChanged(sender, e);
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
               cmbJobCard.SelectedValue = -1;
                cmbCustomer.SelectedValue = -1;
                txtProductName.Text = "";
                errProvider.Clear();
                cmbJobCard.Enabled = cmbCustomer.Enabled = txtProductName.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radJobCardNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbCustomer.SelectedValue = -1;
                txtProductName.Text="";
                cmbJobCard.Focus();
                errProvider.Clear();
                cmbJobCard.Enabled = true;
                cmbCustomer.Enabled = txtProductName.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radCustomer_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbJobCard.SelectedValue = -1;
                txtProductName.Text="";
                cmbCustomer.Focus();
                errProvider.Clear();
                cmbCustomer.Enabled = true;
                cmbJobCard.Enabled =  txtProductName.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbJobCard.SelectedValue = -1;
                cmbCustomer.SelectedValue = -1;
                txtProductName.Focus();
                errProvider.Clear();
                txtProductName.Enabled = true;
                cmbJobCard.Enabled = cmbCustomer.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FrmCheckListServiceDepartmentView_Activated(object sender, EventArgs e)
        {
            try
            {
                radJobCardNo.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool FrmCheckListServiceDepartmentView_atValidate(object source)
        {
            try
            {
                if (radJobCardNo.Checked == true && cmbJobCard.Text == "" && cmbJobCard.Text == "")
                {
                    errProvider.SetError(cmbJobCard, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
                }

                if (radCustomer.Checked == true && cmbCustomer.Text == "" && cmbCustomer.Text == "")
                {
                    errProvider.SetError(cmbCustomer,MessageKeys.MsgCustomerMustBeSelected); return false;
                }
                if (radProduct.Checked == true && txtProductName.Text == ""&&txtProductName.Text=="")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false;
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
        private void FrmCheckListServiceDepartmentView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceDepartmentView.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgServiceDepartment + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgServiceDepartment;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("@JobCardNo", cmbJobCard.Text));
                sqlParameters.Add(new SqlParameter("@CustomerName", cmbCustomer.Text ));
                sqlParameters.Add(new SqlParameter("@Product", txtProductName.Text != "" ? txtProductName.Tag : 0));
                sqlParameters.Add(new SqlParameter("@All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPCheckListServiceDepartmentsView", sqlParameters);
                ds.Tables[0].TableName = "DataSetCheckListServiceDepartmentView";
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
        private void FrmCheckListServiceDepartmentView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    aniHelper.DrillDownTransaction(EnContextID.SVS_FrmServiceDepartmentView, rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void FrmCheckListServiceDepartmentView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptCheckListServiceDepartmentView.rdlc";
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
