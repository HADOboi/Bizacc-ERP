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
    public partial class frmSalesAdditional : FormBase
    {
        #region Private Variables
        SalesHDR entSalesHdr;
        CommonLibClasses objLib;
        List<Employee> entDoctors;
        #endregion

        #region Constructor
        public frmSalesAdditional(SalesHDR _entSalesHdr, List<MasterValue> _entStateCodes,string _sDeliveryNotes, List<Employee> _entDoctors)
        {
            InitializeComponent();
            objLib = new CommonLibClasses();
            entSalesHdr = _entSalesHdr;

            cmbStateCode.ValueMember = "id";
            cmbStateCode.DisplayMember = "Name";
            cmbStateCode.DataSource = _entStateCodes;
            
            entDoctors = _entDoctors;
            objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");

            txtdeliveryNotes.Text = _sDeliveryNotes;
            fnPopulateCountries();
            initCaption();
            initUI();
            PopulateEWayBillValue();
            grpVanSalesVoucher.Visible = GlobalFunctions.GetANISettings((int)ENANISettings.MobileIntegration) || GlobalFunctions.blnIntegratePRSCartMobileApp;
            lblDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            cmbDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
            btnNewDoctor.Visible = GlobalFunctions.blnShowDoctorInSales;
        }
        #endregion

        #region private Methods
        private void initCaption()
        {
            if (GlobalFunctions.blnEnableEwayBilling)
            {
                lblMode.Text = "Mode";
                lblTransport.Text = "Transporter";
                lblRRMRNo.Text = "RR/MR/Doc.No.";
                lblCases.Text = "Vehicle No.";
                lblDocThrough.Text = "Vehicle Type";
                lblNote1.Text = "Main HSNCode";
                lblNote2.Text = "Distance (KM)";
                lblNote3.Text = "Transporter ID";
                lblNote4.Text = GlobalFunctions.Note4Caption;
                lblNote5.Text = GlobalFunctions.Note5Caption;
                lblNotes.Text = GlobalFunctions.NotesCaption;
            }
            else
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

            if (GlobalFunctions.blnUseNote5forHijriDate)
            {
                lblNote5.Text = MessageKeys.MsgHijriDate;
                
            }
        }
        private void PopulateEWayBillValue()
        {
            txtMode.AutoCompleteMode = AutoCompleteMode.Suggest;
            txtMode.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection col = new AutoCompleteStringCollection();
            col.Add("Road");
            col.Add("Rail");
            col.Add("Air");
            col.Add("Ship");
            txtMode.AutoCompleteCustomSource = col;
        }
        private void fnPopulateCountries()
        {
            atACCContextEntities db=atContext.CreateContext();
            List<MasterValue> mvCountries = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.CountryList).OrderBy(x => x.Name).ToList();
            cmbShippingCountry.DisplayMember = "Name";
            cmbShippingCountry.ValueMember = "id";
            cmbShippingCountry.DataSource = mvCountries;
            
        }

        private void initUI()
        {
            txtMode.Text = entSalesHdr.Mode;
            txtTransport.Text = entSalesHdr.Transport;
            txtRRMRNo.Text = entSalesHdr.RRMRNO;
            txtcases.Text = entSalesHdr.Cases;
            txtdocthrough.Text = entSalesHdr.DocThru;
            txtNote1.Text = entSalesHdr.Note1;
            txtNote2.Text = entSalesHdr.Note2;
            txtNote3.Text = entSalesHdr.Note3;
            txtNote4.Text = entSalesHdr.Note4;
            txtNote5.Text = entSalesHdr.Note5;
            try
            {
                string sDefaultNotes = GlobalFunctions.ANIDefaultSettings
                    .FirstOrDefault(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes).Value2;
                string sNotes = string.IsNullOrEmpty(entSalesHdr.Notes) ? sDefaultNotes : entSalesHdr.Notes;
                
                if (GlobalFunctions.blnNotesInRichTextFormat)
                    txtNotes.Rtf = sNotes;
                else
                    txtNotes.Text = sNotes;                
            }
            catch { }
            dtDeliveryDate.Value = entSalesHdr.DeliveryDate.ToDateTime();
            if (entSalesHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entSalesHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entSalesHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entSalesHdr.ShippingAddress1;
            txtShippingAddress2.Text = entSalesHdr.ShippingAddress2;
            txtShippingAddress3.Text = entSalesHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entSalesHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entSalesHdr.ShippingRemarks;
            Attachment1.ImageData = entSalesHdr.Attachment1;
            Attachment2.ImageData = entSalesHdr.Attachment2;
            atFrame3.ImageData = entSalesHdr.Attachment3;
            if (entSalesHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entSalesHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }
            lblVanSalesVoucherNo.Text = entSalesHdr.VANSalesVoucherNo;
            #region Doctor
            if (entSalesHdr.FK_DoctorID != null)
            {
                if (entDoctors.Where(x => x.id == entSalesHdr.FK_DoctorID).ToList().Count == 0)
                {
                    Employee _Doctor = new Employee();
                    atACCContextEntities db = atContext.CreateContext();
                    _Doctor = db.Employees.Where(x => x.id == entSalesHdr.FK_DoctorID).SingleOrDefault();
                    entDoctors.Add(_Doctor);
                    objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                }
            }
            if (entSalesHdr.FK_DoctorID != null)
            { cmbDoctor.SelectedValue = entSalesHdr.FK_DoctorID; }
            else { cmbDoctor.SelectedIndex = -1; }
            #endregion
        }
        private void OkClick()
        {
            if (GlobalFunctions.blnBlockDuplicateModeinSales && !string.IsNullOrEmpty(txtMode.Text))
            {
                atACCContextEntities db = atContext.CreateContext();
                SalesHDR salesHDR = db.SalesHDRs.FirstOrDefault(x => x.id != entSalesHdr.id && x.Mode.ToLower() == txtMode.Text.ToLower());
                if (salesHDR != null)
                {
                    atMessageBox.Show(GlobalFunctions.ModeCaption + " already entered in " + salesHDR.VoucherNo, MessageBoxButtons.OK);
                    return ;
                }
            }
            entSalesHdr.Mode = txtMode.Text;
            entSalesHdr.Transport = txtTransport.Text;
            entSalesHdr.RRMRNO = txtRRMRNo.Text;
            entSalesHdr.Cases = txtcases.Text;
            entSalesHdr.DocThru = txtdocthrough.Text;
            entSalesHdr.Note1 = txtNote1.Text;
            entSalesHdr.Note2 = txtNote2.Text;
            entSalesHdr.Note3 = txtNote3.Text;
            entSalesHdr.Note4 = txtNote4.Text;
            entSalesHdr.Note5 = txtNote5.Text;
            entSalesHdr.Notes = GlobalFunctions.blnNotesInRichTextFormat ? 
                txtNotes.Rtf : txtNotes.Text;

            
            entSalesHdr.DeliveryDate = dtDeliveryDate.Value;
            if(cmbStateCode.SelectedValue!=null)
            {
                entSalesHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entSalesHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entSalesHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entSalesHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entSalesHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entSalesHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entSalesHdr.ShippingRemarks = txtShippingRemarks.Text;
            entSalesHdr.Attachment1 = Attachment1.ImageData;
            entSalesHdr.Attachment2 = Attachment2.ImageData;
            entSalesHdr.Attachment3 = atFrame3.ImageData;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entSalesHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
            }
            if (cmbDoctor.SelectedValue != null && cmbDoctor.Text != "None")
            {
                entSalesHdr.FK_DoctorID = cmbDoctor.SelectedValue.ToString().ToInt32();
            }
            else
            {
                entSalesHdr.FK_DoctorID = null;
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

        private void btnNewDoctor_Click(object sender, EventArgs e)
        {
            atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
            frm.CurrentEmployeeType = (int)ENMVEmployeeType.TemporaryDoctor;
            frm.Text = MessageKeys.MsgDoctor;
            //frm.lblHeading.Text = MessageKeys.MsgDoctor;
            frm.EditButton.Enabled = false;
            frm.NewButton.Enabled = false;
            frm.DeleteButton.Enabled = false;
            frm.SearchButton.Enabled = false;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.CurrentEmployee != null)
                {
                    entDoctors.Add(frm.CurrentEmployee);
                    objLib.fnFillCombo(ref cmbDoctor, entDoctors, "Name", "id");
                    cmbDoctor.SelectedValue = frm.CurrentEmployee.id;
                }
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
