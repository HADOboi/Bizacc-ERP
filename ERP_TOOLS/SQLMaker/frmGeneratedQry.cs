using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.Tools
{
    public partial class frmGeneratedQry : Form
    {
        public frmGeneratedQry()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            saveDlg.Filter = "Script Files | *.sql";
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                rchGeneratedQry.SaveFile(saveDlg.FileName);
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rchGeneratedQry.Text);
        }

        private void frmGeneratedQry_Load(object sender, EventArgs e)
        {
            Clipboard.Clear();
        }

		private void btnCopyAll_Click(object sender, EventArgs e)
		{
			Clipboard.SetText( rchGeneratedQry.Text );
			this.Close();
		}

		
    }
}
