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
    public partial class frmCheckInReport : atReportFormBase
    {
        #region Constructor
        public frmCheckInReport()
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
        private void frmCheckInReport_Load(object sender, EventArgs e)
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
        private void rbtInHouse_CheckedChanged(object sender, EventArgs e)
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
        private bool frmCheckInReport_atValidate(object source)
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
        private void frmCheckInReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                if (rbtSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInReport.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgCheckInReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgCheckInReport + " " + MessageKeys.MsgSummary + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
                else if (rbtDetailed.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInReportDetail.rdlc";
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgCheckInReport;
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                    else
                    {
                        string sReportCaption = MessageKeys.MsgCheckInReport + " " + MessageKeys.MsgDetail + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                        e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                    }
                }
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
                ds = sqlh.ExecuteProcedure("SPCheckInReport", sqlParameters);
                ds.Tables[0].TableName = "dsCheckInReport";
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
        private void frmCheckInReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                SqlHelper sqlh = new SqlHelper();
                if (e.DataSourceNames[0] == "dsCheckInExtraServiceDTL")
                {
                    string sCheckInID = e.Parameters["CheckInID"].Values[0].ToString();
                    string sCheckInOrGroupCheckIn = e.Parameters["CheckInOrGroupCheckIn"].Values[0].ToString();
                    sqlParameters.Add(new SqlParameter("CheckInID", sCheckInID));
                    sqlParameters.Add(new SqlParameter("CheckInOrGroupCheckIn", sCheckInOrGroupCheckIn));
                    ds = sqlh.ExecuteProcedure("SPHTL_CheckInExtraServiceDTL", sqlParameters);
                    ds.Tables[0].TableName = "dsCheckInExtraServiceDTL";
                    ReportDataSource rds = new ReportDataSource("dsCheckInExtraServiceDTL", ds.Tables[0]);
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
        private void frmCheckInReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
        {
            try
            {
                Uri link = new Uri(e.Hyperlink);
                if (link.Authority == "ataccplus")
                {
                    atACCHotelEntities dbh = atHotelContext.CreateContext();
                    e.Cancel = true;
                    char[] sep = new char[] { '=' };
                    var param = link.Query.Split(sep);
                    string result = param[1];
                    var param2 = result.Split('Z');
                    string rowid = param2[0];
                    int irowid = rowid.ToInt32();
                    string transtype = param2[1];
                    ANIHelper aniHelper = new ANIHelper();
                    if (transtype == "Check%20In")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.HTL_CheckInView, rowid.ToInt32());
                    }
                    else if (transtype == "Group%20Check%20In")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.HTL_GroupCheckInView, rowid.ToInt32());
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
        private void frmCheckInReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                if (rbtSummarised.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInReport.rdlc";
                }
                else if (rbtDetailed.Checked)
                {
                    e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInReportDetail.rdlc";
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
