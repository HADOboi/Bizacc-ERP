using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.Common.SubForms;
namespace atACC.ADM.Masters
{
    public partial class ProjectStatusView : FormBase
    {
        #region Private Method
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        List<Project> entProjects;
        Project entProject;
        List<ProjectStatus> entProjectStatus;
        ProjectStatus projectStatus;
        List<MasterValue> entMasterValue;
        List<ProjectStatusList> pStatusList;
        ToolTip tooltip;
        bool NewRecord = true;
        #endregion

        #region Constructor
        public ProjectStatusView()
        {
            InitializeComponent();
            ShowToolTip();
        }
        #endregion

        #region Private Method
        private bool validate()
        {
            errProvider.Clear();
            try
            {
                if (cmbProjectList.Text.Trim() == "") { errProvider.SetError(cmbProjectList, MessageKeys.MsgProjectNameMustBeEntered); return false; }
                if (cmbProjectStatus.Text.Trim() == "") { errProvider.SetError(cmbProjectStatus, MessageKeys.MsgProjectStatusMustBeEntered); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbProjectStatus, MessageKeys.MsgProjectStatusMustBeEntered);
                tooltip.SetToolTip(cmbProjectList, MessageKeys.MsgProjectNameMustBeEntered);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FillCombo()
        {
            objLib.fnFillCombo(ref cmbProjectStatus, entMasterValue, "Description", "id");
            objLib.fnFillCombo(ref cmbProjectList, entProjects, "ProjectName", "id");
        }
        private void InitializeEntities()
        {
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            entMasterValue = db.MasterValues.Where(x => x.FK_MasterTypeID == 1074).OrderBy(x => x.Name).ToList();
            entProjects = db.Projects.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.ProjectName).ToList();
            entProjectStatus = new List<ProjectStatus>();
        }
        private void ClearEntities()
        {
            entProjectStatus = new List<ProjectStatus>();
            projectStatus = new ProjectStatus();
        }
        #endregion

        #region Form Event
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void ProjectStatusView_Load(object sender, EventArgs e)
        {
            InitializeEntities();
            FillCombo();
        }
        private void cmbProjectList_SelectedIndexChanged(object sender, EventArgs e)
        {
            errProvider.Clear();
            dgvProjectStatus.AutoGenerateColumns = false;
            bindingSource.DataSource = null;
            dgvProjectStatus.DataSource = null;
            int intProjectID=cmbProjectList.SelectedValue.ToInt32();
            entProject = entProjects.Where(x => x.id == intProjectID).SingleOrDefault();
            entProjectStatus = db.ProjectStatus.Where(x => x.FK_ProjectID == intProjectID).ToList();
            pStatusList = (from psts in entProjectStatus
                           join mvlu in entMasterValue on psts.FK_MVStatus equals mvlu.id
                           select new ProjectStatusList { id= psts.id,Remarks = psts.Remarks, date = psts.StatusChangeDate.ToDateTime().ToShortDateString(), status = mvlu.Description }).ToList();
            bindingSource.DataSource = pStatusList;
            dgvProjectStatus.DataSource = bindingSource;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (NewRecord)
            {
                ClearEntities();
            }
            if (validate())
            {
                projectStatus.FK_ProjectID = cmbProjectList.SelectedValue.ToInt32();
                projectStatus.StatusChangeDate = dtpStatusChangedDate.Value;
                projectStatus.FK_MVStatus = cmbProjectStatus.SelectedValue.ToInt32();
                projectStatus.Remarks = txtDescription.Text;
                projectStatus.Note1 = txtNote1.Text;
                projectStatus.Note2 = txtNote2.Text;
                projectStatus.Note3 = txtNote3.Text;
                projectStatus.Note4 = txtNote4.Text;
                entProject.FK_MVStatus = cmbProjectStatus.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    db.ProjectStatus.AddObject(projectStatus);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(projectStatus, EntityState.Modified);
                }
                db.ObjectStateManager.ChangeObjectState(entProject, EntityState.Modified);
                db.SaveChanges();
            }
            else
            {
                return;
            }
            btnNew_Click(null, null);
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            db.DeleteObject(projectStatus);
            db.SaveChanges();
            btnNew_Click(null, null);
        }
        private void dgvProjectStatus_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvProjectStatus.CurrentRow != null)
            {
                NewRecord = false;
                ProjectStatusList pstatus = (ProjectStatusList)dgvProjectStatus.CurrentRow.DataBoundItem;
                projectStatus = db.ProjectStatus.Where(x => x.id == pstatus.id).SingleOrDefault();
                cmbProjectList.SelectedValue = projectStatus.FK_ProjectID;
                dtpStatusChangedDate.Value = projectStatus.StatusChangeDate.Value;
                cmbProjectStatus.SelectedValue = projectStatus.FK_MVStatus;
                txtDescription.Text = projectStatus.Remarks;
                txtNote1.Text = projectStatus.Note1;
                txtNote2.Text = projectStatus.Note2;
                txtNote3.Text = projectStatus.Note3;
                txtNote4.Text = projectStatus.Note4;
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            errProvider.Clear();
            NewRecord = true;
            projectStatus = new ProjectStatus();
            txtDescription.Text = string.Empty;
            txtNote1.Text = string.Empty;
            txtNote2.Text = string.Empty;
            txtNote3.Text = string.Empty;
            txtNote4.Text = string.Empty;
            FillCombo();
            cmbProjectList_SelectedIndexChanged(null, null);
            cmbProjectList.Focus();
        }
        private void txtNote4_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    btnSave_Click(null, null);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbProjectStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            errProvider.Clear();
        }
        #endregion
    }
}
