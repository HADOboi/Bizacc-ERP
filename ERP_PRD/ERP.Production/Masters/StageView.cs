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
using atACC.ProductionORM;

namespace atACC.Production.Masters
{
    public partial class StageView : SearchFormBase2
    {
        #region Constructor
        public StageView()
        {
            InitializeComponent();
        }
        #endregion

        #region Public Properties
        public int CurrentID { get; set; }
        #endregion

        #region Private Variable
        ProductionStage m_Stage;
        List<ProductionStage> m_StageList;
        ANIHelper2 aniHelper;
        atACCContextEntities2 db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void PopulateStage()
        {
            try
            {
                m_StageList = db.ProductionStages.ToList();                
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
        private void FnClearAll()
        {
            try
            {
                m_Stage = new ProductionStage();
                m_StageList = new List<ProductionStage>();
                rbtActive.Checked = true;
                txtName.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtName_Validated(object sender, EventArgs e)
        {
            try
            {
                ProductionStage SD = db.ProductionStages.Where(x => x.Name == txtName.Text.Trim())
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .SingleOrDefault();
                if (SD != null && txtName.IsTextChanged())
                {
                    ReLoadData(SD.id);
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
        private void StageView_atInitialise()
        {
            try
            {
                db = atContext2.CreateContext();
                aniHelper = new ANIHelper2();
                m_Stage = new ProductionStage();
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
        private void StageView_atAfterInitialise()
        {
            try
            {
                FnClearAll();
                ShowToolTip();
                PopulateStage();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void StageView_atNewClick(object source)
        {
            try
            {
                db = atContext2.CreateContext();
                FnClearAll();
                ShowToolTip();
                PopulateStage();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool StageView_atValidate(object source)
        {
            try
            {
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
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool StageView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Stage = new ProductionStage();
                }
                m_Stage.ContextID = iContextID;
                m_Stage.LocationID = GlobalFunctions.LoginLocationID;
                m_Stage.LoginUserID = GlobalFunctions.LoginUserID;
                m_Stage.Name = txtName.Text.ToString();
                m_Stage.Status = rbtActive.Checked;
                if (NewRecord)
                {
                    db.ProductionStages.AddObject(m_Stage);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Stage, System.Data.EntityState.Modified);
                }
                db.SaveChanges();
                CurrentID = m_Stage.id;
                this.DialogResult = DialogResult.OK;
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities2();
                if (updEx.InnerException.Message.Contains("UC_ProductionStageName"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnotherStage + " (" + txtName.Text + ") "
                        + MessageKeys.MsgWithSameNameAlreadyExistsPleaseEnterDifferentName);
                    txtName.Focus();
                    return false;
                }
                ExceptionManager.Publish(updEx);
                atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool StageView_atAfterSave(object source)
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
        private void StageView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_StageList.Select(x => new { x.id, Name = x.Name }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int id)
        {
            try
            {
                db = atContext2.CreateContext();
                m_Stage = db.ProductionStages.Where(x => x.id == id).SingleOrDefault();
                if (m_Stage != null)
                {
                    txtName.Text = m_Stage.Name.ToString();
                    rbtActive.Checked = m_Stage.Status.toBool();
                    rbtInactive.Checked = !rbtActive.Checked;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool StageView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vStage = new { id = 0, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vStage).id);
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
        private bool StageView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void StageView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool StageView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {

                db.ProductionStages.DeleteObject(m_Stage);
                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void StageView_atAfterDelete(object source)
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
