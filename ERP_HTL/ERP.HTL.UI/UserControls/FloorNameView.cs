using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.HTL.UI.UserControls
{
    public partial class FloorNameView : UserControl
    {
        public FloorNameView()
        {
            InitializeComponent();
        }
        public string Caption { get { return lblCap.Text; } set { lblCap.Text = value; } }
    }
}
