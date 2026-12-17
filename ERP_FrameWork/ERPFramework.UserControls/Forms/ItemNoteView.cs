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
namespace atACCFramework.UserControls
{
    public partial class ItemNoteView : FormBase
    {
        public string sItemNote { get { return txtNote.Text; } set { txtNote.Text = value; } }
        public ItemNoteView(string _sItemNote)
        {
            InitializeComponent();
            
            txtNote.Text = _sItemNote;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void ItemNoteView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F12)
            {
                this.DialogResult = DialogResult.OK;
            }
        }

        private void ItemNoteView_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
