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
    public partial class frmLaundryReport : atReportFormBase
    {
        #region Constructor
        public frmLaundryReport()
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
        }
        #endregion

        #region Private Variables
        List<Guests> e_GuestList;
        atACCHotelEntities dbh;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateGuests()
        {
            try
            {
                e_GuestList = dbh.Guests
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.Name)
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateRoom()
        {
            try
            {
                List<Rooms> m_Rooms = dbh.Rooms.ToList();
                txtRoom.LoadSuggest(m_Rooms, "Name");
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        public void PopulateCombos()
        {
            try
            {
                #region ExtraServices
                var Service = dbh.ExtraServices.Where(x => x.Type == 1).GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                    //GroupBy(x => x.Name).Select(y => y.FirstOrDefault()).ToList();
                cmbService.DataSource = Service.ToList();
                cmbService.DisplayMember = "Name";
                cmbService.ValueMember = "id";
                cmbService.SelectedIndex = -1;
                #endregion
                #region Branch
                var entBranches = ANIHelper.GetLoginBranches();
                cmbBranch.DataSource = entBranches;
                cmbBranch.DisplayMember = "Name";
                cmbBranch.ValueMember = "id";
                #endregion
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        public void ClearFields()
        {
            try
            {
                if (chkAll.Checked == true)
                {
                    txtRoom.Clear();
                    txtGuest.Clear();
                    cmbService.SelectedIndex = -1;
                }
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
                tooltip.SetToolTip(txtGuest, "Select Guest");
                tooltip.SetToolTip(cmbService, "Select Service");
                tooltip.SetToolTip(txtRoom, "Select Room");
                tooltip.SetToolTip(chkAll, MessageKeys.MsgEnableAllOptionToPreviewTheFullReportWithoutSorting);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void frmLaundryReport_Load(object sender, EventArgs e)
        {
            try
            {
                PopulateGuests();
                PopulateRoom();
                PopulateCombos();
                ShowToolTip();
                ucReportCriteria.Initialise();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                ClearFields();
                if (chkAll.Checked == true)
                {
                    errProvider.Clear();
                    txtGuest.Enabled = false;
                    cmbService.Enabled = false;
                    txtRoom.Enabled = false;
                }
                else if (chkAll.Checked == false)
                {
                    errProvider.Clear();
                    txtGuest.Enabled = true;
                    cmbService.Enabled = true;
                    txtRoom.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void txtGuest_TextChanged(object sender, EventArgs e)
        {
            //try
            //{
            //    List<Guests> gt = dbh.Guests.ToList();
            //    List<Guests> gts = gt.Where(x => x.Name == txtGuest.Text).ToList();
            //    if (gts.Count > 0)
            //    {
            //        txtGuest.Tag = gts.Select(x => x.id).SingleOrDefault();
            //    }
            //}
            //catch (Exception ex)
            //{
            //    ExceptionManager.Publish(ex);
            //}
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
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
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
        private bool frmLaundryReport_atValidate(object source)
        {
            try
            {
                if (chkAll.Checked == false && txtRoom.Text.Trim() == "" && txtGuest.Text.Trim() == ""
                    && cmbService.Text.Trim() == "")
                {
                    errProvider.SetError(chkAll, MessageKeys.MsgAtleastOneOptionMustBeSelected); return false;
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
        private void frmLaundryReport_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptLaundryReportHDR.rdlc";
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    string sReportCaption = ucReportCriteria.ToDate.ToShortDateString() + " " + MessageKeys.MsgAnd + " " + ucReportCriteria.FromDate.ToShortDateString() + " " + MessageKeys.MsgBetween + " " + MessageKeys.MsgLaundryReport;
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                else
                {
                    string sReportCaption = MessageKeys.MsgLaundryReport + " " + MessageKeys.MsgBetween + " " + ucReportCriteria.FromDate.ToShortDateString() + MessageKeys.MsgAnd + " " + ucReportCriteria.ToDate.ToShortDateString();
                    e.reportParameters.Add(new atReportParameter("ReportCaption", sReportCaption));
                }
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                sqlParameters.Add(new SqlParameter("Guest", txtGuest.Text.Trim() != "" ? txtGuest.Tag : 0));
                sqlParameters.Add(new SqlParameter("ServiceID", cmbService.Text.Trim() != "" ? cmbService.SelectedValue : 0));
                sqlParameters.Add(new SqlParameter("RoomID", txtRoom.Text != "" ? txtRoom.Tag : 0));
                sqlParameters.Add(new SqlParameter("FromDate", ucReportCriteria.FromDate));
                sqlParameters.Add(new SqlParameter("ToDate", ucReportCriteria.ToDate));
                sqlParameters.Add(new SqlParameter("BranchID", cmbBranch.SelectedValue));
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                ds = sqlh.ExecuteProcedure("SPLaundryReportHDR", sqlParameters);
                ds.Tables[0].TableName = "dsLaundryReportHDR";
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
        private void frmLaundryReport_atDesignClick(object source, DesignClickEventArgs e)
        {
            try
            {
                e.ReportPath = Application.StartupPath + "\\HTL.Reports\\rptLaundryReport.rdlc";
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.DesignClick);
                return;
            }
        }       
        private void frmLaundryReport_atSubReportProcessing(object sender, SubreportProcessingEventArgs e)
        {
            try
            {                
                DataSet ds = new DataSet();
                List<SqlParameter> sqlParameters = new List<SqlParameter>();
                atACC.HTL.ORM.SqlHelper sqlh = new atACC.HTL.ORM.SqlHelper();
                if (e.DataSourceNames[0] == "dsLaundryReportSub")
                {
                    int sHDRID = e.Parameters["ID"].Values[0].ToInt32();
                    sqlParameters.Add(new SqlParameter("ID", sHDRID));                    
                    ds = sqlh.ExecuteProcedure("SPLaundryReportSub", sqlParameters);
                    ds.Tables[0].TableName = "dsLaundryReportSub";
                    ReportDataSource rds = new ReportDataSource("dsLaundryReportSub", ds.Tables[0]);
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
        #endregion
    }
}
