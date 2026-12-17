using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCORM;
using System.Data.SqlClient;
using System.Globalization;

namespace atACC.ADM.Tools
{
	public partial class atGraphIncomeExpense : UserControl
	{
		bool _onLoad = true;
		public atGraphIncomeExpense()
		{
			DoubleBuffered = true;
			InitializeComponent();			
		}
		public System.Windows.Forms.DataVisualization.Charting.Chart ChartControl
		{
			get { return chIncomeExpense; }
		}
		public void PopulateGraph()
		{
			if(_onLoad)
			{
				PopulateCombo();
				if (Graphs.Graph.Default.IncomeExpensePeriod != 0)
				{
					cmbPeriods.SelectedValue = Graphs.Graph.Default.IncomeExpensePeriod;
				}
				_onLoad = false;
			}
			DateTime dtFrom = GlobalFunctions.dtFinancialFromDate.Date;
			DateTime dtTo = DateTime.Now.Date;
			
			SqlHelper sqlHelper = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>();
			sqlParameters.Add(new SqlParameter("dtFromDate", dtFrom));
			sqlParameters.Add(new SqlParameter("dtToDate", dtTo));
			sqlParameters.Add(new SqlParameter("iMode", cmbPeriods.SelectedValue.ToInt32()));
			sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
			DataSet ds = sqlHelper.ExecuteProcedure("sp_GraphIncomeExpense", sqlParameters);
			chIncomeExpense.DataSource = ds;
			
			chIncomeExpense.Series["Income"].YValueMembers = "Income";			
			chIncomeExpense.Series["Expense"].YValueMembers = "Expense";			
			chIncomeExpense.Series["Profit"].YValueMembers = "Profit";

			chIncomeExpense.Series["Income"].XValueMember = "Period";
			chIncomeExpense.Series["Expense"].XValueMember = "Period";
			chIncomeExpense.Series["Profit"].XValueMember = "Period";
			if(cmbPeriods.Text == MessageKeys.MsgThisYear || cmbPeriods.Text == MessageKeys.MsgThisFinancialPeriod)
			{
				chIncomeExpense.ChartAreas[0].AxisX.Interval = cmbPeriods.Text == MessageKeys.MsgThisYear
					? 1
					: 3 * ((dtTo - dtFrom).Days / 365);
			}
			else
			{
				chIncomeExpense.ChartAreas[0].AxisX.Interval = (cmbPeriods.Text == MessageKeys.MsgLastWeek)? 1: 2;
			}
			
			if(GlobalFunctions.sCompanyCurrencySymbol != "")
			{
				chIncomeExpense.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}"  ;
			}
		}
		private void PopulateCombo()
		{
			List<MasterValue> preriods = new List<MasterValue>();
			preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgLastWeek });
			preriods.Add(new MasterValue() { id = 2, Name = MessageKeys.MsgThisMonth });
			preriods.Add(new MasterValue() { id = 3, Name = MessageKeys.MsgThisYear });
			preriods.Add(new MasterValue() { id = 4, Name = MessageKeys.MsgThisFinancialPeriod });
			cmbPeriods.DataSource = preriods;
			cmbPeriods.DisplayMember = "Name";
			cmbPeriods.ValueMember = "id";
			cmbPeriods.SelectedValue = 1;
		}
		private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
		{
			if (!_onLoad)
			{
				Graphs.Graph.Default.IncomeExpensePeriod = cmbPeriods.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}

	}
}
