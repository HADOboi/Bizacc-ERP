using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCORM;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace atACC.ANI.Settings
{
    public partial class VoucherNoSettingsView : FormBase
    {
        public VoucherNoSettingsView()
        {
            InitializeComponent();
            PopulateData();
            dataGrid.AutoGenerateColumns = false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void PopulateData()
        {
            SqlHelper sqlHelper = new SqlHelper();
            string sql = @"select mv.id TransactionTypeID,
                                    mv.Name TransactionTypeName, 
                                    br.id BranchID,
                                    br.Name BranchName, 
                                    isnull(pa.value,'') VoucherNo,
                                    isnull(pa.id,0) ParamID
                               from TB_ADM_Branch br 
                               join TB_ADM_MasterValue mv on mv.id in 
                               (
                                    278,288,325,326,386,389,381,287,279,282,382,383,280,390,
                                    19,20,274,275,276,277,457,283,681,831,520,521
                               )
                               left join TB_AFK_ParamList pa on pa.LocationID = br.id and pa.FK_TransactionTypeID = mv.id
                               where br.FK_BranchType in (21,22)
                               order by mv.Name, br.Name";
            dataGrid.DataSource = sqlHelper.FillData(sql);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            DataTable dt = dataGrid.DataSource as DataTable;
            SqlHelper sqlHelper = new SqlHelper();
            
            foreach (DataRow dr in dt.Rows)
            {                
                if (dr.RowState == DataRowState.Modified)
                {
                    string sTransTypeID = dr[colTransactionTypeID.DataPropertyName].ToString();
                    string sLocationID = dr[colBranchID.DataPropertyName].ToString();
                    string sParamID = dr[colParamID.DataPropertyName].ToString();
                    string sVoucherNo = dr[colVoucherNo.DataPropertyName].ToString();
                    string sql;
                    if (sParamID == "0") // New
                    {
                        sql = "insert into TB_AFK_ParamList " +
                            "(FK_TransactionTypeID,LocationID,Value) " +
                            "values (" + sTransTypeID + "," + sLocationID + ",'" + sVoucherNo + "')";
                    }
                    else
                    {
                        sql = "Update TB_AFK_ParamList set Value = '" + sVoucherNo + "' where FK_TransactionTypeID = " + sTransTypeID + " and LocationID = " + sLocationID;
                    }
                    sqlHelper.ExecuteNonQuery(sql);
                }
            }
            atMessageBox.Show("Updated Successfully");
            this.Close();
        }
    }
}
