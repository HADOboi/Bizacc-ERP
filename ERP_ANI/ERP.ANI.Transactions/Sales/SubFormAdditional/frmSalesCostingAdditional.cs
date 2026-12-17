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
    public partial class frmSalesCostingAdditional : FormBase
    {
        #region Private Variables
        SalesCostingHDR entSalesCostingHdr;
        #endregion
        #region Constructor
        public frmSalesCostingAdditional(SalesCostingHDR _entSalesCostingHdr, List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entSalesCostingHdr = _entSalesCostingHdr;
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
            txtMode.Text = entSalesCostingHdr.Mode;
            txtTransport.Text = entSalesCostingHdr.Transport;
            txtRRMRNo.Text = entSalesCostingHdr.RRMRNO;
            txtcases.Text = entSalesCostingHdr.Cases;
            txtdocthrough.Text = entSalesCostingHdr.DocThru;
            txtNote1.Text = entSalesCostingHdr.Note1;
            txtNote2.Text = entSalesCostingHdr.Note2;
            txtNote3.Text = entSalesCostingHdr.Note3;
            txtNote4.Text = entSalesCostingHdr.Note4;
            txtNote5.Text = entSalesCostingHdr.Note5;
            txtNotes.Text = entSalesCostingHdr.Notes;
            txtRemarks.Text = entSalesCostingHdr.Remarks;
            atFrame1.ImageData = entSalesCostingHdr.Attachment1;
            atFrame2.ImageData = entSalesCostingHdr.Attachment2;
            atFrame3.ImageData = entSalesCostingHdr.Attachment3;
            dtDeliveryDate.Value = entSalesCostingHdr.DeliveryDate.ToDateTime();
            if (entSalesCostingHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entSalesCostingHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entSalesCostingHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entSalesCostingHdr.ShippingAddress1;
            txtShippingAddress2.Text = entSalesCostingHdr.ShippingAddress2;
            txtShippingAddress3.Text = entSalesCostingHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entSalesCostingHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entSalesCostingHdr.ShippingRemarks;

            if (entSalesCostingHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entSalesCostingHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }

        }
        private void OkClick()
        {
            entSalesCostingHdr.Mode = txtMode.Text;
            entSalesCostingHdr.Transport = txtTransport.Text;
            entSalesCostingHdr.RRMRNO = txtRRMRNo.Text;
            entSalesCostingHdr.Cases = txtcases.Text;
            entSalesCostingHdr.DocThru = txtdocthrough.Text;
            entSalesCostingHdr.Note1 = txtNote1.Text;
            entSalesCostingHdr.Note2 = txtNote2.Text;
            entSalesCostingHdr.Note3 = txtNote3.Text;
            entSalesCostingHdr.Note4 = txtNote4.Text;
            entSalesCostingHdr.Note5 = txtNote5.Text;
            entSalesCostingHdr.Notes = txtNotes.Text;
            entSalesCostingHdr.Remarks = txtRemarks.Text;
            entSalesCostingHdr.DeliveryDate = dtDeliveryDate.Value;
            if(cmbStateCode.SelectedValue!=null)
            {
                entSalesCostingHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entSalesCostingHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entSalesCostingHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entSalesCostingHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entSalesCostingHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entSalesCostingHdr.Attachment1 = atFrame1.ImageData;
            entSalesCostingHdr.Attachment2 = atFrame2.ImageData;
            entSalesCostingHdr.Attachment3 = atFrame3.ImageData;
            entSalesCostingHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entSalesCostingHdr.ShippingRemarks = txtShippingRemarks.Text;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entSalesCostingHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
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

        #endregion
    }
}
