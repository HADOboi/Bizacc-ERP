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
using atACC.CommonExtensions;
namespace atACC.ADM.Masters
{
    public partial class AnalysisCodeView : SearchFormBase2
    {
        #region Constructor
        ToolTip tooltip;
        public AnalysisCodeView()
        {
            InitializeComponent();
            iContextID = 44;
        }
        #endregion

        #region private Varibles
        AnalysisCode m_AnalysisCode;
        List<AnalysisCode> m_AnalysisCodes;
        List<MasterType> m_MasterTypes;
        atACCContextEntities db;
        #endregion

        #region Framework events
        private void AnalysisCodeView_atInitialise()
        {
            try
            {
                db = atContext.CreateContext();
                GetSeqNo();
                m_AnalysisCode = new AnalysisCode();
                m_MasterTypes = db.MasterTypes.ToList();
                CmbMastertype.DataSource = m_MasterTypes;
                CmbMastertype.DisplayMember = "Name";
                CmbMastertype.ValueMember = "ID";
                populatAnalysiscodes();
                txtCode.Focus();
                tooltip = new ToolTip();
                tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode);
                tooltip.SetToolTip(txtName, MessageKeys.MsgEnterAnalysisName);
                tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterDescription);
                tooltip.SetToolTip(CmbMastertype, MessageKeys.MsgChooseMasterType);
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccuredWhileIntialising);
                
            }
        }

        private void AnalysisCodeView_atAfterInitialise()
        {
            txtCode.Focus();
            GetSeqNo();
        }

        private void AnalysisCodeView_atNewClick(object source)
        {
            m_AnalysisCode = new AnalysisCode();
            txtCode.Focus();
            GetSeqNo();
        }

        private bool AnalysisCodeView_atValidate(object source)
        {
            if (txtCode.Text == "") {errProvider.SetError(txtCode,MessageKeys.MsgCodeMustBeEntered);return false;}
            if (txtName.Text == "") { errProvider.SetError(txtName,MessageKeys.MsgNameMustBeEntered); return false; }
            if (CmbMastertype.Text == "") { errProvider.SetError(CmbMastertype,MessageKeys.MsgMasterTypeMustBeSelected); return false;}
            return true;
        }

        private bool AnalysisCodeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                m_AnalysisCode = new AnalysisCode();
                m_AnalysisCode.ContextID = 44;
                m_AnalysisCode.LocationID = GlobalFunctions.LoginLocationID;
                m_AnalysisCode.LoginUserID = GlobalFunctions.LoginUserID;
                m_AnalysisCode.Code = txtCode.Text;
                m_AnalysisCode.Name = txtName.Text;
                m_AnalysisCode.Description = txtDescription.Text;
                GetSeqNo();
                if (CmbMastertype.SelectedValue != null)
                {
                    m_AnalysisCode.FK_TransactionTypeID = CmbMastertype.SelectedValue.ToString2().ToInt32();
                }
                db.AnalysisCodes.AddObject(m_AnalysisCode);
            }
            else
            {
                m_AnalysisCode.ContextID = 44;
                m_AnalysisCode.LocationID = GlobalFunctions.LoginLocationID;
                m_AnalysisCode.LoginUserID = GlobalFunctions.LoginUserID;
                m_AnalysisCode.Code = txtCode.Text;
                m_AnalysisCode.Name = txtName.Text;
                m_AnalysisCode.Description = txtDescription.Text;
                if (CmbMastertype.SelectedValue != null)
                {
                    m_AnalysisCode.FK_TransactionTypeID = CmbMastertype.SelectedValue.ToString2().ToInt32();
                }
                db.ObjectStateManager.ChangeObjectState(m_AnalysisCode, EntityState.Modified); 
             }
            db.SaveChanges();
            populatAnalysiscodes();
            return true;
        }

        private void AnalysisCodeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
           
            var mAnalysisCode = m_AnalysisCodes.Select(x => new { id = x.id, Code = x.Code, Name = x.Name }); 
            e.SearchEntityList = mAnalysisCode;
        }

        private bool AnalysisCodeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            try
            {

                var mAnalysisCode = new { id = 0, Code = "", Name = "" };
                m_AnalysisCode = m_AnalysisCodes.Where(x => x.id == e.GetSelectedEntity().Cast(mAnalysisCode).id).Single();
                if (m_AnalysisCode != null)
                {
                    txtCode.Text = m_AnalysisCode.Code;
                    txtName.Text = m_AnalysisCode.Name;
                    txtDescription.Text = m_AnalysisCode.Description;
                    CmbMastertype.SelectedValue = m_AnalysisCode.FK_TransactionTypeID;
                }
                return true;

            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                MessageBox.Show(ex.Message, MessageKeys.MsgExceptionOccurredAfterSearching);
                return false;
            }
        }

        private bool AnalysisCodeView_atDelete(object source, DeleteClickEventArgs e)
        {
            db.DeleteObject(m_AnalysisCode);
            db.SaveChanges();
            populatAnalysiscodes();
            return true;
        }
        #endregion

        #region PopulateMethod

        private void GetSeqNo()
        {
            int iPurchaseTypeID = 0;
            int iDepoID = 0;
            txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AnalysisCode, 0, 0);
        }


        public void populatAnalysiscodes()
        {
            m_AnalysisCodes = db.AnalysisCodes.ToList();
        }
        #endregion

        #region FormEvents
        private void txtCombo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SaveClick();
            }
        }
        #endregion
    }
}
