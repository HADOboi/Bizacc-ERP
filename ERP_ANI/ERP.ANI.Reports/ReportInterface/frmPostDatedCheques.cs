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
using Microsoft.Reporting.WinForms;
using atACC.Common.SubForms;
namespace atACC.ANI.Reports
{
    public partial class frmPostDatedCheques : atReportFormBase
    {
        #region Constructor
        public frmPostDatedCheques()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        Bank entBank;
        Branch entBranch;
        CommonLibClasses objLib = new CommonLibClasses();
        StringBuilder _PartywiseCondition = new StringBuilder();
        string sFilterCriteria;

        #endregion

        #region PopulateEvents
        private void PopulatePartySupplierGroup()
        {
            try
            {
                var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").ToList();
                var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").ToList();
                var PartyandSupplierGroups = SupplierGroup.Select(x => new { Name = x.SupplierGroup }).Union(PartyGroup.Select(x => new { Name = x.PartyGroup })).ToList();
                cmbPartySupplierGroup.DataSource = PartyandSupplierGroups;
                cmbPartySupplierGroup.DisplayMember = "Name";
                cmbPartySupplierGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBanks()
        {
            try
            {
                List<Bank> entBanks = db.Banks.ToList();
                entBank = new Bank();
                entBank.id = 0;
                entBank.Code = "0";
                entBank.Name = MessageKeys.MsgAll;
                entBanks.Insert(0, entBank);
                objLib.fnFillCombo(ref cmbBankName, entBanks, "Name", "id");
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
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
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
            if (radPaidCheques.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgPaidCheques;
            }
            if (radReceivedCheques.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgReceivedCheques;
            }
            if (radAll.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll;
            }

            sFilterCriteria = (txtPartyandSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyOrSupplier + " = " + txtPartyandSupplier.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPartySupplierGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartySupplierGroup + " = " + cmbPartySupplierGroup.Text) : sFilterCriteria;            
            sFilterCriteria = (chkAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyOrSupplier + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBankName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + cmbBankName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (radTransactionDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgTransaction + " ") : (sFilterCriteria + "\n" + MessageKeys.MsgChequeDate + " ");
            sFilterCriteria = (radAllStatus.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatusBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (radNone.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatusBy + " = " + MessageKeys.MsgNone) : sFilterCriteria;
            sFilterCriteria = (radSubmitted.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatusBy + " = " + MessageKeys.MsgSubmitted) : sFilterCriteria;
            sFilterCriteria = (radCleared.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatusBy + " = " + MessageKeys.MsgCleared) : sFilterCriteria;
            sFilterCriteria = (radBounced.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatusBy + " = " + MessageKeys.MsgBounced) : sFilterCriteria;

        }
        #endregion

        #region FormEvents
        private void frmPostDatedCheques_Load(object sender, EventArgs e)
        {
            try
            {
                PopulatePartySupplierGroup();
                PopulateBanks();
                PopulateBranch();
                radAll.Checked = true;
                radTransactionDate.Checked = true;
                radAllStatus.Checked = true;
                chkAll.Checked = true;
                ucrDatePicker.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtPartyandSupplier_KeyPress(object sender, KeyPressEventArgs e)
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
                    txtPartyandSupplier.Text = frm.SelectedPartySupplierName;
                    txtPartyandSupplier.Tag = frm.SelectedAccountID;
                    txtPartyandSupplier.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtPartyandSupplier.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkGroup.Checked)
                {
                    cmbPartySupplierGroup.Enabled = true;
                    txtPartyandSupplier.Text = "";
                    txtPartyandSupplier.Enabled = false;
                }
                else
                {
                    cmbPartySupplierGroup.Enabled = false;
                    cmbPartySupplierGroup.SelectedIndex = -1;
                    txtPartyandSupplier.Enabled = true;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkAll.Checked)
                {
                    chkGroup.Checked = false;
                    chkGroup.Enabled = false;
                    txtPartyandSupplier.Enabled = false;
                    cmbPartySupplierGroup.Enabled = false;
                }
                else
                {
                    chkGroup.Enabled = true;
                    txtPartyandSupplier.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmPostDatedCheques_atValidate(object source)
        {
            try
            {
                if (txtPartyandSupplier.Text == "" && txtPartyandSupplier.Enabled == true) { errProvider.SetError(txtPartyandSupplier, MessageKeys.MsgNameMustBeEntered); return false; }
                if (chkGroup.Checked && cmbPartySupplierGroup.Text == "") { errProvider.SetError(cmbPartySupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void frmPostDatedCheques_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPostDatedChequeReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgPostDatedChequesReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgPostDatedChequesReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("ChequeDate", radChequeDate.Checked ? 1 : 0));
                if (radAll.Checked)
                {
                    sqlParameters.Add(new SqlParameter("PaidOrReceived", "0"));
                }
                else if (radPaidCheques.Checked)
                {
                    sqlParameters.Add(new SqlParameter("PaidOrReceived", "1"));
                }
                else 
                {
                    sqlParameters.Add(new SqlParameter("PaidOrReceived", "2"));
                }

                if (radAllStatus.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Status", "0"));
                }
                else if (radNone.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Status", "1"));
                }
                else if (radSubmitted.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Status", "2"));
                }
                else if (radCleared.Checked)
                {
                    sqlParameters.Add(new SqlParameter("Status", "3"));
                }
                else
                {
                    sqlParameters.Add(new SqlParameter("Status", "4"));
                }
                sqlParameters.Add(new SqlParameter("PartyOrSupplier", txtPartyandSupplier.Text.Trim() == string.Empty ? 0 : txtPartyandSupplier.Tag));
                sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbPartySupplierGroup.Text.Trim() != "" ? cmbPartySupplierGroup.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("BankName", cmbBankName.Text.Trim() != "" && cmbBankName.Text.Trim() !=MessageKeys.MsgAll  ? cmbBankName.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("Branch", cmbBranchName.Text.Trim() != "" ? cmbBranchName.SelectedValue : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPPDCReport", sqlParameters);
                ds.Tables[0].TableName = "dsPostDatedChequeReport";
                if (ds.Tables[0].Rows.Count >= 1)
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
        private void frmPostDatedCheques_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                        case "Receipt":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, rowid.ToInt32());
                            break;
                        case "Payment":
                            aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, rowid.ToInt32());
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
        private void frmPostDatedCheques_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptPostDatedChequeReport.rdlc";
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
