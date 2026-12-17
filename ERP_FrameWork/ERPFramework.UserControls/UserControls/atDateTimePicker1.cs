using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using atACCORM;
using atACC.CommonExtensions;
using System.Globalization;
using System.ComponentModel;
namespace atACCFramework.UserControls
{
    public class atDateTimePicker1 : FlatDateTimePicker
    {
        #region Private Variable
        atACCContextEntities db;
        FinanPeriod period;
        #endregion
        #region Public Properties
        /// <summary>
        /// Hide Time on Date Picker While Disabling
        /// </summary>
        [EditorBrowsable(EditorBrowsableState.Always)]
        public bool DisbaleDateTimeFormat { get; set; } 
        #endregion
        public atDateTimePicker1()
        {
            db = atContext.CreateContext();
            if (GlobalFunctions2.CurrentFiscalPeriodID != 0)
            {
                if (GlobalFunctions2.entFinanPeriod == null)
                    GlobalFunctions2.entFinanPeriod = db.FinanPeriods.FirstOrDefault(x => x.id == GlobalFunctions2.CurrentFiscalPeriodID);
                period = GlobalFunctions2.entFinanPeriod;
                this.MinDate = period.FromDate.ToDateTime();
                this.MaxDate = period.ToDate.ToDateTime();
            }
        }
        #region Override Methods

		protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
		{
			base.OnKeyDown( e );
			if ( e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled==false )
			{
				System.Windows.Forms.SendKeys.Send( "{TAB}" );
			}
		}
        #endregion
        //protected override void WndProc(ref Message m)
        //{
        //    const int WM_PAINT = 0xF;
        //    int buttonWidth = SystemInformation.HorizontalScrollBarArrowWidth;
        //    base.WndProc(ref m);
        //    if(m.Msg == WM_PAINT)
        //    {
        //        using(var g = Graphics.FromHwnd(Handle))
        //        {
        //            using(var p = new Pen(this.ForeColor))
        //            {
        //                g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
        //                //g.DrawLine(p, Width - buttonWidth, 0, Width - buttonWidth, Height);
        //            }
        //        }
        //    }
		//}
		#region Public Methods
		public void SetShortFormat()
		{ 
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
	}
}
