using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using RMS;
using RMS.Controls;
using System.Data.SqlClient;
namespace RMS.Forms
{
    public partial class FloorView : Form
    {
        bool blnNewRecord = false;
        
        public FloorView()
        {
            InitializeComponent();
        }
        private void ClearAll()
        {
            blnNewRecord = true;
            txtfloorCode.Text = "";
            txtfloorName.Text = "";
            txtfloorCode.Tag = "";
            imgfloor.ImageData = null;
            txtfloorCode.Focus();
        }
        private void fillGrid()
        {
            string sql = " select id, Code, Name from TB_RMS_Floor order by id desc ";
            DataTable dtFloors = new DataTable();
            dtFloors= DbHelper.FillData(sql);
            dgdetails.DataSource = dtFloors;
            dgdetails.AutoGenerateColumns = false;
            dgdetails.Refresh();

        }
        private bool SaveData()
        {
            if (txtfloorCode.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Floor code must be entered!");
                txtfloorCode.Focus();
                return false;
            }
            if(txtfloorName.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Floor Name must be entered!");
                txtfloorName.Focus();
                return false;
            }
            string sql = "";
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    if (blnNewRecord)
                    {
                        sql = @"insert into TB_RMS_Floor(LoginUserID,LocationID,FinancialPeriodID,Code,Name,floorImage)
                        values(" + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + Common.iCurrentFinancialPeriodID;
                        sql = sql + ",'" + txtfloorCode.Text + "','" + txtfloorName.Text + "',@floorImage)";
                    }
                    else
                    {
                        sql = "update TB_RMS_Floor set Code='" + txtfloorCode.Text + "',Name='" + txtfloorName.Text + "',floorImage=@floorImage where id=" + txtfloorCode.Tag.ToString();

                    }
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlParameter _parmeterImg = new SqlParameter("floorImage", SqlDbType.Image);
                    if(imgfloor.ImageData!=null)
                    {
                        _parmeterImg.Value = imgfloor.ImageData;
                    }
                    else
                    {
                        _parmeterImg.Value = DBNull.Value;
                    }
                    cmd.Parameters.Add(_parmeterImg);
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    _trans.Commit();   
                    if(blnNewRecord)
                    {
                        AnimatedMsgBox.Show("New floor created!");
                    }
                    else
                    {
                        AnimatedMsgBox.Show("Floor updated!");
                    }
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
            return true;
        }
        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnclose2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(SaveData())
            {
                ClearAll();
                fillGrid();
                txtfloorCode.Focus();
            }
        }

        private void FloorView_Load(object sender, EventArgs e)
        {
            ClearAll();
            fillGrid();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
           
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (blnNewRecord) { return; }
            if(AnimatedMsgBox.Show("Are you sure to delete floor ?","",AnimatedMsgBox.Buttons.YesNo,AnimatedMsgBox.Icon.Question)==DialogResult.No)
            {
                return;
            }
            string sql = "delete from TB_RMS_Floor where id=" + txtfloorCode.Tag.ToString();
            DbHelper.ExecuteNonQuery(sql);
            ClearAll();
            fillGrid();
        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgdetails.CurrentRow == null) { return; }
            if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if(dv!=null)
            {
                txtfloorCode.Tag= dv.Row["id"].ToString();
                txtfloorCode.Text = dv.Row["Code"].ToString();
                txtfloorName.Text = dv.Row["Name"].ToString();
                string sql = "select floorImage from TB_RMS_Floor where id=" + txtfloorCode.Tag.ToString();
                DataTable dtImg = new DataTable();
                dtImg = DbHelper.FillData(sql);
                imgfloor.ImageData = null;
                if(dtImg.Rows.Count>0)
                {
                    if(dtImg.Rows[0]["floorImage"] !=DBNull.Value)
                    {
                        imgfloor.ImageData = (byte[])dtImg.Rows[0]["floorImage"];
                    }
                }
                blnNewRecord = false;
            }
        }

        private void txtfloorName_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Return)
            {
                btnSave_Click(sender, e);
            }
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }
    }
}
