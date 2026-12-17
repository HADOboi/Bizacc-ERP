using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.SqlClient;
using atACCFramework.BaseClasses;
using atACC.Common;

namespace atACC.ADM.Tools
{
    public partial class GraphFastMovingItems : UserControl
    {
		bool _onLoad = true;
		public GraphFastMovingItems()
        {
			DoubleBuffered = true;
			InitializeComponent();
        }
		public void PopulateGraph()
		{
			if (_onLoad)
			{
				PopulateCombo();
				if (Graphs.Graph.Default.SalesPeriod != 0)
				{
					cmbPeriods.SelectedValue = Graphs.Graph.Default.SalesPeriod;
				}
				_onLoad = false;
			}
			DateTime dtFrom = GlobalFunctions.dtFinancialFromDate.Date;
			DateTime dtTo = DateTime.Now.Date.ToEnd();
			if(cmbPeriods.Text == MessageKeys.MsgThisYear)
            {
				dtFrom = new DateTime(DateTime.Now.Year, 1, 1);
			}
			else if(cmbPeriods.Text == MessageKeys.MsgThisMonth)
			{
				dtFrom = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
			}
			else if (cmbPeriods.Text == MessageKeys.MsgLastWeek)
			{
				dtFrom = dtTo.AddDays(-7);
			}
			SqlHelper sqlHelper = new SqlHelper();
			List<SqlParameter> sqlParameters = new List<SqlParameter>
						{
							new SqlParameter("FromDate", dtFrom),
							new SqlParameter("Todate", dtTo),
							new SqlParameter("GroupID", 1),
							new SqlParameter("Fast",  1 ),
							new SqlParameter("Slow", '0'),
							new SqlParameter("Group", '0'),
							new SqlParameter("All", 1 ),
							new SqlParameter("TopItem", "10"),
							new SqlParameter("UserField1",""),
							new SqlParameter("UserField2",""),
							new SqlParameter("UserField3",""),
							new SqlParameter("UserField4",""),
							new SqlParameter("UserField5",""),
							new SqlParameter("UserField6",""),
							new SqlParameter("UserField7",""),
							new SqlParameter("UserField8",""),
							new SqlParameter("UserField9",""),
							new SqlParameter("UserField10",""),
							new SqlParameter("BranchID",GlobalFunctions.LoginLocationID),
							new SqlParameter("BasedOn", 2),
							new SqlParameter("Salesman", cmbSalesman.SelectedValue.ToInt32())
						};
			DataSet ds = sqlHelper.ExecuteProcedure("SPFastorSlowMovingItem", sqlParameters);
			chFastMoving.DataSource = ds;

			chFastMoving.Series["FastMoving"].YValueMembers = "ratio";// "ProductName";
			chFastMoving.Series["FastMoving"].XValueMember = "ProductName";// "ratio";
			

			if (GlobalFunctions.sCompanyCurrencySymbol != "")
			{
				chFastMoving.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}";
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
			cmbPeriods.SelectedValue = 1;   //week

			//Salesman
			atACCContextEntities db = atContext.CreateContext();
			List<Employee> empls = db.Employees
				.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x => x.Name).ToList();
			empls.Add(new Employee() { id = 0, Name = MessageKeys.MsgAll });
			cmbSalesman.DataSource = empls;
			cmbSalesman.DisplayMember = "Name";
			cmbSalesman.ValueMember = "id";
			cmbSalesman.SelectedValue = 0;  //All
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
