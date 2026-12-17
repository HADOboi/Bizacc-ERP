using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCORM;

namespace atACC.ANI.Settings
{
    public partial class AdditionalUsertTypeSettingsView : FormBase
    {
        atACCContextEntities db;
        MasterValue mvUserType5;
        MasterValue mvUserType6;
        MasterValue mvUserType7;
        MasterValue mvUserType8;
        MasterValue mvUserType9;
        MasterValue mvUserType10;
        MasterValue mvUserType11;
        MasterValue mvUserType12;
        public AdditionalUsertTypeSettingsView()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            mvUserType5.Description = txtUserType5.Text;
            mvUserType6.Description = txtUserType6.Text;
            mvUserType7.Description = txtUserType7.Text;
            mvUserType8.Description = txtUserType8.Text;
            mvUserType9.Description = txtUserType9.Text;
            mvUserType10.Description = txtUserType10.Text;
            mvUserType11.Description = txtUserType11.Text;
            mvUserType12.Description = txtUserType12.Text;
            db.SaveChanges();
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AdditionalUsertTypeSettingsView_Load(object sender, EventArgs e)
        {
            db = atContext.CreateContext();
            mvUserType5 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType5).SingleOrDefault();
            mvUserType6 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType6).SingleOrDefault();
            mvUserType7 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType7).SingleOrDefault();
            mvUserType8 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType8).SingleOrDefault();
            mvUserType9 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType9).SingleOrDefault();
            mvUserType10 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType10).SingleOrDefault();
            mvUserType11 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType11).SingleOrDefault();
            mvUserType12 = db.MasterValues.Where(x => x.id == (int)ENMVUserTypes.UserType12).SingleOrDefault();

            txtUserType5.Text = mvUserType5.Description;
            txtUserType6.Text = mvUserType6.Description;
            txtUserType7.Text = mvUserType7.Description;
            txtUserType8.Text = mvUserType8.Description;
            txtUserType9.Text = mvUserType9.Description;
            txtUserType10.Text = mvUserType10.Description;
            txtUserType11.Text = mvUserType11.Description;
            txtUserType12.Text = mvUserType12.Description;
        }
    }
}
