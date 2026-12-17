using atACC.ADM.Tools;
using atACC.Common;
using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.UI.SubForms
{
    public partial class BatchExpiryReminderView : FormBase
    {
        public string m_NumberFormat;
        public BatchExpiryReminderView(DataTable dt)
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            colstock.DefaultCellStyle.Format = m_NumberFormat;
            dgDetails.DataSource = dt;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BatchExpiryReminderView_Shown(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }
    }
}
