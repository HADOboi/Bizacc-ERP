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
	public partial class atGraphProductGroupSales : UserControl
	{
		bool _onLoad = true;
		public atGraphProductGroupSales()
		{
			DoubleBuffered = true;
			InitializeComponent();
		}
		public System.Windows.Forms.DataVisualization.Charting.Chart ChartControl
		{
			get { return chProductGroupSales; }
		}
		public void PopulateGraph()
		{
			if(_onLoad)
			{
				PopulateCombo();
				if (Graphs.Graph.Default.ProductGroupSalesPeriod != 0)
				{
					cmbPeriods.SelectedValue = Graphs.Graph.Default.ProductGroupSalesPeriod;
				}
				if (Graphs.Graph.Default.ProductGroupSalesGroup != 0)
				{
					cmbGroup.SelectedValue = Graphs.Graph.Default.ProductGroupSalesGroup;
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
			sqlParameters.Add(new SqlParameter("iGroupID", cmbGroup.SelectedValue.ToInt32()));
			sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
			DataSet ds = sqlHelper.ExecuteProcedure("sp_GraphProductGroupSales", sqlParameters);
			chProductGroupSales.DataSource = ds;

			chProductGroupSales.Series["Amount"].XValueMember = "GroupName";
			chProductGroupSales.Series["Amount"].YValueMembers = "TotalAmt";


			chProductGroupSales.ChartAreas[0].AxisX.Interval = 1;
			if(GlobalFunctions.sCompanyCurrencySymbol != "")
			{
				chProductGroupSales.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}";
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

			atACCContextEntities db = atContext.CreateContext();
			cmbGroup.DataSource = db.ProductGroups.OrderBy(x => x.Name).ToList();
			cmbGroup.DisplayMember = "Name";
			cmbGroup.ValueMember = "id";
			cmbGroup.SelectedValue = 1;
		}
		private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
		{
			if(!_onLoad)
			{
				Graphs.Graph.Default.ProductGroupSalesPeriod = cmbPeriods.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}

		private void cmbGroup_SelectedValueChanged(object sender, EventArgs e)
		{
			if(!_onLoad)
			{
				Graphs.Graph.Default.ProductGroupSalesGroup = cmbGroup.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}
		
	}
}
