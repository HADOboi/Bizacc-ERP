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
using System.Text.RegularExpressions;
using LocalORM;
namespace atACC.ADM.Masters
{
    public partial class SettingsView : FormBase
    {
        #region Constructor
        public SettingsView()
        {
            InitializeComponent();
        }
        #endregion

        #region Form Events
        private void btnDenominations_Click(object sender, EventArgs e)
        {
            DenominationView frm = new DenominationView();
            frm.ShowDialog();
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                SessionEmail se = sdb.SessionEmails.SingleOrDefault();
                if (se != null)
                {
                    se.To = txtTo.Text;
                    se.Body = txtBody.Text;
                    sdb.ObjectStateManager.ChangeObjectState(se, EntityState.Modified);
                }
                GlobalFunctions.SetLocalSettings((int)ENLocalSettings.SendEmailWhileClosingSession, chksendEmail.Checked);
                sdb.SaveChanges();
            }
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void SettingsView_Load(object sender, EventArgs e)
        {
            chksendEmail.Checked = GlobalFunctions.blnSendEmailWhileClosingSession;
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                SessionEmail se = sdb.SessionEmails.SingleOrDefault();
                if (se != null)
                {
                    txtTo.Text = se.To;
                    txtBody.Text = se.Body;
                }
            }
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
        #endregion
    }
}
