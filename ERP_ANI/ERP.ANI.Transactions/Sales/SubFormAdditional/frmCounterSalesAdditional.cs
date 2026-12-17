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
    public partial class frmCounterSalesAdditional : FormBase
    {
        #region Private Variables
        CounterSalesHDR entCounterSalesHDR;
        #endregion

        #region Constructor
        public frmCounterSalesAdditional(CounterSalesHDR _entCounterSalesHDR,List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entCounterSalesHDR = _entCounterSalesHDR;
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
            txtMode.Text = entCounterSalesHDR.Mode;
            txtTransport.Text = entCounterSalesHDR.Transport;
            txtRRMRNo.Text = entCounterSalesHDR.RRMRNO;
            txtcases.Text = entCounterSalesHDR.Cases;
            txtdocthrough.Text = entCounterSalesHDR.DocThru;
            txtNote1.Text = entCounterSalesHDR.Note1;
            txtNote2.Text = entCounterSalesHDR.Note2;
            txtNote3.Text = entCounterSalesHDR.Note3;
            txtNote4.Text = entCounterSalesHDR.Note4;
            txtNote5.Text = entCounterSalesHDR.Note5;
            txtNotes.Text = entCounterSalesHDR.Notes;
            txtRemarks.Text = entCounterSalesHDR.Remarks;
            dtDeliveryDate.Value = entCounterSalesHDR.DeliveryDate.ToDateTime();
            if (entCounterSalesHDR.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entCounterSalesHDR.FK_StateCode;
            }

            txtshippingContactPerson.Text = entCounterSalesHDR.ShippingContactPerson;
            txtShippingAddress1.Text = entCounterSalesHDR.ShippingAddress1;
            txtShippingAddress2.Text = entCounterSalesHDR.ShippingAddress2;
            txtShippingAddress3.Text = entCounterSalesHDR.ShippingAddress3;
            txtShippingPhoneNumber.Text = entCounterSalesHDR.ShippingPhoneNumber;
            txtShippingRemarks.Text = entCounterSalesHDR.ShippingRemarks;
            if (entCounterSalesHDR.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entCounterSalesHDR.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }

        }
        private void OkClick()
        {
            entCounterSalesHDR.Mode = txtMode.Text;
            entCounterSalesHDR.Transport = txtTransport.Text;
            entCounterSalesHDR.RRMRNO = txtRRMRNo.Text;
            entCounterSalesHDR.Cases = txtcases.Text;
            entCounterSalesHDR.DocThru = txtdocthrough.Text;
            entCounterSalesHDR.Note1 = txtNote1.Text;
            entCounterSalesHDR.Note2 = txtNote2.Text;
            entCounterSalesHDR.Note3 = txtNote3.Text;
            entCounterSalesHDR.Note4 = txtNote4.Text;
            entCounterSalesHDR.Note5 = txtNote5.Text;
            entCounterSalesHDR.Notes = txtNotes.Text;
            entCounterSalesHDR.Remarks = txtRemarks.Text;
            entCounterSalesHDR.DeliveryDate = dtDeliveryDate.Value;
            if(cmbStateCode.SelectedValue!=null)
            {
                entCounterSalesHDR.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entCounterSalesHDR.ShippingContactPerson = txtshippingContactPerson.Text;
            entCounterSalesHDR.ShippingAddress1 = txtShippingAddress1.Text;
            entCounterSalesHDR.ShippingAddress2 = txtShippingAddress2.Text;
            entCounterSalesHDR.ShippingAddress3 = txtShippingAddress3.Text;
            entCounterSalesHDR.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entCounterSalesHDR.ShippingRemarks = txtShippingRemarks.Text;
         
            if (cmbShippingCountry.SelectedValue != null)
            {
                entCounterSalesHDR.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
            }
            this.DialogResult = DialogResult.OK;
        }
        private void CancelClick()
        {
            if (atMessageBox.Show(MessageKeys.MsgAreYouSureToClearAllThisRecord, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                foreach (Control txt in this.Controls)
                {
                    if (txt is TextBox)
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
