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
    public partial class frmStockTransferAdditional : FormBase
    {
        #region Private Variables
        StockTransferHDR entStockTransHdr;
        #endregion

        #region Constructor
        public frmStockTransferAdditional(StockTransferHDR _entSalesHdr)
        {
            InitializeComponent();
            entStockTransHdr = _entSalesHdr;
            initUI();
            initCaption();
        }
        #endregion

        #region private Methods
        private void initCaption()
        {
            lblNote1.Text = GlobalFunctions.Note1Caption;
            lblNote2.Text = GlobalFunctions.Note2Caption;
            lblNote3.Text = GlobalFunctions.Note3Caption;
            lblNote4.Text = GlobalFunctions.Note4Caption;
            lblNote5.Text = GlobalFunctions.Note5Caption;
        }
        private void initUI()
        {           
            txtNote1.Text = entStockTransHdr.Note1;
            txtNote2.Text = entStockTransHdr.Note2;
            txtNote3.Text = entStockTransHdr.Note3;
            txtNote4.Text = entStockTransHdr.Note4;
            txtNote5.Text = entStockTransHdr.Note5;
        }
        private void OkClick()
        {
            
            entStockTransHdr.Note1 = txtNote1.Text;
            entStockTransHdr.Note2 = txtNote2.Text;
            entStockTransHdr.Note3 = txtNote3.Text;
            entStockTransHdr.Note4 = txtNote4.Text;
            entStockTransHdr.Note5 = txtNote5.Text;            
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
