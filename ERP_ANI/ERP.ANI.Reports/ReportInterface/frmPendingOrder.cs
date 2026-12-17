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
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;
using System.Data.Entity;
using atACC.Common.SubForms;
using Microsoft.Reporting.WinForms;
namespace atACC.ANI.Reports
{
    public partial class frmPendingOrder : atReportFormBase
    {
        #region Constructor
        public frmPendingOrder()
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
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulatePartyandCash()
        {
            try
            {
                var PartyGroups = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                var CashGroups = db.AccountGroups.Where(x => x.Under == 27).ToList();
                var PartySupplierGroup = PartyGroups.Select(x => new { Name = x.PartyGroup }).Union(CashGroups.Select(x => new { Name = x.GroupName })).ToList();
                objLib.fnFillCombo(ref CmbPartySupplierGroup, PartySupplierGroup, "Name", "id");
                CmbPartySupplierGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSupplierandCash()
        {
            try
            {
                var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                var CashGroups = db.AccountGroups.Where(x => x.Under == 27).ToList();
                var PartySupplierGroup = SupplierGroups.Select(x => new { Name = x.SupplierGroup }).Union(CashGroups.Select(x => new { Name = x.GroupName })).ToList();
                objLib.fnFillCombo(ref CmbPartySupplierGroup, PartySupplierGroup, "Name", "id");
                CmbPartySupplierGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulatePartySupplierandCash()
        {
            try
            {
                var PartyGroups = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                var CashGroups = db.AccountGroups.Where(x => x.Under == 27).ToList();
                var PartySupplierGroup = PartyGroups.Select(x => new { Name = x.PartyGroup }).Union(SupplierGroups.Select(x => new { Name = x.SupplierGroup })).Union(CashGroups.Select(x => new { Name = x.GroupName })).ToList();
                objLib.fnFillCombo(ref CmbPartySupplierGroup, PartySupplierGroup, "Name", "id");
                CmbPartySupplierGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductGroup()
        {
            try
            {
                CmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                CmbProductGroup.DisplayMember = "Name";
                CmbProductGroup.ValueMember = "id";
                CmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranch()
        {
            try
            {
                db = atContext.CreateContext();
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbBranchName, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            if (rbtPartyandSupplierwise.Checked)
            {
                sFilterCriteria = (txtPartySupplierName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyOrSupplier + " = " + txtPartySupplierName.Text) : sFilterCriteria;
                sFilterCriteria = (CmbPartySupplierGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgPartySupplierGroup + " = " + CmbPartySupplierGroup.Text) : sFilterCriteria;
            }
            if (rbtProductwise.Checked)
            {
                sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (CmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + CmbProductGroup.Text) : sFilterCriteria;
            }
            sFilterCriteria = (cmbBranchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (chkBranchUnder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludeSubbranches) : sFilterCriteria;
            sFilterCriteria = (rbtPurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchase) : (sFilterCriteria + "\n" + MessageKeys.MsgSales);
        }
        #endregion

        #region Form Events
        private void frmPendingOrder_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                rbtPurchase.Checked = true;
                GrpPartyandSupplierwise.Enabled = true;
                GrpProductwise.Enabled = false;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    PopulateSupplierandCash();
                }
                else
                {
                    PopulatePartySupplierandCash();
                }
                PopulateProductGroup();
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPartySupplierName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                if (rbtSales.Checked)
                {
                    PartySearch frm = new PartySearch(e.KeyChar.ToString(), 1, 1, 1);
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtPartySupplierName.Text = frm.SelectedPartyName;
                        txtPartySupplierName.Tag = frm.SelectedAccountID;
                        txtPartySupplierName.SelectAll();
                        e.Handled = true;
                    }
                    else
                    {
                        txtPartySupplierName.Text = "";
                        e.Handled = true;
                    }
                }
                else if (rbtPurchase.Checked)
                {
                    SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), 1, 1, 1);
                    frm.StartPosition = FormStartPosition.CenterParent;
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        txtPartySupplierName.Text = frm.SelectedSupplierName;
                        txtPartySupplierName.Tag = frm.SelectedAccountID;
                        txtPartySupplierName.SelectAll();
                        e.Handled = true;
                    }
                    else
                    {
                        txtPartySupplierName.Text = "";
                        e.Handled = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Text = "";
                CmbPartySupplierGroup.SelectedIndex = -1;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    PopulateSupplierandCash();
                }
                else
                {
                    PopulatePartySupplierandCash();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtSales_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Text = "";
                CmbPartySupplierGroup.SelectedIndex = -1;
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    PopulatePartyandCash();
                }
                else
                {
                    PopulatePartySupplierandCash();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPartyandSupplierwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpPartyandSupplierwise.Enabled = true;
                GrpProductwise.Enabled = false;
                txtProductName.Text = "";
                ChkProductGroupwise.Checked = false;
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
                GrpPartyandSupplierwise.Enabled = false;
                GrpProductwise.Enabled = true;
                txtPartySupplierName.Text = "";
                chkPartySupplierGroupwise.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkPartySupplierGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                if (chkPartySupplierGroupwise.Checked == true)
                {
                    txtPartySupplierName.Text = "";
                    CmbPartySupplierGroup.Enabled = true;
                }
                else
                {
                    CmbPartySupplierGroup.Enabled = false;
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkProductGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                if (ChkProductGroupwise.Checked == true)
                {
                    txtProductName.Text = "";
                    CmbProductGroup.Enabled = true;
                }
                else
                {
                    CmbProductGroup.Enabled = false;
                    CmbProductGroup.SelectedIndex = -1;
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
        private bool frmPendingOrder_atValidate(object source)
        {
            try
            {
                if (chkPartySupplierGroupwise.Checked == true && CmbPartySupplierGroup.SelectedValue.ToString2() == "")
                {
                    errProvider.SetError(CmbPartySupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen);
                }
                if (ChkProductGroupwise.Checked == true && CmbProductGroup.SelectedValue.ToString2() == "")
                {
                    errProvider.SetError(CmbProductGroup, MessageKeys.MsgGroupNameMustBeChoosen);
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
        private void frmPendingOrder_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtPurchase.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderPurchase.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPendingOrderReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPendingOrderReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PartyOrSupplierID", txtPartySupplierName.Text == string.Empty ? 0 : txtPartySupplierName.Tag));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", CmbPartySupplierGroup.Text));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("sp_PendingOrderPurchase", sqlParameters);
                    ds.Tables[0].TableName = "dsPendingOrderPurchase";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtPurchase.Checked == true && rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderPurchaseProductwise.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPendingOrderReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPendingOrderReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == string.Empty ? 0 : txtProductName.Tag));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", CmbProductGroup.Text.Trim() == string.Empty ? 0 : CmbProductGroup.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("sp_PendingOrderPurchaseProductwise", sqlParameters);
                    ds.Tables[0].TableName = "dsPendingOrderPurchaseProductwise";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtSales.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderSales.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPendingOrderReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPendingOrderReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PartyOrSupplierID", txtPartySupplierName.Text == string.Empty ? 0 : txtPartySupplierName.Tag));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", CmbPartySupplierGroup.Text));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("sp_PendingOrderSales", sqlParameters);
                    ds.Tables[0].TableName = "dsPendingOrderSales";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                if (rbtSales.Checked == true && rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderSalesProductwise.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPendingOrderReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgPendingOrderReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == string.Empty ? 0 : txtProductName.Tag));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", CmbProductGroup.Text.Trim() == string.Empty ? 0 : CmbProductGroup.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("sp_PendingOrderSalesProductwise", sqlParameters);
                    ds.Tables[0].TableName = "dsPendingOrderSalesProductwise";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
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
        private void frmPendingOrder_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                if (rbtPurchase.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    string sPurchaseOrderHDRID = e.Parameters["PurchaseOrderHDRID"].Values[0];
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters;
                    SqlHelper sqlh;
                    if (e.DataSourceNames[0] == "dsPendingOrderPurchaseSub")
                    {
                        sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("PurchaseOrderHDRID", sPurchaseOrderHDRID));
                        sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure("sp_PendingOrderPurchaseSub", sqlParameters);
                        ds.Tables[0].TableName = "dsPendingOrderPurchaseSub";
                        ReportDataSource rds = new ReportDataSource("dsPendingOrderPurchaseSub", ds.Tables[0]);
                        e.DataSources.Add(rds);
                    }
                }
                else if (rbtSales.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    string sSalesOrderHDRID = e.Parameters["SalesOrderHDRID"].Values[0];
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters;
                    SqlHelper sqlh;
                    if (e.DataSourceNames[0] == "dsPendingOrderSalesSub")
                    {
                        sqlParameters = new List<SqlParameter>();
                        sqlParameters.Add(new SqlParameter("SalesOrderHDRID", sSalesOrderHDRID));
                        sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure("sp_PendingOrderSalesSub", sqlParameters);
                        ds.Tables[0].TableName = "dsPendingOrderSalesSub";
                        ReportDataSource rds = new ReportDataSource("dsPendingOrderSalesSub", ds.Tables[0]);
                        e.DataSources.Add(rds);
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmPendingOrder_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtPurchase.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderPurchase.rdlc";
                }
                if (rbtPurchase.Checked == true && rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderPurchaseProductwise.rdlc";
                }
                if (rbtSales.Checked == true && rbtPartyandSupplierwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderSales.rdlc";
                }
                if (rbtSales.Checked == true && rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPendingOrderSalesProductwise.rdlc";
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
