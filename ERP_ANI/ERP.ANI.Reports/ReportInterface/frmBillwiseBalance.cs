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
using System.Data.EntityClient;

namespace atACC.ANI.Reports
{
	public partial class frmBillwiseBalance : atReportFormBase
	{
		#region PrivateVariables
		atACCContextEntities db;
		ANIHelper aniHelper;
		ToolTip tooltip;		
		CommonLibClasses objLib = new CommonLibClasses();
		List<AccountLedger> entAccountLedgers;
        string sFilterCriteria;
		List<TotalBillBalance> totalBalances;
		#endregion

		#region Constructor
		public frmBillwiseBalance()
		{
			InitializeComponent();
			db = atContext.CreateContext();
			aniHelper = new ANIHelper();
            
		}
		#endregion

		#region Control Evets
		private void radLed_CheckedChanged(object sender, EventArgs e)
		{
			grpled.Enabled = true;
			grpAccGrp.Enabled = false;
		}
		private void radGrp_CheckedChanged(object sender, EventArgs e)
		{
			grpled.Enabled = false;
            cmbLedgerName.SelectedIndex = -1;
			grpAccGrp.Enabled = true;
		}
		private void radAll_CheckedChanged(object sender, EventArgs e)
		{
			grpled.Enabled = false;
			grpAccGrp.Enabled = false;
            cmbLedgerName.SelectedIndex = -1;
            pnlSalesAndPurchase.Enabled = false; radallsiandpi.Checked = true;
		}
		private void cmbLedgerName_SelectedValueChanged(object sender, EventArgs e)
		{
			if (chkJobCard.Visible)
			{
				PopulateJobCard(cmbLedgerName.SelectedValue.ToInt32());
			}
		}
		#endregion

		#region Form Events
		private void frmBillwiseBalance_Load(object sender, EventArgs e)
		{
			PopulateAccountGroup();
			PopulateAccountLedger();
            PopulateBranch();
            PopulateSalesmanorServiceman();
			grpSalemanOrServiceman.Enabled = false;
			grpServiceJobCardWise.Enabled = false;
			grpServiceJobCardWise.Visible = IsServiceModuleEnabled();
			chkJobCard.Visible = grpServiceJobCardWise.Visible;
			grpled.Enabled = true;
			grpAccGrp.Enabled = false;
			ucrDatePicker.Initialise();
			chkVoucherDateOnly.Checked = true;
			ucrDatePicker.ShowAllButton();

            //**ToolTip Section**//
            tooltip = new ToolTip();
            tooltip.SetToolTip(cmbLedgerName, MessageKeys.MsgAccountName.GetMsg());
			tooltip.SetToolTip(cmbAccGrp, MessageKeys.MsgChooseAccount.GetMsg());
			tooltip.SetToolTip(radAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting.GetMsg());
			//GlobalFunctions.ApplyComboBoxStyle(cmbAccGrp);
		}
		private bool frmBillwiseBalance_atValidate(object source)
		{
            if (radLed.Checked == true && cmbLedgerName.Text.Trim() == "")
			{
                errProvider.SetError(cmbLedgerName, MessageKeys.MsgLedgerNameMustBeChoosen);
				return false;
			}
            if (radGrp.Checked == true && cmbAccGrp.Text == "")
            {
                errProvider.SetError(cmbAccGrp, MessageKeys.MsgGroupMustBeSelected);
                return false;
            }
            if (chkSalesman.Checked ==true && cmbSalesman.Text.Trim() == "")
            {
                errProvider.SetError(cmbSalesman, MessageKeys.MsgSalesManMustBeSelected);
                cmbSalesman.Focus();
                return false;
            }
			return true;
		}
        private void chkSalesman_CheckedChanged(object sender, EventArgs e)
        {
            if (chkSalesman.Checked)
            {
                grpSalemanOrServiceman.Enabled = true;
            }
            else 
            {
                grpSalemanOrServiceman.Enabled = false;
                cmbSalesman.SelectedIndex = -1;
            }
        }
		private void chkJobCard_CheckedChanged(object sender, EventArgs e)
		{
			grpServiceJobCardWise.Enabled = chkJobCard.Checked;
		}
		#endregion

