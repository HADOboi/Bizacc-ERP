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
    public partial class ManufaturerView : SearchFormBase2
    {
        #region Constructor
        const int SPACER = 3;
        public ManufaturerView()
        {
            InitializeComponent();
            iContextID = 49;
        }
        #endregion

        #region Private Variable
        Manufacturer m_Manufaturer;
        List<Manufacturer> m_Manufatures;
        atACCContextEntities db;
        ToolTip tooltip;
        bool onLoad = true;
        #endregion

        #region Populate Events
        private void GetSeqNo()
        {
            try
            {
                txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.Manufacturer, 0, 0,txtCode.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateManufacturer()
        {
            try
            {
                m_Manufatures = db.Manufacturers
                    .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCountry()
        {
            try
            {
                CmbCountry.DataSource = db.CurrencyHDRs.OrderBy(x => x.Description).ToList();
                CmbCountry.DisplayMember = "Description";
                CmbCountry.ValueMember = "id";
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
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterManufacturer);
                tooltip.SetToolTip(txtAddress, MessageKeys.MsgEnterAddress);
                tooltip.SetToolTip(txtCity, MessageKeys.MsgEnterCity);
                tooltip.SetToolTip(txtState, MessageKeys.MsgEnterState);
                tooltip.SetToolTip(CmbCountry, MessageKeys.MsgChooseCountry);
                tooltip.SetToolTip(txtPinCode, MessageKeys.MsgEnterPostalCode);
                tooltip.SetToolTip(txtTelephone, MessageKeys.MsgEnterTelephoneNumber);
                tooltip.SetToolTip(txtMobileNo, MessageKeys.MsgEnterMobileNumber);
                tooltip.SetToolTip(txtEmail, MessageKeys.MsgEnterEmailAddress);
                tooltip.SetToolTip(txtLicenseNo, MessageKeys.MsgEnterLicenseNumber);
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
                if (onLoad == true && txtCode.IsTextChanged())
                {
                    Manufacturer manufacturer = db.Manufacturers.Where(x => x.Code == txtCode.Text.Trim())
                        .Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                        .SingleOrDefault();
                    if (manufacturer != null && txtCode.IsTextChanged())
                    {
                        ReLoadData(manufacturer.id);
                        onPopulate();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtLicenseNo_KeyDown(object sender, KeyEventArgs e)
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
        private void ManufaturerView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                m_Manufaturer = new Manufacturer();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
                return;
            }
        }
        private void ManufaturerView_atAfterInitialise()
        {
            try
            {
                txtCode.Focus();
                GetSeqNo();
                ShowToolTip();
                PopulateManufacturer();
                PopulateCountry();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
                return;
            }
        }
        private void ManufaturerView_atNewClick(object source)
        {
            try
            {
                m_Manufaturer = new Manufacturer();
                db = atContext.CreateContext();
                txtCode.Focus();
                GetSeqNo();
                onLoad = true;
                PopulateManufacturer();
                CmbCountry.SelectedValue = GlobalFunctions.CompanyCurrencyID;
                
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool ManufaturerView_atValidate(object source)
        {
            try
            {
                if (txtCode.Text.Trim() == "") { errProvider.SetError(txtCode, MessageKeys.MsgCodeMustBeEntered); txtCode.Focus(); return false; }
                if (txtName.Text.Trim() == "") { errProvider.SetError(txtName, MessageKeys.MsgNameMustBeEntered); txtName.Focus(); return false; }
                if (!GlobalFunctions.IsValidPincode(txtPinCode.Text))
                {
                    errProvider.SetError(txtPinCode, MessageKeys.MsgInvalidPincode.GetMsg());
                    txtPinCode.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidMobileNo(txtMobileNo.Text))
                {
                    errProvider.SetError(txtMobileNo, MessageKeys.MsgInvalidMobileNumber);
                    txtMobileNo.Focus();
                    return false;
                }
                if (!GlobalFunctions.IsValidEmailId(txtEmail.Text))
                {

                    errProvider.SetError(txtEmail, MessageKeys.MsgInvalidEmailAddress);
                    txtEmail.Focus();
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
        private bool ManufaturerView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    GetSeqNo();
                    m_Manufaturer = new Manufacturer();
                }
                m_Manufaturer.ContextID = iContextID;
                m_Manufaturer.LocationID = GlobalFunctions.LoginLocationID;
                m_Manufaturer.LoginUserID = GlobalFunctions.LoginUserID;
                m_Manufaturer.Code = txtCode.Text;
                m_Manufaturer.Name = txtName.Text;
                m_Manufaturer.Address = txtAddress.Text;
                m_Manufaturer.City = txtCity.Text;
                m_Manufaturer.State = txtState.Text;
                if (CmbCountry.SelectedValue != null)
                {
                    m_Manufaturer.FK_CountryID = CmbCountry.SelectedValue.ToString2().ToInt32();
                }
                m_Manufaturer.PinCode = txtPinCode.Text;
                m_Manufaturer.Telephone = txtTelephone.Text;
                m_Manufaturer.Mobile = txtMobileNo.Text;
                m_Manufaturer.Email = txtEmail.Text;
                m_Manufaturer.LicenseNumber = txtLicenseNo.Text;
                if (NewRecord)
                {
                    db.Manufacturers.AddObject(m_Manufaturer);
                }
                else if (!NewRecord)
                {
                    db.ObjectStateManager.ChangeObjectState(m_Manufaturer, EntityState.Modified);
                }
                db.SaveChanges();
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_ManufacturerCode"))
                    {
                        if (FirstSaveClick == true && atMessageBox.Show(MessageKeys.MsgCodeAlreadyExistsDoYouWantToFollowTheSeriesBasedOnPreviousSequence, MessageBoxButtons.YesNo) == DialogResult.No)
                        {
                            txtCode.Focus();
                            return false;
                        }
                        FirstSaveClick = false;
                        return ManufaturerView_atSaveClick(source, e);
                    }
                    else if (updEx.InnerException.Message.Contains("UC_ManufacturerName"))
                    {
                        atMessageBox.Show(MessageKeys.MsgAnother + MessageKeys.MsgManufacturer + " (" + txtName.Text + ") "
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
        private bool ManufaturerView_atAfterSave(object source)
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
        private void ManufaturerView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vManufacturer = m_Manufatures.Select(x => new { id = x.id, Code = x.Code, Manufacturer = x.Name }).OrderByDescending(x => x.id);
                e.SearchEntityList = vManufacturer;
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
                m_Manufaturer = db.Manufacturers.Where(x => x.id == ID).SingleOrDefault();
                if (m_Manufaturer != null)
                {
                    txtCode.Text = m_Manufaturer.Code;
                    txtName.Text = m_Manufaturer.Name;
                    txtAddress.Text = m_Manufaturer.Address;
                    txtCity.Text = m_Manufaturer.City;
                    txtState.Text = m_Manufaturer.State;
                    CmbCountry.SelectedValue = m_Manufaturer.FK_CountryID.ToString2().ToInt32();
                    txtPinCode.Text = m_Manufaturer.PinCode;
                    txtTelephone.Text = m_Manufaturer.Telephone;
                    txtMobileNo.Text = m_Manufaturer.Mobile;
                    txtEmail.Text = m_Manufaturer.Email;
                    txtLicenseNo.Text = m_Manufaturer.LicenseNumber;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool ManufaturerView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vManufacturer = new { id = 0, Code = "", Manufacturer = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vManufacturer).id);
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
        private void ManufaturerView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtCode.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool ManufaturerView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_Manufaturer);
                db.SaveChanges();
                PopulateManufacturer();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void ManufaturerView_atAfterDelete(object source)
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
