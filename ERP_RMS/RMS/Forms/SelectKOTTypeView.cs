using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class SelectKOTTypeView : Form
    {
        public int SelectedKOTType { get; set; }
        
        public SelectKOTTypeView()
        {
            InitializeComponent();
            btnDineIn.Visible = Common.blnUsrDining;
            btnTakeAway.Visible = Common.blnUsrTakeAway;
            btnDelivery.Visible = Common.blnUsrDelivery;
            btnDriveThru.Visible = Common.blnUsrDriveThru;
            btnQuickServe.Visible = Common.blnUsrQuickServe;
        }

        private void btnDineIn_Click(object sender, EventArgs e)
        {
            SelectedKOTType = (int)ENMVKOTType.Dinein;

            this.DialogResult = DialogResult.OK;
        }

        private void btnTakeAway_Click(object sender, EventArgs e)
        {
            SelectedKOTType = (int)ENMVKOTType.TakeAway;
            this.DialogResult = DialogResult.OK;
        }

        private void btnDelivery_Click(object sender, EventArgs e)
        {
            SelectedKOTType = (int)ENMVKOTType.Delivery;
            this.DialogResult = DialogResult.OK;
        }

        private void btnDriveThru_Click(object sender, EventArgs e)
        {
            SelectedKOTType = (int)ENMVKOTType.DriveThru;
            this.DialogResult = DialogResult.OK;
        }

        private void btnQuickServe_Click(object sender, EventArgs e)
        {
            SelectedKOTType = (int)ENMVKOTType.QuickServe;
            this.DialogResult = DialogResult.OK;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
