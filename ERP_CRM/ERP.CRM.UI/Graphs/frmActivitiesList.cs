using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
//using atACC.CRM.Transactions;
using atACC.CRM.ORM;
using atACC.CommonMessages;
using System.Data.SqlClient;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACC.CommonExtensions;


namespace atACC.CRM.UI.Graphs
{
    public partial class frmActivitiesList : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        bool LockEmployee = false;
        #endregion

        #region Constructor
        public frmActivitiesList()
        {
            DoubleBuffered = true;
            InitializeComponent();
            PopulateEmployee();
            LoadPeriods();
            PopulateGraph();
        }
        #endregion

        #region Populate Methods
        private void PopulateEmployee()
        {
            dbCRM = atContext3.CreateContext();
            List<Employee> entEmployees = dbCRM.Employees.ToList();
            Employee entEmployee = new Employee();
            entEmployee.Name = MessageKeys.MsgAll + " " + MessageKeys.MsgEmployee;
            entEmployees.Add(entEmployee);
            cmbEmployee.DataSource = entEmployees.OrderBy(x => x.id).ToList();
            cmbEmployee.DisplayMember = "Name";
            cmbEmployee.ValueMember = "id";

            int iLogin = GlobalFunctions.LoginUserID;
            CRMLoginUser entLoginUser = dbCRM.CRMLoginUsers.Where(x => x.id == iLogin).SingleOrDefault();
            if (entLoginUser.FK_EmployeeID == null || entLoginUser.issupervisor == true)
            {
                cmbEmployee.SelectedValue = 0;
                lblDownArrowEmployee.Enabled = true;
                LockEmployee = false;
            }
            else
            {
                int iEmployeeID = dbCRM.CRMLoginUsers.Where(x => x.id == iLogin).SingleOrDefault().FK_EmployeeID.ToInt32();
                cmbEmployee.SelectedValue = iEmployeeID;
                lblDownArrowEmployee.Enabled = false;
                LockEmployee = true;
            }
            lblEmployee.Text = cmbEmployee.Text;
        }
        private void LoadPeriods()
        {
            dbCRM = atContext3.CreateContext();
            List<MasterValue> preriods = new List<MasterValue>();
            preriods.Add(new MasterValue() { id = 0, Name = MessageKeys.MsgToday });
            preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgThisWeek });
            preriods.Add(new MasterValue() { id = 2, Name = MessageKeys.MsgThisMonth });
            preriods.Add(new MasterValue() { id = 3, Name = MessageKeys.MsgThisYear });
            preriods.Add(new MasterValue() { id = 4, Name = MessageKeys.MsgThisFinancialPeriod });
            cmbPeriods.DataSource = preriods;
            cmbPeriods.DisplayMember = "Name";
            cmbPeriods.ValueMember = "id";
            cmbPeriods.SelectedValue = 0;
            lblPeriods.Text = cmbPeriods.Text;
        }
        public void PopulateGraph()
        {
            if (_onLoad)
            {
                if (Graphs.Graph.Default.ActivitiesPeriod != 0)
                {
                    cmbPeriods.SelectedValue = Graphs.Graph.Default.ActivitiesPeriod;
                }
                _onLoad = false;
            }
            DateTime dtFromDate, dtToDate;
            dtFromDate = dtToDate = DateTime.Now;
            if (cmbPeriods.SelectedValue.ToInt32() == 0)
            {
                dtFromDate = DateTime.Now.ToBegin();
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 1)
            {
                dtFromDate = DateTime.Now.ToBegin();
                dtToDate = DateTime.Now.ToEnd().AddDays(7);
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 2)
            {
                dtFromDate = DateTime.Now.ToBegin();
                dtToDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 3)
            {
                dtFromDate = DateTime.Now.ToBegin();
                dtToDate = new DateTime(DateTime.Now.Year, 12, DateTime.DaysInMonth(DateTime.Now.Year, 12));
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 4)
            {
                dtFromDate = DateTime.Now.ToBegin();
                dtToDate = GlobalFunctions.dtFinancialToDate;
            }

            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.SelectedValue));
            sqlParameters.Add(new SqlParameter("FromDate", dtFromDate));
            sqlParameters.Add(new SqlParameter("ToDate", dtToDate));
            sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahActivitiesList", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        #endregion

        #region Form Events
        private void frmActivitiesList_Load(object sender, EventArgs e)
        {
            _onLoad = false;
            if (cmbEmployee.Text != "")
            {
                lblEmployee.Text = cmbEmployee.Text;
            }
            if (cmbPeriods.Text != "")
            {
                lblPeriods.Text = cmbPeriods.Text;
            }
            if (LockEmployee)
            {
                cmbEmployee.Enabled = false;
                Col_Employee.Visible = false;
            }
        }
        private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                PopulateGraph();
            }
        }
        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmployee.Text != "")
            {
                lblEmployee.Text = cmbEmployee.Text;
            }
            else
            {
                lblEmployee.Text = "";
            }
        }
        private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.ActivitiesPeriod = cmbPeriods.SelectedValue.ToInt32();
                Graphs.Graph.Default.Save();
                PopulateGraph();
            }
        }
        private void cmbPeriods_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPeriods.Text != "")
            {
                lblPeriods.Text = cmbPeriods.Text;
            }
            else
            {
                lblPeriods.Text = "";
            }
        }
        private void lblDownArrowEmployee_Click(object sender, EventArgs e)
        {
            if (lblDownArrowEmployee.Enabled)
                cmbEmployee.DroppedDown = true;
        }
        private void lblDownArrowPeriods_Click(object sender, EventArgs e)
        {
            cmbPeriods.DroppedDown = true;
        }
        private void dgDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ANIHelper aniHelper = new ANIHelper();
            int id = dgDetails.Rows[e.RowIndex].Cells[0].Value.ToInt32();
            string Type = dgDetails.Rows[e.RowIndex].Cells[2].Value.ToString();
            if (Type == "Lead Demo")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmLeadDemo, id);
            }
            else if (Type == "Lead Meeting")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmLeadMeeting, id);
            }
            else if (Type == "Deal Demo")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealDemo, id);
            }
            else if (Type == "Deal Meeting")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmDealMeeting, id);
            }
            else if (Type == "Task")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmTask, id);
            }
            else if (Type == "Task Meeting")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmMeeting, id);
            }
        }
        #endregion
    }
}
