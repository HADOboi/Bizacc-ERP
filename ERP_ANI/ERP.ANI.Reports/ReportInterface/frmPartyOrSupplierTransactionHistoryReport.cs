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
    public partial class frmPartyOrSupplierTransactionHistoryReport : atReportFormBase
    {
        #region Constructor
        public frmPartyOrSupplierTransactionHistoryReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        ANIHelper aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        int _LedgerID;
        #endregion

        #region Populate Events
        private void PopulatePartyandCash()
        {
            try
            {
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    var PartyGroups = db.PartyDTLs.Where(x => x.PartyGroup != "").GroupBy(x => x.PartyGroup).Select(y => y.FirstOrDefault()).ToList();
                    CmbPartySupplierGroup.DataSource = PartyGroups;
                    CmbPartySupplierGroup.DisplayMember = "PartyGroup";
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    CmbPartySupplierGroup.DataSource = PartyandSupplierGroups;
                    CmbPartySupplierGroup.DisplayMember = "Name";
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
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
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.PartiesInPurchaseInvoice))
                {
                    var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                    CmbPartySupplierGroup.DataSource = SupplierGroups;
                    CmbPartySupplierGroup.DisplayMember = "SupplierGroup";
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
                else
                {
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    CmbPartySupplierGroup.DataSource = PartyandSupplierGroups;
                    CmbPartySupplierGroup.DisplayMember = "Name";
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAccountGroup()
        {
            List<AccountGroup> mvAccountGroups = aniHelper.GetAccountGroups((int)ENAccountGroups.Creditors).Union(aniHelper.GetAccountGroups((int)ENAccountGroups.Debtors)).ToList();
            objLib = new CommonLibClasses();
            objLib.fnFillCombo(ref cmbAccGrp, mvAccountGroups, "GroupName", "id");
            cmbAccGrp.SelectedValue = 1;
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
            sFilterCriteria = (rbtPurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgReportOf + " " + MessageKeys.MsgPurchase) : (sFilterCriteria + "\n" + MessageKeys.MsgReportOf + " " + MessageKeys.MsgSales);
            sFilterCriteria = (txtPartySupplierName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyOrSupplier + " = " + txtPartySupplierName.Text) : sFilterCriteria;
            sFilterCriteria = (CmbPartySupplierGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgPartySupplierGroup + " = " + CmbPartySupplierGroup.Text) : sFilterCriteria;
            sFilterCriteria = (CmbPartySupplierGroup.Text == "" && txtPartySupplierName.Text.Trim() == "") ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyOrSupplier + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            //sFilterCriteria = (chkBranchUnder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludeSubbranches) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + txtPeriod.Text;            
        }
        #endregion

        #region Form Events
        private void frmPartyOrSupplierTransactionHistoryReport_Load(object sender, EventArgs e)
        {
            try
            {
                aniHelper = new ANIHelper();
                PopulateBranch();
                rbtPurchase.Checked = true;
                GrpPartyandSupplierwise.Enabled = true;
                PopulateSupplierandCash();
                PopulateAccountGroup();
                radAll.Checked = true;
                GrpPartyandSupplierwise.Enabled = grpAccGrp.Enabled = false;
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
                PartySupplierSearch frm = new PartySupplierSearch(e.KeyChar.ToString(), 1, 1);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtPartySupplierName.Text = frm.SelectedPartySupplierName;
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
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtPurchase_CheckedChanged(object sender, EventArgs e)
        {
            try
            {                
                CmbPartySupplierGroup.SelectedIndex = -1;
                PopulateSupplierandCash();                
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
                CmbPartySupplierGroup.SelectedIndex = -1;
                PopulatePartyandCash();                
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
                    txtPartySupplierName.Enabled = false;
                    CmbPartySupplierGroup.Enabled = true;
                }
                else
                {
                    CmbPartySupplierGroup.Enabled = false;
                    txtPartySupplierName.Enabled = true;
                    CmbPartySupplierGroup.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAll_CheckedChanged(object sender, EventArgs e)
        {
            GrpPartyandSupplierwise.Enabled = false;
            grpAccGrp.Enabled = false;
            txtPartySupplierName.Text = "";
            chkPartySupplierGroupwise.Checked = false;
            cmbAccGrp.SelectedIndex = -1;
        }
        private void radPartyOrSupplier_CheckedChanged(object sender, EventArgs e)
        {
            GrpPartyandSupplierwise.Enabled = true;
            grpAccGrp.Enabled = false;
            cmbAccGrp.SelectedIndex = -1;
            txtPartySupplierName.Focus();
        }
        private void radGroupUnder_CheckedChanged(object sender, EventArgs e)
        {
            GrpPartyandSupplierwise.Enabled = false;
            grpAccGrp.Enabled = true;
            txtPartySupplierName.Text = "";
            chkPartySupplierGroupwise.Checked = false;
            cmbAccGrp.Focus();
        }
        #endregion

        #region Framework Events
        private bool frmPartyOrSupplierTransactionHistoryReport_atValidate(object source)
        {
            try
            {
                if (chkPartySupplierGroupwise.Checked == true && CmbPartySupplierGroup.SelectedValue.ToString2() == "")
                {
                    errProvider.SetError(CmbPartySupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen);
                    CmbPartySupplierGroup.Focus();
                    return false;
                }
                if (radPartyOrSupplier.Checked && !chkPartySupplierGroupwise.Checked && txtPartySupplierName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtPartySupplierName, MessageKeys.MsgPartyOrSupplier + " " +MessageKeys.MsgMustbeSelected);
                    txtPartySupplierName.Focus();
                    return false;
                }
                if (radGroupUnder.Checked && cmbAccGrp.Text == string.Empty)
                {
                    errProvider.SetError(cmbAccGrp, MessageKeys.MsgGroupUnder + " " +MessageKeys.MsgMustbeSelected);
                    cmbAccGrp.Focus();
                    return false;
                }
                if (txtPeriod.Text == "0" || txtPeriod.Text == "")
                {
                    errProvider.SetError(txtPeriod, MessageKeys.MsgValueMustBeEntered);
                    txtPeriod.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private void frmPartyOrSupplierTransactionHistoryReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyOrSupplierTransactionHistory.rdlc";
                string sReportCaption = MessageKeys.MsgPartyOrSupplierTransactionHistoryReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Purchase", rbtPurchase.Checked ? "1" : "0"));
                sqlParameters.Add(new SqlParameter("Sales", rbtSales.Checked ? "1" : "0"));
                sqlParameters.Add(new SqlParameter("id", txtPartySupplierName.Text == string.Empty ? "0" : txtPartySupplierName.Tag));
                sqlParameters.Add(new SqlParameter("GroupName", CmbPartySupplierGroup.Text.Trim()));
                sqlParameters.Add(new SqlParameter("LedgerGroupID", cmbAccGrp.Text != string.Empty ? cmbAccGrp.SelectedValue : 0));
                if (txtPartySupplierName.Text.Trim() == "" && chkPartySupplierGroupwise.Checked == false)
                {
                    sqlParameters.Add(new SqlParameter("All", "1"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("All", "0"));
                }
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? "1" : "0"));
                sqlParameters.Add(new SqlParameter("Days", txtPeriod.Text.ToInt32()));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPartyOrSupplierTransactionHistory", sqlParameters);
                ds.Tables[0].TableName = "dsPartyOrSupplierTransactionHistory";
                StringBuilder strCondition = new StringBuilder();
                DataSet dsNew = new DataSet();
                DataTable dt = new DataTable();
                DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                if (rows.Length > 0)
                {
                    dt = rows.CopyToDataTable();
                    dt.TableName = "dsPartyOrSupplierTransactionHistory";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhilePreviewClick);
                return;
            }
        }
        private void frmPartyOrSupplierTransactionHistoryReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPartyOrSupplierTransactionHistory.rdlc";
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
