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

namespace atACC.ServiceManagement
{
    public partial class FrmCheckListServiceEntryApproval : atReportFormBase
    {
        #region Constructor
        public FrmCheckListServiceEntryApproval()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion Constructor
        #region Private Variables
        ToolTip tooltip;
        atACCContextEntities db;
        #endregion
        #region Populate Events
        private void PopulateCheckListServiceEntryApproval()
        {
            try
            {
                List<ServiceEntry> mvServiceEntry = db.ServiceEntries.ToList();
                txtInvoiceNo.LoadSuggest(mvServiceEntry, "ProductVoucherNo");

                cmbJobCardNo.DataSource = db.ServiceEntries.ToList();
                cmbJobCardNo.DisplayMember = "JobCardNo";
                cmbJobCardNo.ValueMember = "Id";
                cmbJobCardNo.SelectedValue = -1;


                cmbApprovedBy.DataSource = db.Employees.OrderBy(x => x.Name).ToList();
                cmbApprovedBy.DisplayMember = "Name";
                cmbApprovedBy.ValueMember = "id";
                cmbApprovedBy.SelectedIndex = -1;
                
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
                tooltip.SetToolTip(cmbJobCardNo, "Select Job Card No");
                tooltip.SetToolTip(cmbApprovedBy, "Select Approved By");
                tooltip.SetToolTip(txtInvoiceNo, "Enter Invoice No");
                tooltip.SetToolTip(rbtAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
                tooltip.SetToolTip(radJobCardNo, " SearchUsingJobCardNo");
                tooltip.SetToolTip(radInvoiceNo, "SearchUsingInvoiceNo");
                tooltip.SetToolTip(radApprovedBy, "SearchUsingApprovedBy");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion
        #region Form Events
        private void FrmCheckListServiceEntryApproval_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCheckListServiceEntryApproval();
                ShowToolTip();
             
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
                

                cmbApprovedBy.SelectedValue = -1;
                cmbJobCardNo.SelectedValue = -1;
                txtInvoiceNo.Text="";
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radInvoiceNo_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtInvoiceNo.Text = string.Empty;
                txtInvoiceNo.Focus();
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radApprovedBy_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbApprovedBy.SelectedValue = -1;
                cmbApprovedBy.Focus();
                errProvider.Clear();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radJobCardNo_CheckedChanged(object sender, EventArgs e)
        { try
        {
            cmbJobCardNo.SelectedValue = -1;
            cmbJobCardNo.Focus();
            errProvider.Clear();
        }
        catch (Exception)
        {
            throw;
        }

        }
        private void txtInvoiceNo_TextChanged(object sender, EventArgs e)
            {

                try
                {
                    List<ServiceEntry> Sd = db.ServiceEntries.ToList();
                    List<ServiceEntry> SDp = Sd.Where(x => x.ProductVoucherNo == txtInvoiceNo.Text).ToList();
                }
                catch (Exception)
                {
                    throw;
                }
            }
        private void FrmCheckListServiceEntryApproval_Activated(object sender, EventArgs e)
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
        private bool FrmCheckListServiceEntryApproval_atValidate(object source)
        {
            try
            {
                if (radJobCardNo.Checked == true && cmbJobCardNo.Text == "" && cmbJobCardNo.Text == "")
                {
                    errProvider.SetError(cmbJobCardNo, MessageKeys.MsgAtleastOneSearchCriteriaMustBeSpecified); return false;
                }

                if (radApprovedBy.Checked == true && cmbApprovedBy.Text == "")
                {
                    errProvider.SetError(cmbApprovedBy, "Approved By"); return false;
                }
                if (radInvoiceNo.Checked == true && txtInvoiceNo.Text == "")
                {
                    errProvider.SetError(txtInvoiceNo, "Invoice No"); return false;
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
        private void FrmCheckListServiceEntryApproval_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\SRV.Reports\\rptCheckListServiceEntryApproval.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgService + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgChecklistReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgChecklistReport + " " + MessageKeys.MsgOf + " " + "Service Entry Approval";
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();

                sqlParameters.Add(new SqlParameter("@JobCardNo", cmbJobCardNo.Text != "" ? cmbJobCardNo.SelectedValue : ""));
                sqlParameters.Add(new SqlParameter("@ApprovedBy", cmbApprovedBy.Text != "" ? cmbApprovedBy.SelectedValue : ""));
                sqlParameters.Add(new SqlParameter("@InvoiceNo", txtInvoiceNo.Text.Trim()));
                sqlParameters.Add(new SqlParameter("@All", rbtAll.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SpCheckListServiceEntryApproval", sqlParameters);
                ds.Tables[0].TableName = "DataSetCheckListServiceApproval";
                e.DataSource = ds;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        //private void frmCheckListServiceDepartment_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        //{
        //    try
        //    {
        //        Uri link = new Uri(e.Hyperlink);
        //        if (link.Authority == "ataccplus")
        //        {
        //            e.Cancel = true;
        //            char[] sep = new char[] { '=' };
        //            var param = link.Query.Split(sep);
        //            string rowid = param[1]; 
        //            ANIHelper aniHelper = new ANIHelper();
        //            aniHelper.DrillDownTransaction(EnContextID.ANI_Bank, rowid.ToInt32());
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ExceptionManager.Publish(ex);
        //        atMessageBox.Show(ex, ENOperation.HyperLinkClick);
        //        return;
        //    }
        //}
        private void FrmCheckListServiceEntryApproval_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ServiceManagement.SRV.Reports\\rptCheckListServiceEntryApproval.rdlc";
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
