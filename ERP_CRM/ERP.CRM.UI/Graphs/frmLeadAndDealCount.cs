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
    public partial class frmLeadAndDealCount : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        bool LockEmployee = false;
        #endregion

        #region Constructor
        public frmLeadAndDealCount()
        {
            DoubleBuffered = true;
            InitializeComponent();
            PopulateEmployee();
            LoadPeriods();
            LoadLeadStatus();
            LoadDealStatus();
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
        private void LoadLeadStatus()
        {
            dbCRM = atContext3.CreateContext();
            List<CRMMasterValue> entLeadStatuses = dbCRM.CRMMasterValues.Where(x=>x.FK_MasterTypeID == (int)ENCRMMasterType.LeadStatus && x.id != (int)atACC.CRM.ORM.ENMVLeadStatus.Close).ToList();
            CRMMasterValue entLeadStatus = new CRMMasterValue();
            entLeadStatus.EnglishCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entLeadStatus.ArabicCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entLeadStatuses.Add(entLeadStatus);
            cmbLeadStatus.DataSource = entLeadStatuses.OrderBy(x => x.id).ToList();
            cmbLeadStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
            cmbLeadStatus.ValueMember = "id";
            lblLeadStatus.Text = cmbLeadStatus.Text;
        }
        private void LoadDealStatus()
        {
            dbCRM = atContext3.CreateContext();
            List<CRMMasterValue> entDealStatuses = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.DealStatus && x.id != (int)atACC.CRM.ORM.ENMVDealStatus.Close).ToList();
            CRMMasterValue entDealStatus = new CRMMasterValue();
            entDealStatus.EnglishCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entDealStatus.ArabicCaption = MessageKeys.MsgAll + " " + MessageKeys.MsgStatus;
            entDealStatuses.Add(entDealStatus);
            cmbDealStatus.DataSource = entDealStatuses.OrderBy(x => x.id).ToList();
            cmbDealStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
            cmbDealStatus.ValueMember = "id";
            lblDealStatus.Text = cmbDealStatus.Text;
        }
        public void PopulateGraph()
        {
            if (_onLoad)
            {
                if (Graphs.Graph.Default.LeadAndDealPeriod != 0)
                {
                    cmbPeriods.SelectedValue = Graphs.Graph.Default.LeadAndDealPeriod;
                }
                if (Graphs.Graph.Default.LeadStatus != 0)
                {
                    cmbLeadStatus.SelectedValue = Graphs.Graph.Default.LeadStatus;
                }
                if (Graphs.Graph.Default.DealStatus != 0)
                {
                    cmbDealStatus.SelectedValue = Graphs.Graph.Default.DealStatus;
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
            sqlParameters.Add(new SqlParameter("LeadStatus", cmbLeadStatus.SelectedValue));
            sqlParameters.Add(new SqlParameter("DealStatus", cmbDealStatus.SelectedValue));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahLeadAndDealCount", sqlParameters);
            int iNoOfLead, iNoOfPendingLead, iNoOfClosedLead,iNoOfDeal, iNoOfPendingDeal,iNoOfClosedDeal;
            decimal intLeadGraphPerc,intDealGraphPerc;
            iNoOfLead = ds.Tables[0].Rows[0][0].ToInt32();
            iNoOfPendingLead = ds.Tables[0].Rows[0][1].ToInt32();
            iNoOfDeal = ds.Tables[0].Rows[0][2].ToInt32();
            iNoOfPendingDeal = ds.Tables[0].Rows[0][3].ToInt32();
            iNoOfClosedLead = iNoOfLead - iNoOfPendingLead;
            iNoOfClosedDeal = iNoOfDeal - iNoOfPendingDeal;
            if (iNoOfLead > 0)
            {
                cpBarLead.Enabled = true;
                lblLeadNoRecord.Visible = false;
                intLeadGraphPerc = ((decimal)iNoOfClosedLead / (decimal)iNoOfLead) * 100;
                cpBarLead.Value = Math.Round(intLeadGraphPerc, 0).ToInt32();
            }
            else
            {
                cpBarLead.Enabled = false;
                lblLeadNoRecord.Visible = true;
                cpBarLead.Value = 0;
            }
            if (iNoOfDeal > 0)
            {
                cpBarDeal.Enabled = true;
                lblDealNoRecord.Visible = false;
                intDealGraphPerc = ((decimal)iNoOfClosedDeal / (decimal)iNoOfDeal) * 100;
                cpBarDeal.Value = Math.Round(intDealGraphPerc,0).ToInt32();
            }
            else
            {
                cpBarDeal.Enabled = false;
                lblDealNoRecord.Visible = true;
                cpBarDeal.Value = 0;
            }
            lblPendingLeadCount.Text = MessageKeys.MsgPending + " : " + iNoOfPendingLead + "/" + iNoOfLead;
            lblPendingDealCount.Text = MessageKeys.MsgPending + " :  " + iNoOfPendingDeal + "/" + iNoOfDeal;
        }
        #endregion

        #region Form Events
        private void frmLeadAndDealCount_Load(object sender, EventArgs e)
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
            if(cmbLeadStatus.Text != "")
            {
                lblLeadStatus.Text = cmbLeadStatus.Text;
            }
            if (lblDealStatus.Text != "")
            {
                lblDealStatus.Text = cmbDealStatus.Text;
            }
            if (LockEmployee)
                cmbEmployee.Enabled = false;
        }
        private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.LeadAndDealPeriod = cmbPeriods.SelectedValue.ToInt32();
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
        private void cmbLeadStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.LeadStatus = cmbLeadStatus.SelectedValue.ToInt32();
                Graphs.Graph.Default.Save();
                PopulateGraph();
            }
        }
        private void cmbDealStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.DealStatus = cmbDealStatus.SelectedValue.ToInt32();
                Graphs.Graph.Default.Save();
                PopulateGraph();
            }
        }
        private void lblDownArrowPeriods_Click(object sender, EventArgs e)
        {
            cmbPeriods.DroppedDown = true;
        }
        private void lblDownArrowEmployee_Click(object sender, EventArgs e)
        {
            if (lblDownArrowEmployee.Enabled)
                cmbEmployee.DroppedDown = true;
        }
        private void lblDownArrowLeadStatus_Click(object sender, EventArgs e)
        {
            cmbLeadStatus.DroppedDown = true; 
        }
        private void lblDownArrowDealStatus_Click(object sender, EventArgs e)
        {
            cmbDealStatus.DroppedDown = true; 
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
        private void cmbLeadStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLeadStatus.Text != "")
            {
                lblLeadStatus.Text = cmbLeadStatus.Text; 
            }
            else
            {
                lblLeadStatus.Text = "";
            }
        }
        private void cmbDealStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDealStatus.Text != "")
            {
                lblDealStatus.Text = cmbDealStatus.Text; 
            }
            else
            {
                lblDealStatus.Text = "";
            }
        }
        #endregion
    }
}
