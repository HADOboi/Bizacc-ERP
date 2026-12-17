using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
namespace RMS.Controls
{
    public partial class PeriodSelect : UserControl
    {
        public event EventHandler PeriodClick;

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public PeriodSelect()
        {
            InitializeComponent();
        }
        private void lblDaily_Click(object sender, EventArgs e)
        {
            FromDate = DateTime.Now;
            ToDate = DateTime.Now;
            PeriodClick(sender, e);
        }

        private void lblFinPeriod_Click(object sender, EventArgs e)
        {
            FromDate = Common.FinancialPeriodStartDate;
            ToDate = DateTime.Now;
            PeriodClick(sender, e);
        }
        private void lblMonthly_Click(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            FromDate = new DateTime(now.Year, now.Month, 1);
            ToDate = FromDate.AddMonths(1).AddDays(-1);
            PeriodClick(sender, e);
        }

        private void lblYearly_Click(object sender, EventArgs e)
        {
            FromDate = new DateTime(DateTime.Now.Year, 1, 1);
            ToDate = DateTime.Now;
            PeriodClick(sender, e);
        }
    }
}
