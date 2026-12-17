using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace atACCFramework.UserControls
{
    public class CloseButton:Button
    {
        protected override void OnMouseEnter(EventArgs e)
        {
            ForeColor = Color.White;
            base.OnMouseEnter(e);
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            ForeColor = Color.DarkGray;
            base.OnMouseLeave(e);
        }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
        }
    }
}
