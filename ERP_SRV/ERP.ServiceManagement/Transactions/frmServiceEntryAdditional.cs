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
using atACC.CommonExtensions;
using atACCFramework.Common;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmServiceEntryAdditional : FormBase
    {
        #region Private Variables
        ServiceEntry entServEntry;
        ANIHelper aniHelper;
        
        CommonLibClasses objLib;
        List<MasterValue> entStateCodes;
        #endregion

        #region Constructor
        public frmServiceEntryAdditional(ServiceEntry _entSalesHdr)
        {
            InitializeComponent();
            entServEntry = _entSalesHdr;
            
            initCaption();
            initUI();
            

        }
        #endregion

        #region private Methods
        private void initCaption()
        {
            lblNote1.Text = GlobalFunctions.ServiceEntryNote1Caption;
            lblNote2.Text = GlobalFunctions.ServiceEntryNote2Caption;
            lblNote3.Text = GlobalFunctions.ServiceEntryNote3Caption;
            lblNote4.Text = GlobalFunctions.ServiceEntryNote4Caption;
            lblNote5.Text = GlobalFunctions.ServiceEntryNote5Caption;
            lblNote6.Text = GlobalFunctions.ServiceEntryNote6Caption;
            lblNote7.Text = GlobalFunctions.ServiceEntryNote7Caption;
            lblNote8.Text = GlobalFunctions.ServiceEntryNote8Caption;
            lblNote9.Text = GlobalFunctions.ServiceEntryNote9Caption;
            lblNote10.Text = GlobalFunctions.ServiceEntryNote10Caption;

            lblNote1.Tag = (int)ENMVServiceEntryFields.Note1;
            lblNote2.Tag = (int)ENMVServiceEntryFields.Note2;
            lblNote3.Tag = (int)ENMVServiceEntryFields.Note3;
            lblNote4.Tag = (int)ENMVServiceEntryFields.Note4;
            lblNote5.Tag = (int)ENMVServiceEntryFields.Note5;
            lblNote6.Tag = (int)ENMVServiceEntryFields.Note6;
            lblNote7.Tag = (int)ENMVServiceEntryFields.Note7;
            lblNote8.Tag = (int)ENMVServiceEntryFields.Note8;
            lblNote9.Tag = (int)ENMVServiceEntryFields.Note9;
            lblNote10.Tag = (int)ENMVServiceEntryFields.Note10;
        }
        
        
        private void initUI()
        {
            
            txtNote1.Text = entServEntry.UserField1;
            txtNote2.Text = entServEntry.UserField2;
            txtNote3.Text = entServEntry.UserField3;
            txtNote4.Text = entServEntry.UserField4;
            txtNote5.Text = entServEntry.UserField5;
            txtNote6.Text = entServEntry.UserField6;
            txtNote7.Text = entServEntry.UserField7;
            txtNote8.Text = entServEntry.UserField8;
            txtNote9.Text = entServEntry.UserField9;
            txtNote10.Text = entServEntry.UserField10;

        }
        private void OkClick()
        {
            
            entServEntry.UserField1 = txtNote1.Text;
            entServEntry.UserField2 = txtNote2.Text;
            entServEntry.UserField3 = txtNote3.Text;
            entServEntry.UserField4 = txtNote4.Text;
            entServEntry.UserField5 = txtNote5.Text;
            entServEntry.UserField6 = txtNote6.Text;
            entServEntry.UserField7 = txtNote7.Text;
            entServEntry.UserField8 = txtNote8.Text;
            entServEntry.UserField9 = txtNote9.Text;
            entServEntry.UserField10 = txtNote10.Text;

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
                txtNote1.Focus();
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

        private void txtNote1_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtNote1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            if (GlobalFunctions.blnIntegratePRSCartMobileApp)
            {
                errPrvdr.SetError(txtNote1, "Can't edit note1 when PRSCart integration is enabled!");
                e.Handled = true;
            }
        }

        private void lblNote_EditCompleted(atLabel source)
        {
            if (source.Edited)
            {
                GlobalFunctions.SetMasterValue((int)source.Tag, source.Text);
                GlobalFunctions.fnLoadServiceEntryCaptions();
            }
        }
    }
}
