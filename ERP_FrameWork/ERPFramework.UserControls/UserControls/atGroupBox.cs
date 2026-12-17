using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using atACC.CommonExtensions;

namespace atACCFramework.UserControls
{
   public class atGroupBox : System.Windows.Forms.GroupBox
    {
       protected override void InitLayout()
       {
           base.InitLayout();
           this.BackColor = atColorSettings.Default.GroupBoxBackColor;
       }
    }
}
