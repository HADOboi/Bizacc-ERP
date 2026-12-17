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
    public partial class frmStockList : atReportFormBase
    {
        #region Constructor
        public frmStockList()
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
        List<Supplier> entSuppliers;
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
        private void PopulateSuppliers()
        {
            entSuppliers = db.Suppliers.OrderBy(x => x.Name).ToList();
            objLib.fnFillCombo(ref cmbSupplier, entSuppliers, "Name", "id");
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
                var entUserField1 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField1.Count >= 1)
                {
                    cmbUserField1.DataSource = entUserField1;
                    cmbUserField1.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField1.SelectedIndex = -1;
                }
                else { lblUserField1.Enabled = cmbUserField1.Enabled = false; }

                dv.RowFilter = "id = 2";
                var entUserField2 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField2.Count >= 1)
                {
                    cmbUserField2.DataSource = entUserField2;
                    cmbUserField2.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField2.SelectedIndex = -1;
                }
                else { lblUserField2.Enabled = cmbUserField2.Enabled = false; }

                dv.RowFilter = "id = 3";
                var entUserField3 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField3.Count >= 1)
                {
                    cmbUserField3.DataSource = entUserField3;
                    cmbUserField3.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField3.SelectedIndex = -1;
                }
                else { lblUserField3.Enabled = cmbUserField3.Enabled = false; }

                dv.RowFilter = "id = 4";
                var entUserField4 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField4.Count >= 1)
                {
                    cmbUserField4.DataSource = entUserField4;
                    cmbUserField4.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField4.SelectedIndex = -1;
                }
                else { lblUserField4.Enabled = cmbUserField4.Enabled = false; }

                dv.RowFilter = "id = 5";
                var entUserField5 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField5.Count >= 1)
                {
                    cmbUserField5.DataSource = entUserField5;
                    cmbUserField5.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField5.SelectedIndex = -1;
                }
                else { lblUserField5.Enabled = cmbUserField5.Enabled = false; }

                dv.RowFilter = "id = 6";
                var entUserField6 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField6.Count >= 1)
                {
                    cmbUserField6.DataSource = entUserField6;
                    cmbUserField6.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField6.SelectedIndex = -1;
                }
                else { lblUserField6.Enabled = cmbUserField6.Enabled = false; }

                dv.RowFilter = "id = 7";
                var entUserField7 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField7.Count >= 1)
                {
                    cmbUserField7.DataSource = entUserField7;
                    cmbUserField7.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField7.SelectedIndex = -1;
                }
                else { lblUserField7.Enabled = cmbUserField7.Enabled = false; }

                dv.RowFilter = "id = 8";
                var entUserField8 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField8.Count >= 1)
                {
                    cmbUserField8.DataSource = entUserField8;
                    cmbUserField8.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField8.SelectedIndex = -1;
                }
                else { lblUserField8.Enabled = cmbUserField8.Enabled = false; }

                dv.RowFilter = "id = 9";
                var entUserField9 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField9.Count >= 1)
                {
                    cmbUserField9.DataSource = entUserField9;
                    cmbUserField9.DisplayMember = cmbUserField1.ValueMember = "name";
                    cmbUserField9.SelectedIndex = -1;
                }
                else { lblUserField9.Enabled = cmbUserField9.Enabled = false; }

                dv.RowFilter = "id = 10";
                var entUserField10 = dv.ToTable().AsEnumerable().Select(x => new { name = x["name"].ToString() }).ToList();
                if (entUserField10.Count >= 1)
                {
                    cmbUserField10.DataSource = entUserField10;
                    cmbUserField10.DisplayMember = cmbUserField1.ValueMember = "name";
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
            sFilterCriteria = (cmbBatchName.Text != MessageKeys.MsgAll && cmbBatchName.Enabled) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch + " = " + cmbBatchName.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbSupplier.Text != MessageKeys.MsgAll && cmbSupplier.Enabled) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + cmbSupplier.Text) : (sFilterCriteria);
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgAsOn + " = " + dtpAsOnDate.Text;
            if (chkStockLevel.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgStockLevel + "\n";
                sFilterCriteria = (chkNegativeStock.Checked) ? (sFilterCriteria + MessageKeys.MsgNegativeStock + " ") : sFilterCriteria;
                sFilterCriteria = (chkZeroStock.Checked) ? (sFilterCriteria + MessageKeys.MsgZeroStock + " ") : sFilterCriteria;
                sFilterCriteria = (chkBelowMinimum.Checked) ? (sFilterCriteria + MessageKeys.MsgBelowMinimum + " , ") : sFilterCriteria;
                sFilterCriteria = (ChkReOrder.Checked) ? (sFilterCriteria + MessageKeys.MsgReOrder + " ") : sFilterCriteria;
                sFilterCriteria = (ChkAboveMax.Checked) ? (sFilterCriteria + MessageKeys.MsgAboveMaximum + " ") : sFilterCriteria;
                sFilterCriteria = (chkignorezeroStock.Checked) ? (sFilterCriteria + MessageKeys.MsgIgnoreZeroStock + " ") : sFilterCriteria;
            }
            sFilterCriteria = (chkReportUnit1.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgInReportUnit1) : sFilterCriteria;
            sFilterCriteria = (chkReportUnit2.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgInReportUnit2) : sFilterCriteria;

        }
        #endregion

        #region Form Events
        private void frmStockList_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopualteBranch();
                if(GlobalFunctions.blnSupplierProduct)
                {
                    PopulateSuppliers();
                    
                }
                chksupplierfilter.Visible =GlobalFunctions.blnSupplierProduct;
                lblsupplier.Visible = GlobalFunctions.blnSupplierProduct;
                cmbSupplier.Visible = GlobalFunctions.blnSupplierProduct;
                PopulateUserFields();
                grpGroupwise.Enabled = false;
                chkStockLevel_CheckedChanged(null, null);
                dtpAsOnDate.Value = DateTime.Now.ToEnd();
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = grpUserFields.Enabled = false;
                if (rbtProductwise.Checked)
                {
                    cmbBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                    lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                }
                pnlAddlUnitView.Visible = GlobalFunctions.blnUnit || GlobalFunctions.blnUnitWiseRate;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkStockLevelItem_CheckedChanged(object sender, EventArgs e)
        {
            if (((CheckBox)sender).Checked)
            {
                foreach (Control item in pnlStockLevelsList.Controls)
                {
                    if (item is CheckBox && item.Name != ((Control)sender).Name)
                        ((CheckBox)item).Checked = false;
                }
            }
        }
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = true;
                grpGroupwise.Enabled = false;
                cmbProductGroup.SelectedValue = -1;
                cmbBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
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
                cmbBatchName.Visible = false;
                lblBatchName.Visible = false;
                cmbBatchName.SelectedIndex = -1;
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
                cmbBatchName.Visible = false;
                lblBatchName.Visible = false;
                cmbBatchName.SelectedIndex = -1;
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
        private void chkStockLevel_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkStockLevel.Checked)
                {
                    pnlStockLevelsList.Enabled = true;
                }
                else
                {
                    pnlStockLevelsList.Enabled = false;
                    chkBelowMinimum.Checked = false;
                    ChkReOrder.Checked = false;
                    ChkAboveMax.Checked = false;
                    chkNegativeStock.Checked = false;
                    chkZeroStock.Checked = false;
                    chkignorezeroStock.Checked = false;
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
        private void frmStockList_KeyDown(object sender, KeyEventArgs e)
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
        private void chksupplierfilter_CheckedChanged(object sender, EventArgs e)
        {
            cmbSupplier.Enabled = chksupplierfilter.Checked;
        }
        #endregion

        #region Framework Events
        private bool frmStockList_atValidate(object source)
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
                if (chkStockLevel.Checked == true && chkNegativeStock.Checked == false && chkZeroStock.Checked == false 
                    && ChkAboveMax.Checked == false && ChkReOrder.Checked == false && chkBelowMinimum.Checked == false
                    && chkignorezeroStock.Checked == false && chkIgnoreNegativeStock.Checked == false)
                {
                    errProvider.SetError(chkStockLevel, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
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
        private void frmStockList_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rdoFormat1.Checked)
                {                    
                    int iSupplierID = 0;
                    if (GlobalFunctions.blnSupplierProduct)
                    {
                        if (chksupplierfilter.Checked && cmbSupplier.SelectedValue != null)
                        {
                            iSupplierID = cmbSupplier.SelectedValue.ToString().ToInt32();
                        }
                    }
                    if (rbtProductwise.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockListProductWise.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockListReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgStockListReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("Asondate",dtpAsOnDate.Value),
                        new SqlParameter("ProductID", txtProductName.Tag),
                        new SqlParameter("GroupID", "1"),
                        new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                        new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                        new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                        new SqlParameter("NegativeStock", chkNegativeStock.Checked ? 1 : 0),
                        new SqlParameter("ZeroStock", chkZeroStock.Checked ? 1 : 0),
                        new SqlParameter("MinLmt", chkBelowMinimum.Checked ? 1 : 0),
                        new SqlParameter("Reorderlmt", ChkReOrder.Checked ? 1 : 0),
                        new SqlParameter("MaxLmt", ChkAboveMax.Checked ? 1 : 0),
                        new SqlParameter("Depot", cmbDepot.SelectedValue),
                        new SqlParameter("Branch", cmbBranch.SelectedValue),
                        new SqlParameter("IgnoreZeroStock",chkignorezeroStock.Checked?1:0),
                        new SqlParameter("IgnoreNegStock",chkIgnoreNegativeStock.Checked?1:0),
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
                        new SqlParameter("SupplierID",iSupplierID)
                    };
                        SqlHelper sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure("SPStockListReport", sqlParameters);
                        ds.Tables[0].TableName = "dsStockList";
                        StringBuilder strCondition = new StringBuilder();
                        //**CommonSearchingItems**//
                        if (cmbBatchName.Visible == true && cmbBatchName.Text.Trim() != MessageKeys.MsgAll && cmbBatchName.Text.Trim() != "")
                        {
                            strCondition.Append(" BatchName = '" + cmbBatchName.Text + "'And");
                        }
                        if (strCondition.ToString() != string.Empty)
                        {
                            strCondition.Remove(strCondition.ToString().Length - 3, 3);
                        }
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsStockList";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
                    }
                    else if (rbtGroupwise.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockList.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + cmbProductGroup.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockListReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgStockListReport + " " + MessageKeys.MsgOf + " " + cmbProductGroup.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("Asondate", dtpAsOnDate.Value),
                        new SqlParameter("ProductID", 1),
                        new SqlParameter("GroupID", cmbProductGroup.SelectedValue),
                        new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                        new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                        new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                        new SqlParameter("NegativeStock", chkNegativeStock.Checked ? 1 : 0),
                        new SqlParameter("ZeroStock", chkZeroStock.Checked ? 1 : 0),
                        new SqlParameter("MinLmt", chkBelowMinimum.Checked ? 1 : 0),
                        new SqlParameter("Reorderlmt", ChkReOrder.Checked ? 1 : 0),
                        new SqlParameter("MaxLmt", ChkAboveMax.Checked ? 1 : 0),
                        new SqlParameter("Depot", cmbDepot.SelectedValue),
                        new SqlParameter("Branch", cmbBranch.SelectedValue),
                        new SqlParameter("IgnoreZeroStock",chkignorezeroStock.Checked?1:0),
                        new SqlParameter("IgnoreNegStock",chkIgnoreNegativeStock.Checked?1:0),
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
                        new SqlParameter("SupplierID",iSupplierID)
                    };
                        SqlHelper sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure("SPStockListReport", sqlParameters);
                        ds.Tables[0].TableName = "dsStockList";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                    }
                    else if (rbtAll.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockList.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + MessageKeys.MsgAllProducts + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockListReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgStockListReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAllProducts + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                            e.reportParameters.Add(new atReportParameter("InReportUnit1", chkReportUnit1.Checked ? "1" : "0"));
                            e.reportParameters.Add(new atReportParameter("InReportUnit2", chkReportUnit2.Checked ? "1" : "0"));
                        }
                        e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet ds = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("Asondate", dtpAsOnDate.Value),
                        new SqlParameter("GroupID", 1), //1 for Master Group
                        new SqlParameter("ProductID", 1),
                        new SqlParameter("Product", rbtProductwise.Checked ? 1 : 0),
                        new SqlParameter("Group", rbtGroupwise.Checked ? 1 : 0),
                        new SqlParameter("All", rbtAll.Checked ? 1 : 0),
                        new SqlParameter("NegativeStock",chkNegativeStock.Checked ? 1 : 0),
                        new SqlParameter("ZeroStock", chkZeroStock.Checked ? 1 : 0),
                        new SqlParameter("MinLmt", chkBelowMinimum.Checked ? 1 : 0),
                        new SqlParameter("Reorderlmt", ChkReOrder.Checked ? 1 : 0),
                        new SqlParameter("MaxLmt", ChkAboveMax.Checked ? 1 : 0),
                        new SqlParameter("Depot", cmbDepot.SelectedValue),
                        new SqlParameter("Branch", cmbBranch.SelectedValue),
                        new SqlParameter("IgnoreZeroStock",chkignorezeroStock.Checked?1:0),
                        new SqlParameter("IgnoreNegStock",chkIgnoreNegativeStock.Checked?1:0),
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
                        new SqlParameter("SupplierID",iSupplierID)
                    };
                        SqlHelper sqlh = new SqlHelper();
                        ds = sqlh.ExecuteProcedure("SPStockListReport", sqlParameters);
                        ds.Tables[0].TableName = "dsStockList";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                    }
                }
                else // format 2
                {
                    int iProdcutID, iGroupID, iProduct, iGroup, iAll;
                    if (rbtProductwise.Checked == true)
                    {
                        iProdcutID = txtProductName.Tag.ToInt32();
                        iGroupID = 1;
                    }
                    else if (rbtGroupwise.Checked == true)
                    {
                        iProdcutID = 1;
                        iGroupID = cmbProductGroup.SelectedValue.ToInt32();
                    }
                    else //if (rbtAll.Checked == true)
                    {
                        iProdcutID = 1;
                        iGroupID = 1;
                    }

                    iProduct = rbtProductwise.Checked ? 1 : 0;
                    iGroup = rbtGroupwise.Checked ? 1 : 0;
                    iAll = rbtAll.Checked ? 1 : 0;

                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockListVertical.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgAsOn + " " + txtProductName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgStockListReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgStockListReport + " " + MessageKeys.MsgOf + " " + txtProductName.Text + " " + MessageKeys.MsgAsOn + " " + dtpAsOnDate.Value + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("Asondate",dtpAsOnDate.Value),
                        new SqlParameter("ProductID", iProdcutID),
                        new SqlParameter("GroupID", iGroupID),
                        new SqlParameter("Product", iProduct),
                        new SqlParameter("Group", iGroup),
                        new SqlParameter("All", iAll),
                        new SqlParameter("Branch", cmbBranch.SelectedValue),
                    };
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPStockListVerticalReport", sqlParameters);
                    ds.Tables[0].TableName = "dsStockList";
                    StringBuilder strCondition = new StringBuilder();

                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsStockList";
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
        private void frmStockList_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtProductwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockListProductwise.rdlc";
                }
                else if (rbtGroupwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockList.rdlc";
                }
                else if (rbtAll.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockList.rdlc";
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }
        private void frmStockList_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            Uri link = new Uri(e.Hyperlink);
            if (link.Authority == "ataccplus")
            {
                if (((ReportViewer)sender).Parent.Text == MessageKeys.MsgStockLedgerReport)
                {
                    ReportGeneralFunctions.StockLedgerDrillDown(e);
                }
                else
                {
                    #region StockListDrilldown to StockLedger
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    if (rowid == "") { return; }
                    string sproductid = "", sproductName = "";
                    Product _product = db.Products.Where(x => x.Code == rowid).FirstOrDefault();
                    if (_product != null)
                    {
                        sproductid = _product.id.ToString();
                        sproductName = _product.Name;
                    }
                    if (sproductid == "") { return; }
                    ANIHelper aniHelper = new ANIHelper();
                    try
                    {
                        List<atReportParameter> reportParameters = new List<atReportParameter>();
                        string sReportPath = Application.StartupPath + "\\ANI.Reports\\rptStockLedgerProductwise.rdlc";
                        string sReportCaption = MessageKeys.MsgStockLedgerReport + " " + MessageKeys.MsgOf + " " + sproductName + " " + MessageKeys.MsgBetween + " " + GlobalFunctions.financialPeriod.FromDate.ToDateTime().ToShortDateString() + " " + MessageKeys.MsgAnd + " " + dtpAsOnDate.Value.ToShortDateString() + " " + MessageKeys.MsgPeriod;
                        reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                        DataSet dsNew = new DataSet();
                        List<SqlParameter> sqlParameters = new List<SqlParameter>
                    {
                        new SqlParameter("TransactionFrom", GlobalFunctions.financialPeriod.FromDate.ToDateTime()),
                        new SqlParameter("TransactionTo", dtpAsOnDate.Value),
                        new SqlParameter("ProductID", sproductid),
                        new SqlParameter("BranchID", cmbBranch.SelectedValue),
                        new SqlParameter("DepotID", cmbDepot.SelectedValue)
                    };
                        SqlHelper sqlh = new SqlHelper();
                        dsNew = sqlh.ExecuteProcedure("SPStockLedgerReport", sqlParameters);
                        dsNew.Tables[0].TableName = "dsStockLedgerProductwise";

                        if (GlobalFunctions.GetANISettings((int)ENANISettings.ModernDashboard))
                        {
                            atReportViewer rptV = new atReportViewer();
                            rptV.frmReportBase = this;
                            rptV.Text = MessageKeys.MsgStockLedgerReport;
                            rptV.ShowReport(sReportPath, dsNew, reportParameters);
                            atACC.UI.NewDash.CreateNewPage(rptV);
                            this.Cursor = Cursors.Arrow;
                        }
                        else
                        {
                            atReportViewer rptV = new atReportViewer();
                            rptV.frmReportBase = this;
                            rptV.Show();
                            rptV.ShowReport(sReportPath, dsNew, reportParameters);
                            this.Cursor = Cursors.Arrow;
                        }
                    }
                    catch (Exception ex)
                    {
                        atMessageBox.Show(ex.Message);
                    }
                    #endregion
                }

            }
            else if (link.Authority == "history")
            {
                if (((ReportViewer)sender).Parent.Text == MessageKeys.MsgStockLedgerReport)
                {
                    ReportGeneralFunctions.StockLedgerHistory(e);
                }                
            }
        }
        #endregion

        
    }
}
