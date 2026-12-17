using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;

namespace atACCFramework.UserControls
{
    public class atCheckBox : System.Windows.Forms.CheckBox
    {
        #region Override Methods
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown( e );
			if ( e.KeyCode == Keys.Return && e.Handled==false )
			{
				SendKeys.Send( "{TAB}" );
			}
        }
        #endregion
    }
}
