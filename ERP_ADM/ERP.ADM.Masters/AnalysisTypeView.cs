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
    public partial class AnalysisTypeView : SearchFormBase2
    {
        ToolTip tooltip;
        public AnalysisTypeView()
        {
            InitializeComponent();
            iContextID = 48;
        }
        #region Private Variables 
        AnalysisType m_AnalysisType;
        List<AnalysisType> m_AnalysisTypes;
        atACCContextEntities db;
        #endregion
        #region Framework Events
        private void AnalysisTypeView_atInitialise()
        {
            db = atContext.CreateContext();
            m_AnalysisType = new AnalysisType();
            txtCode.Focus();
            populateAnalysisTypes();
            GetSeqNo();
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode.GetMsg());
            tooltip.SetToolTip(txtName, MessageKeys.MsgEnterAnalysisType.GetMsg());
            tooltip.SetToolTip(txtDescription, MessageKeys.MsgEnterProductDescription.GetMsg());
        }

        private void AnalysisTypeView_atAfterInitialise()
        {
            txtCode.Focus();
            GetSeqNo();
        }

        private void AnalysisTypeView_atNewClick(object source)
        {
            m_AnalysisType = new AnalysisType();
            txtCode.Focus();
            GetSeqNo();
        }

        private bool AnalysisTypeView_atValidate(object source)
        {
            if (txtCode.Text == "") { errProvider.SetError(txtCode, "MsgCodeMustbeEntered".GetMsg()); return false; }
            if (txtName.Text == "") { errProvider.SetError(txtName, "MsgNameMustbeEntered".GetMsg()); return false;}
            return true;
        }

        private bool AnalysisTypeView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (NewRecord)
            {
                m_AnalysisType = new AnalysisType();
                m_AnalysisType.ContextID = 48;
                m_AnalysisType.LocationID = GlobalFunctions.LoginLocationID;
                m_AnalysisType.LoginUserID = GlobalFunctions.LoginUserID;
                m_AnalysisType.Code = txtCode.Text;
                m_AnalysisType.Name = txtName.Text;
                m_AnalysisType.Description = txtName.Text;
                GetSeqNo();
                db.AnalysisTypes.AddObject(m_AnalysisType);
                db.SaveChanges();
            }
            else
            {
                m_AnalysisType.ContextID = 48;
                m_AnalysisType.LocationID = GlobalFunctions.LoginLocationID;
                m_AnalysisType.LoginUserID = GlobalFunctions.LoginUserID;
                m_AnalysisType.Code = txtCode.Text;
                m_AnalysisType.Name = txtName.Text;
                m_AnalysisType.Description = txtDescription.Text;
                db.ObjectStateManager.ChangeObjectState(m_AnalysisType, EntityState.Modified);
                db.SaveChanges();
            }
            populateAnalysisTypes();
            return true;
        }

        private void AnalysisTypeView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            e.SearchEntityList = m_AnalysisTypes;
        }

        private bool AnalysisTypeView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            m_AnalysisType = (AnalysisType)e.GetSelectedEntity();
            if (m_AnalysisType != null)
            {
                txtCode.Text = m_AnalysisType.Code;
                txtName.Text = m_AnalysisType.Name;
                txtDescription.Text = m_AnalysisType.Description;
            }
            return true;
        }

        private bool AnalysisTypeView_atDelete(object source, DeleteClickEventArgs e)
        {
            db.DeleteObject(m_AnalysisType);
            db.SaveChanges();
            populateAnalysisTypes();
            return true;
        }
        private void AnalysisTypeView_atAfterDelete(object source)
        {
            txtCode.Focus();
        }
        #endregion
        #region private variables
        public void populateAnalysisTypes()
        {
            m_AnalysisTypes = db.AnalysisTypes.ToList();
        }

        private void GetSeqNo()
        {
            int iPurchaseTypeID = 0;
            int iDepoID = 0;
            txtCode.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.AnalysisType, 0, 0);
        }

        #endregion

        private void AnalysisTypeView_Load(object sender, EventArgs e)
        {
            txtCode.Focus();
        }

        private void txtDescription_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                SaveClick();
            }
        }
    }
}
