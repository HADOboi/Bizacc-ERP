using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ANI.Transactions
{
    public partial class ProductNotFoundView : FormBase
    {
        public ProductNotFoundView()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void ProductNotFoundView_KeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            if (e.KeyCode == Keys.Escape) { this.Close(); }
            else if(e.KeyCode == Keys.Space)
            {
                atACC.ANI.Masters.ProductView prd = new Masters.ProductView();
                prd.ShowDialog();
                Close();
            }
            else
            {
                Console.Beep(800, 100);
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            lblMsg.Visible = !lblMsg.Visible;
        }
    }
}
