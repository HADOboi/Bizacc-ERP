using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCORM;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using LocalORM;
using atACC.CommonExtensions;
using atACC.CommonMessages;
using atACC.Common;
using System.Data.Objects;
using System.Data.SqlClient;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using Microsoft.SqlServer.Server;
using System.Globalization;

namespace atACC.ADM.Tools
{
    public partial class ChequeReminderView : UserControl
    {
        #region Private Variables
        public string m_NumberFormat;
        #endregion

        #region Constructor
        public ChequeReminderView()
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            ColAmount.DefaultCellStyle.Format = m_NumberFormat;
            colReceivedDate.DefaultCellStyle.Format = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            ColChequeDate.DefaultCellStyle.Format = CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;
            foreach (DataGridViewColumn col in dgDetails.Columns)
            {
                col.HeaderCell.Style.Font = new Font("Open Sans", 9F, FontStyle.Regular);
            }
        }
        public void fnPopulateChequeReminderReceipt()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LoginUserID ", GlobalFunctions.LoginUserID));
            sqlParameters.Add(new SqlParameter("BranchID ", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure("SPChequeReminderReceipt", sqlParameters);
            //ds = _sqlhelper.ExecuteProcedure(spName);

            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        public void fnPopulateChequeReminderPayment()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LoginUserID ", GlobalFunctions.LoginUserID));
            sqlParameters.Add(new SqlParameter("BranchID ", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure("SPChequeReminderPayment", sqlParameters);
            //ds = _sqlhelper.ExecuteProcedure(spName);

            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        #endregion

        #region Form Events
        private void dgDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgDetails.CurrentRow.DataBoundItem != null)
            {
                string _Type = dgDetails.CurrentRow.Cells[ColTransactionType.Name].Value.ToString();
                int _ID = dgDetails.CurrentRow.Cells[ColID.Name].Value.ToInt32();
                ANIHelper aniHelper = new ANIHelper();
                if (_Type == "BR")
                {
                    //aniHelper.DrillDownTransaction(EnContextID.ANI_BankReceiptView, _ID);
                    aniHelper.DrillDownTransactionAsNewTab(EnContextID.ANI_BankReceiptView, _ID);
                }
                else if(_Type == "BP")
                {
                    aniHelper.DrillDownTransactionAsNewTab(EnContextID.ANI_BankPaymentView, _ID);
                }
            }
        }
        private void ChequeReminderView_Load(object sender, EventArgs e)
        {
            dgDetails.CurrentCell = null;
        }
        #endregion


    }
}
