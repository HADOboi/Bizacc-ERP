using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using atACCFramework.BaseClasses;
using atACCFramework.Common;
using atACCFramework.UserControls;
using atACCORM;
using System.Data.Entity;
using atACC.Common;
using atACC.CommonMessages;
using atACC.CommonExtensions;
using atACCFramework;
using atACC.Common.SubForms;
using System.Data.SqlClient;

namespace atACC.ServiceManagement
{
    public partial class SetServiceDisplayCaptions : DialogBase
    {
        #region Constructor
        public SetServiceDisplayCaptions()
        {
            InitializeComponent();
        }
        #endregion

        #region Private Variables
        int LanguageID;
        #endregion

        #region Populate Events
        private void SetLanguageID()
        {
            if (GlobalFunctions.LanguageCulture == "ar-QA")
            {
                LanguageID = 2;
            }
            else
            {
                LanguageID = 1;
            }
        }
        private void GetDisplayFields()
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("LanguageID", LanguageID));
            SqlHelper sqlHelper = new SqlHelper();
            DataSet dsUnits = sqlHelper.ExecuteProcedure("SPSelectServiceCaption", sqlParameters);
            if (dsUnits.Tables.Count == 0) return;
            DataTable dt = dsUnits.Tables[0];
            List<string> entDisplay = new List<string>();
            foreach (DataRow item in dt.Rows)
            {
                txtSerialNumber.Text = item["SerialNo"].ToString2();
                txtProductVoucherNo.Text = item["ProductVoucherNo"].ToString2();
                txtComplaint.Text = item["Complaint"].ToString2();
                txtComments.Text = item["Comments"].ToString2();
                txtUserField1.Text = item["UserField1"].ToString2();
                txtUserField2.Text = item["UserField2"].ToString2();
                txtUserField3.Text = item["UserField3"].ToString2();
                txtUserField4.Text = item["UserField4"].ToString2();
                txtUserField5.Text = item["UserField5"].ToString2();
            }
        }
        #endregion

        #region Form Events
        private void SetServiceDisplayCaptions_Activated(object sender, EventArgs e)
        {
            try
            {
                txtSerialNumber.Focus();
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void SetServiceDisplayCaptions_Load(object sender, EventArgs e)
        {
            try
            {
                SetLanguageID();
                GetDisplayFields();
                txtSerialNumber.Focus();
                MaximizeButton.Visible = MinimizeButton.Visible = false;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private bool SetServiceDisplayCaptions_atOkClick(object source, OKClickEventArgs e)
        {
            List<SqlParameter> sqlParameters = new List<SqlParameter>();
            sqlParameters.Add(new SqlParameter("SerialNo", txtSerialNumber.Text));
            sqlParameters.Add(new SqlParameter("Complaint", txtComplaint.Text));
            sqlParameters.Add(new SqlParameter("Comments", txtComments.Text));
            sqlParameters.Add(new SqlParameter("ProductVoucherNo", txtProductVoucherNo.Text));
            sqlParameters.Add(new SqlParameter("UserField1", txtUserField1.Text));
            sqlParameters.Add(new SqlParameter("UserField2", txtUserField2.Text));
            sqlParameters.Add(new SqlParameter("UserField3", txtUserField3.Text));
            sqlParameters.Add(new SqlParameter("UserField4", txtUserField4.Text));
            sqlParameters.Add(new SqlParameter("UserField5", txtUserField5.Text));
            sqlParameters.Add(new SqlParameter("LanguageID", LanguageID));
            SqlHelper sqlHelper = new SqlHelper();
            DataSet ds = sqlHelper.ExecuteProcedure("SPUpdateServiceCaption", sqlParameters);
            return true;
        }
        #endregion
    }
}
