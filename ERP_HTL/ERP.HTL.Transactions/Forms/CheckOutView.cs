using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACC.CommonMessages;
using atACC.HTL.ORM;
using atACC.CommonExtensions;
using atACCFramework.UserControls;
using System.IO;
using System.Net.Mail;
using atACC.HTL.Transactions.Sub_Forms;
using atACCFramework;

namespace atACC.HTL.Transactions
{
    public partial class CheckOutView : SearchFormBase2
    {
        #region Private Variable
        CheckOut entCheckOut;
        List<CheckOut> entCheckOutList;
        List<CheckOutExtraServiceDTL> entOldCheckOutDTLList;
        List<CheckOutExtraServiceDTL> entCheckOutDTLList;
        List<CheckOutPayment> entCheckOutPaymentList;
        List<CheckOutPayment> entOldCheckOutPaymentList;
        List<CheckOutRefund> entCheckOutRefundList;
        List<CheckOutRefund> entOldCheckOutRefundList;
        CheckIn entCheckIn ;
        List<CheckIn> entCheckIns;
        List<CheckInPayment> entCheckInPaymentlist;
        Rooms entRooms = new Rooms();
        GuestDTLs e_GuestDTLs;
        Guests entGuest;
        Booking entBookings;
        List<Employee> entEmployees;
        List<BookingPayment> entBookingPaymentlist;
        ANIHelper aniHelper;
        atACCHotelEntities dbh;
        bool blnSanctioningRequired = false;
        CommonLibClasses objLib;
        ToolTip tooltip;

        DataGridViewTextBoxEditingControl textbox;
        DataGridViewComboBoxEditingControl cb;
        string sKeyChar = "";
        string NumberFormat, sQtyFormat;
        int  iRoomId, Guestid, iBookingId;
        int _CheckInId;
        decimal  dCheckInPayment, dBookingPayment, DeductionPerc;
        VoucherHDR entVoucherHdrPayment;
        VoucherHDR entVoucherHdrRefund;
        VoucherHDR entVoucherHdr;
        bool _OnLoad;
        decimal previousExRate;
        List<CurrencyClass> entCurrencys;
        int DefaultCreditCard;
        string DefaultCreditCardNumber;
        int entGuestAccountID;
        #endregion

        #region Constructor
        public CheckOutView(int id)
        {
            InitializeComponent();
            dbh = atHotelContext.CreateContext();
            objLib = new CommonLibClasses();
            aniHelper = new ANIHelper();
            ShareButton.Visible = false;
            _CheckInId = id;
            _OnLoad = true;

            ToolStripMenuItem mnuSendEmail = new ToolStripMenuItem();
            mnuSendEmail.BackColor = Color.White;
            mnuSendEmail.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendEmail.Text = MessageKeys.MsgSendEmail;
            mnuSendEmail.Image = Properties.Resources.Mail;
            mnuSendEmail.Click += new EventHandler(mnuSendEmail_Click);
            ShareMenu.Items.Add(mnuSendEmail);

            ToolStripMenuItem mnuSendSMS = new ToolStripMenuItem();
            mnuSendSMS.BackColor = Color.White;
            mnuSendSMS.Font = new Font("Open Sans", 10, FontStyle.Regular);
            mnuSendSMS.Text = MessageKeys.MsgSendSMS;
            mnuSendSMS.Image = Properties.Resources.SMS;
            mnuSendSMS.Click += new EventHandler(mnuSendSMS_Click);
            ShareMenu.Items.Add(mnuSendSMS);
        }
        public CheckOutView() : this(0) { }
        #endregion

