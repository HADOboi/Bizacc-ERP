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
using atACCORM;
using System.Data.SqlClient;
using Microsoft.Reporting.WinForms;
using atACC.HTL.ORM;

namespace atACC.HTL.Reports
{
    public partial class frmCheckInAdultDetailsReport : atReportFormBase
    {
        #region Constructor
        public frmCheckInAdultDetailsReport()
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
            aniHelper = new ANIHelper();
        }
        #endregion

        #region Private Variables
        List<Guests> entGuestList;
        atACCHotelEntities dbh;
        ToolTip tooltip;
        ANIHelper aniHelper;
        CommonLibClasses objLib = new CommonLibClasses();
        #endregion

        #region Populate Events
        private void PopulateCommonSearchingValues()
        {
            try
            {
                #region Voucher Number
                var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                var entVouchers = entCheckIn.Union(entGroupCheckIn);
                txtCheckInVoucherNumber.LoadSuggest(entVouchers, "VoucherNo");
                #endregion

                #region Rooms
                List<Rooms> m_Rooms = dbh.Rooms.ToList();
                txtRoom.LoadSuggest(m_Rooms, "Name");
                #endregion

                #region RoomType
                List<RoomTypes> entRoomTypes = dbh.RoomTypes.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).Where(x => x.Name != "").ToList();
                RoomTypes entRoomType = new RoomTypes();
                entRoomType.id = 0;
                entRoomType.Name = MessageKeys.MsgAll;
                entRoomTypes.Insert(0, entRoomType);
                cmbRoomType.DataSource = entRoomTypes.ToList();
                cmbRoomType.DisplayMember = "Name";
                cmbRoomType.ValueMember = "id";
                #endregion

                #region GuestType
                List<GuestType> entGuestTypes = dbh.GuestTypes.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                GuestType entGuestType = new GuestType();
                entGuestType.id = 0;
                entGuestType.Name = MessageKeys.MsgAll;
                entGuestTypes.Insert(0, entGuestType);
                cmbGuestType.DataSource = entGuestTypes.ToList();
                cmbGuestType.DisplayMember = "Name";
                cmbGuestType.ValueMember = "id";
                #endregion

                #region Source
                List<Source> entSources = dbh.Sources.GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                Source entSource = new Source();
                entSource.id = 0;
                entSource.Name = MessageKeys.MsgAll;
                entSources.Insert(0, entSource);
                cmbSource.DataSource = entSources.ToList();
                cmbSource.DisplayMember = "Name";
                cmbSource.ValueMember = "id";
                #endregion

                #region Branch
                List<Branch> entBranches = ANIHelper.GetLoginBranches();
                objLib.fnFillCombo(ref cmbBranch, entBranches, "Name", "id");
                #endregion
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmCheckInAdultDetailsReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateCommonSearchingValues();
                ucReportCriteria.Initialise();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void rbtCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtCheckIn.Checked)
            {
                var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtCheckInVoucherNumber.LoadSuggest(entCheckIn, "VoucherNo");
            }
        }
        private void rbtGroupCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtGroupCheckIn.Checked)
            {
                var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                txtCheckInVoucherNumber.LoadSuggest(entGroupCheckIn, "VoucherNo");
            }
        }
        private void rbtAllCheckIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtAllCheckIn.Checked)
            {
                var entCheckIn = dbh.CheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                var entGroupCheckIn = dbh.GroupCheckIns.Select(x => new { VoucherNo = x.VoucherNo }).ToList();
                var entVouchers = entCheckIn.Union(entGroupCheckIn);
                txtCheckInVoucherNumber.LoadSuggest(entVouchers, "VoucherNo");
            }
        }
        private void txtRoom_TextChanged(object sender, EventArgs e)
        {
            try
            {
                List<Rooms> Sd = dbh.Rooms.ToList();
                List<Rooms> SDp = Sd.Where(x => x.Name == txtRoom.Text).ToList();
                if (SDp.Count > 0)
                {
                    txtRoom.Tag = SDp.Select(x => x.id).Single();
                }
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
        #endregion

        #region Framework Events
        private void frmCheckInAdultDetailsReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInAdultDetails.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgCheckInAdultDetailsReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgCheckInAdultDetailsReport + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("FromDate", ucReportCriteria.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucReportCriteria.ToDate));
                if (rbtAllCheckIn.Checked)
                {
                    sqlParameters.Add(new SqlParameter("IsCheckInOrGroupCheckIn","0"));
                }
                else if (rbtCheckIn.Checked)
                {
                    sqlParameters.Add(new SqlParameter("IsCheckInOrGroupCheckIn","1"));
                }
                else if (rbtGroupCheckIn.Checked) 
                {
                    sqlParameters.Add(new SqlParameter("IsCheckInOrGroupCheckIn","2"));
                }
                if (rbtAllRooms.Checked) 
                {
                     sqlParameters.Add(new SqlParameter("IsRoomOrHall","0"));
                }
                else if (rbtRoom.Checked)
                {
                    sqlParameters.Add(new SqlParameter("IsRoomOrHall","1"));
                }
                else if (rbtHall.Checked) 
                {
                    sqlParameters.Add(new SqlParameter("IsRoomOrHall","2"));
                }
                sqlParameters.Add(new SqlParameter("RoomID", txtRoom.Text != "" ? txtRoom.Tag : 0));
                sqlParameters.Add(new SqlParameter("RoomType", cmbRoomType.Text.Trim() != MessageKeys.MsgAll ? cmbRoomType.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("Guest", txtGuest.Text.Trim() != "" ? txtGuest.Tag : 0));
                sqlParameters.Add(new SqlParameter("GuestType", cmbGuestType.Text.Trim() != MessageKeys.MsgAll ? cmbGuestType.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("Source", cmbSource.Text != MessageKeys.MsgAll ? cmbSource.Text.Trim() : ""));
                sqlParameters.Add(new SqlParameter("CheckInVoucherNumber", txtCheckInVoucherNumber.Text.Trim()));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPHTL_CheckInAdultDetails", sqlParameters);
                ds.Tables[0].TableName = "dsCheckInAdultDetails";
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
        private void frmCheckInAdultDetailsReport_atHyperLinkClick(object sender, HyperlinkEventArgs e)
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
                    if (transtype == "CK")
                    {
                        aniHelper.DrillDownTransaction(EnContextID.HTL_CheckInView, rowid.ToInt32());
                    }
                    else if (transtype == "GCK")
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
        private void frmCheckInAdultDetailsReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptCheckInAdultDetails.rdlc";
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
