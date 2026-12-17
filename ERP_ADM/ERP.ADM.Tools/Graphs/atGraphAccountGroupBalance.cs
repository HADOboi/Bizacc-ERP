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
	public partial class atGraphAccountGroupBalance : UserControl
	{
		bool _onLoad = true;
		Image graphimage;
		public atGraphAccountGroupBalance()
		{
			DoubleBuffered = true;
			InitializeComponent();			
		}
		public System.Windows.Forms.DataVisualization.Charting.Chart ChartControl
		{
			get { return chAccountGroup; }
		}

        public override Color BackColor
        {
            get
            {
                return base.BackColor;
            }
            set
            {
                base.BackColor = value;
                chAccountGroup.BackColor = value;
            }
        }
		public void PopulateGraph()
		{
			if(_onLoad)
			{
				PopulateCombo();
				if (Graphs.Graph.Default.AccountGroupBalancePeriod != 0)
				{
					cmbPeriods.SelectedValue = Graphs.Graph.Default.AccountGroupBalancePeriod;
				}
				if (Graphs.Graph.Default.AccountGroupBalanceUnder != 0)
				{
					cmbUnderGroup.SelectedValue = Graphs.Graph.Default.AccountGroupBalanceUnder;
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
			sqlParameters.Add(new SqlParameter("iUnderGroupID", cmbUnderGroup.SelectedValue.ToInt32()));
			sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
			DataSet ds = sqlHelper.ExecuteProcedure("sp_GraphAccountGroupBalance", sqlParameters);
			chAccountGroup.DataSource = ds;

			chAccountGroup.Series["Balancesheet"].YValueMembers = "Amount";
			chAccountGroup.Series["Balancesheet"].XValueMember = "Head";
			

			if(GlobalFunctions.sCompanyCurrencySymbol != "")
			{
				chAccountGroup.ChartAreas[0].AxisY.LabelStyle.Format = GlobalFunctions.sCompanyCurrencySymbol + " {N}";
			}
			lblTotal.Text = MessageKeys.MsgTotal + " : " + ds.Tables[0].Compute("Sum(Amount)", string.Empty).ToString2().ToDecimal()
							.ToString("N" + GlobalFunctions.CompanyNoofDecimals);
			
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
			List<int> filter1 = db.AccountGroups.Select(x => (int)x.Under).ToList();
			List<int> filter2 = db.AccountLedgers.Select(x => x.FK_AccountGroupID).ToList();
			List<AccountGroup> groups = db.AccountGroups.Where(x => (filter1.Contains(x.id) || filter2.Contains(x.id)))
										.OrderBy(x => x.GroupName).ToList();
			cmbUnderGroup.DataSource = groups;
			cmbUnderGroup.DisplayMember = "GroupName";
			cmbUnderGroup.ValueMember = "id";
			cmbUnderGroup.DropDownHeight = 300;
			cmbUnderGroup.SelectedValue = (int)ENAccountGroups.BalanceSheet;
			
		}

		private void cmbPeriods_SelectedValueChanged(object sender, EventArgs e)
		{
			if(!_onLoad)
			{
				Graphs.Graph.Default.AccountGroupBalancePeriod = cmbPeriods.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}

		private void cmbUnderGroup_SelectedValueChanged(object sender, EventArgs e)
		{
			if(!_onLoad)
			{
				Graphs.Graph.Default.AccountGroupBalanceUnder = cmbUnderGroup.SelectedValue.ToInt32();
				Graphs.Graph.Default.Save();
				PopulateGraph();
			}
		}

		private void chAssetLiability_MouseEnter(object sender, EventArgs e)
		{
			//chAssetLiability.Series["Balancesheet"].IsValueShownAsLabel = true;
		}

		private void chAssetLiability_MouseLeave(object sender, EventArgs e)
		{
			//chAssetLiability.Series["Balancesheet"].IsValueShownAsLabel = false;
		}

		private void atGraphAccountGroupBalance_Load(object sender, EventArgs e)
		{
			lblTotal.Top = this.Height / 2 + chAccountGroup.ChartAreas[0].Position.Y.ToInt32();
		}


	}
}
