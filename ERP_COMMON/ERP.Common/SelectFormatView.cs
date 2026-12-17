using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACC.Common.Classes;
using System.Data.SqlClient;
using atACCORM;
using LocalORM;

namespace atACC.Common
{
    public partial class SelectFormatView : FormBase
    {
        public int iSelectedFormatID { get; set; }
        public SelectFormatView(string sPartyName = "")
        {
            InitializeComponent();
            PopulateFormatNames();
            cmbFormat.SelectedIndex = 0;
            lblParty.Text = sPartyName == "" ? "" : "Party : " + sPartyName;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            iSelectedFormatID = cmbFormat.SelectedIndex;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            iSelectedFormatID = 0;
            this.DialogResult = DialogResult.Cancel;
        }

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

        private void PopulateFormatNames()
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            List<PrintFormatName> formats = sdb.PrintFormatNames.ToList();
            cmbFormat.Items.Clear();
            cmbFormat.DataSource = formats;
            cmbFormat.DisplayMember = "FormatName";
            cmbFormat.ValueMember = "id";
        }
    }
}
