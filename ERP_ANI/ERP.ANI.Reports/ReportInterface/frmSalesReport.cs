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
    public partial class frmSalesReport : atReportFormBase
    {
        #region Constructor
        public frmSalesReport()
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
        Branch entDepot;
        Employee entEmployee;
        AccountLedger entAccountLedger;
        Agent entAgent;
        string sFilterCriteria;
        int CashList, PartyList, SupplierList;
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
                }
                #endregion

                #region SupplierGroup
                var SupplierGroups = db.SupplierDTLs.Where(x => x.SupplierGroup != "").GroupBy(x => x.SupplierGroup).Select(y => y.FirstOrDefault()).ToList();
                cmbSupplierGroup.DataSource = SupplierGroups;
                cmbSupplierGroup.DisplayMember = "SupplierGroup";
                cmbSupplierGroup.SelectedIndex = -1;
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
                if (GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan))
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

                #region AnalysisType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    var entAnalysisTypes = db.MasterValues.Where(x => (x.FK_MasterTypeID == (int)ENMasterTypeT4.Projects) || (x.FK_MasterTypeID == (int)ENMasterTypeT4.CostCenter)).ToList();
                    var entAnalysisType = new MasterValue();
                    entAnalysisType.id = 0;
                    entAnalysisType.Description = MessageKeys.MsgAll;
                    entAnalysisTypes.Insert(0, entAnalysisType);
                    objLib.fnFillCombo(ref cmbAnalysisType, entAnalysisTypes, "Description", "id");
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

                #region ProductGroup
                cmbProductGroup.DataSource = db.ProductGroups.OrderBy(x=> x.Name).ToList();
                cmbProductGroup.DisplayMember = "Name";
                cmbProductGroup.ValueMember = "id";
                cmbProductGroup.SelectedIndex = -1;
                #endregion

                #region IMEI
                //List<PurchaseDTL> IMEI = db.PurchaseDTLs.ToList();
                //txtIMEI.LoadSuggest(IMEI, "");
                #endregion

                #region Voucher Number
                txtVoucherNumber.LoadSuggest(entSalesHDR, "VoucherNo");
                #endregion

                #region UserType
                if (GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    || GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) || GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    var entSalesDtl = db.SalesDTLs.Where(x => x.UserType1 != null && x.UserType2 != null && x.UserType3 != null && x.UserType4 != null).
                        Select(x => new { UserType1 = x.UserType1, UserType2 = x.UserType2, UserType3 = x.UserType3, UserType4 = x.UserType4 }).ToList();
                    txtUserType1.LoadSuggest(entSalesDtl, "UserType1");
                    txtUserType2.LoadSuggest(entSalesDtl, "UserType2");
                    txtUserType3.LoadSuggest(entSalesDtl, "UserType3");
                    txtUserType4.LoadSuggest(entSalesDtl, "UserType4");
                }
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetUserTypeCaptions()
        {
            try
            {
                lblUserType1.Text = Common.GlobalFunctions.UserType1Caption;
                lblUserType2.Text = Common.GlobalFunctions.UserType2Caption;
                lblUserType3.Text = Common.GlobalFunctions.UserType3Caption;
                lblUserType4.Text = Common.GlobalFunctions.UserType4Caption;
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
        private void VisibilityPropertyBasedonSettings()
        {
            try
            {
                //**PanelSanctionRequired**//  
                pnlSanctionStatus.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SanctioningRequiredInSalesInvoice); 

                //**PanelCurrencyOption
                pnlCurrencyCriteria.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MultiCurrency);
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
                
                //**Batch*//
                cmbBatchName.Visible = lblBatchName.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.Batch);

                //**AnalysisType Visiblity will check in the rbtDetailed_Checked Changed Event.

                //**UserTypeVisiblity**//
                lblUserType1.Visible = txtUserType1.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType1);
                lblUserType2.Visible = txtUserType2.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType2);
                lblUserType3.Visible = txtUserType3.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType3);
                lblUserType4.Visible = txtUserType4.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.UserType4);

                if (!GlobalFunctions.GetANISettings((int)ENANISettings.UserType1) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType2)
                    && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType3) && !GlobalFunctions.GetANISettings((int)ENANISettings.UserType4))
                {
                    GrpUserTypewise.Visible = false;
                }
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
                txtParty.Text = "";
                ChkPartyGroup.Checked = false;
                cmbProductGroup.SelectedIndex = -1;

                txtSupplier.Text = "";
                ChkSupplierGroup.Checked = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SummaryReportFormStyle()
        {
            try
            {
                pnlForDetail.Visible = false;
                pnlSearchByAdvanced.Enabled = false;
                pnlMain.Enabled = pnlSearchByCommon.Enabled = pnlSanctionStatus.Enabled = pnlCurrencyCriteria.Enabled = true;
                foreach (Control c in GrpUserTypewise.Controls)
                {
                    TextBoxExt textbox = c as TextBoxExt;
                    if (textbox != null)
                    {
                        textbox.Text = "";
                    }
                }
                txtVoucherNumber.Text = "";
                txtProductName.Text = "";
                cmbBatchName.SelectedValue = -1;
                chkProductGroup.Checked = false;
                ChkIMEI.Checked = false;
                lblAnalysisType.Visible = false;
                cmbAnalysisType.Visible = false;
                GrpSupplierWise.Visible = lblShowSupplierWise.Visible = false;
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
                SummaryReportFormStyle();
				pnlSearchByCommon.Enabled = pnlSearchByAdvanced.Enabled = pnlSanctionStatus.Enabled
                    = pnlCurrencyCriteria.Enabled = false;
			}
			catch(Exception)
			{
				throw;
			}
		}
        private void DetailedReportFormStyle()
        {
            try
            {
                pnlForDetail.Visible = true;
                pnlMain.Enabled = pnlSearchByCommon.Enabled = pnlSearchByAdvanced.Enabled = pnlSanctionStatus.Enabled
                    = pnlCurrencyCriteria.Enabled = true;
                rbtProductwise.Checked = true;
                lblVoucherNumber.Visible = txtVoucherNumber.Visible = false;
                if (GlobalFunctions.GetANISettings((int)ENANISettings.EnableTransactionAnalysis))
                {
                    lblAnalysisType.Visible = true;
                    cmbAnalysisType.Visible = true;
                }
                lblShowSupplierWise.Visible = true;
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
                _AnalysisCondition.Clear();
                _ProductwiseCondition.Clear();
                if (cmbAnalysisType.Visible == true && cmbAnalysisType.Text.Trim() != MessageKeys.MsgAll)
                {
                    _AnalysisCondition.Append(" AnalysisType = '" + cmbAnalysisType.Text + "'And");
                }
                if (_AnalysisCondition.ToString() != string.Empty)
                {
                    _AnalysisCondition.Remove(_AnalysisCondition.ToString().Length - 3, 3);
                }
                if (txtProductName.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" ProductName = '" + txtProductName.Text + "'And");
                }
                if (cmbBatchName.Visible == true && cmbBatchName.Text.Trim() != MessageKeys.MsgAll && cmbBatchName.Text.Trim() != "")
                {
                    _ProductwiseCondition.Append(" BatchName = '" + cmbBatchName.Text + "'And");
                }
                if (txtIMEI.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" IMEI = '" + txtIMEI.Text + "'And");
                }

                //UserTypes
                if (txtUserType1.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserType1 = '" + txtUserType1.Text + "'And");
                }
                if (txtUserType2.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserType2 = '" + txtUserType2.Text + "'And");
                }
                if (txtUserType3.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserType3 = '" + txtUserType3.Text + "'And");
                }
                if (txtUserType4.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserType4 = '" + txtUserType4.Text + "'And");
                }

                //UserFields
                if (cmbUserField1.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField1 = '" + cmbUserField1.Text + "'And");
                }
                if (cmbUserField2.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField2 = '" + cmbUserField2.Text + "'And");
                }
                if (cmbUserField3.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField3 = '" + cmbUserField3.Text + "'And");
                }
                if (cmbUserField4.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField4 = '" + cmbUserField4.Text + "'And");
                }
                if (cmbUserField5.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField5 = '" + cmbUserField5.Text + "'And");
                }
                if (cmbUserField6.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField6 = '" + cmbUserField6.Text + "'And");
                }
                if (cmbUserField7.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField7 = '" + cmbUserField7.Text + "'And");
                }
                if (cmbUserField8.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField8 = '" + cmbUserField8.Text + "'And");
                }
                if (cmbUserField9.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField9 = '" + cmbUserField9.Text + "'And");
                }
                if (cmbUserField10.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" UserField10 = '" + cmbUserField10.Text + "'And");
                }

                if (!ChkSupplierGroup.Checked && txtSupplier.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" SupplierName = '" + txtSupplier.Text + "'And");
                }
                if (ChkSupplierGroup.Checked && cmbSupplierGroup.Text.Trim() != string.Empty)
                {
                    _ProductwiseCondition.Append(" SupplierGroup = '" + cmbSupplierGroup.Text + "'And");
                }

                if (_ProductwiseCondition.ToString() != string.Empty)
                {
                    _ProductwiseCondition.Remove(_ProductwiseCondition.ToString().Length - 3, 3);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtSummarised.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgSummary;
            }
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgDetail;
            }
            if (radConsol.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgReportStyle + " = " + MessageKeys.MsgConsolidated;
            }
            if (ucrDatePicker.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucrDatePicker.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDate.ToShortDateString();
            }

            sFilterCriteria = (txtParty.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgParty + " = " + txtParty.Text) : sFilterCriteria;
            sFilterCriteria = (cmbPartyGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgPartyGroup + " = " + cmbPartyGroup.Text) : sFilterCriteria;
            sFilterCriteria = (txtMobile.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgMobileNumber + " = " + txtMobile.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text;
            sFilterCriteria = (cmbDepotName.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgDepot + " = " + cmbDepotName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesAccount.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesAccount + " = " + cmbSalesAccount.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesman.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesman + " = " + cmbSalesman.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSalesType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesType + " = " + cmbSalesType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgentName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgentName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAnalysisType.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAnalysis + " = " + cmbAnalysisType.Text) : sFilterCriteria;
            sFilterCriteria = (txtAmountTo.Text != "0") ? (sFilterCriteria + "\n" + MessageKeys.MsgAmountBetween + txtAmountFrom.Text + MessageKeys.MsgAnd + txtAmountTo.Text) : sFilterCriteria;
            if (rbtDetailed.Checked)
            {
                sFilterCriteria = (txtProductName.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProduct + " = " + txtProductName.Text) : sFilterCriteria;
                sFilterCriteria = (cmbBatchName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgBatch + " = " + cmbBatchName.Text) : sFilterCriteria;
                sFilterCriteria = (txtIMEI.Text.Trim() != "") ? (sFilterCriteria + "\n" + "IMEI = " + txtIMEI.Text) : sFilterCriteria;
                sFilterCriteria = (cmbProductGroup.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgProductGroup + " = " + cmbProductGroup.Text) : sFilterCriteria;
                sFilterCriteria = (txtVoucherNumber.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNumber.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType1.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType1 + " = " + txtUserType1.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType2.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType2 + " = " + txtUserType2.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType3.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType3 + " = " + txtUserType3.Text) : sFilterCriteria;
                sFilterCriteria = (txtUserType4.Text.Trim() != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgUserType4 + " = " + txtUserType4.Text) : sFilterCriteria;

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

                sFilterCriteria = (!ChkSupplierGroup.Checked && txtSupplier.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplier + " = " + txtSupplier.Text) : sFilterCriteria;
                sFilterCriteria = (ChkSupplierGroup.Checked && cmbSupplierGroup.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgSupplierGroup + " = " + cmbSupplierGroup.Text) : sFilterCriteria;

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
        private void ClearUserFields()
        {
            foreach (Control item in grpUserFields.Controls)
            {
                if (item is ComboBoxExt ext)
                    ext.SelectedIndex = -1;
            }
        }
        #endregion 

        #region Form Events
        private void frmSalesReport_Load(object sender, EventArgs e)
        {
            try
            {
                CashList = PartyList = SupplierList = 1;
                ChkPartyGroup.Enabled = true;
                rbtSummarised.Checked = true;
                SummaryReportFormStyle();
                PopulateCommonSearchingValues();
                SetUserTypeCaptions();
                VisibilityPropertyBasedonSettings();
                PopulateUserFields();
                ucrDatePicker.Initialise();
                WindowState = FormWindowState.Normal;
                
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
                if(ex.InnerException!=null)
                {
                    atMessageBox.Show(ex.InnerException.Message);
                    
                }
                if (ex.StackTrace != null)
                {
                    atMessageBox.Show(ex.StackTrace);
                }
            }
        }
        private void radSum_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked)
                {
                    SummaryReportFormStyle();
                }
                else if (rbtDetailed.Checked)
                {
                    DetailedReportFormStyle();
                }
				else if(radConsol.Checked)
				{
					ConsolidatedReportFormStyle();
				}
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtDetailed_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked)
                {
                    SummaryReportFormStyle();
                }
                else if (rbtDetailed.Checked)
                {
                    DetailedReportFormStyle();
                }
                else if (radConsol.Checked)
                {
                    ConsolidatedReportFormStyle();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAll_CheckedChanged(object sender, EventArgs e) //**Credit Or Cash**//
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
        private void rbtProductwise_CheckedChanged(object sender, EventArgs e) //**Product wise Or Voucherno wise**//
        {
            try
            {
                GrpProductwise.Visible = true;
                lblVoucherNumber.Visible = txtVoucherNumber.Visible = false;
                txtVoucherNumber.Text = "";

                grpUserFields.Visible = true;
                lblShowSupplierWise.Visible = true;

            }
            catch (Exception)
            {
                throw;
            }
        }

        private void rbtVoucherNowise_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                GrpProductwise.Visible = false;
                lblVoucherNumber.Visible = txtVoucherNumber.Visible = true;
                ChkIMEI.Checked = false;
                chkProductGroup.Checked = false;
                txtProductName.Text = "";
                cmbBatchName.SelectedValue = -1;
                grpUserFields.Visible = false;
                GrpSupplierWise.Visible = lblShowSupplierWise.Visible = false;
                ClearUserFields();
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
        private void ChkIMEI_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (ChkIMEI.Checked == true)
                {
                    txtIMEI.Enabled = true;
                }
                else
                {
                    txtIMEI.Enabled = false;
                    txtIMEI.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkProductGroup_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                if (chkProductGroup.Checked == true)
                {
                    cmbProductGroup.Enabled = true;
                    pnlProduct.Enabled = false;
                    ChkIMEI.Checked = false;
                    txtProductName.Text = "";
                    cmbBatchName.SelectedIndex = -1;
                }
                else
                {
                    cmbProductGroup.Enabled = false;
                    cmbProductGroup.SelectedIndex = -1;
                    pnlProduct.Enabled = true;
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
        
        private void frmSalesReport_KeyDown(object sender, KeyEventArgs e)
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

        private void ChkSupplierGroup_CheckedChanged(object sender, EventArgs e)
        {
            if (ChkSupplierGroup.Checked == true)
            {
                cmbSupplierGroup.Enabled = true;
                lblSupplier.Enabled = false;
                txtSupplier.Enabled = false;
                txtSupplier.Text = "";
            }
            else
            {
                cmbSupplierGroup.Enabled = false;
                cmbSupplierGroup.SelectedIndex = -1;
                lblSupplier.Enabled = true;
                txtSupplier.Enabled = true;
            }
        }

        private void txtSupplier_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
            {
                return;
            }
            SupplierSearch frm = new SupplierSearch(e.KeyChar.ToString(), CashList, SupplierList, SupplierList);
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtSupplier.Text = frm.SelectedSupplierName;
                txtSupplier.Tag = frm.SelectedAccountID;
                txtSupplier.SelectAll();
                e.Handled = true;
            }
            else
            {
                txtSupplier.Text = "";
                e.Handled = true;
            }
        }
        #endregion

        #region Framework Events
        private bool frmSalesReport_atValidate(object source)
        {
            try
            {
                if (ChkPartyGroup.Checked == true && cmbPartyGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbPartyGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (ChkSupplierGroup.Checked == true && cmbSupplierGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbSupplierGroup, MessageKeys.MsgGroupNameMustBeChoosen); return false;
                }
                if (chkProductGroup.Checked == true && cmbProductGroup.SelectedValue == null)
                {
                    errProvider.SetError(cmbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); return false;
                }
                if (cmbSalesman.Items.Count == 0 && GlobalFunctions.GetANISettings((int)ENANISettings.SalesBySalesMan))
                {
                    errProvider.SetError(cmbSalesman,"The user is not a salesman, and user does not have the privilege to see other salesman's transactions"); return false;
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
        private void frmSalesReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportSummary.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesReportSummary;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgSalesReportSummary +" " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbPartyGroup.Text.Trim() == string.Empty ? "" : cmbPartyGroup.Text));
                    sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportSummary", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportSummary";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (rbtDetailed.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesReportDetail;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgSalesReportDetail + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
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
                    sqlParameters.Add(new SqlParameter("PartyID", txtParty.Text.Trim() == string.Empty ? 0 : txtParty.Tag));
                    sqlParameters.Add(new SqlParameter("PartysName", txtPartyName.Text));
                    sqlParameters.Add(new SqlParameter("MobileNumber", txtMobile.Text));
                    sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("DepoID", cmbDepotName.Text != string.Empty ? cmbDepotName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("SalesAccount", cmbSalesAccount.Text != string.Empty ? cmbSalesAccount.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("SalesType", cmbSalesType.Text != string.Empty ? cmbSalesType.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("Salesman", cmbSalesman.Text != string.Empty ? cmbSalesman.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("AgentName", cmbAgentName.Text != string.Empty ? cmbAgentName.SelectedValue.ToString2().ToInt32() : 0));
                    sqlParameters.Add(new SqlParameter("VoucherNo", txtVoucherNumber.Text));
                    sqlParameters.Add(new SqlParameter("ProductID", txtProductName.Text.Trim() == "" ? -1 : txtProductName.Tag.ToString2().ToInt32()));
                    sqlParameters.Add(new SqlParameter("BatchID", cmbBatchName.Text.Trim() == "" || cmbBatchName.Text.Trim() == MessageKeys.MsgAll ? -1 : cmbBatchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", cmbProductGroup.Text.Trim() == "" ? 1 : cmbProductGroup.SelectedValue.ToString2().ToInt32())); //**If Select Non should select Master
                    sqlParameters.Add(new SqlParameter("usertype1", txtUserType1.Text));
                    sqlParameters.Add(new SqlParameter("usertype2", txtUserType2.Text));
                    sqlParameters.Add(new SqlParameter("usertype3", txtUserType3.Text));
                    sqlParameters.Add(new SqlParameter("usertype4", txtUserType4.Text));
                    sqlParameters.Add(new SqlParameter("AnalysisType", cmbAnalysisType.Text.Trim() == "" || cmbAnalysisType.Text.Trim() == MessageKeys.MsgAll ? -1 : cmbAnalysisType.SelectedValue.ToInt32()));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("PartySupplierGroup", cmbPartyGroup.Text.Trim() == string.Empty ? "" : cmbPartyGroup.Text));
                    sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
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
                    sqlParameters.Add(new SqlParameter("SupplierGroup", cmbSupplierGroup.Text.Trim()));
                    sqlParameters.Add(new SqlParameter("SupplierID", txtSupplier.Text.Trim() == string.Empty ? 0 : txtSupplier.Tag));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportDetail", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportDetail";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
                else if (radConsol.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportConsolidated.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSalesReportConsolidated;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgSalesReportConsolidated + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                    DataSet ds = new DataSet();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
                    sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                    sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.Text != string.Empty ? cmbBranchName.SelectedValue.ToString2().ToInt32() : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportConsolidated", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportConsolidated";
                    StringBuilder strCondition = new StringBuilder();
                    //**CommonSearchingItems**//
                    DataSet dsNew = new DataSet();
                    DataTable dt = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(strCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dt = rows.CopyToDataTable();
                        dt.TableName = "dsSalesReportConsolidated";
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
        private void frmSalesReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
        {
            try
            {
                string sVoucherNo = e.Parameters["VoucherNo"].Values[0].ToString();
                string sComCur = e.Parameters["ComCur"].Values[0].ToString();
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters;
                SqlHelper sqlh;
                if (e.DataSourceNames[0] == "dsSalesReportDetailSub")
                {
                    string sProductGroupID = e.Parameters["ProductGroupID"].Values[0].ToString();
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ProductGroupID", sProductGroupID));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlParameters.Add(new SqlParameter("MultiQty", GlobalFunctions.blnMultiQtyColumnInTransactions));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportDetailSub", sqlParameters);
                    StringBuilder strCondition = new StringBuilder();
                    DataSet dsProductDetail = new DataSet();
                    DataTable dtPrdDtl = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_ProductwiseCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtPrdDtl = rows.CopyToDataTable();
                    }
                    dtPrdDtl.TableName = "dsSalesReportDetailSub";
                    dsProductDetail.Tables.Add(dtPrdDtl);
                    ReportDataSource rds = new ReportDataSource("dsSalesReportDetailSub", dsProductDetail.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dsSalesReportAnalysisSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportAnalysisSub", sqlParameters);
                    DataSet dsAnalysis = new DataSet();
                    DataTable dtAnalysis = new DataTable();
                    DataRow[] rows = ds.Tables[0].Select(_AnalysisCondition.ToString());
                    if (rows.Length > 0)
                    {
                        dtAnalysis = rows.CopyToDataTable();
                    }
                    dtAnalysis.TableName = "dsSalesReportAnalysisSub";
                    dsAnalysis.Tables.Add(dtAnalysis);
                    ReportDataSource rds = new ReportDataSource("dsSalesReportAnalysisSub", dsAnalysis.Tables[0]);
                    e.DataSources.Add(rds);
                }
                else if (e.DataSourceNames[0] == "dsSalesReportAdjustmentSub")
                {
                    sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("VoucherNo", sVoucherNo));
                    sqlParameters.Add(new SqlParameter("ComCur", sComCur));
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPSalesReportAdjustmentSub", sqlParameters);
                    ds.Tables[0].TableName = "dsSalesReportAdjustmentSub";
                    ReportDataSource rds1 = new ReportDataSource("dsSalesReportAdjustmentSub", ds.Tables[0]);
                    e.DataSources.Add(rds1);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }

        private void frmSalesReport_Shown(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
        }

        private void lblShowSupplierWise_Click(object sender, EventArgs e)
        {
            GrpSupplierWise.Visible = !GrpSupplierWise.Visible;
        }

        private void radConsol_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void frmSalesReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, rowid.ToInt32());
                }
                else if (link.Authority == "history")
                {
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string rowid = param[1];
                    ANIHelper aniHelper = new ANIHelper();
                    aniHelper.ShowHistory("TB_ANI_SalesHDR_Log", rowid.ToInt32());
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.HyperLinkClick);
                return;
            }
        }
        private void frmSalesReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked == true)
                {
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportSummary.rdlc";
                }
                else if (rbtDetailed.Checked == true)
                {
                    SetSubReportConditions();
                    e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportDetail.rdlc";
                }
				else if (radConsol.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptSalesReportConsolidated.rdlc";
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
