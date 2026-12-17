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
    public partial class frmPurchaseAdditional : FormBase
    {
        #region Private Variables
        PurchaseHDR entPurchaseHdr;
        #endregion
        #region Constructor
        public frmPurchaseAdditional(PurchaseHDR _entPurchaseHdr)
        {
            InitializeComponent();
            entPurchaseHdr = _entPurchaseHdr;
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
            txtMode.Text = entPurchaseHdr.Mode;
            txtTransport.Text = entPurchaseHdr.Transport;
            txtRRMRNo.Text = entPurchaseHdr.RRMRNO;
            txtcases.Text = entPurchaseHdr.Cases;
            txtdocthrough.Text = entPurchaseHdr.DocThru;
            txtNote1.Text = entPurchaseHdr.Note1;
            txtNote2.Text = entPurchaseHdr.Note2;
            txtNote3.Text = entPurchaseHdr.Note3;
            txtNote4.Text = entPurchaseHdr.Note4;
            txtNote5.Text = entPurchaseHdr.Note5;
            txtNotes.Text = entPurchaseHdr.Notes;
            atFrame1.ImageData = entPurchaseHdr.Attachment1;
            atFrame2.ImageData = entPurchaseHdr.Attachment2;
            atFrame3.ImageData = entPurchaseHdr.Attachment3;
        }
        private void OkClick()
        {
            entPurchaseHdr.Mode = txtMode.Text;
            entPurchaseHdr.Transport = txtTransport.Text;
            entPurchaseHdr.RRMRNO = txtRRMRNo.Text;
            entPurchaseHdr.Cases = txtcases.Text;
            entPurchaseHdr.DocThru = txtdocthrough.Text;
            entPurchaseHdr.Note1 = txtNote1.Text;
            entPurchaseHdr.Note2 = txtNote2.Text;
            entPurchaseHdr.Note3 = txtNote3.Text;
            entPurchaseHdr.Note4 = txtNote4.Text;
            entPurchaseHdr.Note5 = txtNote5.Text;
            entPurchaseHdr.Notes = txtNotes.Text;
            entPurchaseHdr.Attachment1 = atFrame1.ImageData;
            entPurchaseHdr.Attachment2 = atFrame2.ImageData;
            entPurchaseHdr.Attachment3 = atFrame3.ImageData;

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
