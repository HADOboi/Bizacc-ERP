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
using atACC.Common.SubForms;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmSalesOrderAdditional : FormBase
    {
        #region Private Variables
        SalesOrderHDR entSalesOrderHdr;
        #endregion

        #region Constructor
        public frmSalesOrderAdditional(SalesOrderHDR _entSalesOrderHdr, List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entSalesOrderHdr = _entSalesOrderHdr;
            cmbStateCode.ValueMember = "id";
            cmbStateCode.DisplayMember = "Name";
            cmbStateCode.DataSource = _entStateCodes;
            fnPopulateCountries();
            initCaption();
            initUI();
            grpVanSalesVoucher.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MobileIntegration) || GlobalFunctions.blnIntegratePRSCartMobileApp;
        }
        #endregion

        #region private Methods
        private void fnPopulateCountries()
        {
            atACCContextEntities db = atContext.CreateContext();
            List<MasterValue> mvCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x => x.Name).ToList();
            cmbShippingCountry.DisplayMember = "Name";
            cmbShippingCountry.ValueMember = "id";
            cmbShippingCountry.DataSource = mvCountries;
        }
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
            txtMode.Text = entSalesOrderHdr.Mode;
            txtTransport.Text = entSalesOrderHdr.Transport;
            txtRRMRNo.Text = entSalesOrderHdr.RRMRNO;
            txtcases.Text = entSalesOrderHdr.Cases;
            txtdocthrough.Text = entSalesOrderHdr.DocThru;
            txtNote1.Text = entSalesOrderHdr.Note1;
            txtNote2.Text = entSalesOrderHdr.Note2;
            txtNote3.Text = entSalesOrderHdr.Note3;
            txtNote4.Text = entSalesOrderHdr.Note4;
            txtNote5.Text = entSalesOrderHdr.Note5;
            try
            {
                string sDefaultNotes = GlobalFunctions.ANIDefaultSettings
                    .FirstOrDefault(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes).Value2;
                string sNotes = string.IsNullOrEmpty(entSalesOrderHdr.Notes) ? sDefaultNotes : entSalesOrderHdr.Notes;

                if (GlobalFunctions.blnNotesInRichTextFormat)
                    txtNotes.Rtf = sNotes;
                else
                    txtNotes.Text = sNotes;
            }
            catch { }
            txtRemarks.Text = entSalesOrderHdr.Remarks;
            dtDeliveryDate.Value = entSalesOrderHdr.DeliveryDate.ToDateTime();
            if (entSalesOrderHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entSalesOrderHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entSalesOrderHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entSalesOrderHdr.ShippingAddress1;
            txtShippingAddress2.Text = entSalesOrderHdr.ShippingAddress2;
            txtShippingAddress3.Text = entSalesOrderHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entSalesOrderHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entSalesOrderHdr.ShippingRemarks;
            atFrame1.ImageData = entSalesOrderHdr.Attachment1;
            atFrame2.ImageData = entSalesOrderHdr.Attachment2;
            atFrame3.ImageData = entSalesOrderHdr.Attachment3;
            if (entSalesOrderHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entSalesOrderHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }
            lblVanSalesVoucherNo.Text = entSalesOrderHdr.VANSalesVoucherNo;
        }
        private void OkClick()
        {
            entSalesOrderHdr.Mode = txtMode.Text;
            entSalesOrderHdr.Transport = txtTransport.Text;
            entSalesOrderHdr.RRMRNO = txtRRMRNo.Text;
            entSalesOrderHdr.Cases = txtcases.Text;
            entSalesOrderHdr.DocThru = txtdocthrough.Text;
            entSalesOrderHdr.Note1 = txtNote1.Text;
            entSalesOrderHdr.Note2 = txtNote2.Text;
            entSalesOrderHdr.Note3 = txtNote3.Text;
            entSalesOrderHdr.Note4 = txtNote4.Text;
            entSalesOrderHdr.Note5 = txtNote5.Text;
            entSalesOrderHdr.Notes = GlobalFunctions.blnNotesInRichTextFormat ?
                txtNotes.Rtf : txtNotes.Text;
            entSalesOrderHdr.Remarks = txtRemarks.Text;
            entSalesOrderHdr.DeliveryDate = dtDeliveryDate.Value;
            entSalesOrderHdr.Attachment1 = atFrame1.ImageData;
            entSalesOrderHdr.Attachment2 = atFrame2.ImageData;
            entSalesOrderHdr.Attachment3 = atFrame3.ImageData;
            if(cmbStateCode.SelectedValue!=null)
            {
                entSalesOrderHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entSalesOrderHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entSalesOrderHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entSalesOrderHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entSalesOrderHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entSalesOrderHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entSalesOrderHdr.ShippingRemarks = txtShippingRemarks.Text;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entSalesOrderHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
            }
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

        private void txtNote1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (GlobalFunctions.blnIntegratePRSCartMobileApp)
            {
                errPrvdr.SetError(txtNote1, "Can't edit note1 when PRSCart integration is enabled!");
                e.Handled = true;
            }
        }

        private void txtRemarks_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (GlobalFunctions.blnIntegratePRSCartMobileApp)
            {
                errPrvdr.SetError(txtRemarks, "Can't edit remarks when PRSCart integration is enabled!");
                e.Handled = true;
            }

        }

        private void btnEditNotes_Click(object sender, EventArgs e)
        {
            RichTextEditView view = new RichTextEditView(this);
            view.TextData = txtNotes.Rtf;
            if (view.ShowDialog() == DialogResult.OK)
                txtNotes.Rtf = view.TextData;
        }
        #endregion


    }
}
