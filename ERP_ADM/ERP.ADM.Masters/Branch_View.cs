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
        ToolTip tooltip;
        public BranchView()
        {
            InitializeComponent();
            iContextID = 42;
        }
        #endregion

        #region Private Variables
        Branch m_Branch;
        List<Branch> m_Branches;
        List<CurrencyHDR> m_currencyhdr;
        List<MasterValue> m_mastervalue;
        BranchDTL m_BranchDTL;
        atACCContextEntities db;
        CommonLibClasses objLib;
        #endregion

        #region Populate Tree
        public List<Branch> fnGetBranchesUnder(int? UnderID)
        {
            try
            {
             return m_Branches.Where(x => x.FK_Under == UnderID).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void fnPopulateBranches(TreeNode ParentNode, int? GroupID)
        {
            try
            {
                foreach (Branch branch in fnGetBranchesUnder(GroupID))
                {
                    TreeNode tnode = new TreeNode(branch.Name);
                    tnode.Tag = branch;
                    tnode.Expand();
                    Font f = new System.Drawing.Font("Arial", 8, FontStyle.Regular);
                    tnode.ForeColor = Color.Red;
                    tnode.NodeFont = f;
                    ParentNode.Nodes.Add(tnode);
                    //fnPopulateSubbranches(tnode, branch.id);
                    if (GroupID != branch.id)
                    {
                        fnPopulateBranches(tnode, branch.id);
                    }
                    if (GroupID == 0)
                    {
                        ParentNode.Expand();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Populate Events
        public void PopualateBranch()
        {
            m_Branches = db.Branches.OrderBy(x=>x.Name).ToList();
            objLib.fnFillCombo(ref CmbUnder, m_Branches, "Name", "id");
        }
        #endregion

        #region Form Events
        private void BranchView_Load(object sender, EventArgs e)
        {
            try
            {
            txtCode.Focus();
            radActive.Checked = true;
            chkloginbranch.Checked = true;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radActive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                txtContactPerson.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void radInactive_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                txtContactPerson.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLicenseNumber_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Return) { SaveClick(); }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void trvMenu_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

        }
        private void GetSeqNo()
        {
            int iPurchaseTypeID = 0;
            int iDepoID = 0;
            txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Branch, 0, 0);
        }
        #endregion

        #region FrameWork Evenmts
        private void BranchView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Branch = new Branch();
                objLib = new CommonLibClasses();
                GetSeqNo();
                m_mastervalue = db.MasterValues.Where(x => x.FK_MasterTypeID == 18).ToList();

                CmbBtype.DataSource = m_mastervalue;
                CmbBtype.DisplayMember = "Name";
                CmbBtype.ValueMember = "id";

                m_Branches = db.Branches.ToList();
                CmbUnder.DataSource = db.Branches.ToList();
                CmbUnder.DisplayMember = "Name";
                CmbUnder.ValueMember = "id";

                m_currencyhdr = db.CurrencyHDRs.ToList();
                CmbCountry.DataSource = m_currencyhdr;
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
                txtCode.Focus();
                PopualateBranch();
                trvMenu.Nodes.Add("");
                trvMenu.Nodes[0].Expand();
                fnPopulateBranches(trvMenu.Nodes[0], null);

                //**ToolTipSection**//
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterBranchCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterBranchName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(CmbBtype, MessageKeys.MsgChooseBranchType);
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
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }

        private void BranchView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }

        private void BranchView_atNewClick(object source)
        {
            try
            {
                m_Branch = new Branch();
                txtCode.Focus();
                radActive.Checked = true;
                chkloginbranch.Checked = true;
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
            }
        }

        private bool BranchView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (CmbBtype.Text == "") { errProvider.SetError(CmbBtype, MessageKeys.MsgBranchTypeMustBeEntered); CmbBtype.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPostalCode.Text))
                {
                    errProvider.SetError(txtPostalCode, MessageKeys.MsgInvalidPincode.GetMsg());
                    txtPostalCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobile.Text))
                {
                    errProvider.SetError(txtMobile, MessageKeys.MsgInvalidMobileNumber);
                    txtMobile.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool BranchView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Branch = new Branch();
                    m_Branch.ContextID = 42;
                    m_Branch.LocationID = GlobalFunctions.LoginLocationID;
                    m_Branch.LoginUserID = GlobalFunctions.LoginUserID;
                    m_Branch.Code = txtCode.Text;
                    m_Branch.Name = txtName.Text;
                    m_Branch.Description = txtDescription.Text;
                    GetSeqNo();
                    if (CmbBtype.SelectedValue != null)
                    {
                        m_Branch.FK_BranchType = CmbBtype.SelectedValue.ToString2().ToInt32();
                    }
                    if (CmbUnder.SelectedValue != null)
                    {
                        m_Branch.FK_Under = CmbUnder.SelectedValue.ToString2().ToInt32();
                    }
                    m_Branch.Status = radActive.Checked;
                    m_Branch.isLoginBranch = chkloginbranch.Checked;
                    db.Branches.AddObject(m_Branch);

                    m_BranchDTL = new BranchDTL();
                    m_BranchDTL.ContactPerson = txtContactPerson.Text;
                    m_BranchDTL.Address = txtAddress.Text;
                    m_BranchDTL.City = txtCity.Text;
                    m_BranchDTL.PostalCode = txtPostalCode.Text;
                    m_BranchDTL.Telephone = txtTelephone.Text;
                    m_BranchDTL.Mobile = txtMobile.Text;
                    m_BranchDTL.FK_BranchID = m_Branch.id;
                    db.BranchDTLs.AddObject(m_BranchDTL);
                }
                else
                {
                    m_Branch.ContextID = 42;
                    m_Branch.LocationID = GlobalFunctions.LoginLocationID;
                    m_Branch.LoginUserID = GlobalFunctions.LoginUserID;
                    m_Branch.Code = txtCode.Text;
                    m_Branch.Name = txtName.Text;
                    m_Branch.Description = txtDescription.Text;
                    if (CmbBtype.SelectedValue != null)
                    {
                        m_Branch.FK_BranchType = CmbBtype.SelectedValue.ToString2().ToInt32();
                    }
                    if (CmbUnder.SelectedValue != null)
                    {
                        m_Branch.FK_Under = CmbUnder.SelectedValue.ToString2().ToInt32();
                    }
                    m_Branch.Status = radActive.Checked;
                    m_Branch.isLoginBranch = chkloginbranch.Checked;
                    db.ObjectStateManager.ChangeObjectState(m_Branch, EntityState.Modified);

                    m_BranchDTL.ContactPerson = txtContactPerson.Text;
                    m_BranchDTL.Address = txtAddress.Text;
                    m_BranchDTL.City = txtCity.Text;
                    m_BranchDTL.PostalCode = txtPostalCode.Text;
                    m_BranchDTL.Telephone = txtTelephone.Text;
                    m_BranchDTL.Mobile = txtMobile.Text;
                    m_BranchDTL.FK_BranchID = m_Branch.id;
                    db.ObjectStateManager.ChangeObjectState(m_BranchDTL, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
        }
        private bool BranchView_atAfterSave(object source)
        {
            try
            {
                PopualateBranch();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void BranchView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vBranch = m_Branches.Select(x => new { id = x.id, Code = x.Code, BranchName = x.Name });
                e.SearchEntityList = vBranch;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredBeforeSearching);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            m_Branch = m_Branches.Where(x => x.id == ID).Single();
            if (m_Branch != null)
            {
                txtCode.Text = m_Branch.Code;
                txtName.Text = m_Branch.Name;
                txtDescription.Text = m_Branch.Description;
                CmbBtype.SelectedValue = m_Branch.FK_BranchType;
                if (m_Branch.FK_Under != null)
                {
                    CmbUnder.SelectedValue = m_Branch.FK_Under;
                }
                chkloginbranch.Checked = m_Branch.isLoginBranch.toBool();
                radActive.Checked = m_Branch.Status.toBool();
                radInactive.Checked = !m_Branch.Status.toBool();

                if (db.BranchDTLs.Where(x => x.FK_BranchID == m_Branch.id).ToList().Count > 0)
                {
                    m_BranchDTL = db.BranchDTLs.Where(x => x.FK_BranchID == m_Branch.id).Single();
                    txtContactPerson.Text = m_BranchDTL.ContactPerson;
                    txtAddress.Text = m_BranchDTL.Address;
                    txtCity.Text = m_BranchDTL.City;
                    txtPostalCode.Text = m_BranchDTL.PostalCode;
                    txtTelephone.Text = m_BranchDTL.Telephone;
                    txtMobile.Text = m_BranchDTL.Mobile;
                }
            }
        }
        private bool BranchView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vBranch = new { id = 0, Code = "", BranchName = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vBranch).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }

        private void ShowDepot()
        {


        }


        private bool BranchView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_BranchDTL);
                db.DeleteObject(m_Branch);
                db.SaveChanges();
                PopualateBranch();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }

        private void BranchView_atAfterDelete(object source)
        {
            try
            {
                txtCode.Focus();
                radActive.Checked = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredAfterDeleting);
                return;
            }
        }
        #endregion
    }
}
