using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace atACC.Payroll
{
    public partial class HolidayView : SearchFormBase2
    {
        #region Private Variable
        private HoliDay m_HoliDay;
        private List<HoliDay> m_HoliDays;
        private List<HoliDayDepartmentDTL> entHolidayDeptDtl;
        private List<HoliDayDepartmentDTL> entHolidayDeptDtlOld;
        private List<HoliDayBranchDTL> entHolidayBranchDtl;
        private List<HoliDayBranchDTL> entHolidayBranchDtlOld;
        private atACCContextEntities db;
        private ToolTip tooltip;
        private List<MasterValue> mstHolidayType;
        private List<MasterValue> mstAssignedTo;
        Font _TreeFont;
        private List<Branch> m_Branch;
        private List<Department> m_Department;
        #endregion

        #region Constructor
        public HolidayView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_HolidayView);
            db = atContext.CreateContext();
            PrintButton.Visible = false;
            SettingsButton.Visible = false;
            _TreeFont = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
        }
        #endregion

        #region Populate Events
        private void InitEntities()
        {
            try
            {
                FnClearAll();
                mstHolidayType = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.HolidayType).OrderBy(x => x.Name).ToList();
                mstAssignedTo = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.HolidayAssignedTo).OrderBy(x => x.Name).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateHoliDays()
        {
            try
            {
                m_HoliDays = db.HoliDays.ToList();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void FnPopulateCombos()
        {
            try
            {
                cmbHolidayType.DisplayMember = "Name";
                cmbHolidayType.ValueMember = "id";
                cmbHolidayType.DataSource = mstHolidayType;
                cmbHolidayType.SelectedIndex = -1;

                cmbAssignedTo.DisplayMember = "Name";
                cmbAssignedTo.ValueMember = "id";
                cmbAssignedTo.DataSource = mstAssignedTo;
                cmbAssignedTo.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            try
            {
                cmbHolidayType.SelectedIndex = -1;
                cmbAssignedTo.SelectedIndex = -1;
                db = atContext.CreateContext();
                m_HoliDay = new HoliDay();
                entHolidayDeptDtl = new List<HoliDayDepartmentDTL>();
                entHolidayDeptDtlOld = new List<HoliDayDepartmentDTL>();
                entHolidayBranchDtl = new List<HoliDayBranchDTL>();
                entHolidayBranchDtlOld = new List<HoliDayBranchDTL>();
                PopulateHoliDays();
                txtHolidayName.Focus();

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void PopualateTree()
        {
            try
            {
                trwAssignedTo.Nodes.Clear();
                int assignedTo;
                int.TryParse(cmbAssignedTo.SelectedValue.ToString(), out  assignedTo);
                TreeNode masterNode = new TreeNode() { Name = "G_" + assignedTo, Text = cmbAssignedTo.Text, Tag = cmbAssignedTo.Text, ForeColor = Color.Red };
                trwAssignedTo.Nodes.Add(masterNode);
                trwAssignedTo.Nodes[0].Expand();

                switch (assignedTo)
                {
                       
                    case (int)ENMVHolidayAssignedTo.All:
                        TreeNode tnDeptNode = new TreeNode()
                        {
                            Text = "Department",
                            Name = "G_Department",
                            Tag = FnGetDepartments(),
                            ForeColor = Color.Crimson,
                            NodeFont = _TreeFont,
                        };
                        masterNode.Nodes.Add(tnDeptNode);
                        PopulateTreeDepartment(tnDeptNode);

                        TreeNode tnBranchNode = new TreeNode()
                        {
                            Text = "Branches",
                            Name = "G_Branches",
                            Tag = FnGetBranchs(),
                            ForeColor = Color.Crimson,
                            NodeFont = _TreeFont
                        };
                        masterNode.Nodes.Add(tnBranchNode);
                        PopulateTreeBranch(tnBranchNode);
                        break;
                    case (int)ENMVHolidayAssignedTo.Department:
                        masterNode.Name = "G_Department";
                        PopulateTreeDepartment(masterNode);
                        break;
                    case (int)ENMVHolidayAssignedTo.Branch:
                        masterNode.Name = "G_Branches";
                        PopulateTreeBranch(masterNode);
                        break;
                }
                masterNode.ExpandAll();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void PopulateTreeDepartment(TreeNode ParentNode)
        {
            try
            {
                foreach (Department department in FnGetDepartments())
                {
                    TreeNode tnode = new TreeNode()
                    {
                        Text = department.Name,
                        Name = "D_" + department.id,
                        Tag = department,
                        ForeColor = Color.Blue,
                        NodeFont = _TreeFont
                    };
                    ParentNode.Nodes.Add(tnode);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void PopulateTreeBranch(TreeNode ParentNode)
        {
            try
            {
                foreach (Branch branch in FnGetBranchs())
                {
                    TreeNode tnode = new TreeNode()
                    {
                        Text = branch.Name,
                        Name = "B_" + branch.id,
                        Tag = branch,
                        ForeColor = Color.Blue,
                        NodeFont = _TreeFont
                    };
                    ParentNode.Nodes.Add(tnode);
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private List<Branch> FnGetBranchs()
        {
            try
            {
                m_Branch = db.Branches.ToList();
                return m_Branch;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private List<Department> FnGetDepartments()
        {
            try
            {
                m_Department = db.Departments.ToList();
                return m_Department;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtHolidayName, MessageKeys.MsgEnterHolidayName);
                tooltip.SetToolTip(dtStartDate, MessageKeys.MsgStartDate);
                tooltip.SetToolTip(dtEndDate , MessageKeys.MsgEndDate);
                tooltip.SetToolTip(cmbHolidayType, MessageKeys.MsgChooseHolidayType);
                tooltip.SetToolTip(cmbAssignedTo, MessageKeys.MsgChooseAssignedTo);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private List<TreeNode> CheckedNodes()
        {
            try
            {
                List<TreeNode> checked_nodes = new List<TreeNode>();
                FindCheckedNodes(checked_nodes, trwAssignedTo.Nodes);
                return checked_nodes;
            }
            catch (Exception)
            {   
                throw;
            }
        }
        private void FindCheckedNodes(List<TreeNode> checked_nodes, TreeNodeCollection nodes)
        {
            try
            {
                foreach (TreeNode node in nodes)
                {
                    if (node.Checked) checked_nodes.Add(node);
                    FindCheckedNodes(checked_nodes, node.Nodes);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext.CreateContext();
                m_HoliDay = db.HoliDays.Where(x => x.id == id).SingleOrDefault();
                if (m_HoliDay != null)
                {
                    txtHolidayName.Text = m_HoliDay.Holidayname;
                    cmbHolidayType.SelectedValue = m_HoliDay.FK_HolidayType;
                    dtStartDate.Value = m_HoliDay.StartDate.ToDateTime();
                    dtEndDate.Value = m_HoliDay.EndDate.ToDateTime();
                    cmbAssignedTo.SelectedValue = m_HoliDay.FK_AssignTo;
                    chkRepeatWeekly.Checked = (m_HoliDay.RepeatWeekly?? false);
                    PopualateTree();
                    entHolidayDeptDtl = db.HoliDayDepartmentDTLs.Where(x => x.FK_HolidayHDRID == m_HoliDay.id).ToList();
                    entHolidayDeptDtlOld = new List<HoliDayDepartmentDTL>(entHolidayDeptDtl);
                    entHolidayBranchDtl = db.HoliDayBranchDTLs.Where(x => x.FK_HolidayHDRID == m_HoliDay.id).ToList();
                    entHolidayBranchDtlOld = new List<HoliDayBranchDTL>(entHolidayBranchDtl);

                    if ((entHolidayDeptDtl != null && entHolidayDeptDtl.Count > 0) || (entHolidayBranchDtl != null && entHolidayBranchDtl.Count > 0))
                    {
                        SetTreeData(trwAssignedTo);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetTreeDataRecursive(TreeNode treeNode)
        {
            try
            {
                if ((treeNode != null && treeNode.Text == "All") && treeNode.Nodes.Count > 0)
                {
                    treeNode.Checked = true;
                }
                foreach (TreeNode tree in treeNode.Nodes)
                {
                    if ((tree.Parent != null && tree.Parent.Name == "G_Department") && (entHolidayDeptDtl != null && entHolidayDeptDtl.Count > 0))
                    {
                        tree.Parent.Checked = true;
                        int deptId;
                        int.TryParse((tree.Name.Substring(tree.Name.LastIndexOf("_") + 1)), out deptId);
                        if (entHolidayDeptDtl.Any(x => x.FK_DepartmentID == deptId))
                        {
                            tree.Checked = true;
                        }
                    }
                    else if ((tree.Parent != null && tree.Parent.Name == "G_Branches") && (entHolidayBranchDtl != null && entHolidayBranchDtl.Count > 0))
                    {
                        tree.Parent.Checked = true;
                        int branchId;
                        int.TryParse((tree.Name.Substring(tree.Name.LastIndexOf("_") + 1)), out branchId);
                        if (entHolidayBranchDtl.Any(x => x.FK_BranchID == branchId))
                        {
                            tree.Checked = true;
                        }
                    }
                    SetTreeDataRecursive(tree);
                }
            }
            catch (Exception)
            { 
                throw;
            }
        }
        private void SetTreeData(TreeView treeView)
        {
            try
            {
                foreach (TreeNode treeNode in treeView.Nodes)
                {
                    SetTreeDataRecursive(treeNode);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            try
            {
                foreach (TreeNode node in treeNode.Nodes)
                {
                    node.Checked = nodeChecked;
                    if (node.Nodes.Count > 0)
                    {
                        this.CheckAllChildNodes(node, nodeChecked);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SelectParents(TreeNode node, Boolean isChecked)
        {
            try
            {
                var parent = node.Parent;
                if (parent == null)
                    return;
                if (isChecked)
                {
                    parent.Checked = true;
                    SelectParents(parent, true);
                }
                else
                {
                    if (parent.Nodes.Cast<TreeNode>().Any(n => n.Checked))
                    {
                        return;
                    }
                    else
                    {
                        parent.Checked = false;
                    }
                    SelectParents(parent, false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void cmbHolidayType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbHolidayType.SelectedValue.ToInt32() == (int)ENMVHolidayType.Holiday)
            {
                chkRepeatWeekly.Visible = true;
            }
            else { chkRepeatWeekly.Visible = false; }
        }
        private void dtStartDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtStartDate.Value.ToBegin() == dtEndDate.Value.ToBegin())
            {
                chkRepeatWeekly.Enabled = true;
            }
            else
            {
                chkRepeatWeekly.Enabled = false;
                chkRepeatWeekly.Checked = false;
            }
        }
        private void dtEndDate_ValueChanged(object sender, EventArgs e)
        {
            if (dtStartDate.Value.ToBegin() == dtEndDate.Value.ToBegin())
            {
                chkRepeatWeekly.Enabled = true;
            }
            else
            {
                chkRepeatWeekly.Enabled = false;
                chkRepeatWeekly.Checked = false;
            }
        }
        private void TrwAssignedTo_AfterCheck(object sender, TreeViewEventArgs e)
        {
            try
            {
                if (e.Action != TreeViewAction.Unknown)
                {
                    if (e.Node.Nodes.Count > 0)
                    {
                        this.CheckAllChildNodes(e.Node, e.Node.Checked);
                    }
                    else
                    {
                        SelectParents(e.Node, e.Node.Checked);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbAssignedTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbAssignedTo.SelectedValue != null)
                {
                    PopualateTree();
                }
                else
                {
                    trwAssignedTo.Nodes.Clear();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void cmbAssignedTo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region FrameWork Events
        private void HolidayView_atInitialise()
        {
            try
            {
                InitEntities();
                FnPopulateCombos();
                ShowToolTip();
                NewRecord = true;
                PrintButton.Visible = false;
                ShareButton.Visible = SettingsButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                txtHolidayName.Focus();
                chkRepeatWeekly.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void HolidayView_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                txtHolidayName.Focus();
                chkRepeatWeekly.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
            }
        }
        private bool HolidayView_atValidate(object source)
        {
            try
            {
                if (txtHolidayName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtHolidayName, MessageKeys.MsgHolidayNameMustBeEntered);
                    txtHolidayName.Focus();
                    return false;
                }
                if (cmbHolidayType.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbHolidayType, MessageKeys.MsgHolidayTypeMustBeChosen);
                    cmbHolidayType.Focus();
                    return false;
                }
                if (cmbAssignedTo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbAssignedTo, MessageKeys.MsgAssignedToMustBeChosen);
                    cmbAssignedTo.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool HolidayView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    m_HoliDay = new HoliDay();
                }
                m_HoliDay.ContextID = iContextID;
                m_HoliDay.LocationID = GlobalFunctions.LoginLocationID;
                m_HoliDay.LoginUserID = GlobalFunctions.LoginUserID;
                m_HoliDay.Holidayname = txtHolidayName.Text;
                m_HoliDay.FK_HolidayType = cmbHolidayType.SelectedValue.ToInt32();
                m_HoliDay.StartDate = dtStartDate.Value.ToBegin();
                m_HoliDay.EndDate = dtEndDate.Value.ToEnd();
                m_HoliDay.FK_AssignTo = cmbAssignedTo.SelectedValue.ToInt32();
                m_HoliDay.RepeatWeekly = chkRepeatWeekly.Checked;
                if (NewRecord)
                {
                    db.HoliDays.AddObject(m_HoliDay);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_HoliDay, EntityState.Modified);
                }

                #region Adding or Updating HoliDay Departments
                List<HoliDayDepartmentDTL> holiDayDepartmentDTLsTemp = new List<HoliDayDepartmentDTL>();
                List<TreeNode> checked_nodes = CheckedNodes();
                foreach (TreeNode treeNode in checked_nodes.Where(x => x.Parent!=null && x.Parent.Name == "G_Department"))
                {
                    HoliDayDepartmentDTL holiDayDepartment = new HoliDayDepartmentDTL()
                    {
                        ContextID = iContextID,
                        LocationID = GlobalFunctions.LoginLocationID,
                        LoginUserID = GlobalFunctions.LoginUserID,
                        FK_HolidayHDRID = m_HoliDay.id,
                        FK_DepartmentID = Convert.ToInt32(treeNode.Name.Substring(treeNode.Name.LastIndexOf("_") + 1))
                    };
                    holiDayDepartmentDTLsTemp.Add(holiDayDepartment);
                    if (!entHolidayDeptDtl.Any(x => x.FK_DepartmentID == holiDayDepartment.FK_DepartmentID)) entHolidayDeptDtl.Add(holiDayDepartment);
                }

                #region Removing Deleted Departments
                var deletedDeptItems = entHolidayDeptDtlOld.Where(a => !holiDayDepartmentDTLsTemp.Any(b => a.FK_DepartmentID == b.FK_DepartmentID));
                foreach (var deletedItem in deletedDeptItems)
                {
                    HoliDayDepartmentDTL delItem = entHolidayDeptDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.HoliDayDepartmentDTLs.DeleteObject(delItem);
                    entHolidayDeptDtl.Remove(delItem);
                }
                #endregion

                foreach (HoliDayDepartmentDTL holiDayDepartmentDTL in entHolidayDeptDtl)
                {
                    if (!db.HoliDayDepartmentDTLs.Any(x => x.id == holiDayDepartmentDTL.id))
                    {
                        db.HoliDayDepartmentDTLs.AddObject(holiDayDepartmentDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(holiDayDepartmentDTL, EntityState.Modified);
                    }
                }
                #endregion

                #region Adding or Updating HoliDay Branchs
                List<HoliDayBranchDTL> holiDayBranchDTLTemp = new List<HoliDayBranchDTL>();
                foreach (TreeNode treeNode in checked_nodes.Where(x => x.Parent !=null && x.Parent.Name == "G_Branches"))
                {
                    HoliDayBranchDTL holiDayBranch = new HoliDayBranchDTL
                    {
                        ContextID = iContextID,
                        LocationID = GlobalFunctions.LoginLocationID,
                        LoginUserID = GlobalFunctions.LoginUserID,
                        FK_HolidayHDRID = m_HoliDay.id,
                        FK_BranchID = Convert.ToInt32(treeNode.Name.Substring(treeNode.Name.LastIndexOf("_") + 1))
                    };
                    holiDayBranchDTLTemp.Add(holiDayBranch);
                    if (!entHolidayBranchDtl.Any(x => x.FK_BranchID == holiDayBranch.FK_BranchID)) entHolidayBranchDtl.Add(holiDayBranch);
                }

                #region Removing Deleted Branchs
                var deletedBranchItems = entHolidayBranchDtlOld.Where(a => !holiDayBranchDTLTemp.Any(b => a.FK_BranchID == b.FK_BranchID));
                foreach (var deletedItem in deletedBranchItems)
                {
                    HoliDayBranchDTL delItem = entHolidayBranchDtlOld.FirstOrDefault(x => x.id == deletedItem.id);
                    db.HoliDayBranchDTLs.DeleteObject(delItem);
                    entHolidayBranchDtl.Remove(delItem);
                }
                #endregion

                foreach (HoliDayBranchDTL holiDayBranchDTL in entHolidayBranchDtl)
                {
                    if (!db.HoliDayBranchDTLs.Any(x => x.id == holiDayBranchDTL.id))
                    {
                        db.HoliDayBranchDTLs.AddObject(holiDayBranchDTL);
                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(holiDayBranchDTL, EntityState.Modified);
                    }
                }
                #endregion

                db.SaveChanges();
                NewRecord = true;
                FnClearAll();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException !=null && updEx.InnerException.Message.Contains("UC_HolidayName") == true)
                {
                    atMessageBox.Show(MessageKeys.MsgAnother + " "+MessageKeys.MsgHolidayName + " (" + txtHolidayName.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtHolidayName.Focus();
                    return false;
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
        }
        private bool HolidayView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void HolidayView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vHoliDays = m_HoliDays.Select(x => new { id = x.id, HolidayName = x.Holidayname }).OrderByDescending(x => x.id);
                e.SearchEntityList = vHoliDays;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
            }
        }
        private bool HolidayView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vHoliDays = new { id = 0, HolidayName = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vHoliDays).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void HolidayView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtHolidayName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool HolidayView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                foreach (HoliDayDepartmentDTL holiDayDepartmentDTL in entHolidayDeptDtl)
                {
                    db.DeleteObject(holiDayDepartmentDTL);
                }
                foreach (HoliDayBranchDTL holiDayBranchDTL in entHolidayBranchDtl)
                {
                    db.DeleteObject(holiDayBranchDTL);
                }
                db.DeleteObject(m_HoliDay);
                db.SaveChanges();
                PopulateHoliDays();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void HolidayView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
            }
        }
        #endregion
    }
}
