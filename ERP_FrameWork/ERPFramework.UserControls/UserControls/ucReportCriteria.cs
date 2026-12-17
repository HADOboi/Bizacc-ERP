using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACC.CommonExtensions;
using System.Globalization;
using atACCFramework.BaseClasses;

namespace atACCFramework.UserControls
{
    public partial class ucReportCriteria : UserControl
    {
        #region Private Variable
        atACCContextEntities db;
        FinanPeriod period;
        #endregion
        #region Public Properties
        public string FromDateString
        {
            get
            {
                return dtFrom.LocalizedDateString;
            }
        }
        public string ToDateString
        {
            get
            {
                return dtTo.LocalizedDateString;
            }
        }
        public DateTime FromDate 
        {
            get { return dtFrom.Value.AddMilliseconds(-dtFrom.Value.Millisecond); }
            set 
            {
                if (value >= dtFrom.MinDate.ToBegin() && value <= dtFrom.MaxDate.ToEnd())
                {
                    dtFrom.Value = value;
                }
                else
                {
                    dtFrom.Value = dtFrom.MinDate;
                }
            }
        }
        public DateTime ToDate
        {
            get { return dtTo.Value.AddMilliseconds(997 - dtTo.Value.Millisecond); }
            set
            {
                if (value >= dtTo.MinDate.ToBegin() && value <= dtTo.MaxDate.ToEnd())
                {
                    dtTo.Value = value;
                }
                else
                {
                    dtTo.Value = dtTo.MaxDate;
                }
            }
        }
        public bool isTime { get { return chkTime.Checked; } }
        #endregion
        #region Public Methods
        public void Initialise()
        {

            if (DateTime.Now.Date >= GlobalFunctions2.financialPeriod.FromDate.ToDateTime().Date && DateTime.Now.Date <= GlobalFunctions2.financialPeriod.ToDate.ToDateTime().Date)
            {
                dtFrom.Value = DateTime.Now.ToBegin();
                dtTo.Value = DateTime.Now.ToEnd();
                FocusCurrentButton(btnToDay);
            }
            else
            {
                dtFrom.Value = GlobalFunctions2.financialPeriod.ToDate.ToDateTime().ToBegin();
                dtTo.Value = GlobalFunctions2.financialPeriod.ToDate.ToDateTime().ToEnd();
                FocusCurrentButton(btnFY);
            }
            
            
        }
        public void ShowAllButton()
        {
            btnFY.Width = btnAll.Width;
            btnAll.Visible = true;
            dtFrom.MinDate = dtTo.MinDate = GlobalFunctions2.FYMinDate;
        }
        #endregion
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        #endregion
        #region Constructor
        public ucReportCriteria()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            ApplyDateTimeFormat();
            if (GlobalFunctions2.CurrentFiscalPeriodID == 0) { return; }
            period = GlobalFunctions2.entFinanPeriod;
            dtFrom.MinDate = period.FromDate.ToDateTime().ToBegin();
            dtFrom.MaxDate = period.ToDate.ToDateTime().ToEnd();
            dtTo.MinDate = period.FromDate.ToDateTime().ToBegin();
            dtTo.MaxDate = period.ToDate.ToDateTime().ToEnd();
        }
        #endregion
        #region Private Methods
        private void ApplyDateTimeFormat()
        {
            try
            {
                string sysUIDateFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
                string sysUITimeFormat = CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern;
                
                dtFrom.Format = DateTimePickerFormat.Custom;
                dtTo.Format = DateTimePickerFormat.Custom;
                if (chkTime.Checked)
                {
                    dtFrom.CustomFormat = sysUIDateFormat + sysUITimeFormat;
                    dtTo.CustomFormat = sysUIDateFormat + sysUITimeFormat;
                }
                else
                {
                    dtFrom.CustomFormat = sysUIDateFormat;
                    dtTo.CustomFormat = sysUIDateFormat;
                }
            }
            catch { }
        }
		private void ResetTimePart()
		{
			if(dtFrom.Value.ToBegin() >= dtFrom.MinDate) 
            { 
                dtFrom.Value = dtFrom.Value.ToBegin(); 
            }
			if(dtTo.Value.ToEnd() <= dtTo.MaxDate) 
            { 
                dtTo.Value = dtTo.Value.ToEnd(); 
            }
		}
        private void FocusCurrentButton(Control sender)
        {
            foreach (Control item in atGroupBox1.Controls)
            {
                if(item is Button)
                {
                    item.Font = new Font(item.Font, item.Name == sender.Name ? FontStyle.Bold : FontStyle.Regular);
                    item.ForeColor = item.Name == sender.Name ? SystemColors.Highlight : Color.Black;
                }
            }
        }
        #endregion
        #region Button Clicks
        private void btnToDay_Click(object sender, EventArgs e)
        {
            try
            {
                dtFrom.Value = DateTime.Now;
                dtTo.Value = DateTime.Now;
				ResetTimePart();
                FocusCurrentButton((Control)sender);
            }
            catch { }
        }
        private void btnWeek_Click(object sender, EventArgs e)
        {
            try
            {
                dtFrom.Value = DateTime.Now.AddDays(-7);
                dtTo.Value = DateTime.Now;
				ResetTimePart();
                FocusCurrentButton((Control)sender);
            }
            catch { }
        }
        private void btnMonth_Click(object sender, EventArgs e)
        {
            try
            {
                var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dtFrom.Value = firstDayOfMonth;
                dtTo.Value = DateTime.Now;
				ResetTimePart();
                FocusCurrentButton((Control)sender);
            }
            catch{}
        }
        private void btnYear_Click(object sender, EventArgs e)
        {
            try
            {
                var firstDayOfYear = new DateTime(DateTime.Now.Year, 1, 1);
                dtFrom.Value = firstDayOfYear;
                dtTo.Value = DateTime.Now;
				ResetTimePart();
                FocusCurrentButton((Control)sender);
                if (dtFrom.Value != firstDayOfYear)
                {
                    dtFrom.Value = period.FromDate.ToDateTime();
                }
            }
            catch 
            {
                btnFY_Click(sender, e);
            }
        }
        private void btnFY_Click(object sender, EventArgs e)
        {
            try
            {   
                dtFrom.Value = period.FromDate.ToDateTime();
                dtTo.Value = period.ToDate.ToDateTime();
                ResetTimePart();
                FocusCurrentButton((Control)sender);
            }
            catch { }
        }
        private void btnAll_Click(object sender, EventArgs e)
        {
            try
            {
                dtFrom.Value = dtFrom.MinDate;
                dtTo.Value = period.ToDate.ToDateTime();
                ResetTimePart();
                FocusCurrentButton((Control)sender);
            }
            catch { }
        }
        #endregion
        #region Control Events
        private void chkTime_CheckedChanged(object sender, EventArgs e)
        {
            ApplyDateTimeFormat();
        }
        #endregion

        


    }
}
