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
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.ProductionORM;

namespace atACC.Production.Masters
{
    public partial class MachineView : SearchFormBase2
    {
        #region Constructor
        public MachineView()
        {
            InitializeComponent();
            iContextID = (int)EnContextID.PRD_MachineView;
        }
        #endregion

        #region Public Properties
        public int CurrentID { get; set; }
        #endregion

        #region Private Variable
        ProductionMachine m_Machine;
        List<ProductionMachine> m_MachineList;
        ANIHelper2 aniHelper;
        atACCContextEntities2 db;
        ToolTip tooltip;
        #endregion

        #region Populate Events
        private void PopulateMachine()
        {
            try
            {
                m_MachineList = db.ProductionMachines.ToList();                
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
                m_Machine = new ProductionMachine();
                m_MachineList = new List<ProductionMachine>();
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
                ProductionMachine SD = db.ProductionMachines.Where(x => x.Name == txtName.Text.Trim())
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
        private void MachineView_atInitialise()
        {
            try
            {
                db = atContext2.CreateContext();
                aniHelper = new ANIHelper2();
                m_Machine = new ProductionMachine();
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
        private void MachineView_atAfterInitialise()
        {
            try
            {
                FnClearAll();
                ShowToolTip();
                PopulateMachine();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void MachineView_atNewClick(object source)
        {
            try
            {
                db = atContext2.CreateContext();
                FnClearAll();
                ShowToolTip();
                PopulateMachine();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
            }
        }
        private bool MachineView_atValidate(object source)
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
        private bool MachineView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_Machine = new ProductionMachine();
                }
                m_Machine.ContextID = iContextID;
                m_Machine.LocationID = GlobalFunctions.LoginLocationID;
                m_Machine.LoginUserID = GlobalFunctions.LoginUserID;
                m_Machine.Name = txtName.Text.ToString();
                m_Machine.Status = rbtActive.Checked;
                if (NewRecord)
                {
                    db.ProductionMachines.AddObject(m_Machine);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_Machine, EntityState.Modified);
                }
                db.SaveChanges();
                CurrentID = m_Machine.id;
                this.DialogResult = DialogResult.OK;
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities2();
                if (updEx.InnerException.Message.Contains("UC_ProductionMachineName"))
                {
                    atMessageBox.Show(MessageKeys.MsgAnotherMachine +" (" + txtName.Text + ") "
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
        private bool MachineView_atAfterSave(object source)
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
        private void MachineView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = m_MachineList.Select(x => new { x.id, Name = x.Name }).OrderByDescending(x => x.id);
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
                m_Machine = db.ProductionMachines.Where(x => x.id == id).SingleOrDefault();
                if (m_Machine != null)
                {
                    txtName.Text = m_Machine.Name.ToString();
                    rbtActive.Checked = m_Machine.Status.toBool();
                    rbtInactive.Checked = !m_Machine.Status.toBool();
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private bool MachineView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vMac = new { id = 0, Name = string.Empty };
                    ReLoadData(e.GetSelectedEntity().Cast(vMac).id);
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
        private bool MachineView_atEditClick(object source, EditClickEventArgs e)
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
        private void MachineView_atAfterEditClick(object source, EditClickEventArgs e)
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
        private bool MachineView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {

                db.ProductionMachines.DeleteObject(m_Machine);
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
        private void MachineView_atAfterDelete(object source)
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
