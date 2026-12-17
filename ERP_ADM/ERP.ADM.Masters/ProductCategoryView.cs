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
    public partial class ProductCategoryView : SearchFormBase2
    {
        int _underID;
        #region Constructor
        public ProductCategoryView()
        {
            InitializeComponent();
            iContextID = 52;
        }
        public ProductCategoryView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 52;
        }
        public ProductCategoryView(bool _blnFromOtherForm, int iUnderID)
        {
            FromOtherForm = _blnFromOtherForm;
            _underID = iUnderID;
            InitializeComponent();
            iContextID = 52;
        }
        #endregion

        #region Public Properties
        public ProductCategory CurrentCategory { get; set; }
        #endregion

        #region Private Variables
        ProductCategory m_ProductCategory;
        List<ProductCategory> m_ProductCategorys;
        List<ProductSubGroup> m_ProductSubGroups;
        atACCContextEntities db;
		CommonLibClasses objLib;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        
        private void PopulateProductCategory()
        {
            try
            {
                m_ProductCategory = new ProductCategory();
                m_ProductCategorys = db.ProductCategories
                    .OrderBy(x => x.Name).ToList();
                objLib = new CommonLibClasses();
                m_ProductSubGroups = db.ProductSubGroups
                    .OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cbProductCategory, m_ProductSubGroups, "Name", "id");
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
                tooltip.SetToolTip(cbProductCategory, MessageKeys.MsgChooseGroupUnder);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        
        private void cbProductCategory_KeyDown(object sender, KeyEventArgs e)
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
        private void ProductCategoryView_atInitialise()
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
        private void ProductCategoryView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateProductCategory();
                txtName.Focus();
                if (_underID > 0) cbProductCategory.SelectedValue = _underID;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void ProductCategoryView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                txtName.Focus();
                PopulateProductCategory();
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ProductCategoryView_atValidate(object source)
        {
            try
            {
                
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cbProductCategory.Text.Trim() == "") { errProvider.SetError(cbProductCategory, "Product Category must be Selected"); cbProductCategory.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ProductCategoryView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ProductCategory = new ProductCategory();
                }
                m_ProductCategory.ContextID = iContextID;
                m_ProductCategory.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductCategory.LoginUserID = GlobalFunctions.LoginUserID;

                m_ProductCategory.Name = txtName.Text;
                m_ProductCategory.FK_Under = cbProductCategory.SelectedValue.ToString().ToInt32();
                if (NewRecord)
                {
                    db.ProductCategories.AddObject(m_ProductCategory);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductCategory, EntityState.Modified);
                }
                db.SaveChanges();
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    GlobalFunctions.AddToPRSCart("CATEGORIES", m_ProductCategory.id.ToString());
                }
                CurrentCategory = m_ProductCategory;
                ANIHelper aNIHelper = new ANIHelper();

                if (FromOtherForm)
                {
                    this.Tag = m_ProductCategory.id;
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ProductCategoryName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + "Product Category" + " (" + txtName.Text + ") "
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
        private bool ProductCategoryView_atAfterSave(object source)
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
        private void ProductCategoryView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vProductCategory = from g1 in m_ProductCategorys
                                    join g2 in m_ProductSubGroups on g1.FK_Under equals g2.id
                                    select new { id = g1.id, Category = g1.Name, Under = g2.Name };
                e.SearchEntityList = vProductCategory.OrderByDescending(x=>x.id);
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
                m_ProductCategory = db.ProductCategories.Where(x => x.id == ID).SingleOrDefault();
                if (m_ProductCategory != null)
                {
                    txtName.Text = m_ProductCategory.Name;
                    cbProductCategory.SelectedValue = m_ProductCategory.FK_Under.ToString().ToInt32();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ProductCategoryView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProductCategory = new { id = 0, Category = "", Under = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vProductCategory).id);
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
        private void ProductCategoryView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool ProductCategoryView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ProductCategory);
                db.SaveChanges();
                PopulateProductCategory();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ProductCategoryView_atAfterDelete(object source)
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
