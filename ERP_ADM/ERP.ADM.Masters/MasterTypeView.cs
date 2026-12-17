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
    public partial class MasterTypeView : SearchFormBase2
    {
        #region Constructor
        public MasterTypeView()
        {
            InitializeComponent();
            iContextID = 35;
        }
        #endregion

        #region Private Variables
        MasterType m_MasterType;
        List<MasterType> m_MasterTypes;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion

        #region Populate Method
        public void PopulateMasterTypes()
        {
            try
            {
                m_MasterTypes = db.MasterTypes.ToList();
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterMasterType.GetMsg());
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription.GetMsg());
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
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

        #region FrameWork Events
        private void MasterTypeView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_MasterType = new MasterType();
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
        private void MasterTypeView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateMasterTypes();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void MasterTypeView_atNewClick(object source)
        {
            try
            {
                m_MasterType = new MasterType();
                db = atContext.CreateContext();
                txtName.Focus();
                PopulateMasterTypes();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private bool MasterTypeView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered.GetMsg()); txtName.Focus(); return false; }
                if (NewRecord==false && m_MasterType.isUserDefined == false)
                {
                    errProvider.SetError(txtName,MessageKeys.MsgCouldNotEditBuiltInMasterType);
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
        private bool MasterTypeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_MasterType = new MasterType();
                }
                m_MasterType.ContextID = 35;
                m_MasterType.LocationID = GlobalFunctions.LoginLocationID;
                m_MasterType.LoginUserID = GlobalFunctions.LoginUserID;
                m_MasterType.isUserDefined = true;
                m_MasterType.Name = txtName.Text;
                m_MasterType.Description = txtDescription.Text;
                if (NewRecord)
                {
                    db.MasterTypes.AddObject(m_MasterType);
                }
                if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_MasterType, EntityState.Modified);
                }
                db.SaveChanges();
                PopulateMasterTypes();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_MasterTypeName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgMasterType + " (" + txtName.Text + ") "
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
        private void MasterTypeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var mtype = m_MasterTypes.Select(x => new { id = x.id, Name = x.Name, Description = x.Description }).OrderByDescending(x => x.id);
                e.SearchEntityList = mtype;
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
            db = atContext.CreateContext();
            m_MasterType = db.MasterTypes.Where(x => x.id == ID).SingleOrDefault();
            if (m_MasterType != null)
            {
                txtName.Text = m_MasterType.Name;
                txtDescription.Text = m_MasterType.Description;
            }
        }
        private bool MasterTypeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mtype = new { id = 0, Name = "", Description = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(mtype).id);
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
        private void MasterTypeView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool MasterTypeView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (NewRecord == false && m_MasterType.isUserDefined == false)
                {
                    errProvider.SetError(txtName, MessageKeys.MsgCouldNotDeleteBuiltInMasterType);
                    return false;
                }
                
                db.DeleteObject(m_MasterType);
                db.SaveChanges();
                PopulateMasterTypes();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void MasterTypeView_atAfterDelete(object source)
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
