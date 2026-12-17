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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;

namespace atACC.CRM.Masters
{
    public partial class SupportStageView : SearchFormBase2
    {
        #region Public Properties
        public int CurrentID { get; set; }
        #endregion

        #region Private Variables
        CRMMasterValue entMasterValue;
        SupportStageDisplayOrder entSupportStageDisplayOrder;
        List<CRMMasterValue> entMasterValues;
        List<CRMMasterType> entMasterTypes;
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        ToolTip tooltip;
        int MasterType;
        #endregion

        #region Constructor
        public SupportStageView(bool _FromOtherForm)
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            iContextID = 36;
            FromOtherForm = _FromOtherForm;
        }
        #endregion

        #region Populate Events
        private int GetLastDisplayOrder()
        {
            int iCount = dbCRM.SupportStageDisplayOrders.Count() + 1;
            return iCount;
        }
        #endregion

        #region Form Events
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            txtEnglishCaption.Text = txtName.Text;
        }
        private void txtDisplayOrder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
        #endregion

        #region Framework Events
        private void frmStageView_atInitialise()
        {
            try
            {
                dbCRM= atContext3.CreateContext();
                aniHelper = new ANIHelper();
                objLib = new CommonLibClasses();
                entMasterValue = new CRMMasterValue();
                entSupportStageDisplayOrder = new SupportStageDisplayOrder();
                SettingsButton.Visible = ShareButton.Visible = false;
                PrintButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void frmStageView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                txtDisplayOrder.Value = GetLastDisplayOrder();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmStageView_atNewClick(object source)
        {
            try
            {
                entMasterValue = new CRMMasterValue();
                entSupportStageDisplayOrder = new SupportStageDisplayOrder();
                dbCRM = atContext3.CreateContext();
                txtDisplayOrder.Value = GetLastDisplayOrder();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool frmStageView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtEnglishCaption, MessageKeys.MsgNameMustBeEntered);
                    txtEnglishCaption.Focus();
                    return false;
                }
                if (txtDisplayOrder.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(txtDisplayOrder, MessageKeys.MsgValueMustBeEntered);
                    txtDisplayOrder.Focus();
                    return false;
                }
                if (txtDisplayOrder.Value == 0)
                {
                    errProvider.SetError(txtDisplayOrder, MessageKeys.MsgValueMustBeGreaterThanZero);
                    txtDisplayOrder.Focus();
                    return false;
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
        private bool frmStageView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entMasterValue = new CRMMasterValue();
                    entSupportStageDisplayOrder = new SupportStageDisplayOrder();
                }
                #region MasterValue
                entMasterValue.ContextID = iContextID;
                entMasterValue.LocationID = GlobalFunctions.LoginLocationID;
                entMasterValue.LoginUserID = GlobalFunctions.LoginUserID;
                entMasterValue.Name = txtEnglishCaption.Text;
                entMasterValue.EnglishCaption = txtEnglishCaption.Text;
                entMasterValue.ArabicCaption = txtArabicCaption.Text;
                entMasterValue.FK_MasterTypeID = (int)ENCRMMasterType.SupportStage;
                if (NewRecord)
                {
                    dbCRM.CRMMasterValues.AddObject(entMasterValue);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entMasterValue, EntityState.Modified);
                }
                #endregion

                #region Stage Display Order
                entSupportStageDisplayOrder.FK_SupportStage = entMasterValue.id;
                entSupportStageDisplayOrder.DisplayOrder = Convert.ToByte(txtDisplayOrder.Value);
                if (NewRecord)
                {
                    dbCRM.SupportStageDisplayOrders.AddObject(entSupportStageDisplayOrder);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entSupportStageDisplayOrder, EntityState.Modified);
                }
                #endregion

                dbCRM.SaveChanges();
                if (FromOtherForm)
                {
                    CurrentID = entMasterValue.id;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmStageView_atAfterSave(object source)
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
        private void frmStageView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mValue = dbCRM.CRMMasterValues.Where(x=>x.FK_MasterTypeID == (int)ENCRMMasterType.SupportStage).Select(x => new { id = x.id, Name = x.Name, EnglishCaption = x.EnglishCaption, ArabicCaption = x.ArabicCaption }).OrderByDescending(x => x.id);
                e.SearchEntityList = mValue;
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
                dbCRM = atContext3.CreateContext();
                entMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == ID).SingleOrDefault();
                if (entMasterValue != null)
                {
                    entSupportStageDisplayOrder = dbCRM.SupportStageDisplayOrders.Where(x => x.FK_SupportStage == entMasterValue.id).SingleOrDefault();

                    txtName.Text = entMasterValue.Name;
                    txtEnglishCaption.Text = entMasterValue.EnglishCaption;
                    txtArabicCaption.Text = entMasterValue.ArabicCaption;
                    txtDisplayOrder.Value = entSupportStageDisplayOrder.DisplayOrder;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool frmStageView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mValue = new { id = 0, Name = "", EnglishCaption = "", ArabicCaption = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(mValue).id);
                }
                else
                {
                    txtName.Focus();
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
        private void frmStageView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmStageView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                dbCRM.DeleteObject(entMasterValue);
                dbCRM.DeleteObject(entSupportStageDisplayOrder);
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmStageView_atAfterDelete(object source)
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
