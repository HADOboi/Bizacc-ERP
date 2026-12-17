using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace atACCFramework.UserControls
{
  public   class TextAreaExt:TextBox
    {
        public bool isNumeric { get; set; }
        #region Override Methods
        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            bool _isNumber = false;
            if (isNumeric == true)
            {
                if (e.KeyChar == 8 || e.KeyChar == 46) { return; }
                int n;
                _isNumber = int.TryParse(Char.ConvertFromUtf32(e.KeyChar), out n);
                if (_isNumber == false)
                {
                    e.Handled = true;
                }
            }
            
        }
        protected override void OnGotFocus(EventArgs e)
        {
            SelectionStart = 0;
            SelectionLength = Text.Length;
            base.OnGotFocus(e);
        }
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
