using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework.UserControls;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmServicePurchaseOrderAdditional : FormBase
    {
        #region Private Variables
        ServicePurchaseOrderHDR entServicePurchaseOrderHdr;
        #endregion

        #region Constructor
        public frmServicePurchaseOrderAdditional(ServicePurchaseOrderHDR _entServicePurchaseOrderHdr)
        {
            InitializeComponent();
            entServicePurchaseOrderHdr = _entServicePurchaseOrderHdr;
            initUI();
            initCaption();
        }
        #endregion

        #region private Methods
        private void initCaption()
        {
            lblMode.Text = GlobalFunctions.ModeCaption;
            lblTransport.Text = GlobalFunctions.TransportCaption;
            lblRRMRNo.Text = GlobalFunctions.RRMRNoCaption;
            lblCases.Text = GlobalFunctions.CasesCaption;
            lblDocThrough.Text = GlobalFunctions.DocThruCaption;
            lblNote1.Text = GlobalFunctions.Note1Caption;
            lblNote2.Text = GlobalFunctions.Note2Caption;
            lblNote3.Text = GlobalFunctions.Note3Caption;
            lblNote4.Text = GlobalFunctions.Note4Caption;
            lblNote5.Text = GlobalFunctions.Note5Caption;
            lblNotes.Text = GlobalFunctions.NotesCaption;
        }
        private void initUI()
        {
            txtMode.Text = entServicePurchaseOrderHdr.Mode;
            txtTransport.Text = entServicePurchaseOrderHdr.Transport;
            txtRRMRNo.Text = entServicePurchaseOrderHdr.RRMRNO;
            txtcases.Text = entServicePurchaseOrderHdr.Cases;
            txtdocthrough.Text = entServicePurchaseOrderHdr.DocThru;
            txtNote1.Text = entServicePurchaseOrderHdr.Note1;
            txtNote2.Text = entServicePurchaseOrderHdr.Note2;
            txtNote3.Text = entServicePurchaseOrderHdr.Note3;
            txtNote4.Text = entServicePurchaseOrderHdr.Note4;
            txtNote5.Text = entServicePurchaseOrderHdr.Note5;
            txtNotes.Text = entServicePurchaseOrderHdr.Notes;
        }
        private void OkClick()
        {
            entServicePurchaseOrderHdr.Mode = txtMode.Text;
            entServicePurchaseOrderHdr.Transport = txtTransport.Text;
            entServicePurchaseOrderHdr.RRMRNO = txtRRMRNo.Text;
            entServicePurchaseOrderHdr.Cases = txtcases.Text;
            entServicePurchaseOrderHdr.DocThru = txtdocthrough.Text;
            entServicePurchaseOrderHdr.Note1 = txtNote1.Text;
            entServicePurchaseOrderHdr.Note2 = txtNote2.Text;
            entServicePurchaseOrderHdr.Note3 = txtNote3.Text;
            entServicePurchaseOrderHdr.Note4 = txtNote4.Text;
            entServicePurchaseOrderHdr.Note5 = txtNote5.Text;
            entServicePurchaseOrderHdr.Notes = txtNotes.Text;
            this.DialogResult = DialogResult.OK;
        }
        private void CancelClick()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Control txt in this.Controls)
                {
                    if (txt is TextBoxExt)
                    {
                        txt.Text = "";
                    }
                    if (txt is atAttachFrame)
                    {
                        ((atAttachFrame)txt).ImageData = null;
                    }
                    if (txt is GroupBox)
                    {
                        foreach (Control ctrl in txt.Controls)
                        {
                            if (ctrl is TextBox)
                            {
                                ctrl.Text = "";
                            }
                            if (ctrl is ComboBox)
                            {
                                ((ComboBox)ctrl).SelectedIndex = -1;
                            }
                        }
                    }
                }
                txtMode.Focus();
                
            }
        }
        #endregion

        #region Form Events
        private void btnOK_Click(object sender, EventArgs e)
        {
            OkClick();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelClick();
        }
        private void frmPurchaseAdditional_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F3)
            {
                OkClick();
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
