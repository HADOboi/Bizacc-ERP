using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Objects;
namespace BugTracker
{
    public partial class MainView : Form
    {
        BugTrackerEntities db;
        List<BugClass> entBugClass;
        List<MasterValue> entBugStatus;
		bool _OnLoad = true;
        public MainView()
        {
            InitializeComponent();
            db = new BugTrackerEntities();
        }
        private void fnPopulateBugs()
        {
			if(_OnLoad) { return; }
            entBugClass = new List<BugClass>();
            if (chkAll.Checked==false && cmbStatus.SelectedValue == null) { return; }
            int iStatus;
            iStatus = cmbStatus.SelectedValue == null ? 0 : Convert.ToInt32(cmbStatus.SelectedValue);
            if (txtSearch.Text == "")
            {
                entBugClass = (from bug in db.Bugs
                               join empTester in db.Employees.Where(x => x.DesignationID == 1)
                               on bug.FK_TesterID equals empTester.id into test
							   from tester in test.DefaultIfEmpty()
                               join empDev in db.Employees.Where(x => x.DesignationID == 2)
                               on bug.FK_DeveloperID equals empDev.id into dev
                               from empDeveloper in dev.DefaultIfEmpty()
                               join bugstat in db.MasterValues.Where(x => x.MasterTypeID == 2)
                               on bug.FK_BugStatus equals bugstat.id
                               where  EntityFunctions.TruncateTime(bug.BugDate)>=dtFrom.Value.Date 
                               && EntityFunctions.TruncateTime(bug.BugDate)<=dtTo.Value.Date
                               &&
                               (chkAll.Checked == false ? bug.FK_BugStatus == iStatus : true)
                               orderby bug.id
                               select new BugClass
                               {
                                   Id = bug.id,
                                   Bugdate = bug.BugDate,
                                   BugStatus = bugstat.Name,
                                   DeveloperName = empDeveloper == null ? "" : empDeveloper.Name,
								   TesterName = tester.Name == null ? "" : tester.Name,
                                   Remarks = bug.Remarks,
                                   BugDescription=bug.BugDescription
                               }).ToList();
            }
            else
            {
                int isrch = txtSearch.Text.ToInt32();
                entBugClass = (from bug in db.Bugs
                               join empTester in db.Employees.Where(x => x.DesignationID == 1)
                               on bug.FK_TesterID equals empTester.id
                               join empDev in db.Employees.Where(x => x.DesignationID == 2)
                               on bug.FK_DeveloperID equals empDev.id into dev
                               from empDeveloper in dev.DefaultIfEmpty()
                               join bugstat in db.MasterValues.Where(x => x.MasterTypeID == 2)
                               on bug.FK_BugStatus equals bugstat.id
                               where
                               (EntityFunctions.TruncateTime(bug.BugDate) >= dtFrom.Value.Date
                               && EntityFunctions.TruncateTime(bug.BugDate) <= dtTo.Value.Date)
                               &&
                               (empTester.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                               || empDeveloper.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                               || bug.BugDescription.ToUpper().Contains(txtSearch.Text.ToUpper())
                               || (bug.id == isrch)
                               )
                               &&
                               (chkAll.Checked == false ? bug.FK_BugStatus == iStatus : true)
                               orderby bug.id
                               select new BugClass
                               {
                                   Id = bug.id,
                                   Bugdate = bug.BugDate,
                                   BugStatus = bugstat.Name,
                                   DeveloperName = empDeveloper==null?"":empDeveloper.Name,
                                   TesterName = empTester.Name,
                                   Remarks = bug.Remarks,
                                   BugDescription = bug.BugDescription
                               }).ToList();
            }
             bindBugs.DataSource = null;
             dgBugs.DataSource = null;
             bindBugs.DataSource = entBugClass;
             dgBugs.DataSource = bindBugs;
			 dgBugs.Columns[col_SlNo.Name].Width = 60;
			 dgBugs.Columns[id.Name].Width = 60;
			 dgBugs.Columns[2].Width = 100;
			 dgBugs.Columns[3].Width = 100;
			 dgBugs.Columns[4].Width = 400;
			 dgBugs.Columns[5].Width = 150;
			 dgBugs.Columns[6].Width = 100;
			 dgBugs.Columns[7].Width = 150;
             fnChangeColor();
			 FillSlNos();
			 
                    
        }
        private void fnChangeColor()
        {
            try
            {
                foreach (DataGridViewRow drow in dgBugs.Rows)
                {
                    BugClass bugClass = (BugClass)drow.DataBoundItem;
					if(bugClass.BugStatus == "Open - Critical")
                    {
                        drow.DefaultCellStyle.BackColor = Color.Red;
						drow.DefaultCellStyle.ForeColor = Color.White;
                    }
					else if(bugClass.BugStatus == "Open - Major")
					{
						drow.DefaultCellStyle.BackColor = Color.OrangeRed;
						drow.DefaultCellStyle.ForeColor = Color.White;
					}
					else if(bugClass.BugStatus == "Open - Minor")
					{
						drow.DefaultCellStyle.BackColor = Color.Orange;
						drow.DefaultCellStyle.ForeColor = Color.White;
					}
					else if(bugClass.BugStatus == "Resolved")
					{
						drow.DefaultCellStyle.BackColor = Color.LightGreen;
						drow.DefaultCellStyle.ForeColor = Color.Black;
					}
					else if(bugClass.BugStatus == "ReOpen")
					{
						drow.DefaultCellStyle.BackColor = Color.DarkOrange;
						drow.DefaultCellStyle.ForeColor = Color.White;
					}
					else if(bugClass.BugStatus == "Close")
					{
						drow.DefaultCellStyle.BackColor = Color.DarkGreen;
						drow.DefaultCellStyle.ForeColor = Color.White;
					}
					else if(bugClass.BugStatus == "Tested")
					{
						drow.DefaultCellStyle.BackColor = Color.Blue;
						drow.DefaultCellStyle.ForeColor = Color.White;
					}
                    else
                    {
                        drow.DefaultCellStyle.BackColor = Color.White;
                        drow.DefaultCellStyle.ForeColor = Color.Black;
                    }
                }
                dgBugs.Refresh();
            }
            catch { }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            BugEntryView bugView = new BugEntryView();
            bugView.ShowDialog();
            fnPopulateBugs();
        }

