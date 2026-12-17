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
using atACCFramework.UserControls;
using atACC.CRM.ORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;
using atACC.CRM.Masters;
using atACC.CRM.UI;

namespace atACC.CRM.Reports
{
    public partial class frmWarrantyHistory : atReportFormBase
    {
        #region Private Variables
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper3 aniHelper;
        string sFilterCriteria;
        #endregion

        #region Constructor
        public frmWarrantyHistory()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            aniHelper = new ANIHelper3();
        }
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            #region Branch
            List<Branch> entBranches = ANIHelper3.GetLoginBranches();
            objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            #endregion

            #region Product Group
            List<ProductGroup> entProductGroups = dbCRM.ProductGroups.ToList();
            ProductGroup entProductGroup = new ProductGroup();
            entProductGroup.id = 0;
            entProductGroup.Name = MessageKeys.MsgAll;
            entProductGroups.Add(entProductGroup);
            cmbProductGroup.DataSource = entProductGroups.OrderBy(x => x.id).ToList();
            cmbProductGroup.DisplayMember = "Name";
            cmbProductGroup.ValueMember = "id";
            #endregion

            #region Service Group
            List<ServiceGroup> entServiceGroups = dbCRM.ServiceGroups.ToList();
            ServiceGroup entServiceGroup = new ServiceGroup();
            entServiceGroup.id = 0;
            entServiceGroup.ServiceName = MessageKeys.MsgAll;
            entServiceGroups.Add(entServiceGroup);
            cmbServiceGroup.DataSource = entServiceGroups.OrderBy(x => x.id).ToList();
            cmbServiceGroup.DisplayMember = "ServiceName";
            cmbServiceGroup.ValueMember = "id";
            #endregion
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (txtProduct.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
            sFilterCriteria = (cmbProductGroup.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtService.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgService + " = " + txtService.Text) : sFilterCriteria;
            sFilterCriteria = (cmbServiceGroup.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup + " = " + cmbServiceGroup.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmWarrantyHistory_Load(object sender, EventArgs e)
        {
            PopulateCommonSearchingValues();
            lblSerialNo1.Visible = txtSerialNo1.Visible = GlobalFunctions.blnSerialNumberTracking;
            lblSerialNo2.Visible = txtSerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 0, 1, 0);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedPartyID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtProduct_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ProductSearchView frm = new ProductSearchView(txtProduct.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProduct.Text = frm.selectedProductName;
                    txtProduct.Tag = frm.selectedProductID;
                    e.Handled = true;
                }
                else
                {
                    txtProduct.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtService_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ServiceSearchView frm = new ServiceSearchView(txtService.Text + e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtService.Text = frm.selectedServiceName;
                    txtService.Tag = frm.selectedServiceID;
                    e.Handled = true;
                }
                else
                {
                    txtService.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void frmWarrantyHistory_atPreviewClick(object source, UI.PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptWarrantyHistoryReport.rdlc";
                string sReportCaption;
                sReportCaption = MessageKeys.MsgWarrantyHistoryReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text != string.Empty ? txtParty.Tag : 0));
                sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text != string.Empty ? txtProduct.Tag : 0));
                sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.SelectedValue));
                sqlParameters.Add(new SqlParameter("ServiceID", txtService.Text != string.Empty ? txtService.Tag : 0));
                sqlParameters.Add(new SqlParameter("ServiceGroupID", cmbServiceGroup.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("ItemNote", txtWarrantyItemNote.Text));
                sqlParameters.Add(new SqlParameter("SerialNo1", txtSerialNo1.Text));
                sqlParameters.Add(new SqlParameter("SerialNo2", txtSerialNo2.Text));
                SqlHelper3 sqlh = new SqlHelper3();
                ds = sqlh.ExecuteProcedure("SPCRM_WarrantyHistoryReport", sqlParameters);
                ds.Tables[0].TableName = "dsWarrantyHistoryReport";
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
        private void frmWarrantyHistory_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities3 dbCRM = atContext3.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (transtype)
                    {
                        case "SI":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesInvoice, rowid.ToInt32());
                            break;
                        case "OPW":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmOpeningWarranty, rowid.ToInt32());
                            break;
                        case "WRE":
                            aniHelper.DrillDownTransaction(EnContextID.CRM_frmWarrantyRenewal, rowid.ToInt32());
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmWarrantyHistory_atDesignClick(object source, UI.DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\CRM.Reports\\rptWarrantyHistoryReport.rdlc";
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
