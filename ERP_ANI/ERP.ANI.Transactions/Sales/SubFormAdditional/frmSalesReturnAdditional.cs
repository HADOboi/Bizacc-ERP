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
    public partial class frmSalesReturnAdditional : FormBase
    {
        #region Private Variables
        SalesReturnHDR entSalesReturnHdr;
        #endregion
        #region Constructor
        public frmSalesReturnAdditional(SalesReturnHDR _entSalesReturnHdr,List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entSalesReturnHdr = _entSalesReturnHdr;
            cmbStateCode.ValueMember = "id";
            cmbStateCode.DisplayMember = "Name";
            cmbStateCode.DataSource = _entStateCodes;
            fnPopulateCountries();
            initCaption();
            initUI();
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
            txtMode.Text = entSalesReturnHdr.Mode;
            txtTransport.Text = entSalesReturnHdr.Transport;
            txtRRMRNo.Text = entSalesReturnHdr.RRMRNO;
            txtcases.Text = entSalesReturnHdr.Cases;
            txtdocthrough.Text = entSalesReturnHdr.DocThru;
            txtNote1.Text = entSalesReturnHdr.Note1;
            txtNote2.Text = entSalesReturnHdr.Note2;
            txtNote3.Text = entSalesReturnHdr.Note3;
            txtNote4.Text = entSalesReturnHdr.Note4;
            txtNote5.Text = entSalesReturnHdr.Note5;
            try
            {
                string sDefaultNotes = GlobalFunctions.ANIDefaultSettings
                    .FirstOrDefault(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes).Value2;
                string sNotes = string.IsNullOrEmpty(entSalesReturnHdr.Notes) ? sDefaultNotes : entSalesReturnHdr.Notes;

                if (GlobalFunctions.blnNotesInRichTextFormat)
                    txtNotes.Rtf = sNotes;
                else
                    txtNotes.Text = sNotes;
            }
            catch { }
            txtRemarks.Text = entSalesReturnHdr.Remarks;
            dtDeliveryDate.Value = entSalesReturnHdr.DeliveryDate.ToDateTime();
            if (entSalesReturnHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entSalesReturnHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entSalesReturnHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entSalesReturnHdr.ShippingAddress1;
            txtShippingAddress2.Text = entSalesReturnHdr.ShippingAddress2;
            txtShippingAddress3.Text = entSalesReturnHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entSalesReturnHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entSalesReturnHdr.ShippingRemarks;
            atFrame1.ImageData = entSalesReturnHdr.Attachment1;
            atFrame2.ImageData = entSalesReturnHdr.Attachment2;
            atFrame3.ImageData = entSalesReturnHdr.Attachment3;
            if (entSalesReturnHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entSalesReturnHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }

        }
        private void OkClick()
        {
            entSalesReturnHdr.Mode = txtMode.Text;
            entSalesReturnHdr.Transport = txtTransport.Text;
            entSalesReturnHdr.RRMRNO = txtRRMRNo.Text;
            entSalesReturnHdr.Cases = txtcases.Text;
            entSalesReturnHdr.DocThru = txtdocthrough.Text;
            entSalesReturnHdr.Note1 = txtNote1.Text;
            entSalesReturnHdr.Note2 = txtNote2.Text;
            entSalesReturnHdr.Note3 = txtNote3.Text;
            entSalesReturnHdr.Note4 = txtNote4.Text;
            entSalesReturnHdr.Note5 = txtNote5.Text;
            entSalesReturnHdr.Notes = GlobalFunctions.blnNotesInRichTextFormat ?
                txtNotes.Rtf : txtNotes.Text;
            entSalesReturnHdr.Remarks = txtRemarks.Text;
            entSalesReturnHdr.DeliveryDate = dtDeliveryDate.Value;
            entSalesReturnHdr.Attachment1 = atFrame1.ImageData;
            entSalesReturnHdr.Attachment2 = atFrame2.ImageData;
            entSalesReturnHdr.Attachment3 = atFrame3.ImageData;
            if(cmbStateCode.SelectedValue!=null)
            {
                entSalesReturnHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entSalesReturnHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entSalesReturnHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entSalesReturnHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entSalesReturnHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entSalesReturnHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entSalesReturnHdr.ShippingRemarks = txtShippingRemarks.Text;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entSalesReturnHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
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
