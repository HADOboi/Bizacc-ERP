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
using atACC.Framework.NepaliDateConversion;

namespace atACC.ANI.Reports
{
    public partial class SalesIntegratedReport : atReportFormBase
    {
        #region Constructor
        public SalesIntegratedReport()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        public int selectedProductID;
        StringBuilder _AnalysisCondition = new StringBuilder();
        StringBuilder _ProductwiseCondition = new StringBuilder();
        atACCContextEntities db;
        CommonLibClasses objLib = new CommonLibClasses();
        ANIHelper aniHelper;
        Branch entBranch;
        Branch entDepot;
        Employee entEmployee;
        AccountLedger entAccountLedger;
        List<AccountLedger> entCashOrParty;
        Agent entAgent;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;

        string _itemDateProduct = "Date & Product";
        string _itemProductDate = "Product & Date";
        string _itemProductGroup = "Product Group";
        string _itemProductBranch = "Product & Branch";
        string _itemProductGroupBranch = "Group & Branch";
        string _itemProductUserfield1Branch = GlobalFunctions.UserField1Caption + " & Branch";
        string _itemProductUserfield2Branch = GlobalFunctions.UserField2Caption + " & Branch";
        string _itemPartyProductDate = "Party-Product & Date";
        string _itemPartyProductWeak = "Party-Product & Weak";
        string _itemPartyProductMonth = "Party-Product & Month";
        string _itemPartyDate = "Party & Date";
        string _itemPartyWeak = "Party & Weak";
        string _itemPartyMonth = "Party & Month";
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                var entSalesHDR = db.SalesHDRs.Select(x => new { VoucherNo = x.VoucherNo, PartysName = x.PartysName, MobileNumber = x.MobileNumber, Remarks = x.Remarks }).ToList();
               
                #region PartyGroup
                if (!GlobalFunctions.GetANISettings((int)ENANISettings.SuppliersInSalesInvoice))
                {
                    var PartyGroups = db.PartyDTLs.Where(x => x.PartyGroup != "").GroupBy(x => x.PartyGroup).Select(y => y.FirstOrDefault()).ToList();
                    cmbPartyGroup.DataSource = PartyGroups;
                    cmbPartyGroup.DisplayMember = "PartyGroup";
                    cmbPartyGroup.SelectedIndex = -1;

                    cmbPartyGroup2.DataSource = new List<PartyDTL>(PartyGroups);
                    cmbPartyGroup2.DisplayMember = "PartyGroup";
                    cmbPartyGroup2.SelectedIndex = -1;
                }
                else
                {
                    ChkPartyGroup.Text = MessageKeys.MsgGroupWise;
                    var SupplierGroup = db.SupplierDTLs.Where(x => x.SupplierGroup != "").Select(x => new { Name = x.SupplierGroup }).ToList();
                    var PartyGroup = db.PartyDTLs.Where(x => x.PartyGroup != "").Select(x => new { Name = x.PartyGroup }).ToList();
                    var PartyandSupplierGroups = SupplierGroup.Union(PartyGroup).ToList();
                    cmbPartyGroup.DataSource = PartyandSupplierGroups;
                    cmbPartyGroup.DisplayMember = "Name";
                    cmbPartyGroup.SelectedIndex = -1;

                    cmbPartyGroup2.DataSource = PartyandSupplierGroups.ToArray().ToList();
                    cmbPartyGroup2.DisplayMember = "Name";
                    cmbPartyGroup2.SelectedIndex = -1;
                }
                #endregion

                #region PartysName
                if (GlobalFunctions.GetANISettings((int)ENANISettings.PartyNameinSalesInvoice))
                {
                    var PartyName = entSalesHDR.Where(x => x.PartysName != null).ToList();
                    txtPartyName.LoadSuggest(PartyName, "PartysName");
                }
                #endregion

                #region MobileNNumber
                if (GlobalFunctions.GetANISettings((int)ENANISettings.ShowMobileNoInSales))
                {
                    var Mobile = entSalesHDR.Where(x => x.MobileNumber != null).ToList();
                    txtMobile.LoadSuggest(Mobile, "MobileNumber");
                }
                #endregion

