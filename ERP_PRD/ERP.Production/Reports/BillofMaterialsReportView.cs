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
using atACC.ProductionORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;
using atACC.Production.SubForms;

namespace atACC.Production.Reports
{
    public partial class BillofMaterialsReportView : atReportFormBase
    {
        #region Constructor
        public BillofMaterialsReportView()
        {
            InitializeComponent();
            db = atContext2.CreateContext();
            aniHelper = new ANIHelper2();
        }
        #endregion

        #region Private Variables
        atACCContextEntities2 db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper2 aniHelper;
        List<Branch> mvBranchs;
        Branch mvDepot;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateProductGroup()
        {
            try
            {
                cmbProductGroup.DataSource = db.ProductGroups.ToList();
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
                List<Branch> mvBranchs = ANIHelper2.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, mvBranchs, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopualteResource()
        {
            try
            {
                List<ProductionResource> entProductionResources = db.ProductionResources.ToList();
                ProductionResource entProductionResource = new ProductionResource();
                entProductionResource.id = 0;
                entProductionResource.Name = MessageKeys.MsgAll;
                entProductionResources.Insert(0, entProductionResource);
                objLib.fnFillCombo(ref cmbResource, entProductionResources, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopualteBOM()
        {
            try
            {
                List<BillofMaterialHDR> entBOMs = db.BillofMaterialHDRs.ToList();
                BillofMaterialHDR entBOM = new BillofMaterialHDR();
                entBOM.id = 0;
                entBOM.Name = MessageKeys.MsgAll;
                entBOMs.Insert(0, entBOM);
                objLib.fnFillCombo(ref cmbBOM, entBOMs, "Name", "id");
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
            sFilterCriteria = (rbtMainProduct.Checked) ? (sFilterCriteria + "\n" + rbtMainProduct.Text) : sFilterCriteria;
            sFilterCriteria = (rbtByProduct.Checked) ? (sFilterCriteria + "\n" + rbtByProduct.Text) : sFilterCriteria;
            sFilterCriteria = (rbtComponents.Checked) ? (sFilterCriteria + "\n" + rbtComponents.Text) : sFilterCriteria;
            sFilterCriteria = (rbtAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (rbtProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
            sFilterCriteria = (rbtGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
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
            sFilterCriteria = (rbtResourceWise.Checked) ? (sFilterCriteria + "\n" + lblResourceName.Text + " = " + cmbResource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBOM.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBillOfMaterialsName + " = " + cmbBOM.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
            sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);

        }
        #endregion

        #region Form Events
        private void BillofMaterialsReportView_Load(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Focus();
                PopulateProductGroup();
                PopualteBranch();
                PopulateDepo();
                PopulateUserFields();
                PopualteBOM();
                PopualteResource();
                grpProductwise.Enabled = false;
                grpResourcewise.Enabled = false;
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
                grpResourcewise.Enabled = false;
                cmbProductGroup.Enabled = false; txtProductName.Enabled = true;
                cmbProductGroup.SelectedValue = -1; cmbResource.SelectedValue = 0;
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
                grpProductwise.Enabled = true;
                cmbProductGroup.Enabled = true; txtProductName.Enabled = false;
                grpResourcewise.Enabled = false;
                txtProductName.Text = "";
                cmbResource.SelectedValue = 0;
                chkUserFieldwise.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            } 
        }
        private void rbtAllProducts_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpResourcewise.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedValue = -1;
                cmbResource.SelectedValue = 0;
                chkUserFieldwise.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtResourceWise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                grpProductwise.Enabled = false;
                grpResourcewise.Enabled = true;
                txtProductName.Text = "";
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
                chkUserFieldwise.Enabled = false;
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
        private void txtProductName_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                ItemSearchReportView frm = new ItemSearchReportView(txtProductName.Text + e.KeyChar.ToString());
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
        private bool BillofMaterialsReportView_atValidate(object source)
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
        private void BillofMaterialsReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\PRD.Reports\\rptBillOfMaterialsReport.rdlc";
                string sReportCaption = MessageKeys.MsgBillOfMaterialsReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text != string.Empty ? txtProductName.Tag : 0));
                sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.Text != string.Empty ? cmbProductGroup.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("AllProduct", rbtAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("MainProduct", rbtMainProduct.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("ByProduct", rbtByProduct.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Components", rbtComponents.Checked ? 1 : 0));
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
                sqlParameters.Add(new SqlParameter("Resource", rbtResourceWise.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("ResourceID", cmbResource.SelectedValue));
                sqlParameters.Add(new SqlParameter("BOM", cmbBOM.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("DepoID", cmbDepot.SelectedValue));
                SqlHelper2 sqlh = new SqlHelper2();
                ds = sqlh.ExecuteProcedure("SPPRD_BillofMaterials", sqlParameters);
                ds.Tables[0].TableName = "dsBillOfMaterialsReport";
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
        private void BillofMaterialsReportView_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    ANIHelper2 aniHelper = new ANIHelper2();
                    aniHelper.DrillDownTransaction(EnContextID.PRD_BillofMaterialsView, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    //e.Cancel = true;
                    //char[] sep = new char[] { '=' };
                    //var param = link.Query.Split(sep);
                    //string rowid = param[1];
                    //ANIHelper2 aniHelper = new ANIHelper2();
                    //aniHelper.ShowHistory("TB_PRD_BillofMaterialHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void BillofMaterialsReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillOfMaterialsReport.rdlc";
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
