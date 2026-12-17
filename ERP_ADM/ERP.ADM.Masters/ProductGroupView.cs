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
    public partial class ProductGroupView : SearchFormBase2
    {
        #region Constructor
        public ProductGroupView()
        {
            InitializeComponent();
            iContextID = 52;
        }
        public ProductGroupView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 52;
        }
        #endregion

        #region Public Properties
        public ProductGroup CurrentGroup { get; set; }
        #endregion

        #region Private Variables
        ProductGroup m_ProductGroup;
        List<ProductGroup> m_ProductGroups;
        atACCContextEntities db;
		CommonLibClasses objLib;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.ProductGroup, 0, 0, txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateProductGroup()
        {
            try
            {
                m_ProductGroup = new ProductGroup();
                m_ProductGroups = db.ProductGroups
                    .OrderBy(x => x.Name).ToList();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cbProductGroup, m_ProductGroups, "Name", "id");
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(cbProductGroup, MessageKeys.MsgChooseGroupUnder);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtCode_Validated(object sender, EventArgs e)
        {
            try
            {
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    ProductGroup Group = db.ProductGroups.Where(x => x.Code == txtCode.Text.Trim()).SingleOrDefault();
                    if (Group != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(Group.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cbProductGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return && !txtHSNCode.Visible)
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
        private void txtHSNCode_KeyDown(object sender, KeyEventArgs e)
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

        #region Framework Events
        private void ProductGroupView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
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
        private void ProductGroupView_atAfterInitialise()
        {
            try
            {
                GetSeqNo();
                ShowToolTip();
                PopulateProductGroup();
                txtCode.Focus();
                if (GlobalFunctions.blnGST && GlobalFunctions.iCompanyCountryID == (int)ENMVCountryList.India)
                {
                    lblHSNCode.Visible = txtHSNCode.Visible = true;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void ProductGroupView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                txtCode.Focus();
                GetSeqNo();
                PopulateProductGroup();
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ProductGroupView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cbProductGroup.Text.Trim() == "") { errProvider.SetError(cbProductGroup, MessageKeys.MsgProductGroupMustBeSelected); cbProductGroup.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ProductGroupView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    m_ProductGroup = new ProductGroup();
                }
                m_ProductGroup.ContextID = iContextID;
                m_ProductGroup.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductGroup.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductGroup.Code = txtCode.Text;
                m_ProductGroup.Name = txtName.Text;
                m_ProductGroup.FK_Under = cbProductGroup.SelectedValue.ToString().ToInt32();
                m_ProductGroup.HSNCode = txtHSNCode.Text;
                if (NewRecord)
                {
                    db.ProductGroups.AddObject(m_ProductGroup);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductGroup, EntityState.Modified);
                }
                db.SaveChanges();
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    GlobalFunctions.AddToPRSCart("CATEGORIES", m_ProductGroup.id.ToString());
                }
                CurrentGroup = m_ProductGroup;
                ANIHelper aNIHelper = new ANIHelper();
                aNIHelper.UpdateProductGroupRecordStatus(m_ProductGroup.id);
                if (FromOtherForm)
                {
                    this.Tag = m_ProductGroup.id;
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ProductGroupCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return ProductGroupView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_ProductGroupName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgProductGroup + " (" + txtName.Text + ") "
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
        private bool ProductGroupView_atAfterSave(object source)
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
        private void ProductGroupView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vProductGroup = from g1 in m_ProductGroups
                                    join g2 in m_ProductGroups on g1.FK_Under equals g2.id
                                    select new { id = g1.id, Code = g1.Code, GroupName = g1.Name, Under = g2.Name };
                e.SearchEntityList = vProductGroup.OrderByDescending(x=>x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                m_ProductGroup = db.ProductGroups.Where(x => x.id == ID).SingleOrDefault();
                if (m_ProductGroup != null)
                {
                    txtCode.Text = m_ProductGroup.Code;
                    txtName.Text = m_ProductGroup.Name;
                    cbProductGroup.SelectedValue = m_ProductGroup.FK_Under.ToString().ToInt32();
                    txtHSNCode.Text = m_ProductGroup.HSNCode;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ProductGroupView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProductGroup = new { id = 0, Code = "", GroupName = "", Under = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vProductGroup).id);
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
        private void ProductGroupView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool ProductGroupView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ProductGroup);
                db.SaveChanges();
                PopulateProductGroup();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ProductGroupView_atAfterDelete(object source)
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
        #endregion  
    }
}
