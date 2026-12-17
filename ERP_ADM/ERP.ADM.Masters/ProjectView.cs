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
    public partial class ProjectView : SearchFormBase2
    {
        #region Private Variables
        atACCContextEntities db;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        SqlHelper sqlHelper;
        Project entProject;
        List<Project> entProjects;
        MasterValue entmasterValue;
        ToolTip tooltip;
        string m_NumberFormat;
        List<Employee> entProjectManagers;
        bool onLoad = true;
        bool IsNoteCaptionChanged = false;
        #endregion

        #region Constructor
        public ProjectView()
        {
            InitializeComponent();
            iContextID = 1331;
            sqlHelper = new SqlHelper();
            if(GlobalFunctions.blnProjectAsJobCard)
            {
                this.Text = "Job Card";
                lblCode.Text = "Job Card No :";
                lblMandatory1.Visible = label1.Visible = lblName.Visible = txtName.Visible = false;
                lblProjectManager.Visible = cmbProjectManager.Visible = btnNewProjectOwner.Visible = label4.Visible = false;
                lblProjectStatus.Visible = cmbProjectStatus.Visible = label2.Visible =  false;
                lblEstimatedCost.Visible = txtEstimatedCost.Visible = false;
                lblIncome.Visible = txtValue.Visible = false;
                lblPlannedStarDate.Visible = dtpPlannedStarDate.Visible = false;
                lblPlannedEndDate.Visible = dtpPlannedEndDate.Visible = false;
                lblActualStartDate.Visible = dtpActualStartDate.Visible = false;
                lblActualEndDate.Visible = dtpActualEndDate.Visible = false;
            }
        }
        #endregion

        #region Private Methods
        private void LoadNoteSuggestions()
        {
            DataSet ds = sqlHelper.ExecuteProcedure("spGetProjectNotes");
            DataTable dtNote1 = ds.Tables[0];
            txtNote1.LoadSuggest(dtNote1.AsEnumerable().Select(x=> new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote2 = ds.Tables[1];
            txtNote2.LoadSuggest(dtNote2.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote3 = ds.Tables[2];
            txtNote3.LoadSuggest(dtNote3.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote4 = ds.Tables[3];
            txtNote4.LoadSuggest(dtNote4.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote5 = ds.Tables[4];
            txtNote5.LoadSuggest(dtNote5.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote6 = ds.Tables[5];
            txtNote6.LoadSuggest(dtNote6.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote7 = ds.Tables[6];
            txtNote7.LoadSuggest(dtNote7.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote8 = ds.Tables[7];
            txtNote8.LoadSuggest(dtNote8.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote9 = ds.Tables[8];
            txtNote9.LoadSuggest(dtNote9.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");

            DataTable dtNote10 = ds.Tables[9];
            txtNote10.LoadSuggest(dtNote10.AsEnumerable().Select(x => new { Name = x["Name"].ToString() }), "Name");
        }
        private void SelectButtonProjectDetails()
        {
            try
            {
                tabProject.SelectedTab = tabProjectDetails;
                btnProjectDetails.BackColor = Color.White;
                btnProjectDetails.ForeColor = Color.FromArgb(61, 77, 125);
                btnAttachments.BackColor = Color.Transparent;
                btnAttachments.ForeColor = Color.White;
                btnSelected.Top = btnProjectDetails.Top;
                cmbProjectOwner.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectButtonAttachments()
        {
            try
            {
                tabProject.SelectedTab = tabAttachments;
                btnAttachments.BackColor = Color.White;
                btnAttachments.ForeColor = Color.FromArgb(61, 77, 125);
                btnProjectDetails.BackColor = Color.Transparent;
                btnProjectDetails.ForeColor = Color.White;
                btnSelected.Top = btnAttachments.Top;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetNoteCaptions()
        {
            lblNote1.Text = GlobalFunctions.ProjectNote1Caption;
            lblNote2.Text = GlobalFunctions.ProjectNote2Caption;
            lblNote3.Text = GlobalFunctions.ProjectNote3Caption;
            lblNote4.Text = GlobalFunctions.ProjectNote4Caption;
            lblNote5.Text = GlobalFunctions.ProjectNote5Caption;
            lblNote6.Text = GlobalFunctions.ProjectNote6Caption;
            lblNote7.Text = GlobalFunctions.ProjectNote7Caption;
            lblNote8.Text = GlobalFunctions.ProjectNote8Caption;
            lblNote9.Text = GlobalFunctions.ProjectNote9Caption;
            lblNote10.Text = GlobalFunctions.ProjectNote10Caption;
        }
        private void SaveNoteCaptions()
        {
            SaveNoteCaption(lblNote1, (int)ENMVProjectFields.Note1);
            SaveNoteCaption(lblNote2, (int)ENMVProjectFields.Note2);
            SaveNoteCaption(lblNote3, (int)ENMVProjectFields.Note3);
            SaveNoteCaption(lblNote4, (int)ENMVProjectFields.Note4);
            SaveNoteCaption(lblNote5, (int)ENMVProjectFields.Note5);
            SaveNoteCaption(lblNote6, (int)ENMVProjectFields.Note6);
            SaveNoteCaption(lblNote7, (int)ENMVProjectFields.Note7);
            SaveNoteCaption(lblNote8, (int)ENMVProjectFields.Note8);
            SaveNoteCaption(lblNote9, (int)ENMVProjectFields.Note9);
            SaveNoteCaption(lblNote10, (int)ENMVProjectFields.Note10);

            if (IsNoteCaptionChanged) GlobalFunctions.fnLoadProjectCaptions();
        }
        private void SaveNoteCaption(atLabel lbl, int iMV)
        {
            if(lbl.Edited)
            {
                IsNoteCaptionChanged = true;
                MasterValue masterValue = db.MasterValues.SingleOrDefault(x => x.id == iMV);
                if(masterValue != null)
                {
                    masterValue.Description = lbl.Text;
                    db.ObjectStateManager.ChangeObjectState(masterValue, EntityState.Modified);
                    db.SaveChanges();
                }
            }
        }
        public void PopulateProject()
        {
            try
            {
                entProjects = db.Projects
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.ProjectName)
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Project, 0, 0, txtCode.Text);
                if (GlobalFunctions.blnGenerateSalesForProjectUsingPurchase || GlobalFunctions.blnProjectAsJobCard) txtName.Text = txtCode.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void InitCombos()
        {
            try
            {
                var vPartiesAndSuppliers = aniHelper.GetPartyorSuppierEntity(db);
                objLib.fnFillCombo(ref cmbProjectOwner, vPartiesAndSuppliers.ToList(), "LedgerName", "id");
              entProjectManagers = db.Employees
               .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
               .ToList()
               .Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ProjectManager).OrderBy(x => x.Name).ToList();
              objLib.fnFillCombo(ref cmbProjectManager, entProjectManagers, "Name", "id");
              cmbProjectStatus.DataSource = db.MasterValues.Where(x => x.FK_MasterTypeID == 1074).OrderBy(x => x.Name).ToList();
              cmbProjectStatus.DisplayMember = "Description";
              cmbProjectStatus.ValueMember = "id";
              cmbProjectStatus.SelectedIndex = 0;

            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetControlPrperties()
        {
            if (cmbProjectManager.Items.Count == 1)
            {
                cmbProjectManager.SelectedIndex = 0;
            }
            if (cmbProjectOwner.Items.Count > 0)
            {
                cmbProjectOwner.SelectedIndex = -1;
            }
            if (cmbProjectStatus.Items.Count > 0)
            {
                cmbProjectStatus.SelectedValue = (int)ENMVProjectStatus.Open;
            }
        }
        private void ClearEntities()
        {
            entProject = new Project();
            entProjects = new List<Project>();
        }
        private void ClearAll()
        {
            base.ClearForm();
            this.ClearEntities();
        }
        public override void ReLoadData(int ID)
        {
            db = atContext.CreateContext();
            entProject = db.Projects.Where(x => x.id == ID).SingleOrDefault();
            if (entProject != null)
            {
                txtCode.Text = entProject.Code;
                txtName.Text = entProject.ProjectName;
                txtDescription.Text = entProject.Remarks;
                dtpPlannedStarDate.Value = entProject.PlannedStartDate.Value;
                dtpPlannedEndDate.Value = entProject.PlannedEndDate.Value;
                dtpActualStartDate.Value = entProject.ActualStartDate.Value;
                dtpActualEndDate.Value = entProject.ActualEndDate.Value;
                txtEstimatedCost.Value = entProject.EstimatedCost ?? 0;
                txtValue.Value = entProject.Value ?? 0;
                cmbProjectOwner.SelectedValue = entProject.OwnerAccountID;
                cmbProjectManager.SelectedValue = entProject.FK_ProjectManager;
                txtNote1.Text = entProject.Note1;
                txtNote2.Text = entProject.Note2;
                txtNote3.Text = entProject.Note3;
                txtNote4.Text = entProject.Note4;
                txtNote5.Text = entProject.Note5;
                txtNote6.Text = entProject.Note6;
                txtNote7.Text = entProject.Note7;
                txtNote8.Text = entProject.Note8;
                txtNote9.Text = entProject.Note9;
                txtNote10.Text = entProject.Note10;
                cmbProjectStatus.SelectedValue = entProject.FK_MVStatus;
                txtContactPerson.Text = entProject.ContactPerson == null ? string.Empty : entProject.ContactPerson;
                atFrame1.ImageData = entProject.Attachment1==null? null : entProject.Attachment1;
                atFrame2.ImageData = entProject.Attachment2==null? null : entProject.Attachment2;
                atFrame3.ImageData = entProject.Attachment3==null?null : entProject.Attachment3;
            }
            entmasterValue = db.MasterValues.Where(x => x.id == entProject.FK_MVProjectID).SingleOrDefault();
        }
        private void LoadSettings()
        {
            try
            {
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtEstimatedCost.Format = txtValue.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterEmployeeName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cmbProjectOwner, MessageKeys.MsgProjectOwnerMustBeEntered);
                tooltip.SetToolTip(cmbProjectManager, MessageKeys.MsgProjectManagerMustBeEntered);
                tooltip.SetToolTip(txtEstimatedCost, MessageKeys.MsgCost+MessageKeys.MsgMustBeEntered);
                tooltip.SetToolTip(cmbProjectStatus, MessageKeys.MsgProjectStatusMustBeEntered);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void btnProjectDetails_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonProjectDetails();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnAttachments_Click(object sender, EventArgs e)
        {
            try
            {
                SelectButtonAttachments();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtContactPerson_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    SelectButtonProjectDetails();
                    e.Handled = true;
                    cmbProjectOwner.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtNote_KeyDown(object sender, KeyEventArgs e)
        {
            TextBox tBox = new TextBox();
            tBox = (TextBox)sender;
            string _Caption = null;
            if (e.Shift == false && e.KeyCode == Keys.Enter && tBox == txtNote10)
            {
                SelectButtonAttachments();
            }
            if (e.KeyCode == Keys.F12)
            {
                switch (tBox.Name)
	            {
                    case "txtNote1": 
                       _Caption= lblNote1.Text;
                     break;
                    case "txtNote2":
                     _Caption = lblNote2.Text;
                     break;
                    case "txtNote3":
                     _Caption = lblNote3.Text;
                     break;
                    case "txtNote4":
                     _Caption = lblNote4.Text;
                     break;
                    case "txtNote5":
                     _Caption = lblNote5.Text;
                     break;
	            }
                string sText = tBox.Text;
                ProjectAditional frm = new ProjectAditional(sText, _Caption);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    tBox.Text = frm._SText;
                    tBox.SelectAll();
                }
            }
        }
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Project mProject = db.Projects.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (mProject != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(mProject.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewProjectOwner_Click(object sender, EventArgs e)
        {
            EmployeeView frm = new EmployeeView(true);
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            frm.CurrentEmployeeType = (int)ENMVEmployeeType.ProjectManager;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentEmployee != null)
                {
                    entProjectManagers = db.Employees
                     .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                     .ToList().Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.ProjectManager).OrderBy(x => x.Name).ToList();
                    if (entProjectManagers != null)
                    {
                        objLib.fnFillCombo(ref cmbProjectManager, entProjectManagers, "Name", "id");
                        cmbProjectManager.SelectedValue = frm.CurrentEmployee.id;
                    }
                }
            }
        }
        private void txtNote5_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Event
        private void ProjectView_atInitialise()
        {
            db = atContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            InitCombos();
            SetNoteCaptions();
            LoadNoteSuggestions();
            PrintButton.Visible = false;
            ShareButton.Visible = false;
            MaximizeButton.Visible = false;
            MinimizeButton.Visible = false;
        }
        private void ProjectView_atAfterInitialise()
        {
            try
            {
                LoadSettings();
                ShowToolTip();
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void ProjectView_atNewClick(object source)
        {
            db = atContext.CreateContext();
            entProject = new Project();
            SetControlPrperties();
            GetSeqNo();
            SelectButtonProjectDetails();
            txtCode.Focus();
            atFrame1.ImageData = atFrame2.ImageData = atFrame3.ImageData = null;
            onLoad = true;
        }
        private bool ProjectView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { if (txtName.Visible) { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; } else { txtName.Text = txtCode.Text; } }
                if (dtpPlannedEndDate.Value.Date < dtpPlannedStarDate.Value.Date) { errProvider.SetError(dtpPlannedEndDate, MessageKeys.MsgEndDateCanotBeLessThanStartDate); return false; }
                if (dtpActualEndDate.Value.Date < dtpActualStartDate.Value.Date) { errProvider.SetError(dtpActualEndDate, MessageKeys.MsgEndDateCanotBeLessThanStartDate); return false; }
                //if (txtEstimatedCost.Text.Trim() == "") { errProvider.SetError(txtEstimatedCost, MessageKeys.MsgCost + MessageKeys.MsgMustBeEntered); txtEstimatedCost.Focus(); return false; }
                if (cmbProjectOwner.Text.Trim() == "") { errProvider.SetError(cmbProjectOwner, MessageKeys.MsgCustomerMustBeSelected); return false; }
                if (cmbProjectManager.Visible && cmbProjectManager.Text.Trim() == "") { errProvider.SetError(cmbProjectManager, MessageKeys.MsgProjectManagerMustBeEntered); return false; }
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
        private bool ProjectView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    ClearEntities();
                }
                if (NewRecord)
                {
                    entmasterValue = aniHelper.CreateMasterValueProject(ref db, iContextID, txtName.Text);
                }
                if (!NewRecord)
                {
                    aniHelper.UpdateMasterValueProject(ref db, iContextID, (int)entProject.FK_MVProjectID, txtName.Text);
                }
                entProject.ContextID = iContextID;
                entProject.LoginUserID = GlobalFunctions.LoginLocationID;
                entProject.LocationID = GlobalFunctions.LoginUserID;
                entProject.Code = txtCode.Text;
                entProject.ProjectName = txtName.Text;
                entProject.Remarks = txtDescription.Text;
                entProject.PlannedStartDate = dtpPlannedStarDate.Value;
                entProject.PlannedEndDate = dtpPlannedEndDate.Value;
                entProject.ActualStartDate = dtpActualStartDate.Value;
                entProject.ActualEndDate = dtpActualEndDate.Value;
                entProject.EstimatedCost = txtEstimatedCost.Text.ToDecimal();
                entProject.Value = txtValue.Value;
                entProject.OwnerAccountID = cmbProjectOwner.SelectedValue.ToInt32();
                entProject.FK_MVProjectID = entmasterValue.id;
                entProject.FK_ProjectManager = cmbProjectManager.SelectedValue.ToInt32();
                entProject.Remarks = txtDescription.Text;
                entProject.Note1 = txtNote1.Text;
                entProject.Note2 = txtNote2.Text;
                entProject.Note3 = txtNote3.Text;
                entProject.Note4 = txtNote4.Text;
                entProject.Note5 = txtNote5.Text;
                entProject.Note6 = txtNote6.Text;
                entProject.Note7 = txtNote7.Text;
                entProject.Note8 = txtNote8.Text;
                entProject.Note9 = txtNote9.Text;
                entProject.Note10 = txtNote10.Text;
                entProject.ContactPerson = txtContactPerson.Text;
                entProject.Attachment1 = atFrame1.ImageData;
                entProject.Attachment2 = atFrame2.ImageData;
                entProject.Attachment3 = atFrame3.ImageData;
                entProject.FK_MVStatus = cmbProjectStatus.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    db.Projects.AddObject(entProject);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(entProject, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool ProjectView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private bool ProjectView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void ProjectView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private void ProjectView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = (from pjt in db.Projects.ToList()
                                    join alr in db.AccountLedgers on pjt.OwnerAccountID equals alr.id
                                 select new { id = pjt.id, Code = pjt.Code, Name = pjt.ProjectName, Owner = alr.LedgerName }).OrderByDescending(x => x.id).ToList();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool ProjectView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mProject = new { id = 0, Code = "", Name = "", Owner= "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mProject).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool ProjectView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(entmasterValue);
                db.DeleteObject(entProject);
                db.SaveChanges();
                PopulateProject();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ProjectView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        private void ProjectView_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveNoteCaptions();
        }
        #endregion


    }
}
