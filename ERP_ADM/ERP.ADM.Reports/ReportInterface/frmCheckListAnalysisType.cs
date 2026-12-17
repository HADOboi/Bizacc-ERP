using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.ADM;
using atACC.Common;
using atACC.CommonExtensions;
using atACCFramework.BaseClasses;
using atACCFramework.ReportBases;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.SqlClient;
using atACC.ADM.Reports;
using atACC.CommonMessages;

namespace atACC.ADM.Reports
{
    public partial class frmCheckListAnalysisType : atReportFormBase
    {
        ToolTip tooltip;
        public frmCheckListAnalysisType()
        {
            InitializeComponent();
        }

        private void frmCheckListAnalysisType_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListAnalysisType.rdlc";
            DataSet ds = new DataSet();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("code", txtCode));
            sqlParameters.Add(new SqlParameter("All", chkAll.Checked ? 1 : 0));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure ("SPCheckListAnalysisType", sqlParameters);

            ds.Tables[0].TableName = "dsAnalysisType";

            e.DataSource = ds;
        }

        private void frmCheckListAnalysisType_Load(object sender, EventArgs e)
        {
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtCode,MessageKeys.MsgEnterCode.GetMsg());
        }
    }
}
