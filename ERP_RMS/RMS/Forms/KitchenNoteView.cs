using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class KitchenNoteView : Form
    {
        public string sKitchenNotes { get; set; }
        public KitchenNoteView(string _snotes)
        {
            InitializeComponent();
            sKitchenNotes = _snotes;
            txtadditionalNotes.Text = sKitchenNotes;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            sKitchenNotes = txtadditionalNotes.Text;
            this.DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void lbluser_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
