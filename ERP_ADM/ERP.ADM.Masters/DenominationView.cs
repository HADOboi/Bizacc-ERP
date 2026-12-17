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
namespace atACC.ADM.Masters
{
    public partial class DenominationView : SearchFormBase2
    {
        #region Constructor
        public DenominationView(bool _blnFromOtherWindow)
        {
            InitializeComponent();
            db = atContext.CreateContext();
            blnFromOtherWindow = _blnFromOtherWindow;
        }
        public DenominationView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        #endregion

        #region Private Variable
        Denomination entDenomination;
        List<Denomination> entDenominations;
        atACCContextEntities db;
        bool blnFromOtherWindow;
        ToolTip tooltip;
        #endregion

        #region Public Properties
        public Denomination SelectedDenomination { get; set; }
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterName);
                tooltip.SetToolTip(txtValue, MessageKeys.MsgEnterValue);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void LoadSettings()
        {
            try
            {
                string m_NumberFormat;
                m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                txtValue.Format = m_NumberFormat;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Events
        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift == false && e.KeyCode == Keys.Return)
            {
                e.Handled = true;
                SaveClick();
            }
        }
        #endregion

        #region Framework Events
        private void DenominationView_atInitialise()
        {
            try
            {
                entDenomination = new Denomination();
                entDenominations = db.Denominations.ToList();
                PrintButton.Visible = false;
                SettingsButton.Visible = false;
                ShareButton.Visible = false;
                MinimizeButton.Visible = false;
                MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void DenominationView_atAfterInitialise()
        {
            try
            {
                txtName.Focus();
                ShowToolTip();
                LoadSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void DenominationView_atNewClick(object source)
        {
            try
            {
                entDenomination = new Denomination();
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool DenominationView_atValidate(object source)
        {
            try
            {
                if (txtName.Text.Trim() == "") 
                { 
                    errProvider.SetError(txtName, MessageKeys.MsgDenominationNameMustBeEntered);
                    txtName.Focus(); 
                    return false;
                }
                if (txtValue.Value <= 0) { errProvider.SetError(txtName, MessageKeys.MsgDenominationValueMustBeEntered); txtValue.Focus(); return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool DenominationView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    entDenomination = new Denomination();
                }
                entDenomination.Name = txtName.Text;
                entDenomination.Value = txtValue.Value;
                if (NewRecord)
                {
                    db.Denominations.AddObject(entDenomination);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entDenomination, EntityState.Modified);
                }
                db.SaveChanges();
                txtName.Focus();
                if (blnFromOtherWindow)
                {
                    SelectedDenomination = entDenomination;
                    this.DialogResult = DialogResult.OK;
                }
                entDenominations = db.Denominations.ToList();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains(" "))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgDenomination + " (" + txtName.Text + ") "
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
        private void DenominationView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                try
                {
                    var vRange = entDenominations.Select(x => new { id = x.id, Name = x.Name });
                    e.SearchEntityList = vRange;
                }
                catch (Exception ex)
                {
                    ExceptionManager.Publish(ex);
                    atMessageBox.Show(ex, ENOperation.BeforeSearch);
                    return;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool DenominationView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vRange = new { id = 0, Name = "" };
                    int iPeriodID = e.GetSelectedEntity().Cast(vRange).id;
                    db = atContext.CreateContext();
                    entDenomination = db.Denominations.Where(x => x.id == iPeriodID).SingleOrDefault();
                    if (entDenomination != null)
                    {
                        txtName.Text = entDenomination.Name;
                        txtValue.Value = entDenomination.Value.ToDecimal();
                    }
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
        private void DenominationView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtName.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
                return;
            }
        }
        private bool DenominationView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(entDenomination);
                db.SaveChanges();
                entDenominations = db.Denominations.ToList();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void DenominationView_atAfterDelete(object source)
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
