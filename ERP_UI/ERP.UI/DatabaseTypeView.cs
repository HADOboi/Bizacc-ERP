using atACC.Common;
using atACC.UI.UIClasses;
using atACCFramework.BaseClasses;
using LocalORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.UI
{
    public partial class DatabaseTypeView : FormBase
    {
        public DatabaseTypeView()
        {
            InitializeComponent();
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            if (!rdoLocalDB.Checked && !rdoSQLServer.Checked)
            {
                MessageBox.Show("Select an option", this.Text);
                return;
            }
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                ServerDetail serverDetail = sdb.ServerDetails.SingleOrDefault();
                serverDetail.islocaldb = rdoLocalDB.Checked;
                sdb.SaveChanges();
            }
            UICommon.IsNewCompany = true;
            GlobalFunctions.IsLocalDB = rdoLocalDB.Checked;
            this.DialogResult = DialogResult.OK;
        }

        private void DatabaseTypeView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!rdoLocalDB.Checked && !rdoSQLServer.Checked)
            {
                MessageBox.Show("Select an option", this.Text);
                e.Cancel = true;
            }
        }

        private void DatabaseTypeView_Load(object sender, EventArgs e)
        {
            //temporaraly disable local db option due to slow issue
            btnOK_Click(sender, e);
            this.Close();
        }
    }
}
