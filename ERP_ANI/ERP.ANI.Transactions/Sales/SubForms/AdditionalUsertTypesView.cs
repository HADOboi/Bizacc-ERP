using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCORM;

namespace atACC.ANI.Transactions.Sales.SubForms
{
    public partial class AdditionalUsertTypesView : FormBase
    {
        IUserTypeDTL _userTypeDTL;
        public AdditionalUsertTypesView(IUserTypeDTL userTypeDTL)
        {
            InitializeComponent();
            _userTypeDTL = userTypeDTL;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            _userTypeDTL.UserType5 = txtUserType5.Text;
            _userTypeDTL.UserType6 = txtUserType6.Text;
            _userTypeDTL.UserType7 = txtUserType7.Text;
            _userTypeDTL.UserType8 = txtUserType8.Text;
            _userTypeDTL.UserType9 = txtUserType9.Text;
            _userTypeDTL.UserType10 = txtUserType10.Text;
            _userTypeDTL.UserType11 = txtUserType11.Text;
            _userTypeDTL.UserType12 = txtUserType12.Text;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AdditionalUsertTypeSettingsView_Load(object sender, EventArgs e)
        {
            lblUserType5.Text = GlobalFunctions.UserType5Caption + " :";
            lblUserType6.Text = GlobalFunctions.UserType6Caption + " :";
            lblUserType7.Text = GlobalFunctions.UserType7Caption + " :";
            lblUserType8.Text = GlobalFunctions.UserType8Caption + " :";
            lblUserType9.Text = GlobalFunctions.UserType9Caption + " :";
            lblUserType10.Text = GlobalFunctions.UserType10Caption + " :";
            lblUserType11.Text = GlobalFunctions.UserType11Caption + " :";
            lblUserType12.Text = GlobalFunctions.UserType12Caption + " :";

            txtUserType5.Text = _userTypeDTL.UserType5;
            txtUserType6.Text = _userTypeDTL.UserType6;
            txtUserType7.Text = _userTypeDTL.UserType7;
            txtUserType8.Text = _userTypeDTL.UserType8;
            txtUserType9.Text = _userTypeDTL.UserType9;
            txtUserType10.Text = _userTypeDTL.UserType10;
            txtUserType11.Text = _userTypeDTL.UserType11;
            txtUserType12.Text = _userTypeDTL.UserType12;
        }
    }
}
