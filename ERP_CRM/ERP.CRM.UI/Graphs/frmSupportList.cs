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
    public partial class frmSupportList : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        bool LockEmployee = false;
        #endregion

        #region Constructor
        public frmSupportList()
        {
            DoubleBuffered = true;
            InitializeComponent();
            PopulateEmployee();
            PopulateStatus();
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
        private void PopulateStatus()
        {
            dbCRM = atContext3.CreateContext();
            List<CRMMasterValue> entLeadStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStatus && x.id != (int)atACC.CRM.ORM.ENMVSupportStatus.Close).ToList();
            CRMMasterValue entLeadStatus = new CRMMasterValue();
            entLeadStatus.EnglishCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entLeadStatus.ArabicCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entLeadStatuses.Add(entLeadStatus);
            cmbStatus.DataSource = entLeadStatuses.OrderBy(x => x.id).ToList();
            cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
            cmbStatus.ValueMember = "id";
            lblStatus.Text = cmbStatus.Text;
        }
        public void PopulateGraph()
        {
            if (_onLoad)
            {
                if (Graphs.Graph.Default.SupportStatus != 0) 
                {
                    cmbStatus.SelectedValue = Graphs.Graph.Default.SupportStatus;
                }
                _onLoad = false;
            }
            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameters.Add(new SqlParameter("Employee", cmbEmployee.SelectedValue));
            sqlParameters.Add(new SqlParameter("Status", cmbStatus.SelectedValue));
            sqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahSupportList", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        #endregion

        #region Form Events
        private void frmSupportList_Load(object sender, EventArgs e)
        {
            _onLoad = false;
            if (cmbStatus.Text != "")  
            {
                lblStatus.Text = cmbStatus.Text;
            }
            if (cmbEmployee.Text != "")
            {
                lblEmployee.Text = cmbEmployee.Text;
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
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.SupportStatus = cmbStatus.SelectedValue.ToInt32();
                Graphs.Graph.Default.Save();
                PopulateGraph();
            }
        }
        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbStatus.Text != "")
            {
                lblStatus.Text = cmbStatus.Text;
            }
            else
            {
                lblStatus.Text = "";
            }
        }
        private void lblDownArrowEmployee_Click(object sender, EventArgs e)
        {
            if (lblDownArrowEmployee.Enabled)
                cmbEmployee.DroppedDown = true;
        }
        private void lblDownArrowStatus_Click(object sender, EventArgs e)
        {
            cmbStatus.DroppedDown = true; 
        }
        private void dgDetails_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            ANIHelper aniHelper = new ANIHelper();
            int id = dgDetails.Rows[e.RowIndex].Cells[0].Value.ToInt32();
            aniHelper.DrillDownTransaction(EnContextID.CRM_frmSupportEntry, id);
        }
        #endregion
    }
}
