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
    public partial class ProfileDocumentsExpiryReminderView : FormBase
    {
        public string m_NumberFormat;
        public ProfileDocumentsExpiryReminderView(DataTable dt)
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            dgDetails.AutoGenerateColumns = false;
            dt.Columns.Add("SlNo", typeof(int));
            int i = 1;
            foreach (DataRow item in dt.Rows)
            {
                item["SlNo"] = i++;
            }
            dgDetails.DataSource = dt;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ProfileDocumentsExpiryReminderView_Shown(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }
    }
}
