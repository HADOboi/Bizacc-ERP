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
    public partial class frmStockLedger : atReportFormBase
    {
        #region Constructor
        public frmStockLedger()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch mvDepot;
        Branch mvBranch;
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
        private void PopualteBranch()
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
        private void PopulateDepo()
        {
            try
            {
                if (cmbBranch.Text.Trim() == MessageKeys.MsgAll)
                {
                    int Branchid = cmbBranch.SelectedValue.ToString2().ToInt32();
                    List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot)).ToList();
                    mvDepot = new Branch();
                    mvDepot.id = 0;
                    mvDepot.Code = "0";
                    mvDepot.Name = MessageKeys.MsgAll;
                    mvDepots.Insert(0, mvDepot);
                    objLib.fnFillCombo(ref cmbDepot, mvDepots, "Name", "id");
                }
                else
                {
                    int Branchid = cmbBranch.SelectedValue.ToString2().ToInt32();
                    List<Branch> mvDepots = db.Branches.Where(x => x.FK_BranchType == ((int)ENMVBranchType.Depot) && x.FK_Under == Branchid).ToList();
                    mvDepot = new Branch();
                    mvDepot.id = 0;
                    mvDepot.Code = "0";
                    mvDepot.Name = MessageKeys.MsgAll;
                    mvDepots.Insert(0, mvDepot);
                    objLib.fnFillCombo(ref cmbDepot, mvDepots, "Name", "id");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetSubReportConditions()
        {
            try
            {
                StringBuilder strCondition = new StringBuilder();
                if (cmbDepot.Visible == true && cmbDepot.Text.Trim() != MessageKeys.MsgAll)
                {
                    strCondition.Append(" Depot = '" + cmbDepot.Text + "'And");
                }
                if (strCondition.ToString() != string.Empty)
                {
                    strCondition.Remove(strCondition.ToString().Length - 3, 3);
                }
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
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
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
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);
            
        }
        #endregion

        #region FormEvents
        private void frmStockLedger_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopualteBranch();
                PopulateUserFields();
                grpGroupwise.Enabled = false;
                ucrDatePicker.Initialise();
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = grpUserFields.Enabled = false;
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
        private void cmbBranch_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                PopulateDepo();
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
                //if (e.KeyChar == (char)Keys.Enter)
                //{
                //    return;
                //}
                //string sSearch = e == null ? txtProductName.Text : txtProductName.GetCharInsertText(e.KeyChar);
                //ItemSearchView frm = new ItemSearchView(txtProductName.Text);
                //if (frm.ShowDialog() == DialogResult.OK)
                //{
                //    txtProductName.Tag = frm.selectedProductID;
                //    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                //    txtProductName.Text = p.Name;
                //    txtProductName.SelectAll();
                //    e.Handled = true;
                //}
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmStockLedger_KeyDown(object sender, KeyEventArgs e)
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

        #region FrameworkEvents
        private bool frmStockLedger_atValidate(object source)
        {
            try
            {
                if (rbtProductwise.Checked == true && txtProductName.Text.Trim() == "")
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgNameMustBeSpecified); return false;
                }
                if (rbtGroupwise.Checked == true && cmbProductGroup.Text.Trim() == "")
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                return true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void frmStockLedger_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedgerProductwise.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockLedgerReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgStockLedgerReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("TransactionFrom", ucrDatePicker.FromDate),
                        new SqlParameter("TransactionTo", ucrDatePicker.ToDate),
                        new SqlParameter("ProductID", txtProductName.Tag),
                        new SqlParameter("BranchID", cmbBranch.SelectedValue),
                        new SqlParameter("DepotID", cmbDepot.SelectedValue)
                    };
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPStockLedgerReport", sqlParameters);
                    ds.Tables[0].TableName = "dsStockLedgerProductwise";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtGroupwise.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedger.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbProductGroup.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockLedgerReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgStockLedgerReport + " " + MessageKeys.MsgOf + " " + cmbProductGroup.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("TransactionFrom", ucrDatePicker.FromDate),
                        new SqlParameter("TransactionTo", ucrDatePicker.ToDate),
                        new SqlParameter("GroupID", cmbProductGroup.SelectedValue),
                        new SqlParameter("UserField1",cmbUserField1.Text),
                        new SqlParameter("UserField2",cmbUserField2.Text),
                        new SqlParameter("UserField3",cmbUserField3.Text),
                        new SqlParameter("UserField4",cmbUserField4.Text),
                        new SqlParameter("UserField5",cmbUserField5.Text),
                        new SqlParameter("UserField6",cmbUserField6.Text),
                        new SqlParameter("UserField7",cmbUserField7.Text),
                        new SqlParameter("UserField8",cmbUserField8.Text),
                        new SqlParameter("UserField9",cmbUserField9.Text),
                        new SqlParameter("UserField10",cmbUserField10.Text),
                        new SqlParameter("BranchID", cmbBranch.SelectedValue),
                        new SqlParameter("DepotID", cmbDepot.SelectedValue)
                    };
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPStockLedgerHDR", sqlParameters);
                    ds.Tables[0].TableName = "dsStockLedger";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtAll.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedger.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAllProducts + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockLedgerReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgStockLedgerReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAllProducts + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("TransactionFrom", ucrDatePicker.FromDate),
                        new SqlParameter("TransactionTo", ucrDatePicker.ToDate),
                        new SqlParameter("GroupID", "1"), //1 for Master Group
                        new SqlParameter("UserField1",cmbUserField1.Text),
                        new SqlParameter("UserField2",cmbUserField2.Text),
                        new SqlParameter("UserField3",cmbUserField3.Text),
                        new SqlParameter("UserField4",cmbUserField4.Text),
                        new SqlParameter("UserField5",cmbUserField5.Text),
                        new SqlParameter("UserField6",cmbUserField6.Text),
                        new SqlParameter("UserField7",cmbUserField7.Text),
                        new SqlParameter("UserField8",cmbUserField8.Text),
                        new SqlParameter("UserField9",cmbUserField9.Text),
                        new SqlParameter("UserField10",cmbUserField10.Text),
                        new SqlParameter("BranchID", cmbBranch.SelectedValue),
                        new SqlParameter("DepotID", cmbDepot.SelectedValue)
                    };
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPStockLedgerHDR", sqlParameters);
                    ds.Tables[0].TableName = "dsStockLedger";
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
        private void frmStockLedger_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                string sTransFrom = e.Parameters["TransactionFrom"].Values[0].ToString();
                string sTransTo = e.Parameters["TransactionTo"].Values[0].ToString();
                string sProductID = e.Parameters["ProductID"].Values[0].ToString();
                string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
                string sDepotID = e.Parameters["DepotID"].Values[0].ToString();
                DataSet ds = new DataSet();
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsStockLedgerSub")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                {
                    new SqlParameter("TransactionFrom", sTransFrom.toDateTime()),
                    new SqlParameter("TransactionTo", sTransTo.toDateTime()),
                    new SqlParameter("ProductID", sProductID),
                     new SqlParameter("BranchID", sBranchID),
                     new SqlParameter("DepotID", sDepotID)
                };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPStockLedgerReport", sqlParameters);
                    ds.Tables[0].TableName = "dsStockLedgerSub";
                    ReportDataSource rds = new ReportDataSource("dsStockLedgerSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex.Message);
                atMessageBox.Show(ex.StackTrace);

                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmStockLedger_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    ReportGeneralFunctions.StockLedgerDrillDown(e);
                }
                else if (link.Authority == "history")
                {
                    ReportGeneralFunctions.StockLedgerHistory(e);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmStockLedger_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedgerProductwise.rdlc";
                }
                else if (rbtGroupwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedger.rdlc";
                }
                else if (rbtAll.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedger.rdlc";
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

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {
            if (txtProductName.Text != "" && txtProductName.Enabled)
            {
                ItemSearchView frm = new ItemSearchView(txtProductName.Text);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtProductName.Tag = frm.selectedProductID;
                    Product p = db.Products.Where(x => x.id == frm.selectedProductID).Single();
                    txtProductName.Enabled = false;
                    txtProductName.Text = p.Name;
                    txtProductName.Enabled = true;
                    txtProductName.SelectAll();
                    //e.Handled = true;
                }
            }
        }
    }   
}
