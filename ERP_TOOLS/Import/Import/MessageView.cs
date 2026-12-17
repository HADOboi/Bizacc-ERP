using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;

namespace Import
{
    public partial class MessageView : FormBase
    {
        public MessageView(string sMessage, string sData)
        {
            InitializeComponent();
            lblMessage.Text = sMessage;
            textBox.Text = sData;
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btClose_MouseEnter(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.White;
        }

        private void btClose_MouseLeave(object sender, EventArgs e)
        {
            btClose.ForeColor = Color.DarkGray;
        }
    }
}
