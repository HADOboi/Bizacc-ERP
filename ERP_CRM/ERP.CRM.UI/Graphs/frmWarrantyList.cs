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
    public partial class frmWarrantyList : UserControl
    {
        #region Private Variables
        bool _onLoad = true;
        atACCContextEntities3 dbCRM;
        #endregion

        #region Constructor
        public frmWarrantyList()
        {
            DoubleBuffered = true;
            InitializeComponent();
            LoadPeriods();
            PopulateGraph();
        }
        #endregion

        #region Populate Methods
        private void LoadPeriods()
        {
            dbCRM = atContext3.CreateContext();
            List<MasterValue> preriods = new List<MasterValue>();
            preriods.Add(new MasterValue() { id = 0, Name = MessageKeys.MsgToday });
            preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgThisWeek });
            preriods.Add(new MasterValue() { id = 2, Name = MessageKeys.MsgLastWeek });
            preriods.Add(new MasterValue() { id = 3, Name = MessageKeys.MsgThisMonth });
            preriods.Add(new MasterValue() { id = 4, Name = MessageKeys.MsgThisYear });
            preriods.Add(new MasterValue() { id = 5, Name = MessageKeys.MsgThisFinancialPeriod });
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
                if (Graphs.Graph.Default.WarrantyPeriod != 0)
                {
                    cmbPeriods.SelectedValue = Graphs.Graph.Default.WarrantyPeriod;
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
                dtFromDate = DateTime.Now.ToBegin().AddDays(-7);
                dtToDate = DateTime.Now.ToEnd();
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 3)
            {
                dtFromDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtToDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 4)
            {
                dtFromDate = new DateTime(DateTime.Now.Year,1, 1);
                dtToDate = new DateTime(DateTime.Now.Year, 12, DateTime.DaysInMonth(DateTime.Now.Year, 12));
            }
            if (cmbPeriods.SelectedValue.ToInt32() == 5)
            {
                dtFromDate = GlobalFunctions.dtFinancialFromDate;
                dtToDate = GlobalFunctions.dtFinancialToDate;
            }
            SqlHelper3 sqlHelper = new SqlHelper3();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            sqlParameters.Add(new SqlParameter("FromDate", dtFromDate));
            sqlParameters.Add(new SqlParameter("ToDate", dtToDate));
            DataSet ds = sqlHelper.ExecuteProcedure("SPCRM_GrpahWarrantyList", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        #endregion

        #region Framework Events
        private void frmWarrantyList_Load(object sender, EventArgs e)
        {
            _onLoad = false;
            if (cmbPeriods.Text != "")
            {
                lblPeriods.Text = cmbPeriods.Text;
            }
        }
        private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
        {
            if (!_onLoad)
            {
                Graphs.Graph.Default.WarrantyPeriod = cmbPeriods.SelectedValue.ToInt32();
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
        private void lblDownArrowPeriods_Click(object sender, EventArgs e)
        {
            cmbPeriods.DroppedDown = true;
        }
        private void dgDetails_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ANIHelper aniHelper = new ANIHelper();
            int id = dgDetails.Rows[e.RowIndex].Cells[0].Value.ToInt32();
            string Type = dgDetails.Rows[e.RowIndex].Cells[1].Value.ToString();
            if (Type == "SIW")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmSalesInvoice, id);
            }
            if (Type == "OPW")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmOpeningWarranty, id);
            }
            if (Type == "WRE")
            {
                aniHelper.DrillDownTransaction(EnContextID.CRM_frmWarrantyRenewal, id);
            }
        }
        #endregion
    }
}