		#region PopulateEvents
		private void PopulateAccountGroup()
		{
			List<AccountGroup> mvAccountGroups = aniHelper.GetAccountGroups((int) ENAccountGroups.Creditors).Union(aniHelper.GetAccountGroups((int) ENAccountGroups.Debtors)).ToList();
			objLib = new CommonLibClasses();
			objLib.fnFillCombo(ref cmbAccGrp, mvAccountGroups, "GroupName", "id");
			cmbAccGrp.SelectedValue = 1;
		}
		private void PopulateAccountLedger()
		{
			entAccountLedgers = aniHelper.GetPartyorSuppierEntity(db) ;
            objLib.fnFillCombo(ref cmbLedgerName, entAccountLedgers, "LedgerName", "id");
			cmbLedgerName.SelectedIndex = -1;
		}
        private void PopulateBranch()
        {
            try
            {
                List<Branch> mvBranchs = ANIHelper.GetLoginBranches();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cmbBranchName, mvBranchs, "Name", "id");
                //cmbBranchName.SelectedIndex = 1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSalesmanorServiceman()
        {
            try
            {
                List<Employee> entEmployees = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan || x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ServiceMan).ToList();
                objLib.fnFillCombo(ref cmbSalesman, entEmployees, "Name", "id");
                cmbSalesman.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void PopulateJobCard(int iPartyID)
		{
			try
			{
				List<ServiceEntry> entServEntry = db.ServiceEntries.Where(x=> x.FK_CashorParty == iPartyID).ToList();
				objLib.fnFillCombo(ref cmbJobCardNo, entServEntry, "JobCardNo", "id");
				cmbJobCardNo.SelectedIndex = -1;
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
            sFilterCriteria = (cmbLedgerName.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgLedger + " = " + cmbLedgerName.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAccGrp.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgAccountGroup + " = " + cmbAccGrp.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBranchName.Text != "") ? (sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranchName.Text) : sFilterCriteria;
            sFilterCriteria = (chkBranchUnder.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludeSubbranches) : sFilterCriteria;
            sFilterCriteria = (chkSalesman.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgSalesmanOrServiceman) : sFilterCriteria;
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;
            sFilterCriteria = (chkVoucherDateOnly.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherDateOnly) : sFilterCriteria;
			sFilterCriteria = (chkJobCard.Checked) ? (sFilterCriteria + "\n" + "Job Card = " + cmbJobCardNo.Text) : sFilterCriteria;
        }
		private bool IsServiceModuleEnabled()
        {
			Module entServiceSystem = db.Modules.Where(x => x.id == 4).FirstOrDefault();
			return entServiceSystem.status.GetValueOrDefault();
		}
		#endregion

		#region Framework Events
		private void frmBillwiseBalance_atPreviewClick(object source, PreviewClickEventArgs e)
		{
			try
			{
                FilterCriteria();
				if(radLed.Checked)
				{
                    if (rbtFormat1.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillWiseBalanceSummaryReport.rdlc";
                    }
                    else if (rbtFormat2.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillwiseBalanceStatement.rdlc";
                    }
					if(GlobalFunctions.LanguageCulture == "ar-QA")
					{
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbLedgerName.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBillWiseBalanceReport;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
					else
					{
                        string sReportCaption = MessageKeys.MsgBillWiseBalanceReport + " " + MessageKeys.MsgOf + " " + cmbLedgerName.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
					DataSet ds = new DataSet();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("FK_AccountID", radLed.Checked ? cmbLedgerName.SelectedValue : 0));
					sqlParameters.Add(new SqlParameter("IncludePDC", chkPDC.Checked));
                    sqlParameters.Add(new SqlParameter("IncludeOB", ChkOB.Checked));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("VoucherOnly", chkVoucherDateOnly.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("SalesmanID", chkSalesman.Checked ? cmbSalesman.SelectedValue : 0));
					sqlParameters.Add(new SqlParameter("AllorSalesorPurchase", radallsiandpi.Checked ? 0:(radsi.Checked?1:2)));
					sqlParameters.Add(new SqlParameter("JobCardNo", chkJobCard.Checked ? cmbJobCardNo.Text : ""));
					SqlHelper sqlh = new SqlHelper();
                    if (rbtFormat1.Checked)
                    {
                        ds = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccount", sqlParameters);
                        ds.Tables[0].TableName = "dsBillWiseBalanceSummary";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
							if(!ChkOB.Checked)
							{
								DataRow dr = ds.Tables[0].AsEnumerable().Where(x => x["TransactionChar"].ToString2().Contains("Opening Balance")).FirstOrDefault();
								if (dr != null)
									ds.Tables[0].Rows.Remove(dr);
                            }
                            e.DataSource = ds;
                        }
                    }
                    else if (rbtFormat2.Checked)
                    {
                        string sPDC = chkPDC.Checked ? "1" : "0";
                        e.reportParameters.Add(new atReportParameter("PDC", sPDC));
                        ds = sqlh.ExecuteProcedure("SPBillwiseBalanceStatement", sqlParameters);
                        ds.Tables[0].TableName = "dsLedgerDetails";
                        ds.Tables[1].TableName = "dsBillwiseBalanceStatement";
                        ds.Tables[2].TableName = "dsPDC";
                        if (ds.Tables[0].Rows.Count > 0)
                        {
                            e.DataSource = ds;
                        }
                        if (ds.Tables[1].Rows.Count > 1)
                        {
                            e.DataSource = ds;
                        }
                        if (ds.Tables[2].Rows.Count > 1)
                        {
                            e.DataSource = ds;
                        }
                    }
				}
				else if(radGrp.Checked == true || radAll.Checked == true)
				{
					if (rbtFormat1.Checked)
					{
						e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillWiseBalanceSummaryReportGroupSingle.rdlc";
					}
					else if (rbtFormat2.Checked)
					{
						e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillwiseBalanceStatementHDR.rdlc";
						string sPDC = chkPDC.Checked ? "1" : "0";
						e.reportParameters.Add(new atReportParameter("PDC", sPDC));
					}
					if (radGrp.Checked == true)
					{
						if (GlobalFunctions.LanguageCulture == "ar-QA")
						{
							string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbAccGrp.Text + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBillWiseBalanceReport;
							e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
						}
						else
						{
							string sReportCaption = MessageKeys.MsgBillWiseBalanceReport + " " + MessageKeys.MsgOf + " " + cmbAccGrp.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
							e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
						}
					}
					else
					{
						if (GlobalFunctions.LanguageCulture == "ar-QA")
						{
							string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgAll + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgBillWiseBalanceReport;
							e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
						}
						else
						{
							string sReportCaption = MessageKeys.MsgBillWiseBalanceReport + " " + MessageKeys.MsgOf + " " + MessageKeys.MsgAll + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
							e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
						}
					}
					e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));

					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
					sqlParameters.Add(new SqlParameter("AccGroupID", radAll.Checked ? 0 : cmbAccGrp.SelectedValue.ToInt32()));
					sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
					sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
					sqlParameters.Add(new SqlParameter("SalesmanID", chkSalesman.Checked ? cmbSalesman.SelectedValue : 0));

					SqlHelper sqlh = new SqlHelper();
					DataTable dtLeds = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccountGroupSingle", sqlParameters).Tables[0];

					progressBar.Maximum = dtLeds.Rows.Count;
					progressBar.Value = 0;
					progressBar.Visible = true;

					DataSet ds = new DataSet();
					ds.Tables.Add(new DataTable { TableName = "dsBillWiseBalanceSummary" });

                    foreach (DataRow dr in dtLeds.Rows)
                    {
                        sqlParameters = new List<SqlParameter>
                        {
                            new SqlParameter("FromDate", ucrDatePicker.FromDate),
                            new SqlParameter("ToDate", ucrDatePicker.ToDate),
                            new SqlParameter("FK_AccountID", dr[0].ToString()),
                            new SqlParameter("IncludePDC", chkPDC.Checked),
                            new SqlParameter("IncludeOB", ChkOB.Checked),
                            new SqlParameter("BranchID", cmbBranchName.SelectedValue),
                            new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0),
                            new SqlParameter("VoucherOnly", chkVoucherDateOnly.Checked ? 1 : 0),
                            new SqlParameter("SalesmanID", chkSalesman.Checked ? cmbSalesman.SelectedValue : 0),
                            new SqlParameter("AllorSalesorPurchase", radallsiandpi.Checked ? 0 : (radsi.Checked ? 1 : 2)),
                            new SqlParameter("JobCardNo", chkJobCard.Checked ? cmbJobCardNo.Text : "")
                        };

						DataTable dt = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccount", sqlParameters).Tables[0];

                        if (dt.Rows.Count > 0)
                            ds.Tables[0].Merge(dt);


                        progressBar.Value++;
                        progressBar.Refresh();
                        if (progressBar.Value % 100 == 0)
                            Application.DoEvents();
                    }

					if (ds.Tables[0].Rows.Count > 0)
					{
						e.DataSource = ds;
					}
					totalBalances = new List<TotalBillBalance>();
					progressBar.Visible = false;

				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Preview);
				return;
			}
		}
		private void frmBillwiseBalance_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
		{
			try
			{
				if (rbtFormat1.Checked)
				{
					DataSet ds = new DataSet();
					SqlHelper sqlh;
					if (e.DataSourceNames[0] == "dsBillWiseBalanceSummarySub")
					{
						string sTransactionFrom = e.Parameters["FromDate"].Values[0].ToString();
						string sTransactionTo = e.Parameters["ToDate"].Values[0].ToString();
						string sAccountID = e.Parameters["FK_AccountID"].Values[0].ToString();
						string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
						string sBranchUnder = e.Parameters["BranchUnder"].Values[0].ToString();
						string sVoucherOnly = e.Parameters["VoucherOnly"].Values[0].ToString();
						string sSalesmanID = e.Parameters["SalesmanID"].Values[0].ToString();

						List<SqlParameter> sqlParameters;
						{
							sqlParameters = new List<SqlParameter>();
							sqlParameters.Add(new SqlParameter("FromDate", sTransactionFrom.toDateTime()));
							sqlParameters.Add(new SqlParameter("ToDate", sTransactionTo.toDateTime()));
							sqlParameters.Add(new SqlParameter("FK_AccountID", sAccountID.ToInt32()));
							sqlParameters.Add(new SqlParameter("IncludePDC", chkPDC.Checked));
							sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
							sqlParameters.Add(new SqlParameter("BranchUnder", sBranchUnder));
							sqlParameters.Add(new SqlParameter("VoucherOnly", sVoucherOnly));
							sqlParameters.Add(new SqlParameter("SalesmanID", sSalesmanID));
							sqlParameters.Add(new SqlParameter("AllorSalesorPurchase", radallsiandpi.Checked ? 0 : (radsi.Checked ? 1 : 2)));
						};
						sqlh = new SqlHelper();
						ds = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccount", sqlParameters);
						ds.Tables[0].TableName = "dsBillWiseBalanceSummarySub";
						ReportDataSource rds = new ReportDataSource("dsBillWiseBalanceSummarySub", ds.Tables[0]);
						if (ds.Tables[0].Rows.Count > 0 && !ChkOB.Checked)
						{
                            DataRow dr = ds.Tables[0].AsEnumerable().Where(x => x["TransactionChar"].ToString2().Contains("Opening Balance")).FirstOrDefault();
                            if (dr != null) ds.Tables[0].Rows.Remove(dr);
                        }
						e.DataSources.Add(rds);

						int iAccountID = sAccountID.ToInt32();
						totalBalances.RemoveAll(x => x.AccountID == iAccountID);
						totalBalances.Add(new TotalBillBalance()
						{
							AccountID = iAccountID,
							Amount = ds.Tables[0].Compute("Sum(Amount)", "").ToString2().ToDecimal(),
							CreditNote = ds.Tables[0].Compute("Sum(CreditNote)", "").ToString2().ToDecimal(),
							Returned = ds.Tables[0].Compute("Sum(Returned)", "").ToString2().ToDecimal(),
							Discount = ds.Tables[0].Compute("Sum(Discount)", "").ToString2().ToDecimal(),
							Payment = ds.Tables[0].Compute("Sum(Payment)", "").ToString2().ToDecimal(),
							Balance = ds.Tables[0].Compute("Sum(Balance)", "").ToString2().ToDecimal()
						});

					}
					else if (e.DataSourceNames[0] == "dsBillWiseBalanceOfAccountGroupTotal")
					{
						sqlh = new SqlHelper();
						DataTable dt = sqlh.FillData("Select 0 Amount, 0 CreditNote, 0 Returned, 0 Discount,0 Payment, 0 Balance where 1=2");
						dt.TableName = "dsBillWiseBalanceOfAccountGroupTotal";
						dt.Rows.Add(
							totalBalances.Sum(x => x.Amount),
							totalBalances.Sum(x => x.CreditNote),
							totalBalances.Sum(x => x.Returned),
							totalBalances.Sum(x => x.Discount),
							totalBalances.Sum(x => x.Payment),
							totalBalances.Sum(x => x.Balance)
							);
						ReportDataSource rds = new ReportDataSource("dsBillWiseBalanceOfAccountGroupTotal", dt);
						e.DataSources.Add(rds);
					}
				}
                else if (rbtFormat2.Checked)
                {
					string sTransactionFrom = e.Parameters["FromDate"].Values[0].ToString();
					string sTransactionTo = e.Parameters["ToDate"].Values[0].ToString();
					string sAccountID = e.Parameters["FK_AccountID"].Values[0].ToString();
					string sBranchID = e.Parameters["BranchID"].Values[0].ToString();
					string sBranchUnder = e.Parameters["BranchUnder"].Values[0].ToString();
					string sVoucherOnly = e.Parameters["VoucherOnly"].Values[0].ToString();
					string sSalesmanID = e.Parameters["SalesmanID"].Values[0].ToString();

					DataSet ds = new DataSet();
                    DataTable dt = new DataTable();
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    sqlParameters.Add(new SqlParameter("FromDate", sTransactionFrom.toDateTime()));
                    sqlParameters.Add(new SqlParameter("ToDate", sTransactionTo.toDateTime()));
                    sqlParameters.Add(new SqlParameter("FK_AccountID", sAccountID.ToInt32()));
                    sqlParameters.Add(new SqlParameter("IncludePDC", chkPDC.Checked));
                    sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    sqlParameters.Add(new SqlParameter("BranchUnder", sBranchUnder));
                    sqlParameters.Add(new SqlParameter("VoucherOnly", sVoucherOnly));
                    sqlParameters.Add(new SqlParameter("SalesmanID", sSalesmanID));
					sqlParameters.Add(new SqlParameter("AllorSalesorPurchase", radallsiandpi.Checked ? 0 : (radsi.Checked ? 1 : 2)));
					SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("SPBillwiseBalanceStatement", sqlParameters);
                    ds.Tables[0].TableName = "dsLedgerDetails";
                    ds.Tables[1].TableName = "dsBillwiseBalanceStatement";
                    ds.Tables[2].TableName = "dsPDC";
                    ReportDataSource rds = new ReportDataSource("dsLedgerDetails", ds.Tables[0]);
                    ReportDataSource rds1 = new ReportDataSource("dsBillwiseBalanceStatement", ds.Tables[1]);
                    ReportDataSource rds2 = new ReportDataSource("dsPDC", ds.Tables[2]);
                    e.DataSources.Add(rds);
                    e.DataSources.Add(rds1);
                    e.DataSources.Add(rds2);
                }
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.SubReportProcess);
				return;
			}
		}
		private void frmBillwiseBalance_atHyperLinkClick(object sender, HyperlinkEventArgs e)
		{
			try
			{
				Uri link = new Uri(e.Hyperlink);
				if(link.Authority == "ataccplus")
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
					aniHelper.DrillDownTransactionFromID(transtype, irowid);
					//switch(transtype)
					//{
					//	case "CR":
					//		CashHDR CashReceiptHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(CashReceiptHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_CashReceiptView, CashReceiptHDR.id);
					//		}
					//		break;
					//	case "CP":
					//		CashHDR CashPaymentHDR = db.CashHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(CashPaymentHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_CashPaymentView, CashPaymentHDR.id);
					//		}
					//		break;
     //                   case "BR":
     //                       BankVoucherHDR BankReceiptHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
     //                       if (BankReceiptHDR != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, BankReceiptHDR.id);
     //                       }
     //                       break;
     //                   case "BP":
     //                       BankVoucherHDR BankPaymentHDR = db.BankVoucherHDRs.Where(x => x.id == irowid).SingleOrDefault();
     //                       if (BankPaymentHDR != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_BankPaymentView, BankPaymentHDR.id);
     //                       }
     //                       break;
					//	case "JP":
					//		OpeningBalanceHDR OpeningBalanceHDR = db.OpeningBalanceHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(OpeningBalanceHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_OpeningBalance, OpeningBalanceHDR.id);
					//		}
					//		break;
					//	case "JE":
					//		JournalEntryHDR JournalentryHDR = db.JournalEntryHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(JournalentryHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_JournalEntryView, JournalentryHDR.id);
					//		}
					//		break;
					//	case "CN":
					//		CreditNoteHDR CreditnoteHDR = db.CreditNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(CreditnoteHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_CreditNoteView, CreditnoteHDR.id);
					//		}
					//		break;
					//	case "DR":
					//		DebitNoteHDR DebitNoteHDR = db.DebitNoteHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(DebitNoteHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_DebitNoteView, DebitNoteHDR.id);
					//		}
					//		break;
					//	case "PI":
					//		PurchaseHDR PurchaseHDR = db.PurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(PurchaseHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, PurchaseHDR.id);
					//		}
					//		break;
					//	case "PR":
					//		PurchaseReturnHDR PurchaseReturnHDR = db.PurchaseReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(PurchaseReturnHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, PurchaseReturnHDR.id);
					//		}
					//		break;
					//	case "SI":
					//		SalesHDR salesHdr = db.SalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(salesHdr != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesHdr.id);
					//		}
					//		break;
					//	case "SR":
					//		SalesReturnHDR salesReturnHdr = db.SalesReturnHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(salesReturnHdr != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_SalesReturn, salesReturnHdr.id);
					//		}
					//		break;
					//	case "FS":
					//		FloorSalesHDR FloorSalesHDR = db.FloorSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(FloorSalesHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_FloorSales, FloorSalesHDR.id);
					//		}
					//		break;
					//	case "CS":
					//		CounterSalesHDR CounterSalesHDR = db.CounterSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(CounterSalesHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_CounterSales, CounterSalesHDR.id);
					//		}
					//		break;
					//	case "POS":
					//		POSHDR POSHDR = db.POSHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(POSHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_POS, POSHDR.id);
					//		}
					//		break;
					//	case "SVPI":
					//		ServicePurchaseHDR ServicePurchaseHDR = db.ServicePurchaseHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(ServicePurchaseHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_Service, ServicePurchaseHDR.id);
					//		}
					//		break;
					//	case "SVSI":
					//		ServiceSalesHDR ServiceSalesHDR = db.ServiceSalesHDRs.Where(x => x.id == irowid).SingleOrDefault();
					//		if(ServiceSalesHDR != null)
					//		{
					//			aniHelper.DrillDownTransaction(EnContextID.ANI_ServiceSalesInvoiceView, ServiceSalesHDR.id);
					//		}
					//		break;

     //                   case "PI-PAY":
     //                       PurchaseHDR Purchasepay = db.PurchaseHDRs.Where(x => x.FK_PaymentVoucherHDRID == irowid).SingleOrDefault();
     //                       if (Purchasepay != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchasepay.id);
     //                       }
     //                       break;
     //                   case "PI-AG-COM":
     //                       PurchaseHDR Purchaseagcom = db.PurchaseHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == irowid).SingleOrDefault();
     //                       if (Purchaseagcom != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, Purchaseagcom.id);
     //                       }
     //                       break;
     //                   case "SI-PAY":
     //                       SalesHDR salespay = db.SalesHDRs.Where(x => x.FK_PaymentVoucherHDRID == irowid).SingleOrDefault();
     //                       if (salespay != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, salespay.id);
     //                       }
     //                       break;
     //                   case "SI-AG-COM":
     //                       SalesHDR salesagcom = db.SalesHDRs.Where(x => x.FK_AgentCommissionVoucherHDRID == irowid).SingleOrDefault();
     //                       if (salesagcom != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, salesagcom.id);
     //                       }
     //                       break;
     //                   case "SI-SM-COM":
     //                       SalesHDR salescom = db.SalesHDRs.Where(x => x.FK_SalesmanCommissionVoucherHDRID == irowid).SingleOrDefault();
     //                       if (salescom != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, salescom.id);
     //                       }
     //                       break;
     //                   case "ADV-PAY":
     //                       AdvanceorLoanHDR advance = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == irowid).SingleOrDefault();
     //                       if (advance != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.PRS_AdvanceView, advance.id);
     //                       }
     //                       break;
     //                   case "LON-PAY":
     //                       AdvanceorLoanHDR loan = db.AdvanceorLoanHDRs.Where(x => x.FK_VoucherHdrID == irowid).SingleOrDefault();
     //                       if (loan != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.PRS_LoanView, loan.id);
     //                       }
     //                       break;
     //                   case "SAL_PRO":
     //                       SalaryProcessingHDR salpro = db.SalaryProcessingHDRs.Where(x => x.FK_VoucherHdrID == irowid).SingleOrDefault();
     //                       if (salpro != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.PRS_SalaryProcessingView, salpro.id);
     //                       }
     //                       break;
     //                   case "SAL_PAY":
     //                       SalaryPaymentHDR salpay = db.SalaryPaymentHDRs.Where(x => x.FK_VoucherHdrID == irowid).SingleOrDefault();
     //                       if (salpay != null)
     //                       {
     //                           aniHelper.DrillDownTransaction(EnContextID.PRS_SalaryPaymentView, salpay.id);
     //                       }
     //                       break;
						
					//}
				}
				else if(link.Authority == "history")
				{
					//e.Cancel = true;
					//char[] sep = new char[] { '=' };
					//var param = link.Query.Split(sep);
					//string rowid = param[1];
					//ANIHelper aniHelper = new ANIHelper();
					//aniHelper.ShowHistory("TB_ANI_PurchaseHDR_Log", rowid.ToInt32());
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.HyperLinkClick);
				return;
			}
		}
		private void frmBillwiseBalance_atDesignClick(object source, DesignClickEventArgs e)
		{
			try
			{
				if(radLed.Checked)
				{
                    if (rbtFormat1.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillWiseBalanceSummaryReport.rdlc";
                    }
                    else if (rbtFormat2.Checked)
                    {
                        e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillwiseBalanceStatement.rdlc";
                    }
				}
				else if(radGrp.Checked == true || radAll.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ANI.Reports\\rptBillWiseBalanceSummaryReportGroupSingle.rdlc";					
				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.DesignClick);
				return;
			}
		}

        #endregion

        
    }
}
