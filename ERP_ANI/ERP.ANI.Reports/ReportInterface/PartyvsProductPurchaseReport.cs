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
    public partial class PartyvsProductPurchaseReport : atReportFormBase
    {
        #region Constructor
        public PartyvsProductPurchaseReport()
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
        List<AccountLedger> entCashOrParty;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;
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
        private void PopulatePartyGroup()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                    cmbPartyGroup.DataSource = SupplierGroups;
                    cmbPartyGroup.DisplayMember = "SupplierGroup";
                    cmbPartyGroup.SelectedIndex = -1;
                }
                else
                {
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    cmbPartyGroup.DataSource = PartyandSupplierGroups;
                    cmbPartyGroup.DisplayMember = "Name";
                    cmbPartyGroup.SelectedIndex = -1;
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
            if (radSummarised.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (radDetailed.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }
            if (rbtPurchaseOrder.Visible)
            {
                sFilterCriteria = (rbtPurchaseInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseInvoice) : (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseOrder);
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }

            sFilterCriteria = (radParty.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtPartyName.Text) : sFilterCriteria;
            sFilterCriteria = (radPartyGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbPartyGroup.Text) : sFilterCriteria;
            sFilterCriteria = (radAllParty.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (radProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (radProductGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (radAllProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;

        }
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {
                //Sales Order
                rbtPurchaseOrder.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SalesOrder);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion 

        #region Form Events
        private void PartyvsProductPurchaseReport_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;
                txtPartyName.Focus();
                PopulateProductGroup();
                PopulatePartyGroup();
                ucrDatePicker.Initialise();
                cmbProductGroup.Enabled = false;
                cmbPartyGroup.Enabled = false;
                VisibilityPropertyBasedonSettings();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPartyName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), CashList, PartyList, SupplierList);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtPartyName.Text = frm.SelectedSupplierName;
                    txtPartyName.Tag = frm.SelectedAccountID;
                    txtPartyName.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtPartyName.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radParty_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radParty.Checked)
                {
                    txtPartyName.Enabled = true;
                    txtPartyName.Text = "";
                    cmbPartyGroup.Enabled = false;
                    cmbPartyGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radPartyGroup.Checked)
                {
                    txtPartyName.Enabled = false;
                    txtPartyName.Text = "";
                    cmbPartyGroup.Enabled = true;
                    cmbPartyGroup.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllParty_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radAllParty.Checked)
                {
                    txtPartyName.Enabled = false;
                    txtPartyName.Text = "";
                    cmbPartyGroup.Enabled = false;
                    cmbPartyGroup.SelectedIndex = -1;
                }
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
                if (radProduct.Checked)
                {
                    txtProductName.Enabled = true;
                    txtProductName.Focus();
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radProductGroup.Checked)
                {
                    txtProductName.Enabled = false;
                    txtProductName.Text = "";
                    cmbProductGroup.Enabled = true;
                    cmbProductGroup.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (radAllProduct.Checked)
                {
                    txtProductName.Enabled = false;
                    txtProductName.Text = "";
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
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

        #region Framework events
        private bool PartyvsProductPurchaseReport_atValidate(object source)
        {
            try
            {
                if (radParty.Checked == true && txtPartyName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtPartyName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (radPartyGroup.Checked == true && cmbPartyGroup.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbPartyGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (radProduct.Checked == true && txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (radProductGroup.Checked == true && cmbProductGroup.Text.Trim() == string.Empty)
                { 
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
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
        private void PartyvsProductPurchaseReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (radSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyVsProductPurchaseSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPartyVsProductReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPartyVsProductReportSummary + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("PartyID", txtPartyName.Text.Trim() != "" ? txtPartyName.Tag.ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("PartyGroup", cmbPartyGroup.Text.Trim() == "" ? "" : cmbPartyGroup.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? 0 : txtProductName.Tag.ToInt32()));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text.Trim() == "" ? 1 : cmbProductGroup.SelectedValue.ToString2().ToInt32())); 
                    SqlHelper sqlh = new SqlHelper();
                    if (rbtPurchaseOrder.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPPartyVsProductPurchaseOrderSummary", sqlParameters);
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPPartyVsProductPurchaseSummary", sqlParameters);
                    }
                    ds.Tables[0].TableName = "dsPartyVsProductPurchaseSummary";
                    StringBuilder strCondition = new StringBuilder();

                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsPartyVsProductPurchaseSummary";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }

                }
                else if (radDetailed.Checked == true)
                {

                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyVsProductPurchaseDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPartyVsProductReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPartyVsProductReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("AllParty", radAllParty.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("AllProduct", radAllProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PartyID", txtPartyName.Text != string.Empty ? txtPartyName.Tag : 0));
                    sqlParameters.Add(new SqlParameter("ProductID", (txtProductName.Tag ?? "0")));
                    sqlParameters.Add(new SqlParameter("PartyGroupID", cmbPartyGroup.Text.Trim() == "" ? "" : cmbPartyGroup.Text));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text.Trim() == "" ? 1 : cmbProductGroup.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("Party", radParty.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Product", radProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ProductGroup", radProductGroup.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PartyGroup", radPartyGroup.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    SqlHelper sqlh = new SqlHelper();
                    if (rbtPurchaseOrder.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("SPPartyVsProductDetailOrderPurchase", sqlParameters);
                    }
                    else
                    {
                        ds = sqlh.ExecuteProcedure("SPPartyVsProductDetailPurchase", sqlParameters);
                    }
                    ds.Tables[0].TableName = "dsPartyVsProductPurchase";
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsPartyVsProductPurchase";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return;
            }
        }
        private void PartyvsProductPurchaseReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    string rowid, transtype;
                    if (result.Contains("Z"))
                    {
                        var param2 = result.Split('Z');
                        rowid = param2[0];
                        int irowid = rowid.ToInt32();
                        transtype = param2[1];
                    }
                    else
                    {
                        rowid = result;
                        transtype = "PI";
                    }
                    ANIHelper aniHelper = new ANIHelper();
                    if (rbtPurchaseInvoice.Checked)
                    {
                        if(transtype == "PI")
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, rowid.ToInt32());
                        else
                            aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, rowid.ToInt32());
                    }
                    else 
                    {
                        aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseOrderView, rowid.ToInt32());
                    }
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    if (rbtPurchaseInvoice.Checked)
                    {
                        aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
                    }
                    else
                    {
                        aniHelper.ShowHistory("TB_ANI_PurchaseOrderHDR_Log", rowid.ToInt32());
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
        private void PartyvsProductPurchaseReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (radSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyVsProductPurchaseSummary.rdlc";
                }
                else if (radDetailed.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyVsProductPurchaseDetail.rdlc";
                }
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
