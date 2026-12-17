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
using atACC.Framework.NepaliDateConversion;

namespace atACC.ANI.Reports
{
    public partial class frmSalesmanVsProductReport : atReportFormBase
    {
        #region Constructor
        public frmSalesmanVsProductReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        public int selectedProductID;
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entBranch;
        Branch entDepot;
        Employee entEmployee;
        AccountLedger entAccountLedger;
        List<AccountLedger> entCashOrParty;
        Agent entAgent;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {

                #region Salesman
                if (GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan))
                {
                    int iUserSalesmanID = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault().FK_EmployeeID ?? 0;
                    List<Employee> entEmployees = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan &&
                                                                            (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions || x.id == iUserSalesmanID)).ToList();
                    if (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions)
                    {
                        entEmployee = new Employee();
                        entEmployee.id = 0;
                        entEmployee.Code = "0";
                        entEmployee.Name = MessageKeys.MsgAll;
                        entEmployees.Insert(0, entEmployee);
                    }

                    objLib.fnFillCombo(ref cmbSalesman, entEmployees, "Name", "id");
                    if (cmbSalesman.Items.Count == 1) cmbSalesman.SelectedIndex = 0;
                }
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region Depot
                List<Branch> entDepots = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref cmbDepot, entDepots, "Name", "id");
                #endregion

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
        private void PopulateUserFields()
        {
            try
            {
                lblUserField1.Text = GlobalFunctions.UserField1Caption + " :";
                lblUserField2.Text = GlobalFunctions.UserField2Caption + " :";
                lblUserField3.Text = GlobalFunctions.UserField3Caption + " :";
                lblUserField4.Text = GlobalFunctions.UserField4Caption + " :";
                lblUserField5.Text = GlobalFunctions.UserField5Caption + " :";
                lblUserField6.Text = GlobalFunctions.UserField6Caption + " :";
                lblUserField7.Text = GlobalFunctions.UserField7Caption + " :";
                lblUserField8.Text = GlobalFunctions.UserField8Caption + " :";
                lblUserField9.Text = GlobalFunctions.UserField9Caption + " :";
                lblUserField10.Text = GlobalFunctions.UserField10Caption + " :";

                var entUserField1 = db.ProductVRLs.Where(x => x.UserField1 != "").Select(x => new { UserField1 = x.UserField1 }).GroupBy(x => x.UserField1).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField1.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1;
                    cmbUserField1.DisplayMember = "UserField1";
                    cmbUserField1.SelectedIndex = -1;
                }
                else { lblUserField1.Enabled = cmbUserField1.Enabled = false; }

                var entUserField2 = db.ProductVRLs.Where(x => x.UserField2 != "").Select(x => new { UserField2 = x.UserField2 }).GroupBy(x => x.UserField2).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField2.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2;
                    cmbUserField2.DisplayMember = "UserField2";
                    cmbUserField2.SelectedIndex = -1;
                }
                else { lblUserField2.Enabled = cmbUserField2.Enabled = false; }

                var entUserField3 = db.ProductVRLs.Where(x => x.UserField3 != "").Select(x => new { UserField3 = x.UserField3 }).GroupBy(x => x.UserField3).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField3.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3;
                    cmbUserField3.DisplayMember = "UserField3";
                    cmbUserField3.SelectedIndex = -1;
                }
                else { lblUserField3.Enabled = cmbUserField3.Enabled = false; }

                var entUserField4 = db.ProductVRLs.Where(x => x.UserField4 != "").Select(x => new { UserField4 = x.UserField4 }).GroupBy(x => x.UserField4).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField4.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4;
                    cmbUserField4.DisplayMember = "UserField4";
                    cmbUserField4.SelectedIndex = -1;
                }
                else { lblUserField4.Enabled = cmbUserField4.Enabled = false; }

                var entUserField5 = db.ProductVRLs.Where(x => x.UserField5 != "").Select(x => new { UserField5 = x.UserField5 }).GroupBy(x => x.UserField5).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField5.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5;
                    cmbUserField5.DisplayMember = "UserField5";
                    cmbUserField5.SelectedIndex = -1;
                }
                else { lblUserField5.Enabled = cmbUserField5.Enabled = false; }

                var entUserField6 = db.ProductVRLs.Where(x => x.UserField6 != "").Select(x => new { UserField6 = x.UserField6 }).GroupBy(x => x.UserField6).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField6.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6;
                    cmbUserField6.DisplayMember = "UserField6";
                    cmbUserField6.SelectedIndex = -1;
                }
                else { lblUserField6.Enabled = cmbUserField6.Enabled = false; }

                var entUserField7 = db.ProductVRLs.Where(x => x.UserField7 != "").Select(x => new { UserField7 = x.UserField7 }).GroupBy(x => x.UserField7).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField7.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7;
                    cmbUserField7.DisplayMember = "UserField7";
                    cmbUserField7.SelectedIndex = -1;
                }
                else { lblUserField7.Enabled = cmbUserField7.Enabled = false; }

                var entUserField8 = db.ProductVRLs.Where(x => x.UserField8 != "").Select(x => new { UserField8 = x.UserField8 }).GroupBy(x => x.UserField8).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField8.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8;
                    cmbUserField8.DisplayMember = "UserField8";
                    cmbUserField8.SelectedIndex = -1;
                }
                else { lblUserField8.Enabled = cmbUserField8.Enabled = false; }

                var entUserField9 = db.ProductVRLs.Where(x => x.UserField9 != "").Select(x => new { UserField9 = x.UserField9 }).GroupBy(x => x.UserField9).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField9.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9;
                    cmbUserField9.DisplayMember = "UserField9";
                    cmbUserField9.SelectedIndex = -1;
                }
                else { lblUserField9.Enabled = cmbUserField9.Enabled = false; }

                var entUserField10 = db.ProductVRLs.Where(x => x.UserField10 != "").Select(x => new { UserField10 = x.UserField10 }).GroupBy(x => x.UserField10).Select(y => y.FirstOrDefault()).ToList();
                if (entUserField10.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10;
                    cmbUserField10.DisplayMember = "UserField10";
                    cmbUserField10.SelectedIndex = -1;
                }
                else { lblUserField10.Enabled = cmbUserField10.Enabled = false; }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {
                //**PanelSanctionRequired**//  
                pnlSanctionStatus.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice);

                //**PanelCurrencyOption
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                if (pnlSanctionStatus.Visible == false && pnlCurrencyCriteria.Visible)
                {
                    pnlCurrencyCriteria.Location = pnlSanctionStatus.Location;
                }
              
                //**Batch**//
                lblBatchName.Visible = cmbBatchName.Visible = GlobalFunctions.blnBatch;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ConsolidatedReportFormStyle()
        {
            try
            {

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
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgReportFormat + " = ";
            sFilterCriteria = (chkSalesInvoice.Checked) ? (sFilterCriteria + MessageKeys.MsgSalesInvoice + " " + MessageKeys.MsgAnd + " ") : sFilterCriteria;
            sFilterCriteria = (chkSalesReturn.Checked) ? (sFilterCriteria + MessageKeys.MsgSalesReturn + " " + MessageKeys.MsgAnd + " ") : sFilterCriteria;
            sFilterCriteria = (chkPOS.Checked) ? (sFilterCriteria + MessageKeys.MsgPOS) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? ("\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (rbtCreditSales.Checked) ? (MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCreditSales) : sFilterCriteria;
            sFilterCriteria = (rbtCashSales.Checked) ? (MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCashSales) : sFilterCriteria;
            sFilterCriteria = (rbtSanctioned.Checked) ? ("\n" + MessageKeys.MsgSanctioned) : sFilterCriteria;
            sFilterCriteria = (rbtNonSanctioned.Checked) ? ("\n" + MessageKeys.MsgNotSanctioned) : sFilterCriteria;
            if (rbtCompany.Visible)
            {
                sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
            sFilterCriteria = (radProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (radGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (radAllProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbUserField1.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField1 + " = " + cmbUserField1.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField2.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField2 + " = " + cmbUserField2.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField3.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField3 + " = " + cmbUserField3.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField4.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField4 + " = " + cmbUserField4.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField5.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField5 + " = " + cmbUserField5.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField6.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField6 + " = " + cmbUserField6.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField7.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField7 + " = " + cmbUserField7.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField8.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField8 + " = " + cmbUserField8.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField9.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField9 + " = " + cmbUserField9.Text) : sFilterCriteria;
            sFilterCriteria = (cmbUserField10.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserField10 + " = " + cmbUserField10.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesman.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesman + " = " + cmbSalesman.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBatchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatchName + " = " + cmbBatchName.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text;
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : sFilterCriteria;
            
        }
        #endregion 

        #region Form Events
        private void frmSalesmanVsProductReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                PopulateProductGroup();
                PopulateUserFields();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
                chkSalesInvoice.Checked = chkSalesReturn.Checked = true;
                chkPOS.Visible = GlobalFunctions.blnEnablePOS;
                grpUserFields.Enabled = cmbProductGroup.Enabled = false;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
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

                    //**PopulateSelectedProductBatches**//
                    if (GlobalFunctions.GetANISettings((int)ENANISettings.Batch))
                    {
                        int SelectedProductID = txtProductName.Tag.ToString().ToInt32();
                        var entProductBatches = db.ProductBatches.Where(x => x.FK_ProductID == SelectedProductID && x.BatchName != "").ToList();
                        var entProductBatch = new ProductBatch();
                        entProductBatch.id = 0;
                        entProductBatch.BatchName = MessageKeys.MsgAll;
                        entProductBatches.Insert(0, entProductBatch);
                        objLib.fnFillCombo(ref cmbBatchName, entProductBatches, "BatchName", "id");
                    }
                }
                else
                {
                    cmbBatchName.DataSource = null;
                    cmbBatchName.Items.Clear();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbProductGroup.SelectedIndex = -1;
                cmbProductGroup.Enabled = false;
                txtProductName.Enabled = true;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
                lblBatchName.Enabled = cmbBatchName.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Text = "";
                txtProductName.Enabled = false;
                cmbProductGroup.Enabled = true;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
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
                cmbProductGroup.Enabled = txtProductName.Enabled = false;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkUserFieldwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkUserFieldwise.Checked)
                {
                    grpUserFields.Enabled = true;
                }
                else
                {
                    grpUserFields.Enabled = false;
                    cmbUserField1.SelectedIndex = -1;
                    cmbUserField2.SelectedIndex = -1;
                    cmbUserField3.SelectedIndex = -1;
                    cmbUserField4.SelectedIndex = -1;
                    cmbUserField5.SelectedIndex = -1;
                    cmbUserField6.SelectedIndex = -1;
                    cmbUserField7.SelectedIndex = -1;
                    cmbUserField8.SelectedIndex = -1;
                    cmbUserField9.SelectedIndex = -1;
                    cmbUserField10.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmSalesmanVsProductReport_atValidate(object source)
        {
            try
            {
                if (!chkSalesInvoice.Checked && !chkPOS.Checked && !chkSalesReturn.Checked && GlobalFunctions.blnEnablePOS)
                {
                    errProvider.SetError(chkSalesInvoice, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
                }
                if (!chkSalesInvoice.Checked && !chkSalesReturn.Checked && !GlobalFunctions.blnEnablePOS)
                {
                    errProvider.SetError(chkSalesInvoice, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
                }
                if (radProductwise.Checked && txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (radGroupwise.Checked && cmbProductGroup.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
                }
                if (cmbSalesman.Items.Count == 0)
                {
                    errProvider.SetError(cmbSalesman, "The user is not a salesman, and user does not have the privilege to see other salesman's transactions"); return false;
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
        private void frmSalesmanVsProductReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if(rbtDetailed.Checked)
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesmanvsProductwiseSalesReport.rdlc";
                else
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesmanConsolidatedSalesReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesmanVsProductwiseSalesReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgSalesmanVsProductwiseSalesReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() != string.Empty ? txtProductName.Tag : 0));
                sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.SelectedValue != null ? cmbProductGroup.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("All", radAllProduct.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BatchID", cmbBatchName.SelectedValue != null ? cmbBatchName.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("UserField1", cmbUserField1.Text));
                sqlParameters.Add(new SqlParameter("UserField2", cmbUserField2.Text));
                sqlParameters.Add(new SqlParameter("UserField3", cmbUserField3.Text));
                sqlParameters.Add(new SqlParameter("UserField4", cmbUserField4.Text));
                sqlParameters.Add(new SqlParameter("UserField5", cmbUserField5.Text));
                sqlParameters.Add(new SqlParameter("UserField6", cmbUserField6.Text));
                sqlParameters.Add(new SqlParameter("UserField7", cmbUserField7.Text));
                sqlParameters.Add(new SqlParameter("UserField8", cmbUserField8.Text));
                sqlParameters.Add(new SqlParameter("UserField9", cmbUserField9.Text));
                sqlParameters.Add(new SqlParameter("UserField10", cmbUserField10.Text));
                sqlParameters.Add(new SqlParameter("SalesInvoce", chkSalesInvoice.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("SalesReturn", chkSalesReturn.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                if (rbtCashSales.Checked)
                {
                    sqlParameters.Add(new SqlParameter("CashOrCredit", "1"));
                }
                else if (rbtCreditSales.Checked)
                {
                    sqlParameters.Add(new SqlParameter("CashOrCredit", "2"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("CashOrCredit", "0"));
                }
                if (rbtSanctioned.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Sanctioned", "1"));
                }
                else if (rbtNonSanctioned.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Sanctioned", "2"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("Sanctioned", "0"));
                }
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.Text != string.Empty ? cmbBranch.SelectedValue.ToString2().ToInt32() : 0));
                sqlParameters.Add(new SqlParameter("DepoID", cmbDepot.Text != string.Empty ? cmbDepot.SelectedValue.ToString2().ToInt32() : 0));
                sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                sqlParameters.Add(new SqlParameter("salesmanid", cmbSalesman.SelectedValue.ToInt32()));

                SqlHelper sqlh = new SqlHelper();
                if (rbtDetailed.Checked)
                {
                    ds = sqlh.ExecuteProcedure("SPSalesmanvsProductwiseSalesReport", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesmanvsProductwiseSalesReport";
                }
                else
                {
                    ds = sqlh.ExecuteProcedure("SPSalesmanConsolidated", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesmanConsolidatedSalesReport";
                }
                StringBuilder strCondition = new StringBuilder();
                DataSet dsNew = new DataSet();
                DataTable dt = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                if (rows.Length > 0)
                {
                    dt = rows.CopyToDataTable();
                    dt.TableName = rbtDetailed.Checked ? "dsSalesmanvsProductwiseSalesReport" : "dsSalesmanConsolidatedSalesReport";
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
        private void frmSalesmanVsProductReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesmanvsProductwiseSalesReport.rdlc";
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
