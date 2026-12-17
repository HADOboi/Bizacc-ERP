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
    public partial class frmProfitReport : atReportFormBase
    {
        #region Constructor
        public frmProfitReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch entBranch;
        Employee entSalesman;
        string sFilterCriteria;
        #endregion

        #region Populate Events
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

                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlHelper = new SqlHelper();
                DataSet dsUserFields = sqlHelper.ExecuteProcedure("sp_GetUserFields", sqlParameters);
                if (dsUserFields.Tables.Count == 0) return;
                DataView dv = dsUserFields.Tables[0].DefaultView;

                dv.RowFilter = "id = 1";
                var entUserField1 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField1.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1;
                    cmbUserField1.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField1.SelectedIndex = -1;
                }
                else { lblUserField1.Enabled = cmbUserField1.Enabled = false; }

                dv.RowFilter = "id = 2";
                var entUserField2 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField2.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2;
                    cmbUserField2.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField2.SelectedIndex = -1;
                }
                else { lblUserField2.Enabled = cmbUserField2.Enabled = false; }

                dv.RowFilter = "id = 3";
                var entUserField3 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField3.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3;
                    cmbUserField3.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField3.SelectedIndex = -1;
                }
                else { lblUserField3.Enabled = cmbUserField3.Enabled = false; }

                dv.RowFilter = "id = 4";
                var entUserField4 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField4.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4;
                    cmbUserField4.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField4.SelectedIndex = -1;
                }
                else { lblUserField4.Enabled = cmbUserField4.Enabled = false; }

                dv.RowFilter = "id = 5";
                var entUserField5 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField5.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5;
                    cmbUserField5.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField5.SelectedIndex = -1;
                }
                else { lblUserField5.Enabled = cmbUserField5.Enabled = false; }

                dv.RowFilter = "id = 6";
                var entUserField6 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField6.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6;
                    cmbUserField6.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField6.SelectedIndex = -1;
                }
                else { lblUserField6.Enabled = cmbUserField6.Enabled = false; }

                dv.RowFilter = "id = 7";
                var entUserField7 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField7.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7;
                    cmbUserField7.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField7.SelectedIndex = -1;
                }
                else { lblUserField7.Enabled = cmbUserField7.Enabled = false; }

                dv.RowFilter = "id = 8";
                var entUserField8 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField8.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8;
                    cmbUserField8.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField8.SelectedIndex = -1;
                }
                else { lblUserField8.Enabled = cmbUserField8.Enabled = false; }

                dv.RowFilter = "id = 9";
                var entUserField9 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField9.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9;
                    cmbUserField9.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField9.SelectedIndex = -1;
                }
                else { lblUserField9.Enabled = cmbUserField9.Enabled = false; }

                dv.RowFilter = "id = 10";
                var entUserField10 = dv.ToTable().AsEnumerable().Select(x=> new  { name = x["name"].ToString() }).ToList();
                if (entUserField10.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10;
                    cmbUserField10.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField10.SelectedIndex = -1;
                }
                else { lblUserField10.Enabled = cmbUserField10.Enabled = false; }

                foreach (Control item in grpUserFields.Controls)
                {
                    if(item.Enabled)
                    {
                        grpUserFields.Visible = true;
                        break;
                    }
                }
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
        private void PopulateJobCard(int iPartyID = 0)
        {
            try
            {
                List<ServiceEntry> entServEntry = db.ServiceEntries.Where(x => (iPartyID == 0 || x.FK_CashorParty == iPartyID)).ToList();
                objLib.fnFillCombo(ref cmbJobCardNo, entServEntry, "JobCardNo", "id");
                cmbJobCardNo.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSearchingValues()
        {
            try
            {
                //**PartyGroup**//
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.PartyDTLs.Where(x => x.PartyGroup != "").GroupBy(x => x.PartyGroup).Select(y => y.FirstOrDefault()).ToList();
                    cmbPartyGroup.DataSource = SupplierGroups;
                    cmbPartyGroup.DisplayMember = "PartyGroup";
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

                //**Voucher Number**//
                var sales = db.SalesHDRs.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtVoucherNo.LoadSuggest(sales, "VoucherNo");

                //**Branch*//
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");

                //**Salesman**//
                List<Employee> Salesman = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).ToList();
                entSalesman = new Employee();
                entSalesman.id = 0;
                entSalesman.Code = "0";
                entSalesman.Name = MessageKeys.MsgAll;
                Salesman.Insert(0, entSalesman);
                objLib.fnFillCombo(ref cmbSalesman, Salesman, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool IsServiceModuleEnabled()
        {
            Module entServiceSystem = db.Modules.Where(x => x.id == 4).FirstOrDefault();
            return entServiceSystem.status.GetValueOrDefault();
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
            sFilterCriteria = (rbtProductWise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgProductWise) : (sFilterCriteria + "\n" + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgBillWise);
            sFilterCriteria = (txtProduct.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProduct.Text) : sFilterCriteria;
            sFilterCriteria = (chkProductGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtParty.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (chkPartyGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbPartyGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtVoucherNo.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNo.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesman.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesman + " = " + cmbSalesman.Text) : sFilterCriteria;
            sFilterCriteria = (chkOtherTransaction.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgConsiderOtherTransaction) : sFilterCriteria;
            sFilterCriteria = (chkJobCard.Checked) ? (sFilterCriteria + "\n" + "Job Card = " + cmbJobCardNo.Text) : sFilterCriteria;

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

        }
        #endregion

        #region Form Events
        private void frmProfitReport_Load(object sender, EventArgs e)
        {
            try
            {
                rbtProductWise.Checked = true;
                PopulateProductGroup();
                PopulateJobCard();
                PopulateUserFields();
                PopulateSearchingValues();
                cmbProductGroup.Enabled = false;
                cmbPartyGroup.Enabled = false;
                pnlBillwise.Enabled = false;
                ucrDatePicker.Initialise();
                chkJobCard.Visible = IsServiceModuleEnabled();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkJobCard_CheckedChanged(object sender, EventArgs e)
        {
            lblJobCardNo.Visible = cmbJobCardNo.Visible = chkJobCard.Checked;
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), 1, 1, 1);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty.Text = frm.SelectedPartyName;
                    txtParty.Tag = frm.SelectedAccountID;
                    txtParty.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty.Text = "";
                    txtParty.Tag = 0;
                    e.Handled = true;
                }
                
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkProductGroup.Checked == true)
                {
                    cmbProductGroup.Enabled = true;
                    txtProduct.Text = "";
                    txtProduct.Enabled = false;
                }
                else
                {
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                    txtProduct.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkPartyGroup.Checked == true)
                {
                    cmbPartyGroup.Enabled = true;
                    txtParty.Text = "";
                    txtParty.Enabled = false;
                }
                else
                {
                    cmbPartyGroup.Enabled = false;
                    cmbPartyGroup.SelectedIndex = -1;
                    txtParty.Enabled = true;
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
                ItemSearchView frm = new ItemSearchView(e.KeyChar.ToString());
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProduct.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProduct.Text = p.Name;
                    txtProduct.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void rbtProductWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlBillwise.Enabled = false;
                chkJobCard.Enabled = false;
                //txtParty.Text = "";
                txtVoucherNo.Text = "";
                //chkPartyGroup.Checked = false;
                cmbBranchName.SelectedIndex = -1;
                cmbSalesman.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtBillWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                pnlReportFormat.Enabled = !rbtBillWise.Checked;
                pnlBillwise.Enabled = true;
                chkJobCard.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtParty_Leave(object sender, EventArgs e)
        {
            PopulateJobCard(txtParty.Text.Trim() == string.Empty ? 0 : txtParty.Tag.ToInt32());
        }
        #endregion

        #region Framework Events
        private bool frmProfitReport_atValidate(object source)
        {
            try
            {
                if (rbtProductWise.Checked == true && txtProduct.Text == null)
                {
                    errProvider.SetError(txtProduct, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (chkProductGroup.Checked == true && cmbProductGroup.Text == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
            return true;
        }
        private void frmProfitReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtProductWise.Checked == true || rbtGroupWise.Checked)
                {
                    if(rbtGroupWise.Checked)
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportGroupwise"
                            + (rbtSummary.Checked ? "" :"Detail") + ".rdlc";
                    else
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportProductwise"
                            + (rbtSummary.Checked ? "" :"Detail") + ".rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgProfitReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgProfitReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text.Trim() == "" ? -1 : txtProduct.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.Text.Trim() == "" ? 0 : cmbProductGroup.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("OtherTransaction", chkOtherTransaction.Checked ? 1 : 0));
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
                    sqlParameters.Add(new SqlParameter("Party", txtParty.Text.Trim() == string.Empty ? 0 : txtParty.Tag));
                    sqlParameters.Add(new SqlParameter("PartyGroup", cmbPartyGroup.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("ReportFormat", rbtSummary.Checked ? 1 : 2));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure(rbtGroupWise.Checked ? "SPProfitReportGroupwise" : "SPProfitReportProductwise", sqlParameters);
                    ds.Tables[0].TableName = "dsProfitReportProductwise";
                    if (ds.Tables[0].Rows.Count >= 1)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtBillWise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportBillwise.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgProfitReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgProfitReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProduct.Text.Trim() == "" ? -1 : txtProduct.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.Text.Trim() == "" ? 0 : cmbProductGroup.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("Party", txtParty.Text.Trim() == string.Empty ? 0 : txtParty.Tag));
                    sqlParameters.Add(new SqlParameter("PartyGroup", cmbPartyGroup.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNo.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text.Trim() == ""?0:cmbBranchName.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("Salesman", cmbSalesman.Text.Trim()==""?0:cmbSalesman.SelectedValue.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("OtherTransaction", chkOtherTransaction.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    sqlParameters.Add(new SqlParameter("JobCardNo", chkJobCard.Checked ? cmbJobCardNo.Text : ""));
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
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPProfitReportBillwise", sqlParameters);
                    ds.Tables[0].TableName = "dsProfitReportBillwise";
                    if (ds.Tables[0].Rows.Count >= 1)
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
        private void frmProfitReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCContextEntities db = atContext.CreateContext();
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
                        case "Sales":
                            SalesHDR SalesHDR = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (SalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, SalesHDR.id);
                            }
                            break;
                        case "SalesReturn":
                            SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesReturnHdr != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
                            }
                            break;
                        case "CounterSales":
                            CounterSalesHDR countersales = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (countersales != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, countersales.id);
                            }
                            break;
                        case "PurchaseReturn":
                            PurchaseReturnHDR purchasereturn = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (purchasereturn != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, purchasereturn.id);
                            }
                            break;
                        case "DeliveryNote":
                            DeliveryNoteHDR deliverynote = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (deliverynote != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DeliveryNote, deliverynote.id);
                            }
                            break;
                        case "Shortage":
                            ShortageHDR shortage = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (shortage != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ShortageView, shortage.id);
                            }
                            break;
                        case "Damage":
                            DamageHDR damage = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (damage != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DamageView, damage.id);
                            }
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
        private void frmProfitReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtProductWise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportProductwise"
                            + (rbtSummary.Checked ? "" :"Detail") + ".rdlc";
                }
                else if (rbtGroupWise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportGroupwise"
                            + (rbtSummary.Checked ? "" :"Detail") + ".rdlc";
                }
                else if (rbtBillWise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptProfitReportBillwise.rdlc";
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
