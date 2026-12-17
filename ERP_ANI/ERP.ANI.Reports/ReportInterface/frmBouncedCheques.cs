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

namespace atACC.ANI.Reports
{
    public partial class frmBouncedCheques : atReportFormBase
    {
        #region Constructor
        public frmBouncedCheques()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variables
        atACCContextEntities db;
        Bank entBank;
        Branch entBranch;
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulatePartySupplierGroup()
        {
            try
            {
                var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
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
            sFilterCriteria = (cmbBankName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + cmbBankName.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            
            
        }
        #endregion

        #region FormEvents
        private void frmBouncedCheques_Load(object sender, EventArgs e)
        {
            try
            {
                PopulatePartySupplierGroup();
                PopulateBanks();
                PopulateBranch();
                radPaidCheques.Checked = true;
                cmbPartySupplierGroup.Enabled = false;
                ucrDatePicker.Initialise();
                chkAll.Checked = true;
                txtPartyandSupplier.Enabled = cmbPartySupplierGroup.Enabled = false;

                cmbFormats.DataSource = GlobalFunctions.getReportFormats();
                cmbFormats.DisplayMember = "Name";
                cmbFormats.ValueMember = "id";
                cmbFormats.SelectedIndex = 0;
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
                    txtPartyandSupplier.Clear();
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

        #region FrameworkEvents
        private bool frmBouncedCheques_atValidate(object source)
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
        private void frmBouncedCheques_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBouncedChequeReport" + GlobalFunctions.getReportFormatString(cmbFormats.SelectedValue) + ".rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgBouncedChequesReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgBouncedChequesReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("Received", radReceivedCheques.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Paid", radPaidCheques.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("All", radAll.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("BankID", cmbBankName.Text == string.Empty ? 0 : cmbBankName.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                sqlParameters.Add(new SqlParameter("AccID", txtPartyandSupplier.Text == string.Empty ? 0 : txtPartyandSupplier.Tag ));
                sqlParameters.Add(new SqlParameter("Group", cmbPartySupplierGroup.Text));
                sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPBouncedChequeReport", sqlParameters);
                ds.Tables[0].TableName = "dsBouncedChequeReport";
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
        private void frmBouncedCheques_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBouncedChequeReport.rdlc";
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
