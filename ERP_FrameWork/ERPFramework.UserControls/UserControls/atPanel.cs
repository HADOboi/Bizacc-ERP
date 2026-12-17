using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
   public class atPanel : System.Windows.Forms.Panel
    {
       public atPanel()
       {
           this.DoubleBuffered = true;
       }
       #region Override Methods
       protected override void InitLayout()
       {
           base.InitLayout();
           this.BackColor = atColorSettings.Default.PanelBackColor;
       }
       #endregion
    }
}
