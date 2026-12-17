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
    public partial class frmSalesEstimationAdditional : FormBase
    {
        #region Private Variables
        SalesEstimationHDR entSalesEstimationHdr;
        #endregion
        #region Constructor
        public frmSalesEstimationAdditional(SalesEstimationHDR _entSalesEstimationHdr, List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entSalesEstimationHdr = _entSalesEstimationHdr;
            cmbStateCode.ValueMember = "id";
            cmbStateCode.DisplayMember = "Name";
            cmbStateCode.DataSource = _entStateCodes;
            fnPopulateCountries();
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
        private void fnPopulateCountries()
        {
            atACCContextEntities db = atContext.CreateContext();
            List<MasterValue> mvCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x => x.Name).ToList();
            cmbShippingCountry.DisplayMember = "Name";
            cmbShippingCountry.ValueMember = "id";
            cmbShippingCountry.DataSource = mvCountries;
        }
        private void initUI()
        {
            txtMode.Text = entSalesEstimationHdr.Mode;
            txtTransport.Text = entSalesEstimationHdr.Transport;
            txtRRMRNo.Text = entSalesEstimationHdr.RRMRNO;
            txtcases.Text = entSalesEstimationHdr.Cases;
            txtdocthrough.Text = entSalesEstimationHdr.DocThru;
            txtNote1.Text = entSalesEstimationHdr.Note1;
            txtNote2.Text = entSalesEstimationHdr.Note2;
            txtNote3.Text = entSalesEstimationHdr.Note3;
            txtNote4.Text = entSalesEstimationHdr.Note4;
            txtNote5.Text = entSalesEstimationHdr.Note5;
            try
            {
                string sDefaultNotes = GlobalFunctions.ANIDefaultSettings
                    .FirstOrDefault(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes).Value2;
                string sNotes = string.IsNullOrEmpty(entSalesEstimationHdr.Notes) ? sDefaultNotes : entSalesEstimationHdr.Notes;

                if (GlobalFunctions.blnNotesInRichTextFormat)
                    txtNotes.Rtf = sNotes;
                else
                    txtNotes.Text = sNotes;
            }
            catch { }
            txtRemarks.Text = entSalesEstimationHdr.Remarks;
            atFrame1.ImageData = entSalesEstimationHdr.Attachment1;
            atFrame2.ImageData = entSalesEstimationHdr.Attachment2;
            atFrame3.ImageData = entSalesEstimationHdr.Attachment3;
            dtDeliveryDate.Value = entSalesEstimationHdr.DeliveryDate.ToDateTime();
            if (entSalesEstimationHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entSalesEstimationHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entSalesEstimationHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entSalesEstimationHdr.ShippingAddress1;
            txtShippingAddress2.Text = entSalesEstimationHdr.ShippingAddress2;
            txtShippingAddress3.Text = entSalesEstimationHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entSalesEstimationHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entSalesEstimationHdr.ShippingRemarks;

            if (entSalesEstimationHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entSalesEstimationHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }

        }
        private void OkClick()
        {
            entSalesEstimationHdr.Mode = txtMode.Text;
            entSalesEstimationHdr.Transport = txtTransport.Text;
            entSalesEstimationHdr.RRMRNO = txtRRMRNo.Text;
            entSalesEstimationHdr.Cases = txtcases.Text;
            entSalesEstimationHdr.DocThru = txtdocthrough.Text;
            entSalesEstimationHdr.Note1 = txtNote1.Text;
            entSalesEstimationHdr.Note2 = txtNote2.Text;
            entSalesEstimationHdr.Note3 = txtNote3.Text;
            entSalesEstimationHdr.Note4 = txtNote4.Text;
            entSalesEstimationHdr.Note5 = txtNote5.Text;
            entSalesEstimationHdr.Notes = GlobalFunctions.blnNotesInRichTextFormat ?
                txtNotes.Rtf : txtNotes.Text;
            entSalesEstimationHdr.Remarks = txtRemarks.Text;
            entSalesEstimationHdr.DeliveryDate = dtDeliveryDate.Value;
            if(cmbStateCode.SelectedValue!=null)
            {
                entSalesEstimationHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entSalesEstimationHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entSalesEstimationHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entSalesEstimationHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entSalesEstimationHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entSalesEstimationHdr.Attachment1 = atFrame1.ImageData;
            entSalesEstimationHdr.Attachment2 = atFrame2.ImageData;
            entSalesEstimationHdr.Attachment3 = atFrame3.ImageData;
            entSalesEstimationHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entSalesEstimationHdr.ShippingRemarks = txtShippingRemarks.Text;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entSalesEstimationHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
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
