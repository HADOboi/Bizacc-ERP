using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity;
using System.Text.RegularExpressions;
using System.Data.Objects;
using System.Data.SqlClient;
using System.Reflection;
using System.Net.Mail;
using System.IO;
using System.Diagnostics;
using atACC.CRM.ORM;
using atACCFramework;
using atACCFramework.ReportBases;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACC.CRM.Masters;
using atACC.CRM.Transactions.User_Controls;
using atACC.ADM.Masters;
using System.Runtime.InteropServices;

namespace atACC.CRM.Transactions
{
    public partial class frmLeadEmailSubmission : SearchFormBase2
    {
        #region Private Varibales
        atACCContextEntities3 dbCRM;
        LeadEmailSubmission entLeadEmailSubmission;
        List<LeadEmailSubmission> entLeadEmailSubmissions;
        CommonLibClasses objLib;
        bool onLoad = true;
        public static int MimeSampleSize = 256;
        public List<string> ImageExtensions = new List<string> { ".JPG", ".JPE", ".BMP", ".GIF", ".PNG" ,".Doc",".PDF"};
        public static string DefaultMimeType = "application/octet-stream";

        [DllImport(@"urlmon.dll", CharSet = CharSet.Auto)]
        private extern static uint FindMimeFromData(
            uint pBC,
            [MarshalAs(UnmanagedType.LPStr)] string pwzUrl,
            [MarshalAs(UnmanagedType.LPArray)] byte[] pBuffer,
            uint cbSize,
            [MarshalAs(UnmanagedType.LPStr)] string pwzMimeProposed,
            uint dwMimeFlags,
            out uint ppwzMimeOut,
            uint dwReserverd
        );
        #endregion

