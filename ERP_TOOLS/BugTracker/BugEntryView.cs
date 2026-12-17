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
    public partial class BugEntryView : Form
    {
        List<Employee> entDevelopers;
        List<Employee> entTesters;
        List<MasterValue> entBugStatus;
        BugTrackerEntities db;
        bool blnNewRecord=true;
        Bug entbug;
        public void fnReloadBug(int BugID)
        {
            db = new BugTrackerEntities();
            entbug = db.Bugs.Where(x => x.id == BugID).SingleOrDefault();
            cmbTester.SelectedValue = entbug.FK_TesterID;
            if (entbug.FK_DeveloperID != null)
            {
                cmbDeveloper.SelectedValue = entbug.FK_DeveloperID;
            }
            cmbStatus.SelectedValue = entbug.FK_BugStatus;
            dtBugDate.Value =Convert.ToDateTime(entbug.BugDate);
            txtDescription.Text = entbug.BugDescription;
            txtRemarks.Text = entbug.Remarks;
            blnNewRecord = false;
            fnDisableControls();
        }
        private void fnClearAll()
        {
            blnNewRecord = true;
            txtDescription.Text = "";
            txtRemarks.Text = "";
            cmbDeveloper.SelectedIndex = -1;
            cmbTester.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
            fnEnableControls();
            dtBugDate.Value = DateTime.Now;
        }
        private void fnDisableControls()
        {
            btnDelete.Enabled = true;
            btnSave.Enabled = false;
            btnEdit.Enabled = true;
            panel1.Enabled = false;

        }
        private void fnEnableControls()
        {
            btnDelete.Enabled = false;
            btnSave.Enabled = true;
            btnEdit.Enabled = false;
            panel1.Enabled = true;
        }
        private void fnPopulateCombos()
        {
            entDevelopers = db.Employees.Where(x => x.DesignationID == 2).ToList();
            entTesters = db.Employees.Where(x => x.DesignationID == 1).ToList();
            entBugStatus = db.MasterValues.Where(x => x.MasterTypeID == 2).OrderBy(x => x.Name).ToList();

            cmbDeveloper.DisplayMember = "Name";
            cmbDeveloper.ValueMember = "id";
            cmbDeveloper.DataSource = entDevelopers;

            cmbTester.DisplayMember = "Name";
            cmbTester.ValueMember = "id";
            cmbTester.DataSource = entTesters;

            cmbStatus.DisplayMember = "Name";
            cmbStatus.ValueMember = "id";
            cmbStatus.DataSource = GetCustomStatusOrder(entBugStatus);

            
        }
        public BugEntryView()
        {
            InitializeComponent();
            db = new BugTrackerEntities();
			fnPopulateCombos();
			fnClearAll();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbTester_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void dtBugDate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SendKeys.Send("{Tab}");
            }
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            fnClearAll();
            cmbTester.Focus();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (txtDescription.Text.Trim() == "")
            {
                errPvdr.SetError(txtDescription, "Bug Description Must be Entered!");
                return;
            }
            if (cmbStatus.SelectedIndex == -1)
            {
                errPvdr.SetError(cmbStatus, "Bug Status Must be Selected!");
                return;
            }
            if (blnNewRecord)
            {
                db = new BugTrackerEntities();
                entbug = new Bug();
            }
            else
            {
            }
            entbug.BugDate = dtBugDate.Value;
            entbug.BugDescription = txtDescription.Text;
            entbug.FK_BugStatus = cmbStatus.SelectedValue.ToString().ToInt32();
            if (cmbDeveloper.SelectedValue!=null)
            {
                entbug.FK_DeveloperID = cmbDeveloper.SelectedValue.ToString().ToInt32();
            }
            if (cmbTester.SelectedValue!=null)
            {
                entbug.FK_TesterID = cmbTester.SelectedValue.ToString().ToInt32();
            }
            
            entbug.Remarks = txtRemarks.Text;
            if (blnNewRecord)
            {
                db.Bugs.AddObject(entbug);
            }
            else
            {
                db.ObjectStateManager.ChangeObjectState(entbug, EntityState.Modified);
            }
            db.SaveChanges();
            if (blnNewRecord)
            {
                MessageBox.Show("Bugs Submitted!");
            }
            else
            {
				//MessageBox.Show("Bugs Updated!");
				this.Close();
            }
            fnClearAll();
            cmbTester.Focus();
        }

        private void BugEntryView_Load(object sender, EventArgs e)
        {
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure to Delete This Bug?", "Bug Entry", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            db.DeleteObject(entbug);
            db.SaveChanges();
            fnClearAll();
            MessageBox.Show("Bug Deleted!");
            cmbTester.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            blnNewRecord = false;
            fnEnableControls();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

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
