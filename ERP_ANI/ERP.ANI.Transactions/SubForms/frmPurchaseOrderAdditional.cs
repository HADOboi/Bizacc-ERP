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
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmPurchaseOrderAdditional : FormBase
    {
        #region Private Variables
        PurchaseOrderHDR entPurchaseOrderHdr;
        #endregion
        #region Constructor
        public frmPurchaseOrderAdditional(PurchaseOrderHDR _entPurchaseOrderHdr)
        {
            InitializeComponent();
            entPurchaseOrderHdr = _entPurchaseOrderHdr;
            initUI();
        }
        #endregion
        #region private Methods
        private void initUI()
        {
            txtMode.Text = entPurchaseOrderHdr.Mode;
            txtTransport.Text = entPurchaseOrderHdr.Transport;
            txtRRMRNo.Text = entPurchaseOrderHdr.RRMRNO;
            txtcases.Text = entPurchaseOrderHdr.Cases;
            txtdocthrough.Text = entPurchaseOrderHdr.DocThru;
            txtNote1.Text = entPurchaseOrderHdr.Note1;
            txtNote2.Text = entPurchaseOrderHdr.Note2;
            txtNote3.Text = entPurchaseOrderHdr.Note3;
            txtNote4.Text = entPurchaseOrderHdr.Note4;
            txtNote5.Text = entPurchaseOrderHdr.Note5;
            txtNotes.Text = entPurchaseOrderHdr.Notes;
        }
        private void OkClick()
        {
            entPurchaseOrderHdr.Mode = txtMode.Text;
            entPurchaseOrderHdr.Transport = txtTransport.Text;
            entPurchaseOrderHdr.RRMRNO = txtRRMRNo.Text;
            entPurchaseOrderHdr.Cases = txtcases.Text;
            entPurchaseOrderHdr.DocThru = txtdocthrough.Text;
            entPurchaseOrderHdr.Note1 = txtNote1.Text;
            entPurchaseOrderHdr.Note2 = txtNote2.Text;
            entPurchaseOrderHdr.Note3 = txtNote3.Text;
            entPurchaseOrderHdr.Note4 = txtNote4.Text;
            entPurchaseOrderHdr.Note5 = txtNote5.Text;
            entPurchaseOrderHdr.Notes = txtNotes.Text;
            this.DialogResult = DialogResult.OK;
        }
        private void CancelClick()
        {
            if (MessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageKeys.MsgProductName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Control txt in this.Controls)
                {
                    if (txt is TextBoxExt)
                    {
                        txt.Text = "";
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
        #endregion

       
    }
}