        #region PopulateFunction
        private void SetSlabsCaption()
        {
            try
            {
                if (GlobalFunctions.LanguageCulture == "en-US")
                {
                    col_SlabDiscount.HeaderText = GlobalFunctions.strSlabDiscountName;
                    col_SlabDiscountPerc.HeaderText = GlobalFunctions.strSlabDiscountName + " %";
                    col_ExciseAmount.HeaderText = GlobalFunctions.strSlabExciseDutyName;
                    col_ExcisePerc.HeaderText = GlobalFunctions.strSlabExciseDutyName + " %";
                    col_Tax1Amount.HeaderText = GlobalFunctions.strSlabTAX1Name;
                    col_Tax1Perc.HeaderText = GlobalFunctions.strSlabTAX1Name + " %";
                    col_Tax2Amount.HeaderText = GlobalFunctions.strSlabTAX2Name;
                    col_Tax2Perc.HeaderText = GlobalFunctions.strSlabTAX2Name + " %";
                    col_Tax3Amount.HeaderText = GlobalFunctions.strSlabTAX3Name;
                    col_Tax3Perc.HeaderText = GlobalFunctions.strSlabTAX3Name + " %";
                    col_VATAmount.HeaderText = GlobalFunctions.strSlabVATName;
                    col_VATPerc.HeaderText = GlobalFunctions.strSlabVATName + " %";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Overide Methods
        public override void onSettingsClick()
        {
            base.onSettingsClick();
            UserWiseSettingsView settings = new UserWiseSettingsView(5);
            if (settings.ShowDialog() == DialogResult.OK)
            {

            }
        }
        #endregion

        #region Share Methods
        void mnuSendEmail_Click(object sender, EventArgs e)
        {
            SendEmail();
        }
        void mnuSendSMS_Click(object sender, EventArgs e)
        {
            SendSMS();
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (txtGuest.Text == "") 
                {
                    errProvider.SetError(txtGuest, MessageKeys.MsgGuestMustBeChosen);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (entCheckIn != null && entCheckIn.id != null && entCheckIn.id != 0)
                {
                    string sTo = "";
                    int iGuestID = entCheckIn.FK_GuestID.ToInt32();
                    GuestDTLs _GuDtl = dbh.GuestDTLs.Where(x => x.FK_GuestID == iGuestID).SingleOrDefault();

                    int _RoomTypeID = dbh.Rooms.Where(x => x.Name == txtRoom.Text).SingleOrDefault().FK_RoomTypeID.ToInt32();
                    RoomTypes roomTypes = dbh.RoomTypes.Where(x => x.id == _RoomTypeID).SingleOrDefault();

                    if (_GuDtl != null)
                    {
                        sTo = _GuDtl.Email;
                    }
                    if (sTo.Trim() == "")
                    {
                        MessageBox.Show(MessageKeys.MsgEmailAddressOfGuestMustBeSet);
                        this.Cursor = Cursors.Arrow;
                        return;
                    }
                    string sExportPath = Application.StartupPath + "\\Temp\\Sales_" + txtVoucherNo.Text + ".pdf";
                    string sBody = "";
                    MailHelper _mailHelper = new MailHelper();
                    _mailHelper.sTo = sTo;
                    MessageTemplate _Message = dbh.MessageTemplates.Where(x => x.Type == "Email").SingleOrDefault();
                    sBody = _Message.CheckOut;
                    sBody = sBody.Replace("@VoucherNo", txtVoucherNo.Text)
                    .Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString())
                    .Replace("@GuestName@", txtGuest.Text)
                    .Replace("@RoomType@", roomTypes.Name)
                    .Replace("@Room@", txtRoom.Text)
                    .Replace("@ArrivalDate@", dtpArrivalDate.Value.ToShortDateString())
                    .Replace("@DepartureDate@", dtpDepartureDate.Value.ToShortDateString())
                    .Replace("@NoofDays@", txtNoOfDays.Text)
                    .Replace("@Advance@", txtAdvance.Value.ToString(NumberFormat))
                    .Replace("@Payment@", txtPayment.Value.ToString(NumberFormat))
                    .Replace("@Refund@", "")
                    .Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));

                    _mailHelper.sSubject = MessageKeys.MsgCheckOutVoucherNo + " : " + txtVoucherNo.Text;
                    _mailHelper.sBody = sBody;
                    if (GlobalFunctions.blnConfirmationForEmail)
                    {
                        EmailConfirmationView emailConfirm = new EmailConfirmationView(_mailHelper.sSubject, _mailHelper.sBody);
                        if (emailConfirm.ShowDialog() == DialogResult.OK)
                        {
                            _mailHelper.sSubject = emailConfirm.sSubject;
                            _mailHelper.sBody = emailConfirm.sBody;
                        }
                        this.Cursor = Cursors.WaitCursor;
                    }
                    if (entCheckIn.id != 0)
                    {
                        if (File.Exists(sExportPath))
                        {
                            File.Delete(sExportPath);
                        }
                        PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                        printInvoice.PrintOut("Hotel Check Out", entCheckIn.id, 0, true, sExportPath);
                        if (File.Exists(sExportPath))
                        {
                            _mailHelper.entAttachments.Add(new Attachment(sExportPath));
                        }
                    }
                    _mailHelper.SendEmail();
                    if (File.Exists(sExportPath))
                    {
                        File.Delete(sExportPath);
                    }
                    atMessageBox.Show(MessageKeys.MsgMailSendSuccessfully);
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private bool SendSMS()
        {
            if (txtGuest.Text == "")
            {
                errProvider.SetError(txtGuest, MessageKeys.MsgGuestMustBeChosen);
                return false;
            }
            if (entCheckIn == null || entCheckIn.id == null || entCheckIn.id != 0)
            {
                atMessageBox.Show(MessageKeys.MsgRecordNotFound);
                return false;
            }
            int iGuestID = entCheckIn.FK_GuestID.ToInt32();
            try
            {
                if (txtGuest.Text.Trim() == "") { return false; }
                if (txtMobile.Text.Trim() == "") { return false; }
                int _RoomTypeID = dbh.Rooms.Where(x => x.Name == txtRoom.Text).SingleOrDefault().FK_RoomTypeID.ToInt32();
                RoomTypes roomTypes = dbh.RoomTypes.Where(x => x.id == _RoomTypeID).SingleOrDefault();
                MessageTemplate _Message = dbh.MessageTemplates.Where(x => x.Type == "SMS").SingleOrDefault();
                string sMessage = _Message.CheckOut;
                sMessage = sMessage.Replace("@VoucherNo", txtVoucherNo.Text);
                sMessage = sMessage.Replace("@VoucherDate", dtVoucherDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@GuestName@", txtGuest.Text);
                sMessage = sMessage.Replace("@RoomType@", roomTypes.Name);
                sMessage = sMessage.Replace("@Room@", txtRoom.Text);
                sMessage = sMessage.Replace("@ArrivalDate@", dtpArrivalDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@DepartureDate@", dtpDepartureDate.Value.ToShortDateString());
                sMessage = sMessage.Replace("@NoofDays@", txtNoOfDays.Text);
                sMessage = sMessage.Replace("@Advance@", txtAdvance.Value.ToString(NumberFormat));
                sMessage = sMessage.Replace("@Payment@", txtPayment.Value.ToString(NumberFormat));
                sMessage = sMessage.Replace("@Refund@", "");
                sMessage = sMessage.Replace("@GrandTotal", lblGrandTotal.Value.ToString(NumberFormat));
                string sResult = SMSHelper.SendSMSBash(txtMobile.Text.Trim(), sMessage);
                MessageBox.Show("SMS : " + sResult);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
        }
        #endregion

        #region Private Methods
        private void ApplyLoginUserSettings()
        {
            if (GlobalProperties.BlockRateEdit)
            {
                col_Rate.ReadOnly = col_InclusiveRate.ReadOnly= true; 
            }
            else
            {
                col_Rate.ReadOnly = col_InclusiveRate.ReadOnly = false;
            }
            if (GlobalProperties.BlockDeductionEdit)
            {
                col_DeductionPerc.ReadOnly = col_DeductionAmount.ReadOnly = true;
            }
            else
            {
                col_DeductionPerc.ReadOnly = col_DeductionAmount.ReadOnly = false;
            }
        }
        private void SaveData()
        {
            #region Update CheckIn
            if (dtpDepartureDate.Value != (DateTime)dtpDepartureDate.Tag)
            {
                using (CheckInView view = new CheckInView())
                {
                    CheckIn checkIn = view.UpdateDepartureDate(dbh, cmbCheckIn.SelectedValue.ToInt32(), dtpDepartureDate.Value);
                    if (checkIn.GrandTotal != txtCheckInTotal.Value)
                    {
                        throw new Exception(MessageKeys.MsgMismatchInCheckInTotal);
                        
                    }
                    entCheckIn = checkIn;
                }
            }
            #endregion
            #region Voucher Posting
            entCheckOut.Sanctioned = !blnSanctioningRequired;
            if (!blnSanctioningRequired)
            {
                PostVoucher();
            }
            //Extra Services
            if (!blnSanctioningRequired && entCheckOutDTLList.Count() > 0)
            {
                entCheckOut.FK_VoucherHDRID = entVoucherHdr.id;
            }
            else
            {
                GlobalMethods.DeleteVoucher(entCheckOut.FK_VoucherHDRID, ref dbh);
                entCheckOut.FK_VoucherHDRID = null;
            }

            //Payment
            if (!blnSanctioningRequired && entCheckOutPaymentList.Count() > 0)
            {
                entCheckOut.FK_PaymentVoucherHDRID = entVoucherHdrPayment.id;
            }
            else
            {
                GlobalMethods.DeleteVoucher(entCheckOut.FK_PaymentVoucherHDRID, ref dbh);
                entCheckOut.FK_PaymentVoucherHDRID = null;
            }

            //Refund
            if (!blnSanctioningRequired && entCheckOutRefundList.Count() > 0)
            {
                entCheckOut.FK_RefundVoucherHDRID = entVoucherHdrRefund.id;
            }
            else
            {
                GlobalMethods.DeleteVoucher(entCheckOut.FK_RefundVoucherHDRID, ref dbh);
                entCheckOut.FK_RefundVoucherHDRID = null;
            }
            #endregion
            #region CheckOut Details
            entCheckOut.ContextID = iContextID;
            entCheckOut.LoginUserID = GlobalFunctions.LoginUserID;
            entCheckOut.LocationID = GlobalFunctions.LoginLocationID;
            entCheckOut.VoucherNo = txtVoucherNo.Text;
            entCheckOut.VoucherDate = dtVoucherDate.Value;
            entCheckOut.DepartureDate = dtpDepartureDate.Value;
            entCheckOut.NoofDays = txtNoOfDays.Text.ToInt32();
            entCheckOut.ExtraServices = txtNetTotal.Value;
            entCheckOut.Refund = txtRefund.Value;
            entCheckOut.Balance = txtBalance.Value;
            entCheckOut.FK_CheckInID = cmbCheckIn.SelectedValue.ToString().ToInt32();
            entCheckOut.Payment = txtPayment.Value;
            entCheckOut.Remarks = txtRemarks.Text;
            entCheckOut.FK_CurrencyHdrID = cmbCurrency.SelectedValue.ToString2().ToInt32();
            entCheckOut.ExRate = txtExRate.Value;
            if (cmbEmployee.Text != null && cmbEmployee.SelectedValue.ToInt32() != 0)
            {
                entCheckOut.FK_EmployeeID = cmbEmployee.SelectedValue.ToString().ToInt32();
            }
            else { entCheckOut.FK_EmployeeID = null; }
            entCheckOut.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
            entCheckOut.AddnlRoundoff = txtAddnlRoundoff.Value;
            entCheckOut.Cancelled = false;
            entCheckOut.GrandTotal = lblGrandTotal.Value;
            if (NewRecord)
            {
                dbh.CheckOuts.AddObject(entCheckOut);
            }
            else
            {
                entCheckOut.ModifiedDate = System.DateTime.Now;
                dbh.ObjectStateManager.ChangeObjectState(entCheckOut, EntityState.Modified);
            }
            #endregion
            #region Removing Deleted ExtraServices
            var d1 = entOldCheckOutDTLList.Select(x => new { id = x.id });
            var d2 = entCheckOutDTLList.Select(y => new { id = y.id });
            var deleteddtls = d1.Except(d2);
            foreach (var deletedItem in deleteddtls)
            {
                CheckOutExtraServiceDTL delItDtl = entOldCheckOutDTLList.Where(x => x.id == deletedItem.id).First();
                dbh.CheckOutExtraServiceDTLs.DeleteObject(delItDtl);
            }
            #endregion
            #region Adding or Updating ExtraSevices
            foreach (CheckOutExtraServiceDTL ExtraService in bindExtraServiceDTL.List)
            {
                if (entCheckOut.id != null)
                {
                    ExtraService.FK_CheckOutID = entCheckOut.id;


                    if (dbh.CheckOutExtraServiceDTLs.Where(x => x.id == ExtraService.id).ToList().Count == 0)
                    {
                        dbh.CheckOutExtraServiceDTLs.AddObject(ExtraService);
                    }
                    else
                    {
                        dbh.ObjectStateManager.ChangeObjectState(ExtraService, System.Data.EntityState.Modified);
                    }
                }
            }
            #endregion
            #region Removing Deleted Payments
            var p1 = entOldCheckOutPaymentList.Select(x => new { id = x.id });
            var p2 = entCheckOutPaymentList.Select(y => new { id = y.id });
            var deletedpayments = p1.Except(p2);
            foreach (var deletedItem in deletedpayments)
            {
                CheckOutPayment delItPay = entOldCheckOutPaymentList.Where(x => x.id == deletedItem.id).First();
                dbh.CheckOutPayments.DeleteObject(delItPay);
            }
            #endregion
            #region Adding or Updating Payments
            foreach (CheckOutPayment eCheckOutPayment in entCheckOutPaymentList)
            {
                if (eCheckOutPayment.Payment != 0)
                {
                    eCheckOutPayment.FK_CheckOutID = entCheckOut.id;
                    if (eCheckOutPayment.FK_MVInstrumentTypeID == 0)
                    {
                        eCheckOutPayment.FK_MVInstrumentTypeID = null;
                    }
                    if (dbh.CheckOutPayments.Where(x => x.id == eCheckOutPayment.id).ToList().Count == 0)
                    {
                        dbh.CheckOutPayments.AddObject(eCheckOutPayment);
                    }
                    else
                    {
                        dbh.ObjectStateManager.ChangeObjectState(eCheckOutPayment, System.Data.EntityState.Modified);
                    }
                }
            }

            #endregion
            #region Removing Deleted Refunds
            var r1 = entOldCheckOutRefundList.Select(x => new { id = x.id });
            var r2 = entCheckOutRefundList.Select(y => new { id = y.id });
            var deletedRefunds = r1.Except(r2);
            foreach (var deletedItem in deletedRefunds)
            {
                CheckOutRefund delItRef = entOldCheckOutRefundList.Where(x => x.id == deletedItem.id).First();
                dbh.CheckOutRefunds.DeleteObject(delItRef);
            }
            #endregion
            #region Adding or Updating Refund
            foreach (CheckOutRefund eCheckOutRefund in entCheckOutRefundList)
            {
                if (eCheckOutRefund.Refund != 0)
                {
                    eCheckOutRefund.FK_CheckOutID = entCheckOut.id;
                    if (eCheckOutRefund.FK_MVInstrumentTypeID == 0)
                    {
                        eCheckOutRefund.FK_MVInstrumentTypeID = null;
                    }
                    if (dbh.CheckOutRefunds.Where(x => x.id == eCheckOutRefund.id).ToList().Count == 0)
                    {
                        dbh.CheckOutRefunds.AddObject(eCheckOutRefund);
                    }
                    else
                    {
                        dbh.ObjectStateManager.ChangeObjectState(eCheckOutRefund, System.Data.EntityState.Modified);
                    }
                }
            }

            #endregion

            #region Save to RoomStatusRegister
            if (cmbCheckIn.SelectedValue != null)
            {
                entCheckIn.FK_RefTransTypeID = (int)ENMVMTTransactionType.HTL_CheckIn;
                entCheckIn.FK_RefTransID = cmbCheckIn.SelectedValue.ToInt32();
            }
            GlobalMethods.SaveRoomStatusRegister(dbh, ENMVMTTransactionType.HTL_CheckOut, entCheckIn);
            #endregion
        }
        private void InitControls()
        {
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();

            dtpArrivalDate.SetCustomFormat();
            dtpDepartureDate.SetCustomFormat();
            dtpArrivalDate.DisbaleShortDateTimeFormat = true;
            dtpDepartureDate.DisbaleShortDateTimeFormat = true;
        }
        private void SetDefaultComboValues()
        {            
            ActiveControl = cmbCurrency;
            cmbCurrency.SelectedValue = GlobalFunctions.CompanyCurrencyID;

            if (GlobalProperties.LoginUserEmployeeID > 0)
                cmbEmployee.SelectedValue = GlobalProperties.LoginUserEmployeeID;
        }
        private void ApplyExRate()
        {
            decimal dcCurrentExRate = txtExRate.Value;
            decimal dcExRateChange = ((previousExRate == 0 ? 1 : previousExRate) / (dcCurrentExRate == 0 ? 1 : dcCurrentExRate));
            foreach (CheckOutExtraServiceDTL serviceDtl in entCheckOutDTLList)
            {
                if (serviceDtl.FK_ExtraServiceID != null)
                {
                    serviceDtl.Rate = dcExRateChange * serviceDtl.Rate;
                    serviceDtl.InclusiveRate = dcExRateChange * serviceDtl.InclusiveRate;
                    serviceDtl.Amount = dcExRateChange * serviceDtl.Amount;                    
                    serviceDtl.TaxableAmount = dcExRateChange * serviceDtl.TaxableAmount;
                    serviceDtl.SlabDiscount = dcExRateChange * serviceDtl.SlabDiscount;
                    serviceDtl.DeductionAmount = dcExRateChange * serviceDtl.DeductionAmount;
                    serviceDtl.ExciseAmount = dcExRateChange * serviceDtl.ExciseAmount;
                    serviceDtl.Tax1Amount = dcExRateChange * serviceDtl.Tax1Amount;
                    serviceDtl.Tax2Amount = dcExRateChange * serviceDtl.Tax2Amount;
                    serviceDtl.Tax3Amount = dcExRateChange * serviceDtl.Tax3Amount;
                    serviceDtl.AddnlTaxAmount = dcExRateChange * serviceDtl.AddnlTaxAmount;
                    serviceDtl.VATAmount = dcExRateChange * serviceDtl.VATAmount;
                    serviceDtl.CGSTAmount = dcExRateChange * serviceDtl.CGSTAmount;
                    serviceDtl.SGSTAmount = dcExRateChange * serviceDtl.SGSTAmount;
                    serviceDtl.IGSTAmount = dcExRateChange * serviceDtl.IGSTAmount;
                    serviceDtl.NetAmount = dcExRateChange * serviceDtl.NetAmount;
                }
            }

            foreach (CheckOutPayment payment in entCheckOutPaymentList)
            {
                payment.Payment = dcExRateChange * payment.Payment;
            }
            foreach (CheckOutRefund payment in entCheckOutRefundList)
            {
                payment.Refund = dcExRateChange * payment.Refund;
            }
            CalcOpeningAndExternalAmt();
            CalcNetTotal();
            previousExRate = txtExRate.Value;
        }
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.HTL_CheckOut, 0, 0, txtVoucherNo.Text);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCheckOut()
        {
            entCheckOutList = dbh.CheckOuts.ToList();
        }
        private void PopulateCheckIns()
        {
            try
            {
                List<int?> _RoomShiftIDs = dbh.RoomShifts.Select(x => x.FK_FromCheckInID).ToList();
                List<int?> _CheckOutedIDs = dbh.CheckOuts.Select(x => x.FK_CheckInID).ToList();

                entCheckIns = dbh.CheckIns.Where(x => !_RoomShiftIDs.Contains(x.id) && !_CheckOutedIDs.Contains(x.id)).ToList();
                cmbCheckIn.DataSource = entCheckIns.ToList();
                cmbCheckIn.DisplayMember = "VoucherNo";
                cmbCheckIn.ValueMember = "id";
                cmbCheckIn.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateCombos()
        {
            try
            {
                #region Employee
                entEmployees = dbh.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.Receptionist).Where(x => x.Status == 1).ToList();
                cmbEmployee.DataSource = entEmployees;
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "id";
                cmbEmployee.SelectedIndex = -1;
                #endregion

                #region Currency
                cmbCurrency.DataSource = entCurrencys;
                cmbCurrency.DisplayMember = "CurrencyName";
                cmbCurrency.ValueMember = "id";
                #endregion
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredAfterSave);
            }
        }
        private void FnClearAll()
        {
            entCheckOut = new CheckOut();
            entCheckOutDTLList = new List<CheckOutExtraServiceDTL>();
            entOldCheckOutDTLList = new List<CheckOutExtraServiceDTL>();

            entCheckOutPaymentList = new List<CheckOutPayment>();
            entOldCheckOutPaymentList = new List<CheckOutPayment>();  
            
            entCheckOutRefundList = new List<CheckOutRefund>();
            entOldCheckOutRefundList = new List<CheckOutRefund>();

            entCheckIn = new CheckIn();
            
            lblOpBalance.DataSource = new DataTable();
            lblExternal.DataSource = new DataTable();
            EditButton.Visible = SaveButton.Visible = true;
            ApplyLoginUserSettings();
        }
        private void CalcGrandTotal()
        {
            lblGrandTotal.Value = txtCheckInTotal.Value + txtNetTotal.Value + txtOpBalance.Value + txtExternalAmt.Value + txtAddnlRoundoff.Value;
            txtBalance.Value = lblGrandTotal.Value - (txtAdvance.Value + txtPayment.Value - txtRefund.Value);            
        }
        private void CalcNetTotal()
        {
            txtGross.Value = entCheckOutDTLList.Sum(x => x.Amount).ToDecimal();
            lblTotQty.Value = entCheckOutDTLList.Sum(x => x.Qty).ToDecimal();            
            txtTotalDiscount.Value = entCheckOutDTLList.Sum(x => x.TotalDiscount).ToDecimal();
            lblTotalTax.lblTax1 = entCheckOutDTLList.Sum(x => x.Tax1Amount).ToDecimal();
            lblTotalTax.lblTax2 = entCheckOutDTLList.Sum(x => x.Tax2Amount).ToDecimal();
            lblTotalTax.lblTax3 = entCheckOutDTLList.Sum(x => x.Tax3Amount).ToDecimal();
            lblTotalTax.lblAddnlTax = entCheckOutDTLList.Sum(x => x.AddnlTaxAmount).ToDecimal();
            lblTotalTax.lblExciseDuty = entCheckOutDTLList.Sum(x => x.ExciseAmount).ToDecimal();
            lblTotalTax.lblVAT = entCheckOutDTLList.Sum(x => x.VATAmount).ToDecimal();
            lblTotalTax.lblCGST = entCheckOutDTLList.Sum(x => x.CGSTAmount).ToDecimal();
            lblTotalTax.lblSGST = entCheckOutDTLList.Sum(x => x.SGSTAmount).ToDecimal();
            lblTotalTax.lblIGST = entCheckOutDTLList.Sum(x => x.IGSTAmount).ToDecimal();
            txtTotalTax.Value = entCheckOutDTLList.Sum(x => x.TotalTax).ToDecimal();
            txtNetTotal.Value = (txtGross.Value + txtTotalTax.Value) - txtTotalDiscount.Value;

            CalcGrandTotal();
        }
        private void CalcOpeningAndExternalAmt()
        {
            CalcOpeningBalance();
            CalcExternalAmt();  
        }

        private void CalcOpeningBalance()
        {
            try
            {
                if (txtExRate.Value == 0) { return; }
                if(entCheckIn == null) { return; }
                SPGetGuestBillsParam param = new SPGetGuestBillsParam()
                {
                    AccountID = entCheckIn.FK_BillingAccountID.ToInt32(),
                    FromDate = GlobalFunctions.dtFinancialFromDate,
                    ToDate = dtpArrivalDate.Value.AddMilliseconds(-1),
                    BookingID = (entBookings == null ? 0 : entBookings.id),
                    CheckInID = (entCheckIn == null ? 0 : entCheckIn.id),
                    CheckOutID = entCheckOut.id,
                    ExRate = txtExRate.Value,
                    IsGroupTrans = false
                };
                lblOpBalance.DataSource = GlobalMethods.GetGuestBills(param);
                txtOpBalance.Value = lblOpBalance.TotalAmount;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void CalcExternalAmt()
        {
            try
            {
                if (txtExRate.Value == 0) { return; }
                if (entCheckIn == null) { return; } 
                SPGetGuestBillsParam param = new SPGetGuestBillsParam()
                {
                    AccountID = entCheckIn.FK_BillingAccountID.ToInt32(),
                    FromDate = dtpArrivalDate.Value,
                    ToDate = dtpDepartureDate.Value,
                    BookingID = (entBookings == null ? 0 : entBookings.id),
                    CheckInID = (entCheckIn == null ? 0 : entCheckIn.id),
                    CheckOutID = entCheckOut.id,
                    ExRate = txtExRate.Value,
                    IsGroupTrans = false
                };
                lblExternal.DataSource = GlobalMethods.GetGuestBills(param);
                txtExternalAmt.Value = lblExternal.TotalAmount;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private int DateDiff(DateTime d1, DateTime d2)
        {
            try
            {
                TimeSpan span = d2.Subtract(d1);
                return (int)span.TotalDays;
            }
            catch { return 0; }
        }
        private void ShowToolTips()
        {

            try
            {
                tooltip = new ToolTip();
                tooltip.SetToolTip(cmbCheckIn, MessageKeys.MsgSelectCheckIn);
                tooltip.SetToolTip(cmbEmployee, MessageKeys.MsgChooseEmployee);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PostVoucher()
        {
            bool blnNewRecord = true;
            bool blnNewPaymentRecord = true;
            bool blnNewRefundRecord = true;
            entVoucherHdrPayment = new VoucherHDR();
            entVoucherHdrRefund = new VoucherHDR();
            entVoucherHdr = new VoucherHDR();
            if (!NewRecord)
            {
                if ((entCheckOut.FK_VoucherHDRID ?? 0) != 0)
                {
                    entVoucherHdr = dbh.VoucherHDRs.Where(x => x.id == entCheckOut.FK_VoucherHDRID).SingleOrDefault();
                    blnNewRecord = false;
                }
                if ((entCheckOut.FK_PaymentVoucherHDRID ?? 0) != 0)
                {
                    entVoucherHdrPayment = dbh.VoucherHDRs.Where(x => x.id == entCheckOut.FK_PaymentVoucherHDRID).SingleOrDefault();
                    blnNewPaymentRecord = false;
                }
                if ((entCheckOut.FK_RefundVoucherHDRID ?? 0) != 0)
                {
                    entVoucherHdrRefund = dbh.VoucherHDRs.Where(x => x.id == entCheckOut.FK_RefundVoucherHDRID).SingleOrDefault();
                    blnNewRefundRecord = false;
                }
            }

            int iCashorPartyAccountID = entCheckIn.FK_BillingAccountID.ToInt32();
            bool blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(iCashorPartyAccountID);
            string sCashorPartyName = aniHelper.getLedNameFromAccountID(iCashorPartyAccountID);
            string sRentAccountName = aniHelper.getLedNameFromAccountID(GlobalProperties.RentAccountID);

            decimal dcmGrandTotal = txtNetTotal.Value;
            decimal dcExRate = txtExRate.Value;
            decimal dcmOtherPaymentSum = entCheckOutPaymentList.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
            decimal dcmPartyAmount = blnPartyUnderCashInHand ? dcmGrandTotal - dcmOtherPaymentSum : dcmGrandTotal;

            //Voucher Hdr Entry
            GlobalMethods.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , cmbCurrency.SelectedValue.ToString().ToInt32(), txtNetTotal.Value, txtVoucherNo.Text, "H-CO");

            //Voucher DTL Entry
            List<VoucherDTL> entVoucherDtls = new List<VoucherDTL>();

            // Debit Bill Amount to Party or Cash Account
            GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, iCashorPartyAccountID, sRentAccountName, dcExRate, dcmPartyAmount, txtRoom.Text, txtRemarks.Text);
            #region ExtraService Voucher DTL
            if (entCheckOutDTLList.Count > 0)
            {
                decimal dcGross = entCheckOutDTLList.Sum(x => x.Amount).ToDecimal();
                decimal dcDiscount = entCheckOutDTLList.Sum(x => x.DeductionAmount + x.SlabDiscount).ToDecimal();
                decimal dcTax1 = entCheckOutDTLList.Sum(x => x.Tax1Amount).ToDecimal();
                decimal dcTax2 = entCheckOutDTLList.Sum(x => x.Tax2Amount).ToDecimal();
                decimal dcTax3 = entCheckOutDTLList.Sum(x => x.Tax3Amount).ToDecimal();
                decimal dcAddnlTax = entCheckOutDTLList.Sum(x => x.AddnlTaxAmount).ToDecimal();
                decimal dcExciseDuty = entCheckOutDTLList.Sum(x => x.ExciseAmount).ToDecimal();
                decimal dcVAT = entCheckOutDTLList.Sum(x => x.VATAmount).ToDecimal();
                decimal dcCGST = entCheckOutDTLList.Sum(x => x.CGSTAmount).ToDecimal();
                decimal dcSGST = entCheckOutDTLList.Sum(x => x.SGSTAmount).ToDecimal();
                decimal dcIGST = entCheckOutDTLList.Sum(x => x.IGSTAmount).ToDecimal();

                //Credit Gross Amount to ExtraService Account
                if (dcGross != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.ExtraServicesAccountID, sCashorPartyName, dcExRate, dcGross * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit Tax1 
                if (dcTax1 != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.Tax1AccountID, sCashorPartyName, dcExRate, dcTax1 * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit Tax2
                if (dcTax2 != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.Tax2AccountID, sCashorPartyName, dcExRate, dcTax2 * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit Tax3
                if (dcTax3 != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.Tax3AccountID, sCashorPartyName, dcExRate, dcTax3 * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit Excise Duty
                if (dcExciseDuty != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.ExciseDutyAccountID, sCashorPartyName, dcExRate, dcExciseDuty * (-1), txtRoom.Text, txtRemarks.Text);
                //Debit Total Discount 
                if (txtTotalDiscount.Value != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.DiscountAccountID, sCashorPartyName, dcExRate, txtTotalDiscount.Value, txtRoom.Text, txtRemarks.Text);
                //Credit Vat
                if (dcVAT != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.VATAccountID, sCashorPartyName, dcExRate, dcVAT * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit CGST
                if (dcCGST != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.CGSTAccountID, sCashorPartyName, dcExRate, dcCGST * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit SGST
                if (dcSGST != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.SGSTAccountID, sCashorPartyName, dcExRate, dcSGST * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit IGST
                if (dcIGST != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.IGSTAccountID, sCashorPartyName, dcExRate, dcIGST * (-1), txtRoom.Text, txtRemarks.Text);
                //Credit
                if (dcAddnlTax != 0)
                    GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.AdditionalTaxAccountID, sCashorPartyName, dcExRate, dcAddnlTax * (-1), txtRoom.Text, txtRemarks.Text);
            }
            #endregion
            //RoundOff
            decimal dblRoundOff = txtAddnlRoundoff.Value;
            if (dblRoundOff != 0)
                GlobalMethods.AddVoucherDtl(entVoucherDtls, 0, GlobalProperties.RoundOffAccountID, sCashorPartyName, dcExRate, dblRoundOff , txtRoom.Text, txtRemarks.Text);
            List<AnalysisDTL> entAnalysisDTLs = new List<AnalysisDTL>();
            GlobalMethods.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref dbh, entAnalysisDTLs);
            #region Payment Posting

            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entCheckOutPaymentList.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                GlobalMethods.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , cmbCurrency.SelectedValue.ToInt32(), 0, txtVoucherNo.Text, "H-CO-PAY");

                foreach (CheckOutPayment payment in entCheckOutPaymentList)
                {
                    #region isCash
                    if (payment.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = payment.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)payment.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Debit to Cash Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashAccountID, sCashorPartyName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            // Credit From Party Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtRoom.Text, MessageKeys.MsgPayment);
                        }
                    }
                    #endregion
                    #region Non Cash
                    else
                    {
                        int iSelectedBankAccount = (int)payment.FK_AccountID;
                        string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);                      
                        if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            string sCreditCardReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.CreditCardReceived_16);

                            // Debit to Credit Card Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sRentAccountName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * -1, txtRoom.Text, MessageKeys.MsgPayment);
                            }

                            //Debit to Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sCreditCardReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            //Credit From Credit Card Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtRoom.Text, MessageKeys.MsgPayment);
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            string sChequeReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.ChequesReceived_15);

                            //Debit to Cheque Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sRentAccountName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal() * (-1), txtRoom.Text, MessageKeys.MsgPayment);
                            }

                            //Debit to Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sChequeReceivedAccountName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            //Credit From Cheque Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtRoom.Text, MessageKeys.MsgPayment);
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Debit to Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iSelectedBankAccount, sCashorPartyName, dcExRate, payment.Payment.ToDecimal(), txtRoom.Text, MessageKeys.MsgPayment);
                            //Credit From Party Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsPayment, -1, iCashorPartyAccountID, sBankName, dcExRate, payment.Payment.ToDecimal() * (-1), txtRoom.Text, MessageKeys.MsgPayment);
                        }
                    }
                    #endregion
                }
                GlobalMethods.PostVoucher(blnNewPaymentRecord, entVoucherHdrPayment, entVoucherDtlsPayment, ref dbh, entAnalysisDTLs);
            }
            #endregion

            #region Refund Posting

            List<VoucherDTL> entVoucherDtlsRefund = new List<VoucherDTL>();
            if (entCheckOutRefundList.Count() > 0) // Refund Found
            {
                if (entVoucherHdrRefund.id == 0)
                {
                    entVoucherHdrRefund.id = -1;
                }
                //Voucher Hdr Entry
                GlobalMethods.DecorateVoucherHdr(entVoucherHdrRefund, iContextID, "", dtVoucherDate.Value
                    , cmbCurrency.SelectedValue.ToInt32(), 0, txtVoucherNo.Text, "H-CO-REF");
                
                foreach (CheckOutRefund refund in entCheckOutRefundList)
                {
                    #region isCash
                    if (refund.isCash.toBool()) // Cash Refund
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = refund.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)refund.FK_AccountID;
                            string sAccountName = aniHelper.getLedNameFromAccountID(iCashAccountID);
                            // Credit From Cash Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iCashAccountID, sCashorPartyName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            // Debit To Party Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iCashorPartyAccountID, sAccountName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                        }
                    }
                    #endregion

                    #region Non Cash
                    else
                    {
                        int iSelectedBankAccount = (int)refund.FK_AccountID;
                        string sBankName = aniHelper.getLedNameFromAccountID(iSelectedBankAccount);                        
                        if (refund.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                        {
                            string sCreditCardReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.CreditCardReceived_16);

                            // Credit from Credit Card Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, (int)ENAccountLedgers.CreditCardReceived_16, sRentAccountName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Debit to Party Account
                                GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iCashorPartyAccountID, sCreditCardReceivedAccountName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                            }

                            //Credit from Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iSelectedBankAccount, sCreditCardReceivedAccountName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            //Debit to Credit Card Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, (int)ENAccountLedgers.CreditCardReceived_16, sBankName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                        }
                        else if (refund.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            string sChequeReceivedAccountName = aniHelper.getLedNameFromAccountID((int)ENAccountLedgers.ChequesReceived_15);

                            //Credit from Cheque Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, (int)ENAccountLedgers.ChequesReceived_15, sRentAccountName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            if (!blnPartyUnderCashInHand)
                            {
                                // Debit to Party Account
                                GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iCashorPartyAccountID, sChequeReceivedAccountName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                            }

                            //Credit from Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iSelectedBankAccount, sChequeReceivedAccountName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            //Debit to Cheque Received
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, (int)ENAccountLedgers.ChequesReceived_15, sBankName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                        }
                        else if (refund.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || refund.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || refund.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Credit from Bank Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iSelectedBankAccount, sCashorPartyName, dcExRate, refund.Refund.ToDecimal() * -1, txtRoom.Text, "Refund");
                            //Debit to Party Account
                            GlobalMethods.AddVoucherDtl(entVoucherDtlsRefund, -1, iCashorPartyAccountID, sBankName, dcExRate, refund.Refund.ToDecimal(), txtRoom.Text, "Refund");
                        }
                    }
                    #endregion
                }
                GlobalMethods.PostVoucher(blnNewRefundRecord, entVoucherHdrRefund, entVoucherDtlsRefund, ref dbh, entAnalysisDTLs);
            }
            #endregion

        }
        private void InitEntities()
        {                        
            entCurrencys = (List<CurrencyClass>)dbh.CurrencyHDRs.ToList().Select(x => new CurrencyClass { id = x.id, CurrencyName = x.Description + "(" + x.Code + ")" }).ToList();
        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
            sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
            txtGross.Format = NumberFormat;
            lblTotQty.Format = sQtyFormat;            
            txtTotalTax.Format = NumberFormat;
            txtTotalDiscount.Format = NumberFormat;
            txtNetTotal.Format = NumberFormat;
            txtPayment.Format = NumberFormat;
            txtGross.Format = NumberFormat;
            txtAdvance.Format = NumberFormat;
            txtBalance.Format = NumberFormat;
            lblGrandTotal.Format = NumberFormat;
            txtRefund.Format = NumberFormat;
            txtCheckInTotal.Format = NumberFormat;
            txtExRate.Format = NumberFormat;
            lblTotalTax.Format = NumberFormat;
            txtExternalAmt.Format = NumberFormat;
            txtOpBalance.Format = NumberFormat;
            lblOpBalance.Format = NumberFormat;
            lblExternal.Format = NumberFormat;
            txtAddnlRoundoff.Format = NumberFormat;

            lblMandatory2.Visible = lblCurrencyCap.Visible = GlobalFunctions.blnMultiCurrency;
            cmbCurrency.Visible = GlobalFunctions.blnMultiCurrency;
            lblExRateCap.Visible = GlobalFunctions.blnMultiCurrency;
            txtExRate.Visible = GlobalFunctions.blnMultiCurrency;

            lblCancelStatus.Visible = false;
            if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
        }
        private void CalcPaymentTotal()
        {
            txtPayment.Value = entCheckOutPaymentList.Sum(x => x.Payment).ToDecimal();
            txtRefund.Value = entCheckOutRefundList.Sum(x => x.Refund).ToDecimal();


        }
        private void fillServiceByCodeInCurrentRow()
        {
            int _ServiceID = 0;
            if (dgDetails.CurrentCell.Value == null) { return; }
            string sCode = dgDetails.CurrentCell.Value.ToString();
            if (dbh.ExtraServices.Any(x => x.Code == sCode))
            {
                _ServiceID = dbh.ExtraServices.Where(x => x.Code == textbox.Text).First().id;
                fillService(_ServiceID);

            }
            else
            {
                dgDetails.CurrentCell.Value = "";
                if (dgDetails.CurrentRow.Cells[col_FK_ExtraServiceID.Name].Value == null) { return; }
                _ServiceID = dgDetails.CurrentRow.Cells[col_FK_ExtraServiceID.Name].Value.ToString().ToInt32();
                fillService(_ServiceID);
            }
        }
        private void CalcRowAmount(CheckOutExtraServiceDTL extraServiceDTL)
        {
            if (extraServiceDTL != null)
            {
                extraServiceDTL.Amount = (extraServiceDTL.Rate ?? 0)* (extraServiceDTL.Qty ?? 0);
                bool blnUpdateDeductionAmount = dgDetails.CurrentCell.OwningColumn.Name != col_DeductionAmount.Name;
                CalculateSlab(blnUpdateDeductionAmount, extraServiceDTL);
                CalcNetTotal();
            }
        }
        private bool IsExtraSericeChanged()
        {
            if (dgDetails.CurrentCell != null && dgDetails.CurrentCell.Tag != null && dgDetails.CurrentCell.Value != null)
            {
                if (dgDetails.CurrentCell.OwningColumn.Name == col_Service.Name)
                    return dgDetails.CurrentCell.Value.ToString2() != dgDetails.CurrentCell.Tag.ToString2();
            }
            return false;
        }
        private void CalculateSlab(bool blnUpdateDeductionAmount, CheckOutExtraServiceDTL extraServiceDTL)
        {
            if (extraServiceDTL != null)
            {
                List<Slab> slabs = null;
                if (IsExtraSericeChanged())
                {
                    int iExtraServID = extraServiceDTL.FK_ExtraServiceID.ToInt32();
                    slabs = (from rs in dbh.ExtraServiceSlabs
                             join s in dbh.Slabs on rs.FK_SlabID equals s.id
                             where rs.FK_ExtraServiceID == iExtraServID
                             select s).ToList();
                }
                extraServiceDTL.CalculateSlabAmount(dbh, slabs, blnUpdateDeductionAmount);
            }
        }
        
