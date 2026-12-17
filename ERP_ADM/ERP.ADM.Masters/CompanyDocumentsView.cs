using atACC.Common;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
namespace atACC.ADM.Masters
{
    public partial class CompanyDocumentsView : SearchFormBase2
    {
        #region Constructor
        ToolTip tooltip;
        public CompanyDocumentsView()
        {
            InitializeComponent();
            iContextID = 1130;

        }
        
        #endregion

        #region Private Variables
        CompanyDocument m_CompanyDocument;
        List<CompanyDocument> m_CompanyDocuments;

        ANIHelper aniHelper;
        atACCContextEntities db;
        bool onLoad = true;
        #endregion
        
        
        #region Populate Events
        
        public void PopulateCompanyDocuments()
        {
            try
            {
                m_CompanyDocuments = db.CompanyDocuments.Where(x=>(GlobalFunctions.blnFilterBranchInMasters == false || GlobalFunctions.entCurrentLocations.Contains((int)x.LocationID))).OrderBy(x=>x.DocumentName).ToList();
            }
            catch (Exception)
            {
                throw;
            }
        }
        public void PopulateDocumentTypes()
        {
            try
            {
                cmbDocType .DisplayMember = "DocumentType";
                cmbDocType.ValueMember = "DocumentType";
                cmbDocType.DataSource = m_CompanyDocuments.Select(x=> new { x.DocumentType } ).Distinct().ToList();
                cmbDocType.SelectedIndex = -1;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void LoadSettings()
        {
            try
            {

            }
            catch (Exception)
            {
                throw;
            }
        }
        #endregion

        #region Form Event
        
        
        #endregion

        #region FrameWork Events
        private void CompanyDocumentView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                aniHelper = new ANIHelper();
                m_CompanyDocument = new CompanyDocument();
                PrintButton.Visible = false;
                ShareButton.Visible = false;
                MaximizeButton.Visible = false;
                MinimizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private void CompanyDocumentView_atAfterInitialise()
        {
            try
            { 
                LoadSettings();
                PopulateCompanyDocuments();
                PopulateDocumentTypes();
                cmbDocType.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterInitialise);
            }
        }
        private void CompanyDocumentView_atNewClick(object source)
        {
            try
            {
                db = atContext.CreateContext();
                m_CompanyDocument = new CompanyDocument();
                onLoad = true;
                PopulateCompanyDocuments();
                PopulateDocumentTypes();
                afDocAttach.ImageData = null;
                cmbDocType.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.New);
                return;
            }
        }
        private bool CompanyDocumentView_atValidate(object source)
        {
            try
            {
                if (cmbDocType.Text.Trim() == "") { errProvider.SetError(cmbDocType, "Document Type must be selected"); cmbDocType.Focus(); return false; }
                if (txtDocName.Text.Trim() == "") { errProvider.SetError(txtDocName, "Document Name must be entered"); txtDocName.Focus(); return false; }
                if (txtDocNo.Text.Trim() == "") { errProvider.SetError(txtDocNo, "Document No must be entered"); txtDocNo.Focus(); return false; }
                
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool CompanyDocumentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            try
            {
                if (NewRecord)
                {
                    m_CompanyDocument = new CompanyDocument();
                }

                //** Main Details ** Table = TB_ADM_CompanyDocument//
                m_CompanyDocument.ContextID = iContextID;
                m_CompanyDocument.LocationID = GlobalFunctions.LoginLocationID;
                m_CompanyDocument.LoginUserID = GlobalFunctions.LoginUserID;
                m_CompanyDocument.DocumentType = cmbDocType.Text;
                m_CompanyDocument.DocumentName = txtDocName.Text;
                m_CompanyDocument.DocumentNo = txtDocNo.Text;
                m_CompanyDocument.Description = txtDocDescription.Text;
                m_CompanyDocument.IssueDate = dtDocIssueDate.Value;
                m_CompanyDocument.ExpiryDate = dtDocExpiryDate.Value;
                m_CompanyDocument.Remarks = txtDocRemarks.Text;
                m_CompanyDocument.Attachment = afDocAttach.ImageData;
                if (NewRecord)
                {
                    db.CompanyDocuments.AddObject(m_CompanyDocument);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(m_CompanyDocument, EntityState.Modified);
                }

                
                db.SaveChanges();
                
                return true;
            }
            catch (UpdateException updEx)
            {
                db.DetachAllEntities();
                
                ExceptionManager.Publish(updEx);
				atMessageBox.Show(updEx, ENOperation.Save);
                return false;
            }
            catch (Exception ex)
            {
                db.DetachAllEntities();
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Save);
                return false;
            }
        }
        private bool CompanyDocumentView_atAfterSave(object source)
        {
            try
            {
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
        private void CompanyDocumentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            try
            {
                var vCompanyDocument = m_CompanyDocuments.Select(x => new { x.id, x.DocumentType, x.DocumentName, x.DocumentNo }).OrderByDescending(x => x.id);
                e.SearchEntityList = vCompanyDocument;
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
            try
            {
                db = atContext.CreateContext();
                m_CompanyDocument = db.CompanyDocuments.Where(x => x.id == ID).SingleOrDefault();
                if (m_CompanyDocument != null)
                {
                    cmbDocType.Text = m_CompanyDocument.DocumentType;
                    txtDocName.Text = m_CompanyDocument.DocumentName;
                    txtDocNo.Text = m_CompanyDocument.DocumentNo;
                    txtDocDescription.Text = m_CompanyDocument.Description;
                    dtDocIssueDate.Value = m_CompanyDocument.IssueDate.Value;
                    dtDocExpiryDate.Value = m_CompanyDocument.ExpiryDate.Value;
                    txtDocRemarks.Text = m_CompanyDocument.Remarks;
                    afDocAttach.ImageData = m_CompanyDocument.Attachment;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool CompanyDocumentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {
                if (e.GetSelectedEntity() != null)
                {
                    NewClick();
                    var vCompanyDocument = new { id = 0, DocumentType = "", DocumentName = "", DocumentNo = "" };
                    onLoad = false;
                    ReLoadData(e.GetSelectedEntity().Cast(vCompanyDocument).id);
                    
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
        private bool CompanyDocumentView_atEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                onLoad = true;
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Edit);
                return false;
            }
        }
        private void CompanyDocumentView_atAfterEditClick(object source, EditClickEventArgs e)
        {
            try
            {
                cmbDocType.Focus();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterEdit);
            }
        }
        private bool CompanyDocumentView_atDelete(object source, DeleteClickEventArgs e)
        {
            try
            {
                db.DeleteObject(m_CompanyDocument);
                db.SaveChanges();
                PopulateCompanyDocuments();
                PopulateDocumentTypes();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Delete);
                return false;
            }
        }
        private void CompanyDocumentView_atAfterDelete(object source)
        {
            try
            {
                NewClick();
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.AfterDelete);
            }
        }
        #endregion

        private void txtDocRemarks_KeyDown(object sender, KeyEventArgs e)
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

        
    }
}
