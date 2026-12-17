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
    public partial class MultiRateView : SearchFormBase2
    {
        #region Constructor
        public MultiRateView()
        {
            InitializeComponent();
            iContextID = 50;
        }
        #endregion

        #region Private Variable
        MultiRate m_MultiRate;
        List<MultiRate> m_MultiRates;
        atACCContextEntities db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        public void PopulateMultiRate()
        {
            try
            {
                m_MultiRates = db.MultiRates.ToList();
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
                tooltip.SetToolTip(txtRateName, MessageKeys.MsgEnterMultiRateName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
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

        #region Framework Events
        private void MultiRateView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_MultiRate = new MultiRate();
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
        private void MultiRateView_atAfterInitialise()
        {
            try
            {
                PopulateMultiRate();
                ShowToolTip();
                txtRateName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void MultiRateView_atNewClick(object source)
        {
            try
            {
                m_MultiRate = new MultiRate();
                db = atContext.CreateContext();
                txtRateName.Focus();
                ShowToolTip();
                PopulateMultiRate();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool MultiRateView_atValidate(object source)
        {
            try
            {
                if (txtRateName.Text.Trim() == "") { errProvider.SetError(txtRateName, MessageKeys.MsgEnterMultiRateName); txtRateName.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool MultiRateView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_MultiRate = new MultiRate();
                }
                m_MultiRate.ContextID = iContextID;
                m_MultiRate.LocationID = GlobalFunctions.LoginLocationID;
                m_MultiRate.LoginUserID = GlobalFunctions.LoginUserID;
                m_MultiRate.RateName = txtRateName.Text;
                m_MultiRate.Description = txtDescription.Text;
                if (NewRecord)
                {
                    db.MultiRates.AddObject(m_MultiRate);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_MultiRate, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_MultiRateName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgMultiRate + " (" + txtRateName.Text + ") "
                            + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                        txtRateName.Focus();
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
        private bool MultiRateView_atAfterSave(object source)
        {
            try
            {
                NewClick();
                PopulateMultiRate();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void MultiRateView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vMultiRate = m_MultiRates.Select(x => new { id = x.id, RateName = x.RateName, Description = x.Description }).OrderByDescending(x => x.id);
                e.SearchEntityList = vMultiRate;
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
                m_MultiRate = db.MultiRates.Where(x => x.id == ID).SingleOrDefault();
                if (m_MultiRate != null)
                {
                    txtRateName.Text = m_MultiRate.RateName;
                    txtDescription.Text = m_MultiRate.Description;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool MultiRateView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vMultiRate = new { id = 0, RateName = "", Description = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vMultiRate).id);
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
        private void MultiRateView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtRateName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool MultiRateView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.MultiRates.DeleteObject(m_MultiRate);
                db.SaveChanges();
                PopulateMultiRate();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void MultiRateView_atAfterDelete(object source)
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
