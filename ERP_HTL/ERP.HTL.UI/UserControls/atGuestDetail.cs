using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACC.Common;
using atACC.CommonMessages;
using atACCFramework;
using atACCFramework.Common;
using atACC.HTL.ORM;
using System.Data.SqlClient;

namespace atACC.HTL.UI.UserControls
{
    public partial class atGuestDetail : UserControl
    {

        #region Private Variables
        atACCHotelEntities dbh;
        public string m_NumberFormat;
        #endregion

        #region Constructor
        public atGuestDetail()
        {
            InitializeComponent();
            m_NumberFormat = "N" + GlobalFunctions.CompanyNoofDecimals;
            ColRate.DefaultCellStyle.Format = m_NumberFormat;
            ColOpeningBalance.DefaultCellStyle.Format = m_NumberFormat;
            ColCheckInGrandTotal.DefaultCellStyle.Format = m_NumberFormat;
            ColRMS.DefaultCellStyle.Format = m_NumberFormat;
            ColRoomService.DefaultCellStyle.Format = m_NumberFormat;
            ColLaundry.DefaultCellStyle.Format = m_NumberFormat;
            ColAdvance.DefaultCellStyle.Format = m_NumberFormat;
            ColPayment.DefaultCellStyle.Format = m_NumberFormat;
            ColBalance.DefaultCellStyle.Format = m_NumberFormat;
        }
        #endregion

        #region Populate Events
        public void fnPopulateGuestDetail()
        {
            DataSet ds = new DataSet();
            SqlHelper _sqlhelper = new SqlHelper();
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("BranchID", GlobalFunctions.LoginLocationID));
            ds = _sqlhelper.ExecuteProcedure("SPHTL_GuestDetail", sqlParameters);
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = ds.Tables[0];
        }
        #endregion

        #region Form Events
        private void atGuestDetail_Load(object sender, EventArgs e)
        {
            dbh = atHotelContext.CreateContext();
            fnPopulateGuestDetail();
        }
        #endregion
    }
}
