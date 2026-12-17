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
using atACCORM;
using System.Data.SqlClient;
using System.Globalization;
using atACC.CommonMessages;

namespace atACC.ADM.Tools
{
	public partial class atGraphSales : UserControl
	{
		bool _onLoad = true;
		public atGraphSales()
		{
			DoubleBuffered = true;
			InitializeComponent();			
		}
		public System.Windows.Forms.DataVisualization.Charting.Chart ChartControl
		{
			get { return chSales; }
		}
		public void PopulateGraph()
		{
			if(_onLoad)
			{
				PopulateCombo();
				if (Graphs.Graph.Default.SalesPeriod != 0)
				{
					cmbPeriods.SelectedValue = Graphs.Graph.Default.SalesPeriod;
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
			sqlParameters.Add(new SqlParameter("iSalesman", cmbSalesman.SelectedValue.ToInt32()));
			sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
			DataSet ds = sqlHelper.ExecuteProcedure("sp_GraphSales", sqlParameters);
			chSales.DataSource = ds;

			chSales.Series["Sales"].YValueMembers = "Total";
			chSales.Series["Sales"].XValueMember = "Period";
			if(cmbPeriods.Text == MessageKeys.MsgThisYear || cmbPeriods.Text == MessageKeys.MsgThisFinancialPeriod)
			{
				chSales.ChartAreas[0].AxisX.Interval = cmbPeriods.Text == MessageKeys.MsgThisYear
					? 1
					: 3 * ((dtTo - dtFrom).Days / 365);
			}
			else
			{
				chSales.ChartAreas[0].AxisX.Interval = cmbPeriods.Text == MessageKeys.MsgLastWeek ? 1 : 2;					
			}

			if(GlobalFunctions.sCompanyCurrencySymbol != "")
			{
				chSales.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}";
			}
		}
		private void PopulateCombo()
		{
			List<MasterValue> preriods = new List<MasterValue>();
			preriods.Add(new MasterValue() { id = 1, Name = MessageKeys.MsgLastWeek  });
			preriods.Add(new MasterValue() { id = 2, Name = MessageKeys.MsgThisMonth });
			preriods.Add(new MasterValue() { id = 3, Name = MessageKeys.MsgThisYear });
			preriods.Add(new MasterValue() { id = 4, Name = MessageKeys.MsgThisFinancialPeriod });
			cmbPeriods.DataSource = preriods;
			cmbPeriods.DisplayMember = "Name";
			cmbPeriods.ValueMember = "id";
			cmbPeriods.SelectedValue = 1;	//week

			//Salesman
			atACCContextEntities db = atContext.CreateContext();
			List<Employee> empls = db.Employees
				.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
			empls.Add(new Employee() { id = 0, Name = MessageKeys.MsgAll });
			cmbSalesman.DataSource = empls;
			cmbSalesman.DisplayMember = "Name";
			cmbSalesman.ValueMember = "id";
			cmbSalesman.SelectedValue = 0;	//All
		}
		private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
		{
			if (!_onLoad)
			{
				Graphs.Graph.Default.SalesPeriod = cmbPeriods.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}

		private void cmbSalesman_SelectedValueChanged(object sender, EventArgs e)
		{
			if (!_onLoad)
			{
				PopulateGraph();
			}
		}

	}
}
