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

namespace atACC.CRM.UI.User_Controls
{
    public partial class frmRatingView : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        bool LockEmployee = false;
        #endregion

        #region Constructor
        public frmRatingView()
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
            CRMLoginUser entLoginUser = dbCRM.CRMLoginUsers.Where(x=>x.id == iLogin).SingleOrDefault();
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
            preriods.Add(new MasterValue() { id = 0, Name = MessageKeys.MsgAll });
            preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgLastWeek });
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
                if (Graphs.Graph.Default.RatingPeriod != 0)
                {
                    cmbPeriods.SelectedValue = Graphs.Graph.Default.RatingPeriod;
                }
                _onLoad = false;
            }
            DateTime dtFromDate, dtToDate;
            dtFromDate = dtToDate = DateTime.Now;
            if (cmbPeriods.SelectedValue.ToInt32() == 0)
            {
                dtFromDate = new DateTime(2020, 1, 1);
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 1)
            {
                dtFromDate = DateTime.Now.ToBegin().AddDays(-7);
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 2)
            {
                dtFromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1, 0, 0, 0);
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 3)
            {
                dtFromDate = new DateTime(DateTime.Now.Year, 1, 1, 0, 0, 0);
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 4)
            {
                dtFromDate = GlobalFunctions.dtFinancialFromDate;
                dtToDate = DateTime.Now.ToEnd();
            }

            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.SelectedValue));
            sqlParameters.Add(new SqlParameter("FromDate", dtFromDate));
            sqlParameters.Add(new SqlParameter("ToDate", dtToDate));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahRating", sqlParameters);
            chrRatingList.DataSource = ds;

            chrRatingList.Series["Lead"].YValueMembers = "LeadRatingCount";
            chrRatingList.Series["Deal"].YValueMembers = "DealRatingCount";

            chrRatingList.Series["Lead"].XValueMember = "RatingName";
            chrRatingList.Series["Deal"].XValueMember = "RatingName";

            chrRatingList.ChartAreas[0].AxisX.Interval = 1;
        }
        #endregion

        #region Form Events
        private void frmRatingView_Load(object sender, EventArgs e)
        {
            _onLoad = false;
            if (cmbPeriods.Text != "")
            {
                lblPeriods.Text = cmbPeriods.Text;
            }
            if (cmbEmployee.Text != "")
            {
                lblEmployee.Text = cmbEmployee.Text;
            }
            if (LockEmployee)
                cmbEmployee.Enabled = false;
        }
        public System.Windows.Forms.DataVisualization.Charting.Chart ChartControl
        {
            get { return chrRatingList; }
        }
        private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.RatingPeriod = cmbPeriods.SelectedValue.ToInt32();
                Graphs.Graph.Default.Save();
                PopulateGraph();
            }
        }
        private void cmbEmployee_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                PopulateGraph();
            }
        }
        private void lblDownArrowPeriods_Click(object sender, EventArgs e)
        {
            cmbPeriods.DroppedDown = true;
        }
        private void lblDownArrowEmployee_Click(object sender, EventArgs e)
        {
            if(lblDownArrowEmployee.Enabled)
               cmbEmployee.DroppedDown = true;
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
        #endregion
    }
}
