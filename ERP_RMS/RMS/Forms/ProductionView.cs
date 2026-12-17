using RMS.Controls;
using RMS.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RMS
{
    public partial class ProductionView : Form
    {
        DataTable dtItems;
        bool blnNewRecord = false;
        int iBundlehdrid;
        RateHelper _rateHelper;
        string sNumberFormat;
        string sQtyFormat;
        public ProductionView()
        {
            InitializeComponent();
            _rateHelper = new RateHelper();
            sNumberFormat = "N" + Common.iNoofDecimals.ToString();
            sQtyFormat = "N" + Common.iNoofDecimalsQty.ToString();
            txtcost.Format = sNumberFormat;
            txtrate.Format = sNumberFormat;
            txtqty.Format = sQtyFormat;
            lblGrandAmount.Format = sNumberFormat;
            lbltotqty.Format = sQtyFormat;
            colRate.DefaultCellStyle.Format = sNumberFormat;
            colQty.DefaultCellStyle.Format = sQtyFormat;
            colNetAmount.DefaultCellStyle.Format = sNumberFormat;
            
        }
        #region Private Methods
        private void initItems()
        {
            dtItems = new DataTable();
            string sql = @"select  p.Code,dtl.SlNo, p.Name AS ProductName, dtl.id,dtl.FK_ProductID,dtl.FK_UnitID,dtl.Rate,dtl.Qty,dtl.Amount,isnull(pu.Name,'') as Unit from TB_ANI_BundlingDTL dtl
                inner join TB_ADM_Product p on dtl.FK_ProductID=p.id 
                left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id and pu.id=dtl.FK_UnitID
                where 1=2
                ";
            dtItems = DbHelper.FillData(sql);
            BindGrid();
        }
        private void ClearAll()
        {
            initItems();
            btnMainProduct.Tag = null;
            btnMainProduct.Text = "Select main product";
            txtrate.Value = 0;
            txtcost.Value = 0;
            txtqty.Value = 1;
            btnUnit.Text = "Select Unit";
            btnUnit.Tag = null;
            lblGrandAmount.Value = 0;
            lbltotqty.Value = 0;
            dtvdate.Value = DateTime.Now;
            blnNewRecord = true;
            GetSeqNo("");

        }
        private void BindGrid()
        {
            dgItems.DataSource = null;
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = dtItems;
            dgItems.Refresh();
        }
        private void SelectMainProduct(int iProductID)
        {
            int iprdID = iProductID;
            int iUnitID = 0;
            DataTable dtprd = new DataTable();
            string sql = @"select p.Code,p.Name,pu.id as UnitID,pu.Name,pu.CF
             from TB_ADM_Product p
            inner
             join TB_ADM_ProductVRL vrl on vrl.FK_ProductID = p.id
            left
             join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id and pu.id = vrl.FK_DefaultSalesUnit 
               where MenuItem=1 and p.id=" + iprdID + @" ";

            dtprd = DbHelper.FillData(sql);
            if (dtprd.Rows.Count <= 0) { return; }
            btnMainProduct.Text = dtprd.Rows[0]["Name"].ToString();
            btnMainProduct.Tag = iprdID;
            txtqty.Text = "1";
            if (dtprd.Rows[0]["UnitID"].ToString().ToInt32() != 0)
            {
                iUnitID = dtprd.Rows[0]["UnitID"].ToString().ToInt32();
                btnUnit.Tag = iUnitID;
                btnUnit.Text = Common.getUnitNameFromID(iUnitID, iprdID);
            }
            ApplyMainRate(iprdID, iUnitID);
            int iUnitCount = 0;
            sql = "select count(id) from TB_ADM_ProductUnits where FK_ProductID=" + iprdID;
            iUnitCount = DbHelper.ExecuteScalar2(sql).ToInt32();
            if (iUnitCount > 1)
            {
                SelectUnitView frmUnit = new SelectUnitView(iprdID);
                if(frmUnit.ShowDialog()==DialogResult.OK)
                {
                    iUnitID = frmUnit.iSelectedUnitID;
                    btnUnit.Tag = iUnitID;
                    btnUnit.Text = Common.getUnitNameFromID(iUnitID, iprdID);
                    ApplyMainRate(iprdID, iUnitID);
                }
            }
          


        }
        private void AddProducts(int iProductID)
        {
            int iprdID = iProductID;
            DataTable dtprd = new DataTable();
            string sql = @"select p.Code,p.Name,pu.id as UnitID,isnull(pu.Name,'') as Unit,pu.CF
             from TB_ADM_Product p
            inner
             join TB_ADM_ProductVRL vrl on vrl.FK_ProductID = p.id
            left
             join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id and pu.id = vrl.FK_DefaultSalesUnit 
               where MenuItem=1 and p.id=" + iprdID + @" ";

            dtprd = DbHelper.FillData(sql);
            if (dtprd.Rows.Count <= 0) { return; }
            DataRow _newRow = dtItems.NewRow();
            _newRow["SlNo"] = dtItems.Rows.Count + 1;
            _newRow["FK_ProductID"] = iprdID;
            if (dtprd.Rows[0]["UnitID"].ToString().ToInt32() != 0)
            {
                _newRow["FK_UnitID"] = dtprd.Rows[0]["UnitID"].ToString().ToInt32();
                _newRow["Unit"] =Common.getUnitNameFromID( dtprd.Rows[0]["UnitID"].ToString().ToInt32(), iprdID);
            }
            _newRow["Code"] = dtprd.Rows[0]["Code"].ToString();
            _newRow["ProductName"] = dtprd.Rows[0]["Name"].ToString();
            _newRow["Qty"] = 1;
            ApplyRate(_newRow);
            int iUnitCount = 0;
            sql = "select count(id) from TB_ADM_ProductUnits where FK_ProductID=" + iprdID;
            iUnitCount = DbHelper.ExecuteScalar2(sql).ToInt32();
            if (iUnitCount > 1)
            {
                SelectUnitView frmUnit = new SelectUnitView(iprdID);
                if (frmUnit.ShowDialog() == DialogResult.OK)
                {
                   int iUnitID = frmUnit.iSelectedUnitID;
                    _newRow["FK_UnitID"] = iUnitID;
                    _newRow["Unit"] = Common.getUnitNameFromID(iUnitID, iprdID);
                    ApplyRate(_newRow);
                }
            }
            _newRow["Amount"] = _newRow["Qty"].ToDecimal() * _newRow["Rate"].ToDecimal();
            dtItems.Rows.Add(_newRow);
            CalcCost();
            CalcGrand();
            SelectLastRow();
            dgItems.Refresh();
        }
        private void CalcCost()
        {
            decimal dcmTotalAmount= dtItems.AsEnumerable().Sum(x => x["Amount"].ToString().ToDecimal());
            if(txtqty.Value==0)
            {
                txtcost.Value = 0;
            }
            else
            {
                txtcost.Value = dcmTotalAmount / txtqty.Value;
            }

        }
        private void CalcGrand()
        {
            lbltotqty.Value = dtItems.AsEnumerable().Sum(x => x["Qty"].ToString().ToDecimal());
            lblGrandAmount.Value = dtItems.AsEnumerable().Sum(x => x["Amount"].ToString().ToDecimal());
        }
        private void SelectLastRow()
        {
            try
            {
                if (dgItems.Rows.Count <= 0) { return; }
                dgItems.ClearSelection();
                int nRowIndex = dgItems.Rows.Count - 1;
                int nColumnIndex = colQty.Index;
                dgItems.Rows[nRowIndex].Selected = true;
                dgItems.Rows[nRowIndex].Cells[nColumnIndex].Selected = true;
                dgItems.CurrentCell = dgItems.Rows[nRowIndex].Cells[nColumnIndex];
                //In case if you want to scroll down as well.
                dgItems.FirstDisplayedScrollingRowIndex = nRowIndex;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void ApplyRate(DataRow drow)
        {
            int iUnitID = drow["FK_UnitID"].ToString().ToInt32();
            int iProductID= drow["FK_ProductID"].ToString().ToInt32();
            string sql = @"  select PurchaseRate,SalesRate,MRPRate,MinimumSalesRate from TB_ADM_ProductRates
            where FK_ProductID = " + iProductID;
            if (iUnitID != 0)
            {
                sql = sql + @" and FK_UnitID=" + iUnitID;
            }
            else
            {
                sql = sql + @" and FK_UnitID is null ";
            }
            sql = sql + @" and isDefault = 1 ";
            DataTable dtRates = new DataTable();
            dtRates = DbHelper.FillData(sql);
            if (dtRates.Rows.Count > 0)
            {
                drow["Rate"] = dtRates.Rows[0]["SalesRate"].ToString().ToDecimal();
            }
            else
            {
                drow["Rate"] = 0;
            }

        }
        private void ApplyMainRate(int iProductID,int iUnitID)
        {
           string sql = @"  select PurchaseRate,SalesRate,MRPRate,MinimumSalesRate from TB_ADM_ProductRates
            where FK_ProductID = " + iProductID;
            if (iUnitID != 0)
            {
                sql = sql + @" and FK_UnitID=" + iUnitID;
            }
            else
            {
                sql = sql + @" and FK_UnitID is null ";
            }
            sql = sql + @" and FK_RateID is null ";
            sql = sql + @" and FK_BatchID is null ";
            sql = sql + @" and isDefault = 1 ";
            DataTable dtRates = new DataTable();
            dtRates = DbHelper.FillData(sql);
            if (dtRates.Rows.Count > 0)
            {
                txtrate.Value = dtRates.Rows[0]["SalesRate"].ToString().ToDecimal();
            }
            else
            {
                txtrate.Value = 0;
            }

        }
        public void GetSeqNo(string sVno)
        {
            int iPurchaseTypeID = 0;
            int iDepoID = Properties.Settings.Default.DefaultDepo;
            txtVoucherNo.Text = Common.getSequenceNo((int)ENMVMTTransactionType.Bundling, iPurchaseTypeID, iDepoID, sVno, Common.iCurrentFinancialPeriodID);
            if (txtVoucherNo.Text == "")
            {
                txtVoucherNo.Text = "BND1";
            }
        }
        private void ReloadData(int id)
        {
            iBundlehdrid = id;
            string sql = @"select hdr.VoucherNo,hdr.VoucherDate
            ,p.Code as ProductCode
            ,p.Name as ProductName
            ,isnull(pu.Name,'') as Unit
            ,hdr.Rate
            ,hdr.Qty
            ,hdr.Amount
            ,hdr.FK_ProductID
            ,hdr.FK_UnitID
             from TB_ANI_BundlingHDR hdr
            inner join TB_ADM_Product p on hdr.FK_ProductID=p.id
            left join TB_ADM_ProductUnits pu on hdr.FK_UnitID=pu.id and pu.FK_ProductID=p.id 
            where hdr.id=" + iBundlehdrid;
            DataTable dtHdr = new DataTable();
            dtHdr = DbHelper.FillData(sql);
            if(dtHdr.Rows.Count>0)
            {
                txtVoucherNo.Text = dtHdr.Rows[0]["VoucherNo"].ToString();
                txtVoucherNo.Tag = iBundlehdrid;
                btnMainProduct.Text = dtHdr.Rows[0]["ProductName"].ToString();
                btnMainProduct.Tag = dtHdr.Rows[0]["FK_ProductID"].ToString().ToInt32();
                if(dtHdr.Rows[0]["FK_UnitID"]!=DBNull.Value)
                {
                    btnUnit.Tag = dtHdr.Rows[0]["FK_UnitID"].ToString().ToInt32();
                    btnUnit.Text = Common.getUnitNameFromID(dtHdr.Rows[0]["FK_UnitID"].ToString().ToInt32(), btnMainProduct.Tag.ToString().ToInt32());
                }
                txtrate.Value = dtHdr.Rows[0]["Rate"].ToString().ToDecimal();
                txtqty.Value = dtHdr.Rows[0]["Qty"].ToString().ToDecimal();
                dtvdate.Value = dtHdr.Rows[0]["VoucherDate"].ToString().ToDateTime();
            }

            dtItems = new DataTable();
             sql = @"select  p.Code,dtl.SlNo, p.Name AS ProductName, dtl.id,dtl.FK_ProductID,dtl.FK_UnitID,dtl.Rate,dtl.Qty,dtl.Amount,isnull(pu.Name,'') as Unit from TB_ANI_BundlingDTL dtl
                inner join TB_ADM_Product p on dtl.FK_ProductID=p.id 
                left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id and pu.id=dtl.FK_UnitID
                where dtl.FK_BundlingHDRID=" + iBundlehdrid;
                
            dtItems = DbHelper.FillData(sql);
            BindGrid();
            blnNewRecord = false;

        }
        private bool SaveBundling()
        {
            if (btnMainProduct.Tag == null) { AnimatedMsgBox.Show("Main product must be selected!");return false; }
            if(txtqty.Value<=0) { AnimatedMsgBox.Show("Invalid Qty!");return false; }
            if (txtrate.Value <= 0) { AnimatedMsgBox.Show("Invalid Rate!"); return false; }
            if (dtItems.Rows.Count <= 0) { AnimatedMsgBox.Show("Atleast one row must be entered in grid!"); return false; }

            SqlCommand cmd;
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = "";
                    string sqlFields = "", sqlValues = "";
                    if (blnNewRecord)
                    {
                        sqlFields = "iVersion,"; sqlValues = "'1',";
                        sqlFields += "cAction,"; sqlValues += "'A',";
                        sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                        sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                        sqlFields += "ContextID,"; sqlValues += "1,";
                        sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                        sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                        sqlFields += "VoucherNo,"; sqlValues += "'" + txtVoucherNo.Text + "',";
                        sqlFields += "VoucherDate,"; sqlValues += "'" + dtvdate.Value.ToString("yyyyMMdd HH:mm:ss") + "',";
                        sqlFields += "FK_DepoBranchID,"; sqlValues += +Properties.Settings.Default.DefaultDepo + ",";
                        sqlFields += "Remarks,"; sqlValues += "'',";
                        sqlFields += "UnBundling,"; sqlValues += "0,";
                        sqlFields += "FK_ProductID,"; sqlValues += + btnMainProduct.Tag.ToString().ToInt32() + ",";
                        if (btnUnit.Tag != null)
                        {
                            sqlFields += "FK_UnitID,"; sqlValues += +btnUnit.Tag.ToString().ToInt32() + ",";
                        }
                        sqlFields += "Rate,"; sqlValues += + txtrate.Value + ",";
                        sqlFields += "Qty,"; sqlValues += + txtqty.Value + ",";
                        sqlFields += "Amount,"; sqlValues += + (txtrate.Value * txtqty.Value) + ",";
                        sqlFields += "Cost,"; sqlValues += + txtcost.Value + ",";
                        sqlFields += "Sanctioned,"; sqlValues +=  "1,";
                        sqlFields += "GrandTotal,"; sqlValues += + lblGrandAmount.Value + ",";
                        sqlFields += "FinancialPeriodID"; sqlValues += + Common.iCurrentFinancialPeriodID + "";
                        sql = "insert into TB_ANI_BundlingHDR (" + sqlFields + ") values(" + sqlValues + ")";
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        sql = " select SCOPE_IDENTITY()";
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        object objResult = cmd.ExecuteScalar();
                        if (objResult != null)
                        {
                            iBundlehdrid = objResult.ToString().ToInt32();
                        }


                    }
                    else
                    {
                        iBundlehdrid = txtVoucherNo.Tag.ToString().ToInt32();

                        sqlFields = "set iVersion=iVersion+1"; sqlFields += ",ModifiedDate=getdate()";
                        sqlFields += ",LoginUserID=" + Common.iCurrentUserID; sqlFields += ",VoucherNo='" + txtVoucherNo.Text + "'";
                        sqlFields += ",VoucherDate='" + dtvdate.Value.ToString("yyyyMMdd HH:mm:ss") + "'";
                        sqlFields += ",FK_DepoBranchID=" + Properties.Settings.Default.DefaultDepo;
                        sqlFields += ",Remarks='' ";
                        sqlFields += ",UnBundling=0";
                        sqlFields += ",FK_ProductID=" + btnMainProduct.Tag.ToString().ToInt32() ;
                        if (btnUnit.Tag != null)
                        {
                            sqlFields += ",FK_UnitID=" + btnUnit.Tag.ToString().ToInt32();
                        }
                        sqlFields += ",Rate=" + txtrate.Value;
                        sqlFields += ",Qty=" + txtqty.Value;
                        sqlFields += ",Amount=" + (txtrate.Value * txtqty.Value);
                        sqlFields += ",Cost=" + txtcost.Value;
                        sqlFields += ",Sanctioned=1";
                        sqlFields += ",GrandTotal=" + lblGrandAmount.Value;
                        sqlFields += ",FinancialPeriodID=" + Common.iCurrentFinancialPeriodID;
                        sql = "update TB_ANI_BundlingHDR " + sqlFields + " where id=" + iBundlehdrid;
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                    sql = "delete from TB_ANI_BundlingDTL WHERE FK_BundlingHDRID=" + iBundlehdrid;
                    cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    int i = 1;
                    foreach (DataRow drow in dtItems.Rows)
                    {
                        if (drow["FK_ProductID"] != DBNull.Value)
                        {
                            if (drow.RowState == DataRowState.Unchanged || drow.RowState == DataRowState.Added || drow.RowState == DataRowState.Modified)
                            {
                                sqlFields = "iVersion,"; sqlValues = "'1',";
                                sqlFields += "cAction,"; sqlValues += "'A',";
                                sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                                sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                                sqlFields += "ContextID,"; sqlValues += "1,";
                                sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                                sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                                sqlFields += "FK_ProductID,"; sqlValues += + drow["FK_ProductID"].ToString().ToInt32() + ",";
                                if (drow["FK_UnitID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_UnitID,"; sqlValues += +drow["FK_UnitID"].ToString().ToInt32() + ",";
                                }
                                sqlFields += "SlNo,"; sqlValues += + i + ",";
                                sqlFields += "FK_BundlingHDRID,"; sqlValues += + iBundlehdrid + ",";
                                sqlFields += "Rate,"; sqlValues += + drow["Rate"].ToDecimal() + ",";
                                sqlFields += "Qty,"; sqlValues += + drow["Qty"].ToDecimal() + ",";
                                sqlFields += "Amount"; sqlValues += +drow["Amount"].ToDecimal() + "";
                                
                                sql = "insert into TB_ANI_BundlingDTL(" + sqlFields + ") values(" + sqlValues + ")";

                                cmd = new SqlCommand(sql, conn);
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandTimeout = 0;
                                cmd.Transaction = _trans;
                                cmd.ExecuteNonQuery();

                                i++;
                            }
                        }
                    }
                    #region Updating SalesRate and Cost
                    if (chkupdatesalesrate.Checked)
                    {
                        sql = @"update TB_ADM_ProductRates set SalesRate=" + txtrate.Value + @" where FK_ProductID=" + btnMainProduct.Tag.ToString().ToInt32();
                        if (btnUnit.Tag != null)
                        {
                            sql = sql + "  AND FK_UnitID=" + btnUnit.Tag.ToString().ToInt32();
                        }
                        else
                        {
                            sql = sql + "  AND FK_UnitID is null ";
                        }
                        sql = sql + "   and FK_BatchID is null and FK_RateID is null and isDefault = 1 ";
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandTimeout = 0;
                        cmd.Transaction = _trans;
                        cmd.ExecuteNonQuery();
                    }
                    if(chkupdatecost.Checked)
                    {
                        sql = @"update TB_ADM_ProductRates set PurchaseRate=" + txtcost.Value + @" where FK_ProductID=" + btnMainProduct.Tag.ToString().ToInt32();
                        if (btnUnit.Tag != null)
                        {
                            sql = sql + "  AND FK_UnitID=" + btnUnit.Tag.ToString().ToInt32();
                        }
                        else
                        {
                            sql = sql + "  AND FK_UnitID is null ";
                        }
                        sql = sql + "   and FK_BatchID is null and FK_RateID is null and isDefault = 1 ";
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.CommandTimeout = 0;
                        cmd.Transaction = _trans;
                        cmd.ExecuteNonQuery();
                    }
                    #endregion
                    _trans.Commit();
                    AnimatedMsgBox.Show("Production Saved!");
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
        #endregion
        private void btnMainProduct_Click(object sender, EventArgs e)
        {
            ItemSearchPOSView frm = new ItemSearchPOSView("", sNumberFormat, sQtyFormat, Properties.Settings.Default.DefaultSalesType);
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                SelectMainProduct(frm.selectedProductID);
            }
        }
        private void btnUnit_Click(object sender, EventArgs e)
        {
            if (btnMainProduct.Tag == null) { AnimatedMsgBox.Show("Main product must be selected!");return; }
            int iprdID = btnMainProduct.Tag.ToString().ToInt32();
            SelectUnitView frmUnit = new SelectUnitView(iprdID);
            if (frmUnit.ShowDialog() == DialogResult.OK)
            {
               int iUnitID = frmUnit.iSelectedUnitID;
                btnUnit.Tag = iUnitID;
                btnUnit.Text = Common.getUnitNameFromID(iUnitID, iprdID);
                ApplyMainRate(iprdID, iUnitID);
            }
        }

        private void picAddQty_Click(object sender, EventArgs e)
        {
            txtqty.Value = txtqty.Value + 1;
            CalcCost();

        }

        private void picSubQty_Click(object sender, EventArgs e)
        {
            if (txtqty.Value <= 1) { return; }
            txtqty.Value = txtqty.Value - 1;
            CalcCost();
        }

        private void btnAddRecepe_Click(object sender, EventArgs e)
        {
            ItemSearchPOSView frm = new ItemSearchPOSView("", sNumberFormat, sQtyFormat, Properties.Settings.Default.DefaultSalesType);
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                AddProducts(frm.selectedProductID);
            }
        }

        private void ProductionView_Load(object sender, EventArgs e)
        {
            ClearAll();
            chkupdatecost.Checked = Properties.Settings.Default.updateproductioncost;
            chkupdatesalesrate.Checked = Properties.Settings.Default.updateproductionrate;
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                dv.Row["Qty"] = dv.Row["Qty"].ToDecimal() + 1;
                dv.Row["Amount"] = dv.Row["Qty"].ToDecimal() * dv.Row["Rate"].ToDecimal();
                CalcCost();
                CalcGrand();
                dgItems.Refresh();
            }
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { return; }
            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                if (dv.Row["Qty"].ToDecimal() > 1)
                {
                    dv.Row["Qty"] = dv.Row["Qty"].ToDecimal() - 1;
                    dv.Row["Amount"] = dv.Row["Qty"].ToDecimal() * dv.Row["Rate"].ToDecimal();
                    CalcCost();
                    CalcGrand();
                    dgItems.Refresh();
                }
            }
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { return; }
            dgItems.Rows.Remove(dgItems.CurrentRow);
            CalcCost();
            CalcGrand();
            dgItems.Refresh();
        }

        private void txtqty_TextChanged(object sender, EventArgs e)
        {
            CalcCost();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearAll();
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
            if(SaveBundling())
            {
                ClearAll();
            }
        }

        private void ProductionView_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.updateproductioncost = chkupdatecost.Checked;
            Properties.Settings.Default.updateproductionrate = chkupdatesalesrate.Checked;
            Properties.Settings.Default.Save();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (blnNewRecord) { return; }
            if (AnimatedMsgBox.Show("Are you sure to delete production ?", "", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.No)
            {
                return;
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                   string sql = "delete from TB_ANI_BundlingDTL WHERE FK_BundlingHDRID=" + iBundlehdrid;
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();

                    sql = "delete from TB_ANI_BundlingHDR WHERE id=" + iBundlehdrid;
                    cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    _trans.Commit();
                    ClearAll();

                }
                catch(Exception ex)
                {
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
            SearchProductionView frm = new SearchProductionView(sNumberFormat,sQtyFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ReloadData(frm.SelectedID);
            }
        }
    }
}
