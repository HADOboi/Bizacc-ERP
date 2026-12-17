using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace BugTracker
{
	public partial class StatusReport : Form
	{
		BugTrackerEntities db;
		List<BugClass> entBugClass;
		List<MasterValue> entBugStatus;
		public StatusReport()
		{
			InitializeComponent();
		}

		private void StatusReport_Load(object sender, EventArgs e)
		{
			db = new BugTrackerEntities();
			List<MasterValue> mvs = db.MasterValues.Where(x => x.MasterTypeID == 2).ToList();
			int Total = 0;
			mvs = GetCustomStatusOrder(mvs);
			foreach(MasterValue mv in mvs)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mv.id).Count();
				if(c > 0)
				{
					dataGridView1.Rows.Add(mv.Name, c);
				}
				Total += c;
			}
			dataGridView1.Rows.Add("", "");
			dataGridView1.Rows.Add("Total", Total);		
		}
		private List<MasterValue> GetCustomStatusOrder(List<MasterValue> entBugStatus)
		{
			List<MasterValue> newBugStatus = new List<MasterValue>();

			MasterValue mvStat = entBugStatus.Where(x => x.id == 3).SingleOrDefault();
			if(mvStat != null)
				newBugStatus.Add(mvStat);

			mvStat = entBugStatus.Where(x => x.id == 1011).SingleOrDefault();
			if(mvStat != null)
				newBugStatus.Add(mvStat);

			mvStat = entBugStatus.Where(x => x.id == 1012).SingleOrDefault();
			if(mvStat != null)
				newBugStatus.Add(mvStat);

			mvStat = entBugStatus.Where(x => x.id == 7).SingleOrDefault();
			if(mvStat != null)
				newBugStatus.Add(mvStat);

			mvStat = entBugStatus.Where(x => x.id == 10).SingleOrDefault();
			if(mvStat != null)
				newBugStatus.Add(mvStat);

			List<MasterValue> mvOtheeStats = entBugStatus
				.Where(x => (x.id != 10 && x.id != 7 && x.id != 1012 && x.id != 1011 && x.id != 3)).ToList();
			foreach(var item in mvOtheeStats)
			{
				newBugStatus.Add(item);
			}
			return newBugStatus;
		}
	}
}
