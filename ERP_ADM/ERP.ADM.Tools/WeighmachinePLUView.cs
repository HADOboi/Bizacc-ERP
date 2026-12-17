using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACCFramework;
using atACCFramework.Common;
using atACCFramework.BaseClasses;
using atACC.CommonMessages;
using LocalORM;
using atACC.CommonExtensions;
namespace atACC.ADM.Tools
{
    public partial class WeighmachinePLUView : FormBase
    {
        public WeighmachinePLUView()
        {
            InitializeComponent();
            ReloadSettings();

        }
        private void ReloadSettings()
        {
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
               WheighPLUUpdate _wheigh = sdb.WheighPLUUpdates.SingleOrDefault();
               if (_wheigh != null)
               {
                   txtFolderPath.Text = _wheigh.PLUPath;
                   txtPLUFormat.Text = _wheigh.PLUFormat;
                   txtPluFileName.Text = _wheigh.PLUFileName;
               }
            }
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (fldrDlg.ShowDialog() == DialogResult.OK)
            {
                txtFolderPath.Text = fldrDlg.SelectedPath;
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {

            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                WheighPLUUpdate _wheigh;
                if (!sdb.WheighPLUUpdates.ToList().Any())
                {
                    _wheigh = new WheighPLUUpdate();
                    _wheigh.PLUFormat = txtPLUFormat.Text;
                    _wheigh.PLUPath = txtFolderPath.Text;
                    _wheigh.PLUFileName = txtPluFileName.Text;
                    sdb.WheighPLUUpdates.AddObject(_wheigh);
                    sdb.SaveChanges();
                }
                else
                {
                    _wheigh = sdb.WheighPLUUpdates.SingleOrDefault();
                    if (_wheigh != null)
                    {
                        _wheigh.PLUFormat = txtPLUFormat.Text;
                        _wheigh.PLUPath = txtFolderPath.Text;
                        _wheigh.PLUFileName = txtPluFileName.Text;
                        sdb.ObjectStateManager.ChangeObjectState(_wheigh, EntityState.Modified);
                        sdb.SaveChanges();
                    }
                }
                atMessageBox.Show(MessageKeys.MsgSettingSaved);
            }
            
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdatePLU_Click(object sender, EventArgs e)
        {
            string sMessage;
            if (GlobalFunctions.UpdatePLU(out sMessage))
            {
                atMessageBox.Show(sMessage);
            }
            else
            {
                atMessageBox.Show(sMessage);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

		private void lstFields_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if(lstFields.SelectedItem != null)
			{
				txtPLUFormat.Text += lstFields.SelectedItem.ToString2();
			}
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
