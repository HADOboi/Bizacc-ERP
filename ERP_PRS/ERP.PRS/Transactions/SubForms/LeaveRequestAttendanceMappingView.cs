using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;

using atACCFramework;
using System.Data.SqlClient;
namespace atACC.Payroll
{
    public partial class LeaveRequestAttendanceMappingView : FormBase
    {
        #region Private Variable
        atACCContextEntities _db ;
        EmployeeAttendanceHDR entEmployeeAttendanceHdr;
        DateTime _dtAttendanceDate;
        List<LeaveRequestHDR> _leaveRequests;
        
        #endregion

        #region Constructor
        public LeaveRequestAttendanceMappingView(atACCContextEntities db, EmployeeAttendanceHDR _entHdr, DateTime dtAttendanceDate)
        {
            InitializeComponent();
            _db = db;
            entEmployeeAttendanceHdr = _entHdr;
            _dtAttendanceDate = dtAttendanceDate;
            PopulateGridCombo();
            PopulateVouchers();
            BindGrid();

        }
        #endregion

        #region Public Properties
        public LeaveRequestHDR SelectedLeaveRequestHDR { get; set; }
        #endregion

        #region Private Methods

        private void PopulateGridCombo()
        {
            col_LeaveType.DataSource = _db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.LeaveType).OrderBy(x => x.Name).ToList();
            col_LeaveType.DisplayMember = "Description";
            col_LeaveType.ValueMember = "id";

            col_Employee.DataSource = _db.Employees.OrderBy(x => x.Name).ToList();
            col_Employee.DisplayMember = "Name";
            col_Employee.ValueMember = "id";
        }
        private void PopulateVouchers()
        {
            atACCContextEntities db = atContext.CreateContext();
            List<int> attendanceEmpIds = db.EmployeeAttendanceHDRs.Where(x =>
                x.AttendanceDate.Value == _dtAttendanceDate
                && x.id != entEmployeeAttendanceHdr.id).Select(x => x.FK_EmployeeID.Value).ToList();

           _leaveRequests = db.LeaveRequestHDRs.Where(x =>
                x.FromDate <= _dtAttendanceDate
                && x.ToDate >= _dtAttendanceDate
                && x.FK_Status == (int)ENMVSanctioningStatus.Approved
                && (x.Cancelled ?? false) == false
                && (x.Sanctioned ?? true) == true
                && !attendanceEmpIds.Contains(x.FK_EmployeeID.Value)).ToList();
        }

        private void BindGrid()
        {
            dgVouchers.AutoGenerateColumns = false;
            dgVouchers.DataSource = null;
            bindHdr.DataSource = null;
            bindHdr.DataSource = _leaveRequests;
            dgVouchers.DataSource = bindHdr;
            dgVouchers.CurrentCell = null;
        }


        #endregion


        #region Control Events
        private void txtFilterHDR_TextChanged(object sender, EventArgs e)
        {
             
            
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void dgVouchers_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgVouchers.CurrentRow != null)
            {
                LeaveRequestHDR leaveHDR = (LeaveRequestHDR)dgVouchers.CurrentRow.DataBoundItem;
                if (leaveHDR != null)
                {
                    SelectedLeaveRequestHDR = leaveHDR;
                    this.DialogResult = DialogResult.OK;
                }
            }
        }
        #endregion


    }
}