        private void ClearGuestInfo()
        {
            Guestid = 0; iRoomId = 0; iBookingId = 0; dCheckInPayment = 0;
            txtTelephone.Text = txtMobile.Text = ""; txtGuest.Text = ""; txtRoom.Text = "";
            txtAdd1.Text = "";
            DeductionPerc = 0; txtAdvance.Value = 0; txtCheckInTotal.Value = 0;
            txtNoOfDays.Value = 0;
            entCheckIn = new CheckIn();
            entBookings = new Booking();
            entCheckInPaymentlist = new List<CheckInPayment>();
            entGuest = new Guests();
            e_GuestDTLs = new GuestDTLs();
            DeductionPerc = 0;
            DefaultCreditCard = 0;
            entGuestAccountID = 0;
            DefaultCreditCardNumber = "";
            entRooms = new Rooms();
            entBookingPaymentlist = new List<BookingPayment >();
        }
        private void LoadGuestInfo(int iCheckInId)
        {
            try
            {
                entCheckIn = dbh.CheckIns.Where(x => x.id == iCheckInId).SingleOrDefault();
                if (entCheckIn != null && cmbCheckIn.Text != "")
                {
                    Guestid = entCheckIn.FK_GuestID.ToInt32();
                    iRoomId = entCheckIn.FK_RoomID.ToInt32();
                    iBookingId = entCheckIn.FK_BookingID.ToInt32();
                    dtpArrivalDate.Value = entCheckIn.ArrivalDate.Value;
                    dtpDepartureDate.Value = entCheckIn.DepartureDate.Value;
                    dtpDepartureDate.Tag = dtpDepartureDate.Value;
                    txtNoOfDays.Value = entCheckIn.NoofDays.toInt32();
                    cmbCurrency.SelectedValue = entCheckIn.FK_CurrencyHdrID.ToInt32();
                    entBookings = dbh.Bookings.Where(x => x.id == iBookingId).SingleOrDefault();
                    entCheckInPaymentlist = dbh.CheckInPayments.Where(x => x.FK_CheckInID == entCheckIn.id).ToList();
                    txtCheckInTotal.Value = entCheckIn.GrandTotal.ToDecimal();
                    if (entCheckInPaymentlist != null)
                    {
                        dCheckInPayment = entCheckInPaymentlist.Sum(x => x.Payment).ToDecimal();
                    }
                    #region Guest Details
                    entGuest = dbh.Guests.Where(x => x.id == Guestid).SingleOrDefault();
                    e_GuestDTLs = dbh.GuestDTLs.Where(x => x.FK_GuestID == Guestid).SingleOrDefault();
                    if (e_GuestDTLs != null)
                    {
                        txtGuest.Text = entGuest.Name; txtGuest.Tag = entGuest.id;
                        txtTelephone.Text = e_GuestDTLs.Telephone;
                        txtMobile.Text = e_GuestDTLs.Mobile;
                        txtAdd1.Text = e_GuestDTLs.Address1;
                        DeductionPerc = e_GuestDTLs.DiscountPerc.Value;
                        DefaultCreditCard = e_GuestDTLs.FK_CreditCardType.ToInt32();
                        DefaultCreditCardNumber = e_GuestDTLs.CreditCardNo;
                        entGuestAccountID = entGuest.FK_AccountID.ToInt32();
                    }
                    #endregion
                    #region Room Details
                    entRooms = dbh.Rooms.Where(x => x.id == iRoomId).SingleOrDefault();
                    if (entRooms != null) txtRoom.Text = entRooms.Name;
                    #endregion
                    #region Booking Details
                    entBookings = dbh.Bookings.Where(x => x.id == iBookingId).SingleOrDefault();
                    entBookingPaymentlist = dbh.BookingPayments.Where(x => x.FK_BookingID == iBookingId).ToList();
                    if (entBookingPaymentlist != null)
                    {
                        dBookingPayment = entBookingPaymentlist.Sum(x => x.Payment).ToDecimal();

                    }
                    #endregion
                    txtAdvance.Value = dBookingPayment + dCheckInPayment;
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void SetDefaultDateAndTime()
        {
            try
            {
                dtpArrivalDate.Value = GlobalMethods.GetDefaultArrivalTime();
                dtpDepartureDate.Value = GlobalMethods.GetDefaultDepartureTime(dtpArrivalDate.Value);
                dtpDepartureDate.Tag = dtpDepartureDate.Value;
                txtNoOfDays.Value = 1;
            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Public Methods
        public override void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            dbh = atHotelContext.CreateContext();
            List<UpDownData> _Vouchers = dbh.CheckOuts.OrderByDescending(x => x.id)
                .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.Items.Clear();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }
        public override void ReLoadData(string VoucherNo)
        {
            CheckOut checkOut = dbh.CheckOuts.Where(x => x.VoucherNo == VoucherNo &&
                                        x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).SingleOrDefault();
            if (checkOut != null)
            {
                ReLoadData(checkOut.id);
                onPopulate();
                AfterOnPopulate();
            }
        }
        public override void ReLoadData(int ID)
        {
            try
            {
                dbh = atHotelContext.CreateContext();
                #region CheckOut Data
                entCheckOut = dbh.CheckOuts.Where(x => x.id == ID).SingleOrDefault();
                if (entCheckOut != null)
                {
                    ReLoadData(entCheckOut);                                      
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void ReLoadData(CheckOut checkOut)
        {
            entCheckOut = checkOut;
            NewRecord = false;

            #region Add Inactive Accounts
            #region Employee
            if (entCheckOut.FK_EmployeeID != null)
            {
                if (entEmployees.Where(x => x.id == entCheckOut.FK_EmployeeID).ToList().Count == 0)
                {
                    Employee _Employee = new Employee();
                    _Employee = dbh.Employees.Where(x => x.id == entCheckOut.FK_EmployeeID).SingleOrDefault();
                    entEmployees.Add(_Employee);
                    objLib.fnFillCombo(ref cmbEmployee, entEmployees, "Name", "id");
                }
            }
            #endregion

            #region CheckIns
            if (entCheckOut.FK_CheckInID != null) 
            {
                if (entCheckIns.Where(x => x.id == entCheckOut.FK_CheckInID).ToList().Count == 0)
                {
                    CheckIn _CheckIn = new CheckIn();
                    _CheckIn = dbh.CheckIns.Where(x => x.id == entCheckOut.FK_CheckInID).SingleOrDefault();
                    entCheckIns.Add(_CheckIn);
                    objLib.fnFillCombo(ref cmbCheckIn, entCheckIns, "VoucherNo", "id");
                }
            }
            #endregion
            #endregion

            txtVoucherNo.Text = entCheckOut.VoucherNo;
            dtVoucherDate.Value = entCheckOut.VoucherDate.Value;
            cmbCheckIn.SelectedValue = entCheckOut.FK_CheckInID;
            txtPayment.Value = entCheckOut.Payment.ToDecimal();
            txtBalance.Value = entCheckOut.Balance.ToDecimal();
            dtpDepartureDate.Value = entCheckOut.DepartureDate.Value;
            dtpDepartureDate.Tag = dtpDepartureDate.Value;
            txtNoOfDays.Text = entCheckOut.NoofDays.ToString();
            txtNetTotal.Value = entCheckOut.ExtraServices.ToDecimal();
            txtRefund.Value = entCheckOut.Refund.ToDecimal();
            cmbCurrency.SelectedValue = entCheckOut.FK_CurrencyHdrID;
            txtExRate.Value = entCheckOut.ExRate.ToDecimal();
            //lblGrandTotal.Value = entCheckOut.GrandTotal.ToDecimal();
            if (entCheckOut.FK_EmployeeID != null)
            {
                cmbEmployee.SelectedValue = entCheckOut.FK_EmployeeID;
            }
            txtRemarks.Text = entCheckOut.Remarks;
            txtAddnlRoundoff.Value = entCheckOut.AddnlRoundoff ?? 0;
            if (entCheckOut.Cancelled.toBool())
            {
                lblCancelStatus.Text = MessageKeys.MsgCancelledVoucher;
                lblCancelStatus.Visible = true;
                EditButton.Visible = SaveButton.Visible = false;
            }
            else
            {
                lblCancelStatus.Text = "--";
                lblCancelStatus.Visible = false;
                EditButton.Visible = SaveButton.Visible = true;
            }
            #endregion
            #region Reload Extra Service Details


            var CurrentDtl = (from pdtl in dbh.CheckOutExtraServiceDTLs
                              join prd in dbh.ExtraServices on pdtl.FK_ExtraServiceID equals prd.id
                              where pdtl.FK_CheckOutID == entCheckOut.id
                              select new { pdtl, prd }).ToList();
            CurrentDtl.ForEach(x =>
            {
                x.pdtl.ServiceCode = x.prd.Code;
                x.pdtl.ServiceName = x.prd.Name;
            });
            entCheckOutDTLList = CurrentDtl.Select(x => x.pdtl).OrderBy(x => x.id).ToList();
            entOldCheckOutDTLList = new List<CheckOutExtraServiceDTL>(entCheckOutDTLList);
            #endregion
            #region Reload Payment Details
            entCheckOutPaymentList = dbh.CheckOutPayments.Where(x => x.FK_CheckOutID == entCheckOut.id).ToList();
            entOldCheckOutPaymentList = new List<CheckOutPayment>(entCheckOutPaymentList);
            #endregion
            #region Reload Refund Details
            entCheckOutRefundList = dbh.CheckOutRefunds.Where(x => x.FK_CheckOutID == entCheckOut.id).ToList();
            entOldCheckOutRefundList = new List<CheckOutRefund>(entCheckOutRefundList);
            #endregion
            BindGrid();
            LoadFullSerialNo();
            CalcPaymentTotal();
            CalcOpeningAndExternalAmt();
            CalcNetTotal();
        }
        public void CheckOut(atACCHotelEntities db,int iCheckInID)
        {
            CheckOutView_atInitialise();
            CheckOutView_atAfterInitialise();
            dbh = db;
            CheckOut checkOut = dbh.CheckOuts.Where(x => x.FK_CheckInID == iCheckInID).SingleOrDefault();
            if (checkOut == null)
            {
                NewRecord = true;
                GetSeqNo();
                cmbCheckIn.SelectedValue = iCheckInID;
            }
            else
            {
                ReLoadData(checkOut);
            }
            SaveData();
        }
        #endregion

        #region Form event
        private void dtpDepartureDate_ValueChanged(object sender, EventArgs e)
        {
            if (this.IsActiveControl(sender, true))
            {
                txtNoOfDays.Text = GlobalMethods.GetNoOfDays(dtpArrivalDate.Value, dtpDepartureDate.Value).ToString();
                using (CheckInView view = new CheckInView())
                {
                    txtCheckInTotal.Value = view.GetNewNetTotal(dbh, cmbCheckIn.SelectedValue.ToInt32(), dtpDepartureDate.Value);
                    CalcGrandTotal();
                }
            }
        }
        private void txtAddnlRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
            if(e.KeyCode != Keys.Enter || e.KeyCode != Keys.Tab)
            {
                CalcGrandTotal();
            }
        }
        private void txtRemarks_KeyDown(object sender, KeyEventArgs e)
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
        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (cmbCheckIn.Text.Trim() == "")
            { 
                errProvider.SetError(cmbCheckIn, MessageKeys.MsgSelectCheckIn); cmbCheckIn.Focus(); 
            }
            else
            {
                CheckInView view = new CheckInView(cmbCheckIn.SelectedValue.ToInt32());
                view.StartPosition = FormStartPosition.Manual;
                view.Left = this.Parent.Parent.Parent.Left + this.Parent.Parent.Left + this.Parent.Left + this.Left;
                view.Top = this.Parent.Parent.Parent.Top + this.Parent.Parent.Top + this.Parent.Top + this.Top;
                view.HideCheckOutButton = true;
                view.ShowDialog();
                ClearGuestInfo();
                LoadGuestInfo(cmbCheckIn.SelectedValue.ToInt32());
                CalcOpeningAndExternalAmt();
                CalcNetTotal();
            }
        }
        private void cmbCheckIn_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    dgDetails.Focus();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbCheckIn_SelectedValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!_OnLoad)
                {
                    int iCheckInID = cmbCheckIn.SelectedValue.ToInt32();
                    CheckOut checkOut = dbh.CheckOuts.Where(x => x.FK_CheckInID == iCheckInID).FirstOrDefault();
                    if (checkOut != null)
                    {
                        ClearGuestInfo();
                        LoadGuestInfo(cmbCheckIn.SelectedValue.ToInt32());
                        ReLoadData(checkOut.id);
                        onPopulate();
                        AfterOnPopulate();
                    }
                    else
                    {
                        ClearGuestInfo();   
                        LoadGuestInfo(cmbCheckIn.SelectedValue.ToInt32());
                        CalcOpeningAndExternalAmt();
                        CalcNetTotal();
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                throw;
            }
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            decimal PayAmt = lblGrandTotal.Value - (txtAdvance.Value - txtRefund.Value);
            CheckOutPaymentView payment = new CheckOutPaymentView(entCheckOutPaymentList, PayAmt, NumberFormat, DefaultCreditCard, DefaultCreditCardNumber);
            if (payment.ShowDialog() == DialogResult.OK)
            {
                CalcPaymentTotal();
                CalcGrandTotal();
            }
        }
        private void btnRefund_Click(object sender, EventArgs e)
        {
            decimal PayAmt = lblGrandTotal.Value - (txtAdvance.Value + txtPayment.Value);
            PayAmt = Math.Abs(PayAmt);
            CheckOutRefundView payment = new CheckOutRefundView(entCheckOutRefundList, PayAmt, NumberFormat, DefaultCreditCard, DefaultCreditCardNumber);
            if (payment.ShowDialog() == DialogResult.OK)
            {
                CalcPaymentTotal();
                CalcGrandTotal();
            }
        }
        private void cmbCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.ValueMember == "") { return; }
                if (cmbCurrency.SelectedValue == null) { return; }
                int iCurrencyID = cmbCurrency.SelectedValue.ToString2().ToInt32();

                CurrencyClass entCurrency = entCurrencys.Where(x => x.id == iCurrencyID).Single();
                Company company = dbh.Companies.Single();
                int _sourcecurrencyId = company.FK_Currency.toInt32();
                int _destinationCurrencyID = entCurrency.id;
                if (_sourcecurrencyId == _destinationCurrencyID)
                {
                    txtExRate.Enabled = false;
                }
                else
                {
                    txtExRate.Enabled = true;
                }
                txtExRate.Value = aniHelper.getExchangeRate(_sourcecurrencyId, _destinationCurrencyID).ToDecimal();
                ApplyExRate();
            }
            catch (Exception) { }
        }
        private void txtExRate_Enter(object sender, EventArgs e)
        {
            previousExRate = txtExRate.Value;
        }
        private void txtExRate_KeyUp(object sender, KeyEventArgs e)
        {
            ApplyExRate();
        }
        private void btnUpdateArrival_Click(object sender, EventArgs e)
        {
            //dtpArrivalDate.Value = DateTime.Now;
            //txtNoOfDays.Text = GlobalMethods.GetNoOfDays(dtpArrivalDate.Value, dtpDepartureDate.Value).ToString();            
        }
        private void btnUpdateDeparture_Click(object sender, EventArgs e)
        {
            ActiveControl = dtpDepartureDate;
            dtpDepartureDate.Value = DateTime.Now;            
        }
        #endregion

        #region Framework events
        private void CheckOutView_atInitialise()
        {
            try
            {
                InitEntities();
                InitControls();
                LoadSettings();
                InitGridColumns();
                ApplyGridStyles();
                ShowToolTips();
                PopulateCheckIns();
                PopulateCombos();
                SetSlabsCaption();
                SettingsButton.Visible = true; ShareButton.Visible = true; btnUpdateArrival.Visible = false;                      
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void CheckOutView_Shown(object sender, EventArgs e)
        {
            if (_CheckInId != 0)
            {
                CheckOut checkOut = dbh.CheckOuts.Where(x => x.FK_CheckInID == _CheckInId).FirstOrDefault();
                if (checkOut != null)
                {
                    ReLoadData(checkOut.id);
                    onPopulate();
                    AfterOnPopulate();
                }
                else
                {
                    cmbCheckIn.SelectedValue = _CheckInId;
                    ClearGuestInfo();
                    LoadGuestInfo(cmbCheckIn.SelectedValue.ToInt32());
                    CalcOpeningAndExternalAmt();
                    CalcNetTotal();
                }
            }
        }
        private void CheckOutView_atAfterInitialise()
        {
            try
            {                                   
                CheckOutView_atNewClick(null);
                SetDefaultDateAndTime();
                if (GlobalFunctions.LanguageCulture == "ar-QA")
                {
                    pnlflow.Location = new Point(pnlflow.Location.X - 20, 2);
                }
                _OnLoad = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void CheckOutView_atNewClick(object source)
        {
            try
            {
                PopulateCheckOut();                
                FnClearAll();
                ClearGuestInfo();
                BindGrid();
                SetDefaultComboValues();
                SetDefaultDateAndTime();
                GetSeqNo();
                PopulateCheckIns();
                CalcNetTotal();
                cmbCheckIn.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool CheckOutView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    dbh = atHotelContext.CreateContext();
                    GetSeqNo();
                }
                SaveData();
                //if (entGuestAccountID != 0)
                //{
                //    AccountLedger entGuestLedger = dbh.AccountLedgers.Where(x => x.id == entGuestAccountID).SingleOrDefault();
                //    entGuestLedger.LedgerName = txtGuest.Text;
                //    entGuestLedger.Status = 0;
                //    dbh.ObjectStateManager.ChangeObjectState(entGuestLedger, EntityState.Modified);

                //    entGuest = dbh.Guests.Where(x => x.FK_AccountID == entGuestAccountID).SingleOrDefault();
                //    entGuest.Active = false;
                //    dbh.ObjectStateManager.ChangeObjectState(entGuest, EntityState.Modified);
                //}
                dbh.SaveChanges();
                GlobalProperties.RefreshDashboard = true;
                GlobalMethods.ResetDashboardRefreshVersion();
                return true;
            }
            catch (UpdateException updEx)
            {
                dbh.DetachAllHotelEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_CheckOutVoucherNo"))
                    {
                        return CheckOutView_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbh.DetachAllHotelEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool CheckOutView_atValidate(object source)
        {
            try
            {
                if (txtVoucherNo.Text.Trim() == "") { errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered); txtVoucherNo.Focus(); return false; }
                if (cmbCheckIn.Text.Trim() == "") { errProvider.SetError(cmbCheckIn, MessageKeys.MsgSelectCheckIn); cmbCheckIn.Focus(); return false; }
                if (GlobalFunctions.blnMultiCurrency)
                {
                    if (cmbCurrency.SelectedValue == null) { errProvider.SetError(cmbCurrency, MessageKeys.MsgCurrencyMustBeSelected); cmbCurrency.Focus(); return false; }
                }
                if(dtpDepartureDate.Value > DateTime.Now)
                {
                    { errProvider.SetError(dtpDepartureDate, MessageKeys.MsgDepartureDateMustBeLessThanCurrentDate ); dtpDepartureDate.Focus(); return false; }
                }
                if (cmbEmployee.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbEmployee, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbEmployee.Focus();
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
        private bool CheckOutView_atAfterSave(object source)
        {
            try
            {
                if (GlobalProperties.PrintWhileSavingInCheckOut)
                {
                    PrintClick();
                }
                if (GlobalProperties.SendEmailWhileSavingInCheckOut)
                {
                    SendEmail();
                }
                if (GlobalProperties.SendSMSWhileSavingInCheckOut)
                {
                    SendSMS();
                }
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
        private void CheckOutView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vCheckIn = entCheckOutList.Select(x => new { id = x.id, VoucherNo = x.VoucherNo }).OrderByDescending(x => x.id); //**Specify the Fields for Searching Option**//
                e.SearchEntityList = vCheckIn;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        private bool CheckOutView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {

                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vBookings = new { id = 0, VoucherNo = "" };
                    ReLoadData(e.GetSelectedEntity().Cast(vBookings).id);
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
        private bool CheckOutView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void CheckOutView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                cmbCheckIn.Focus();
                ApplyLoginUserSettings();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool CheckOutView_atPrint(object source)
        {
            try
            {
                if (entCheckOut.id == 0)
                {
                    atMessageBox.Show(MessageKeys.MsgSaveInvoiceBeforePrint, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                printInvoice.PrintOut("Hotel Check Out", entCheckOut.id, 0, GlobalProperties.PrintPreview);
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Preview);
                return false;
            }
        }
        private bool CheckOutView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                GlobalMethods.DeleteVoucher(entCheckOut.FK_VoucherHDRID, ref dbh);
                GlobalMethods.DeleteVoucher(entCheckOut.FK_PaymentVoucherHDRID, ref dbh);
                GlobalMethods.DeleteVoucher(entCheckOut.FK_RefundVoucherHDRID, ref dbh);
                GlobalMethods.DeleteRoomStatusRegister(dbh, ENMVMTTransactionType.HTL_CheckOut, entCheckIn);
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entCheckOut.Cancelled = true;
                    dbh.ObjectStateManager.ChangeObjectState(entCheckOut, EntityState.Modified);
                }
                else
                {
                    foreach (CheckOutPayment Payment in entCheckOutPaymentList) //**Delete Payments **
                    {
                        dbh.CheckOutPayments.DeleteObject(Payment);
                    }
                    foreach (CheckOutExtraServiceDTL dtl in entOldCheckOutDTLList) //**Delete Extra Service**
                    {
                        dbh.CheckOutExtraServiceDTLs.DeleteObject(dtl);
                    }
                    dbh.DeleteObject(entCheckOut);        //**Delete CheckOut**
                }
                //if (entGuestAccountID != 0)
                //{
                //    AccountLedger entGuestLedger = dbh.AccountLedgers.Where(x => x.id == entGuestAccountID).SingleOrDefault();
                //    entGuestLedger.LedgerName = txtGuest.Text;
                //    entGuestLedger.Status = 1;
                //    dbh.ObjectStateManager.ChangeObjectState(entGuestLedger, EntityState.Modified);

                //    entGuest = dbh.Guests.Where(x => x.FK_AccountID == entGuestAccountID).SingleOrDefault();
                //    entGuest.Active = true;
                //    dbh.ObjectStateManager.ChangeObjectState(entGuest, EntityState.Modified);
                //}
                dbh.SaveChanges();
                GlobalProperties.RefreshDashboard = true;
                GlobalMethods.ResetDashboardRefreshVersion();
                if (GlobalFunctions.blnMobileIntegration) { GlobalFunctions.AddToFireBase("REPORT"); }
                return true;
            }
            catch (Exception ex)
            {
                dbh.DetachAllHotelEntities();
                ExceptionManager.Process(ex, ENOperation.Delete);
                return false;
            }
        }
        private void CheckOutView_atAfterDelete(object source)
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

        #region GridMethods
        private void LoadCurrentSerialNo()
        {
            if (dgDetails.CurrentRow == null) { return; }
            dgDetails.CurrentRow.Cells[col_slno.Name].Value = dgDetails.CurrentRow.Cells[col_slno.Name].RowIndex + 1;
        }
        private void LoadFullSerialNo()
        {
            int i = 1;
            foreach (DataGridViewRow row in dgDetails.Rows)
            {
                row.Cells[col_slno.Name].Value = i;
                i = i + 1;
            }

        }
        private CheckOutExtraServiceDTL getCurrent()
        {
            try
            {

                if (dgDetails.CurrentRow != null)
                {
                    CheckOutExtraServiceDTL ExtraServiceDTL = (CheckOutExtraServiceDTL)dgDetails.CurrentRow.DataBoundItem;
                    return ExtraServiceDTL;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
        private void BindGrid()
        {
            try
            {
                dgDetails.AutoGenerateColumns = false;
                bindExtraServiceDTL.DataSource = null;
                bindExtraServiceDTL.DataSource = entCheckOutDTLList;
                dgDetails.DataSource = bindExtraServiceDTL;
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void InitGridColumns()
        {
            try
            {
                
                //col_DeductionPerc.Visible=GlobalFunctions.blnDeductionPerc;
                //col_DeductionAmount.Visible=GlobalFunctions.blnDeductionAmount;
                col_SlabDiscount.Visible = GlobalFunctions.blnSlabDiscountinService;
                col_SlabDiscountPerc.Visible = GlobalFunctions.blnSlabDiscountinService;
                //col_TotalTax.Visible=GlobalFunctions.blnTotalTax;
                //col_NetAmount.Visible=GlobalFunctions.blnNetAmount;
                //  col_FK_DiscountSlabID.Visible=GlobalFunctions.blnDiscountSlabID;
                // col_TotalDiscount.Visible = GlobalFunctions.blnTotalDiscount;
                //col_TaxableAmount.Visible = GlobalFunctions.blnTaxableAmount;
                //col_FK_GSTSlabID.Visible = GlobalFunctions.blnGSTSlabID;
                //col_FK_VATSlabID.Visible = GlobalFunctions.blnFK_VATSlabIDe;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTaxinService;
                col_ExciseAmount.Visible = GlobalFunctions.blnExciseDutyInService;
                // col_FK_ExciseSlabID.Visible = GlobalFunctions.blnExciseSlabID);
                //col_ExciseAmount.Visible=GlobalFunctions.ExcisePerc;
                //col_ExciseAmount.Visible=GlobalFunctions.ExciseAmount;
                // col_FK_TAX1SlabID.Visible=GlobalFunctions.FK_TAX1SlabID;
                col_VATAmount.Visible = GlobalFunctions.blnVATinService;
                col_VATPerc.Visible = GlobalFunctions.blnVATinService;
                col_Tax1Amount.Visible = GlobalFunctions.blnTAX1inService;
                col_Tax1Perc.Visible = GlobalFunctions.blnTAX1inService;
                // col_FK_TAX2SlabID.Visible=GlobalFunctions.blnTAX2SlabID;
                col_Tax2Amount.Visible = GlobalFunctions.blnTAX2inService;
                col_Tax2Perc.Visible = GlobalFunctions.blnTAX2inService;
                //col_FK_TAX3SlabID.Visible=GlobalFunctions.blnTAX3SlabID;
                col_Tax3Amount.Visible = GlobalFunctions.blnTAX3inService;
                col_Tax3Perc.Visible = GlobalFunctions.blnTAX3inService;
                // col_AddnlTaxPerc.Visible = GlobalFunctions.blnAddnlTaxPerc;
                col_AddnlTaxAmount.Visible = GlobalFunctions.blnAddnlTaxinService;
                //col_FK_AddnlTaxSlabID.Visible=GlobalFunctions.blnAddnlTaxSlabID;
                col_Tax1Amount.HeaderText = GlobalFunctions.Tax1Caption + " " + MessageKeys.MsgAmount;
                col_Tax2Amount.HeaderText = GlobalFunctions.Tax2Caption + " " + MessageKeys.MsgAmount;
                col_Tax3Amount.HeaderText = GlobalFunctions.Tax3Caption + " " + MessageKeys.MsgAmount;
                col_Tax1Perc.HeaderText = GlobalFunctions.Tax1Caption + " %";
                col_Tax2Perc.HeaderText = GlobalFunctions.Tax2Caption + " %";
                col_Tax3Perc.HeaderText = GlobalFunctions.Tax3Caption + " %";

                col_InclusiveRate.Visible = GlobalFunctions.blnInclusiveRateInPurchase;

                if (GlobalFunctions.blnGSTinService)
                {
                    col_SGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInPurchaseInvoice);
                    col_SGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.SGSTColumnInPurchaseInvoice);
                    col_IGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInPurchaseInvoice);
                    col_IGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.IGSTColumnInPurchaseInvoice);
                    col_CGSTAmount.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInPurchaseInvoice);
                    col_CGSTPerc.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.CGSTColumnInPurchaseInvoice);
                }
                else
                {
                    col_SGSTAmount.Visible = false;
                    col_SGSTPerc.Visible = false;
                    col_IGSTAmount.Visible = false;
                    col_IGSTPerc.Visible = false;
                    col_CGSTAmount.Visible = false;
                    col_CGSTPerc.Visible = false;
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
        private void ApplyGridStyles()
        {
            try
            {
                col_Qty.DefaultCellStyle.Format = sQtyFormat;
                col_Rate.DefaultCellStyle.Format = NumberFormat;
                col_Amount.DefaultCellStyle.Format = NumberFormat;
                col_DeductionPerc.DefaultCellStyle.Format = NumberFormat;
                col_DeductionAmount.DefaultCellStyle.Format = NumberFormat;
                col_TotalTax.DefaultCellStyle.Format = NumberFormat;
                col_NetAmount.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscountPerc.DefaultCellStyle.Format = NumberFormat;
                col_SlabDiscount.DefaultCellStyle.Format = NumberFormat;
                col_TotalDiscount.DefaultCellStyle.Format = NumberFormat;
                col_TaxableAmount.DefaultCellStyle.Format = NumberFormat;
                col_CGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_CGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_SGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_SGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_IGSTPerc.DefaultCellStyle.Format = NumberFormat;
                col_IGSTAmount.DefaultCellStyle.Format = NumberFormat;
                col_VATPerc.DefaultCellStyle.Format = NumberFormat;
                col_VATAmount.DefaultCellStyle.Format = NumberFormat;
                col_ExcisePerc.DefaultCellStyle.Format = NumberFormat;
                col_ExciseAmount.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax1Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax2Amount.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Perc.DefaultCellStyle.Format = NumberFormat;
                col_Tax3Amount.DefaultCellStyle.Format = NumberFormat;
                col_AddnlTaxPerc.DefaultCellStyle.Format = NumberFormat;
                col_AddnlTaxAmount.DefaultCellStyle.Format = NumberFormat;
                col_InclusiveRate.DefaultCellStyle.Format = NumberFormat;
                lblTotQty.Format = sQtyFormat;
                lblGrandTotal.Format = NumberFormat;
            }
            catch (Exception)
            {

                throw;
            }

        }
        private void fillService(int _ServiceID)
        {
            if (txtExRate.Value == 0) { return; }
            CheckOutExtraServiceDTL cesd = getCurrent();
            if (cesd != null)
            {
                ExtraServices service = dbh.ExtraServices.Where(x => x.id == _ServiceID).Single();
                dgDetails.CurrentRow.Cells[col_Service.Name].Value = service.Name.ToString();
                dgDetails.CurrentRow.Cells[col_Code.Name].Value = service.Code.ToString();
                cesd.FK_ExtraServiceID = _ServiceID;
                cesd.Rate = service.Rate / txtExRate.Value;
                cesd.InclusiveRate = cesd.Rate;
                cesd.DeductionPerc = DeductionPerc;
                dgDetails.CurrentCell = MoveForward(dgDetails.CurrentCell);
            }
        }
        private DataGridViewCell MoveForward(DataGridViewCell _currentCell)
        {
            int row_index = _currentCell.OwningRow.Index;
            int col_index = _currentCell.OwningColumn.Index;
            DataGridViewCell cell = dgDetails.Rows[row_index].Cells[col_index + 1];
            if (cell.Visible && cell.ReadOnly == false)
            {
                return cell;
            }
            else
            {
                return MoveForward(cell);
            }
        }

        #endregion

        #region Grid Events
        private void dgDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            try
            {
                if (e.Control is DataGridViewComboBoxEditingControl)
                {
                    cb = (DataGridViewComboBoxEditingControl)e.Control;
                    if (cb != null)
                    {
                        cb.DropDownStyle = ComboBoxStyle.DropDown;
                        cb.AutoCompleteMode = AutoCompleteMode.Suggest;
                        cb.Validating -= new CancelEventHandler(cb_Validating);
                        cb.Validating += new CancelEventHandler(cb_Validating);
                        cb.KeyDown -= new KeyEventHandler(cb_KeyDown);
                        cb.KeyDown += new KeyEventHandler(cb_KeyDown);
                        cb.Focus();
                    }
                }
                if (e.Control is DataGridViewTextBoxEditingControl)
                {
                    textbox = (DataGridViewTextBoxEditingControl)e.Control;
                    if (textbox != null)
                    {
                        textbox.KeyPress += new KeyPressEventHandler(textbox_KeyPress);
                        textbox.KeyUp -= new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyUp += new KeyEventHandler(textbox_KeyUp);
                        textbox.KeyDown -= new KeyEventHandler(textbox_KeyDown);
                        textbox.KeyDown += new KeyEventHandler(textbox_KeyDown);

                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
            }
        }
        void textbox_KeyDown(object sender, KeyEventArgs e)
        {
            sKeyChar = string.Empty;
            if (e.KeyCode == Keys.Return)
            {
                int index = dgDetails.SelectedCells[0].OwningRow.Index;
                if (textbox.Text.Trim() != "")
                {
                    ExtraServices _service = dbh.ExtraServices.Where(x => x.Name == textbox.Text.Trim()).SingleOrDefault();
                    if (_service != null)
                    {
                        fillService(_service.id);
                    }
                }
                dgDetails.CurrentCell = dgDetails.Rows[index].Cells[col_Code.Index + 1];
            }

        }
        void textbox_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {

                if (dgDetails.CurrentCell.OwningColumn.Name == col_Service.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
                {
                    if (e.KeyCode == Keys.Return) { return; }
                    if (e.KeyCode == Keys.Escape) { return; }
                    if (e.KeyCode == Keys.Back) { return; }
                    if (sKeyChar == string.Empty) { return; }

                    e.Handled = true;
                    int _SelectedService;

                    ExtraServiceSearchView frm = new ExtraServiceSearchView(sKeyChar, ENExtraServiceTypes.Default);
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        _SelectedService = frm.selectedServiceID;
                        fillService(_SelectedService);
                    }
                    else
                    {
                        textbox.Text = "";
                    }
                }
            }
            catch { }

        }
        void cb_KeyDown(object sender, KeyEventArgs e)
        {


        }

        private void dgDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dgDetails.CurrentCell.Tag = dgDetails.CurrentCell.Value ?? string.Empty;
        }

        void cb_Validating(object sender, CancelEventArgs e)
        {
            // Create New Service If Not Exist
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Service.Name)
            {
                if (dgDetails.LastKey == Keys.Enter)
                {
                    if (cb.SelectedIndex == -1 && cb.Text != "")
                    {
                        //NewProductView frm = new NewProductView(0, iContextID);
                        //if (frm.ShowDialog() == DialogResult.OK)
                        //{

                        //}
                    }
                }
            }
        }
        void textbox_KeyPress(object sender, KeyPressEventArgs e)
        {
            sKeyChar = e.KeyChar.ToString();
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (Char.IsDigit(e.KeyChar)) return;
                if (Char.IsControl(e.KeyChar)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).Text.Contains('.') == false)) return;
                if ((e.KeyChar == '.') && ((sender as TextBox).SelectionLength == (sender as TextBox).TextLength)) return;
                e.Handled = true;
            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.NotifyCurrentCellDirty(true);
            }
        }
        private void dgDetails_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
        }
        private void dgDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {

                fillServiceByCodeInCurrentRow();

            }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Amount.Name)
            {
                if (dgDetails.CurrentCell.Value == null) { return; }
                CheckOutExtraServiceDTL pdtl = getCurrent();
                if (pdtl != null)
                {
                    if (pdtl.Amount == 0) { }
                    if (pdtl.Qty == 0 && pdtl.Rate == 0)
                    {
                        pdtl.Amount = 0;
                    }
                    else if (pdtl.Qty == 0)
                    {
                        pdtl.Qty = pdtl.Amount / pdtl.Rate;
                    }
                    else if (pdtl.Rate == 0)
                    {
                        pdtl.Rate = pdtl.Amount / pdtl.Qty;
                    }
                }
            }
            CalcRowAmount(getCurrent());
        }

        

        private void dgDetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Code.Name)
            {
                dgDetails.BeginEdit(true);
            }

        }
        private void dgDetails_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgDetails.CurrentCell.OwningColumn.Name == col_Qty.Name || dgDetails.CurrentCell.OwningColumn.Name == col_Rate.Name)
            {
                if (e.FormattedValue == null || e.FormattedValue.ToString2().Trim() == "")
                {
                    //    e.Cancel = true;
                }
            }
        }
        private void dgDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            LoadCurrentSerialNo();
            LoadFullSerialNo();
            CalcNetTotal();
        }
        private void dgDetails_KeyDown(object sender, KeyEventArgs e)
        {


        }
        private void dgDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            CheckOutExtraServiceDTL pdtl = (CheckOutExtraServiceDTL)dgDetails.Rows[e.RowIndex].DataBoundItem;
            if (pdtl != null)
            {
                try
                {
                    int _CurrentProductID = pdtl.FK_ExtraServiceID.toInt32();

                }
                catch (Exception) { }
            }
            LoadCurrentSerialNo();
        }
        #endregion
    }
}
