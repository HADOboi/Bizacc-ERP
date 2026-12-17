using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
namespace atACC.ADM.Masters
{
    public partial class TransactionDocumentView : SearchFormBase2
    {
        public TransactionDocumentView()
        {
            InitializeComponent();
        }
        #region Private Variable
        TransactionDocument m_TransactionDocument;
        List<TransactionDocument> m_TransactionDocuments;
        List<AccountLedger> accountLedgers;
        atACCContextEntities db;
        #endregion
        #region Framework Events
        private void TransactionDocumentView_atInitialise()
        {
            db = new atACCContextEntities();
            m_TransactionDocument = new TransactionDocument();
            accountLedgers = db.AccountLedgers.Where(x => x.FK_AccountGroupID == 1).ToList();
            cmbAccount.DataSource = accountLedgers;
            cmbAccount.DisplayMember = "LedgerName";
            cmbAccount.ValueMember = "id";
            cmbCashAccount.DataSource = accountLedgers;
            cmbCashAccount.DisplayMember = "LedgerName";
            cmbCashAccount.ValueMember = "id";
            radActive.Checked = true;
            populateTransaction();
            txtCode.Focus();  
        }

        private void TransactionDocumentView_atAfterInitialise()
        {
            txtCode.Focus();
        }

        private void TransactionDocumentView_atNewClick(object source)
        {
            m_TransactionDocument =new TransactionDocument();
            txtCode.Focus();
            radActive.Checked = true;

        }

        private bool TransactionDocumentView_atValidate(object source)
        {

            if (txtCode.Text == "") { errProvider.SetError(txtCode, "MsgCodeMustbeEntered!"); return false; }
            if (txtName.Text == "") { errProvider.SetError(txtName, "MsgNameMustbeEntered!"); return false; }
            if (cmbAccount.Text == "") { errProvider.SetError(cmbAccount, "MsgAccountShouldbeSelected!"); return false; }
            if (cmbCashAccount.Text == "") { errProvider.SetError(cmbCashAccount, "MsgCashAccountShouldbeSelected!"); return false; }
            return true;
        }
      
  


        private bool TransactionDocumentView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                m_TransactionDocument = new TransactionDocument();
                m_TransactionDocument.ContextID = 43;
                m_TransactionDocument.LocationID = GlobalFunctions.LoginLocationID;
                m_TransactionDocument.LoginUserID = GlobalFunctions.LoginUserID;
                m_TransactionDocument.Code = txtCode.Text;
                m_TransactionDocument.Name = txtName.Text;
                m_TransactionDocument.Description = txtDescription.Text;
                m_TransactionDocument.FK_DefaultAccountID = cmbAccount.SelectedValue.ToString().ToInt32();
                m_TransactionDocument.FK_DefaultCashAccountID = cmbCashAccount.SelectedValue.ToString().ToInt32();
                m_TransactionDocument.FK_DocumentTypeID = txtDocument.SelectedText.ToInt32();
              //  m_TransactionDocument.Status = rbtActive.Checked.ToString().ToInt32()?0:1;//if radio button is in active whwn is 1 else is 0//
                db.TransactionDocuments.AddObject(m_TransactionDocument);
                db.SaveChanges();
            }
            else
            {
                m_TransactionDocument.ContextID = 43;
                m_TransactionDocument.LocationID = GlobalFunctions.LoginLocationID;
                m_TransactionDocument.LoginUserID = GlobalFunctions.LoginUserID;
                m_TransactionDocument.Code = txtCode.Text;
                m_TransactionDocument.Name = txtName.Text;
                m_TransactionDocument.Description = txtDescription.Text;
                m_TransactionDocument.FK_DefaultAccountID = cmbAccount.ToString().ToInt32();
                m_TransactionDocument.FK_DefaultCashAccountID = cmbCashAccount.ToString().ToInt32();
                m_TransactionDocument.FK_DocumentTypeID = txtDocument.SelectedText.ToInt32();
              //  m_TransactionDocument.Status = rbtActive.Checked ? 0 : 1;
                db.ObjectStateManager.ChangeObjectState(m_TransactionDocument, EntityState.Modified);
                db.SaveChanges();

            }
            populateTransaction();
            return true;

        }

        private void TransactionDocumentView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            e.SearchEntityList = m_TransactionDocuments;
        }

        private bool TransactionDocumentView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            m_TransactionDocument = (TransactionDocument)e.GetSelectedEntity();
            if (m_TransactionDocument!= null)
            {
                txtName.Text = m_TransactionDocument.Name;
                txtCode.Text = m_TransactionDocument.Code;
                txtDescription.Text=m_TransactionDocument.Description;
                cmbAccount.SelectedValue = m_TransactionDocument.FK_DefaultAccountID;
                cmbCashAccount.SelectedValue=m_TransactionDocument.FK_DefaultCashAccountID;
                txtDocument.SelectedText=m_TransactionDocument.FK_DocumentTypeID.ToString();
                radActive.Checked = m_TransactionDocument.Status.ToString().ToBool();
                radInactive.Checked = m_TransactionDocument.Status.ToString().ToBool();
            }
            return true;
        }

        private bool TransactionDocumentView_atDelete(object source, DeleteClickEventArgs e)
        {
           
            db.DeleteObject(m_TransactionDocument);
            db.SaveChanges();
            populateTransaction();
            return true;
        }

              #endregion

        #region private variables
        public void populateTransaction()
        {
            m_TransactionDocuments =db.TransactionDocuments.ToList();
        }
        #endregion

        private void TransactionDocumentView_Load(object sender, EventArgs e)
        {
            txtCode.Focus();
            radActive.Checked = true;
        }

         

    }
}

