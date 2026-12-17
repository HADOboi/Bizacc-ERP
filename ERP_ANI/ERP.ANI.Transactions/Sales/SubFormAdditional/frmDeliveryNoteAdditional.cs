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
using System.Data.SqlClient;
using atACC.Common.SubForms;
namespace atACC.ANI.Transactions.SubForms
{
    public partial class frmDeliveryNoteAdditional : FormBase
    {
        #region Private Variables
        DeliveryNoteHDR entDeliveryNoteHdr;
        #endregion
        #region Constructor
        public frmDeliveryNoteAdditional(DeliveryNoteHDR _entDeliveryNoteHdr, List<MasterValue> _entStateCodes)
        {
            InitializeComponent();
            entDeliveryNoteHdr = _entDeliveryNoteHdr;
            cmbStateCode.ValueMember = "id";
            cmbStateCode.DisplayMember = "Name";
            cmbStateCode.DataSource = _entStateCodes;
            fnPopulateCountries();
            initCaption();
            initUI();
            lblorderno.Visible = GlobalFunctions.blnSalesTracking;
            cmborderNo.Visible = GlobalFunctions.blnSalesTracking;
            PopulateOrders();
            if (_entDeliveryNoteHdr.FK_SalesOrderHDRID != null)
            {
                cmborderNo.SelectedValue = _entDeliveryNoteHdr.FK_SalesOrderHDRID;
            }
            else
            {
                cmborderNo.SelectedIndex = -1;
            }
        }
        #endregion
        #region private Methods
        private void PopulateOrders()
        {
            if (!GlobalFunctions.blnSalesTracking) { return; }
            DataSet dsOrders = new DataSet();
            SqlHelper _sqlHelper = new SqlHelper();
            SqlParameter _paramFinanID = new SqlParameter("FinancialPeriodID", SqlDbType.Int);
            _paramFinanID.Value = GlobalFunctions.CurrentFiscalPeriodID;
            SqlParameter _paramBranchID = new SqlParameter("BranchID", SqlDbType.Int);
            _paramBranchID.Value = GlobalFunctions.LoginLocationID;
            SqlParameter _paramPartyID = new SqlParameter("PartyID", SqlDbType.Int);
            _paramPartyID.Value = entDeliveryNoteHdr.FK_CashAccountID;
            _sqlHelper.SqlParameters = new List<SqlParameter>();
            _sqlHelper.SqlParameters.Add(_paramFinanID);
            _sqlHelper.SqlParameters.Add(_paramBranchID);
            _sqlHelper.SqlParameters.Add(_paramPartyID);
            dsOrders = _sqlHelper.ExecuteProcedure("spGetAllOrders");
            cmborderNo.DataSource = dsOrders.Tables[0];
            cmborderNo.DisplayMember = "VoucherNo";
            cmborderNo.ValueMember = "id";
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
            txtMode.Text = entDeliveryNoteHdr.Mode;
            txtTransport.Text = entDeliveryNoteHdr.Transport;
            txtRRMRNo.Text = entDeliveryNoteHdr.RRMRNO;
            txtcases.Text = entDeliveryNoteHdr.Cases;
            txtdocthrough.Text = entDeliveryNoteHdr.DocThru;
            txtNote1.Text = entDeliveryNoteHdr.Note1;
            txtNote2.Text = entDeliveryNoteHdr.Note2;
            txtNote3.Text = entDeliveryNoteHdr.Note3;
            txtNote4.Text = entDeliveryNoteHdr.Note4;
            txtNote5.Text = entDeliveryNoteHdr.Note5;
            try
            {
                string sDefaultNotes = GlobalFunctions.ANIDefaultSettings
                    .FirstOrDefault(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultNotes).Value2;
                string sNotes = string.IsNullOrEmpty(entDeliveryNoteHdr.Notes) ? sDefaultNotes : entDeliveryNoteHdr.Notes;

                if (GlobalFunctions.blnNotesInRichTextFormat)
                    txtNotes.Rtf = sNotes;
                else
                    txtNotes.Text = sNotes;
            }
            catch { }
            txtRemarks.Text = entDeliveryNoteHdr.Remarks;
            dtDeliveryDate.Value = entDeliveryNoteHdr.DeliveryDate.ToDateTime();
            if (entDeliveryNoteHdr.FK_StateCode != null)
            {
                cmbStateCode.SelectedValue = entDeliveryNoteHdr.FK_StateCode;
            }

            txtshippingContactPerson.Text = entDeliveryNoteHdr.ShippingContactPerson;
            txtShippingAddress1.Text = entDeliveryNoteHdr.ShippingAddress1;
            txtShippingAddress2.Text = entDeliveryNoteHdr.ShippingAddress2;
            txtShippingAddress3.Text = entDeliveryNoteHdr.ShippingAddress3;
            txtShippingPhoneNumber.Text = entDeliveryNoteHdr.ShippingPhoneNumber;
            txtShippingRemarks.Text = entDeliveryNoteHdr.ShippingRemarks;
            atFrame1.ImageData = entDeliveryNoteHdr.Attachment1;
            atFrame2.ImageData = entDeliveryNoteHdr.Attachment2;
            atFrame3.ImageData = entDeliveryNoteHdr.Attachment3;
            if (entDeliveryNoteHdr.FK_MVCountryID != null)
            {
                cmbShippingCountry.SelectedValue = entDeliveryNoteHdr.FK_MVCountryID;
            }
            else
            {
                cmbShippingCountry.SelectedValue = GlobalFunctions.iCompanyCountryID.toInt32();
            }
            if(entDeliveryNoteHdr.FK_SalesOrderHDRID!=null)
            {
                cmborderNo.SelectedValue = entDeliveryNoteHdr.FK_SalesOrderHDRID.ToInt32();
            }

        }
        private void OkClick()
        {
            entDeliveryNoteHdr.Mode = txtMode.Text;
            entDeliveryNoteHdr.Transport = txtTransport.Text;
            entDeliveryNoteHdr.RRMRNO = txtRRMRNo.Text;
            entDeliveryNoteHdr.Cases = txtcases.Text;
            entDeliveryNoteHdr.DocThru = txtdocthrough.Text;
            entDeliveryNoteHdr.Note1 = txtNote1.Text;
            entDeliveryNoteHdr.Note2 = txtNote2.Text;
            entDeliveryNoteHdr.Note3 = txtNote3.Text;
            entDeliveryNoteHdr.Note4 = txtNote4.Text;
            entDeliveryNoteHdr.Note5 = txtNote5.Text;
            entDeliveryNoteHdr.Notes = GlobalFunctions.blnNotesInRichTextFormat ?
                txtNotes.Rtf : txtNotes.Text;
            entDeliveryNoteHdr.Remarks = txtRemarks.Text;
            entDeliveryNoteHdr.DeliveryDate = dtDeliveryDate.Value;
            if (cmborderNo.SelectedValue != null)
            {
                entDeliveryNoteHdr.FK_SalesOrderHDRID = cmborderNo.SelectedValue.ToInt32();
            }
            if(cmbStateCode.SelectedValue!=null)
            {
                entDeliveryNoteHdr.FK_StateCode =(int)cmbStateCode.SelectedValue;
            }
            entDeliveryNoteHdr.ShippingContactPerson = txtshippingContactPerson.Text;
            entDeliveryNoteHdr.ShippingAddress1 = txtShippingAddress1.Text;
            entDeliveryNoteHdr.ShippingAddress2 = txtShippingAddress2.Text;
            entDeliveryNoteHdr.ShippingAddress3 = txtShippingAddress3.Text;
            entDeliveryNoteHdr.ShippingPhoneNumber = txtShippingPhoneNumber.Text;
            entDeliveryNoteHdr.ShippingRemarks = txtShippingRemarks.Text;
            entDeliveryNoteHdr.Attachment1 = atFrame1.ImageData;
            entDeliveryNoteHdr.Attachment2 = atFrame2.ImageData;
            entDeliveryNoteHdr.Attachment3 = atFrame3.ImageData;
            if (cmbShippingCountry.SelectedValue != null)
            {
                entDeliveryNoteHdr.FK_MVCountryID = cmbShippingCountry.SelectedValue.ToString().ToInt32();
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
