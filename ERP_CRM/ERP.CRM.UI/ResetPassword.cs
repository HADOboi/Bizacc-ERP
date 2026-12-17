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
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using System.Data.Objects;
using System.Diagnostics;
using atACC.CRM.ORM;

namespace atACC.CRM.UI
{
    public partial class ResetPassword : DialogBase
    {
        #region Constructor
        public ResetPassword()
        {
            InitializeComponent();
            dbCRM = atContext3.CreateContext();
        }
        #endregion

        #region Private Variables
        CRMLoginUser m_Loginuser; 
        atACCContextEntities3 dbCRM;
        #endregion

        #region Form Events
        private void ResetPassword_Activated(object sender, EventArgs e)
        {
            txtUserName.Focus(); 
        }
        private void ResetPassword_atInitialise()
        {
            try
            {
                dbCRM = atContext3.CreateContext();
                txtUserName.Focus();
                MinimizeButton.Visible = MaximizeButton.Visible = false;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Initialise);
            }
        }
        private bool ResetPassword_atValidate(object source)
        {
            try
            {
                if (txtUserName.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtUserName, MessageKeys.MsgUsernameMustBeEntered);
                    txtUserName.Focus();
                    return false;
                }
                if (txtPassword.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtPassword, MessageKeys.MsgPINMustBeEntered);
                    txtPassword.Focus();
                    return false;
                }
                if (txtConfirmPassword.Text.Trim() == string.Empty)
                {
                    errProvider.SetError(txtConfirmPassword, MessageKeys.MsgConfirmPINMustBeEntered);
                    txtConfirmPassword.Focus();
                    return false;
                }
                if (txtUserName.Text.ToLower() == "admin" || txtUserName.Text.ToLower() == "poweruser")
                {
                    atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                    return false;
                }
                if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
                {
                    errProvider.SetError(txtConfirmPassword, MessageKeys.MsgBothPINAndConfirmPINMustBeSame);
                    txtConfirmPassword.Focus();
                    return false;
                }
                if (txtConfirmPassword.Text.Trim() != string.Empty)
                {
                    CRMLoginUser _User = dbCRM.CRMLoginUsers.Where(x => x.UserName != txtUserName.Text && x.Password == txtPassword.Text).SingleOrDefault();
                    if (_User != null)
                    {
                        atMessageBox.Show(MessageKeys.MsgDuplicateValuesNotAllowed);
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.Validate);
                return false;
            }
        }
        private bool ResetPassword_atOkClick(object source, OKClickEventArgs e)
        {
            try
            {
                m_Loginuser = dbCRM.CRMLoginUsers.Where(x => x.UserName == txtUserName.Text).SingleOrDefault();
                m_Loginuser.Password = txtPassword.Text;
                dbCRM.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                ExceptionManager.Publish(ex);
                atMessageBox.Show(ex, ENOperation.OK);
                return false;
            }
        }
        private void ResetPassword_atCancelClick(object source, CancelClickEventArgs e)
        {
            this.Close();
        }
        private void txtConfirmPassword_KeyDown(object sender, KeyEventArgs e)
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
        #endregion
    }
}
