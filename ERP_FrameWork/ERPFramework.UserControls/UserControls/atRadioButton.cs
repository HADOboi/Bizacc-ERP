using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace atACCFramework.UserControls
{
    public  class atRadioButton : System.Windows.Forms.RadioButton
    {

        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
		protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
		{
			base.OnKeyDown( e );
			if ( e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled==false )
			{
				System.Windows.Forms.SendKeys.Send( "{TAB}" );
			}
        }

    }
}
