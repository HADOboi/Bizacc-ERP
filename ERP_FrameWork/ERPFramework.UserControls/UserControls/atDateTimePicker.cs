using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.ComponentModel;
using System.Runtime.InteropServices;
using atACCFramework.UserControls.UserControls;
//using atACC.Framework.NepaliDateConversion;
using atACCORM;
using atACC.CommonExtensions;
using System.Globalization;
namespace atACCFramework.UserControls
{
    [DefaultProperty("Value")]
    [DefaultBindingProperty("Value")]
    [DefaultEvent("ValueChanged")]
    [ComVisible(true)]
    public partial class atDateTimePicker : UserControl
    {
        #region Private Variable
        atACCContextEntities db;
        FinanPeriod period;
        #endregion
        #region Public Methods
        public void SetShortFormat()
        {
            if (!DisbaleShortDateTimeFormat)
                this.Format = DateTimePickerFormat.Short;
        }
        public void SetCustomFormat()
        {
            if (!DisbaleDateTimeFormat)
            {
                this.Format = DateTimePickerFormat.Custom;
                this.CustomFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " +
                    CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
            }
        }
        #endregion
        #region Constructor
        public atDateTimePicker()
        {
            InitializeComponent();
            this.SetStyle(ControlStyles.UserPaint, true);
            db = atContext.CreateContext();
            if (GlobalFunctions2.CurrentFiscalPeriodID != 0)
            {
                if (GlobalFunctions2.entFinanPeriod == null)
                    GlobalFunctions2.entFinanPeriod = db.FinanPeriods.FirstOrDefault(x => x.id == GlobalFunctions2.CurrentFiscalPeriodID);
                period = GlobalFunctions2.entFinanPeriod;                
                if (!DisableCheckingFinancialPeriod)
                {
                    this.MinDate = period.FromDate.ToDateTime();
                    this.MaxDate = period.ToDate.ToDateTime();
                }
            }
            if (isNepaliCalander)
            {
                EnableNepaliCalander(true);
            }
            else
            {
                EnableNepaliCalander(false);
            }
            this.BorderStyle = BorderStyle.None;
            BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Invalidate(true);
        }
        
