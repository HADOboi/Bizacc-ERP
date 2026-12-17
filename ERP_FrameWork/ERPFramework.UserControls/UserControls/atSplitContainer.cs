using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Drawing;
namespace atACCFramework.UserControls
{
   public class atSplitContainer:SplitContainer
    {
        public atSplitContainer()
        {
            this.DoubleBuffered = true;
        }
        #region Override Methods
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
        #endregion
    }
}
