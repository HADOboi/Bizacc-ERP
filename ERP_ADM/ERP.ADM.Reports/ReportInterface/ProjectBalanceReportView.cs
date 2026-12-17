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

namespace atACC.ADM.Reports
{
	public partial class ProjectBalanceReportView : atReportFormBase
	{
		#region PrivateVariables
		atACCContextEntities db;
		ANIHelper aniHelper;
		ToolTip tooltip;		
		CommonLibClasses objLib = new CommonLibClasses();
		List<AccountLedger> entAccountLedgers;
        string sFilterCriteria;
		#endregion

		#region Constructor
		public ProjectBalanceReportView()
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
            chkProject.Enabled = true;
        }
		private void radGrp_CheckedChanged(object sender, EventArgs e)
		{
			grpled.Enabled = false;
            cmbLedgerName.SelectedIndex = -1;
			grpAccGrp.Enabled = true;
            chkProject.Enabled = false;
        }
		private void radAll_CheckedChanged(object sender, EventArgs e)
		{
			grpled.Enabled = false;
			grpAccGrp.Enabled = false;
            cmbLedgerName.SelectedIndex = -1;
		}
		private void cmbLedgerName_SelectedValueChanged(object sender, EventArgs e)
		{
            if (chkProject.Visible)
            {
                PopulateProjects(cmbLedgerName.SelectedValue.ToInt32());
            }
        }
		#endregion

		#region Form Events
		private void ProjectBalanceReport_Load(object sender, EventArgs e)
		{
			PopulateAccountGroup();
			PopulateAccountLedger();
            PopulateBranch();

			grpProjectWise.Enabled = false;

			grpled.Enabled = true;
			grpAccGrp.Enabled = false;
			ucrDatePicker.Initialise();
			ucrDatePicker.ShowAllButton();

            //**ToolTip Section**//
            tooltip = new ToolTip();
            tooltip.SetToolTip(cmbLedgerName, MessageKeys.MsgAccountName.GetMsg());
			tooltip.SetToolTip(cmbAccGrp, MessageKeys.MsgChooseAccount.GetMsg());
			tooltip.SetToolTip(radAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting.GetMsg());
			//GlobalFunctions.ApplyComboBoxStyle(cmbAccGrp);
		}
		private bool ProjectBalanceReport_atValidate(object source)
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

			return true;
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
        
		private void PopulateProjects(int iLedID)
		{
			try
			{
                List<Project> entProjects = db.Projects.Where(x=> x.OwnerAccountID == iLedID).OrderBy(x => x.PlannedStartDate).ToList();
                cmbProjects.DataSource = entProjects;
                cmbProjects.DisplayMember = "ProjectName";
                cmbProjects.ValueMember = "id";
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
            sFilterCriteria = (chkPDC.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgIncludedPostDatedCheques) : sFilterCriteria;
            sFilterCriteria = (chkProject.Checked) ? (sFilterCriteria + "\n" + "Project = " + cmbProjects.Text) : sFilterCriteria;
        }

		#endregion

		#region Framework Events
		private void ProjectBalanceReport_atPreviewClick(object source, PreviewClickEventArgs e)
		{
			try
			{
                FilterCriteria();
				if(radLed.Checked)
				{
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectBalanceReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
					{
                        string sReportCaption = MessageKeys.MsgPeriod + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgBetween + " " + cmbLedgerName.Text + " " + MessageKeys.MsgOf + " " + " Project Balance Report";
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
					else
					{
                        string sReportCaption = "Project Balance Report" + " " + MessageKeys.MsgOf + " " + cmbLedgerName.Text + " " + MessageKeys.MsgBetween + " " + ucrDatePicker.FromDateString + " " + MessageKeys.MsgAnd + " " + ucrDatePicker.ToDateString + " " + MessageKeys.MsgPeriod;
						e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
					}
                    e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
					DataSet ds = new DataSet();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("FromDate", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("ToDate", ucrDatePicker.ToDate));
                    sqlParameters.Add(new SqlParameter("FK_AccountID", radLed.Checked ? cmbLedgerName.SelectedValue : 0));
					sqlParameters.Add(new SqlParameter("IncludePDC", chkPDC.Checked));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));
                    sqlParameters.Add(new SqlParameter("ProjectID", chkProject.Checked ?  cmbProjects.SelectedValue : 0));
                    SqlHelper sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("Sp_GetProjectBalanceOfAccount", sqlParameters);
                    ds.Tables[0].TableName = "dsProjectBalanceReport";
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        e.DataSource = ds;
                    }
                }
				else if(radGrp.Checked == true || radAll.Checked == true)
				{
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBillWiseBalanceSummaryReportOfAccountGroup.rdlc";
                    if (radGrp.Checked == true)
					{
						if(GlobalFunctions.LanguageCulture == "ar-QA")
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
						if(GlobalFunctions.LanguageCulture == "ar-QA")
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
					DataSet ds = new DataSet();
					DataTable dt = new DataTable();
					List<SqlParameter> sqlParameters = new List<SqlParameter>();
					sqlParameters.Add(new SqlParameter("TransactionFrom", ucrDatePicker.FromDate));
					sqlParameters.Add(new SqlParameter("TransactionTo", ucrDatePicker.ToDate));
					sqlParameters.Add(new SqlParameter("AccGroupID", radAll.Checked ? 0 : cmbAccGrp.SelectedValue.ToInt32()));
                    sqlParameters.Add(new SqlParameter("BranchID", cmbBranchName.SelectedValue));
                    sqlParameters.Add(new SqlParameter("BranchUnder", chkBranchUnder.Checked ? 1 : 0));                    
					SqlHelper sqlh = new SqlHelper();
					ds = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccountGroup", sqlParameters);
					ds.Tables[0].TableName = "dsBillWiseBalanceOfAccountGroup";
					if(ds.Tables[0].Rows.Count > 0)
					{
						e.DataSource = ds;
					}

				}
			}
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Preview);
				return;
			}
		}
		private void ProjectBalanceReport_atSubReportProcessing(object sender, Microsoft.Reporting.WinForms.SubreportProcessingEventArgs e)
		{
			try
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
                    };
                    sqlh = new SqlHelper();
                    ds = sqlh.ExecuteProcedure("Sp_GetAllPendingBillsOfAccount", sqlParameters);
                    ds.Tables[0].TableName = "dsBillWiseBalanceSummarySub";
                    ReportDataSource rds = new ReportDataSource("dsBillWiseBalanceSummarySub", ds.Tables[0]);

                    e.DataSources.Add(rds);
                }
            }
			catch(Exception ex)
			{
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.SubReportProcess);
				return;
			}
		}
		private void ProjectBalanceReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
		private void ProjectBalanceReport_atDesignClick(object source, DesignClickEventArgs e)
		{
			try
			{
				if(radLed.Checked)
				{
                    e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptProjectBalanceReport.rdlc";
                }
				else if(radGrp.Checked == true || radAll.Checked == true)
				{
					e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptBillWiseBalanceSummaryReportOfAccountGroup.rdlc";					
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


		private void chkProject_CheckedChanged(object sender, EventArgs e)
		{
            grpProjectWise.Enabled = chkProject.Checked;
        }
	}
}
