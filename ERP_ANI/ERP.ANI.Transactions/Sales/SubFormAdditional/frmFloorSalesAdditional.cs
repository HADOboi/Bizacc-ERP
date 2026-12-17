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
    public partial class frmFloorSalesAdditional : FormBase
    {
        #region Private Variables
        FloorSalesHDR entFloorSalesHdr;
        #endregion
        #region Constructor
        public frmFloorSalesAdditional(FloorSalesHDR _entFloorSalesHdr,List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entFloorSalesHdr = _entFloorSalesHdr;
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
            txtMode.Text = entFloorSalesHdr.Mode;
            txtTransport.Text = entFloorSalesHdr.Transport;
            txtRRMRNo.Text = entFloorSalesHdr.RRMRNO;
            txtcases.Text = entFloorSalesHdr.Cases;
            txtdocthrough.Text = entFloorSalesHdr.DocThru;
            txtNote1.Text = entFloorSalesHdr.Note1;
            txtNote2.Text = entFloorSalesHdr.Note2;
            txtNote3.Text = entFloorSalesHdr.Note3;
            txtNote4.Text = entFloorSalesHdr.Note4;
            txtNote5.Text = entFloorSalesHdr.Note5;
            txtNotes.Text = entFloorSalesHdr.Notes;
            txtRemarks.Text = entFloorSalesHdr.Remarks;
            dtDeliveryDate.Value = entFloorSalesHdr.DeliveryDate.ToDateTime();
            if (entFloorSalesHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entFloorSalesHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entFloorSalesHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entFloorSalesHdr.ShippingAddress1;
            txtShippingAddress2.Text = entFloorSalesHdr.ShippingAddress2;
            txtShippingAddress3.Text = entFloorSalesHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entFloorSalesHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entFloorSalesHdr.ShippingRemarks;
            if (entFloorSalesHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entFloorSalesHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }

        }
        private void OkClick()
        {
            entFloorSalesHdr.Mode = txtMode.Text;
            entFloorSalesHdr.Transport = txtTransport.Text;
            entFloorSalesHdr.RRMRNO = txtRRMRNo.Text;
            entFloorSalesHdr.Cases = txtcases.Text;
            entFloorSalesHdr.DocThru = txtdocthrough.Text;
            entFloorSalesHdr.Note1 = txtNote1.Text;
            entFloorSalesHdr.Note2 = txtNote2.Text;
            entFloorSalesHdr.Note3 = txtNote3.Text;
            entFloorSalesHdr.Note4 = txtNote4.Text;
            entFloorSalesHdr.Note5 = txtNote5.Text;
            entFloorSalesHdr.Notes = txtNotes.Text;
            entFloorSalesHdr.Remarks = txtRemarks.Text;
            entFloorSalesHdr.DeliveryDate = dtDeliveryDate.Value;
            if(cmbStateCode.SelectedValue!=null)
            {
                entFloorSalesHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entFloorSalesHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entFloorSalesHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entFloorSalesHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entFloorSalesHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entFloorSalesHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entFloorSalesHdr.ShippingRemarks = txtShippingRemarks.Text;
          
            if (cmbShippingCountry.SelectedValue != null)
            {
                entFloorSalesHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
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
