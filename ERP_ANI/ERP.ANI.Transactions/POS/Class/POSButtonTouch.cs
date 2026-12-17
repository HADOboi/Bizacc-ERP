using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.CommonExtensions;

namespace atACC.ANI.Transactions
{
    public partial class POSButtonTouch : UserControl
    {
        public event EventHandler Clicked;
        public override string Text
        {
            get { return lblproduct.Text; }
            set { lblproduct.Text = value; }
        }
        public Image ProductImage
        {
            get { return pnlImage.BackgroundImage; }
            set { pnlImage.BackgroundImage = value; }
        }
        public POSButtonTouch()
        {
            InitializeComponent();
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
        }
        private void POSButtonTouch_Load(object sender, EventArgs e)
        {

        }
        private void POSButtonTouch_Click(object sender, EventArgs e)
        {
            if(Clicked!=null)
            {
                Clicked(sender, e);
            }
        }

        private void lblproduct_Click(object sender, EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(sender, e);
            }
        }

        private void POSButtonTouch_MouseHover(object sender, EventArgs e)
        {
          
            
        }
        public void OnClicked(EventArgs e)
        {
            if (Clicked != null)
            {
                Clicked(this, e);
            }
        }

        private void POSButtonTouch_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
