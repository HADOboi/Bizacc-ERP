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
    public partial class frmChequeRegister : atReportFormBase
    {
        #region Constructor
        public frmChequeRegister()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region PrivateVariables
        atACCContextEntities db;
        List<AccountLedger> entAccountLedgers;
        AccountLedger entAccountLedger;
        List<AccountLedger> entBanks;
        AccountLedger entBank;
        List<MasterValue> entStatsList;
        MasterValue entStatus;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        string sFilterCriteria;
        #endregion

        #region PopulateEvents
        private void PopulatePartyandSupplier()
        {
            try
            {
                try
                {
                    entAccountLedgers = aniHelper.GetPartyorSuppierEntity(db);
                    entAccountLedger = new AccountLedger();
                    entAccountLedger.id = 0;
                    entAccountLedger.LedgerName = MessageKeys.MsgAll;
                    entAccountLedgers.Insert(0, entAccountLedger);
                    objLib.fnFillCombo(ref cmbPartyOrSupplier, entAccountLedgers, "LedgerName", "id");
                }
                catch (Exception)
                {
                    throw;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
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
                entBanks = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 26).ToList();
                entBank = new AccountLedger();
                entBank.id = 0;
                entBank.LedgerName = MessageKeys.MsgAll;
                entBanks.Insert(0, entBank);
                objLib.fnFillCombo(ref cmbBankName, entBanks, "LedgerName", "id");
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
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateStatus()
        {
            entStatsList = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.InstrumentStatus).ToList();
            entStatus = new MasterValue();
            entStatus.id = 0;
            entStatus.Name = MessageKeys.MsgAll;
            entStatsList.Insert(0, entStatus);
            objLib.fnFillCombo(ref cmbStatus, entStatsList, "Name", "id");
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            sFilterCriteria = (radTransactionDate.Checked) ? ("\n" + MessageKeys.MsgTransactionDate) : ("\n" + MessageKeys.MsgChequeDate);
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = (cmbPartyOrSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgName + " = " + cmbPartyOrSupplier.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPartySupplierGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartySupplierGroup + " = " + cmbPartySupplierGroup.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBankName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank + " = " + cmbBankName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbStatus.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgStatus + " = " + cmbStatus.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranch.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
            sFilterCriteria = (radAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgAll) : sFilterCriteria;
            sFilterCriteria = (radPaidCheques.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgPaidCheques) : sFilterCriteria;
            sFilterCriteria = (radReceivedCheques.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgReceivedCheques) : sFilterCriteria;
            sFilterCriteria = (radTransactionDate.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgTransactionDate + " = " + MessageKeys.MsgReceivedCheques) : sFilterCriteria;
            if (radCompanyCurrency.Visible)
            {
                sFilterCriteria = (radCompanyCurrency.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
        }
        #endregion

        #region Form Events
        private void frmChequeRegister_Load(object sender, EventArgs e)
        {
            try
            {
                PopulatePartyandSupplier();
                PopulatePartySupplierGroup();
                PopulateBanks();
                PopulateBranch();
                PopulateStatus();
                radAll.Checked = true;
                radTransactionDate.Checked = true;
                ucrDatePicker.Initialise();
                cmbPartySupplierGroup.Enabled = false;
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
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
                if (chkPartySupplierGroup.Checked)
                {
                    cmbPartySupplierGroup.Enabled = true;
                    cmbPartyOrSupplier.SelectedIndex = 0;
                    cmbPartyOrSupplier.Enabled = false;
                }
                else
                {
                    cmbPartySupplierGroup.Enabled = false;
                    cmbPartySupplierGroup.SelectedIndex = -1;
                    cmbPartyOrSupplier.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private bool frmChequeRegister_atValidate(object source)
        {
            try
            {
                if (chkPartySupplierGroup.Checked && cmbPartySupplierGroup.Text == "") 
                { 
                    errProvider.SetError(cmbPartySupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); 
                    return false; 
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
        private void frmChequeRegister_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptChequeRegister.rdlc";
                string sReportCaption = MessageKeys.MsgChequeRegisterReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                sqlParameters.Add(new SqlParameter("AccountID", cmbPartyOrSupplier.SelectedValue));
                sqlParameters.Add(new SqlParameter("BankID", cmbBankName.SelectedValue));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                sqlParameters.Add(new SqlParameter("Receipt", radReceivedCheques.Checked ? 1 :0));
                sqlParameters.Add(new SqlParameter("Payment", radPaidCheques.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
                sqlParameters.Add(new SqlParameter("ChequeDate", radChequeDate.Checked ? 1 : 0));
                sqlParameters.Add(new SqlParameter("CompanyCurr", radCompanyCurrency.Checked ? 1 : 0));
                SqlHelper sqlh = new SqlHelper();
                ds = sqlh.ExecuteProcedure("SPChequeRegister", sqlParameters);
                ds.Tables[0].TableName = "dsChequeRegister";
                StringBuilder strCondition = new StringBuilder();
                //**CommonSearchingItems**//
                if (chkPartySupplierGroup.Checked && cmbPartySupplierGroup.Text!= string.Empty)
                {
                    strCondition.Append(" PartySupplierGroup = '" + cmbPartySupplierGroup.Text + "'And");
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
                    dt.TableName = "dsChequeRegister";
                    dsNew.Tables.Add(dt);
                    e.DataSource = dsNew;
                }
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        private void frmChequeRegister_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    string Mode = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (Mode)
                    {
                        case "Receipt":
                            BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                            }
                            break;
                        case "Payment":
                            BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankPaymentHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                            }
                            break;
                        case "Sales":
                            SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesHdr != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesHdr.id);
                            }
                            break;
                        case "Purchase":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                            }
                            break;
                    }
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string History = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    switch (History)
                    {
                        case "Receipt":
                            BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankReceiptHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", BankReceiptHDR.id);
                            }
                            break;
                        case "Payment":
                            BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankPaymentHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_BankVoucherHDR_Log", BankPaymentHDR.id);
                            }
                            break;
                        case "Purchase":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", PurchaseHDR.id);
                            }
                            break;
                        case "Sales":
                            SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (salesHdr != null)
                            {
                                aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", salesHdr.id);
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
        private void frmChequeRegister_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptChequeRegister.rdlc";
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
