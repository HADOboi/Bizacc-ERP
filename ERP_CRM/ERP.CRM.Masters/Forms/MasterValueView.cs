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
    public partial class MasterValueView : SearchFormBase2
    {
        #region Constructor
        public MasterValueView()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            iContextID = 36;
        }
        public MasterValueView(int _MasterType)
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
            iContextID = 36;
            MasterType = _MasterType;
            txtName.Focus();
        }
        #endregion

        #region Public Properties
        public int CurrentID { get; set; }
        #endregion

        #region Private Variables
        CRMMasterValue entMasterValue;
        List<CRMMasterValue> entMasterValues;
        List<CRMMasterType> entMasterTypes;
        atACCContextEntities3 dbCRM;
        CommonLibClasses objLib;
        ANIHelper aniHelper;
        ToolTip tooltip;
        int MasterType;
        #endregion

        #region Populate Events
        private void PopulateMasterValue()
        {
            try
            {
                if (MasterType != null && MasterType != 0)
                {
                    entMasterValues = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == MasterType).ToList();
                }
                else
                {
                    entMasterValues = dbCRM.CRMMasterValues.ToList();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateMasterTypes()
        {
            entMasterTypes = dbCRM.CRMMasterTypes.ToList();
            objLib.fnFillCombo(ref cmbMasterType, entMasterTypes, "Description", "id");
            if (MasterType != null && MasterType != 0)
            {
                cmbMasterType.SelectedValue = MasterType;
                cmbMasterType.Enabled = false;
            }
        }
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtEnglishCaption, MessageKeys.MsgEnterName);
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
                entMasterValue = new CRMMasterValue();
                entMasterValues = new List<CRMMasterValue>();
                txtEnglishCaption.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            txtEnglishCaption.Text = txtName.Text;
        }
        private void txtArabicCaption_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
        #endregion

        #region Framework Events
        private void MasterValueView_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                aniHelper = new ANIHelper();
                objLib = new CommonLibClasses();
                entMasterValue = new CRMMasterValue();
                SettingsButton.Visible = ShareButton.Visible = false;
                PrintButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                DeleteButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void MasterValueView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateMasterValue();
                PopulateMasterTypes();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void MasterValueView_atNewClick(object source)
        {
            try
            {
                entMasterValue = new CRMMasterValue();
                dbCRM = atContext3.CreateContext();
                txtName.Focus();
                FnClearAll();
                ShowToolTip();
                PopulateMasterValue();
                PopulateMasterTypes();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool MasterValueView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtEnglishCaption, MessageKeys.MsgNameMustBeEntered);
                    txtEnglishCaption.Focus();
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
        private bool MasterValueView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entMasterValue = new CRMMasterValue();
                }
                entMasterValue.ContextID = iContextID;
                entMasterValue.LocationID = GlobalFunctions.LoginLocationID;
                entMasterValue.LoginUserID = GlobalFunctions.LoginUserID;
                entMasterValue.Name = txtEnglishCaption.Text;
                entMasterValue.EnglishCaption = txtEnglishCaption.Text;
                entMasterValue.ArabicCaption = txtArabicCaption.Text;
                entMasterValue.FK_MasterTypeID = cmbMasterType.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    dbCRM.CRMMasterValues.AddObject(entMasterValue);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entMasterValue, EntityState.Modified);
                }
                dbCRM.SaveChanges();
                CurrentID = entMasterValue.id;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool MasterValueView_atAfterSave(object source)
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
        private void MasterValueView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mValue = entMasterValues.Select(x => new { id = x.id, Name = x.Name, EnglishCaption = x.EnglishCaption,ArabicCaption = x.ArabicCaption }).OrderByDescending(x => x.id);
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
                    txtName.Text = entMasterValue.Name;
                    txtEnglishCaption.Text = entMasterValue.EnglishCaption;
                    txtArabicCaption.Text = entMasterValue.ArabicCaption;
                    cmbMasterType.SelectedValue = entMasterValue.FK_MasterTypeID.ToString().ToInt32();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool MasterValueView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
             try
             {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mValue = new { id = 0, Name = "", EnglishCaption = "", ArabicCaption  = ""};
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
        private void MasterValueView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                cmbMasterType.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool MasterValueView_atDelete(object source, DeleteClickEventArgs e)
        {
            return default(bool);
        }
        #endregion
    }
}
