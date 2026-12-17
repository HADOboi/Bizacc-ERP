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
    public partial class frmRevenue : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        bool LockEmployee = false;
        #endregion

        #region Constructor
        public frmRevenue()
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
            preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgLastWeek });
            preriods.Add(new MasterValue() { id = 2, Name = MessageKeys.MsgThisMonth });
            preriods.Add(new MasterValue() { id = 3, Name = MessageKeys.MsgThisYear });
            preriods.Add(new MasterValue() { id = 4, Name = MessageKeys.MsgThisFinancialPeriod });
            cmbPeriods.DataSource = preriods;
            cmbPeriods.DisplayMember = "Name";
            cmbPeriods.ValueMember = "id";
            cmbPeriods.SelectedValue = 1;
            lblPeriods.Text = cmbPeriods.Text;
        }
        public void PopulateGraph()
        {
            if (_onLoad)
            {
                if (Graphs.Graph.Default.RevenuePeriod != 0)
                {
                    cmbPeriods.SelectedValue = Graphs.Graph.Default.RevenuePeriod;
                }
                _onLoad = false;
            }
            DateTime dtFromDate = GlobalFunctions.dtFinancialFromDate.Date;
            DateTime dtToDate = DateTime.Now.Date;

            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.SelectedValue));
            sqlParameters.Add(new SqlParameter("Mode", cmbPeriods.SelectedValue.ToInt32()));
            sqlParameters.Add(new SqlParameter("FromDate", dtFromDate));
            sqlParameters.Add(new SqlParameter("ToDate", dtToDate));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahRevenue", sqlParameters);
            chrRevenue.DataSource = ds;

            chrRevenue.Series["Sales"].YValueMembers = "Sales";
            chrRevenue.Series["Warranty Renewal"].YValueMembers = "WarrantyRenewal";
            chrRevenue.Series["Support"].YValueMembers = "Support";

            chrRevenue.Series["Sales"].XValueMember = "Period";
            chrRevenue.Series["Warranty Renewal"].XValueMember = "Period";
            chrRevenue.Series["Support"].XValueMember = "Period";

            chrRevenue.ChartAreas[0].AxisX.Interval = 1;
            if (cmbPeriods.Text == MessageKeys.MsgThisYear || cmbPeriods.Text == MessageKeys.MsgThisFinancialPeriod)
            {
                chrRevenue.ChartAreas[0].AxisX.Interval = cmbPeriods.Text == MessageKeys.MsgThisYear
                    ? 1
                    : 3 * ((dtToDate - dtFromDate).Days / 365);
            }
            else
            {
                chrRevenue.ChartAreas[0].AxisX.Interval = cmbPeriods.Text == MessageKeys.MsgLastWeek ? 1 : 2;
            }

            if (GlobalFunctions.sCompanyCurrencySymbol != "")
            {
                chrRevenue.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}";
            }
        }
        #endregion

        #region Form Events
        private void frmRevenue_Load(object sender, EventArgs e)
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
            get { return chrRevenue; }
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
                Graphs.Graph.Default.RevenuePeriod = cmbPeriods.SelectedValue.ToInt32();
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
        #endregion
    }
}
