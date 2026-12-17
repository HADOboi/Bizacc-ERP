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
    public partial class ProductSubGroupView : SearchFormBase2
    {
        int _parentID;
        #region Constructor
        public ProductSubGroupView()
        {
            InitializeComponent();
            iContextID = 52;
        }
        public ProductSubGroupView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 52;
        }
        public ProductSubGroupView(bool _blnFromOtherForm, int iParentID)
        {
            FromOtherForm = _blnFromOtherForm;
            _parentID = iParentID;
            InitializeComponent();
            iContextID = 52;
        }
        #endregion

        #region Public Properties
        public ProductSubGroup CurrentGroup { get; set; }
        #endregion

        #region Private Variables
        ProductSubGroup m_ProductSubGroup;
        List<ProductSubGroup> m_ProductSubGroups;
        List<ProductGroup> m_ProductGroups;
        atACCContextEntities db;
		CommonLibClasses objLib;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        
        private void PopulateProductSubGroup()
        {
            try
            {
                m_ProductSubGroup = new ProductSubGroup();
                m_ProductSubGroups = db.ProductSubGroups
                    .OrderBy(x => x.Name).ToList();
                objLib = new CommonLibClasses();
                m_ProductGroups = db.ProductGroups
                    .OrderBy(x => x.Name).ToList();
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
        
        private void cbProductSubGroup_KeyDown(object sender, KeyEventArgs e)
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
        private void ProductSubGroupView_atInitialise()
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
        private void ProductSubGroupView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateProductSubGroup();
                txtName.Focus();
                if (_parentID > 0) cbProductGroup.SelectedValue = _parentID;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void ProductSubGroupView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                PopulateProductSubGroup();
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ProductSubGroupView_atValidate(object source)
        {
            try
            {
                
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
        private bool ProductSubGroupView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ProductSubGroup = new ProductSubGroup();
                }
                m_ProductSubGroup.ContextID = iContextID;
                m_ProductSubGroup.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductSubGroup.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductSubGroup.Name = txtName.Text;
                m_ProductSubGroup.FK_Under = cbProductGroup.SelectedValue.ToString().ToInt32();
                if (NewRecord)
                {
                    db.ProductSubGroups.AddObject(m_ProductSubGroup);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductSubGroup, EntityState.Modified);
                }
                db.SaveChanges();
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    GlobalFunctions.AddToPRSCart("CATEGORIES", m_ProductSubGroup.id.ToString());
                }
                CurrentGroup = m_ProductSubGroup;
                ANIHelper aNIHelper = new ANIHelper();

                if (FromOtherForm)
                {
                    this.Tag = m_ProductSubGroup.id;
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ProductSubGroupName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + "Product Sub Group Name" + " (" + txtName.Text + ") "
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
        private bool ProductSubGroupView_atAfterSave(object source)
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
        private void ProductSubGroupView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vProductSubGroup = from g1 in m_ProductSubGroups
                                    join g2 in m_ProductGroups on g1.FK_Under equals g2.id
                                    select new { id = g1.id, SubGroupName = g1.Name, Under = g2.Name };
                e.SearchEntityList = vProductSubGroup.OrderByDescending(x=>x.id);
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
                m_ProductSubGroup = db.ProductSubGroups.Where(x => x.id == ID).SingleOrDefault();
                if (m_ProductSubGroup != null)
                {
                    txtName.Text = m_ProductSubGroup.Name;
                    cbProductGroup.SelectedValue = m_ProductSubGroup.FK_Under.ToString().ToInt32();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ProductSubGroupView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProductSubGroup = new { id = 0, SubGroupName = "", Under = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vProductSubGroup).id);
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
        private void ProductSubGroupView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ProductSubGroupView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ProductSubGroup);
                db.SaveChanges();
                PopulateProductSubGroup();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ProductSubGroupView_atAfterDelete(object source)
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
