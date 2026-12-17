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
    public partial class MenuAccessRightView : SearchFormBase2
    {
        public MenuAccessRightView()
        {
            InitializeComponent();
        }
        #region private variables
        MenuAccessRights m_MenuAccessRight;
        List<MenuAccessRights> m_MenuAccessRights;
        atACCContextEntities db;
        List<LoginUserDetails>UserIDs;
        List<MenuDetail>MenuIDs;
        #endregion
        #region Framework Events
        private void MenuAccessRightsView_atInitialise()
        {
            db = new atACCContextEntities();
            m_MenuAccessRight = new MenuAccessRights();
            UserIDs = db.LoginUserDetails.ToList();
            MenuIDs = db.MenuDetails.ToList();
            cmbUser.DataSource =UserIDs;
            cmbUser.DisplayMember = "Name";
            cmbUser.ValueMember = "id";
            cmbMenu.DataSource=MenuIDs;
            cmbMenu.DisplayMember="Name";
            cmbMenu.ValueMember="id";
            PopulateMenuAccessRights();
            cmbUser.Focus();
            
        }

        private void MenuAccessRightsView_atAfterInitialise()
        {
            cmbUser.Focus();
        }

        private void MenuAccessRightsView_atNewClick(object source)
        {
            m_MenuAccessRight = new MenuAccessRights();
            cmbUser.Focus();
          
        }

        private bool MenuAccessRightsView_atValidate(object source)
        {
            if (cmbUser.Text == "") { errProvider.SetError(cmbUser, "User Must Be Entered!"); return false; }
            if (cmbMenu.Text == "") { errProvider.SetError(cmbMenu, "Menu Must Be Entered!"); return false; }
            return true;
        }

        private bool MenuAccessRightsView_atSaveClick(object source, SaveClickEventArgs e)
        {
        if (NewRecord)
        {
          m_MenuAccessRight = new MenuAccessRights();
           m_MenuAccessRight.ContextID = 47;
           m_MenuAccessRight.LocationID = GlobalFunctions.LoginLocationID;
            m_MenuAccessRight.LoginUserID = GlobalFunctions.LoginUserID;
            m_MenuAccessRight.FK_UserID = cmbUser.ToString().ToInt32();
           m_MenuAccessRight.FK_MenuID = cmbMenu.ToString().ToInt32();
            m_MenuAccessRight.Visible = chkVisible.Checked;
          db.MenuAccessRights.AddObject(m_MenuAccessRight);
          db.SaveChanges();
        }
        else
        {
            m_MenuAccessRight.ContextID = 47;
            m_MenuAccessRight.LocationID = GlobalFunctions.LoginLocationID;
            m_MenuAccessRight.LoginUserID = GlobalFunctions.LoginUserID;
            m_MenuAccessRight.FK_UserID = cmbUser.ToString().ToInt32();
            m_MenuAccessRight.FK_MenuID = cmbMenu.ToString().ToInt32();
            m_MenuAccessRight.Visible = chkVisible.Checked;
            db.ObjectStateManager.ChangeObjectState(m_MenuAccessRight,EntityState.Modified);
            db.SaveChanges();
        }
        PopulateMenuAccessRights();
        return true;
        }
     

        private void MenuAccessRightsView_atBeforeSearch(object source, BeforeSearchEventArgs e)
        {
            e.SearchEntityList = m_MenuAccessRights;
        }
      

        private bool MenuAccessRightsView_atAfterSearch(object source, AfterSearchEventArgs e)
        {
           m_MenuAccessRight=(MenuAccessRights)e.GetSelectedEntity();

           if (m_MenuAccessRight != null)
           {
               cmbUser.SelectedValue = m_MenuAccessRight.FK_UserID;
               cmbMenu.SelectedValue = m_MenuAccessRight.FK_MenuID;
               chkVisible.Checked = m_MenuAccessRight.Visible.Value;
           }
           return true;
        }
       

        private bool MenuAccessRightsView_atDelete(object source, DeleteClickEventArgs e)
        {
            db.DeleteObject(m_MenuAccessRight);
            db.SaveChanges();
            PopulateMenuAccessRights();
            return true;
        }
        #endregion
        #region Private Variables
        public void PopulateMenuAccessRights()
        {
            m_MenuAccessRights = db.MenuAccessRights.ToList();
        }
        #endregion

        private void chkVisible_KeyDown(object sender, KeyEventArgs e)
        {
            SaveClick();
        }

    }



    }