        private void btnSearchBugs_Click(object sender, EventArgs e)
        {

        }

        private void MainView_Load(object sender, EventArgs e)
        {
			//entBugStatus = db.MasterValues.Where(x => x.MasterTypeID == 2).OrderBy(x => x.Name).ToList();
			entBugStatus = (from mv in db.MasterValues 
							join bg in db.Bugs on mv.id equals bg.FK_BugStatus
							where mv.MasterTypeID == 2 
							select mv).Distinct().OrderBy(x => x.Name).ToList();
			
            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "id";
			cmbStatus.DataSource = GetCustomStatusOrder(entBugStatus);
			dtFrom.Value = new DateTime(2019, 1, 1);
			chkAll.Checked = false;
			cmbStatus.SelectedValue = 3;
			if(cmbStatus.SelectedValue == null)
				cmbStatus.SelectedValue = 1011;
			if(cmbStatus.SelectedValue == null)
				cmbStatus.SelectedValue = 1012;
			if(cmbStatus.SelectedValue == null && cmbStatus.Items.Count > 0)
				cmbStatus.SelectedIndex = 0;
			_OnLoad = false;
            fnPopulateBugs();
            
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            fnPopulateBugs();
        }

        private void dgBugs_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            try
            {
                BugClass bugclass = (BugClass)dgBugs.CurrentRow.DataBoundItem;
                BugEntryView bugView = new BugEntryView();
				bugView.fnReloadBug(bugclass.Id);
				bugView.ShowDialog();
				fnPopulateBugs();
            }
            catch { }
            

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            fnPopulateBugs();
        }

        private void dtFrom_ValueChanged(object sender, EventArgs e)
        {
            fnPopulateBugs();
        }

        private void dtTo_ValueChanged(object sender, EventArgs e)
        {
            fnPopulateBugs();
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            cmbStatus.Enabled = !chkAll.Checked;
            fnPopulateBugs();
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            fnPopulateBugs();
        }
		private void FillSlNos()
		{
			foreach(DataGridViewRow item in dgBugs.Rows)
			{
				item.Cells[col_SlNo.Name].Value = item.Index + 1;
			}
		}

		private void btnStatusReport_Click(object sender, EventArgs e)
		{
			StatusReport frm = new StatusReport();
			frm.ShowDialog();
		}
		private List<MasterValue> GetCustomStatusOrder(List<MasterValue> entBugStatus)
		{
			List<MasterValue> newBugStatus = new List<MasterValue>();
			
			MasterValue mvStat = entBugStatus.Where(x => x.id == 3).SingleOrDefault();
			if(mvStat != null)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mvStat.id).Count();
				//mvStat.Name += " - " + c ;
				newBugStatus.Add(mvStat);
			}

			mvStat = entBugStatus.Where(x => x.id == 1011).SingleOrDefault();
			if(mvStat != null)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mvStat.id).Count();
				//mvStat.Name += " - " + c ;
				newBugStatus.Add(mvStat);
			}

			mvStat = entBugStatus.Where(x => x.id == 1012).SingleOrDefault();
			if(mvStat != null)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mvStat.id).Count();
				//mvStat.Name += " - " + c ;
				newBugStatus.Add(mvStat);
			}

			mvStat = entBugStatus.Where(x => x.id == 7).SingleOrDefault();
			if(mvStat != null)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mvStat.id).Count();
				//mvStat.Name += " - " + c ;
				newBugStatus.Add(mvStat);
			}

			mvStat = entBugStatus.Where(x => x.id == 10).SingleOrDefault();
			if(mvStat != null)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == mvStat.id).Count();
				//mvStat.Name += " - " + c ;
				newBugStatus.Add(mvStat);
			}

			List<MasterValue> mvOtheeStats = entBugStatus
				.Where(x => (x.id != 10 && x.id != 7 && x.id != 1012 && x.id != 1011 && x.id != 3)).ToList();
			foreach(var item in mvOtheeStats)
			{
				int c = db.Bugs.Where(x => x.FK_BugStatus == item.id).Count();
				//item.Name += " - " + c ;
				newBugStatus.Add(item);
			}
			return newBugStatus;
		}
    }
}
