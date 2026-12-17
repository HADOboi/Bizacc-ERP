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
namespace atACC.ANI.Reports
{
    public partial class AuditLogReportView : atReportFormBase
    {
        #region Constructor
        public AuditLogReportView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region PrivateVariable
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        Branch entBranch;
        LoginUser entLoginUser;
        List<Branch> entBranches;
        List<LoginUser> entLoginUsers;
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBranch()
        {
            try
            {
                entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateLoginUser()
        {
            try
            {
                entLoginUsers = db.LoginUsers.ToList();
                entLoginUser = new LoginUser();
                entLoginUser.id = 0;
                entLoginUser.UserName = MessageKeys.MsgAll;
                entLoginUsers.Insert(0, entLoginUser);
                objLib.fnFillCombo(ref cmbLoginUser, entLoginUsers, "UserName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonMasters()
        {
            try
            {
                TabAuditLog.SelectedTab = tabMasters;
                chkSelectAll.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonTransaction()
        {
            try
            {
                TabAuditLog.SelectedTab = tabTransaction;
                chkSelectAll.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowCheckBoxBasedOnSettings()
        {
            try
            {
                //**Masters**//
                chkAgent.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.ShowAgentInSales);
                chkBudget.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Budget);
                chkBatch.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);
                chkServiceGroup.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Service);
                chkService.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Service);

                //**Transaction*//
                chkPurchaseOrder.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.PurchaseOrder);
                chkPurchaseEstimation.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.PurchaseEstimation);
                chkMaterialReceipt.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.MaterialReceipt);
                chkSalesOrder.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SalesOrder);
                chkSalesEstimation.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SalesEstimation);
                chkDeliveryNote.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.DeliveryNote);
                chkPOS.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.POS);
                chkCounterSales.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.CounterSales);
                chkFloorSales.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.FloorSales);
                cgrpService.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.Service);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            try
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
                
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgActionType + "\n";
                sFilterCriteria = (chkAdd.Checked) ? (sFilterCriteria + MessageKeys.MsgAdd + " ") : sFilterCriteria;
                sFilterCriteria = (chkUpdate.Checked) ? (sFilterCriteria + MessageKeys.MsgUpdate + " ") : sFilterCriteria;
                sFilterCriteria = (chkDelete.Checked) ? (sFilterCriteria + MessageKeys.MsgDelete) : sFilterCriteria;
                if (rbtMasters.Checked)
                {
                    if (chkSelectAll.Checked != true)
                    {
                        sFilterCriteria = (chkSupplier.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier) : sFilterCriteria;
                        sFilterCriteria = (chkParty.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty) : sFilterCriteria;
                        sFilterCriteria = (chkBank.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBank) : sFilterCriteria;
                        sFilterCriteria = (chkEmployee.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmployee) : sFilterCriteria;
                        sFilterCriteria = (chkChartOfAccounts.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgChartOfAccounts) : sFilterCriteria;
                        sFilterCriteria = (chkBranch.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch) : sFilterCriteria;
                        sFilterCriteria = (chkSlab.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSlab) : sFilterCriteria;
                        sFilterCriteria = (chkAgent.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent) : sFilterCriteria;
                        sFilterCriteria = (chkBudget.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBudget) : sFilterCriteria;
                        sFilterCriteria = (chkProductGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup) : sFilterCriteria;
                        sFilterCriteria = (chkProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct) : sFilterCriteria;
                        sFilterCriteria = (chkBatch.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch) : sFilterCriteria;
                        sFilterCriteria = (chkServiceGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceGroup) : sFilterCriteria;
                        sFilterCriteria = (chkService.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgService) : sFilterCriteria;
                    }
                    else
                    {
                        sFilterCriteria = (chkSelectAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearch + " = " + MessageKeys.MsgAll) : sFilterCriteria;
                    }
                }
                else if (rbtTransaction.Checked)
                {
                    if (chkSelectAll.Checked != true)
                    {
                        sFilterCriteria = (chkCashReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashReceipt) : sFilterCriteria;
                        sFilterCriteria = (chkCashPayment.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCashPayment) : sFilterCriteria;
                        sFilterCriteria = (chkBankReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBankReceipt) : sFilterCriteria;
                        sFilterCriteria = (chkBankPayment.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgBankPayment) : sFilterCriteria;
                        sFilterCriteria = (chkOpeningBalance.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningBalance) : sFilterCriteria;
                        sFilterCriteria = (chkJournalEntry.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgJournalEntry) : sFilterCriteria;
                        sFilterCriteria = (chkCreditNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCreditNote) : sFilterCriteria;
                        sFilterCriteria = (chkDebitNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDebitNote) : sFilterCriteria;
                        sFilterCriteria = (chkExcess.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgExcess) : sFilterCriteria;
                        sFilterCriteria = (chkShortage.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgShortage) : sFilterCriteria;
                        sFilterCriteria = (chkDamage.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDamage) : sFilterCriteria;
                        sFilterCriteria = (chkOpeningStock.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgOpeningStock) : sFilterCriteria;
                        sFilterCriteria = (chkServicePurchase.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServicePurchase) : sFilterCriteria;
                        sFilterCriteria = (chkServicePurchaseOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServicePurchaseOrder) : sFilterCriteria;
                        sFilterCriteria = (chkServiceSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceSales) : sFilterCriteria;
                        sFilterCriteria = (chkServiceSalesOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgServiceSalesOrder) : sFilterCriteria;
                        sFilterCriteria = (chkPurchaseInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseInvoice) : sFilterCriteria;
                        sFilterCriteria = (chkPurchaseReturn.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseReturn) : sFilterCriteria;
                        sFilterCriteria = (chkPurchaseOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseOrder) : sFilterCriteria;
                        sFilterCriteria = (chkPurchaseEstimation.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPurchaseEstimation) : sFilterCriteria;
                        sFilterCriteria = (chkMaterialReceipt.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgMaterialReceipt) : sFilterCriteria;
                        sFilterCriteria = (chkSalesInvoice.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesInvoice) : sFilterCriteria;
                        sFilterCriteria = (chkSalesReturn.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesReturn) : sFilterCriteria;
                        sFilterCriteria = (chkSalesOrder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesOrder) : sFilterCriteria;
                        sFilterCriteria = (chkSalesEstimation.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesEstimation) : sFilterCriteria;
                        sFilterCriteria = (chkDeliveryNote.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgDeliveryNote) : sFilterCriteria;
                        sFilterCriteria = (chkFloorSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgFloorSales) : sFilterCriteria;
                        sFilterCriteria = (chkCounterSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCounterSales) : sFilterCriteria;
                        sFilterCriteria = (chkPOS.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPOS) : sFilterCriteria;
                    }
                    else
                    {
                        sFilterCriteria = (chkSelectAll.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearch + " = " + MessageKeys.MsgAll) : sFilterCriteria;
                    }
                }
                sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : sFilterCriteria;
                sFilterCriteria = (cmbLoginUser.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgLoginUser + " = " + cmbLoginUser.Text) : sFilterCriteria;
                
            }
            catch
            {
                throw;
            }
        }
        #endregion

        #region FormEvents
        private void AuditLogReportView_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateBranch();
                PopulateLoginUser();
                SelectButtonMasters();
                ShowCheckBoxBasedOnSettings();
                ucrDatePicker.Initialise();
                cgrpVouchers.Checked = false;
                cgrpJournalEntry.Checked = false;
                cgrpInventory.Checked = false;
                cgrpService.Checked = false;
                cgrpPurchase.Checked = false;
                cgrpSales.Checked = false;
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkSelectAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (TabAuditLog.SelectedTab == tabMasters)
                {
                    if (chkSelectAll.Checked==true)
                    {
                        foreach (Control c in grpMasters.Controls)
                        {
                            atCheckBox CheckBox = c as atCheckBox;
                            CheckBox.Checked =CheckBox.Enabled;
                        }
                        grpMasters.Enabled = false;
                    }
                    else if (chkSelectAll.Checked==false)
                    {
                        foreach (Control c in grpMasters.Controls)
                        {
                            atCheckBox CheckBox = c as atCheckBox;
                            CheckBox.Checked = false;
                        }
                        grpMasters.Enabled = true;
                    }
                }
                else if (TabAuditLog.SelectedTab == tabTransaction)
                {
                    if (chkSelectAll.Checked)
                    {
                        cgrpVouchers.Checked = true;
                        cgrpJournalEntry.Checked = true;
                        cgrpInventory.Checked = true;
                        cgrpService.Checked = cgrpService.Enabled;
                        cgrpPurchase.Checked = true;
                        cgrpSales.Checked = true;

                        cgrpVouchers.Enabled = false;
                        cgrpJournalEntry.Enabled = false;
                        cgrpInventory.Enabled = false;
                        cgrpPurchase.Enabled = false;
                        cgrpSales.Enabled = false;
                    }
                    else
                    {
                        cgrpVouchers.Checked = false;
                        cgrpJournalEntry.Checked = false;
                        cgrpInventory.Checked = false;
                        cgrpService.Checked = false;
                        cgrpPurchase.Checked = false;
                        cgrpSales.Checked = false;

                        cgrpVouchers.Enabled = true;
                        cgrpJournalEntry.Enabled = true;
                        cgrpInventory.Enabled = true;
                        cgrpPurchase.Enabled = true;
                        cgrpSales.Enabled = true;
                    }
                }     
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpVouchers_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpVouchers.Checked;
            }
            catch (Exception)
            {  
                throw;
            }
        }
        private void cgrpJournalEntry_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpJournalEntry.Checked;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpInventory_CheckedChanged(object childControl)
        {
            try
            {
                ((atCheckBox)childControl).Checked = cgrpInventory.Checked;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpService_CheckedChanged(object childControl)
        {
            try
            {
                if (((atCheckBox)childControl).Enabled)
                {
                    ((atCheckBox)childControl).Checked = cgrpService.Checked;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpPurchase_CheckedChanged(object childControl)
        {
            try
            {
                if(((atCheckBox)childControl).Enabled)
                {
                ((atCheckBox)childControl).Checked = cgrpPurchase.Checked;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cgrpSales_CheckedChanged(object childControl)
        {
            try
            {
                if (((atCheckBox)childControl).Enabled)
                {
                    ((atCheckBox)childControl).Checked = cgrpSales.Checked;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtMasters_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SelectButtonMasters();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtTransaction_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                SelectButtonTransaction();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnMasters_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonMasters();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonTransaction();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region FrameworkEvents
        private bool AuditLogReportView_atValidate(object source)
        {
            try
            {
                if (chkAdd.Checked == false && chkUpdate.Checked == false && chkDelete.Checked == false)
                {
                    errProvider.SetError(lblActionType, MessageKeys.MsgAtleastOneOptionMustBeSelected);
                    return false;
                }
                return true;
            }
            catch (Exception ex )
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void AuditLogReportView_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (TabAuditLog.SelectedTab == tabMasters)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAuditLogMasters.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAuditLogReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgAuditLogReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("Sup", chkSupplier.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Pty", chkParty.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("bnk", chkBank.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Emp", chkEmployee.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Acc", chkChartOfAccounts.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Br", chkBranch.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Ag", chkAgent.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Bud", chkBudget.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Slab", chkSlab.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Pg", chkProductGroup.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("pdt", chkProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Bth", chkBatch.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Sg", chkServiceGroup.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Ser", chkService.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Add", chkAdd.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Update", chkUpdate.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Delete", chkDelete.Checked ? 1 : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPAuditLogMasters", sqlParameters);
                    ds.Tables[0].TableName = "dsAuditLogMasters";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (cmbBranch.Text.Trim() != string.Empty && cmbBranch.Text.Trim() !=MessageKeys.MsgAll)
                    {
                        strCondition.Append(" Branch = '" + cmbBranch.Text + "'And");
                    }
                    if (cmbLoginUser.Text.Trim() != string.Empty && cmbLoginUser.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" UserName = '" + cmbLoginUser.Text + "'And");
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
                        dt.TableName = "dsAuditLogMasters";
                        dsNew.Tables.Add(dt);
                        e.DataSource = dsNew;
                    }
                }
                else if (TabAuditLog.SelectedTab == tabTransaction)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAuditLogTransactions.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAuditLogReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgAuditLogReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgTo + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("CR", chkCashReceipt.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CP", chkCashPayment.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BR", chkBankReceipt.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BP", chkBankPayment.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("EX", chkExcess.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SH", chkShortage.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("DG", chkDamage.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("OS", chkOpeningStock.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("OB", chkOpeningBalance.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("JE", chkJournalEntry.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CN", chkCreditNote.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("DN", chkDebitNote.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PI", chkPurchaseInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PR", chkPurchaseReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PE", chkPurchaseEstimation.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PO", chkPurchaseOrder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("MR", chkMaterialReceipt.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SI", chkSalesInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SR", chkSalesReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SE", chkSalesEstimation.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SO", chkSalesOrder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("DRN", chkDeliveryNote.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("FS", chkFloorSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CS", chkCounterSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SVP", chkServicePurchase.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SVPO", chkServicePurchaseOrder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SVS", chkServiceSales.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SVSO", chkServiceSalesOrder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Add", chkAdd.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Update", chkUpdate.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("Delete", chkDelete.Checked ? 1 : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPAuditLogTransactions", sqlParameters);
                    ds.Tables[0].TableName = "dsAuditLogTransactions";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    if (cmbBranch.Text.Trim() != string.Empty && cmbBranch.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" Branch = '" + cmbBranch.Text + "'And");
                    }
                    if (cmbLoginUser.Text.Trim() != string.Empty && cmbLoginUser.Text.Trim() != MessageKeys.MsgAll)
                    {
                        strCondition.Append(" UserName = '" + cmbLoginUser.Text + "'And");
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
                        dt.TableName = "dsAuditLogTransactions";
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
        private void frmAuditLogReportView_atHyperLinkClick(object sender, Microsoft.Reporting.WinForms.HyperlinkEventArgs e)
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
                        case "CashReceipt":
                            CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CashReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CashReceiptView, CashReceiptHDR.id);
                            }
                            break;
                        case "CashPayment":
                            CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CashPaymentHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CashPaymentView, CashPaymentHDR.id);
                            }
                            break;
                        case "BankReceipt":
                            BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
                            }
                            break;
                        case "BankPayment":
                            BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (BankPaymentHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
                            }
                            break;
                        case "OpeningBalance":
                            OpeningBalanceHDR OpeningBalanceHDR = db.OpeningBalanceHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (OpeningBalanceHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_OpeningBalance, OpeningBalanceHDR.id);
                            }
                            break;
                        case "JournalEntry":
                            JournalEntryHDR JournalentryHDR = db.JournalEntryHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (JournalentryHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_JournalEntryView, JournalentryHDR.id);
                            }
                            break;
                        case "CreditNote":
                            CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CreditnoteHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CreditNoteView, CreditnoteHDR.id);
                            }
                            break;
                        case "DebitNote":
                            DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DebitNoteHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DebitNoteView, DebitNoteHDR.id);
                            }
                            break;
                        case "PurchaseInvoice":
                            PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
                            }
                            break;
                        case "PurchaseReturn":
                            PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (PurchaseReturnHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
                            }
                            break;
                        case "SalesInvoice":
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
                        case "FloorSales":
                            FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (FloorSalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
                            }
                            break;
                        case "CounterSales":
                            CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (CounterSalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
                            }
                            break;
                        //case "POS":
                        //    POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
                        //    if (POSHDR != null)
                        //    {
                        //        aniHelper.DrillDownTransaction(EnContextID.ANI_POS, POSHDR.id);
                        //    }
                        //    break;
                        case "OpeningStock":
                            OpeningStockHDR OpeningStockHDR = db.OpeningStockHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (OpeningStockHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_OpeningStockView, OpeningStockHDR.id);
                            }
                            break;
                        case "Excess":
                            ExcessHDR ExcessHDR = db.ExcessHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ExcessHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ExcessView, ExcessHDR.id);
                            }
                            break;
                        case "Shortage":
                            ShortageHDR ShortageHDR = db.ShortageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ShortageHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ShortageView, ShortageHDR.id);
                            }
                            break;
                        case "Damage":
                            DamageHDR DamageHDR = db.DamageHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DamageHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DamageView, DamageHDR.id);
                            }
                            break;
                        case "MaterialReceipt":
                            MaterialReceiptHDR MaterialReceiptHDR = db.MaterialReceiptHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (MaterialReceiptHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_MaterialReceipt, MaterialReceiptHDR.id);
                            }
                            break;
                        case "DeliveryNote":
                            DeliveryNoteHDR DeliveryNoteHDR = db.DeliveryNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (DeliveryNoteHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_DeliveryNote, DeliveryNoteHDR.id);
                            }
                            break;
                        case "ServicePurchase":
                            ServicePurchaseHDR ServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ServicePurchaseHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_srvPurchaseInvoice, ServicePurchaseHDR.id);
                            }
                            break;
                        case "ServiceSales":
                            ServiceSalesHDR ServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ServiceSalesHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, ServiceSalesHDR.id);
                            }
                            break;
                        case "ServicePurchaseOrder":
                            ServicePurchaseOrderHDR ServicePurchaseOrderHDR = db.ServicePurchaseOrderHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ServicePurchaseOrderHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CheckListServicePurchaseOrer, ServicePurchaseOrderHDR.id);
                            }
                            break;
                        case "ServiceSalesOrder":
                            ServiceSalesOrderHDR ServiceSalesOrderHDR = db.ServiceSalesOrderHDRs.Where(x => x.id == irowid).SingleOrDefault();
                            if (ServiceSalesOrderHDR != null)
                            {
                                aniHelper.DrillDownTransaction(EnContextID.ANI_CheckListServiceSalesOrder, ServiceSalesOrderHDR.id);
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
        private void AuditLogReportView_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (TabAuditLog.SelectedTab == tabMasters)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAuditLogMasters.rdlc";
                }
                else if (TabAuditLog.SelectedTab == tabTransaction)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptAuditLogTransactions.rdlc";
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
