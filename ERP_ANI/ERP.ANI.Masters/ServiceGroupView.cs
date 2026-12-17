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
namespace atACC.ANI.Masters
{
    public partial class ServiceGroupView : SearchFormBase2
    {
        #region constructor
		public ServiceGroupView(bool blnFromOtherWindow)
			: this()
		{
			this.IsFromOtherWindow = blnFromOtherWindow;
		}
	
        public ServiceGroupView()
        {
            InitializeComponent();
            iContextID = 1165;
        }
        #endregion

        #region Private Variables
        ServiceGroup m_ServiceGroup;
        List<ServiceGroup> m_ServiceGroups;
        atACCContextEntities db;
        CommonLibClasses objLib;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void PopulateServiceGroup()
        {
            try
            {
                m_ServiceGroups = db.ServiceGroups
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .OrderBy(x => x.ServiceName).ToList();
                objLib = new CommonLibClasses();
                objLib.fnFillCombo(ref cbServiceGroup, m_ServiceGroups, "ServiceName", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        private void cbServiceGroup_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if(e.Shift == false && e.KeyCode == Keys.Return)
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
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterServiceGroupName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(cbServiceGroup, MessageKeys.MsgChooseGroupUnder);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void ServiceGroupView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ServiceGroupView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                PopulateServiceGroup();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void ServiceGroupView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_ServiceGroup = new ServiceGroup();
                txtName.Focus();
                PopulateServiceGroup();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ServiceGroupView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (cbServiceGroup.Text.Trim() == "") { errProvider.SetError(cbServiceGroup, MessageKeys.MsgProductGroupMustBeSelected); cbServiceGroup.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ServiceGroupView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_ServiceGroup = new ServiceGroup();
                }
                m_ServiceGroup.ContextID = iContextID;
                m_ServiceGroup.LocationID = GlobalFunctions.LoginLocationID;
                m_ServiceGroup.LoginUserID = GlobalFunctions.LoginUserID;
                m_ServiceGroup.ServiceName = txtName.Text;
                m_ServiceGroup.Description = txtDescription.Text;
                m_ServiceGroup.FK_Under = cbServiceGroup.SelectedValue.ToString().ToInt32();
                if (NewRecord)
                {
                    db.ServiceGroups.AddObject(m_ServiceGroup);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_ServiceGroup, EntityState.Modified);
                }
                db.SaveChanges();
				if(this.IsFromOtherWindow)
				{
					this.Tag = m_ServiceGroup.id;
					this.DialogResult = System.Windows.Forms.DialogResult.OK;
				}
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ServiceGroupName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgServiceGroup + " (" + txtName.Text + ") "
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
        private bool ServiceGroupView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
                return false;
            }
        }
        private void ServiceGroupView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vServiceGroup = from g1 in m_ServiceGroups
                                    join g2 in m_ServiceGroups on g1.FK_Under equals g2.id
                                    select new { id = g1.id, ServiceName = g1.ServiceName, Description = g1.Description, Under = g2.ServiceName };
                e.SearchEntityList = vServiceGroup.OrderByDescending(x => x.id);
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
                m_ServiceGroup = db.ServiceGroups.Where(x => x.id == ID).SingleOrDefault();
                if (m_ServiceGroup != null)
                {
                    txtName.Text = m_ServiceGroup.ServiceName;
                    txtDescription.Text = m_ServiceGroup.Description;
                    cbServiceGroup.SelectedValue = m_ServiceGroup.FK_Under.ToString().ToInt32();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ServiceGroupView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vServiceGroup = new { id = 0, ServiceName = "", Description = "", Under = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vServiceGroup).id);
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
        private void ServiceGroupView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool ServiceGroupView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_ServiceGroup);
                db.SaveChanges();
                PopulateServiceGroup();
                return true;
            }
            catch (Exception ex)
            {
				ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.Delete);
				return false;
            }
        }
        private void ServiceGroupView_atAfterDelete(object source)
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
