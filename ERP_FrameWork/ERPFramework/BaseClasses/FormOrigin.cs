using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.Interfaces;
using atACC.Common;
using System.Globalization;
namespace atACCFramework.BaseClasses
{
    public partial class FormBaseWindow : Form, IFormBase
    {

        public FormBaseWindow()
        {
            if (GlobalFunctions.LanguageCulture == null)
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = System.Threading.Thread.CurrentThread.CurrentCulture;
            }
            else
            {
                System.Threading.Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo(GlobalFunctions.LanguageCulture);
            }

            DoubleBuffered = true;
            InitializeComponent();
        }

      

        
      
    }
}
