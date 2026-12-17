using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using atACCFramework.BaseClasses;


namespace atACC.Common.SubForms
{
    public partial class RichTextEditView : BFormBase
    {
        public RichTextEditView(Form parent)
        {
            InitializeComponent();
            Icon = parent.Icon;
        }
        
        public string TextData
        {
            get { return text.Rtf; }
            set { text.Rtf = value; }
        }


        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
