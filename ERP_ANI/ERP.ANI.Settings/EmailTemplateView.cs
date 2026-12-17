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
using LocalORM;
using System.Data.SqlClient;
using System.Data.SqlServerCe;
namespace atACC.ANI.Settings
{
    public partial class EmailTemplateView : BFormBase
    {
        public EmailTemplateView()
        {
            InitializeComponent();
            txtSalesEmailTemplate.Text = atLocalSettings.Default.SalesEmailTemplate;
            txtPurchaseEmailTemplates.Text = atLocalSettings.Default.PurchaseEmailTemplate;
            MaximizeButton.Visible = false;
            MinimizeButton.Visible = false;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            atLocalSettings.Default.SalesEmailTemplate = txtSalesEmailTemplate.Text;
            atLocalSettings.Default.PurchaseEmailTemplate = txtPurchaseEmailTemplates.Text;
            atLocalSettings.Default.Save();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
