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
namespace atACC.ADM.Masters
{
    public partial class BranchView : SearchFormBase2
    {
        #region Constructor
        public BranchView()
        {
            InitializeComponent();
            iContextID = 42 ;
			objLib = new CommonLibClasses();
        }
        #endregion

        #region Private Variables
        Branch m_Branch;
		Branch m_OldBranch;
        List<Branch> m_Branches;
        BranchDTL m_BranchDTL;
        List<CurrencyHDR> m_currencyhdr;
        List<MasterValue> m_mastervalue;
        ContextMenu ContextMenuBranch;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        List<Employee> entSalesMans;
        List<AccountLedger> entCashAccounts;
        List<Employee> entCashiers;
        List<AccountLedger> entBankAccounts;
        List<MasterType> entAnalysisTypes;
        List<MasterValue> entAnalysisValues;
        bool onLoadComplete = false;
        #endregion

        #region Tree Methods
		private void PopualateTree()
		{
			try
			{
				trvMenu.Nodes.Clear();
				TreeNode masterNode = new TreeNode()
				{
					Text = MessageKeys.MsgBranch,
					Tag = null,
				};
				trvMenu.Nodes.Add(masterNode);
				trvMenu.Nodes[0].Expand();
				fnPopulateTreeBranches(trvMenu.Nodes[0], null);
			}
			catch(Exception)
			{
				throw;
			}
		}
		private void UpdateTreeView(int GrpID)
		{
			string nodeName = "G_" + GrpID.ToString();
			TreeNode[] parentNode = trvMenu.Nodes.Find(nodeName, true);
			if(parentNode.Count() > 0)
			{
				parentNode[0].Nodes.Clear();
				fnPopulateTreeBranches(parentNode[0], GrpID);
				parentNode[0].Expand();
			}

		}
		private Boolean CheckIsParentNode()
		{
			try
			{
				var ChildNode = db.Branches.Where(x => x.FK_Under == m_Branch.id).SingleOrDefault();
				return ChildNode != null;
			}
			catch(Exception)
			{
				throw;
			}
		}		
        private List<Branch> fnGetBranchesUnder(int? UnderID)
        {
            try
            {
				List<Branch> m_Branches = db.Branches.ToList();
				return m_Branches.Where(x => x.FK_Under == UnderID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void fnPopulateTreeBranches(TreeNode ParentNode, int? GroupID)
        {
            try
            {
                foreach (Branch branch in fnGetBranchesUnder(GroupID))
                {
                    TreeNode tnode = new TreeNode(branch.Name);
					tnode.Name = "G_" + branch.id;
                    tnode.Tag = branch;
                    Font f = new System.Drawing.Font("Open Sans", 10, FontStyle.Regular);
                    tnode.ForeColor = branch.FK_BranchType == ((int)ENMVBranchType.Depot) ? Color.SlateBlue : Color.Crimson;
                    tnode.NodeFont = f;
                    ParentNode.Nodes.Add(tnode);
                    ParentNode.Expand();
                    //fnPopulateSubbranches(tnode, branch.id);
                    if (GroupID != branch.id)
                    {
                        fnPopulateTreeBranches(tnode, branch.id);
                    }
                    //if (GroupID == 0)
                    //{
                    //    ParentNode.Expand();
                    //}

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
		private bool IsPlusMinusClicked(TreeView trv, Point location)
		{
			var hitTest = trv.HitTest(location);
			return hitTest.Location == TreeViewHitTestLocations.PlusMinus;
		}
		private void trvMenu_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
		{
			if(IsPlusMinusClicked(trvMenu, e.Location)) { return; }
            NewClick();
			if(e.Button == MouseButtons.Right)
			{
				ContextMenu cm = CreateContextMenu(e.Node);
				cm.Show(trvMenu, e.Location);
			}
			else
			{
				if(e.Node.Tag != null && ((Branch)e.Node.Tag).id != 3)
				{
					ReLoadData(((Branch)e.Node.Tag).id);
                    this.onPopulate();
                    this.AfterOnPopulate();
				}
			}
		}
		private ContextMenu CreateContextMenu(TreeNode node)
		{
			try
			{
				ContextMenuBranch = new ContextMenu();
				ContextMenuBranch.MenuItems.Clear();
				MenuItem menuItemAdd = new MenuItem(MessageKeys.MsgNew);
				menuItemAdd.Click += new EventHandler(menuItemAdd_Click);
				menuItemAdd.Tag = node;
				ContextMenuBranch.MenuItems.Add(menuItemAdd);

				//**Edit Branch**//
				MenuItem menuItemEdit = new MenuItem(MessageKeys.MsgEdit);
				menuItemEdit.Click += new EventHandler(menuItemEdit_Click);
				menuItemEdit.Tag = node;
				ContextMenuBranch.MenuItems.Add(menuItemEdit);

				//**Delete Branch**//
				MenuItem menuItemDelete = new MenuItem(MessageKeys.MsgDelete);
				menuItemDelete.Click += new EventHandler(menuItemDelete_Click);
				menuItemDelete.Tag = node;
				ContextMenuBranch.MenuItems.Add(menuItemDelete);

				//**Refresh**//
				MenuItem menuItemRefresh = new MenuItem(MessageKeys.MsgRefresh);
				menuItemRefresh.Click += new EventHandler(menuItemRefresh_Click);
				menuItemRefresh.Tag = node;
				ContextMenuBranch.MenuItems.Add(menuItemRefresh);

				return ContextMenuBranch;

			}
			catch(Exception)
			{
				throw;
			}
		}
		#region Context Menu Events
		void menuItemRefresh_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			if(node != null && node.Tag !=null)
			{
				node.Nodes.Clear();
				fnPopulateTreeBranches(node, ((Branch)node.Tag).id);
				node.Expand();
			}
		}
		void menuItemDelete_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			ReLoadData(((Branch)node.Tag).id);
			this.onPopulate();
			this.AfterOnPopulate();
			DeleteClick(e);
			NewClick();
			return;
		}
		void menuItemAdd_Click(object sender, EventArgs e)
		{
			ClearEntities();
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			CmbUnder.SelectedValue = ((Branch)node.Tag).id;
			txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Branch, 0, 0, txtCode.Text);
			txtCode.Focus();
		}
		void menuItemEdit_Click(object sender, EventArgs e)
		{
			TreeNode node = (TreeNode)((MenuItem)sender).Tag;
			ReLoadData(((Branch)node.Tag).id);
			this.onPopulate();
			this.AfterOnPopulate();
			EditClick(e);
		}
		#endregion
		#endregion

		#region Private Methods
		private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Branch, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranch()
        {
            try
            {
                m_Branches = db.Branches.ToList();
    //            m_Branch = new Branch();
    //            m_Branch.id = 0;
    //            m_Branch.Code = "0";
				//m_Branch.Name = MessageKeys.MsgBranch;
    //            m_Branches.Insert(0, m_Branch);
                objLib.fnFillCombo(ref CmbUnder, m_Branches, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateBranchType()
        {
            try
            {
                m_mastervalue = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.BranchType).ToList();
                objLib.fnFillCombo(ref CmbType, m_mastervalue, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateAnalysis()
        {
            List<int> masterTypes = GlobalFunctions.getListofAnalysisTypes();
            entAnalysisTypes = db.MasterTypes.Where(x => masterTypes.Contains(x.id)).OrderBy(x => x.Name).OrderBy(x => x.Name).ToList();
            entAnalysisTypes.Insert(0, new MasterType() { Name = MessageKeys.MsgNone, id = 0 });
            cmbAnalysisType.DataSource = entAnalysisTypes;
            cmbAnalysisType.DisplayMember = "Name";
            cmbAnalysisType.ValueMember = "id";
            cmbAnalysisType.SelectedValue = 0;

            entAnalysisValues = db.MasterValues.Where(x => masterTypes.Contains((int)x.FK_MasterTypeID)).OrderBy(x => x.Name).ToList();
            entAnalysisValues.Insert(0, new MasterValue() { Name = MessageKeys.MsgNone, id = 0 });
            cmbAnalysisValue.DataSource = entAnalysisValues.Where(x => x.id == 0).ToList();
            cmbAnalysisValue.DisplayMember = "Name";
            cmbAnalysisValue.ValueMember = "id";
            cmbAnalysisValue.SelectedValue = 0;

            pnlAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis;
        }
        private void PopulateCountry()
        {
            try
            {
                m_currencyhdr = db.CurrencyHDRs.ToList();
                CmbCountry.DataSource = m_currencyhdr;
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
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
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterBranchCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterBranchName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(CmbType, MessageKeys.MsgChooseBranchType);
                tooltip.SetToolTip(CmbUnder, MessageKeys.MsgChooseBranchUnder);
                tooltip.SetToolTip(chkloginbranch, MessageKeys.MsgEnableToSetThisBranchAsYourLoginBranch);
                tooltip.SetToolTip(radActive, MessageKeys.MsgSetStatusAsActive);
                tooltip.SetToolTip(radInactive, MessageKeys.MsgSetStatusAsInactive);
                tooltip.SetToolTip(txtContactPerson, MessageKeys.MsgEnterContactPerson);
                tooltip.SetToolTip(txtAddress, MessageKeys.MsgEnterAddress1);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPostalCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobile, MessageKeys.MsgEnterMobileNumber);
            }
            catch (Exception)
            {
                throw;
            }
        }
		private void ShowBranch(Branch branch) //Take Data from table to fill from the search option and tree
		{
			try
			{
				m_Branch = branch;
				if(m_Branch != null)
				{
					txtCode.Text = m_Branch.Code;
					txtName.Text = m_Branch.Name;
					txtDescription.Text = m_Branch.Description;
					CmbType.SelectedValue = m_Branch.FK_BranchType;
					CmbUnder.SelectedValue = m_Branch.FK_Under == null ? 0 : m_Branch.FK_Under;
					chkloginbranch.Checked = m_Branch.isLoginBranch.toBool();
					radActive.Checked = m_Branch.Status.toBool();
					radInactive.Checked = !m_Branch.Status.toBool();
                    cmbAnalysisType.SelectedValue = m_Branch.FK_MTAnalysisType ?? 0;
                    cmbAnalysisValue.SelectedValue = m_Branch.FK_MVAnalysisValue ?? 0;
                    if (db.BranchDTLs.Where(x => x.FK_BranchID == m_Branch.id).ToList().Count > 0)
					{
						m_BranchDTL = db.BranchDTLs.Where(x => x.FK_BranchID == m_Branch.id).Single();
						txtContactPerson.Text = m_BranchDTL.ContactPerson;
						txtAddress.Text = m_BranchDTL.Address;
						txtCity.Text = m_BranchDTL.City;
						txtState.Text = m_BranchDTL.State;
						if(m_BranchDTL.FK_CountryID != null)
						{
							CmbCountry.SelectedValue = m_BranchDTL.FK_CountryID;
						}
						txtPostalCode.Text = m_BranchDTL.PostalCode;
						txtTelephone.Text = m_BranchDTL.Telephone;
						txtMobile.Text = m_BranchDTL.Mobile;
					}
				}
			}
			catch(Exception)
			{
				throw;
			}
		}
		private void ClearEntities()
		{
			m_Branch = new Branch();
			m_OldBranch = new Branch();
            entSalesMans = new List<Employee>();
            entCashAccounts = new List<AccountLedger>();
            entCashiers = new List<Employee>();
            entBankAccounts = new List<AccountLedger>();
		}
		private void ClearAll()
		{
			base.ClearForm();
			this.ClearEntities();
		}
		private void SetControlPrperties()
		{
			radActive.Checked = true;
			chkloginbranch.Checked = true;
            tabBranch.SelectedTab = tabContactDetails;
			CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
			CmbType.SelectedValue = (int)ENMVBranchType.LocalBranch;
			CmbUnder.SelectedValue = 3;  //Main Branch
            cmbAnalysisType.SelectedValue = 0;
            cmbAnalysisValue.SelectedValue = 0;
        }
        #endregion
        
		#region Control Events
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoadComplete == true && txtCode.IsTextChanged())
                {
                    m_Branch = db.Branches.Where(x => x.Code == txtCode.Text.Trim()).SingleOrDefault();
                    if (m_Branch != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(m_Branch.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CmbBtype_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (CmbType.SelectedValue.ToString2().ToInt32() != (int)ENMVBranchType.Depot)
                {
                    chkloginbranch.Enabled = true;
                    chkloginbranch.Checked = true;
                }
                else
                {
                    chkloginbranch.Enabled = false;
                    chkloginbranch.Checked = false;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkloginbranch_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Enter)
                {
                    txtContactPerson.Focus();
                    e.Handled = true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtMobile_KeyDown(object sender, KeyEventArgs e)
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
		
		#region Public Method
		public override void ReLoadData(int ID) //**The ReLoadDate function will use for the drill down purpose
		{
			try
			{
                ClearAll();
				db = atContext.CreateContext();
                
				m_Branch = db.Branches.Where(x => x.id == ID).SingleOrDefault();
				m_Branch.CopyTo(m_OldBranch);
				ShowBranch(m_Branch);
			}
			catch(Exception)
			{
				throw;
			}
		}
		#endregion
		
		#region FrameWork Evenmts
		private void BranchView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                objLib = new CommonLibClasses();
                m_Branch = new Branch();
				ShowToolTip();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void BranchView_atAfterInitialise()
        {
            try
            {
                
                PopulateCountry();
                PopulateBranchType();
                PopulateAnalysis();
                PopulateBranch();
                PopualateTree();
                ClearEntities();
                GetSeqNo();
                SetControlPrperties();
                onLoadComplete = true;
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void BranchView_atNewClick(object source)
        {
            try
            {
				ClearEntities();
                GetSeqNo();
				SetControlPrperties();
                PopulateBranch();
                PopualateTree();
				txtCode.Focus();
                onLoadComplete = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool BranchView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (CmbType.Text == "") { errProvider.SetError(CmbType, MessageKeys.MsgBranchTypeMustBeEntered); CmbType.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode.GetMsg());
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text) )
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    txtMobile.Focus();
                    return false;
                }
                if (CmbType.SelectedValue.ToString().ToInt32() !=(int) ENMVBranchType.Depot)
                {
                    if (!GlobalFunctions.blnMultiBranchManagement)
                    {
                        MessageBox.Show(MessageKeys.MsgUnableToCreateAdditionalBranchPleaseEnableMultiBranchManagement,MessageKeys.MsgApplicationName);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool BranchView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    m_Branch = new Branch();
                    m_BranchDTL = new BranchDTL();
                }

                //** Main Details ** Table = TB_ADM_Branch **//
                m_Branch.ContextID = iContextID;
                m_Branch.LocationID = GlobalFunctions.LoginLocationID;
                m_Branch.LoginUserID = GlobalFunctions.LoginUserID;
                m_Branch.Code = txtCode.Text;
                m_Branch.Name = txtName.Text;
                m_Branch.Description = txtDescription.Text;
                if (CmbType.SelectedValue != null)
                {
                    m_Branch.FK_BranchType = CmbType.SelectedValue.ToString2().ToInt32();
                }
                if (CmbUnder.SelectedValue.ToString2().ToInt32() != 0)
                {
                    m_Branch.FK_Under = CmbUnder.SelectedValue.ToString2().ToInt32();
                }
                else //** While select [None] **//
                {
                    m_Branch.FK_Under = null;
                }
                m_Branch.Status = radActive.Checked;
                m_Branch.isLoginBranch = chkloginbranch.Checked;
                m_Branch.FK_MTAnalysisType = cmbAnalysisType.Text == MessageKeys.MsgNone 
                    ? null 
                    : (int?)cmbAnalysisType.SelectedValue.ToInt32();
                m_Branch.FK_MVAnalysisValue = cmbAnalysisValue.Text == MessageKeys.MsgNone
                    ? null
                    : (int?)cmbAnalysisValue.SelectedValue.ToInt32();

                //** Main Details ** Table = TB_ADM_BranchDTL **//
                m_BranchDTL.ContextID = iContextID;
                m_BranchDTL.LocationID = GlobalFunctions.LoginLocationID;
                m_BranchDTL.LoginUserID = GlobalFunctions.LoginUserID;
                m_BranchDTL.ContactPerson = txtContactPerson.Text;
                m_BranchDTL.Address = txtAddress.Text;
                m_BranchDTL.City = txtCity.Text;
                m_BranchDTL.State = txtState.Text;
                m_BranchDTL.FK_CountryID = CmbCountry.SelectedValue.ToString2().ToInt32();
                m_BranchDTL.PostalCode = txtPostalCode.Text;
                m_BranchDTL.Telephone = txtTelephone.Text;
                m_BranchDTL.Mobile = txtMobile.Text;
                m_BranchDTL.FK_BranchID = m_Branch.id;
                if (NewRecord)
                {
                    db.Branches.AddObject(m_Branch);
                    db.BranchDTLs.AddObject(m_BranchDTL);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Branch, EntityState.Modified);
                    db.ObjectStateManager.ChangeObjectState(m_BranchDTL, EntityState.Modified);
                }
                db.SaveChanges();
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    GlobalFunctions.AddToPRSCart("OUTLETS", m_Branch.id.ToString());
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_BranchCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return BranchView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_BranchName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgBranch + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtName.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool BranchView_atAfterSave(object source)
        {
            try
            {
				UpdateTreeView(m_Branch.FK_Under.ToInt32());
				if(m_Branch.FK_Under.ToInt32() != m_OldBranch.FK_Under.ToInt32())
				{
					UpdateTreeView(m_OldBranch.FK_Under.ToInt32());
				}
				PopulateBranch();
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
        private void BranchView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vBranch = db.Branches.Where(x=> x.id != 3).Select(x => new { id = x.id, Code = x.Code, BranchName = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vBranch;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }                
        private bool BranchView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    var vBranch = new { id = 0, Code = "", BranchName = "" };
                    onLoadComplete = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vBranch).id);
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
        private void BranchView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoadComplete = true;
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool BranchView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (m_Branch.id == 3) 
                {
                    atMessageBox.Show(MessageKeys.MsgYouCannotDeleteMainBranch);
                    NewClick();
                    return false;
                }
                if (CheckIsParentNode())
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistCouldNotBeDeleted);
                    NewClick();
                    return false;
                }
                db.DeleteObject(m_BranchDTL);
                db.DeleteObject(m_Branch);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete, this);
                return false;
            }
        }
        private void BranchView_atAfterDelete(object source)
        {
            try
            {
				UpdateTreeView(m_OldBranch.FK_Under.ToInt32());
				PopulateBranch();
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion

        private void cmbAnalysisType_SelectedValueChanged(object sender, EventArgs e)
        {
            if(onLoadComplete)
            {
                int _AnalysisTypeID = cmbAnalysisType.SelectedValue.ToInt32();
                cmbAnalysisValue.DataSource = entAnalysisValues.Where(x => _AnalysisTypeID == 0 && x.id == 0 || x.FK_MasterTypeID == _AnalysisTypeID).ToList();
                cmbAnalysisValue.DisplayMember = "Name";
                cmbAnalysisValue.ValueMember = "id";
            }
        }

        private void chkloginbranch_CheckedChanged(object sender, EventArgs e)
        {
            pnlAnalysis.Visible = GlobalFunctions.blnTransactionAnalysis && chkloginbranch.Checked;
        }
    }
}