        #region Constructor
        public frmLeadEmailSubmission()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Methods
        private void PopulateStatus()
        {
            try
            {
                cmbStatus.DisplayMember = GlobalFunctions.LanguageCulture == "ar-QA" ? "ArabicCaption" : "EnglishCaption";
                cmbStatus.ValueMember = "id";
                cmbStatus.DataSource = dbCRM.CRMMasterValues.Where(x => x.FK_MasterTypeID == (int)ENCRMMasterType.MailStatus)
                    .OrderBy(x => x.id).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void PopulateSendBy()
        {
            try
            {
                List<Employee> entEmployees = dbCRM.Employees.Where(x => (GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x => x.Name).ToList();
                objLib.fnFillCombo(ref cmbSendBy, entEmployees, "Name", "id");
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateCombos()
        {
            try
            {
                PopulateSendBy();
                PopulateStatus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
            }
        }
        private void LoadSettings()
        {
            try
            {
                lblCancelStatus.Visible = false;
                if (GlobalFunctions.blnVoucherCancelling) { DeleteButton.Text = MessageKeys.MsgCancel; }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSeqNo()
        {
            try
            {
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.CRMLeadEmailSubmission, 0, 0, txtVoucherNo.Text, GlobalFunctions.CurrentFiscalPeriodID);
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void FnClearAll()
        {
            EditButton.Visible = SaveButton.Visible = true; PrintButton.Visible = false;
            entLeadEmailSubmission = new LeadEmailSubmission(); 
            lblCancelStatus.Visible = false; lblCancelStatus.Text = "";
            dtVoucherDate.Value = DateTime.Now;
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            dtVoucherDate.MinDate = GlobalFunctions.dtFinancialFromDate.ToBegin();
            dtSendDate.Value = DateTime.Now;
            atLeadInfo.Visible = false; atLeadInfo.LeadRating = 0;
            txtLeadVoucherNo.Tag = null;
        }
        private void LoadLeadInfo(int LeadHDRID)
        {
            DataTable dt = new DataTable();
            SqlHelper3 sqlHelper = new SqlHelper3();
            sqlHelper.SqlParameters = new List<SqlParameter>();
            sqlHelper.SqlParameters.Add(new SqlParameter("LeadHDRID", LeadHDRID));
            sqlHelper.SqlParameters.Add(new SqlParameter("LanguageCulture", GlobalFunctions.LanguageCulture));
            sqlHelper.SPName = "SPCRM_GetLeadDetails";
            dt = sqlHelper.ExecuteProcedure().Tables[0];
            foreach (DataRow row in dt.Rows)
            {
                atLeadInfo.LeadName = row["LeadName"].ToString();
                atLeadInfo.MobileNo = row["MobileNumber"].ToString();
                atLeadInfo.LeadSource = row["LeadSource"].ToString();
                atLeadInfo.LeadMode = row["LeadMode"].ToString();
                atLeadInfo.LeadStatus = row["LeadStatus"].ToString();
                atLeadInfo.LeadRating = row["RatingOfLead"].ToInt32();
            }
        }
        private void SendEmail()
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string sTemFile1 = "", sTemFile2 = "", sTemFile3 ="";
                if (txtLeadVoucherNo.Text == "") 
                {
                    errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                if (txtEmail.Text == "")
                {
                    MessageBox.Show(MessageKeys.MsgReceiverEmailIdNotSet);
                    this.Cursor = Cursors.Arrow;
                    return;
                }
                else
                {
                    try
                    {
                        EmailHelper _mailHelper = new EmailHelper();
                        _mailHelper.sTo = txtEmail.Text;
                        _mailHelper.sCC = txtCC.Text;
                        _mailHelper.sBCC = txtBCC.Text;
                        _mailHelper.sSubject = txtSubject.Text;
                        _mailHelper.sBody = txtContent.Text;
                        if (entLeadEmailSubmission.Attachment1 != null) 
                        {
                            byte[] filebytes = (byte[])entLeadEmailSubmission.Attachment1;
                            string sExtension = getExtensionFromByteArray(filebytes);
                            sTemFile1 = Application.StartupPath + "\\Temp\\LeadEDTemp01." + sExtension;
                            if (File.Exists(sTemFile1))
                            {
                                File.Delete(sTemFile1);
                            }
                            File.WriteAllBytes(sTemFile1, filebytes);
                            _mailHelper.entAttachments.Add(new Attachment(sTemFile1));
                        }
                        if (entLeadEmailSubmission.Attachment2 != null)
                        {
                            byte[] filebytes = (byte[])entLeadEmailSubmission.Attachment2;
                            string sExtension = getExtensionFromByteArray(filebytes);
                            sTemFile2 = Application.StartupPath + "\\Temp\\LeadEDTemp02." + sExtension;
                            if (File.Exists(sTemFile2))
                            {
                                File.Delete(sTemFile2);
                            }
                            File.WriteAllBytes(sTemFile2, filebytes);
                            _mailHelper.entAttachments.Add(new Attachment(sTemFile2));
                        }
                        if (entLeadEmailSubmission.Attachment3 != null)
                        {
                            byte[] filebytes = (byte[])entLeadEmailSubmission.Attachment3;
                            string sExtension = getExtensionFromByteArray(filebytes);
                            sTemFile3 = Application.StartupPath + "\\Temp\\LeadEDTemp03." + sExtension;
                            if (File.Exists(sTemFile3))
                            {
                                File.Delete(sTemFile3);
                            }
                            File.WriteAllBytes(sTemFile3, filebytes);
                            _mailHelper.entAttachments.Add(new Attachment(sTemFile3));
                        }
                        _mailHelper.SendEmail();
                        if (File.Exists(sTemFile1))
                        {
                            File.Delete(sTemFile1);
                        }
                        if (File.Exists(sTemFile2))
                        {
                            File.Delete(sTemFile2);
                        }
                        if (File.Exists(sTemFile3))
                        {
                            File.Delete(sTemFile3);
                        }
                        atMessageBox.Show(MessageKeys.MsgMailSendSuccessfully);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                this.Cursor = Cursors.Arrow;
            }
            catch (Exception ex)
            {
                ExceptionManager.Process(ex);
                this.Cursor = Cursors.Arrow;
            }
        }
        private static string GetMimeFromBytes(byte[] data)
        {
            try
            {
                uint mimeType;
                FindMimeFromData(0, null, data, (uint)MimeSampleSize, null, 0, out mimeType, 0);

                var mimePointer = new IntPtr(mimeType);
                var mime = Marshal.PtrToStringUni(mimePointer);
                Marshal.FreeCoTaskMem(mimePointer);

                return mime ?? DefaultMimeType;
            }
            catch
            {
                return DefaultMimeType;
            }
        }
        private string getExtensionFromByteArray(byte[] filebytes)
        {
            string sExtension = GetMimeFromBytes(filebytes);
            if (sExtension != "")
            {
                sExtension = sExtension.Substring(sExtension.IndexOf(@"/") + 1);
            }
            if(sExtension == "x-zip-compressed")
            {
                sExtension = "doc";
            }
            if (sExtension == "pjpeg")
            {
                sExtension = "jpg";
            }
            return sExtension;
        }
        #endregion

        #region Override Methods
        public override void LoadVouchers()
        {
            try
            {
                string sTempVno = txtVoucherNo.Text;
                dbCRM = atContext3.CreateContext();
                List<UpDownData> _Vouchers = dbCRM.LeadEmailSubmissions.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID)
                    .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
                txtVoucherNo.Items.Clear();
                txtVoucherNo.DataSource = _Vouchers;
                if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
                txtVoucherNo.Text = sTempVno;
            }
            catch (Exception)
            {
                throw;
            }
        }
        public override void ReLoadData(string sVNo)
        {
            dbCRM = atContext3.CreateContext();
            int _id = dbCRM.LeadEmailSubmissions
                .Where(x => x.VoucherNo == sVNo
                && x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID
                ).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
                onPopulate();
                AfterOnPopulate();
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                NewClick();
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        #endregion

        #region Form Events
        private void txtLeadVoucherNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            try
            {
                if (e.KeyChar == (char)Keys.Back || e.KeyChar == (char)Keys.Enter)
                {
                    return;
                }
                SearchLeadView frm = new SearchLeadView(txtLeadVoucherNo.Text + e.KeyChar.ToString(), (int)atACC.CRM.ORM.ENMVLeadStatus.Open);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtLeadVoucherNo.Tag = frm.SelectedLeadID;
                    txtLeadVoucherNo.Text = frm.SelectedVoucherNo;
                    LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == frm.SelectedLeadID).SingleOrDefault();
                    int iSalutation = entLeadHDR.FK_Salutation;
                    String Saluation = "";
                    CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                    Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                    txtLeadName.Text = entLeadHDR.LeadName;
                    txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                    txtLeadVoucherNo.SelectAll();
                    e.Handled = true;
                    if (txtLeadVoucherNo.Text != string.Empty) 
                    {
                        LoadLeadInfo(frm.SelectedLeadID);
                        txtEmail.Text = dbCRM.LeadAdditionalHDRs.Where(x => x.FK_LeadHDRID == frm.SelectedLeadID).SingleOrDefault().Email;
                        atLeadInfo.Visible = true;
                    }
                    else
                    {
                        atLeadInfo.Visible = false;
                        txtEmail.Text = "";
                    }
                }
                else
                {
                    txtLeadName.Text = txtLeadName.Text = txtCustomer.Text = "";
                    txtLeadName.SelectionStart = txtLeadName.Text.Length;
                    txtLeadName.Tag = null;
                    txtEmail.Text = "";
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnCreateSendBy_Click(object sender, EventArgs e)
        {
            int _contextid = (int)EnContextID.ADM_Employee;
            if (!GlobalFunctions.entMenuDetails.Where(x => x.id == _contextid).SingleOrDefault().MenuVisible.toBool())
            {
                atMessageBox.Show(MessageKeys.MsgYouHaveNoPrivilegeToCreate);
                return;
            }
            else
            {
                atACC.ADM.Masters.EmployeeView frm = new ADM.Masters.EmployeeView(true);
                frm.EditButton.Enabled = false;
                frm.NewButton.Enabled = false;
                frm.DeleteButton.Enabled = false;
                frm.SearchButton.Enabled = false;
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.CurrentEmployee != null)
                    {
                        PopulateSendBy();
                        cmbSendBy.SelectedValue = frm.CurrentEmployeeID;
                    }
                }
            }
        }
        private void txtLeadVoucherNo_Enter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_Leave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void txtLeadVoucherNo_MouseEnter(object sender, EventArgs e)
        {
            if (txtLeadVoucherNo.Text != string.Empty)
            {
                atLeadInfo.Visible = true;
            }
        }
        private void txtLeadVoucherNo_MouseLeave(object sender, EventArgs e)
        {
            atLeadInfo.Visible = false;
        }
        private void txtNote2_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return && !dtSendDate.Visible)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void btnAttachments_Click(object sender, EventArgs e)
        {
            frmLeadEmailSubmissionAttachments frm = new frmLeadEmailSubmissionAttachments(ref entLeadEmailSubmission);
            frm.ShowDialog();
        }
        private void dtSendDate_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Shift == false && e.KeyCode == Keys.Return)
                {
                    e.Handled = true;
                    SaveClick();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void cmbStatus_SelectedValueChanged(object sender, EventArgs e)
        {
            if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVMailStatus.Sent)
            {
                lblEmailSendDate.Visible = dtSendDate.Visible = true;
            }
            else
            {
                lblEmailSendDate.Visible = dtSendDate.Visible = false;
            }
        }
        #endregion

        #region Framework Events
        private void frmLeadEmailSubmission_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                objLib = new CommonLibClasses();
                ShareButton.Visible = false;
                SettingsButton.Visible = false;
                PrintButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccuredWhileIntialising);
            }
        }
        private void frmLeadEmailSubmission_atAfterInitialise()
        {
            try
            {
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                FnClearAll();
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void frmLeadEmailSubmission_atNewClick(object source)
        {
            try
            {
                FnClearAll();
                PopulateCombos();
                LoadSettings();
                GetSeqNo();
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool frmLeadEmailSubmission_atValidate(object source)
        {
            try
            {
                if (txtLeadVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeadVoucherNo, MessageKeys.MsgLeadMustbeSpecified);
                    txtLeadVoucherNo.Focus();
                    return false;
                }
                if (txtVoucherNo.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberMustBeEntered);
                    txtVoucherNo.Focus();
                    return false;
                }
                if (txtLeadName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtLeadName, MessageKeys.MsgNameMustBeEntered);
                    txtLeadName.Focus();
                    return false;
                }
                if (cmbSendBy.Text.Trim() == string.Empty) 
                {
                    errProvider.SetError(cmbSendBy, MessageKeys.MsgEmployeeMustBeChosen);
                    cmbSendBy.Focus();
                    return false;
                }
                if (txtSubject.Text == string.Empty) 
                {
                    errProvider.SetError(txtSubject, MessageKeys.MsgSubjectMustBeEntered);
                    txtSubject.Focus();
                    return false;
                }
                if (txtContent.Text == string.Empty) 
                {
                    errProvider.SetError(txtContent, MessageKeys.MsgContentMustBeEntered);
                    txtContent.Focus();
                    return false;
                }
                if (cmbStatus.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(cmbStatus, MessageKeys.MsgStatusMustBeChosen);
                    cmbStatus.Focus();
                    return false;
                }
                if (NewRecord)
                {
                    int iLeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                    if (CRMGlobalMethods.CheckLeadIsClosed(iLeadHDRID))
                    {
                        atMessageBox.Show(MessageKeys.MsgLeadAlreadyClosedCannotCreateNewVoucher);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileValidating);
                return false;
            }
        }
        private bool frmLeadEmailSubmission_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord) 
                {
                    GetSeqNo();
                    entLeadEmailSubmission.CreatedDate = DateTime.Now;
                }
                #region Save Data into TB_CRM_LeadEmailSubmission
                entLeadEmailSubmission.ModifiedDate = DateTime.Now;
                entLeadEmailSubmission.ContextID = (int)EnContextID.CRM_frmLeadEmailSubmission;
                entLeadEmailSubmission.LocationID = GlobalFunctions.LoginLocationID;
                entLeadEmailSubmission.LoginUserID = GlobalFunctions.LoginUserID;
                entLeadEmailSubmission.VoucherNo = txtVoucherNo.Text;
                entLeadEmailSubmission.VoucherDate = dtVoucherDate.Value;
                entLeadEmailSubmission.FK_LeadHDRID = txtLeadVoucherNo.Tag.ToInt32();
                entLeadEmailSubmission.Recipient = txtRecipient.Text;
                entLeadEmailSubmission.Email = txtEmail.Text;
                entLeadEmailSubmission.CC = txtCC.Text;
                entLeadEmailSubmission.BCC = txtBCC.Text;
                entLeadEmailSubmission.Subject = txtSubject.Text;
                entLeadEmailSubmission.Content = txtContent.Text;
                entLeadEmailSubmission.FK_SentBy = cmbSendBy.SelectedValue.ToInt32();
                entLeadEmailSubmission.FK_Status = cmbStatus.SelectedValue.ToInt32();
                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVMailStatus.Sent)
                {
                    entLeadEmailSubmission.SentDate = dtSendDate.Value;
                }
                else
                {
                    entLeadEmailSubmission.SentDate = null;
                }
                entLeadEmailSubmission.Note1 = txtNote1.Text;
                entLeadEmailSubmission.Note2 = txtNote2.Text;
                entLeadEmailSubmission.FinancialPeriodID = GlobalFunctions.CurrentFiscalPeriodID;
                entLeadEmailSubmission.Cancelled = false;
                #endregion

                if (cmbStatus.SelectedValue.ToInt32() == (int)atACC.CRM.ORM.ENMVMailStatus.Sent)
                {
                    SendEmail();
                }
                if (NewRecord)
                {
                    dbCRM.LeadEmailSubmissions.AddObject(entLeadEmailSubmission);
                }
                if (!NewRecord)
                {
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadEmailSubmission, EntityState.Modified);
                }
                dbCRM.SaveChanges();
                CRMGlobalProperties.RefreshDashboard = true;
                return true;
            }
            catch (UpdateException updEx)
            {
                dbCRM.DetachAllCRMEntities();
                if (updEx.InnerException != null)
                {
                    if (updEx.InnerException.Message.Contains("UC_LeadEmailSubmissionVoucherNo"))
                    {
                        return frmLeadEmailSubmission_atSaveClick(source, e);
                    }
                }
                ExceptionManager.Process(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                dbCRM.DetachAllCRMEntities();
                ExceptionManager.Process(ex, ENOperation.Save);
                return false;
            }
        }
        private bool frmLeadEmailSubmission_atAfterSave(object source)
        {
            try
            {
                if (CRMGlobalProperties.PrintwhilesavinginLeadActivity)
                {
                    PrintClick();
                }
                NewClick();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSave);
                return false;
            }
        }
        private void frmLeadEmailSubmission_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                e.SearchEntityList = dbCRM.LeadEmailSubmissions.OrderByDescending(x => x.id)
                    .Where(x => (GlobalFunctions.blnLockBranch == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID)))
                    .Where(x => x.FinancialPeriodID == GlobalFunctions.CurrentFiscalPeriodID).ToList().Select(x => new
                {
                    id = x.id,
                    VoucherNo = x.VoucherNo,
                    LeadName = x.TB_CRM_LeadHDR.LeadName
                }).OrderByDescending(x => x.id);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.BeforeSearch);
                return;
            }
        }
        public override void ReLoadData(int ID)
        {
            dbCRM = atContext3.CreateContext();
            entLeadEmailSubmission = dbCRM.LeadEmailSubmissions.Where(x => x.id == ID).SingleOrDefault();
            if (entLeadEmailSubmission != null)
            {
                txtVoucherNo.Text = entLeadEmailSubmission.VoucherNo;
                dtVoucherDate.Value = entLeadEmailSubmission.VoucherDate;
                LeadHDR entLeadHDR = dbCRM.LeadHDRs.Where(x => x.id == entLeadEmailSubmission.FK_LeadHDRID).SingleOrDefault();
                int iSalutation = entLeadHDR.FK_Salutation;
                String Saluation = "";
                CRMMasterValue iMasterValue = dbCRM.CRMMasterValues.Where(x => x.id == iSalutation).SingleOrDefault();
                Saluation = GlobalFunctions.LanguageCulture == "ar-QA" ? iMasterValue.ArabicCaption : iMasterValue.EnglishCaption;
                txtLeadVoucherNo.Text = entLeadHDR.VoucherNo;
                txtLeadVoucherNo.Tag = entLeadHDR.id;
                txtLeadName.Text = entLeadHDR.LeadName;
                txtCustomer.Text = Saluation + entLeadHDR.LeadOwner;
                txtRecipient.Text = entLeadEmailSubmission.Recipient;
                txtEmail.Text = entLeadEmailSubmission.Email;
                txtCC.Text = entLeadEmailSubmission.CC;
                txtBCC.Text = entLeadEmailSubmission.BCC;
                txtSubject.Text = entLeadEmailSubmission.Subject;
                cmbSendBy.SelectedValue = entLeadEmailSubmission.FK_SentBy;
                txtContent.Text = entLeadEmailSubmission.Content;
                cmbStatus.SelectedValue = entLeadEmailSubmission.FK_Status;
                if (entLeadEmailSubmission.FK_Status == (int)atACC.CRM.ORM.ENMVMailStatus.Sent)
                {
                    dtSendDate.Value = entLeadEmailSubmission.SentDate.ToDateTime();
                }
                else
                {
                    dtSendDate.Value = DateTime.Now;
                }
                txtNote1.Text = entLeadEmailSubmission.Note1;
                txtNote2.Text = entLeadEmailSubmission.Note2;
                LoadLeadInfo(entLeadHDR.id);
            }
        }
        private bool frmLeadEmailSubmission_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var mLeadEmailSubmission = new { id = 0, VoucherNo = "", LeadName = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(mLeadEmailSubmission).id);
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterSearch);
                return false;
            }
        }
        private bool frmLeadEmailSubmission_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadEmailSubmission.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadEmailSubmission.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void frmLeadEmailSubmission_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                txtLeadVoucherNo.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool frmLeadEmailSubmission_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                if (CRMGlobalMethods.CheckLeadIsClosed(entLeadEmailSubmission.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsCannotEditOrDelete);
                    return false;
                }
                if (CRMGlobalMethods.CheckLeadIsReferenceWithDeal(entLeadEmailSubmission.FK_LeadHDRID))
                {
                    atMessageBox.Show(MessageKeys.MsgReferenceExistsInDealCannotEditOrDelete);
                    return false;
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    entLeadEmailSubmission.Cancelled = true;
                    dbCRM.ObjectStateManager.ChangeObjectState(entLeadEmailSubmission, EntityState.Modified);
                }
                else
                {
                    dbCRM.DeleteObject(entLeadEmailSubmission);
                }
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void frmLeadEmailSubmission_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
                return;
            }
        }
        #endregion
    }
}
