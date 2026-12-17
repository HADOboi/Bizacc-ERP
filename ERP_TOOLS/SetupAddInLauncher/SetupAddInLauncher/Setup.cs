using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace SetupAddInLauncher
{
    public partial class Setup : Form
    {
        string _arg1, _arg2;
        public Setup(string arg1, string arg2)
        {
            InitializeComponent();
            _arg1 = arg1;
            _arg2 = arg2;
        }

        private void Setup_Load(object sender, EventArgs e)
        {
            Process.Start(Application.StartupPath + "\\SetupAddIn.exe", _arg1 + " " + _arg2);
            this.Close();
        }

        void process_Exited(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
