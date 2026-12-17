using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
	public class atButton : Button
	{
        #region Override Methods
        protected override void InitLayout()
        {
            base.InitLayout();
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.BackColor = atColorSettings.Default.ButtonBackColor;
        }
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
