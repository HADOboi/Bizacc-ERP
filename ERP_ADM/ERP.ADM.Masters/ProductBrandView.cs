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
    public partial class ProductBrandView : SearchFormBase2
    {
        #region Constructor
        public ProductBrandView()
        {
            InitializeComponent();
            iContextID = 52;
        }
        public ProductBrandView(bool _blnFromOtherForm)
        {
            FromOtherForm = _blnFromOtherForm;
            InitializeComponent();
            iContextID = 52;
        }
        #endregion

        #region Public Properties
        public MasterValue CurrentBrand { get; set; }
        #endregion

        #region Private Variables
        MasterValue m_ProductBrand;
        List<MasterValue> m_ProductBrands;
        atACCContextEntities db;
		CommonLibClasses objLib;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        
        private void PopulateProductBrand()
        {
            try
            {
                m_ProductBrand = new MasterValue();
                m_ProductBrands = db.MasterValues
                    .Where(x=> x.FK_MasterTypeID == (int)ENMasterTypeT4.ProductBrand)
                    .OrderBy(x => x.Name).ToList();
                objLib = new CommonLibClasses();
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
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtName_KeyDown(object sender, KeyEventArgs e)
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
        private void ProductBrandView_atInitialise()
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
        private void ProductBrandView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateProductBrand();
                txtName.Focus();
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void ProductBrandView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                txtName.Focus();
                PopulateProductBrand();
                onLoad = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ProductBrandView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ProductBrandView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ProductBrand = new MasterValue();
                }
                m_ProductBrand.ContextID = iContextID;
                m_ProductBrand.LocationID = GlobalFunctions.LoginLocationID;
                m_ProductBrand.LoginUserID = GlobalFunctions.LoginUserID;
                m_ProductBrand.Name = m_ProductBrand.Description = txtName.Text;
                m_ProductBrand.FK_MasterTypeID = (int)ENMasterTypeT4.ProductBrand;
                m_ProductBrand.isUserDefined = true;
                if (NewRecord)
                {
                    db.MasterValues.AddObject(m_ProductBrand);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ProductBrand, EntityState.Modified);
                }
                db.SaveChanges();
                if(GlobalFunctions.blnIntegratePRSCartMobileApp)
                {
                    GlobalFunctions.AddToPRSCart("CATEGORIES", m_ProductBrand.id.ToString());
                }
                CurrentBrand = m_ProductBrand;
                ANIHelper aNIHelper = new ANIHelper();

                if (FromOtherForm)
                {
                    this.Tag = m_ProductBrand.id;
                    this.DialogResult = DialogResult.OK;
                }
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                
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
        private bool ProductBrandView_atAfterSave(object source)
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
        private void ProductBrandView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vProductBrand = from g1 in m_ProductBrands
                                    select new { id = g1.id, g1.Name };
                e.SearchEntityList = vProductBrand.OrderByDescending(x=>x.id);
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
                m_ProductBrand = db.MasterValues.Where(x => x.id == ID).SingleOrDefault();
                if (m_ProductBrand != null)
                {
                    txtName.Text = m_ProductBrand.Name;

                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ProductBrandView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vProductBrand = new { id = 0, Name = ""};
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vProductBrand).id);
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
        private void ProductBrandView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool ProductBrandView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ProductBrand);
                db.SaveChanges();
                PopulateProductBrand();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ProductBrandView_atAfterDelete(object source)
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