                #region Remarks
                var Remarks = entSalesHDR.Where(x => x.Remarks != null).ToList();
                txtRemarks.LoadSuggest(Remarks, "Remarks");
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranchName, entBranches, "Name", "id");
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region Depot
                List<Branch> entDepots = aniHelper.GetBranchs((int)GlobalFunctions.LoginLocationID)
                                            .Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot).OrderBy(x => x.Name).ToList();
                entDepot = new Branch();
                entDepot.id = 0;
                entDepot.Code = "0";
                entDepot.Name = MessageKeys.MsgAll;
                entDepots.Insert(0, entDepot);
                objLib.fnFillCombo(ref cmbDepotName, entDepots, "Name", "id");
                objLib.fnFillCombo(ref cmbDepot, entDepots, "Name", "id");
                #endregion

                #region SalesAccount
                List<AccountLedger> entAccountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 45).ToList();
                entAccountLedger = new AccountLedger();
                entAccountLedger.id = 0;
                entAccountLedger.LedgerCode = "0";
                entAccountLedger.LedgerName = MessageKeys.MsgAll;
                entAccountLedgers.Insert(0, entAccountLedger);
                objLib.fnFillCombo(ref cmbSalesAccount, entAccountLedgers, "LedgerName", "id");
                #endregion

                #region Salesman
                //if (GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan))
                {
                    int iUserSalesmanID = db.LoginUsers.Where(x => x.id == GlobalFunctions.LoginUserID).SingleOrDefault().FK_EmployeeID ?? 0;
                    List<Employee> entEmployees = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan &&
                                                                            (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions || x.id == iUserSalesmanID)).ToList();
                    if (!GlobalFunctions.blnUsrBlockEditingofOtherSalesMansTransactions)
                    {
                        entEmployee = new Employee();
                        entEmployee.id = 0;
                        entEmployee.Code = "0";
                        entEmployee.Name = MessageKeys.MsgAll;
                        entEmployees.Insert(0, entEmployee);
                    }

                    objLib.fnFillCombo(ref cmbSalesman, entEmployees, "Name", "id");
                    if (cmbSalesman.Items.Count == 1) cmbSalesman.SelectedIndex = 0;

                    objLib.fnFillCombo(ref cmbSalesman2, new List<Employee> (entEmployees), "Name", "id");
                    if (cmbSalesman2.Items.Count == 1) cmbSalesman2.SelectedIndex = 0;
                }
                #endregion

                #region Agent
                if (GlobalFunctions.GetANISettings((int)ENANISettings.ShowAgentInSales))
                {
                    List<Agent> entAgents = db.Agents.ToList();
                    entAgent = new Agent();
                    entAgent.id = 0;
                    entAgent.Code = "0";
                    entAgent.Name = MessageKeys.MsgAll;
                    entAgents.Insert(0, entAgent);
                    objLib.fnFillCombo(ref cmbAgentName, entAgents, "Name", "id");
                }
                #endregion

                #region SalesType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.ShowSalesType))
                {
                    var entSalesTypes = aniHelper.GetMasterValues(db, ENMasterTypeT4.MTSalesType);
                    var entSalesType = new MasterValue();
                    entSalesType.id = 0;
                    entSalesType.Description = MessageKeys.MsgAll;
                    entSalesTypes.Insert(0, entSalesType);
                    objLib.fnFillCombo(ref cmbSalesType, entSalesTypes, "Description", "id");
                }
                #endregion

                #region Currency
                List<CurrencyHDR> entCurrencys = db.CurrencyHDRs.OrderBy(x=>x.Description).ToList();
                CurrencyHDR entCurrency = new CurrencyHDR();
                entCurrency.id = 0;
                entCurrency.Description = MessageKeys.MsgAll;
                entCurrencys.Insert(0, entCurrency);
                objLib.fnFillCombo(ref cmbCurrency, entCurrencys, "Description", "id");
                #endregion

                #region
                List<MasterValue> consolidatedList = new List<MasterValue>
                {
                    new MasterValue { id = 0, Name = _itemDateProduct },
                    new MasterValue { id = 0, Name = _itemProductDate },
                    new MasterValue { id = 0, Name = _itemProductGroup },

                    new MasterValue { id = 1, Name = _itemProductBranch },
                    new MasterValue { id = 2, Name = _itemProductGroupBranch },
                    new MasterValue { id = 3, Name = _itemProductUserfield1Branch },
                    new MasterValue { id = 4, Name = _itemProductUserfield2Branch },

                    new MasterValue { id = 1, Name = _itemPartyProductDate },
                    new MasterValue { id = 2, Name = _itemPartyProductWeak },
                    new MasterValue { id = 3, Name = _itemPartyProductMonth },

                    new MasterValue { id = 1, Name = _itemPartyDate },
                    new MasterValue { id = 2, Name = _itemPartyWeak },
                    new MasterValue { id = 3, Name = _itemPartyMonth }
                };

                cmbConsolidated.DisplayMember = "Name"; cmbConsolidated.ValueMember = "id";
                cmbConsolidated.DataSource = consolidatedList;
                cmbConsolidated.SelectedIndex = -1;
                #endregion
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
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {
                //**PanelSanctionRequired**//  
                pnlSanctionStatus.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice);

                //**PanelCurrencyOption
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                lblCurrencyName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                cmbCurrency.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
                if (pnlSanctionStatus.Visible == false && pnlCurrencyCriteria.Visible)
                {
                    pnlCurrencyCriteria.Location = pnlSanctionStatus.Location;
                }

                //** PartysName and MobileNumber
                lblPartysName.Enabled = txtPartyName.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.PartyNameinSalesInvoice);
                lblMobile.Enabled = txtMobile.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.ShowMobileNoInSales);

                //**Salesman**//
                lblSalesman.Enabled = cmbSalesman.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan);

                //**SalesType**//
                lblSalesType.Enabled = cmbSalesType.Enabled = GlobalFunctions.GetANISettings((int)ENANISettings.ShowSalesType);

                //**Agent**//
                lblAgent.Visible = cmbAgentName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.ShowAgentInSales);

                //**Batch**//
                lblBatchName.Visible = cmbBatchName.Visible = GlobalFunctions.blnBatch;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ConsolidatedReportFormStyle()
        {
            try
            {
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ClearAllFileds()
        {
            try
            {
                txtParty.Text = txtParty2.Text = "";
                ChkPartyGroup.Checked = ChkPartyGroup2.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtVoucherwise.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgVoucherNumber;
            }
            if (rbtProductwise.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportFormat + " = " + MessageKeys.MsgProduct;
            }
            if (rbtSummary.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgSummary;
            }
            if (rbtDetail.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgDetail;
            }
            if (rbtConsolidated.Checked)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgConsolidated;
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgReportOf + " ";
            sFilterCriteria = (chkSalesInvoice.Checked) ? (sFilterCriteria  + MessageKeys.MsgSalesInvoice + " ") : sFilterCriteria;
            sFilterCriteria = (chkSalesReturn.Checked) ? (sFilterCriteria + ", " + MessageKeys.MsgSalesReturn + " ") : sFilterCriteria;
            sFilterCriteria = (chkPOS.Checked) ? (sFilterCriteria + ", " + MessageKeys.MsgPOS + " ") : sFilterCriteria;
            if (rbtVoucherwise.Checked)
            {
                sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
                sFilterCriteria = (ChkPartyGroup.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbPartyGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtPartyName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartysName + " = " + txtPartyName.Text) : sFilterCriteria;
                sFilterCriteria = (txtMobile.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobile + " = " + txtMobile.Text) : sFilterCriteria;
                sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;
                sFilterCriteria = (cmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepotName.Text) : sFilterCriteria;
                sFilterCriteria = (cmbSalesAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesAccount + " = " + cmbSalesAccount.Text) : sFilterCriteria;
                sFilterCriteria = (cmbSalesType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesType + " = " + cmbSalesType.Text) : sFilterCriteria;
                sFilterCriteria = (cmbCurrency.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + cmbCurrency.Text) : sFilterCriteria;
                sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
            }
            if (rbtProductwise.Checked)
            {
                sFilterCriteria = (txtParty2.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty2.Text) : sFilterCriteria;
                sFilterCriteria = (ChkPartyGroup2.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbPartyGroup2.Text) : sFilterCriteria;
                sFilterCriteria = (radProductwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (radGroupwise.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (radAllProduct.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + MessageKeys.MsgAll) : sFilterCriteria;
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
                sFilterCriteria = (cmbBatchName.Text != MessageKeys.MsgAll && cmbBatchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBatchName + " = " + cmbBatchName.Text) : (sFilterCriteria);
                sFilterCriteria = (cmbBranch.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text) : (sFilterCriteria);
                sFilterCriteria = (cmbDepot.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepot.Text) : (sFilterCriteria);
            }
            if (rbtCompany.Visible)
            {
                sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
            if (pnlSearchByCommon.Visible == true && rbtAll.Checked == false)
            {
                sFilterCriteria = (rbtCreditSales.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCreditSales) : (sFilterCriteria + "\n" + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCashSales);
            }
            if (pnlSanctionStatus.Visible == true && rbtAllForSanctionedOrNot.Checked == false)
            {
                sFilterCriteria = (rbtSanctioned.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSanctioned) : (sFilterCriteria + "\n" + MessageKeys.MsgNotSanctioned);
            }

        }
        #endregion 

        #region Form Events
        private void SalesIntegratedReport_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;
                rbtVoucherwise.Checked = true;
                PopulateCommonSearchingValues();
                PopulateProductGroup();
                PopulateUserFields();
                VisibilityPropertyBasedonSettings();
                ucrDatePicker.Initialise();
                chkSalesInvoice.Checked = chkSalesReturn.Checked = true;
                chkPOS.Visible = GlobalFunctions.blnEnablePOS;
                tabSalesIntegratedReport.SelectedTab = tabVoucherwise;
                grpUserFields.Enabled = cmbProductGroup.Enabled = false;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
                rbtDetail.Enabled = false;
                rbtConsolidated.Enabled = false;
                radAllProduct.Checked = true;
                chkResubmitted.Visible = GlobalFunctions.blnEInvoicingPhase2;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtParty_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), CashList, PartyList, SupplierList);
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
                    e.Handled = true;
                }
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
                ChkPartyGroup.Enabled = true;
                CashList = PartyList = SupplierList = 1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCreditSales_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ChkPartyGroup.Enabled = true;
                CashList = 0;
                PartyList = SupplierList = 1;
                ClearAllFileds();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCashSales_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ClearAllFileds();
                ChkPartyGroup.Enabled = false;
                ChkPartyGroup.Checked = false;
                CashList = 1;
                PartyList = SupplierList = 0;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ChkPartyGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkPartyGroup.Checked == true)
                {
                    cmbPartyGroup.Enabled = true;
                    lblParty.Enabled = false;
                    txtParty.Enabled = false;
                    txtParty.Text = "";
                }
                else
                {
                    cmbPartyGroup.Enabled = false;
                    cmbPartyGroup.SelectedIndex = -1;
                    lblParty.Enabled = true;
                    txtParty.Enabled = true;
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
        private void rbtVoucherwise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtVoucherwise.Checked)
            {
                tabSalesIntegratedReport.SelectedTab = tabVoucherwise;
                rbtDetail.Enabled = false;
                rbtConsolidated.Enabled = false;
                rbtSummary.Checked = true;
            }
            else
            {
                rbtDetail.Enabled = true;
                rbtConsolidated.Enabled = true;
                tabSalesIntegratedReport.SelectedTab = tabProductwise;
            }
        }
        private void radProductwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {                
                cmbProductGroup.SelectedIndex = -1;
                cmbProductGroup.Enabled = false;
                txtProductName.Enabled = true;
                chkUserFieldwise.Checked = chkUserFieldwise.Enabled = false;
                lblBatchName.Enabled = cmbBatchName.Enabled = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radGroupwise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtProductName.Text = "";
                txtProductName.Enabled = false;
                cmbProductGroup.Enabled = true;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radAllProduct_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                cmbProductGroup.Enabled = txtProductName.Enabled = false;
                chkUserFieldwise.Enabled = true;
                lblBatchName.Enabled = cmbBatchName.Enabled = false;
                txtProductName.Text = "";
                cmbProductGroup.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkUserFields_CheckedChanged(object sender, EventArgs e)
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
        #endregion

        #region Framework Events
        private bool SalesIntegratedReport_atValidate(object source)
        {
            try
            {
                FilterCriteria();
                if (ChkPartyGroup.Checked == true && cmbPartyGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbPartyGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (ChkPartyGroup2.Checked == true && cmbPartyGroup2.SelectedValue == null)
                {
                    errProvider.SetError(cmbPartyGroup2, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (!chkSalesInvoice.Checked && !chkPOS.Checked && !chkSalesReturn.Checked && GlobalFunctions.blnEnablePOS)
                {
                    errProvider.SetError(chkSalesInvoice, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
                }
                if (!chkSalesInvoice.Checked && !chkSalesReturn.Checked && !GlobalFunctions.blnEnablePOS)
                {
                    errProvider.SetError(chkSalesInvoice, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
                }
                if (rbtProductwise.Checked && radProductwise.Checked && txtProductName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtProductName, MessageKeys.MsgProductNameMustBeEntered); return false;
                }
                if (rbtProductwise.Checked && radGroupwise.Checked && cmbProductGroup.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
                }
                if (cmbSalesman.Items.Count == 0)
                {
                    errProvider.SetError(cmbSalesman, "The user is not a salesman, and user does not have the privilege to see other salesman's transactions"); return false;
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
        private void SalesIntegratedReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                if (rbtVoucherwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesIntegratedVoucherwiseReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgSalesIntegratedVoucherwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("All", rbtAll.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("AmountFrom", txtAmountFrom.Value));
                    sqlParameters.Add(new SqlParameter("AmountTo", txtAmountTo.Value));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    if(rbtCashSales.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit","1" ));
                    }
                    else if (rbtCreditSales.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "0"));
                    }
                    if(rbtSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned","1" ));
                    }
                    else if(rbtNonSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned","2" ));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned","0" ));
                    }
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text.Trim() == string.Empty ? 0 : txtParty.Tag));
                    sqlParameters.Add(new SqlParameter("PartysName", txtPartyName.Text));
                    sqlParameters.Add(new SqlParameter("MobileNumber", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepotName.Text != string.Empty ? cmbDepotName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("SalesAccount", cmbSalesAccount.Text != string.Empty ? cmbSalesAccount.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("SalesType",cmbSalesType.Text != string.Empty ? cmbSalesType.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("Salesman", cmbSalesman.Text!= string.Empty ? cmbSalesman.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("AgentName", cmbAgentName.Text != string.Empty ? cmbAgentName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("SalesInvoce", chkSalesInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SalesReturn", chkSalesReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("CurrencyID", cmbCurrency.SelectedValue.ToInt32()));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbPartyGroup.Text.Trim() == string.Empty ? "" : cmbPartyGroup.Text));
                    sqlParameters.Add(new SqlParameter("FiscalPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    sqlParameters.Add(new SqlParameter("Resubmitted", chkResubmitted.Checked ? 1 : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesIntegratedReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesIntegratedReportSummary";
                    ds.Tables[1].TableName = "dsIntegratedReportCash";
                    ds.Tables[2].TableName = "dsIntegratedReportBank";
                    if(GlobalFunctions.blnEInvoicingPhase2)
                    {
                        foreach (DataRow item in ds.Tables[0].Rows)
                        {
                            item["ZStatus"] = GlobalFunctions.GetZStatus(item["ZStatus"].ToString2());
                        }
                    }
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtProductwise.Checked == true)
                {
                    if (rbtSummary.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportSummary.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgSalesIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportDetail.rdlc";
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgSalesIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        if (GlobalFunctions.LanguageCulture == "ar-QA")
                        {
                            string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesIntegratedProductwiseReport;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }
                        else
                        {
                            string sReportCaption = MessageKeys.MsgSalesIntegratedProductwiseReport + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                            e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                        }

                        if (cmbConsolidated.Text == _itemDateProduct)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportConsolidated.rdlc";                            
                        }
                        else if (cmbConsolidated.Text == _itemProductDate)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductDateWiseReportConsolidated.rdlc";
                        }
                        else if (cmbConsolidated.Text == _itemProductGroup)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductGroupWiseReportConsolidated.rdlc";
                        }
                        else if (cmbConsolidated.Text == _itemPartyProductDate || cmbConsolidated.Text == _itemPartyProductWeak || cmbConsolidated.Text == _itemPartyProductMonth)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedPartyProductDateWiseReportConsolidated.rdlc";
                        }
                        else if (cmbConsolidated.Text == _itemPartyDate || cmbConsolidated.Text == _itemPartyWeak || cmbConsolidated.Text == _itemPartyMonth)
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedPartyDateWiseReportConsolidated.rdlc";
                        }
                        else
                        {
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedBranchWiseReportConsolidated.rdlc";
                        }
                        
                    }
                    
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty2.Text.Trim() == string.Empty ? 0 : txtParty2.Tag));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbPartyGroup2.Text.Trim() == string.Empty ? "" : cmbPartyGroup2.Text));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() != string.Empty ? txtProductName.Tag : 0 ));
                    sqlParameters.Add(new SqlParameter("GroupID", cmbProductGroup.SelectedValue != null ? cmbProductGroup.SelectedValue : 0));
                    sqlParameters.Add(new SqlParameter("All", radAllProduct.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("BatchID", cmbBatchName.SelectedValue != null ? cmbBatchName.SelectedValue : 0));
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
                    sqlParameters.Add(new SqlParameter("SalesInvoce", chkSalesInvoice.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("POS", chkPOS.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SalesReturn", chkSalesReturn.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    if (rbtCashSales.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "1"));
                    }
                    else if (rbtCreditSales.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("CashOrCredit", "0"));
                    }
                    if (rbtSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "1"));
                    }
                    else if (rbtNonSanctioned.Checked)
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "2"));
                    }
                    else
                    {
                        sqlParameters.Add(new SqlParameter("Sanctioned", "0"));
                    }
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.Text != string.Empty ? cmbBranch.SelectedValue.ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepot.Text != string.Empty ? cmbDepot.SelectedValue.ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));

                    

                    SqlHelper sqlh = new SqlHelper();
                    if (rbtSummary.Checked == true)
                    {
                        ds = sqlh.ExecuteProcedure("SPSalesIntegratedProductWiseReportSummary", sqlParameters);
                        ds.Tables[0].TableName = "dsSPSalesIntegratedProductWiseReportSummary";
                        StringBuilder strCondition = new StringBuilder();
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsSPSalesIntegratedProductWiseReportSummary";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        ds = sqlh.ExecuteProcedure("SPSalesIntegratedProductWiseReportDetail", sqlParameters);
                        ds.Tables[0].TableName = "dsSalesIntegratedProductWiseReportDetail";
                        StringBuilder strCondition = new StringBuilder();
                        DataSet dsNew = new DataSet();
                        DataTable dt = new DataTable();
                        DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                        if (rows.Length > 0)
                        {
                            dt = rows.CopyToDataTable();
                            dt.TableName = "dsSalesIntegratedProductWiseReportDetail";
                            dsNew.Tables.Add(dt);
                            e.DataSource = dsNew;
                        }
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        if (cmbConsolidated.Text == _itemDateProduct || cmbConsolidated.Text == _itemProductDate)
                        {
                            ds = sqlh.ExecuteProcedure("SPSalesIntegratedProductWiseReportConsolidate", sqlParameters);
                            ds.Tables[0].TableName = "dsSalesIntegratedProductWiseReportConsolidate";
                            StringBuilder strCondition = new StringBuilder();
                            DataSet dsNew = new DataSet();
                            DataTable dt = new DataTable();
                            DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                            if (rows.Length > 0)
                            {
                                dt = rows.CopyToDataTable();
                                dt.TableName = "dsSalesIntegratedProductWiseReportConsolidate";
                                dsNew.Tables.Add(dt);
                                e.DataSource = dsNew;
                            }
                        }
                        else if (cmbConsolidated.Text == _itemProductGroup)
                        {
                            ds = sqlh.ExecuteProcedure("SPSalesIntegratedProductGroupWiseReportConsolidate", sqlParameters);
                            ds.Tables[0].TableName = "dsSalesIntegratedProductGroupWiseReportConsolidate";
                            StringBuilder strCondition = new StringBuilder();
                            DataSet dsNew = new DataSet();
                            DataTable dt = new DataTable();
                            DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                            if (rows.Length > 0)
                            {
                                dt = rows.CopyToDataTable();
                                dt.TableName = "dsSalesIntegratedProductGroupWiseReportConsolidate";
                                dsNew.Tables.Add(dt);
                                e.DataSource = dsNew;
                            }
                        }
                        else if (cmbConsolidated.Text == _itemPartyProductDate || cmbConsolidated.Text == _itemPartyProductWeak || cmbConsolidated.Text == _itemPartyProductMonth ||
                            cmbConsolidated.Text == _itemPartyDate || cmbConsolidated.Text == _itemPartyWeak || cmbConsolidated.Text == _itemPartyMonth)
                        {
                            sqlParameters.Add(new SqlParameter("ConsolidatedOn", cmbConsolidated.SelectedValue.ToInt32()));
                            sqlParameters.Add(new SqlParameter("Salesman", cmbSalesman2.Text != string.Empty ? cmbSalesman2.SelectedValue.ToString2().ToInt32() : 0));

                            ds = sqlh.ExecuteProcedure("SPSalesIntegratedPartyProductDateWiseReportConsolidate", sqlParameters);
                            ds.Tables[0].TableName = "dsSalesIntegratedPartyProductDateWiseReportConsolidate";
                            StringBuilder strCondition = new StringBuilder();
                            DataSet dsNew = new DataSet();
                            DataTable dt = new DataTable();
                            DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                            if (rows.Length > 0)
                            {
                                dt = rows.CopyToDataTable();
                                dt.TableName = "dsSalesIntegratedPartyProductDateWiseReportConsolidate";
                                dsNew.Tables.Add(dt);
                                e.DataSource = dsNew;
                            }
                        }
                        
                        else
                        {
                            sqlParameters.Add(new SqlParameter("ConsolidatedOn", cmbConsolidated.SelectedValue.ToInt32()));

                            ds = sqlh.ExecuteProcedure("SPSalesIntegratedBranchWiseReportConsolidate", sqlParameters);
                            ds.Tables[0].TableName = "dsSalesIntegratedBranchWiseReportConsolidate";
                            StringBuilder strCondition = new StringBuilder();
                            DataSet dsNew = new DataSet();
                            DataTable dt = new DataTable();
                            DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                            if (rows.Length > 0)
                            {
                                dt = rows.CopyToDataTable();
                                dt.TableName = "dsSalesIntegratedBranchWiseReportConsolidate";
                                dsNew.Tables.Add(dt);
                                e.DataSource = dsNew;
                            }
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

        private void rbtSummary_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rbtDetail_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void rbtConsolidated_CheckedChanged(object sender, EventArgs e)
        {
            cmbConsolidated.Enabled = rbtConsolidated.Checked;
            if (cmbConsolidated.SelectedIndex == -1) cmbConsolidated.SelectedIndex = 0;
        }

        private void txtParty2_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                PartySearch frm = new PartySearch(e.KeyChar.ToString(), CashList, PartyList, SupplierList);
                frm.StartPosition = FormStartPosition.CenterParent;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtParty2.Text = frm.SelectedPartyName;
                    txtParty2.Tag = frm.SelectedAccountID;
                    txtParty2.SelectAll();
                    e.Handled = true;
                }
                else
                {
                    txtParty2.Text = "";
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ChkPartyGroup2_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkPartyGroup2.Checked == true)
                {
                    cmbPartyGroup2.Enabled = true;
                    lblParty2.Enabled = false;
                    txtParty2.Enabled = false;
                    txtParty2.Text = "";
                }
                else
                {
                    cmbPartyGroup2.Enabled = false;
                    cmbPartyGroup2.SelectedIndex = -1;
                    lblParty2.Enabled = true;
                    txtParty2.Enabled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SalesIntegratedReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    if (transtype == "Sales%20Invoice")
                    {
                       aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, rowid.ToInt32());
                    }
                    else if (transtype == "Sales%20Return")
                    {
                       aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, rowid.ToInt32());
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
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    if (transtype == "Sales%20Invoice")
                    {
                        aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", rowid.ToInt32());
                    }
                    else if (transtype == "Sales%20Return")
                    {
                        aniHelper.ShowHistory("TB_ANI_SalesReturnHDR_Log", rowid.ToInt32());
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
        private void SalesIntegratedReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtVoucherwise.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedReportSummary.rdlc";
                }
                else if (rbtProductwise.Checked == true)
                {
                    if (rbtSummary.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportSummary.rdlc";
                    }
                    else if (rbtDetail.Checked == true)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportDetail.rdlc";
                    }
                    else if (rbtConsolidated.Checked == true)
                    {
                        if(cmbConsolidated.Text == _itemDateProduct)
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductWiseReportConsolidated.rdlc";
                        else if (cmbConsolidated.Text == _itemProductDate)
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductDateWiseReportConsolidated.rdlc";
                        else if (cmbConsolidated.Text == _itemProductGroup)
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedProductGroupWiseReportConsolidated.rdlc";
                        else if (cmbConsolidated.Text == _itemPartyProductDate || cmbConsolidated.Text == _itemPartyProductWeak || cmbConsolidated.Text == _itemPartyProductMonth)
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedPartyProductDateWiseReportConsolidated.rdlc";
                        else if (cmbConsolidated.Text == _itemPartyDate || cmbConsolidated.Text == _itemPartyWeak || cmbConsolidated.Text == _itemPartyMonth)
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedPartyDateWiseReportConsolidated.rdlc";                        
                        else 
                            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesIntegratedBranchWiseReportConsolidated.rdlc";
                        
                    }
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


