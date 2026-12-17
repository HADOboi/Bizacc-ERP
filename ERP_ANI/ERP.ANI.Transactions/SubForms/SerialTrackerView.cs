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
using System.Data.Linq.SqlClient;
using System.Data.Objects.SqlClient;
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    public partial class SerialTrackerView : FormBase
    {
        DataTable dtSerial;
        atACCContextEntities db;
        public SerialTrackerView()
        {
            InitializeComponent();
            db = atContext.CreateContext();
        }
        private void ShowData()
        {
            if (txtserialNumber.Text.Trim() == string.Empty) 
            {
                errPrvdr.SetError(txtserialNumber, "Serial Number must be entered!");
                txtserialNumber.Focus();
                return; 
            }
            dtSerial = new DataTable();
            string sql = @" select ser.FK_TransactionID,ser.FK_TransactionTypeID, trType.Name as Trans,ser.VoucherNo,ser.VoucherDate,depo.Name as Depo,p.Code as ProductCode,p.Name as ProductName,
              isnull(pbatch.BatchName,'') as Batch,ser.SerialNo1,ser.SerialNo2 
              ,isnull(case Input when 1 then 'In' when -1 then 'Out' end ,'N/A') as inout  from TB_ANI_SerialTracking ser
              inner join TB_ADM_MasterValue trType on ser.FK_TransactionTypeID=trType.id
              inner join TB_ADM_Branch depo on ser.FK_DepoID=depo.id and depo.FK_BranchType=295
              inner join TB_ADM_Product p on ser.FK_ProductID=p.id
              left join TB_ADM_ProductBatch pbatch on pbatch.FK_ProductID=p.id and pbatch.id=ser.FK_BatchID ";
              sql+=@" where (ser.SerialNo1='" + txtserialNumber.Text + "' or ser.SerialNo2='" + txtserialNumber.Text + @"' )
              order by ser.VoucherDate asc";
            SqlHelper _sqlhelper = new SqlHelper();
            using(SqlConnection conn=new SqlConnection(_sqlhelper.getConnectionString()))
            {
                conn.Open();
                try
                {
                    SqlDataAdapter dad = new SqlDataAdapter(sql, conn);
                    dad.Fill(dtSerial);
                    fnBindGrid();
                }
                catch(Exception ex)
                {
                    atMessageBox.Show(ex);
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void suggestserialnumber()
        {
            var SerialNo1 = db.SerialTrackings.Where(x => x.SerialNo1 != null).ToList();
            var SerialNo2 = db.SerialTrackings.Where(x => x.SerialNo2 != null).ToList();
            var SerialNos = SerialNo1.Select(x => new { SerialNo = x.SerialNo1 }).Union(SerialNo2.Select(x => new { SerialNo = x.SerialNo2 })).ToList();
            txtserialNumber.LoadSuggest(SerialNos, "SerialNo");
        }
        private void fnBindGrid()
        {
            dgDetails.AutoGenerateColumns = false;
            dgDetails.DataSource = null;
            dgDetails.DataSource = dtSerial.DefaultView;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowData();
            txtserialNumber.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SerialTrackerView_Load(object sender, EventArgs e)
        {
            colBatch.Visible = GlobalFunctions.blnBatch;
            colSerialNo2.Visible = GlobalFunctions.blnAlternateSerialNumber;
            txtserialNumber.Focus();
            suggestserialnumber();
        }

        private void dgDetails_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (dgDetails.CurrentRow == null) { return; }
            ANIHelper _helper = new ANIHelper();
            DataRowView dv = (DataRowView)dgDetails.CurrentRow.DataBoundItem;
            if (dv == null) { return; }
            int iTransactionID = dv.Row["FK_TransactionID"].ToString().ToInt32();
            int iTransactionTypeID = dv.Row["FK_TransactionTypeID"].ToString().ToInt32();

            switch (((ENMVMTTransactionType)iTransactionTypeID))
            {
                case ENMVMTTransactionType.OpeningStock:
                    _helper.DrillDownTransaction(EnContextID.ANI_OpeningStockView, iTransactionID);
                    break;
                case ENMVMTTransactionType.POS:
                    _helper.DrillDownTransaction(EnContextID.ANI_POSView, iTransactionID);
                    break;
                case ENMVMTTransactionType.Purchase:
                    _helper.DrillDownTransaction(EnContextID.ANI_PurchaseInvoice, iTransactionID);
                    break;
                case ENMVMTTransactionType.Excess:
                    _helper.DrillDownTransaction(EnContextID.ANI_ExcessView, iTransactionID);
                    break;
                case ENMVMTTransactionType.StockReceive:
                    _helper.DrillDownTransaction(EnContextID.ANI_StockReceiveView, iTransactionID);
                    break;
                case ENMVMTTransactionType.MaterialReceipt:
                    _helper.DrillDownTransaction(EnContextID.ANI_MaterialReceipt, iTransactionID);
                    break;
                case ENMVMTTransactionType.SalesReturn:
                    _helper.DrillDownTransaction(EnContextID.ANI_SalesReturn, iTransactionID);
                    break;
                case ENMVMTTransactionType.Sales:
                    _helper.DrillDownTransaction(EnContextID.ANI_SalesInvoice, iTransactionID);
                    break;
                case ENMVMTTransactionType.CounterSales:
                    _helper.DrillDownTransaction(EnContextID.ANI_CounterSales, iTransactionID);
                    break;
                case ENMVMTTransactionType.FloorSales:
                    _helper.DrillDownTransaction(EnContextID.ANI_FloorSales, iTransactionID);
                    break;
                case ENMVMTTransactionType.Shortage:
                    _helper.DrillDownTransaction(EnContextID.ANI_ShortageView, iTransactionID);
                    break;
                case ENMVMTTransactionType.Damage:
                    _helper.DrillDownTransaction(EnContextID.ANI_DamageView, iTransactionID);
                    break;
                case ENMVMTTransactionType.StockTransfer:
                    _helper.DrillDownTransaction(EnContextID.ANI_StockTransferView, iTransactionID);
                    break;
                case ENMVMTTransactionType.DeliveryNote:
                    _helper.DrillDownTransaction(EnContextID.ANI_DeliveryNote, iTransactionID);
                    break;
                case ENMVMTTransactionType.PurchaseReturn:
                    _helper.DrillDownTransaction(EnContextID.ANI_PurchaseReturn, iTransactionID);
                    break;
                case ENMVMTTransactionType.PurchaseEstimation:
                    _helper.DrillDownTransaction(EnContextID.ANI_PurchaseEstimation, iTransactionID);
                    break;
                case ENMVMTTransactionType.PurchaseOrder:
                    _helper.DrillDownTransaction(EnContextID.ANI_PurchaseOrderView, iTransactionID);
                    break;
                case ENMVMTTransactionType.SalesEstimation:
                    _helper.DrillDownTransaction(EnContextID.ANI_SalesEstimation, iTransactionID);
                    break;
                case ENMVMTTransactionType.SalesOrder:
                    _helper.DrillDownTransaction(EnContextID.ANI_SalesOrder, iTransactionID);
                    break;
            }
            
        }

        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }

        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void txtserialNumber_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtserialNumber.Text.Trim() != string.Empty)
            {
                btnShow_Click(sender, e);
            }
        }
        private void txtserialNumber_Enter(object sender, EventArgs e)
        {
            
        }
    }
}
