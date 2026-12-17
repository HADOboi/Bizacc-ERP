using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACC.Common;
using atACCFramework.Common;
using atACCFramework.UserControls;
using System.Data.Entity;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.HTL.ORM;
using atACC.HTL.Masters;
using System.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using atACC.HTL.Transactions.Sub_Forms;

namespace atACC.HTL.Transactions
{
    public partial class GroupCheckInDTLView : FormBase
    {
        #region Private Variable
        
        atACCHotelEntities _dbh;
        ToolTip tooltip;
        string NumberFormat, sQtyFormat;
        List<Rooms> entRooms;
        List<RoomTypes> entRoomTypes;
        GroupCheckInDTL _groupDTL;
        bool _OnLoad;
        bool _NewRecord;
        int DefaultCreditCard;
        string DefaultCreditCardNumber;
        decimal _ExRate;
        #endregion

        #region Public Properties
        #endregion

        #region Constructor
        public GroupCheckInDTLView(GroupCheckInDTL groupCheckInDTL, decimal dcExRate, atACCHotelEntities dbh)
        {
            InitializeComponent();

            _OnLoad = false;
            _groupDTL = groupCheckInDTL;
            _ExRate = dcExRate;
            _dbh = dbh;
        }
        #endregion

        #region Private Methods
        private void ApplyLoginUserSettings()
        {
            if (GlobalProperties.BlockRateEdit)
            {
                txtRate.Enabled = txtAddPersonRate.Enabled = txtAddBedRate.Enabled = false;
            }
            else
            {
                txtRate.Enabled = txtAddPersonRate.Enabled = txtAddBedRate.Enabled = true;
            }
            if (GlobalProperties.BlockDeductionEdit)
            {
                txtDeductionPerc.Enabled = txtDeductionAmount.Enabled = false;
            }
            else
            {
                txtDeductionPerc.Enabled = txtDeductionAmount.Enabled = true;
            }
        }
        private void InitControls()
        {

            dtpArrivalDate.SetCustomFormat();
            dtpDepartureDate.SetCustomFormat();
            dtpArrivalDate.DisbaleShortDateTimeFormat = true;
            dtpDepartureDate.DisbaleShortDateTimeFormat = true;
        }
        private bool IsActiveControl(object ctrl)
        {
            return ActiveControl != null && ActiveControl.Name == ((Control)ctrl).Name;
        }
        private void CalculateSlab(bool blnUpdateDeductionAmount)
        {
            try
            {
                List<Slab> slabs = null;
                int iRoomTypeID = cmbRoomType.SelectedValue.ToInt32();
                int iLastRoomTypeID = (cmbRoomType.Tag ?? 0).ToInt32();
                if (iRoomTypeID != iLastRoomTypeID)
                {
                    slabs = (from rs in _dbh.RoomTypeSlabs
                             join s in _dbh.Slabs on rs.FK_SlabID equals s.id
                             where rs.FK_RoomTypeID == iRoomTypeID
                             select s).ToList();
                    cmbRoomType.Tag = iRoomTypeID;
                }
                _groupDTL.Amount = txtGross.Value;
                _groupDTL.DeductionPerc = txtDeductionPerc.Value;
                _groupDTL.DeductionAmount = txtDeductionAmount.Value;
                _groupDTL.CalculateSlabAmount(_dbh, slabs, blnUpdateDeductionAmount);
            }
            catch (Exception)
            {
                throw;
            }
        }        
        
        
        private void PopulateRateType()
        {
            try
            {
                List <RateTypes> rateTypes = _dbh.RateTypes.ToList();
                rateTypes.Add(new RateTypes()
                {
                    id = 0,
                    Name = MessageKeys.MsgDefault
                });
                cmbRateType.DataSource = rateTypes.OrderBy(x=>x.id).ToList();
                cmbRateType.DisplayMember = "Name";
                cmbRateType.ValueMember = "id";
                cmbRateType.SelectedIndex = cmbRateType.Items.Count == 1 ? 0 : -1;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void PopulateCombos()
        {
            try
            {
                #region RoomOrHall
                cmbRoomOrHall.Items.Add(MessageKeys.MsgRoom);
                cmbRoomOrHall.Items.Add(MessageKeys.MsgHall);
                #endregion
                PopulateRateType();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void PopulateRoomTypes()
        {
            try
            {
                if (cmbRoomOrHall.Text == MessageKeys.MsgHall)
                {
                    cmbRoomType.DataSource = entRoomTypes.Where(x => x.IsHallType == true).ToList();
                }
                else
                {
                    cmbRoomType.DataSource = entRoomTypes.Where(x => x.IsHallType == false).ToList();
                }
                cmbRoomType.DisplayMember = "Name";
                cmbRoomType.ValueMember = "id";
                if (cmbRoomType.Items.Count == 1)
                {
                    cmbRoomType.SelectedIndex = 0;
                    PopulateRooms();
                }
                else
                {
                    cmbRoomType.SelectedIndex = -1;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateRooms()
        {
            try
            {                
                int iRoomTypeID = cmbRoomType.SelectedValue.ToInt32();
                cmbRoom.DataSource = entRooms.Where(x => x.FK_RoomTypeID == iRoomTypeID).ToList();
                cmbRoom.DisplayMember = "Name";
                cmbRoom.ValueMember = "id";
                cmbRoom.SelectedIndex = cmbRoom.Items.Count == 1 ? 0 : -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private void InitEntities()
        {                                                            
            entRoomTypes = _dbh.RoomTypes.ToList();
            entRooms = _dbh.Rooms.ToList();            
        }
        private void ChangeLabelCaptions()
        {
            try
            {
                if (cmbRoomOrHall.Text == MessageKeys.MsgHall)
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        lblRoomType.Text = MessageKeys.MsgHallType;
                        lblRoom.Text = MessageKeys.MsgHall;
                    }
                    else
                    {
                        lblRoomType.Text = MessageKeys.MsgHallType + " :";
                        lblRoom.Text = MessageKeys.MsgHall + " :";
                    }
                }
                else
                {
                    if (GlobalFunctions.LanguageCulture == "ar-QA")
                    {
                        lblRoomType.Text = MessageKeys.MsgRoomType;
                        lblRoom.Text = MessageKeys.MsgRoom;
                    }
                    else
                    {
                        lblRoomType.Text = MessageKeys.MsgRoomType + " :";
                        lblRoom.Text = MessageKeys.MsgRoom + " :";
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {                        
            cmbRoomType.Tag = null;
            errProvider1.Clear();
            lblCheckOutStatus.Text = "";
            lblCheckOutStatus.Visible = false;
            ApplyLoginUserSettings();
        }
        private void SetDefaultComboValues()
        {

            ActiveControl = cmbRateType;
            cmbRateType.SelectedValue = 0;

            ActiveControl = cmbRoomOrHall;
            cmbRoomOrHall.Text = MessageKeys.MsgRoom;
        }
        private void CalcRoomRent()
        {
            if (!_OnLoad)
            {
                if (!ValidateRoomRate() ) 
                {
                    txtRate.Value = 0;
                    txtAddBedRate.Value = 0;
                    txtAddPersonRate.Value = 0;
                    CalcNetTotal();
                    return; 
                }
                
                int iRateTypeId = cmbRateType.SelectedValue.ToInt32();
                int iRoomTypeId =cmbRoomType.SelectedValue.ToInt32();
                RoomTariffs e_RoomTariffs = RateCalculationClass.GetTariffs(_dbh, iRoomTypeId, iRateTypeId);
                if (e_RoomTariffs != null)  
                {
                    txtRate.Value = e_RoomTariffs.BaseRate.ToDecimal() / _ExRate;
                    txtAddBedRate.Value = e_RoomTariffs.ExtraBedRate.ToDecimal() / _ExRate;
                    txtAddPersonRate.Value = e_RoomTariffs.AdditionalPersonRate.ToDecimal() / _ExRate;
                }
                else
                {
                    txtRate.Value = 0;
                    txtAddBedRate.Value = 0;
                    txtAddPersonRate.Value = 0;
                }
                decimal dcInclVATRate = RateCalculationClass.GetInclRate(_dbh, cmbRoomType.SelectedValue.ToInt32());
                if (dcInclVATRate > 0)
                {
                    txtRate.Value *= 100 / (100 + dcInclVATRate);
                    txtAddBedRate.Value *= 100 / (100 + dcInclVATRate);
                    txtAddPersonRate.Value *= 100 / (100 + dcInclVATRate);
                }
                CalcNetTotal();
            }
        }
        
        private bool ValidateRoomRate()
        {
            try
            {
                if (cmbRoomType.Text.Trim() == "") { return false; }
                if (cmbRateType.Text.Trim() == "") { return false; }
                if (_ExRate == 0) { return false; }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private void CalcNetTotal(bool blnUpdateDeductionAmount = true)
        {
            try
            {
                if (_OnLoad) { return; }
                txtRoomTotal.Value = txtNoOfDays.Value * txtRate.Value;
                txtAddlBedTotal.Value = (txtAdditionalBeds.Value * txtAddBedRate.Value) * txtNoOfDays.Value;
                txtAddlPsnTotal.Value = (txtAddPersons.Value * txtAddPersonRate.Value) * txtNoOfDays.Value;
                txtGross.Value = txtRoomTotal.Value + txtAddlBedTotal.Value + txtAddlPsnTotal.Value;

                CalculateSlab(blnUpdateDeductionAmount);

                if (!blnUpdateDeductionAmount)
                {
                    txtDeductionPerc.Value = _groupDTL.DeductionPerc.ToDecimal();
                }
                else
                {
                    txtDeductionAmount.Value = _groupDTL.DeductionAmount.ToDecimal();
                }
                txtGross.Value = _groupDTL.Amount.ToDecimal();
                txtTotalDiscount.Value = _groupDTL.SlabDiscount.ToDecimal() + _groupDTL.DeductionAmount.ToDecimal();
                lblTotalTax.lblTax1 = _groupDTL.Tax1Amount.ToDecimal();
                lblTotalTax.lblTax2 = _groupDTL.Tax2Amount.ToDecimal();
                lblTotalTax.lblTax3 = _groupDTL.Tax3Amount.ToDecimal();
                lblTotalTax.lblAddnlTax = _groupDTL.AddnlTaxAmount.ToDecimal();
                lblTotalTax.lblExciseDuty = _groupDTL.ExciseAmount.ToDecimal();
                lblTotalTax.lblVAT = _groupDTL.VATAmount.ToDecimal();
                lblTotalTax.lblCGST = _groupDTL.CGSTAmount.ToDecimal();
                lblTotalTax.lblSGST = _groupDTL.SGSTAmount.ToDecimal();
                lblTotalTax.lblIGST = _groupDTL.IGSTAmount.ToDecimal();
                txtTotalTax.Value = lblTotalTax.TotalTax;
                txtNetTotal.Value = (txtGross.Value + txtTotalTax.Value) - txtTotalDiscount.Value;                
            }
            catch (Exception)
            {
                throw;
            }
        }
        
        private void ShowToolTips()
        {
            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtGuest, MessageKeys.MsgGuestMustBeChosen);
                tooltip.SetToolTip(txtNoOfDays, MessageKeys.MsgNumberOfDays);
                tooltip.SetToolTip(txtAdult, MessageKeys.MsgAdult);
                tooltip.SetToolTip(cmbRoomOrHall, MessageKeys.MsgRoomOrHallMustBeChosen);
                tooltip.SetToolTip(cmbRoomType, MessageKeys.MsgRoomTypeMustBeChosen);
                tooltip.SetToolTip(cmbRoom, MessageKeys.MsgRoomMustBeChosen);
                tooltip.SetToolTip(cmbRateType, MessageKeys.MsgRateTypeMustBeChosen);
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
                NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
                sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;

                txtRate.Format = NumberFormat;
                txtDeductionPerc.Format = NumberFormat;
                txtDeductionAmount.Format = NumberFormat;
                txtRoomTotal.Format = NumberFormat;
                    
                txtGross.Format = NumberFormat;
                txtTotalTax.Format = NumberFormat;
                txtTotalDiscount.Format = NumberFormat;

                txtNetTotal.Format = NumberFormat;
                
                txtAdditionalBeds.Format = txtAddBedRate.Format = NumberFormat;
                txtAddPersons.Format = txtAddPersonRate.Format = NumberFormat;
                lblTotalTax.Format = NumberFormat;

                
            }
            catch (Exception)
            {
                throw;
            }
        }        
        private void SetDefaultDateAndTime()
        {
            try
            {
                dtpArrivalDate.Value = GlobalMethods.GetDefaultArrivalTime();
                dtpDepartureDate.Value = GlobalMethods.GetDefaultDepartureTime(dtpArrivalDate.Value);
                txtNoOfDays.Value = 1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ClearGuestInfo()
        {
            //txtTelephone.Text = "";
            //txtMobile.Text = "";
            //txtAdd1.Text = "";
            DefaultCreditCard = 0;
            DefaultCreditCardNumber = string.Empty;
        }
        private void LoadGuestInfo(Int64 Guestid)
        {
            try
            {
                Guests entGuest = _dbh.Guests.Where(x => x.id == Guestid).SingleOrDefault();
                GuestDTLs e_GuestDTLs = _dbh.GuestDTLs.Where(x => x.FK_GuestID == Guestid).SingleOrDefault();
                if (entGuest != null && e_GuestDTLs != null)
                {
                    //txtTelephone.Text = e_GuestDTLs.Telephone;
                    //txtMobile.Text = e_GuestDTLs.Mobile;
                    //txtAdd1.Text = e_GuestDTLs.Address1;
                    DefaultCreditCard = e_GuestDTLs.FK_CreditCardType.ToInt32();
                    DefaultCreditCardNumber = e_GuestDTLs.CreditCardNo.ToString();
                    if (_NewRecord)
                    {
                        if (txtDeductionPerc.Value != e_GuestDTLs.DiscountPerc.Value)
                        {
                            if (atMessageBox.Show(MessageKeys.MsgDoYouWantApplyDedcutionPercentage, MessageBoxButtons.YesNo) == DialogResult.Yes)
                            {
                                txtDeductionPerc.Value = e_GuestDTLs.DiscountPerc.Value;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        #endregion

        #region Public Methods
        public void ReLoadData(GroupCheckInDTL groupCheckInDTL)
        {
            try
            {
                FnClearAll();
                _groupDTL = groupCheckInDTL;
                if (_groupDTL != null)
                {
                    RoomShift _roomshift = _dbh.RoomShifts.Where(x => x.FK_FromGroupCheckInDTLID == _groupDTL.id).SingleOrDefault();
                    if (_roomshift != null)
                    {
                        pnlMain.Enabled = false;
                        lblCheckOutStatus.Text = MessageKeys.MsgRoomShifted;
                        lblCheckOutStatus.Visible = true;
                    }
                    else
                    {
                        lblCheckOutStatus.Text = "";
                        lblCheckOutStatus.Visible = false;
                    }
                    _OnLoad = true;
                    #region Bookings Data
                    ActiveControl = txtGuest;
                    if (_groupDTL.FK_GuestID != null)
                    {
                        Guests _Guest = _dbh.Guests.Where(x => x.id == _groupDTL.FK_GuestID).SingleOrDefault(); 
                        txtGuest.Text = _Guest.Name;
                        txtGuest.Tag = _groupDTL.FK_GuestID;
                    }
                    else
                    {
                        txtGuest.Text = ""; txtGuest.Tag = 0;
                    }
                    dtpArrivalDate.Value = _groupDTL.ArrivalDate.Value;
                    dtpDepartureDate.Value = _groupDTL.DepartureDate.Value;
                    txtNoOfDays.Text = _groupDTL.NoofDays.ToString();
                    txtAdult.Value = _groupDTL.Adult ?? 0;
                    txtChild.Value = _groupDTL.Child ?? 0;

                    ActiveControl = cmbRoomOrHall;
                    cmbRoomOrHall.Text = _groupDTL.RoomorHall == 1 ? MessageKeys.MsgHall : MessageKeys.MsgRoom;

                    ActiveControl = cmbRoomType;
                    cmbRoomType.SelectedValue = _groupDTL.FK_RoomTypeID ?? 0;
                    cmbRoomType.Tag = cmbRoomType.SelectedValue;
                    cmbRoom.SelectedValue = _groupDTL.FK_RoomID ?? 0;
                    if (_groupDTL.FK_RateTypeID == null)
                        cmbRateType.SelectedValue = 0;
                    else
                        cmbRateType.SelectedValue = _groupDTL.FK_RateTypeID;
                    txtRate.Value = _groupDTL.Rate ?? 0;
                    txtAddPersons.Value = _groupDTL.AdditionalPersons ?? 0;
                    txtAddPersonRate.Value = _groupDTL.AdditionalPersonRate ?? 0;
                    txtAddBedRate.Value = _groupDTL.AdditionalBedRate ?? 0;
                    txtAdditionalBeds.Value = _groupDTL.AdditionalBeds ?? 0;
                    txtDeductionPerc.Value = _groupDTL.DeductionPerc ?? 0;
                    txtDeductionAmount.Value = _groupDTL.DeductionAmount ?? 0;

                    #endregion
                    _OnLoad = false;
                    CalcNetTotal(false);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form event
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }
        private void txtGuest_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (!IsActiveControl(sender)) { return; }
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                string _KeyChar = txtGuest.Text + e.KeyChar.ToString();
                GuestSearch frm = new GuestSearch(_KeyChar, true);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (!IsActiveControl(sender)) { return; }
                    txtGuest.Tag = frm.SelectedGuestID;
                    txtGuest.Text = frm.SelectedGuestName;
                    txtGuest.SelectAll();
                    ClearGuestInfo();
                    LoadGuestInfo(txtGuest.Tag.ToInt32());
                    CalcNetTotal();
                    e.Handled = true;
                }
                else
                {
                    txtGuest.Text = string.Empty; txtGuest.Tag = 0;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void txtAdult_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Tab && cmbRateType.Text.Trim() != null)
            {
                CalcNetTotal();
            }
        }
        private void cmbRateType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (IsActiveControl(sender))
                CalcRoomRent();
        }
        private void cmbHall_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (IsActiveControl(sender))
                {
                    PopulateRoomTypes();
                    ChangeLabelCaptions();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbRoomType_SelectedValueChanged(object sender, EventArgs e)
        {
            if (IsActiveControl(sender))
            {
                PopulateRooms();
                CalcRoomRent();
            }
        }        
        private void dtpArrivalDate_ValueChanged(object sender, EventArgs e)
        {
            if (this.IsActiveControl(sender, true))
            {
                txtNoOfDays.Text = GlobalMethods.GetNoOfDays(dtpArrivalDate.Value, dtpDepartureDate.Value).ToString();
                CalcNetTotal();
            }
        }
        private void txtRate_TextChanged(object sender, EventArgs e)
        {
            if (IsActiveControl(sender))
                CalcNetTotal();
        }
        private void txtDeductionPerc_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Tab)
            {
                CalcNetTotal();
            }
        }
        private void txtDeductionAmount_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter && e.KeyCode != Keys.Tab)
            {
                if (txtRate.Value == 0)
                {
                    errProvider1.SetError(txtRate, MessageKeys.MsgRateMustBeGreaterThanZero);
                    txtRate.Focus();
                    return;
                }
                CalcNetTotal(false);
            }
        }
        private void txtAdditionalBeds_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void txtAddBedRate_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void txtAddPersons_TextChanged(object sender, EventArgs e)
        {
            
        }
        private void txtAddPersonRate_TextChanged(object sender, EventArgs e)
        {
            try
            {
                txtAddlPsnTotal.Value = txtAddPersons.Value * txtAddPersonRate.Value;
                CalcNetTotal();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnNewGuest_Click_1(object sender, EventArgs e)
        {
            try
            {
                GuestView guestView = new GuestView(true);
                guestView.EditButton.Visible = false;
                guestView.SearchButton.Visible = false;
                if (guestView.ShowDialog() == DialogResult.OK)
                {
                    ActiveControl = txtGuest;
                    txtGuest.Text = guestView.CurrentGuestName;
                    txtGuest.Tag = guestView.CurrentID;
                    LoadGuestInfo(guestView.CurrentID);
                }
                else
                {
                    txtGuest.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnUpdateArrival_Click(object sender, EventArgs e)
        {
            ActiveControl = dtpArrivalDate;
            dtpArrivalDate.Value = DateTime.Now;
        }
        private void btnUpdateDeparture_Click(object sender, EventArgs e)
        {
            ActiveControl = dtpDepartureDate;
            dtpDepartureDate.Value = DateTime.Now;
        }
        #endregion

        #region Framework events
        private void BookingView_atInitialise()
        {
            try
            {
                InitEntities();
                InitControls();
                LoadSettings();
                ShowToolTips();
                PopulateCombos();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void BookingView_atAfterInitialise()
        {
            try
            {
                _OnLoad = false;
                BookingView_atNewClick(null);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void BookingView_atNewClick(object source)
        {
            try
            {             
                FnClearAll();
                ClearGuestInfo();
                SetDefaultDateAndTime();
                SetDefaultComboValues();
                CalcNetTotal();                
                txtGuest.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool BookingView_atValidate(object source)
        {
            try
            {
                
                if (txtNoOfDays.Text.Trim() == "") 
                { 
                    errProvider1.SetError(dtpArrivalDate, MessageKeys.MsgNumberofDaysMustBeEntered); 
                    dtpArrivalDate.Focus(); 
                    return false; 
                }
                if (txtNoOfDays.Value <= 0) 
                { 
                    errProvider1.SetError(txtNoOfDays, MessageKeys.MsgNumberofDaysMustBeGreaterThanZero); 
                    txtNoOfDays.Focus(); 
                    return false; 
                }
                if (txtAdult.Text.Trim() == "") 
                { 
                    errProvider1.SetError(txtAdult, MessageKeys.MsgNumberOfAdultsMustBeEntered); 
                    txtAdult.Focus(); 
                    return false; 
                }
                if (txtAdult.Value == 0)
                {
                    errProvider1.SetError(txtAdult, MessageKeys.MsgValueMustBeGreaterThanZero);
                    txtAdult.Focus();
                    return false;
                }
                int iRoomType = cmbRoomType.SelectedValue.ToInt32();
                RoomTypes e_RoomTypes = entRoomTypes.Where(x => x.id == iRoomType).SingleOrDefault();
                if (txtAdult.Value > e_RoomTypes.AdultOccupancy) 
                { 
                    errProvider1.SetError(txtAdult, MessageKeys.MsgNumberOfAdultsExceededRoomOccupancy + " ( " + e_RoomTypes.AdultOccupancy + " ) "); 
                    txtAdult.Focus();
                    return false; 
                }
                if (cmbRoomOrHall.Text.Trim() == "") 
                { 
                    errProvider1.SetError(cmbRoomOrHall, MessageKeys.MsgRoomOrHallMustBeChosen); 
                    cmbRoomOrHall.Focus(); 
                    return false; 
                }
                if (cmbRoomType.Text.Trim() == "") 
                { 
                    errProvider1.SetError(cmbRoomType, MessageKeys.MsgRoomTypeMustBeChosen); 
                    cmbRoomType.Focus(); 
                    return false; 
                }
                if (cmbRoom.Text.Trim() == "") 
                { 
                    errProvider1.SetError(cmbRoom, MessageKeys.MsgRoomMustBeChosen); 
                    cmbRoom.Focus(); 
                    return false;
                }
                if (cmbRateType.Text.Trim() == "") 
                { 
                    errProvider1.SetError(cmbRateType, MessageKeys.MsgRateTypeMustBeChosen); 
                    cmbRateType.Focus(); 
                    return false; 
                }
                if (txtRate.Text.Trim() == "")
                {
                    errProvider1.SetError(txtRate, MessageKeys.MsgRateMustBeEntered);
                    txtAdult.Focus();
                    return false;
                }
                if (txtRate.Value == 0)
                {
                    errProvider1.SetError(txtRate, MessageKeys.MsgRateMustBeGreaterThanZero);
                    txtAdult.Focus();
                    return false;
                }
                int _RoomType = cmbRoomType.SelectedValue.ToInt32();
                RoomTypes roomtype = entRoomTypes.Where(x => x.id == _RoomType).SingleOrDefault();
                int AllowedAddBed = roomtype.MaxExtraBeds.toInt32();
                if (txtAdditionalBeds.Value > AllowedAddBed)
                {
                    errProvider1.SetError(txtAdditionalBeds, MessageKeys.MsgAllowedNumberOfAdditionalBedsExceeded);
                    txtAdditionalBeds.Focus();
                    return false;
                }
                int iBookingID = _groupDTL.FK_GroupBookingDTLID.toInt32();
                ENMVMTTransactionType? refTransType = (iBookingID > 0 ? (ENMVMTTransactionType?)ENMVMTTransactionType.HTL_GroupBooking : null);
                int? refTransID = (iBookingID > 0 ? (int?)iBookingID : null);

                List<Rooms> rooms = GlobalMethods.GetAvailableRooms(dtpArrivalDate.Value, dtpDepartureDate.Value,
                                                                    ENMVMTTransactionType.HTL_GroupCheckIn, _groupDTL.FK_GroupCheckInID.toInt32(),
                                                                    refTransType, _groupDTL.FK_GroupBookingDTLID);
                int iRoomID = cmbRoom.SelectedValue.ToInt32();
                if (!rooms.Where(x => x.id == iRoomID).Any())
                {
                    errProvider1.SetError(cmbRoom, MessageKeys.MsgRoomNotAvailable);
                    cmbRoom.Focus();
                    return false;
                }

                RoomStatusRegister roomStatus = GlobalMethods.GetRoomStatusByDate(dtpArrivalDate.Value)
                                                 .Where(x => x.FK_RoomID == iRoomID).FirstOrDefault();
                if (roomStatus != null && roomStatus.FK_StatusID == (int)ENRoomStatus.Dirty)
                {
                    errProvider1.SetError(cmbRoom, MessageKeys.MsgRoomIsDirty);
                    cmbRoom.Focus();
                    return false;
                }
                if (roomStatus != null && roomStatus.FK_StatusID == (int)ENRoomStatus.Clean)
                {
                    errProvider1.SetError(cmbRoom, MessageKeys.MsgRoomIsUnderCleaning);
                    cmbRoom.Focus();
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool BookingView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (_groupDTL != null)
                {
                    #region Booking Details
                    //_groupBookingDTL.ContextID = iContextID;
                    _groupDTL.LocationID = GlobalFunctions.LoginLocationID;
                    _groupDTL.LoginUserID = GlobalFunctions.LoginUserID;
                    _groupDTL.FK_GuestID = (int?)txtGuest.Tag;
                    _groupDTL.ArrivalDate = dtpArrivalDate.Value;
                    _groupDTL.DepartureDate = dtpDepartureDate.Value;
                    _groupDTL.NoofDays = txtNoOfDays.Text.ToInt32();
                    _groupDTL.Adult = txtAdult.Text.ToInt32();
                    _groupDTL.Child = txtChild.Text.ToInt32();
                    if (cmbRoomOrHall.Text == MessageKeys.MsgHall)
                        _groupDTL.RoomorHall = 1;
                    else
                        _groupDTL.RoomorHall = 0;
                    _groupDTL.FK_RoomTypeID = cmbRoomType.SelectedValue.ToString().ToInt32();
                    _groupDTL.FK_RoomID = cmbRoom.SelectedValue.ToString().ToInt32();                    
                    _groupDTL.FK_RateTypeID = cmbRateType.SelectedValue.ToString().ToInt32();
                    _groupDTL.Rate = txtRate.Value;
                    _groupDTL.AdditionalBedRate = txtAddBedRate.Value;
                    _groupDTL.AdditionalBeds = txtAdditionalBeds.Text.ToInt32();
                    _groupDTL.AdditionalPersonRate = txtAddPersonRate.Value;
                    _groupDTL.AdditionalPersons = txtAddPersons.Text.ToInt32();
                    _groupDTL.DeductionPerc = txtDeductionPerc.Text.ToDecimal();
                    _groupDTL.DeductionAmount = txtDeductionAmount.Text.ToDecimal();
                    #endregion
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
                return false;
            }
            
            catch (Exception ex)
            {
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private void GroupBookingCheckInDTLView_Load(object sender, EventArgs e)
        {
            BookingView_atInitialise();
            BookingView_atAfterInitialise();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            if (BookingView_atValidate(null))
                BookingView_atSaveClick(null, null);
        }
        private void BookingView_Shown(object sender, EventArgs e)
        {
            if (_groupDTL != null)
            {
                ReLoadData(_groupDTL);
            }            
            
        }
        #endregion
    }
}
