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
namespace atACC.ADM.Masters
{
    public partial class ChartofAccountView : SearchFormBase2
    {
        public ChartofAccountView()
        {
            InitializeComponent();
        }
        #region Private Variables
        AccountGroup m_AccountGroup;
        List<AccountGroup> m_AccountGroups;
        AccountLedger m_AccountLedger;
        List<AccountLedger> m_AccountLedgers;
        atACCContextEntities db;
        #endregion    
        #region FrameWork Events
        private void ChartofAccountView_atInitialise()
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                db = new atACCContextEntities();
                m_AccountGroup = new AccountGroup();    
                PopulateAccountGroup();
                txtGroupCode.Focus();
            }
            else
            {
                db = new atACCContextEntities();
                m_AccountLedger = new AccountLedger(); 
                PopulateAccountLedger();
                txtLedCode.Focus();
            }

        }

        private void ChartofAccountView_atAfterInitialise()
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                txtGroupCode.Focus();
            }
            if(tabAccount.SelectedTab==tabAccountLedger)
            {
                txtLedCode.Focus();
            }
        }

        private void ChartofAccountView_atNewClick(object source)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                m_AccountGroup = new AccountGroup();
                rbtActive1.Checked = true;
                txtGroupCode.Focus();
            }
            else
            //if (tabAccount.SelectedTab == tabAccountLedger)
            {
                m_AccountLedger = new AccountLedger();
                rbtActive2.Checked = true;
                txtLedCode.Focus();
            }
        }

        private bool ChartofAccountView_atValidate(object source)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                if (txtGroupCode.Text == "") { errProvider.SetError(txtGroupCode, "Group Code Must Be Entered"); return false; }
                if (txtGroupName.Text == "") { errProvider.SetError(txtGroupName, "Group Name Must Be Entered"); return false; }
                if (cmbGroupAccount.Text == "") { errProvider.SetError(cmbGroupAccount, "Account Should Be Selected"); return false; }
            }
            else
            {
                if (txtLedCode.Text == "") { errProvider.SetError(txtLedCode, "Ledger Code Must Be Entered"); return false; }
                if (txtLedName.Text == "") { errProvider.SetError(txtLedName, "Ledger Name Must Be Entered"); return false; }
                if (cmbLedAccount.Text == "") { errProvider.SetError(cmbLedAccount, "Account Should Be Selected"); return false; }
            }
            return true;
        }

        private bool ChartofAccountView_atSaveClick(object source, SaveClickEventArgs e)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                if (NewRecord)
                {
                    m_AccountGroup = new AccountGroup();
                    m_AccountGroup.ContextID = 41;
                    m_AccountGroup.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountGroup.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountGroup.Code = txtGroupCode.Text;
                    m_AccountGroup.GroupName = txtGroupName.Text;
                    m_AccountGroup.Under = cmbGroupAccount.ToString().ToInt32();
                    m_AccountGroup.Status = rbtActive1.Checked ? 1 : 0;
                    db.AccountGroups.AddObject(m_AccountGroup);
                }
                else
                {
                    m_AccountGroup.ContextID = 41;
                    m_AccountGroup.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountGroup.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountGroup.Code = txtGroupCode.Text;
                    m_AccountGroup.GroupName = txtGroupName.Text;
                    m_AccountGroup.Under = cmbGroupAccount.ToString().ToInt32();
                    m_AccountGroup.Status = rbtActive1.Checked?1:0;
                    db.ObjectStateManager.ChangeObjectState(m_AccountGroup, EntityState.Modified);
                    db.SaveChanges();
                }
                PopulateAccountGroup();
                return true;
            }
            if(tabAccount.SelectedTab==tabAccountLedger)
            {
                if (NewRecord)
                {
                    m_AccountLedger = new AccountLedger();
                    m_AccountLedger.ContextID = 41;
                    m_AccountLedger.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountLedger.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountLedger.LedgerCode = txtLedCode.Text;
                    m_AccountLedger.LedgerName = txtLedName.Text;
                    m_AccountLedger.FK_AccountGroupID = cmbLedAccount.ToString().ToInt32();
                    m_AccountLedger.Status = rbtActive2.Checked ? 1 : 0;
                    db.AccountLedgers.AddObject(m_AccountLedger);
                }
                else
                {
                    m_AccountLedger.ContextID = 41;
                    m_AccountLedger.LocationID = GlobalFunctions.LoginLocationID;
                    m_AccountLedger.LoginUserID = GlobalFunctions.LoginUserID;
                    m_AccountLedger.LedgerCode = txtLedCode.Text;
                    m_AccountLedger.LedgerName = txtLedName.Text;
                    m_AccountLedger.FK_AccountGroupID = cmbLedAccount.ToString().ToInt32();
                    m_AccountLedger.Status = rbtActive2.Checked ? 1 : 0;
                    db.ObjectStateManager.ChangeObjectState(m_AccountLedger, EntityState.Modified);
                    db.SaveChanges();
                }
                PopulateAccountLedger();
                return true;
            }
            return true;
        }

        private void ChartofAccountView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                e.SearchEntityList = m_AccountGroups;
            }
            else
            {
                e.SearchEntityList = m_AccountLedgers;
            }
        }

        private bool ChartofAccountView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                m_AccountGroup = (AccountGroup)e.GetSelectedEntity();
                if (m_AccountGroup != null)
                {
                    txtGroupCode.Text = m_AccountGroup.Code;
                    txtGroupName.Text = m_AccountGroup.GroupName;
                    cmbGroupAccount.SelectedValue = m_AccountGroup.Under;
                    rbtActive1.Checked = m_AccountGroup.Status == 1 ? true : false;
                    rbtInactive1.Checked = m_AccountGroup.Status == 1 ? false : true;
                }
                else
                {
                    txtLedCode.Text = m_AccountLedger.LedgerCode;
                    txtLedName.Text = m_AccountLedger.LedgerName;
                    cmbLedAccount.SelectedValue = m_AccountLedger.FK_AccountGroupID;
                    rbtActive2.Checked = m_AccountLedger.Status == 1 ? true : false;
                    rbtInactive2.Checked = m_AccountLedger.Status == 1 ? false : true;
                }
            }
            return true;
        }

        private bool ChartofAccountView_atDelete(object source, DeleteClickEventArgs e)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                db.DeleteObject(m_AccountGroup);
                db.SaveChanges();
                PopulateAccountGroup();
            }
            else
            {
                db.DeleteObject(m_AccountLedger);
                db.SaveChanges();
                PopulateAccountLedger();
            }
            return true;
        }
        #endregion
        #region Private Variables
        public void PopulateAccountGroup()
        {
            m_AccountGroups = db.AccountGroups.ToList();
        }
        public void PopulateAccountLedger()
        {
            m_AccountLedgers = db.AccountLedgers.ToList();
        }
        #endregion

        private void ChartofAccountView_Load(object sender, EventArgs e)
        {
            if (tabAccount.SelectedTab == tabAccountGroup)
            {
                txtGroupCode.Focus();
                rbtActive1.Checked = true;
            }
            else
            {
                txtLedCode.Focus();
                rbtActive2.Checked = true;
            }
        }

        private void rbtActive1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode ==Keys.Return) {SaveClick();}
            
            
        }

        private void rbtActive2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { SaveClick(); }
        }

      
    }
}
