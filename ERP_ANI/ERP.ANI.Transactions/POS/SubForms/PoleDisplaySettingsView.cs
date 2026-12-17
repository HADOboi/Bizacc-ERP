using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework.BaseClasses;
using atACCORM;
using atACCFramework.UserControls;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using LocalORM;
namespace atACC.ANI.Transactions
{
    public partial class PoleDisplaySettingsView : FormBase
    {
        public PoleDisplaySettingsView()
        {
            InitializeComponent();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                PoleDisplay poledisplay = sdb.PoleDisplays.SingleOrDefault();
                poledisplay.PORTName = txtPortName.Text;
                poledisplay.BaudRate = txtBaudRate.Text.ToInt32();
                poledisplay.DataBits = txtDataBits.Text.ToInt32();
                poledisplay.Parity = txtParity.Text;
                poledisplay.StopBits = txtStopBits.Text.ToInt32();
                poledisplay.ReadBufferSize = txtReadBufferSize.Text.ToInt32();
                poledisplay.WriteBufferSize = txtWriteBufferSize.Text.ToInt32();
                poledisplay.IdleDisplayText1 = txtIdleDisplay1.Text;
                poledisplay.IdleDisplayText2 = txtIdleDisplay2.Text;
                sdb.ObjectStateManager.ChangeObjectState(poledisplay, EntityState.Modified);
                sdb.SaveChanges();
            }
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void PoleDisplaySettingsView_Load(object sender, EventArgs e)
        {
            SettingsDbEntities sdb = new SettingsDbEntities();
            PoleDisplay poleDisplay = sdb.PoleDisplays.SingleOrDefault();
            txtPortName.Text = poleDisplay.PORTName;
            txtBaudRate.Text = poleDisplay.BaudRate.ToString();
            txtDataBits.Text = poleDisplay.DataBits.ToString();
            txtParity.Text = poleDisplay.Parity;
            txtStopBits.Text = poleDisplay.StopBits.ToString();
            txtReadBufferSize.Text = poleDisplay.ReadBufferSize.ToString();
            txtWriteBufferSize.Text = poleDisplay.WriteBufferSize.ToString();
            txtIdleDisplay1.Text = poleDisplay.IdleDisplayText1;
            txtIdleDisplay2.Text = poleDisplay.IdleDisplayText2;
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
    }
}
