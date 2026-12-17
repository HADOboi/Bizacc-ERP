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
    public partial class frmStockAgeing : atReportFormBase
    {
        #region Constructor
        public frmStockAgeing()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranchs, "Name", "id");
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
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (rbtGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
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
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtpAsOnDate.Text;
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod1 + " = " + txtFirstPeriod.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod2 + " = " + txtSecondPeriod.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod3 + " = " + txtThirdPeriod.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod4 + " = " + txtFourthPeriod.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod5 + " = " + txtFifthPeriod.Text);
            sFilterCriteria = (sFilterCriteria + "\n" + MessageKeys.MsgPeriod6 + " = " + txtSixthPeriod.Text);

        }
        #endregion

        #region Form Events
        private void frmStockAgeing_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopulateUserFields();
                PopulateBranch();
                grpGroupwise.Enabled = false;
                txtFirstPeriod.MaxLength = 2;
                txtSecondPeriod.MaxLength = 2;
                txtThirdPeriod.MaxLength = 2;
                txtFourthPeriod.MaxLength = 2;
                txtFifthPeriod.MaxLength = 2;
                txtSixthPeriod.MaxLength = 2;
                dtpAsOnDate.Value = DateTime.Now.ToEnd();
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = grpUserFields.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtReceiptsWithStock_CheckedChanged(object sender, EventArgs e)
        {
            dtpAsOnDate.Enabled = rbtAllReceiptIssues.Checked;
            cmbBranch.Enabled = !rbtAllReceiptIssues.Checked;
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
        private void txtFirstPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSecondPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtThirdPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtFourthPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtFifthPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtSixthPeriod_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
                if (e.KeyChar == '-' && (sender as TextBox).Text.Length > 0)
                {
                    e.Handled = true;
                }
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
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                cmbProductGroup.SelectedValue = -1;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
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
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = true;
                txtProductName.Text = "";
                chkUserFieldwise.Enabled = true;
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
                grpProductwise.Enabled = false;
                grpGroupwise.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = -1;
                chkUserFieldwise.Enabled = true;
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
        private void frmStockAgeing_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F10)
            {
                if (!GlobalFunctions.blnSerialNumberTracking) { return; }
                SearchSerialNumberView frm = new SearchSerialNumberView("");
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    txtProductName.Text = frm.selectedProductName;
                }
            }
        }
        #endregion

        #region Framework Events
        private bool frmStockAgeing_atValidate(object source)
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
        private void frmStockAgeing_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockAgeingReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgStockAgeingReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("date1",txtFirstPeriod.Value),
                        new SqlParameter("date2",txtSecondPeriod.Value),
                        new SqlParameter("date3",txtThirdPeriod.Value),
                        new SqlParameter("date4",txtFourthPeriod.Value),
                        new SqlParameter("date5",txtFifthPeriod.Value),
                        new SqlParameter("date6",txtSixthPeriod.Value),
                        new SqlParameter("Asondate",dtpAsOnDate.Value),
                        new SqlParameter("ProductID", txtProductName.Tag),
                        new SqlParameter("GroupID", "1"),
                        new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                        new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                        new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                        new SqlParameter("UserField1",cmbUserField1.Text),
                        new SqlParameter("UserField2",cmbUserField2.Text),
                        new SqlParameter("UserField3",cmbUserField3.Text),
                        new SqlParameter("UserField4",cmbUserField4.Text),
                        new SqlParameter("UserField5",cmbUserField5.Text),
                        new SqlParameter("UserField6",cmbUserField6.Text),
                        new SqlParameter("UserField7",cmbUserField7.Text),
                        new SqlParameter("UserField8",cmbUserField8.Text),
                        new SqlParameter("UserField9",cmbUserField9.Text),
                        new SqlParameter("UserField10",cmbUserField10.Text)                        
                    };
                    if (rbtReceiptsWithStock.Checked)
                        sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure(rbtReceiptsWithStock.Checked ? "SPStockBalanceAgeingReport" : "SPStockAgeingReport", sqlParameters);
                    ds.Tables[0].TableName = "dsStockAgeingReport";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtGroupwise.Checked == true)
                {
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockAgeingReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgStockAgeingReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                        {
                            new SqlParameter("date1",txtFirstPeriod.Value),
                            new SqlParameter("date2",txtSecondPeriod.Value),
                            new SqlParameter("date3",txtThirdPeriod.Value),
                            new SqlParameter("date4",txtFourthPeriod.Value),
                            new SqlParameter("date5",txtFifthPeriod.Value),
                            new SqlParameter("date6",txtSixthPeriod.Value),
                            new SqlParameter("Asondate",dtpAsOnDate.Value),
                            new SqlParameter("ProductID", 1),
                            new SqlParameter("GroupID", cmbProductGroup.SelectedValue),
                            new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                            new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                            new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                            new SqlParameter("UserField1",cmbUserField1.Text),
                            new SqlParameter("UserField2",cmbUserField2.Text),
                            new SqlParameter("UserField3",cmbUserField3.Text),
                            new SqlParameter("UserField4",cmbUserField4.Text),
                            new SqlParameter("UserField5",cmbUserField5.Text),
                            new SqlParameter("UserField6",cmbUserField6.Text),
                            new SqlParameter("UserField7",cmbUserField7.Text),
                            new SqlParameter("UserField8",cmbUserField8.Text),
                            new SqlParameter("UserField9",cmbUserField9.Text),
                            new SqlParameter("UserField10",cmbUserField10.Text)
                        };
                        if (rbtReceiptsWithStock.Checked)
                            sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                        SqlHelper sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure(rbtReceiptsWithStock.Checked ? "SPStockBalanceAgeingReport" : "SPStockAgeingReport", sqlParameters);
                        ds.Tables[0].TableName = "dsStockAgeingReport";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                    }
                }
                else if (rbtAll.Checked == true)
                {
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockAgeingReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgStockAgeingReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                        {
                            new SqlParameter("date1",txtFirstPeriod.Value),
                            new SqlParameter("date2",txtSecondPeriod.Value),
                            new SqlParameter("date3",txtThirdPeriod.Value),
                            new SqlParameter("date4",txtFourthPeriod.Value),
                            new SqlParameter("date5",txtFifthPeriod.Value),
                            new SqlParameter("date6",txtSixthPeriod.Value),
                            new SqlParameter("Asondate",dtpAsOnDate.Value),
                            new SqlParameter("ProductID", 1),
                            new SqlParameter("GroupID", "1"),
                            new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                            new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                            new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                            new SqlParameter("UserField1",cmbUserField1.Text),
                            new SqlParameter("UserField2",cmbUserField2.Text),
                            new SqlParameter("UserField3",cmbUserField3.Text),
                            new SqlParameter("UserField4",cmbUserField4.Text),
                            new SqlParameter("UserField5",cmbUserField5.Text),
                            new SqlParameter("UserField6",cmbUserField6.Text),
                            new SqlParameter("UserField7",cmbUserField7.Text),
                            new SqlParameter("UserField8",cmbUserField8.Text),
                            new SqlParameter("UserField9",cmbUserField9.Text),
                            new SqlParameter("UserField10",cmbUserField10.Text)
                        };
                        if (rbtReceiptsWithStock.Checked)
                            sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                        SqlHelper sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure(rbtReceiptsWithStock.Checked ? "SPStockBalanceAgeingReport" : "SPStockAgeingReport", sqlParameters);
                        ds.Tables[0].TableName = "dsStockAgeingReport";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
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

        private void frmStockAgeing_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
                }
                else if (rbtGroupwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
                }
                else if (rbtAll.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockAgeingReport.rdlc";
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


