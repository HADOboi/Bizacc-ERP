using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS.Forms;
using RMS;
using System.Data.SqlClient;
using RMS.Controls;
using Microsoft.Reporting.WinForms;
using System.IO;
using System.Net.Mail;

namespace RMS.Reports
{
    public partial class CloseSessionView : Form
    {
        DataTable dtdenominations;
        DataTable dtSessionDenominations;
        DataTable dtSession;
        string sNumberFormat;
        bool blnSessionFound = false;
        string sQtyFormat;
        public CloseSessionView()
        {
            InitializeComponent();
            PopulateDenominations();
            ClearAll();
            sNumberFormat = "N" + Common.iNoofDecimals.ToString();
            sQtyFormat = "N" + Common.iNoofDecimalsQty.ToString();
            txtopening.Format = sNumberFormat;
            txtcashCollected.Format = sNumberFormat;
            txtcardCollected.Format = sNumberFormat;
            colAmount.DefaultCellStyle.Format = sNumberFormat;
            colqty.DefaultCellStyle.Format = sQtyFormat;

            if (Common.iCurrentUserID != (int)ENLoginUser.Administrator)
            {
                int iUserID = Common.iCurrentUserID;
                btnUser.Text = Common.getUserNameFromId(iUserID);
                btnUser.Tag = iUserID;
                btnUser.Enabled = false;
                ShowSessionDetails(iUserID, 0);
            }

        }
        private void PopulateDenominations()
        {
            string sql = @"select id,Name,Value from TB_ADM_DENOMINATION order by id asc";
            dtdenominations = DbHelper.FillData(sql);
            colname.DisplayMember = "Name";
            colname.ValueMember = "id";
            colname.DataSource = dtdenominations;
        }
        private void ClearAll()
        {
            dtSessionDenominations = new DataTable();
            string sql = @"select sdnm.id,sdnm.FK_DenominationID,sdnm.Qty,dnm.Value,sdnm.Amount from 
                TB_ADM_DENOMINATION dnm
                left join TB_ADM_SessionDenomination sdnm on dnm.id=sdnm.FK_DenominationID and sdnm.FK_SessionID=0";
            dtSessionDenominations = DbHelper.FillData(sql);
            txtcashCollected.Value = 0;
            txtcardCollected.Value = 0;
            txtremarks.Text = "";
            txtopening.Value = 0;

            BindGrid();
        }
        private void EnableDetails(bool blnEnable)
        {
            try
            {
                txtopening.Enabled = blnEnable;
                txtcashCollected.Enabled = blnEnable;
                txtcardCollected.Enabled = blnEnable;
                txtremarks.Enabled = blnEnable;
                dgdetails.Enabled = blnEnable;
                btnshow.Enabled = blnEnable;
                btnupdate.Enabled = blnEnable;
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void ShowSessionDetails(int iUserID,int iSessionID)
        {
            string sql = "";
            if (iSessionID != 0)
            {
                sql = @"select id,DateFrom,DateTo, FK_MVStatus, OpeningCash, TotalCashCollected, TotalCardCollected, 
                Remarks from TB_ADM_Session where id=" + iSessionID;
                dtSession = DbHelper.FillData(sql);
            }
            else
            {
                sql = @"select id,DateFrom,DateTo, FK_MVStatus, OpeningCash, TotalCashCollected, TotalCardCollected, 
                Remarks from TB_ADM_Session where FK_LoginUserID=" + iUserID + @" 
                AND FK_MVStatus=" + (int)ENMVSessionStatus.Open ;
                dtSession = DbHelper.FillData(sql);
                
            }
            if(dtSession!=null && dtSession.Rows.Count>0)
            {
                int _iSessionID = dtSession.Rows[0]["id"].ToString().ToInt32();
                EnableDetails(true);
                blnSessionFound = true;
                txtopening.Value = dtSession.Rows[0]["OpeningCash"].ToString().ToDecimal();
                txtcashCollected.Value = dtSession.Rows[0]["TotalCashCollected"].ToString().ToDecimal();
                txtcardCollected.Value = dtSession.Rows[0]["TotalCardCollected"].ToString().ToDecimal();
                btnstatus.Tag = dtSession.Rows[0]["FK_MVStatus"].ToString().ToInt32();
                btnstatus.Text = Common.getMasterValueNameFromID(btnstatus.Tag.ToString().ToInt32());
                dtSessionDenominations = new DataTable();
                sql = @"select sdnm.id,dnm.id as FK_DenominationID, sdnm.Qty,dnm.Value,sdnm.Amount
                from TB_ADM_DENOMINATION dnm
                left join TB_ADM_SessionDenomination sdnm on dnm.id=sdnm.FK_DenominationID and  FK_SessionID=" + _iSessionID;
                dtSessionDenominations = DbHelper.FillData(sql);
                BindGrid();
                btnupdate.Enabled = false;
                btnshow.Enabled = true;
            }
            else
            {
                ClearAll();
                EnableDetails(false);
            }
        }
        private void BindGrid()
        {
            bindDenominations.DataSource = null;
            dgdetails.DataSource = null;
            dgdetails.AutoGenerateColumns = false;
            bindDenominations.DataSource = dtSessionDenominations;
            dgdetails.DataSource = bindDenominations;
        }
        private void fnCalcDenominationAmount()
        {
            if (dgdetails.CurrentRow == null) { return; }
            try
            {
                DataRowView  drowv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
                if (drowv != null)
                {
                    if (drowv.Row["FK_DenominationID"] == DBNull.Value) { return; }
                    if (drowv.Row["Qty"] == DBNull.Value) { return; }
                    string sql = "select Value from TB_ADM_DENOMINATION where id=" + drowv.Row["FK_DenominationID"].ToString().ToInt32();
                    string sResult = DbHelper.ExecuteScalar2(sql);
                    drowv.Row["Value"] = sResult.ToDecimal();
                    drowv.Row["Amount"] = drowv.Row["Qty"].ToString().ToDecimal() * drowv.Row["Value"].ToString().ToDecimal();
                    txtcashCollected.Value = dtSessionDenominations.AsEnumerable().Sum(x => x["Amount"].ToString().ToDecimal()).ToDecimal();
                    dgdetails.Refresh();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
        private void Update()
        {
            if (btnstatus.Tag == null) {  return; }
            int iCurrentSessionID = dtSession.Rows[0]["id"].ToString().ToInt32();
            string sql = @"
            update TB_ADM_Session set OpeningCash=" + txtopening.Value + @"
            ,FK_ClosedBy=" + Common.iCurrentUserID + @"
            ,TotalCashCollected=" + txtcashCollected.Value + @"
            ,TotalCardCollected=" + txtcardCollected.Value + @"
            ,Remarks='" + txtremarks.Text + @"'
            ,FK_MVStatus=" + btnstatus.Tag.ToString().ToInt32() + @"
            ,DateTo=@dateto
            where id=" + iCurrentSessionID;
            using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;cmd.CommandTimeout = 0;
                    cmd.CommandText = sql;
                    cmd.Transaction = _trans;
                    SqlParameter _paramdate = new SqlParameter("@dateto", SqlDbType.DateTime);
                    _paramdate.Value = DateTime.Now;
                    cmd.Parameters.Add(_paramdate);
                    cmd.ExecuteNonQuery();

                    sql = "delete from TB_ADM_Sessiondenomination where FK_SessionID=" + iCurrentSessionID;
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    foreach (DataRow drow in dtSessionDenominations.Rows)
                    {
                        if (drow["Qty"]!=DBNull.Value && drow["Qty"].ToString().ToDouble() != 0)
                        {
                            sql = @"insert into TB_ADM_Sessiondenomination(LoginUserID,LocationID
                            ,FK_SessionID,FK_DenominationID,Qty,Value,Amount)
                         values(" + Common.iCurrentUserID + @"," + Common.iCurrentBranchID + "," + iCurrentSessionID;
                            sql = sql + "," + drow["FK_DenominationID"].ToString().ToInt32() + @",
                          " + drow["Qty"].ToString().ToDecimal() + @",
                          " + drow["Value"].ToString().ToDecimal() + @",
                          " + drow["Amount"].ToString().ToDecimal() + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }

                    }


                    _trans.Commit();
                }
                catch(Exception ex)
                {
                    _trans.Rollback();
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }

            }
            if (btnstatus.Tag.ToString().ToInt32() == (int)ENMVSessionStatus.Close)
            {
                AnimatedMsgBox.Show("Session Closed!");
            }
            else if (btnstatus.Tag.ToString().ToInt32() == (int)ENMVSessionStatus.CloseAndLock)
            {
                AnimatedMsgBox.Show("Session Locked!");
            }
            

            if (AnimatedMsgBox.Show("Do You Want To Show The Close Session Report","Close Session!",AnimatedMsgBox.Buttons.YesNo) == DialogResult.Yes)
            {
                PreviewClick();
            }



            this.Close();
        }
        private void PreviewClick()
        {
            int iSessionID = dtSession.Rows[0]["id"].ToString().ToInt32();
            string sReportPath = Application.StartupPath + "\\RMS.Reports\\CloseCash.rdlc";
            DataSet dsMain = new DataSet();
            SqlParameter _paramSessionID = new SqlParameter("SessionID", iSessionID);
            List<SqlParameter> _sqlParameters = new List<SqlParameter>();
            _sqlParameters.Add(_paramSessionID);
            dsMain=DbHelper.FillDataDs("SP_GetSessionBasedTotalsRMS", _sqlParameters);
            DataSet dsHdr = new DataSet();
            dsHdr.Tables.Add(dsMain.Tables[0].Copy());
            dsHdr.Tables.Add(dsMain.Tables[1].Copy());
            dsHdr.Tables.Add(dsMain.Tables[2].Copy());
            dsHdr.Tables.Add(dsMain.Tables[3].Copy());
            dsHdr.Tables.Add(dsMain.Tables[4].Copy());
            dsHdr.Tables.Add(dsMain.Tables[5].Copy());
            dsHdr.Tables.Add(dsMain.Tables[6].Copy());
            dsHdr.Tables[0].TableName = "dtCloseCashHDR";
            dsHdr.Tables[1].TableName = "dtSessionDenomination";
            dsHdr.Tables[2].TableName = "dtCloseCashGroupWiseProductGroup";
            dsHdr.Tables[3].TableName = "dtCloseCashGroupWiseProduct";
            dsHdr.Tables[4].TableName = "dsRMSDetails";
            dsHdr.Tables[5].TableName = "dtpartywise";
            dsHdr.Tables[6].TableName = "dtcancelled";

            string sReportCaption = "Close Session Report";
            frmreportRdl frm = new frmreportRdl();
            // frm.Show();
            frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
            frm.reportViewer1.LocalReport.ReportPath = sReportPath;
            frm.reportViewer1.LocalReport.EnableHyperlinks = true;
            frm.reportViewer1.LocalReport.DataSources.Clear();
            foreach(DataTable dt in dsHdr.Tables)
            {
                ReportDataSource rds = new ReportDataSource(dt.TableName, dt);
                frm.reportViewer1.LocalReport.DataSources.Add(rds);
            }
            string sdtFrom = dtSession.Rows[0]["DateFrom"].ToString().ToDateTime().ToString();
            string sdtTo= (dtSession.Rows[0]["DateTo"]==DBNull.Value?DateTime.Now.ToString(): dtSession.Rows[0]["DateTo"].ToString().ToDateTime().ToString());
            List<ReportParameter> entreportParameters = new List<ReportParameter>();
            entreportParameters.Add(new ReportParameter("Company", Common.sCompanyName));
            entreportParameters.Add(new ReportParameter("CompanyAddress", Common.sAddress1));
            entreportParameters.Add(new ReportParameter("ReportCaption", sReportCaption));
            entreportParameters.Add(new ReportParameter("AmountFormat", sNumberFormat));
            entreportParameters.Add(new ReportParameter("UserName", btnUser.Text));
            entreportParameters.Add(new ReportParameter("DateFrom", sdtFrom));
            entreportParameters.Add(new ReportParameter("DateTo", sdtTo));
            entreportParameters.Add(new ReportParameter("CashCollected", txtcashCollected.Value.ToString()));
            entreportParameters.Add(new ReportParameter("CardCollected", txtcardCollected.Value.ToString()));
            entreportParameters.Add(new ReportParameter("Remarks", txtremarks.Text));
            entreportParameters.Add(new ReportParameter("QtyFormat", sQtyFormat));
            entreportParameters.Add(new ReportParameter("OpeningCash", txtopening.Value.ToString()));
            entreportParameters.Add(new ReportParameter("SessionID", iSessionID.ToString()));
            foreach (ReportParameter _param in entreportParameters)
            {
                frm.reportViewer1.LocalReport.SetParameters(_param);
            }
          
            frm.reportViewer1.RefreshReport();
            Common.objDash.CreateNewPage(frm);
            #region Email
            if (Properties.Settings.Default.sendemailwhileclosingsession)
            {
                if (Properties.Settings.Default.toemailaddress.Trim() == "")
                {
                    AnimatedMsgBox.Show("Must set to email address!");
                    return;
                }
                if (Common.sEmail.Trim() == "") 
                {
                    AnimatedMsgBox.Show("Must set company email address!");
                    return; 
                }
                if (Common.sEmailPassword.Trim() == "")
                {
                    AnimatedMsgBox.Show("Must set company email password!");
                    return;
                }
                string sql = @"select ses.DateFrom,isnull(ses.DateTo,getdate()) as DateTo,usr.UserName from TB_ADM_Session ses
                 inner join TB_ADM_LoginUser usr on ses.FK_LoginUserID=usr.id
                  where ses.id=" + iSessionID;
                DataTable dtsessiondtls = new DataTable();
                dtsessiondtls = DbHelper.FillData(sql);
                string sfromdate = "", stodate = "";
                string susername = "";
                DateTime dtfromdate=new DateTime(), dtToDate=new DateTime();
                if (dtsessiondtls.Rows.Count > 0)
                {
                     dtfromdate = dtsessiondtls.Rows[0]["DateFrom"].ToString().ToDateTime();
                     dtToDate = dtsessiondtls.Rows[0]["DateTo"].ToString().ToDateTime();
                    sfromdate = dtfromdate.ToString("ddMMyyhhmmss");
                    stodate = dtToDate.ToString("dMMyyhhmmss");
                    susername = dtsessiondtls.Rows[0]["UserName"].ToString();
                }
                string spath = Path.GetTempPath();
                string sfilename = "CloseCashReport_" + sfromdate + "_AND_" + stodate;
                string finalpath = spath + sfilename + ".pdf";
                SavePDF(frm.reportViewer1, finalpath);

                Attachment att = new Attachment(finalpath);
                List<Attachment> entAttachments = new List<Attachment>();
                entAttachments.Add(att);
                MailHelper _mail = new MailHelper();
                _mail.sFrom = Common.sEmail;
                _mail.sLoginEmail = Common.sEmail;
                _mail.sLoginPassword = Common.sEmailPassword;
                _mail.sSubject = sfilename;
                _mail.sTo = Properties.Settings.Default.toemailaddress;
                _mail.sBody = @"Close cash report between " + dtfromdate.ToString() + " AND " + dtToDate.ToString() + @"
                 User Name : " + susername;
                _mail.entAttachments = entAttachments;
                _mail.SendEmail();
            }
            #endregion
        }
        public void SavePDF(ReportViewer viewer, string savePath)
        {
            
            byte[] Bytes = viewer.LocalReport.Render(format: "PDF", deviceInfo: "");

            using (FileStream stream = new FileStream(savePath, FileMode.Create))
            {
                stream.Write(Bytes, 0, Bytes.Length);
            }
        }
      
        private void btnUser_Click(object sender, EventArgs e)
        {
            string sql = "select id,UserName as Name from TB_ADM_LOGINUSER where id not in(" + (int)ENLoginUser.Administrator + "," + (int)ENLoginUser.PowerUser + ") order by id asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnUser.Text = frm.sSelectedName;
                btnUser.Tag = frm.iSelectedID;
                try
                {
                    if (btnUser.Tag == null || btnUser.Tag.ToString().Trim()=="")
                    {
                        ClearAll();
                        EnableDetails(false);
                        return;
                    }
                    int iUserID = btnUser.Tag.ToString().ToInt32();
                    ShowSessionDetails(iUserID, 0);
                }
                catch (Exception)
                {
                    throw;
                }
            }
        }

        private void btnstatus_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_MasterValue where FK_MasterTypeID=" + (int)ENMasterTypeT4.SessionStatus + " Order by Name asc ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnstatus.Text = frm.sSelectedName;
                btnstatus.Tag = frm.iSelectedID;
                if (btnstatus.Tag.ToString().ToInt32() != (int)ENMVSessionStatus.Open && blnSessionFound)
                {
                    btnupdate.Enabled = true;

                }
                else
                {
                    btnupdate.Enabled = false;
                }
            }
        }

        private void dgdetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                fnCalcDenominationAmount();
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            try
            {
                ClearAll();

                ShowSessionDetails(btnUser.Tag.ToString().ToInt32(), 0);
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnshow_Click(object sender, EventArgs e)
        {
            try
            {
                PreviewClick();
            }
            catch (Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message);
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                Update();
            }
            catch (Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message);
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
                SessionListView frm = new SessionListView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (frm.SelectedSessionID != 0)
                    {
                        btnUser.Tag = frm.SelectedUserID;
                        btnUser.Text = Common.getUserNameFromId(btnUser.Tag.ToString().ToInt32());
                        ShowSessionDetails(0, frm.SelectedSessionID);
                        btnupdate.Enabled = false;
                        if (btnstatus.Tag.ToString().ToInt32() == (int)ENMVSessionStatus.Open)
                        {
                            btnstatus.Enabled = true;
                        }
                        else
                        {
                            btnstatus.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
