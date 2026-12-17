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
using System.Data.Objects;

namespace atACC.Payroll
{
    public partial class DesignationView : SearchFormBase2
    {
        #region constructor
        public DesignationView()
        {
            InitializeComponent();
            iContextID = Convert.ToInt32(EnContextID.PRS_DepartmentView);
        }
        #endregion

        #region Private Variables
        Designation m_Designation;
        List<Designation> m_Designations;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateDesignation()
        {
            try
            {
                m_Designations = db.Designations.ToList();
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
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Designation, 0, 0, txtCode.Text);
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
                Designation designation = db.Designations.Where(x => x.Code == txtCode.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (designation != null && txtCode.IsTextChanged())
                {
                    ReLoadData(designation.id);
                    onPopulate();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtName_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (!e.Shift && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void DesignationView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                CommonLibClasses objLib = new CommonLibClasses();
                m_Designation = new Designation();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void DepartmentView_atAfterInitialise()
        {
            try
            {
                ShowToolTip();
                PopulateDesignation();
                txtCode.Select();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterInitialisation);
            }
        }
        private void DesignationView_atNewClick(object source)
        {
            try
            {
                m_Designation = new Designation();
                db = atContext.CreateContext();
                txtCode.Focus();
                ShowToolTip();
                PopulateDesignation();
                GetSeqNo();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileNewButtonClicked);
                return;
            }
        }
        private bool DesignationView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == string.Empty) 
                { 
                    errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); 
                    txtCode.Focus(); 
                    return false; 
                }
                if (txtName.Text.Trim() == string.Empty) 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); 
                    txtName.Focus(); 
                    return false; 
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool DesignationView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Designation = new Designation();
                }
                m_Designation.ContextID = iContextID;
                m_Designation.LocationID = GlobalFunctions.LoginLocationID;
                m_Designation.LoginUserID = GlobalFunctions.LoginUserID;
                m_Designation.Code = txtCode.Text;
                m_Designation.Name = txtName.Text;
                if (NewRecord)
                {
                    db.Designations.AddObject(m_Designation);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Designation, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_DesignationCode"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + " "+MessageKeys.MsgDesignation + " (" + txtCode.Text + ") "
                            + MessageKeys.MsgWithSameCodeAlreadyExistsPleaseEnterDifferentCode);
                        txtCode.Focus();
                        return false;
                    }
                    else if (updEx.InnerException.Message.Contains("UC_DesignationName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + " "+MessageKeys.MsgDesignation + " (" + txtName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtCode.Focus();
                        return false;
                    }
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;
            }
        }
        private bool DesignationView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateDesignation();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void DesignationView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vDesignation = m_Designations.Select(x => new { id = x.id, Code = x.Code, Name = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vDesignation;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredBeforeSearching);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                db = atContext.CreateContext();
                m_Designation = db.Designations.Where(x => x.id == ID).SingleOrDefault();
                if (m_Designation != null)
                {
                    txtCode.Text = m_Designation.Code;
                    txtName.Text = m_Designation.Name;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool DesignationView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vDesignation = new { id = 0, Code = string.Empty, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vDesignation).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }
        private void DesignationView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredAfterEdit);
            }
        }
        private bool DesignationView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.Designations.DeleteObject(m_Designation);
                db.SaveChanges();
                PopulateDesignation();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileDeleting);
                return false;
            }
        }
        private void DesignationView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterDeleting);
                return;
            }
        }
        #endregion
    }
}
