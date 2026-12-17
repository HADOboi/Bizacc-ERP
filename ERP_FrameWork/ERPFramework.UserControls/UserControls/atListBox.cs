using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace atACCFramework.UserControls
{
   public class atListBox : System.Windows.Forms.ListBox
    {
       #region Override Methods
	   protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
	   {
		   base.OnKeyDown( e );
		   if ( e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled==false )
		   {
			   System.Windows.Forms.SendKeys.Send( "{TAB}" );
		   }
       }
       #endregion
    }
}
