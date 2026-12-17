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
    public partial class LoyaltyPointSettingView : SearchFormBase2
    {
        #region Private Variable
        LoyaltyPointSetting entPointSetting;
        List<LoyaltyPointSetting> entPointSettings;
        List<MasterValue> entValueTypes;
        List<PeriodRange> entPeriodRanges;
        atACCContextEntities db;
        string sNumberFormat;
        ToolTip tooltip;
        #endregion

        #region Constructor
        public LoyaltyPointSettingView()
        {
            InitializeComponent();
        }
        #endregion

        #region Populate Events
        private void ShowToolTip()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbPeriod, MessageKeys.MsgSelect+" "+MessageKeys.MsgPeriod);
                tooltip.SetToolTip(chkRange, MessageKeys.MsgEnable+" "+MessageKeys.MsgIsRangeApplicable);
                tooltip.SetToolTip(txtStartPoint, MessageKeys.MsgSpecifyRangeFrom);
                tooltip.SetToolTip(txtEndPoint, MessageKeys.MsgSpecifyRangeTo);
                tooltip.SetToolTip(cmbValueType, MessageKeys.MsgValueType+" "+MessageKeys.MsgValueType);
                tooltip.SetToolTip(txtValue, MessageKeys.MsgEnterValue);
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Control Events
        private void txtValue_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void chkRange_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                txtEndPoint.Enabled = chkRange.Checked;
                if (!chkRange.Checked)
                {
                    txtEndPoint.Value = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Framework Events
        private void LoyaltyPointSettingView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                sNumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
                entPointSetting = new LoyaltyPointSetting();
                entPointSettings = db.LoyaltyPointSettings.OrderBy(x => x.id).ToList();
                entValueTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTValueType).OrderBy(x => x.Name).ToList();
                entPeriodRanges = db.PeriodRanges.OrderBy(x => x.StartDate).ToList();
                cmbValueType.DisplayMember = "Name";
                cmbValueType.ValueMember = "id";
                cmbValueType.DataSource = entValueTypes;

                cmbPeriod.DisplayMember = "Name";
                cmbPeriod.ValueMember = "id";
                cmbPeriod.DataSource = entPeriodRanges;
                txtStartPoint.Format = sNumberFormat;
                txtEndPoint.Format = sNumberFormat;
                txtValue.Format = sNumberFormat;
                SettingsButton.Visible = false;
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
                ShowToolTip();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void LoyaltyPointSettingView_atAfterInitialise()
        {
            try
            {
                txtEndPoint.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void LoyaltyPointSettingView_atNewClick(object source)
        {
            try
            {
                cmbPeriod.Focus();
                db = atContext.CreateContext();
                entPointSetting = new LoyaltyPointSetting();
                txtEndPoint.Enabled = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool LoyaltyPointSettingView_atValidate(object source)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entPointSetting = new LoyaltyPointSetting();
                }
                if (cmbPeriod.SelectedValue == null)
                {
                    errProvider.SetError(cmbPeriod, MessageKeys.MsgPeriodMustBeSelected); cmbPeriod.Focus(); return false;
                }
                if (txtStartPoint.Value == 0) { errProvider.SetError(txtStartPoint, MessageKeys.MsgStartPointMustBeEntered); txtStartPoint.Focus(); return false; }
                int iPeriodID = cmbPeriod.SelectedValue.ToInt32();
                if (chkRange.Checked)
                {
                    if (txtEndPoint.Value == 0) { errProvider.SetError(txtEndPoint, MessageKeys.MsgEndPointMustBeEntered); txtEndPoint.Focus(); return false; }
                    if (txtEndPoint.Value < txtStartPoint.Value)
                    {
                        errProvider.SetError(txtEndPoint, MessageKeys.MsgEndPointCanotBeLessthanStartPoint); txtEndPoint.Focus(); return false;
                    }
                    if (db.LoyaltyPointSettings.Where(x => x.StartPoint >= txtStartPoint.Value
                    && x.StartPoint <= txtEndPoint.Value && x.isRangeBased == true && x.FK_PeriodRangeID == iPeriodID
                    && x.id != entPointSetting.id
                    ).Any())
                    {
                        errProvider.SetError(txtStartPoint, MessageKeys.MsgInvalidStartPoint); txtStartPoint.Focus(); return false;
                    }
                    if (db.LoyaltyPointSettings.Where(x => x.EndPoint >= txtStartPoint.Value
                   && x.EndPoint <= txtEndPoint.Value && x.isRangeBased == true && x.FK_PeriodRangeID == iPeriodID
                   && x.id != entPointSetting.id
                   ).Any())
                    {
                        errProvider.SetError(txtEndPoint, MessageKeys.MsgInvalidEndPoint); txtEndPoint.Focus(); return false;
                    }
                }
                if (db.LoyaltyPointSettings.Where(x => x.isRangeBased == false 
                    && x.id != entPointSetting.id
                    && x.FK_PeriodRangeID == iPeriodID
                    && x.StartPoint == txtStartPoint.Value
                    ).Any())
                {
                    atMessageBox.Show(MessageKeys.MsgPointSettingsAlreadyExist);
                    return false;
                }

                if (txtValue.Value <= 0)
                {
                    errProvider.SetError(txtValue, MessageKeys.MsgValueCanotBeLessthanOrEqualToZero); txtValue.Focus(); return false;
                }
                if (cmbValueType.SelectedValue == null)
                {
                    errProvider.SetError(cmbValueType, MessageKeys.MsgValueTypeMustBeSelected); cmbValueType.Focus(); return false;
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
        private bool LoyaltyPointSettingView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entPointSetting = new LoyaltyPointSetting();
                }
                entPointSetting.ContextID = (int)EnContextID.ADM_LoyaltyPointSettingView;
                entPointSetting.LocationID = GlobalFunctions.LoginLocationID;
                entPointSetting.LoginUserID = GlobalFunctions.LoginUserID;
                entPointSetting.isRangeBased = chkRange.Checked;
                entPointSetting.StartPoint = (int)txtStartPoint.Value;
                entPointSetting.EndPoint = (int)txtEndPoint.Value;
                entPointSetting.Value = txtValue.Value;
                entPointSetting.FK_MVValueType = cmbValueType.SelectedValue.ToInt32();
                entPointSetting.FK_PeriodRangeID = cmbPeriod.SelectedValue.ToInt32();
                if (NewRecord)
                {
                    db.LoyaltyPointSettings.AddObject(entPointSetting);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPointSetting, EntityState.Modified);
                }
                db.SaveChanges();
                chkRange.Focus();
                entPointSettings = db.LoyaltyPointSettings.OrderBy(x => x.id).ToList();
                txtEndPoint.Enabled = false;
                return true;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool LoyaltyPointSettingView_atAfterSave(object source)
        {
            return default(bool);
        }
        private void LoyaltyPointSettingView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                try
                {
                    List<LoyaltyPointSettingClass> vPoint = entPointSettings.Select(x => new LoyaltyPointSettingClass { Id = x.id, StartPoint = x.StartPoint, EndPoint = x.EndPoint, Value = x.Value }).OrderByDescending(x => x.Id).ToList();
                    e.SearchEntityList = vPoint;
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
        private bool LoyaltyPointSettingView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    int iPointID = ((LoyaltyPointSettingClass)e.GetSelectedEntity()).Id;
                    db = atContext.CreateContext();
                    entPointSetting = db.LoyaltyPointSettings.Where(x => x.id == iPointID).SingleOrDefault();
                    if (entPointSetting != null)
                    {
                        txtStartPoint.Value = entPointSetting.StartPoint.toInt32();
                        txtEndPoint.Value = entPointSetting.EndPoint.toInt32();
                        txtValue.Value = entPointSetting.Value.ToDecimal();
                        chkRange.Checked = entPointSetting.isRangeBased.toBool();
                        cmbValueType.SelectedValue = entPointSetting.FK_MVValueType;
                        cmbPeriod.SelectedValue = entPointSetting.FK_PeriodRangeID;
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
        private void LoyaltyPointSettingView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                txtEndPoint.Enabled = chkRange.Checked;
                if (!chkRange.Checked)
                {
                    txtEndPoint.Value = 0;
                }
                cmbPeriod.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool LoyaltyPointSettingView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(entPointSetting);
                db.SaveChanges();
                entPointSettings = db.LoyaltyPointSettings.OrderBy(x => x.id).ToList();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void LoyaltyPointSettingView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
				atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion
    }
}
