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
using atACC.HTL.Masters;
using atACC.HTL.UI;
using atACCFramework.UserControls;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.HTL.ORM;

namespace atACC.HTL.Reports
{
    public partial class frmCheckInGuestActivityReport : atReportFormBase
    {
        #region Constructor
        public frmCheckInGuestActivityReport()
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        List<Guests> e_GuestList;
        atACCHotelEntities dbh;
        ToolTip tooltip;
        ANIHelper aniHelper;
        string sFilterCriteria;
        CommonLibClasses objLib = new CommonLibClasses();
        #endregion

        #region Populate Events
        private void PopulateRoom()
        {
            try
            {

            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCommon()
        {
            try
            {
                #region GuestType
                List<GuestType> entGuestTypes = dbh.GuestTypes.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                GuestType entGuestType = new GuestType();
                entGuestType.id = 0;
                entGuestType.Name = MessageKeys.MsgAll;
                entGuestTypes.Add(entGuestType);
                cmbGuestType.DataSource = entGuestTypes.OrderBy(x => x.id).ToList();
                cmbGuestType.DisplayMember = "Name";
                cmbGuestType.ValueMember = "id";
                #endregion

                #region Source
                List<Source> entSources = dbh.Sources.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                Source entSource = new Source();
                entSource.id = 0;
                entSource.Name = MessageKeys.MsgAll;
                entSources.Add(entSource);
                cmbSource.DataSource = entSources.OrderBy(x => x.id).ToList();
                cmbSource.DisplayMember = "Name";
                cmbSource.ValueMember = "id";
                #endregion

                #region BookingType
                List<EnquiryBookingType> entBookingTypes = dbh.EnquiryBookingTypes.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                EnquiryBookingType entBookingType = new EnquiryBookingType();
                entBookingType.id = 0;
                entBookingType.Name = MessageKeys.MsgAll;
                entBookingTypes.Add(entBookingType);
                cmbBookingType.DataSource = entBookingTypes.OrderBy(x => x.id).ToList();
                cmbBookingType.DisplayMember = "Name";
                cmbBookingType.ValueMember = "id";
                #endregion

                #region Agent
                List<Agent> entAgents = dbh.Agents.ToList();
                Agent entAgent = new Agent();
                entAgent.id = 0;
                entAgent.Code = "0";
                entAgent.Name = MessageKeys.MsgAll;
                entAgents.Insert(0, entAgent);
                objLib.fnFillCombo(ref cmbAgent, entAgents, "Name", "id");
                #endregion

                #region Employee
                List<Employee> entEmployees = dbh.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Receptionist).ToList();
                Employee entEmployee = new Employee();
                entEmployee.id = 0;
                entEmployee.Code = "0";
                entEmployee.Name = MessageKeys.MsgAll;
                entEmployees.Insert(0, entEmployee);
                objLib.fnFillCombo(ref cmbEmployee, entEmployees, "Name", "id");
                #endregion

                #region Rooms
                List<Rooms> entRooms = dbh.Rooms.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                Rooms entRoom = new Rooms();
                entRoom.id = 0;
                entRoom.Name = MessageKeys.MsgAll;
                entRooms.Add(entRoom);
                cmbRoom.DataSource = entRooms.OrderBy(x => x.id).ToList();
                cmbRoom.DisplayMember = "Name";
                cmbRoom.ValueMember = "id";
                #endregion

                #region RoomType
                var RoomType = dbh.RoomTypes.Select(x => new { Name = x.Name, Id = x.id }).Where(x => x.Name != "").ToList();
                var DefaultRoomType = dbh.RoomTypes.Select(x => new { Name = MessageKeys.MsgAll, Id = 0 }).ToList();
                var RoomTypes = DefaultRoomType.Union(RoomType).ToList();
                cmbRoomType.DataSource = RoomTypes.OrderBy(x => x.Id).ToList();
                cmbRoomType.DisplayMember = "Name";
                cmbRoomType.ValueMember = "id";
                #endregion

                #region RateType
                List<RateTypes> entRateTypes = dbh.RateTypes.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                RateTypes entRateType1 = new RateTypes();
                entRateType1.id = -1;
                entRateType1.Name = MessageKeys.MsgAll;
                entRateTypes.Add(entRateType1);
                RateTypes entRateType2 = new RateTypes();
                entRateType2.id = 0;
                entRateType2.Name = MessageKeys.MsgDefault;
                entRateTypes.Add(entRateType2);
                cmbRateType.DataSource = entRateTypes.OrderBy(x => x.id).ToList();
                cmbRateType.DisplayMember = "Name";
                cmbRateType.ValueMember = "id";
                #endregion

                #region Branch
                var entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion

                #region VoucherNumber and Remraks
                var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
                var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
                var entCheckInVouchers = entCheckIn.Union(entGroupCheckIn);
                txtVoucherNo.LoadSuggest(entCheckInVouchers, "VoucherNo");
                txtRemarks.LoadSuggest(entCheckInVouchers, "Remarks");
                #endregion
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbRoom, MessageKeys.MsgChooseRoomOrHall);
                tooltip.SetToolTip(cmbRoomType, MessageKeys.MsgChooseRoomType);
                tooltip.SetToolTip(txtGuest, MessageKeys.MsgSelectGuest);
                tooltip.SetToolTip(cmbGuestType, MessageKeys.MsgGuestType);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FilterCriteria()
        {
            sFilterCriteria = "";
            if (rbtCheckIn.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgCheckIn;
            }
            if (rbtGroupCheckIn.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgGroupCheckIn;
            }
            if (rbtRoom.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgRoom;
            }
            if (rbtHall.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgHall;
            }
            if (rbtCompany.Visible)
            {
                sFilterCriteria = (rbtCompany.Checked) ? (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgCompanyCurrency) : (sFilterCriteria + "\n" + MessageKeys.MsgCurrency + " = " + MessageKeys.MsgTransactionCurrency);
            }
            if (ucReportCriteria.isTime)
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate;
            }
            else
            {
                sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgPeriod + " = " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
            }
            sFilterCriteria = (txtGuest.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgGuest + " = " + txtGuest.Text) : sFilterCriteria;
            sFilterCriteria = (cmbGuestType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgGuestType + " = " + cmbGuestType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbSource.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgSource + " = " + cmbSource.Text) : sFilterCriteria;
            sFilterCriteria = (cmbBookingType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgBookingType + " = " + cmbBookingType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbAgent.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgAgent + " = " + cmbAgent.Text) : sFilterCriteria;
            sFilterCriteria = (cmbEmployee.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgEmployee + " = " + cmbEmployee.Text) : sFilterCriteria;
            sFilterCriteria = sFilterCriteria + "\n" + MessageKeys.MsgBranch + " = " + cmbBranch.Text;
            sFilterCriteria = (cmbRoom.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRoomOrHall + " = " + cmbRoom.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRoomType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRoomOrHallType + " = " + cmbRoomType.Text) : sFilterCriteria;
            sFilterCriteria = (cmbRateType.Text != MessageKeys.MsgAll) ? (sFilterCriteria + "\n" + MessageKeys.MsgRateType + " = " + cmbRateType.Text) : sFilterCriteria;
            sFilterCriteria = (txtVoucherNo.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgVoucherNumber + " = " + txtVoucherNo.Text) : sFilterCriteria;
            sFilterCriteria = (txtRemarks.Text != string.Empty) ? (sFilterCriteria + "\n" + MessageKeys.MsgRemarks + " = " + txtRemarks.Text) : sFilterCriteria;
        }
        #endregion

        #region Form Events
        private void frmCheckInGuestActivityReport_Load(object sender, EventArgs e)
        {
            try
            {
                aniHelper = new ANIHelper();
                PopulateCommon();
                ShowToolTip();
                ucReportCriteria.Initialise();
                pnlCurrencyCriteria.Visible = GlobalFunctions.blnMultiCurrency;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtGuest_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                GuestSearch frm = new GuestSearch(e.KeyChar.ToString(), true);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtGuest.Tag = frm.SelectedGuestID;
                    txtGuest.Text = frm.SelectedGuestName;
                    txtGuest.SelectAll();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtAllCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remraks
            var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            var entCheckInVouchers = entCheckIn.Union(entGroupCheckIn);
            txtVoucherNo.LoadSuggest(entCheckInVouchers, "VoucherNo");
            txtRemarks.LoadSuggest(entCheckInVouchers, "Remarks");
            #endregion
        }
        private void rbtCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remraks
            var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            txtVoucherNo.LoadSuggest(entCheckIn, "VoucherNo");
            txtRemarks.LoadSuggest(entCheckIn, "Remarks");
            #endregion
        }
        private void rbtGroupCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remraks
            var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            txtVoucherNo.LoadSuggest(entGroupCheckIn, "VoucherNo");
            txtRemarks.LoadSuggest(entGroupCheckIn, "Remarks");
            #endregion
        }
        private void rbtPeriodWise_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtPeriodWise.Checked)
            {
                ucReportCriteria.Enabled = true;
            }
            else
            {
                ucReportCriteria.Enabled = false;
            }
        }
        #endregion

        #region Framework Events
        private bool frmCheckInGuestActivityReport_atValidate(object source)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void frmCheckInGuestActivityReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtDateWise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInGuestActivityReportDateWise.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInGuestActivityReport.rdlc";
                }
                string sReportCaption = MessageKeys.MsgCheckInGuestActivityReport;
                e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                e.reportParameters.Add(new atReportParameter("FilterCriteria", sFilterCriteria));
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucReportCriteria.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucReportCriteria.ToDate));
                sqlParameters.Add(new SqlParameter("GuestID", txtGuest.Text.Trim() != "" ? txtGuest.Tag : 0));
                sqlParameters.Add(new SqlParameter("GuestType", cmbGuestType.Text.Trim() != MessageKeys.MsgAll ? cmbGuestType.Text : ""));
                sqlParameters.Add(new SqlParameter("Source", cmbSource.Text != MessageKeys.MsgAll ? cmbSource.Text : ""));
                sqlParameters.Add(new SqlParameter("BookingType", cmbBookingType.Text != MessageKeys.MsgAll ? cmbSource.Text : ""));
                sqlParameters.Add(new SqlParameter("Agent", cmbAgent.Text != MessageKeys.MsgAll ? cmbAgent.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.Text != MessageKeys.MsgAll ? cmbEmployee.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.Text != "" ? cmbBranch.SelectedValue : 0));
                if (rbtAllRoom.Checked)
                    sqlParameters.Add(new SqlParameter("RoomOrHall", "0"));
                else if (rbtRoom.Checked)
                    sqlParameters.Add(new SqlParameter("RoomOrHall", "1"));
                else if (rbtHall.Checked)
                    sqlParameters.Add(new SqlParameter("RoomOrHall", "2"));
                sqlParameters.Add(new SqlParameter("RoomID", cmbRoom.Text != MessageKeys.MsgAll ? cmbRoom.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("RoomTypeID", cmbRoomType.Text.Trim() != MessageKeys.MsgAll ? cmbRoomType.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("RateTypeID", cmbRateType.Text.Trim() != MessageKeys.MsgAll ? cmbRateType.SelectedValue : "-1"));
                sqlParameters.Add(new SqlParameter("ComCur", rbtCompany.Checked ? 0 : 1));
                sqlParameters.Add(new SqlParameter("FinancialPeriod", GlobalFunctions.CurrentFiscalPeriodID));
                if (rbtAllCheckIn.Checked)
                    sqlParameters.Add(new SqlParameter("CheckInOrGropupCheckIn", "0"));
                else if (rbtCheckIn.Checked)
                    sqlParameters.Add(new SqlParameter("CheckInOrGropupCheckIn", "1"));
                else if (rbtGroupCheckIn.Checked)
                    sqlParameters.Add(new SqlParameter("CheckInOrGropupCheckIn", "2"));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNo.Text.Trim()));
                sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text.Trim()));
                sqlParameters.Add(new SqlParameter("InHouse", rbtInHouse.Checked ? 1 : 0));
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPHTL_CheckInGuestActivityReport", sqlParameters);
                ds.Tables[0].TableName = "dsCheckInGuestActivityReport";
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
        private void frmCheckInGuestActivityReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                SqlHelper sqlh = new SqlHelper();
                if (e.DataSourceNames[0] == "dsCheckInBookingAdvance")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInBookingAdvance", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInBookingAdvance";
                    ReportDataSource rds = new ReportDataSource("dsCheckInBookingAdvance", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckInPayment")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInPayment", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInPayment";
                    ReportDataSource rds = new ReportDataSource("dsCheckInPayment", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckOutPayment")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckOutID = e.Parameters["CheckOutID"].Values[0].ToString();
                    string sCheckOutOrGroupCheckOut = e.Parameters["CheckOutOrGroupCheckOut"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckOutID", sCheckOutID));
                    sqlParameters.Add(new SqlParameter("CheckOutOrGroupCheckOut", sCheckOutOrGroupCheckOut));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckOutPayment", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckOutPayment";
                    ReportDataSource rds = new ReportDataSource("dsCheckOutPayment", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckOutRefund")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckOutID = e.Parameters["CheckOutID"].Values[0].ToString();
                    string sCheckOutOrGroupCheckOut = e.Parameters["CheckOutOrGroupCheckOut"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckOutID", sCheckOutID));
                    sqlParameters.Add(new SqlParameter("CheckOutOrGroupCheckOut", sCheckOutOrGroupCheckOut));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckOutRefund", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckOutRefund";
                    ReportDataSource rds = new ReportDataSource("dsCheckOutRefund", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckInExtraServiceDTL")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInExtraServiceDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInExtraServiceDTL";
                    ReportDataSource rds = new ReportDataSource("dsCheckInExtraServiceDTL", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckOutExtraServiceDTL")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckOutID = e.Parameters["CheckOutID"].Values[0].ToString();
                    string sCheckOutOrGroupCheckOut = e.Parameters["CheckOutOrGroupCheckOut"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckOutID", sCheckOutID));
                    sqlParameters.Add(new SqlParameter("CheckOutOrGroupCheckOut", sCheckOutOrGroupCheckOut));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckOutExtraServiceDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckOutExtraServiceDTL";
                    ReportDataSource rds = new ReportDataSource("dsCheckOutExtraServiceDTL", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
                if (e.DataSourceNames[0] == "dsCheckInRoomServiceDetailSub")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInRoomServiceDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInRoomServiceDetailSub";
                    ds.Tables[1].TableName = "dsRoomServicePayment";
                    ReportDataSource rds1 = new ReportDataSource("dsCheckInRoomServiceDetailSub", ds.Tables[0]);
                    ReportDataSource rds2 = new ReportDataSource("dsRoomServicePayment", ds.Tables[1]);
                    e.DataSources.Add(rds1);
                    e.DataSources.Add(rds2);
                }
                if (e.DataSourceNames[0] == "dsCheckInLaundryDetailSub")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInLaundryDetailSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInLaundryDetailSub";
                    ds.Tables[1].TableName = "dsLaundryPayment";
                    ReportDataSource rds1 = new ReportDataSource("dsCheckInLaundryDetailSub", ds.Tables[0]);
                    ReportDataSource rds2 = new ReportDataSource("dsLaundryPayment", ds.Tables[1]);
                    e.DataSources.Add(rds1);
                    e.DataSources.Add(rds2);
                }
                if (e.DataSourceNames[0] == "dsCheckInRMSSub")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    string sGuestID = e.Parameters["GuestID"].Values[0].ToString();
                    string sArrival = e.Parameters["Arrival"].Values[0].ToString();
                    string sDeparture = e.Parameters["Departure"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("GuestID", sGuestID));
                    sqlParameters.Add(new SqlParameter("Arrival", sArrival));
                    sqlParameters.Add(new SqlParameter("Departure", sDeparture));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInRMSSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInRMSSub";
                    ds.Tables[1].TableName = "dsRMSPayment";
                    ReportDataSource rds1 = new ReportDataSource("dsCheckInRMSSub", ds.Tables[0]);
                    ReportDataSource rds2 = new ReportDataSource("dsRMSPayment", ds.Tables[1]);
                    e.DataSources.Add(rds1);
                    e.DataSources.Add(rds2);
                }
                // For DateWise Case
                if (e.DataSourceNames[0] == "dsCheckInGuestActivityReportDateWiseSub")
                {
                    List<SqlParameter> sqlParameters = new List<SqlParameter>();
                    DateTime sFromDate = e.Parameters["FromDate"].Values[0].toDateTime();
                    DateTime sToDate = e.Parameters["ToDate"].Values[0].toDateTime();
                    int sGuestID = e.Parameters["GuestID"].Values[0].ToInt32();
                    int sGuestAccountID = e.Parameters["GuestAccountID"].Values[0].ToInt32();
                    int sBranchID = e.Parameters["BranchID"].Values[0].ToInt32();
                    sqlParameters.Add(new SqlParameter("FromDate", sFromDate));
                    sqlParameters.Add(new SqlParameter("ToDate", sToDate));
                    sqlParameters.Add(new SqlParameter("GuestID", sGuestID));
                    sqlParameters.Add(new SqlParameter("GuestAccountID", sGuestAccountID));
                    sqlParameters.Add(new SqlParameter("BranchID", sBranchID));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInGuestActivityReportDateWiseSub", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInGuestActivityReportDateWiseSub";
                    ReportDataSource rds = new ReportDataSource("dsCheckInGuestActivityReportDateWiseSub", ds.Tables[0]);
                    e.DataSources.Add(rds);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.SubReportProcess);
                return;
            }
        }
        private void frmCheckInGuestActivityReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtDateWise.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInGuestActivityReport.rdlc";
                }
                else
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInGuestActivityReport.rdlc";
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
