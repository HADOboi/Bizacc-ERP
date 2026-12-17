using RMS.Controls;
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
    public partial class TableSplittingView : Form
    {
        #region private Variables
        DataTable dtitems;
        DataColumn DataCol;
        string sVoucherNo, sTockenNo;
        DateTime dtVoucherDate;
        int iNoofSeats=0;
        int ihdrid;
        int iKottype,iwaiterid;
        decimal dcmGrandTotal = 0;
        public List<DataRow> selectedItems { get; set; }
        #endregion
        #region Constructor
        public TableSplittingView(DataTable _dtitems,DateTime _dtvoucherdate,int _iKottype,int _iwaiterid,int _isourcetable,string snumberformat,string sqtyformat)
        {
            InitializeComponent();
            dtitems = _dtitems.Copy();
            DataCol = new DataColumn("Select", Type.GetType("System.Boolean")); DataCol.AllowDBNull = true;
            dtitems.Columns.Add(DataCol);
            BindGrid();
            dtVoucherDate = _dtvoucherdate;
            iKottype = _iKottype;
            iwaiterid = _iwaiterid;
            lblsourcetable.Text = Common.getTableNameFromID(_isourcetable);
            lblsourcetable.Tag = _isourcetable;
            colFreeQty.DefaultCellStyle.Format = sqtyformat;
            colQty.DefaultCellStyle.Format = sqtyformat;
            colRate.DefaultCellStyle.Format = snumberformat;
            colNetAmount.DefaultCellStyle.Format = snumberformat;
            
        }
        #endregion
        #region private methods
        private void BindGrid()
        {
            dgItems.DataSource = null;
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = dtitems;
            dgItems.Refresh();
        }
        #endregion
        #region Make Order for New Table
        public void GetSeqNo(string sVno)
        {
            int iSalesTypeID = Properties.Settings.Default.DefaultSalesType;
            int iDepoID = Properties.Settings.Default.DefaultDepo;

            sVoucherNo  = Common.getSequenceNo((int)ENMVMTTransactionType.RMSKOT, iSalesTypeID, iDepoID, sVno, Common.iCurrentFinancialPeriodID);
            if (sVoucherNo == "")
            {
                sVoucherNo = "SI1";
            }
            string sql = "";
            string sResult = "";
            if (Properties.Settings.Default.ResetTockenNumberDaily)
            {
                sql = @"select max(isnull(TockenNumber," + Properties.Settings.Default.StartingTockenNumber + @"))+1 AS MaxTockenNumber from TB_RMS_KOTHDR
                where convert(date,VoucherDate)='" + dtVoucherDate.ToString("yyyyMMdd") + "'";
                sResult = DbHelper.ExecuteScalar2(sql);
            }
            else
            {
                sql = @"select max(isnull(TockenNumber," + Properties.Settings.Default.StartingTockenNumber + @"))+1 AS MaxTockenNumber from TB_RMS_KOTHDR ";
                sResult = DbHelper.ExecuteScalar2(sql);
            }
            if (sResult != "")
            {
                sTockenNo = sResult;
            }
            else
            {
                sTockenNo = Properties.Settings.Default.StartingTockenNumber;
            }
        }
        private void CalcGrandTotal()
        {
            dcmGrandTotal = dtitems.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled
            && x["Select"].ToString().ToBool()
            )
            .Sum(y => y["NetAmount"].ToString().ToDecimal());
        }
        private bool MakeOrder()
        {
            if (lbldesttable.Tag == null) { AnimatedMsgBox.Show("Destination table must be selected!");return false; }
            if (btnCustomer.Tag == null) { AnimatedMsgBox.Show("Customer must be selected!"); return false; }
            selectedItems= dtitems.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled
                  && x["Select"].ToString().ToBool()
                    ).ToList();
            if(selectedItems.Count<=0) { AnimatedMsgBox.Show("Nothing to transfer!"); return false; }
            if (selectedItems.Count==dtitems.Rows.Count)
            {
                AnimatedMsgBox.Show("Can't transfer complete items!");
                return false;
            }
            GetSeqNo("");
            CalcGrandTotal();
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = "";
                    string sqlFields = "", sqlValues = "";
                    sqlFields = "iVersion,"; sqlValues = "'1',";
                    sqlFields += "cAction,"; sqlValues += "'A',";
                    sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                    sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                    sqlFields += "ContextID,"; sqlValues += "1,";
                    sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                    sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                    sqlFields += "VoucherNo,"; sqlValues += "'" + sVoucherNo + "',";
                    sqlFields += "VoucherDate,"; sqlValues += "'" + dtVoucherDate.ToString("yyyyMMdd HH:mm:ss") + "',";
                    sqlFields += "FK_DepoBranchID,"; sqlValues += +Properties.Settings.Default.DefaultDepo + ",";
                    sqlFields += "FK_CashAccountID,"; sqlValues += +btnCustomer.Tag.ToString().ToInt32() + ",";
                    sqlFields += "FK_SalesAccountID,"; sqlValues += +Properties.Settings.Default.DefaultSalesAccount + ",";
                    sqlFields += "FK_CurrencyHDRID,"; sqlValues += +Common.iCurrencyID + ",";
                    sqlFields += "ExRate,"; sqlValues += "1,";
                    sqlFields += "PartyName,"; sqlValues += "'',";
                    sqlFields += "Remarks,"; sqlValues += "'',";
                    sqlFields += "FK_SalesType,"; sqlValues += +Properties.Settings.Default.DefaultSalesType + ",";
                    sqlFields += "FK_MVKOTType,"; sqlValues += +iKottype + ",";
                    sqlFields += "AddnlDiscountPerc,"; sqlValues += "0,";
                    sqlFields += "AddnlDiscount,"; sqlValues += "0,";
                    sqlFields += "GrandTotal,"; sqlValues += +dcmGrandTotal + ",";
                    sqlFields += "AddnlRoundoff,"; sqlValues += "0,";
                    sqlFields += "Cancelled,"; sqlValues += "0,";
                    sqlFields += "FK_WaiterID,"; sqlValues += iwaiterid + ",";
                    sqlFields += "MobileNumber,"; sqlValues += "'',";
                    sqlFields += "CardNumber,"; sqlValues += "'',";
                    sqlFields += "CashReceivedAmount,"; sqlValues += "0,";
                    sqlFields += "FK_SessionID,"; sqlValues += Common.iSessionID + ",";
                    sqlFields += "PartyBalance,"; sqlValues += "0,";
                    sqlFields += "FinancialPeriodID,"; sqlValues += Common.iCurrentFinancialPeriodID + ",";
                    sqlFields += "Note1,"; sqlValues += "'',";
                    sqlFields += "Note2,"; sqlValues += "'',";
                    sqlFields += "Note3,"; sqlValues += "'',";
                    sqlFields += "Note4,"; sqlValues += "'',";
                    sqlFields += "Note5,"; sqlValues += "'',";
                    sqlFields += "TockenNumber,"; sqlValues += "'" + sTockenNo + "',";
                    sqlFields += "BilledStatus,"; sqlValues += "0,";
                    sqlFields += "isHolded,"; sqlValues += "0,";
                    if (lbldesttable.Tag.ToString().Trim() != "")
                    {
                        sqlFields += "FK_TableID,"; sqlValues += lbldesttable.Tag.ToString() + ",";

                    }
                    sqlFields += "DeliveryCustomerName,"; sqlValues += "'',";
                    sqlFields += "DeliveryMobileNumber,"; sqlValues += "'',";
                    sqlFields += "DeliveryAddress,"; sqlValues += "'',";
                    sqlFields += "DeliveryLocation,"; sqlValues += "'',";
                    sqlFields += "ServiceCharge,"; sqlValues += "0,";
                    sqlFields += "ServiceChargePercentage,"; sqlValues += "0,";

                    sqlFields += "PackingCharge,"; sqlValues += "0,";
                    sqlFields += "PackingChargePercentage,"; sqlValues += "0,";

                    sqlFields += "DeliveryCharge,"; sqlValues += "0,";
                    sqlFields += "DeliveryChargePercentage,"; sqlValues += "0,";

                    sqlFields += "VehicleName,"; sqlValues += "'',";
                    sqlFields += "VehicleNo,"; sqlValues += "'',";
                    sqlFields += "VehicleMobileNo,"; sqlValues += "'',";

                    sqlFields += "NoofSeats"; sqlValues += iNoofSeats + "";
                    sql = "insert into TB_RMS_KOTHDR (" + sqlFields + ") values(" + sqlValues + ")";
                    SqlCommand cmd = new SqlCommand(sql, conn);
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
                        ihdrid = objResult.ToString().ToInt32();
                    }

                    sql = "delete from TB_RMS_KOTDTL WHERE FK_RMSKOTHDRID=" + ihdrid;
                    cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    List<DataRow> selectedRows = dtitems.AsEnumerable().Where(x =>
                    x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled
                  &&
                    x["Select"].ToString().ToBool()).ToList();
                    int islno = 1;
                    foreach (DataRow drow in selectedRows)
                    {
                        if (drow["FK_ProductID"] != DBNull.Value)
                        {
                            if (drow.RowState == DataRowState.Unchanged || drow.RowState == DataRowState.Added || drow.RowState == DataRowState.Modified)
                            {
                                if (drow["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                                { continue; }
                                sqlFields = "ModifiedDate,"; sqlValues = "getdate(),";
                                sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                                sqlFields += "SlNo,"; sqlValues += + islno + ",";
                                sqlFields += "FK_RMSKOTHDRID,"; sqlValues += +ihdrid + ",";
                                sqlFields += "FK_ProductID,"; sqlValues += +drow["FK_ProductID"].ToString().ToInt32() + ",";
                                if (drow["FK_UnitID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_UnitID,"; sqlValues += +drow["FK_UnitID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_RateID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_RateID,"; sqlValues += +drow["FK_RateID"].ToString().ToInt32() + ",";
                                }
                                sqlFields += "Rate,"; sqlValues += +drow["Rate"].ToDecimal() + ",";
                                sqlFields += "Qty,"; sqlValues += +drow["Qty"].ToDecimal() + ",";
                                sqlFields += "FreeQty,"; sqlValues += +drow["FreeQty"].ToDecimal() + ",";
                                sqlFields += "Amount,"; sqlValues += +drow["Amount"].ToDecimal() + ",";
                                sqlFields += "SlabDiscountPerc,"; sqlValues += +drow["SlabDiscountPerc"].ToDecimal() + ",";
                                sqlFields += "SlabDiscount,"; sqlValues += +drow["SlabDiscount"].ToDecimal() + ",";
                                sqlFields += "SpcialDiscount,"; sqlValues += +drow["SpcialDiscount"].ToDecimal() + ",";
                                sqlFields += "AddnlDiscount,"; sqlValues += +drow["AddnlDiscount"].ToDecimal() + ",";
                                sqlFields += "TaxableAmount,"; sqlValues += +drow["TaxableAmount"].ToDecimal() + ",";
                                sqlFields += "CGSTPerc,"; sqlValues += +drow["CGSTPerc"].ToDecimal() + ",";
                                sqlFields += "CGSTAmount,"; sqlValues += +drow["CGSTAmount"].ToDecimal() + ",";
                                sqlFields += "SGSTPerc,"; sqlValues += +drow["SGSTPerc"].ToDecimal() + ",";
                                sqlFields += "SGSTAmount,"; sqlValues += +drow["SGSTAmount"].ToDecimal() + ",";
                                sqlFields += "IGSTPerc,"; sqlValues += +drow["IGSTPerc"].ToDecimal() + ",";
                                sqlFields += "IGSTAmount,"; sqlValues += +drow["IGSTAmount"].ToDecimal() + ",";
                                sqlFields += "VATPerc,"; sqlValues += +drow["VATPerc"].ToDecimal() + ",";
                                sqlFields += "VATAmount,"; sqlValues += +drow["VATAmount"].ToDecimal() + ",";

                                sqlFields += "Tax1Perc,"; sqlValues += +drow["Tax1Perc"].ToDecimal() + ",";
                                sqlFields += "Tax1Amount,"; sqlValues += +drow["Tax1Amount"].ToDecimal() + ",";

                                sqlFields += "Tax2Perc,"; sqlValues += +drow["Tax2Perc"].ToDecimal() + ",";
                                sqlFields += "Tax2Amount,"; sqlValues += +drow["Tax2Amount"].ToDecimal() + ",";

                                sqlFields += "Tax3Perc,"; sqlValues += +drow["Tax3Perc"].ToDecimal() + ",";
                                sqlFields += "Tax3Amount,"; sqlValues += +drow["Tax3Amount"].ToDecimal() + ",";


                                sqlFields += "InclusiveRate,"; sqlValues += +drow["InclusiveRate"].ToDecimal() + ",";
                                sqlFields += "NetAmount,"; sqlValues += +drow["NetAmount"].ToDecimal() + ",";
                                sqlFields += "DiscountPerc,"; sqlValues += +drow["DiscountPerc"].ToDecimal() + ",";
                                sqlFields += "AddnlDiscPerc,"; sqlValues += +drow["AddnlDiscPerc"].ToDecimal() + ",";
                                if (drow["FK_DiscountSlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_DiscountSlabID,"; sqlValues += +drow["FK_DiscountSlabID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_GSTSlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_GSTSlabID,"; sqlValues += +drow["FK_GSTSlabID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_Tax1SlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_Tax1SlabID,"; sqlValues += +drow["FK_Tax1SlabID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_Tax2SlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_Tax2SlabID,"; sqlValues += +drow["FK_Tax2SlabID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_Tax3SlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_Tax3SlabID,"; sqlValues += +drow["FK_Tax3SlabID"].ToString().ToInt32() + ",";
                                }
                                if (drow["FK_VatSlabID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_VatSlabID,"; sqlValues += +drow["FK_VatSlabID"].ToString().ToInt32() + ",";
                                }
                                sqlFields += "OrderStatus,"; sqlValues += +drow["OrderStatus"].ToString().ToInt32() + ",";
                                sqlFields += "Modifiers,"; sqlValues += "'" + drow["Modifiers"].ToString() + "',";
                                sqlFields += "KitchenNote,"; sqlValues += "'" + drow["KitchenNote"].ToString() + "',";

                                sqlFields += "CancelReason"; sqlValues += "'" + drow["CancelReason"].ToString() + "'";
                                sql = "insert into TB_RMS_KOTDTL (" + sqlFields + ") values(" + sqlValues + ")";
                                cmd = new SqlCommand(sql, conn);
                                cmd.CommandType = CommandType.Text;
                                cmd.CommandTimeout = 0;
                                cmd.Transaction = _trans;
                                cmd.ExecuteNonQuery();
                                islno = islno + 1;
                            }
                        }
                    }
                    _trans.Commit();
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
        #region Events
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            string sql = @"select al.id,al.LedgerName as Name from TB_ANI_AccountLedger al
            where  al.Status = 1 and al.FK_AccountGroupID=" + (int)ENAccountGroups.CashinHand + @"
            union all
            select al.id,al.LedgerName as Name from TB_ANI_AccountLedger al
            inner join TB_ADM_Party p on p.FK_Account=al.id
            where al.Status = 1
            union all
            select al.id,al.LedgerName as Name from TB_ANI_AccountLedger al
            inner join TB_HTL_Guests p on p.FK_AccountID=al.id
            where al.Status = 1
            order by Name asc";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            CommonSearchView frm = new CommonSearchView("", "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                btnCustomer.Text = frm.sSelectedName;
                btnCustomer.Tag = frm.iSelectedID;
                
            }
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            TableSelectionView frm = new TableSelectionView(ihdrid);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (lblsourcetable.Tag.ToString().ToInt32() == frm.SelectedTableID)
                {
                    AnimatedMsgBox.Show("Source and destination table can't be same!");
                    return;
                }
                lbldesttable.Tag = frm.SelectedTableID;
                lbldesttable.Text = frm.SelectedTableName;
                iNoofSeats = frm.iNoofChairs.ToString().ToInt32();
            }
        }

        private void btnCloseAdnlDisc_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {


            this.Cursor = Cursors.WaitCursor;
            if(MakeOrder())
            {
                this.Cursor = Cursors.Default;
                this.DialogResult = DialogResult.OK;
            }
            this.Cursor = Cursors.Default;
        }
        #endregion
    }
}
