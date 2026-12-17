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
    public partial class frmServicePurchaseAdditional : FormBase
    {
        #region Private Variables
        ServicePurchaseHDR entServicePurchaseHdr;
        #endregion

        #region Constructor
        public frmServicePurchaseAdditional(ServicePurchaseHDR _entServicePurchaseHdr)
        {
            InitializeComponent();
            entServicePurchaseHdr = _entServicePurchaseHdr;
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
            txtMode.Text = entServicePurchaseHdr.Mode;
            txtTransport.Text = entServicePurchaseHdr.Transport;
            txtRRMRNo.Text = entServicePurchaseHdr.RRMRNO;
            txtcases.Text = entServicePurchaseHdr.Cases;
            txtdocthrough.Text = entServicePurchaseHdr.DocThru;
            txtNote1.Text = entServicePurchaseHdr.Note1;
            txtNote2.Text = entServicePurchaseHdr.Note2;
            txtNote3.Text = entServicePurchaseHdr.Note3;
            txtNote4.Text = entServicePurchaseHdr.Note4;
            txtNote5.Text = entServicePurchaseHdr.Note5;
            txtNotes.Text = entServicePurchaseHdr.Notes;
        }
        private void OkClick()
        {
            entServicePurchaseHdr.Mode = txtMode.Text;
            entServicePurchaseHdr.Transport = txtTransport.Text;
            entServicePurchaseHdr.RRMRNO = txtRRMRNo.Text;
            entServicePurchaseHdr.Cases = txtcases.Text;
            entServicePurchaseHdr.DocThru = txtdocthrough.Text;
            entServicePurchaseHdr.Note1 = txtNote1.Text;
            entServicePurchaseHdr.Note2 = txtNote2.Text;
            entServicePurchaseHdr.Note3 = txtNote3.Text;
            entServicePurchaseHdr.Note4 = txtNote4.Text;
            entServicePurchaseHdr.Note5 = txtNote5.Text;
            entServicePurchaseHdr.Notes = txtNotes.Text;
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
