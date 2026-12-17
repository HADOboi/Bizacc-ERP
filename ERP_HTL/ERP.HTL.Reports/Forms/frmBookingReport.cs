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
    public partial class frmBookingReport : atReportFormBase
    {
        #region Constructor
        public frmBookingReport()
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
        CommonLibClasses objLib = new CommonLibClasses();
        string sFilterCriteria;
        #endregion

        #region Populate Events
        private void PopulateBooking()
        {
            try
            {
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCommon()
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
                var entBooking = dbh.Bookings.Select(x => new { VoucherNo = x.VoucherNo,Remarks =  x.Remarks }).ToList();
                var entGroupBooking = dbh.GroupBookings.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
                var entBookingVouchers = entBooking.Union(entGroupBooking);
                txtVoucherNo.LoadSuggest(entBookingVouchers, "VoucherNo");
                txtRemarks.LoadSuggest(entBookingVouchers, "Remarks");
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
            if (rbtBooking.Checked) 
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgBooking;
            }
            if (rbtGroupBooking.Checked)
            {
                sFilterCriteria = sFilterCriteria + MessageKeys.MsgSearchBy + " = " + MessageKeys.MsgGroupBooking;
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
        private void frmBookingReport_Load(object sender, EventArgs e)
        {
            try
            {
                aniHelper = new ANIHelper();
                PopulateBooking();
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
        private void rbtBooking_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remraks
            var entBooking = dbh.Bookings.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            txtVoucherNo.LoadSuggest(entBooking, "VoucherNo");
            txtRemarks.LoadSuggest(entBooking, "Remarks");
            #endregion
        }
        private void rbtGroupBooking_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remrak
            var entGroupBooking = dbh.GroupBookings.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            txtVoucherNo.LoadSuggest(entGroupBooking, "VoucherNo");
            txtRemarks.LoadSuggest(entGroupBooking, "Remarks");
            #endregion
        }
        private void rbtAllBooking_CheckedChanged(object sender, EventArgs e)
        {
            #region VoucherNumber and Remraks
            var entBooking = dbh.Bookings.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            var entGroupBooking = dbh.GroupBookings.Select(x => new { VoucherNo = x.VoucherNo, Remarks = x.Remarks }).ToList();
            var entBookingVouchers = entBooking.Union(entGroupBooking);
            txtVoucherNo.LoadSuggest(entBookingVouchers, "VoucherNo");
            txtRemarks.LoadSuggest(entBookingVouchers, "Remarks");
            #endregion
        }
        #endregion

        #region Framework Events
        private bool frmBookingReport_atValidate(object source)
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
        private void frmBookingReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                FilterCriteria();
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptBookingReport.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgBookingReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgBookingReport + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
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
                if(rbtAllRoom.Checked)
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
                if(rbtAllBooking.Checked)
                    sqlParameters.Add(new SqlParameter("BookingOrGropupBooking", "0"));
                else if (rbtBooking.Checked)
                    sqlParameters.Add(new SqlParameter("BookingOrGropupBooking", "1"));
                else if (rbtGroupBooking.Checked)
                    sqlParameters.Add(new SqlParameter("BookingOrGropupBooking", "2"));
                sqlParameters.Add(new SqlParameter("VoucherNumber", txtVoucherNo.Text.Trim()));
                sqlParameters.Add(new SqlParameter("Remarks", txtRemarks.Text.Trim())); 
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPBookingReport", sqlParameters);
                ds.Tables[0].TableName = "dsBookingReport";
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
        private void frmBookingReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    if (transtype == "Booking")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.HTL_BookingView, rowid.ToInt32());
                    }
                    else if (transtype == "Group%20Booking")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.HTL_GroupBookingView, rowid.ToInt32());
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
        private void frmBookingReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptBookingReport.rdlc";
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
