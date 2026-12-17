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
    public partial class frmCheckListAnalysisCode : atReportFormBase
        {
        ToolTip tooltip;    
            public frmCheckListAnalysisCode()
        {
            InitializeComponent();
        }

        private void frmCheckListAnalysisCode_atPreviewClick(object source, PreviewClickEventArgs e)
        {
            e.ReportPath = Application.StartupPath + "\\ADM.Reports\\rptCheckListAnalysisCode.rdlc";
            DataSet ds = new DataSet();
            // For Executing SP
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("Name", txtCode.Text));
            sqlParameters.Add(new SqlParameter("All", chkAll.Checked ? 1 : 0));
            SqlHelper sqlh = new SqlHelper();
            ds = sqlh.ExecuteProcedure("SPCheckListAnalysisCode", sqlParameters);

            ds.Tables[0].TableName = "dsAnalysisCode";
            
            e.DataSource = ds;
       }

        private void frmCheckListAnalysisCode_Load(object sender, EventArgs e)
        {
            tooltip = new ToolTip();
            tooltip.SetToolTip(txtCode, MessageKeys.MsgEnterCode.GetMsg());      
        }

        private void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            txtCode.Enabled = !chkAll.Checked;
        }
    }
}
