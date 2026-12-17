using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
    public class atTabControl : System.Windows.Forms.TabControl
    {

        protected override void InitLayout()
        {
            base.InitLayout();
            foreach (TabPage tbp in this.TabPages)
            {
                tbp.BackColor = atColorSettings.Default.PanelBackColor;
            }
          
        }
		protected override void OnKeyDown(System.Windows.Forms.KeyEventArgs e)
		{
			base.OnKeyDown( e );
			if ( e.KeyCode == System.Windows.Forms.Keys.Return && e.Handled==false )
			{
				//System.Windows.Forms.SendKeys.Send( "{TAB}" );
			}
		}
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
    }
}
