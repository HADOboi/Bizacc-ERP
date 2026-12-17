using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace CompanySetting
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btOK_Click(object sender, EventArgs e)
        {
            string sFileName = Application.StartupPath + "\\Web.config";
            string sData = File.ReadAllText(sFileName);

            string sNewData = sData.Substring(0, sData.IndexOf("<connectionStrings>")) + "<connectionStrings>" + Environment.NewLine;
            sNewData += @"<add name=""ERPDb"" connectionString=""Server="+ tbServer.Text +";Integrated Security=False;User ID="+ tbUser.Text +";Password="+ tbPassword.Text +";database="+ tbDatabase.Text + @""" />";
            sNewData += Environment.NewLine + "</connectionStrings>" + sData.Substring(sData.IndexOf("</connectionStrings>") + "</connectionStrings>".Length + 1) + Environment.NewLine;
            File.WriteAllText(sFileName, sNewData);

            MessageBox.Show("Done!", "Company");
            Close();
        }
    }
}
