using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACCFramework.Common;

namespace atACC.ANI.Reports
{
    public partial class sampleform : atReportFormBase
    {
        public sampleform()
        {
            InitializeComponent();
        }

        private void sampleform_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            e.ReportPath = Application.StartupPath + "\\ANI.Reports\\SampleReport1.rdl";
            DataSet ds = new DataSet();
            e.DataSource = ds;
        }
    }
}
