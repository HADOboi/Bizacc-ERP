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
    public partial class frmPurchaseReturnAdditional : FormBase
    {
        #region Private Variables
        PurchaseReturnHDR entPurchaseReturnHdr;
        #endregion
        #region Constructor
        public frmPurchaseReturnAdditional(PurchaseReturnHDR _entPurchaseReturnHdr)
        {
            InitializeComponent();
            entPurchaseReturnHdr = _entPurchaseReturnHdr;
            initCaption();
            initUI();
        }
        #endregion
        #region private Methods
        private void initCaption()
        {
            lblMode.Text = GlobalFunctions.ModeCaption;
            lblTransport.Text = GlobalFunctions.TransportCaption;
            lblRRMRNo.Text = GlobalFunctions.RRMRNoCaption;
            lblCases.Text = GlobalFunctions.CasesCaption;
            lblDocthrough.Text = GlobalFunctions.DocThruCaption;
            lblNote1.Text = GlobalFunctions.Note1Caption;
            lblNote2.Text = GlobalFunctions.Note2Caption;
            lblNote3.Text = GlobalFunctions.Note3Caption;
            lblNote4.Text = GlobalFunctions.Note4Caption;
            lblNote5.Text = GlobalFunctions.Note5Caption;
            lblNotes.Text = GlobalFunctions.NotesCaption;

            if (GlobalFunctions.blnUseNote5forHijriDate)
            {
                lblNote5.Text = MessageKeys.MsgHijriDate;
               
            }
        }
        private void initUI()
        {
            txtMode.Text = entPurchaseReturnHdr.Mode;
            txtTransport.Text = entPurchaseReturnHdr.Transport;
            txtRRMRNo.Text = entPurchaseReturnHdr.RRMRNO;
            txtcases.Text = entPurchaseReturnHdr.Cases;
            txtdocthrough.Text = entPurchaseReturnHdr.DocThru;
            txtNote1.Text = entPurchaseReturnHdr.Note1;
            txtNote2.Text = entPurchaseReturnHdr.Note2;
            txtNote3.Text = entPurchaseReturnHdr.Note3;
            txtNote4.Text = entPurchaseReturnHdr.Note4;
            txtNote5.Text = entPurchaseReturnHdr.Note5;
            txtNotes.Text = entPurchaseReturnHdr.Notes;
            atFrame1.ImageData = entPurchaseReturnHdr.Attachment1;
            atFrame2.ImageData = entPurchaseReturnHdr.Attachment2;
            atFrame3.ImageData = entPurchaseReturnHdr.Attachment3;
        }
        private void OkClick()
        {
            entPurchaseReturnHdr.Mode = txtMode.Text;
            entPurchaseReturnHdr.Transport = txtTransport.Text;
            entPurchaseReturnHdr.RRMRNO = txtRRMRNo.Text;
            entPurchaseReturnHdr.Cases = txtcases.Text;
            entPurchaseReturnHdr.DocThru = txtdocthrough.Text;
            entPurchaseReturnHdr.Note1 = txtNote1.Text;
            entPurchaseReturnHdr.Note2 = txtNote2.Text;
            entPurchaseReturnHdr.Note3 = txtNote3.Text;
            entPurchaseReturnHdr.Note4 = txtNote4.Text;
            entPurchaseReturnHdr.Note5 = txtNote5.Text;
            entPurchaseReturnHdr.Notes = txtNotes.Text;
            entPurchaseReturnHdr.Attachment1 = atFrame1.ImageData;
            entPurchaseReturnHdr.Attachment2 = atFrame2.ImageData;
            entPurchaseReturnHdr.Attachment3 = atFrame3.ImageData;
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

        private void lblTransport_Click(object sender, EventArgs e)
        {

        }

        private void lblRRMRNo_Click(object sender, EventArgs e)
        {

        }

        private void lblNotes_Click(object sender, EventArgs e)
        {

        }

        private void lblCases_Click(object sender, EventArgs e)
        {

        }

        private void lblNote5_Click(object sender, EventArgs e)
        {

        }

        private void lblDocthrough_Click(object sender, EventArgs e)
        {

        }

        private void lblNote4_Click(object sender, EventArgs e)
        {

        }

        private void lblNote1_Click(object sender, EventArgs e)
        {

        }

        private void lblNote3_Click(object sender, EventArgs e)
        {

        }

        private void lblNote2_Click(object sender, EventArgs e)
        {

        }

    }
}
