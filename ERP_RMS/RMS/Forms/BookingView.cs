using RMS.Controls;
using RMS.SubForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS.Forms
{
    public partial class BookingView : Form
    {
        bool blnNewRecord = false;
        public BookingView()
        {
            InitializeComponent();
        }
        private void ClearAll()
        {
            dtvoucherdate.Value = DateTime.Now;
            txtmobile.Text = "";
            txtcustomername.Text = "";
            txtemail.Text = "";
            dtbookingdate.Value = DateTime.Now;
            lbltablename.Text = "";
            lbltablename.Tag = "";
            chkactive.Checked = true;
            GetMaxVno();
            blnNewRecord = true;
            btnDelete.Enabled = false;
        }
        private void GetMaxVno()
        {
            string sql = "select isnull(max(convert(int, isnull(voucherNo,0))),0) +1 from TB_RMS_Booking ";
            txtVoucherNo.Text= DbHelper.ExecuteScalar2(sql);
            txtVoucherNo.Tag = "";
        }
        private void btnTable_Click(object sender, EventArgs e)
        {
            TableSelectionView frm = new TableSelectionView(0);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lbltablename.Tag = frm.SelectedTableID;
                lbltablename.Text = frm.SelectedTableName;
                txtnoofguests.Value = frm.iNoofChairs;

            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
            txtVoucherNo.Focus();

        }

        private void btnclose2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BookingView_Load(object sender, EventArgs e)
        {
            ClearAll();
            dtvoucherdate.Focus();
        }
        private void ReloadData()
        {
            string sql = @"select VoucherNo,VoucherDate,CustomerName,Mobile,Email,BookingDate,FK_TableID,NoofGuests,Status from TB_RMS_Booking
                    where id=" + txtVoucherNo.Tag.ToString().ToInt32();
            DataTable dtResult = new DataTable();
            dtResult = DbHelper.FillData(sql);
            if(dtResult.Rows.Count>0)
            {
                blnNewRecord = false;
                txtVoucherNo.Text = dtResult.Rows[0]["VoucherNo"].ToString();
                dtvoucherdate.Value= dtResult.Rows[0]["VoucherDate"].ToString().ToDateTime();
                txtcustomername.Text= dtResult.Rows[0]["CustomerName"].ToString();
                txtmobile.Text = dtResult.Rows[0]["Mobile"].ToString();
                txtemail.Text = dtResult.Rows[0]["Email"].ToString();
                dtbookingdate.Value= dtResult.Rows[0]["BookingDate"].ToString().ToDateTime();
                lbltablename.Tag= dtResult.Rows[0]["FK_TableID"].ToString().ToInt32();
                lbltablename.Text = Common.getTableNameFromID(lbltablename.Tag.ToString().ToInt32());
                txtnoofguests.Value=dtResult.Rows[0]["NoofGuests"].ToString().ToInt32();
                chkactive.Checked = dtResult.Rows[0]["Status"].ToString().ToBool();
                btnDelete.Enabled = true;
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtcustomername.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Customer Name can't be blank!");
                txtcustomername.Focus();
                return;
            }
            if(txtmobile.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Mobile Number can't be blank!");
                txtmobile.Focus();
                return;
            }
            if(lbltablename.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Table must be selected!");
                return;
            }
            string sql= @"select id from TB_RMS_Booking where FK_TableID=" + lbltablename.Tag.ToString().ToInt32() + @"
                 and id<>" + txtVoucherNo.Tag.ToString().ToInt32() + " and status=1 ";
            string sresult = DbHelper.ExecuteScalar2(sql);
            if(sresult.ToInt32()>0)
            {
                AnimatedMsgBox.Show("Table already booked!");
                return;
            }
            using(SqlConnection conn=new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                     sql = "";
                    if(blnNewRecord)
                    {
                        sql = @"insert into TB_RMS_Booking(VoucherNo, VoucherDate, CustomerName, Mobile, Email, BookingDate, FK_TableID, NoofGuests, Status)
                            values('" + txtVoucherNo.Text + "',@vdate,'" + txtcustomername.Text + "','" + txtmobile.Text + "','" + txtemail.Text + @"',@bookingdate
                          ," + lbltablename.Tag.ToString().ToInt32() + @"," + txtnoofguests.Text + "," + (chkactive.Checked?1:0) + ")";
                    }
                    else
                    {
                        sql = @"update TB_RMS_Booking set VoucherDate=@vdate,CustomerName='" + txtcustomername.Text + "',Mobile='" + txtmobile.Text + @"'
                        ,Email='" + txtemail.Text + "',BookingDate=@bookingdate,FK_TableID=" + lbltablename.Tag.ToString().ToInt32() + @" 
                        ,NoofGuests=" + txtnoofguests.Value + ",Status=" + (chkactive.Checked ? 1 : 0) + " where id=" + txtVoucherNo.Tag.ToString().ToInt32();
                    }
                    SqlCommand cmd = new SqlCommand();
                    cmd.Connection = conn;
                    cmd.CommandTimeout = 0;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = sql;
                    cmd.Transaction = _trans;
                    SqlParameter _paramDate = new SqlParameter("vdate", SqlDbType.DateTime);
                    _paramDate.Value = dtvoucherdate.Value;
                    cmd.Parameters.Add(_paramDate);
                    SqlParameter _bookingDate = new SqlParameter("bookingdate", SqlDbType.DateTime);
                    _bookingDate.Value = dtbookingdate.Value;
                    cmd.Parameters.Add(_bookingDate);
                    cmd.ExecuteNonQuery();

                    sql = "update TB_RMS_Table set Booked=" + (chkactive.Checked?1:0) + " where id=" + lbltablename.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    _trans.Commit();
                    if(blnNewRecord)
                    {
                        AnimatedMsgBox.Show("New Booking Created...");
                    }
                    else
                    {
                        AnimatedMsgBox.Show("Booking Updated...");
                    }
                    ClearAll();
                    dtvoucherdate.Focus();
                }
                catch(Exception ex)
                {
                    _trans.Rollback();
                    AnimatedMsgBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if(AnimatedMsgBox.Show("Are you sure to delete booking ?","",AnimatedMsgBox.Buttons.YesNo,AnimatedMsgBox.Icon.Question)
                ==DialogResult.No)
            {
                return;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = "delete from TB_RMS_Booking where id=" + txtVoucherNo.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql = "update TB_RMS_Table set Booked=0 where id=" + lbltablename.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    _trans.Commit();
                    MessageBox.Show("Booking Deleted...");
                    ClearAll();
                    dtvoucherdate.Focus();
                }
                catch(Exception ex)
                {
                    _trans.Rollback();
                    AnimatedMsgBox.Show(ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchBookingView frm = new SearchBookingView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtVoucherNo.Tag = frm.SelectedID;
                ReloadData();
            }
        }
    }
}
