using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
namespace atACC.ANI.Transactions
{
    public partial class TestForm : FormBase
    {
        private int _BatchID;
        public TestForm()
        {
            InitializeComponent();
        }
        public TestForm(int _ProductID)
        {

            InitializeComponent();

        }
        public int BatchID { get { return _BatchID; } }
        private void button1_Click(object sender, EventArgs e)
        {

            _BatchID = 25;
            this.DialogResult = DialogResult.OK;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
