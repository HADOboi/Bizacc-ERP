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
using atACC.Common.SubForms;
namespace atACC.ADM.Masters
{
    public partial class ProjectAditional : FormBase
    {
        #region Public Property
        public string _SText {get; set;}
        #endregion

        #region Constructor
        public ProjectAditional(string sText, string sCaption)
        {
            InitializeComponent();
            _SText = sText;
            txtNotes.Text = _SText;
            lblCaption.Text = sCaption;
        }
        #endregion

        #region Form Events
        private void txtNotes_TextChanged(object sender, EventArgs e)
        {
            _SText = txtNotes.Text;
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
        private void ProjectAditional_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                this.DialogResult = DialogResult.OK;
            }
        }
        private void ProjectAditional_Load(object sender, EventArgs e)
        {
            //txtNotes.Text = _SText;
        }
        #endregion
    }
}
