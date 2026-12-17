using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atACC.UI.SubForms
{
    public partial class FinancialPeriodUpdateView : FormBase
    {
        atACCContextEntities db;
        SqlHelper sqlHelper;
        bool _loaded;
        public FinancialPeriodUpdateView()
        {
            InitializeComponent();

            db = atContext.CreateContext();
            sqlHelper = new SqlHelper();
            Populations();
            _loaded = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void Populations()
        {
            cmbFinancialPeriod.DataSource = db.FinanPeriods.OrderByDescending(x => x.ToDate).ToList(); ;
            cmbFinancialPeriod.DisplayMember = "Name";
            cmbFinancialPeriod.ValueMember = "id";
            cmbFinancialPeriod.SelectedIndex = -1;
        }

        private void cmbFinancialPeriod_SelectedValueChanged(object sender, EventArgs e)
        {
            if (_loaded)
            {
                int id = cmbFinancialPeriod.SelectedValue.ToInt32();
                FinanPeriod finanPeriod = db.FinanPeriods.FirstOrDefault(x=> x.id == id);
                if (finanPeriod != null)
                {
                    dtFrom.Value = finanPeriod.FromDate.Value.ToBegin();
                    dtTo.Value = finanPeriod.ToDate.Value.ToEnd();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbFinancialPeriod.SelectedValue == null) return;

                Cursor = Cursors.WaitCursor;
                btnUpdate.Enabled = false;

                string sNewId = cmbFinancialPeriod.SelectedValue.ToInt32().ToString();
                string sFromDate = "'" + dtFrom.Value.ToString("yyyyMMdd") + "'";
                string sToDate = "'" + dtTo.Value.ToString("yyyyMMdd") + "'";
                string[] sqls = @"
                Update TB_ANI_BankVoucherHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_BankVoucherHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_BundlingHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_BundlingHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CashHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CashHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ContraVoucher Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ContraVoucher_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CounterSalesHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CounterSalesHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CreditNoteHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_CreditNoteHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DamageHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DamageHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DebitNoteHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DebitNoteHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DeliveryNoteHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_DeliveryNoteHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ExcessHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ExcessHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_FloorSalesHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_FloorSalesHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_JournalEntryHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_JournalEntryHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_MaterialIssueHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_MaterialIssueHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_MaterialReceiptHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_MaterialReceiptHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_OpeningBalanceHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_OpeningBalanceHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_OpeningStockHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_OpeningStockHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_POSHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_POSHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseEstimationHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseEstimationHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseOrderHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseOrderHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseReturnHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_PurchaseReturnHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesCostingHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesEstimationHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesEstimationHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesOrderHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesOrderHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesPackingHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesReturnHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_SalesReturnHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServicePurchaseHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServicePurchaseHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServicePurchaseOrderHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServicePurchaseOrderHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServiceSalesHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServiceSalesHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServiceSalesOrderHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ServiceSalesOrderHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ShortageHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_ShortageHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_StockReceiveHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_StockReceiveHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_StockTransferHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_StockTransferHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_StockUpdationHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_VoucherAnalysisDTL Set FK_FiscalPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FK_FiscalPeriodID != @NewId;
                Update TB_ANI_VoucherAnalysisDTL_Log Set FK_FiscalPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FK_FiscalPeriodID != @NewId;
                Update TB_ANI_VoucherHDR Set FK_FiscalPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FK_FiscalPeriodID != @NewId;
                Update TB_ANI_VoucherHDR_Log Set FK_FiscalPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FK_FiscalPeriodID != @NewId;
                Update TB_CRM_AdvancePaymentHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_DealDemo Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_DealHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_DealMeeting Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_DealTransfer Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_LeadDemo Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_LeadEmailSubmission Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_LeadHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_LeadMeeting Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_LeadTransfer Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_OpeningWarrantyHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_ProductChanges Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SalesEstimation Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SalesTransactionHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_StageHistory Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SupportHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SupportPaymentHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SupportSalesHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SupportStageTransfer Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_SupportTransfer Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_Task Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_TaskMeeting Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_WarrantyRenewalHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_Booking Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_CheckIn Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_CheckOut Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_ComplaintRegister Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_Enquiry Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_GroupBooking Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_GroupCheckIn Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_GroupCheckOut Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_HouseKeeping Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_LaundryHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_RoomOutofOrder Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_RoomServiceHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_HTL_RoomShift Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRD_ProductionOrderHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRD_ProductionOrderHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRD_ProductionReceiptHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRD_ProductionReceiptHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_AdvanceorLoanHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_AdvanceorLoanHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_LeaveRequestHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_LeaveRequestHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_ReleaveRequestHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_ReleaveRequestHDR_Log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_RMS_KOTHDR Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_RMS_KOTHDR_log Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_SRV_ServiceDispatch Set FinancialPeriodID = @NewId where Convert(date,VoucherDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_WacHDR Set FinancialPeriodID = @NewId where Convert(date,WacDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_ANI_WacHDR_Log Set FinancialPeriodID = @NewId where Convert(date,WacDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_CRM_Reminder Set FinancialPeriodID = @NewId where Convert(date, ReminderDateTime) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_EmployeeAttendanceHDR Set FinancialPeriodID = @NewId where Convert(date, AttendanceDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_EmployeeAttendanceHDR_Log Set FinancialPeriodID = @NewId where Convert(date, AttendanceDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_SalaryPaymentHDR Set FinancialPeriodID = @NewId where Convert(date, PaymentDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_SalaryPaymentHDR_Log Set FinancialPeriodID = @NewId where Convert(date, PaymentDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_SalaryProcessingHDR Set FinancialPeriodID = @NewId where Convert(date, ProcessingDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_PRS_SalaryProcessingHDR_Log Set FinancialPeriodID = @NewId where Convert(date, ProcessingDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                Update TB_SRV_ServiceEntry Set FinancialPeriodID = @NewId where Convert(date, EntryDate) between @FromDate and @ToDate and FinancialPeriodID != @NewId;
                "
                .Replace("@NewId", sNewId)
                .Replace("@FromDate", sFromDate)
                .Replace("@ToDate", sToDate)
                .Split(';');
                progressBar.Maximum = sqls.Length;
                progressBar.Value = 0;
                long iAffected = 0;
                foreach (string sql in sqls)
                {
                    lblSql.Text = sql.Trim();
                    progressBar.Value++;
                    pnlProgress.Refresh();

                    if(lblSql.Text != "")
                        iAffected += sqlHelper.ExecuteNonQuery(lblSql.Text);
                }
                atMessageBox.Show(iAffected + " Records affected");
            }
            catch(Exception ex) 
            { 
                atMessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnUpdate.Enabled = true;
            }
        }
    }
}
