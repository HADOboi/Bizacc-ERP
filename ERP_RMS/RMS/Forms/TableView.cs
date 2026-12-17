using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using RMS;
using RMS.Controls;
namespace RMS.Forms
{
    public partial class TableView : Form
    {
        bool blnNewRecord=false;
        public TableView()
        {
            InitializeComponent();
        }
        private void ClearAll()
        {
            blnNewRecord = true;
            txtdescription.Text = "";
            txtfloor.Text = "";
            txttablename.Text = "";
            txttablename.Tag = "";
            txtfloor.Tag = "";
            imgtable.ImageData = null;
            btnSave.Enabled = true;
            txtnoofchairs.Value = 1;
            txttablename.Focus();
        }
        private void fillGrid()
        {
            string sql = " select id,Name,Description,FK_Floor from TB_RMS_Table order by id desc ";
            DataTable dtFloors = new DataTable();
            dtFloors = DbHelper.FillData(sql);
            dgdetails.AutoGenerateColumns = false;
            dgdetails.DataSource = dtFloors;
            
        }
        private bool SaveData()
        {
            if (txttablename.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Table name must be entered!");
                txttablename.Focus();
                return false;
            }
            if (txtfloor.Tag.ToString().Trim()=="")
            {
                AnimatedMsgBox.Show("Floor must be selected!");
                txtfloor.Focus();
                return false;
            }
            btnSave.Enabled = false;
            string sql = "";
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    if (blnNewRecord)
                    {
                        sql = @"insert into TB_RMS_Table(LoginUserID,LocationID,FinancialPeriodID,Name,Description,FK_Floor,tableImage,iNoofChairs)
                        values(" + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + Common.iCurrentFinancialPeriodID;
                        sql = sql + ",'" + txttablename.Text + "','" + txtdescription.Text + "'," + txtfloor.Tag.ToString() + ",@tableImage," + txtnoofchairs.Value + ")";
                    }
                    else
                    {
                        sql = "update TB_RMS_Table set Name='" + txttablename.Text + "',Description='" + txtdescription.Text + "'";
                        sql=sql + ",FK_Floor=" + txtfloor.Tag.ToString() + ",tableImage=@tableImage,iNoofChairs=" + txtnoofchairs.Value + " where id=" + txttablename.Tag.ToString();

                    }
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    SqlParameter _parImg = new SqlParameter("@tableImage",SqlDbType.Image);
                    if(imgtable.ImageData==null)
                    {
                        
                        _parImg.Value = DBNull.Value;
                    }
                    else
                    {
                        _parImg.Value = imgtable.ImageData;
                    }
                    cmd.Parameters.Add(_parImg);
                    cmd.ExecuteNonQuery();
                    _trans.Commit();
                    if (blnNewRecord)
                    {
                        AnimatedMsgBox.Show("New table created!");
                    }
                    else
                    {
                        AnimatedMsgBox.Show("Table updated!");
                    }
                    
                }
                catch (Exception ex)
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
        private void btnFindFloor_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_RMS_Floor order by Name asc";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtfloor.Text = frm.sSelectedName;
                txtfloor.Tag = frm.iSelectedID;
            }
            
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnclose2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (SaveData())
            {
                ClearAll();
                fillGrid();
            }
        }

        private void TableView_Load(object sender, EventArgs e)
        {
            ClearAll();
            fillGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (blnNewRecord) { return; }
                if (AnimatedMsgBox.Show("Are you sure to delete table ?", "", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.No)
                {
                    return;
                }
                string sql = "delete from TB_RMS_Table where id=" + txttablename.Tag.ToString();
                DbHelper.ExecuteNonQuery(sql);
                ClearAll();
                fillGrid();
            }
            catch(Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message);
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void dgdetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgdetails.CurrentRow == null) { return; }
            if (dgdetails.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgdetails.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                btnSave.Enabled = true;
                txttablename.Tag = dv.Row["id"].ToString();
                txttablename.Text = dv.Row["Name"].ToString();
                txtdescription.Text = dv.Row["Description"].ToString();
                txtfloor.Tag= dv.Row["FK_Floor"].ToString();
                txtfloor.Text = Common.getfloorNameFromID(dv.Row["FK_Floor"].ToString().ToInt32());
                string sql = "select tableImage,isnull(iNoofChairs,1) as iNoofChairs  from TB_RMS_Table where id=" + txttablename.Tag.ToString().ToInt32();
                DataTable dtImg = new DataTable();
                dtImg=DbHelper.FillData(sql);
                if(dtImg.Rows.Count>0)
                {
                    txtnoofchairs.Value = dtImg.Rows[0]["iNoofChairs"].ToString().ToInt32();
                    if (dtImg.Rows[0]["tableImage"] !=DBNull.Value)
                    {
                        imgtable.ImageData = (byte[])dtImg.Rows[0]["tableImage"];
                    }
                    else
                    {
                        imgtable.ImageData = null;
                    }
                }
                blnNewRecord = false;
            }
        }

        private void skyPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.Red;
        }

        private void pnlFooter_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
