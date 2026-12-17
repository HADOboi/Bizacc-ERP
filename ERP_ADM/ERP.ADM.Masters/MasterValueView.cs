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
    public partial class MasterValueView : SearchFormBase2
    {
        #region Constructor
        public MasterValueView()
        {
            InitializeComponent();
            iContextID = 36;
        }
        public MasterValueView(int masterTypeID):this()
        {
            _MasterTypeID = masterTypeID;
        }
        #endregion

        #region Private Variables
        MasterValue m_MasterValue;
        List<MasterValue> m_MasterValues;
        List<MasterType> m_MasterTypes;
        atACCContextEntities db;
        ToolTip tooltip;
        int _MasterTypeID;
        #endregion
        #region Public Prperties
        public List<MasterValue> MasterValues 
        { 
            get { return db.MasterValues
                    .Where(x => _MasterTypeID == 0 || _MasterTypeID == x.FK_MasterTypeID)
                    .ToList(); } 
        }
        #endregion
        #region Populate Events
        public void PopulateMasterValues()
        {
            try
            {
                m_MasterValues = db.MasterValues.ToList();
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterMasterValue);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(CbMasterType, MessageKeys.MsgChooseMasterType);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtDescription.Text = txtName.Text;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CbMasterType_KeyDown(object sender, KeyEventArgs e)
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
        private void MasterValueView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_MasterValue = new MasterValue();
                m_MasterTypes = db.MasterTypes.OrderBy(x=>x.Name).ToList();
                CommonLibClasses objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref CbMasterType, m_MasterTypes, "Name", "id");
                //if (_MasterTypeID > 0)
                //{
                //    CbMasterType.Visible = lblMasterType.Visible = false;
                //}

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
        private void MasterValueView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateMasterValues();
                if (_MasterTypeID > 0)
                {
                    CbMasterType.SelectedValue = _MasterTypeID;
                    CbMasterType.Visible = lblMasterType.Visible = false;
                    Text = db.MasterTypes.Where(x => x.id == _MasterTypeID).SingleOrDefault()?.Description;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void MasterValueView_atNewClick(object source)
        {
            try
            {
                m_MasterValue = new MasterValue();
                db = atContext.CreateContext();
                txtName.Focus();
                PopulateMasterValues();
                if (_MasterTypeID > 0) CbMasterType.SelectedValue = _MasterTypeID;
                txtName.Enabled = txtDescription.Enabled = CbMasterType.Enabled = true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool MasterValueView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered.GetMsg()); txtName.Focus(); return false; }
                if (CbMasterType.Text.Trim() == "") { errProvider.SetError(CbMasterType, MessageKeys.MsgMasterTypeMustBeSelected.GetMsg()); CbMasterType.Focus(); return false; }
                //if (NewRecord==false && m_MasterValue.isUserDefined == false)
                //{
                //    errProvider.SetError(txtName, MessageKeys.MsgCouldNotEditBuiltInMasterValue);
                //    return false;
                //}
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
                    m_MasterValue = new MasterValue();
                    m_MasterValue.isUserDefined = true;
                }
                m_MasterValue.ContextID = iContextID;
                m_MasterValue.LocationID = GlobalFunctions.LoginLocationID;
                m_MasterValue.LoginUserID = GlobalFunctions.LoginUserID;
                m_MasterValue.Name = txtName.Text;
                m_MasterValue.Description = txtDescription.Text;
                m_MasterValue.FK_MasterTypeID = Convert.ToInt32(CbMasterType.SelectedValue.ToString());
                m_MasterValue.Value = txtValue.Text;
                if (NewRecord)
                {
                    db.MasterValues.AddObject(m_MasterValue);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_MasterValue, EntityState.Modified);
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
                var mValue = m_MasterValues
                    .Where(x=> _MasterTypeID == 0 || x.FK_MasterTypeID == _MasterTypeID)
                    .Select(x => new { id = x.id, Name = x.Name, Description = x.Description, MasterType = x.MasterType.Name }).OrderByDescending(x => x.id);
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
                db = atContext.CreateContext();
                m_MasterValue = db.MasterValues.Where(x => x.id == ID).SingleOrDefault();
                if (m_MasterValue != null)
                {
                    txtName.Text = m_MasterValue.Name;
                    txtDescription.Text = m_MasterValue.Description;
                    CbMasterType.SelectedValue = m_MasterValue.FK_MasterTypeID.ToString().ToInt32();
                    txtValue.Text = m_MasterValue.Value;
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
                    var mValue = new { id = 0, Name = "", Description = "", MasterType = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(mValue).id);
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
                txtName.Enabled = txtDescription.Enabled = CbMasterType.Enabled = m_MasterValue.isUserDefined ?? false;
                if(txtName.Enabled)
                    txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool MasterValueView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (NewRecord==false && m_MasterValue.isUserDefined == false)
                {
                    errProvider.SetError(txtName,MessageKeys.MsgCouldNotDeleteBuiltInMasterValue);
                    return false;
                }
                db.DeleteObject(m_MasterValue);
                db.SaveChanges();
                PopulateMasterValues();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void MasterValueView_atAfterDelete(object source)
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

        private void CbMasterType_SelectedValueChanged(object sender, EventArgs e)
        {
            int iType = CbMasterType.SelectedValue.ToInt32();
            if (GlobalFunctions.blnCardCommision && iType ==(int)ENMasterTypeT4.CardTypes)
            {
                lblValue.Text = "Comm.";
                lblValue.Visible = txtValue.Visible = true;
            }
            else
            {
                lblValue.Visible = txtValue.Visible = false;
            }
        }
    }
}
