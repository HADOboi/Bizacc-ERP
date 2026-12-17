using atACCFramework.BaseClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using LocalORM;
using System.Data.SqlServerCe;

namespace atACC.ANI.Settings
{
    public partial class PrintFormatNameView : DialogBase
    {
        SettingsDbEntities sdb;
        List<PrintFormatName> printFormatNames;
        public PrintFormatNameView()
        {
            InitializeComponent();

            sdb = new SettingsDbEntities();
            printFormatNames = sdb.PrintFormatNames.ToList();
            bindPrintFormat.DataSource = printFormatNames;
            dgPrintFormatName.DataSource = bindPrintFormat;
        }

        private bool PrintFormatNameView_atOkClick(object source, OKClickEventArgs e)
        {
            string sConnectionstring = "Data Source=" + Application.StartupPath + "\\SettingsDb.sdf;Password=atl@123;Persist Security Info=True";
            using (SqlCeConnection conn = new SqlCeConnection(sConnectionstring))
            {
                conn.Open();
                try
                {
                    foreach (PrintFormatName item in printFormatNames)
                    {
                        string sql = "Update tblPrintFormatName set FormatName = '" + item.FormatName + "' where id = " + item.id;
                        using (SqlCeCommand cmd = new SqlCeCommand(sql, conn))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                finally
                {
                    conn.Close();
                }
                

            }
            return true;
        }
    }
}