        #endregion
        #region private Methods
        private void EnableNepaliCalander(bool blnEnable)
        {
            dtpicker.Visible = !blnEnable;
            txtnepalidate.Visible = blnEnable;
            btndatepick.Visible = blnEnable;
            
        }
        #endregion
        #region Events
        public event EventHandler CloseUp;
        public new event EventHandler FontChanged;
        public new event KeyEventHandler KeyDown;
        public new event KeyPressEventHandler KeyPress;
        public new event KeyEventHandler KeyUp;
        public new event EventHandler Leave;
        public event EventHandler FormatChanged;
        public new event MouseEventHandler MouseDown;
        public new event EventHandler MouseEnter;
        public new event EventHandler MouseHover;
        public new event EventHandler MouseLeave;
        public new event MouseEventHandler MouseMove;
        public new event MouseEventHandler MouseUp;
        public new event EventHandler Validated;
        public new event CancelEventHandler Validating;
        public event EventHandler ValueChanged;
        public new event PreviewKeyDownEventHandler PreviewKeyDown;
        #endregion
        #region Control Events
        private void dtpicker_FontChanged(object sender, EventArgs e)
        {
            OnFontChanged(e);
        }
        private void dtpicker_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (KeyPress == null) { return; }
            KeyPress(sender, e);
        }
        private void dtpicker_KeyUp(object sender, KeyEventArgs e)
        {
            if (KeyUp == null) { return; }
            KeyUp(sender, e);
        }
        private void dtpicker_Leave(object sender, EventArgs e)
        {
            if (Leave == null) { return; }
            Leave(sender, e);
        }
        private void dtpicker_FormatChanged(object sender, EventArgs e)
        {
            if (FormatChanged == null) { return; }
            FormatChanged(sender, e);
            
        }
        private void dtpicker_MouseDown(object sender, MouseEventArgs e)
        {
            if (MouseDown == null) { return; }
            MouseDown(sender, e);
        }
        private void dtpicker_MouseEnter(object sender, EventArgs e)
        {
            if (MouseEnter == null) { return; }
            MouseEnter(sender, e);
        }
        private void dtpicker_MouseHover(object sender, EventArgs e)
        {
            if (MouseHover == null) { return; }
            MouseHover(sender, e);
        }
        private void dtpicker_MouseLeave(object sender, EventArgs e)
        {
            if (MouseLeave == null) { return; }
            MouseLeave(sender, e);
        }
        private void dtpicker_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseMove == null) { return; }
            MouseMove(sender, e);
        }
        private void dtpicker_MouseUp(object sender, MouseEventArgs e)
        {
            if (MouseUp == null) { return; }
            MouseUp(sender, e);
        }
        private void dtpicker_Validated(object sender, EventArgs e)
        {
            if (Validated == null) { return; }
            Validated(sender, e);
        }
        private void dtpicker_Validating(object sender, CancelEventArgs e)
        {
            if (Validating == null) { return; }
            Validating(sender, e);
        }
        private void dtpicker_ValueChanged(object sender, EventArgs e)
        {
            if (ValueChanged == null) { return; }
            ValueChanged(sender, e);
        }
        private void dtpicker_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (PreviewKeyDown == null) { return; }
            PreviewKeyDown(sender, e);
        }
        private void dtpicker_CloseUp(object sender, EventArgs e)
        {
            if (CloseUp == null) { return; }
            CloseUp(sender, e);
        }
        //---------------------
        private void txtnepalidate_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (KeyDown != null) 
            {
                KeyDown(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled == false)
            {
                System.Windows.Forms.SendKeys.Send("{TAB}");
            }
            
        }
        private void txtnepalidate_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (KeyPress == null) { return; }
            KeyPress(sender, e);
        }
        private void txtnepalidate_KeyUp(object sender, KeyEventArgs e)
        {
            if (KeyUp == null) { return; }
            KeyUp(sender, e);
        }
        private void txtnepalidate_Leave(object sender, EventArgs e)
        {
            if (Leave == null) { return; }
            Leave(sender, e);
        }
        private void txtnepalidate_MouseDown(object sender, MouseEventArgs e)
        {
            if (MouseDown == null) { return; }
            MouseDown(sender, e);
        }
        private void txtnepalidate_MouseEnter(object sender, EventArgs e)
        {
            if (MouseEnter == null) { return; }
            MouseEnter(sender, e);
        }
        private void txtnepalidate_MouseMove(object sender, MouseEventArgs e)
        {
            if (MouseMove == null) { return; }
            MouseMove(sender, e);
        }
        private void txtnepalidate_MouseUp(object sender, MouseEventArgs e)
        {
            if (MouseUp == null) { return; }
            MouseUp(sender, e);
        }
        private void txtnepalidate_Validated(object sender, EventArgs e)
        {
            if (Validated == null) { return; }
            Validated(sender, e);
        }
        private void txtnepalidate_Validating(object sender, CancelEventArgs e)
        {
            if (Validating == null) { return; }
            Validating(sender, e);
        }
        #endregion
        #region Override Methods
        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (FontChanged == null) { return; }
            FontChanged(this, e);
        }
        protected override void InitLayout()
        {
            base.InitLayout();
       

        }
        protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
        {
            base.OnKeyDown(e);
           
        }
        #endregion
        #region Properties
        /// <summary>
        /// Hide Time on Date Picker While Disabling
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Always)]
        public bool DisbaleDateTimeFormat { get; set; }
        public bool DisbaleShortDateTimeFormat { get; set; }
        public bool DisableCheckingFinancialPeriod { get; set; }
        [DefaultValue("")]
        [RefreshProperties(RefreshProperties.Repaint)]
        [Localizable(true)]
        public string CustomFormat
        {
            get { return dtpicker.CustomFormat; }
            set { dtpicker.CustomFormat = value; }
        }
        public  DateTimePickerFormat Format
        {
            get { return dtpicker.Format; }
            set { dtpicker.Format = value; }
        }
        public Font CalendarFont
        {
            get { return dtpicker.CalendarFont; }
            set { dtpicker.CalendarFont=value; }
        }
        public DateTime MaxDate
        {
            get { return dtpicker.MaxDate; }
            set { dtpicker.MaxDate = value; }
        }
        public DateTime MinDate
        {
            get { return dtpicker.MinDate; }
            set { dtpicker.MinDate = value; }
        }
        [DefaultValue(false)]
        public bool ShowCheckBox
        {
            get { return dtpicker.ShowCheckBox; }
            set { dtpicker.ShowCheckBox = value; }
        }
        [DefaultValue(false)]
        public bool ShowUpDown
        {
            get { return dtpicker.ShowUpDown; }
            set { dtpicker.ShowUpDown = value; }
        }
        public Color CalendarForeColor
        {
            get { return dtpicker.CalendarForeColor; }
            set { dtpicker.CalendarForeColor = value; }
        }
        public Color CalendarMonthBackground
        {
            get { return dtpicker.CalendarMonthBackground; }
            set { dtpicker.CalendarMonthBackground = value; }
        }
        public Color CalendarTitleBackColor
        {
            get { return dtpicker.CalendarTitleBackColor; }
            set { dtpicker.CalendarTitleBackColor = value; }
        }
        public Color CalendarTitleForeColor
        {
            get { return dtpicker.CalendarTitleForeColor; }
            set { dtpicker.CalendarTitleForeColor = value; }
        }
        public Color CalendarTrailingForeColor
        {
            get { return dtpicker.CalendarTrailingForeColor; }
            set { dtpicker.CalendarTrailingForeColor = value; }
        }
        public bool isNepaliCalander 
        {
            get { return atACC.CommonExtensions.GlobalFunctions2.CurrentCalendar == (int)ENCalendars.NepaliCalendar; }
          
        }
        public bool Checked
        {
            get { return dtpicker.Checked; }
            set { dtpicker.Checked = value; }
        }
       
        public string LocalizedDateString 
        {
            get
            {
                if (isNepaliCalander)
                {
                    return Convert.ToDateTime(txtnepalidate.Text).ToString("dd-MM-yyyy");
                }
                else
                {
                    return dtpicker.Value.ToShortDateString(); 
                }
            }
        }
        [Bindable(true)]
        [RefreshProperties(RefreshProperties.All)]
        public DateTime Value
        {
            get 
            {
                if (isNepaliCalander)
                {
                    try
                    {
                        //dtpicker.Value = atNepaliDateConverter.convertToAD(txtnepalidate.Text);
                    }
                    catch (Exception)
                    {

                    }
                }
                return dtpicker.Value; 
            }
            set
            {
                try
                {
                    if (GlobalFunctions2.financialPeriod != null && !DisableCheckingFinancialPeriod)
                    {
                        if (value.Date >= GlobalFunctions2.FYMinDate && value.Date <= GlobalFunctions2.financialPeriod.ToDate.ToDateTime().Date)
                        {
                            dtpicker.Value = value;
                        }
                        else
                        {
                            dtpicker.Value = GlobalFunctions2.financialPeriod.ToDate.ToDateTime();
                        }
                    }
                    else
                    {
                        dtpicker.Value = value;
                    }
                }
                catch{}
                if (isNepaliCalander)
                {
                    try
                    {
                        //txtnepalidate.Text = atNepaliDateConverter.convertToBS(dtpicker.Value);
                    }
                    catch (Exception)
                    {

                    }
                }
            }
        }
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public override string Text { get { return dtpicker.Text; } set { dtpicker.Text = value; } }

        #endregion
        #region Other Events
        private void atDateTimePicker2_Paint(object sender, PaintEventArgs e)
        {
            
            //btndatepick.Left = 0;
            //btndatepick.Top = 0;
            ////txtnepalidate.Top = 0;
            //btndatepick.Top = 0;
            //btndatepick.Left = 0;
            //this.Height = btndatepick.Height;
        }
        private void btndatepick_Click(object sender, EventArgs e)
        {
            DateTime focusdate;
            try
            {
                //focusdate = atNepaliDateConverter.convertToAD(txtnepalidate.Text);
            }
            catch (Exception)
            {
                focusdate = DateTime.Today;
            }

            //string nepalidate = atNepaliDateConverter.pickNepaliDate(focusdate);
            //if (nepalidate == string.Empty || nepalidate == null) return;
            //txtnepalidate.Text = nepalidate;
        }
        #endregion

    }
}
