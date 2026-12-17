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
    public partial class WaiterView : Form
    {
        bool blnNewRecord;
        public WaiterView()
        {
            InitializeComponent();
            lblcommissionslabcap.Visible = Common.blnSalesManCommission;
            txtcommissionSlab.Visible = Common.blnSalesManCommission;
            btnFindSlab.Visible = Common.blnSalesManCommission;
            btnClearSlab.Visible = Common.blnSalesManCommission;
        }
        private void ClearAll()
        {
            txtwaiterCode.Tag = "";
            txtwaiterName.Tag = "";
            txtwaiterCode.Text= Common.getSequenceNo((int)ENMVMTTransactionType.Employee, 0, 0, "");
            txtwaiterName.Text = "";
            txtDescription.Text = "";
            txtaddress1.Text = "";
            txtaddress2.Text = "";
            txtaddress3.Text = "";
            txtcity.Text = "";
            txtpostalcode.Text = "";
            txttelephone.Text = "";
            txtmobile.Text = "";
            txtemail.Text = "";
            chkactive.Checked = true;
            txtwaiterName.Focus();
            blnNewRecord = true;
            imgwaiterimage.ImageData = null;
            txtcommissionSlab.Text = "";
            txtcommissionSlab.Tag = "";
        }
        private bool SaveData()
        {
            if (txtwaiterName.Text.Trim() == "")
            {
                AnimatedMsgBox.Show("Waiter name must be entered!");
                txtwaiterName.Focus();
                return false;
            }
            if (txtwaiterCode.Text.ToString().Trim() == "")
            {
                AnimatedMsgBox.Show("Waiter code can't be blank!");
                txtwaiterCode.Focus();
                return false;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    SqlParameter paramLoginUserID = new SqlParameter("LoginUserID", Common.iCurrentUserID);
                    SqlParameter paramLocationID = new SqlParameter("LocationID", Common.iCurrentBranchID);
                    SqlParameter paramCode = new SqlParameter("Code", txtwaiterCode.Text);
                    SqlParameter paramName = new SqlParameter("Name", txtwaiterName.Text);
                    SqlParameter paramDescription = new SqlParameter("Description", txtDescription.Text);
                    SqlParameter paramStatus = new SqlParameter("Status", chkactive.Checked?1:0);
                    SqlParameter paramEmployeeTypeID = new SqlParameter("EmployeeTypeID", (int)ENMVEmployeeType.Waiter);
                    SqlParameter paramBranchID = new SqlParameter("BranchID", Common.iCurrentBranchID);
                    SqlParameter paramAddress1 = new SqlParameter("Address1", txtaddress1.Text);
                    SqlParameter paramAddress2 = new SqlParameter("Address2", txtaddress2.Text);
                    SqlParameter paramAddress3 = new SqlParameter("Address3", txtaddress3.Text);
                    SqlParameter paramCity = new SqlParameter("City", txtcity.Text);
                    SqlParameter paramPostalCode = new SqlParameter("PostalCode",txtpostalcode.Text);
                    SqlParameter paramTelephone = new SqlParameter("Telephone", txttelephone.Text);
                    SqlParameter paramMobile = new SqlParameter("Mobile", txtmobile.Text);
                    SqlParameter paramEmail = new SqlParameter("Email", txtemail.Text);
                    SqlParameter paramState = new SqlParameter("State", txtstate.Text);
                    SqlParameter paramEmployeeImage = new SqlParameter("EmployeeImage", imgwaiterimage.ImageData);
                    SqlParameter paramisNew = new SqlParameter("isNew", true);
                    SqlParameter paramid = new SqlParameter("id",0);
                    SqlParameter paramCommissionID = new SqlParameter("CommissionSlabID", SqlDbType.Int);
                    SqlParameter paramLedgerCode = new SqlParameter("LedgerCode", SqlDbType.VarChar);
                    
                    if (txtcommissionSlab.Tag.ToString().Trim()!="")
                    {
                        paramCommissionID.Value = txtcommissionSlab.Tag.ToString().ToInt32();
                    }
                    else
                    {
                        paramCommissionID.Value = 0;
                    }
                    //if(imgwaiterimage.ImageData==null)
                    //{
                    //    paramEmployeeImage.Value = null;
                    //}
                    SqlCommand cmd = new SqlCommand();
                    if (blnNewRecord)
                    {
                        paramisNew.Value = true;
                        paramid.Value = 0;
                        paramLedgerCode.Value = GetSeqNoLedger();

                    }
                    else
                    {
                        paramisNew.Value = false;
                        paramid.Value = txtwaiterCode.Tag.ToString().ToInt32();
                        paramLedgerCode.Value = "";
                    }
                    cmd.Parameters.Add(paramLoginUserID); cmd.Parameters.Add(paramLocationID);
                    cmd.Parameters.Add(paramCode); cmd.Parameters.Add(paramName);
                    cmd.Parameters.Add(paramDescription); cmd.Parameters.Add(paramStatus);
                    cmd.Parameters.Add(paramEmployeeTypeID); 
                    cmd.Parameters.Add(paramBranchID); cmd.Parameters.Add(paramAddress1);
                    cmd.Parameters.Add(paramAddress2); cmd.Parameters.Add(paramAddress3);
                    cmd.Parameters.Add(paramCity); cmd.Parameters.Add(paramPostalCode);
                    cmd.Parameters.Add(paramTelephone); cmd.Parameters.Add(paramMobile);
                    cmd.Parameters.Add(paramEmail); cmd.Parameters.Add(paramState);
                    cmd.Parameters.Add(paramEmployeeImage);
                    cmd.Parameters.Add(paramisNew);
                    cmd.Parameters.Add(paramid);
                    cmd.Parameters.Add(paramCommissionID);
                    cmd.Parameters.Add(paramLedgerCode);
                    cmd.CommandText = "spRMSInsertUpdateEmployee";
                  
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    _trans.Commit();
                    if (blnNewRecord)
                    {
                        AnimatedMsgBox.Show("New Waiter created!");
                    }
                    else
                    {
                        AnimatedMsgBox.Show("Waiter updated!");
                    }
                    
                    return true;

                }
                catch (Exception ex)
                {
                    _trans.Rollback();
                    AnimatedMsgBox.Show(ex.Message);
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
            
        }
        private string GetSeqNoLedger()
        {
            try
            {
                return Common.getSequenceNo((int)ENMVMTTransactionType.AccountLedger, 0, 0, "");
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
            if (SaveData())
            {
                ClearAll();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (blnNewRecord) { return; }
                if (AnimatedMsgBox.Show("Are you sure to delete waiter ?", "RMS", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
                    {
                        conn.Open();
                        SqlTransaction _trans = conn.BeginTransaction();
                        try
                        {

                            DbHelper.ExecuteNonQuery("DELETE from TB_ADM_EmployeeDTL where FK_EmployeeID=" + txtwaiterCode.Tag.ToString().ToInt32(), _trans);
                            DbHelper.ExecuteNonQuery("delete from TB_ADM_Employee where id=" + txtwaiterCode.Tag.ToString().ToInt32(), _trans);
                            DbHelper.ExecuteNonQuery("delete from TB_ANI_Accountledger where id=" + txtwaiterName.Tag.ToString().ToInt32(), _trans);
                            _trans.Commit();
                            AnimatedMsgBox.Show("Waiter deleted!", "RMS");
                            ClearAll();
                        }
                        catch (Exception ex)
                        {
                            _trans.Rollback();
                            AnimatedMsgBox.Show(ex.Message, "RMS");
                        }
                        finally
                        {
                            conn.Close();
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                AnimatedMsgBox.Show(ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_Employee where FK_MVEmployeeTypeID=686 order by Name";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                int iWaiterID = frm.iSelectedID;
                sql = @"select emp.Code,emp.Name,emp.Description,emp.Status,emp.FK_Account,dtl.Address1,
                dtl.Address2,dtl.Address3,dtl.City,dtl.Email,dtl.Telephone,dtl.Mobile,dtl.State,dtl.PostalCode,dtl.EmployeeImage
                ,emp.FK_CommissionSlabID
                from TB_ADM_Employee emp
                inner join TB_ADM_EmployeeDTL dtl on emp.id=dtl.FK_EmployeeID where emp.id=" + iWaiterID;
                DataTable dtEmployee = new DataTable();
                dtEmployee= DbHelper.FillData(sql);
                if(dtEmployee.Rows.Count>0)
                {
                    txtwaiterCode.Text = dtEmployee.Rows[0]["Code"].ToString();
                    txtwaiterCode.Tag = iWaiterID;
                    txtwaiterName.Text= dtEmployee.Rows[0]["Name"].ToString();
                    txtwaiterName.Tag = dtEmployee.Rows[0]["FK_Account"].ToString().ToInt32();
                    txtDescription.Text= dtEmployee.Rows[0]["Description"].ToString();
                    txtaddress1.Text = dtEmployee.Rows[0]["Address1"].ToString();
                    txtaddress2.Text = dtEmployee.Rows[0]["Address2"].ToString();
                    txtaddress3.Text = dtEmployee.Rows[0]["Address3"].ToString();
                    txtcity.Text = dtEmployee.Rows[0]["City"].ToString();
                    txtemail.Text = dtEmployee.Rows[0]["Email"].ToString();
                    txttelephone.Text = dtEmployee.Rows[0]["Telephone"].ToString();
                    txtmobile.Text = dtEmployee.Rows[0]["Mobile"].ToString();
                    txtstate.Text = dtEmployee.Rows[0]["State"].ToString();
                    txtpostalcode.Text = dtEmployee.Rows[0]["PostalCode"].ToString();
                    chkactive.Checked = dtEmployee.Rows[0]["Status"].ToString() == "1" ? true : false;
                    if (dtEmployee.Rows[0]["EmployeeImage"] != DBNull.Value)
                    {
                        imgwaiterimage.ImageData = (byte[])dtEmployee.Rows[0]["EmployeeImage"];
                    }
                    if(dtEmployee.Rows[0]["FK_CommissionSlabID"]!=DBNull.Value)
                    {
                        txtcommissionSlab.Tag = dtEmployee.Rows[0]["FK_CommissionSlabID"].ToString().ToInt32();
                        txtcommissionSlab.Text = Common.getCommissionNameFromId(txtcommissionSlab.Tag.ToString().ToInt32());
                    }
                    else
                    {
                        txtcommissionSlab.Tag = "";
                        txtcommissionSlab.Text = "";
                    }
                    blnNewRecord = false;
                }
            }
        }

        private void WaiterView_Load(object sender, EventArgs e)
        {
            ClearAll();
        }

        private void txtstate_KeyDown(object sender, KeyEventArgs e)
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

        private void txtemail_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                btnSave_Click(sender, e);
            }
        }

        private void btnFindSlab_Click(object sender, EventArgs e)
        {
            string sql = "select id,Name from TB_ADM_CommissionSlabHDR order by Name asc";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtcommissionSlab.Text = frm.sSelectedName;
                txtcommissionSlab.Tag = frm.iSelectedID;
            }
        }

        private void btnClearSlab_Click(object sender, EventArgs e)
        {
            txtcommissionSlab.Tag = "";
            txtcommissionSlab.Text = "";
        }
    }
}
