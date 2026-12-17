using Microsoft.Reporting.WinForms;
using RMS.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml.Schema;

namespace RMS.Forms
{
    public partial class KOTView : Form,IKOTView
    {
        bool blnNewRecord = false;
        DataTable dtGroups;
        DataTable dtProducts;
        SecondDisplayView frmSecond;
        int ihdrid = 0;
        int iVoucherHDRID = 0;
        int iPaymentVoucherHDRID = 0;
        int iSalesManCommissionVoucherHDRID = 0;
        decimal dcmServiceCharge = 0;
        decimal dcmPackingCharge = 0;
        decimal dcmDeliveryCharge = 0;
        decimal dcmServiceChargePercentage = 0;
        decimal dcmPackingChargePercentage = 0;
        decimal dcmDeliveryChargePercentage = 0;
        int iProductsPerPage;
        int iCurrentGroupID;
        int iNoofPages;
        decimal dcmSalesManCommissionValue = 0;
        List<UpDownData> _Vouchers;
        List<RMSPayment> entRMSPayments;
        byte[] bytesToSend = new byte[1] { 0x0C }; // send hex code 0C to clear screen
        string sNumberFormat;
        RateHelper _rateHelper;
        string sQtyFormat;
        public bool isBilled = false;
        public bool isHolded = false;
        DeliveryDetailsClass entDeliveryDetails;
        DriveThruDetailsClass entDriveThruDetails;
        DataTable DataTbl;
        DataTable dtSlabAccountSettings;
        int iVatAccountID,iCGSTAccountID, iSGSTAccountID,iIGSTAccountID;
        int iDiscountAccountID, iRoundoffSalesID;
        bool blnPartyUnderCashInHand = false;
        ENMVKOTType _passedKotType;
        DataColumn DataCol;

        public void ReLoadData(int _id)
        {
            string sql = @"select  VoucherNo, 
            VoucherDate,FK_CashAccountID, 
             FK_MVKOTType, AddnlDiscountPerc, AddnlDiscount, GrandTotal, AddnlRoundoff, Cancelled, FK_WaiterID, 
            MobileNumber,  CashReceivedAmount, PartyBalance, FinancialPeriodID,
             isnull(Note1,'') as Note1, Note2, Note3, Note4, Note5, BilledStatus, FK_TableID, NoofSeats,isnull(DeliveryCustomerName,'') as DeliveryCustomerName
,isnull(DeliveryMobileNumber,'') as DeliveryMobileNumber,
isnull(DeliveryAddress,'') as DeliveryAddress
,isnull(DeliveryLocation,'') as DeliveryLocation,isnull(DeliveryMan,0) as DeliveryMan,FK_VoucherHDRID,FK_PaymentVoucherHDRID
            ,isnull(TockenNumber,'') as TockenNumber,isnull(VehicleName,'') as VehicleName
            ,isnull(VehicleNo,'') as VehicleNo,isnull(VehicleMobileNo,'') as  VehicleMobileNo
             ,FK_SalesManCommissionVoucherHDRID 
            ,isnull(ServiceCharge,0) as ServiceCharge
            ,isnull(PackingCharge,0) as PackingCharge
            ,isnull(DeliveryCharge,0) as DeliveryCharge
            ,isnull(ServiceChargePercentage,0) as ServiceChargePercentage
            ,isnull(PackingChargePercentage,0) as PackingChargePercentage
            ,isnull(DeliveryChargePercentage,0) as DeliveryChargePercentage
            ,isnull(Complimentary,0) as Complimentary
            ,isnull(DeliveryAddress2,'') as DeliveryAddress2
            ,isnull(DeliveryAddress3,'') as DeliveryAddress3
            ,isnull(DeliveryAddress4,'') as DeliveryAddress4
            from TB_RMS_KOTHDR where id =" + _id;
            DataTable dtHDR = new DataTable();
            dtHDR = DbHelper.FillData(sql);
            if (dtHDR.Rows.Count > 0)
            {
                ihdrid = _id;
                isHolded = false;
                iVoucherHDRID = dtHDR.Rows[0]["FK_VoucherHDRID"] == DBNull.Value ? 0 : dtHDR.Rows[0]["FK_VoucherHDRID"].ToString().ToInt32();
                iPaymentVoucherHDRID = dtHDR.Rows[0]["FK_PaymentVoucherHDRID"] == DBNull.Value ? 0 : dtHDR.Rows[0]["FK_PaymentVoucherHDRID"].ToString().ToInt32();
                iSalesManCommissionVoucherHDRID = dtHDR.Rows[0]["FK_SalesManCommissionVoucherHDRID"] == DBNull.Value ? 0 : dtHDR.Rows[0]["FK_SalesManCommissionVoucherHDRID"].ToString().ToInt32();
                txtVoucherNo.Tag = _id;
                txtVoucherNo.Text = dtHDR.Rows[0]["VoucherNo"].ToString();
                txtspecialNote.Text = dtHDR.Rows[0]["Note1"].ToString();
                dtVoucherDate.Value = dtHDR.Rows[0]["VoucherDate"].ToString().ToDateTime();
                btnCustomer.Tag = dtHDR.Rows[0]["FK_CashAccountID"].ToString().ToInt32();
                btnCustomer.Text = Common.getLedgerNameFromID(btnCustomer.Tag.ToString().ToInt32());
                blnPartyUnderCashInHand = Common.isUnderCashInHand(btnCustomer.Tag.ToString().ToInt32());
                lblkottype.Tag = dtHDR.Rows[0]["FK_MVKOTType"].ToString().ToInt32();
                lblkottype.Text = Common.getMasterValueNameFromID(lblkottype.Tag.ToString().ToInt32());
                chkcomplimentary.Checked= dtHDR.Rows[0]["Complimentary"].ToString().ToBool();
                 

                dcmServiceCharge = dtHDR.Rows[0]["ServiceCharge"].ToDecimal();
                dcmServiceChargePercentage = dtHDR.Rows[0]["ServiceChargePercentage"].ToDecimal();
                dcmPackingCharge = dtHDR.Rows[0]["PackingCharge"].ToDecimal();
                dcmPackingChargePercentage = dtHDR.Rows[0]["PackingChargePercentage"].ToDecimal();
                dcmDeliveryCharge = dtHDR.Rows[0]["DeliveryCharge"].ToDecimal();
                dcmDeliveryChargePercentage = dtHDR.Rows[0]["DeliveryChargePercentage"].ToDecimal();

                txtAddDiscPerc.Value = dtHDR.Rows[0]["AddnlDiscountPerc"].ToDecimal();
                txtAddDisc.Value = dtHDR.Rows[0]["AddnlDiscount"].ToDecimal();
                lblGrandAmount.Value = dtHDR.Rows[0]["GrandTotal"].ToDecimal();
                txtAddnlRoundoff.Value = dtHDR.Rows[0]["AddnlRoundoff"].ToDecimal();
                txttockenNumber.Text = dtHDR.Rows[0]["TockenNumber"].ToString();
                entDeliveryDetails = new DeliveryDetailsClass();
                entDeliveryDetails.sCustomerName = dtHDR.Rows[0]["DeliveryCustomerName"].ToString();
                entDeliveryDetails.sMobileNumber = dtHDR.Rows[0]["DeliveryMobileNumber"].ToString();
                entDeliveryDetails.sAddress = dtHDR.Rows[0]["DeliveryAddress"].ToString();
                entDeliveryDetails.sRoad = dtHDR.Rows[0]["DeliveryAddress2"].ToString();
                entDeliveryDetails.sBuilding = dtHDR.Rows[0]["DeliveryAddress3"].ToString();
                entDeliveryDetails.sFlat = dtHDR.Rows[0]["DeliveryAddress4"].ToString();


                entDeliveryDetails.sLocation = dtHDR.Rows[0]["DeliveryLocation"].ToString();
                entDeliveryDetails.iDeliveryMan = dtHDR.Rows[0]["DeliveryMan"].ToString().ToInt32();
                entDriveThruDetails = new DriveThruDetailsClass();
                entDriveThruDetails.VehicleName = dtHDR.Rows[0]["VehicleName"].ToString();
                entDriveThruDetails.VehicleNo = dtHDR.Rows[0]["VehicleNo"].ToString();
                entDriveThruDetails.MobileNo = dtHDR.Rows[0]["VehicleMobileNo"].ToString();

                btnPrint.Enabled = true;
                if (dtHDR.Rows[0]["Cancelled"] != DBNull.Value && dtHDR.Rows[0]["Cancelled"].ToString().ToBool())
                {
                    lblStatus.Visible = true;
                    btnMakeBill.Enabled = false;
                    btnSave.Enabled = false;
                    btnPrint.Enabled = false;
                    btnCashPay.Enabled = false;
                    btnCardPay.Enabled = false;
                    if (dtHDR.Rows[0]["BilledStatus"].ToString().ToBool())
                    {
                        lblBilled.Text = "Billed";
                        isBilled = true;
                       
                    }
                    else
                    {
                        isBilled = false;
                       
                    }
                }
                else
                {
                    lblStatus.Visible = false;
                    if (dtHDR.Rows[0]["BilledStatus"].ToString().ToBool())
                    {
                        lblBilled.Text = "Billed";
                        btnMakeBill.Enabled = true;
                        btnSave.Enabled = false;
                        isBilled = true;
                      
                    }
                    else
                    {
                        lblBilled.Text = "Order";
                        btnMakeBill.Enabled = true;
                        btnSave.Enabled = true;
                        isBilled = false;
                       
                    }
                }
                btncustomerbill.Enabled = !isBilled;
                lblwaiter.Tag = dtHDR.Rows[0]["FK_WaiterID"].ToString().ToInt32();
                lblwaiter.Text = Common.getWaiterFromID(dtHDR.Rows[0]["FK_WaiterID"].ToString().ToInt32());
                lblmobilenumber.Text = dtHDR.Rows[0]["MobileNumber"].ToString();
                lblnoofguests.Text = dtHDR.Rows[0]["NoofSeats"].ToString().ToInt32().ToString();
                lbltablename.Tag = dtHDR.Rows[0]["FK_TableID"].ToString();
                lbltablename.Text = Common.getTableNameFromID(dtHDR.Rows[0]["FK_TableID"].ToString().ToInt32());
                blnNewRecord = false;
                sql = @"select dtl.id,SlNo, dtl.FK_ProductID,p.Code,p.Name as ProductName,  dtl.FK_UnitID, dtl.FK_RateID, dtl.Rate, dtl.Qty, dtl.FreeQty, dtl.Amount
                 , dtl.SlabDiscountPerc, dtl.SlabDiscount, dtl.SpcialDiscount, dtl.AddnlDiscount, dtl.TaxableAmount
                 , dtl.CGSTPerc, dtl.CGSTAmount, dtl.SGSTPerc,
                  dtl.SGSTAmount, dtl.IGSTPerc, dtl.IGSTAmount, dtl.VATPerc, dtl.VATAmount, dtl.InclusiveRate,(dtl.Qty*dtl.Rate) as GrossAmount, dtl.NetAmount, dtl.DiscountPerc,
                 dtl.AddnlDiscPerc, dtl.FK_DiscountSlabID, dtl.FK_GSTSlabID, dtl.FK_VatSlabID, dtl.OrderStatus, dtl.CancelReason
                 ,p.Name as ActualPName,isnull(dtl.Modifiers,'') as Modifiers,isnull(dtl.KitchenNote,'') as KitchenNote
                ,Tax1Perc,Tax1Amount,FK_Tax1SlabID
                ,Tax2Perc,Tax2Amount,FK_Tax2SlabID
                ,Tax3Perc,Tax3Amount,FK_Tax3SlabID
                from TB_RMS_KOTDTL dtl
                inner join TB_ADM_Product p on dtl.FK_ProductID=p.id
                 where FK_RMSKOTHDRID=" + _id;
                Common.dtItems = DbHelper.FillData(sql);
                foreach (DataRow drow in Common.dtItems.Rows)
                {
                    drow["ProductName"] = drow["ActualPName"].ToString() + Environment.NewLine + drow["Modifiers"].ToString()
                        + Environment.NewLine + drow["KitchenNote"].ToString();
                    ;
                }
                sql = @"select id,isCash,FK_MVInstrumentTypeID,InstrumentNo
                ,FK_MVCardType,Payment,FK_AccountID,isnull(TenderedAmount,0) as TenderedAmount from TB_RMS_RMSPayment
                where FK_KOTHDRID =" + _id;
                DataTable dtPay = new DataTable();
                dtPay = DbHelper.FillData(sql);
                entRMSPayments = dtPay.AsEnumerable().Select(x => new RMSPayment
                {
                    id = x["id"].ToString().ToInt32(),
                    isCash = x["isCash"].ToString().ToBool(),
                    InstrumentTypeID = x["FK_MVInstrumentTypeID"].ToString().ToInt32(),
                    InstrumentNo = x["InstrumentNo"].ToString(),
                    MVCardTypeID = x["FK_MVCardType"].ToString().ToInt32(),
                    Payment = x["Payment"].ToString().ToDecimal(),
                    FK_AccountID = x["FK_AccountID"].ToString().ToInt32(),
                    TenderedAmount= (x["TenderedAmount"].ToString().ToDecimal()==0 ? x["Payment"].ToString().ToDecimal(): x["TenderedAmount"].ToString().ToDecimal())
                }).ToList();

                BindGrid();
                CalcGrandTotal();
                ChangeGridStatusColor();
                btnDeliveryDetails.Visible = false;
                btnDriveThruDetails.Visible = false;
                btnServiceProvider.Visible = false;
                btnTakeAwayDetails.Visible = false;
                lbldeliveryMan.Visible = false;
                lbldeliverymancap.Visible = false;
                btnDeliveryMan.Visible = false;
                lbltablename.Visible = false;
                btnTable.Visible = false;
                lblnoofguests.Visible = false;
                btnMergeTable.Visible = false;
                btnDriveThruDetails.Visible = false;
                btnServiceProvider.Visible = false;
                btnServiceCharge.Visible = false;
                btnPackingCharge.Visible = false;
                btnSplitTable.Visible = false;
                btnDeliveryCharge.Visible = false;
                lbldeliveryMan.Text = Common.getEmployeeNameFromID(entDeliveryDetails.iDeliveryMan);
                pnlCharges.Visible = true;
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Dinein)
                {
                    lbltablename.Visible = true;
                    btnTable.Visible = true;
                    lblnoofguests.Visible = true;
                    btnMergeTable.Visible = true;
                    btnSplitTable.Visible = true;

                    btnServiceCharge.Visible = Properties.Settings.Default.ServiceChargeAccount != 0 ? true : false;
                }
                else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
                {
                    btnDeliveryDetails.Visible = true;
                    btnServiceProvider.Visible = true;
                    lbldeliverymancap.Visible = true;
                    lbldeliveryMan.Visible = true;
                    btnDeliveryMan.Visible = true;
                    btnServiceProvider.Visible = true;
                    
                    btnDeliveryCharge.Visible = Properties.Settings.Default.DeliveryChargeAccount!=0;
                    btnPackingCharge.Visible = Properties.Settings.Default.PackingChargeAccount!=0;

                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
                {
                    btnDriveThruDetails.Visible = true;
                    btnServiceProvider.Visible = true;
                    btnDeliveryCharge.Visible = Properties.Settings.Default.DeliveryChargeAccount != 0;
                    btnPackingCharge.Visible = Properties.Settings.Default.PackingChargeAccount != 0;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
                {
                    btnServiceProvider.Visible = true;
                    btnTakeAwayDetails.Visible = true;
                    btnPackingCharge.Visible = Properties.Settings.Default.PackingChargeAccount!=0;
                }
                if (isBilled)
                {
                    btnPayments.Enabled = true;
                    btnMakeBill.Text = "Update";
                    btncustomerbill.Enabled = false;
                }
                else
                {
                    btnMakeBill.Text = "Make Bill";
                    btncustomerbill.Enabled = true;
                }
                pnlCharges.Visible = btnServiceCharge.Visible || btnPackingCharge.Visible || btnDeliveryCharge.Visible;
            }

        }
        public void ReLoadData(string VoucherNo)
        {

        }
        public KOTView(int iTableID,string sTableName,int iNoofGuests,ENMVKOTType _kotType)
        {
            InitializeComponent();

            if (iTableID != 0)
            {
                lbltablename.Text = sTableName;
                lbltablename.Tag = iTableID;
                lblnoofguests.Text = iNoofGuests.ToString();
            }
            else
            {
                lbltablename.Text = "";
                lbltablename.Tag = "";
                lblnoofguests.Text = "0";
            }
            sNumberFormat ="N" + Common.iNoofDecimals.ToString();
            sQtyFormat = "N" + Common.iNoofDecimalsQty.ToString();
            _rateHelper = new RateHelper();
            _passedKotType = _kotType;
            flowlayoutgroups.Dock = DockStyle.Fill;
            flowlayoutproducts.Dock = DockStyle.Fill;
            CenterAlign(pnlpayments);
            CenterAlign(pnlmoreoptions);
            CenterAlign(pnlnumpad);
            CenterAlign(pnlAddnlDiscount);
            CenterAlign(pnlTotals);
            btnTable.Visible = !Properties.Settings.Default.hidetableselectioninkot;
            btnkottype.Visible = !Properties.Settings.Default.hidekottypeselectioninkot;
            btnDirectBill.Visible = Common.blnUsrDirectBill;
            dgItems.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgItems.AllowUserToResizeRows = false;
            dgItems.RowTemplate.Height = Properties.Settings.Default.KOTGridRowHeight;
            dgItems.RowTemplate.MinimumHeight = Properties.Settings.Default.KOTGridRowHeight;
            chkcomplimentary.Visible = Common.blnComplimentary;
            lblcomplimentary.Visible = Common.blnComplimentary;
            txtBarcode.Focus();
        }
        #region Private Methods
        private void CenterAlign(Control ctrl)
        {
            ctrl.Location = new Point(
            this.ClientSize.Width / 2 - ctrl.Size.Width / 2,
             this.ClientSize.Height / 2 - ctrl.Size.Height / 2);
            ctrl.Anchor = AnchorStyles.None;
        }
        private DataRow getCurrentRow()
        {
            if (dgItems.CurrentRow == null) { return null; }
            if (dgItems.CurrentRow.DataBoundItem == null) { return null; }
            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                return dv.Row;
            }
            else
            {
                return null;
            }
        }
        private void initFormats()
        {
            lblTotalQty.Format = sQtyFormat;
            lblGross.Format = sNumberFormat;
            lblTotDiscount.Format = sNumberFormat;
            lblTotTax.Format = sNumberFormat;
            lblRoundoff.Format = sNumberFormat;
            txtAddDisc.Format = sNumberFormat;
            txtAddnlRoundoff.Format = sNumberFormat;
            lblGrandAmount.Format = sNumberFormat;
            colCGST.DefaultCellStyle.Format = sNumberFormat;
            colSGST.DefaultCellStyle.Format = sNumberFormat;
            colIGST.DefaultCellStyle.Format = sNumberFormat;
            colRate.DefaultCellStyle.Format = sNumberFormat;
            colNetAmount.DefaultCellStyle.Format = sNumberFormat;
            colQty.DefaultCellStyle.Format = sQtyFormat;
            txtAddDiscPerc.Format = sNumberFormat;

            colFreeQty.Visible = Common.blnFreeQty;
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
        private void InitDataColumns()
        {
            string sql = @"select id,SlNo,FK_ProductID,'' as Code,'' as ProductName,FK_UnitID,FK_RateID,Rate,
                Qty,FreeQty,Amount,SlabDiscountPerc,SlabDiscount,SpcialDiscount
                ,AddnlDiscount,TaxableAmount,CGSTPerc,CGSTAmount,SGSTPerc,SGSTAmount
                ,IGSTPerc,IGSTAmount,VATPerc,VATAmount,InclusiveRate,0 as GrossAmount,NetAmount,DiscountPerc,AddnlDiscPerc
                ,FK_DiscountSlabID,FK_GSTSlabID,FK_VatSlabID,OrderStatus,CancelReason,'' as ActualPName,'' as Modifiers,'' as KitchenNote
                ,Tax1Perc,Tax1Amount,FK_Tax1SlabID
                ,Tax2Perc,Tax2Amount,FK_Tax2SlabID
                ,Tax3Perc,Tax3Amount,FK_Tax3SlabID
                FROM TB_RMS_KOTDTL WHERE 1 = 2";
            Common.dtItems = DbHelper.FillData(sql);

        }
        private void BindGrid()
        {
            dgItems.DataSource = null;
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = Common.dtItems;
            dgItems.Refresh();
        }
        public void LoadVouchers()
        {
            //string sTempVno = txtVoucherNo.Text;
            //string sql = "select id,VoucherNo from TB_RMS_KOTHDR ORDER BY id desc ";
            //DataTable dt = new DataTable();
            //dt=DbHelper.FillData(sql);
            //_Vouchers= dt.AsEnumerable().Select(x => new UpDownData
            //{
            //    id=x["id"].ToString().ToInt32(),
            //    Value=x["VoucherNo"].ToString()
            //}
            //).ToList();
             
            //txtVoucherNo.DataSource = _Vouchers;
            //if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            //txtVoucherNo.Text = sTempVno;
        }
        public void ClearAll()
        {
            blnPartyUnderCashInHand = false;
            txtBarcode.Text = "";
            lblmobilenumber.Text = "";
            entRMSPayments = new List<RMSPayment>();
            lblerror.Visible = false;
            if (Properties.Settings.Default.DefaultCashAccount != 0)
            {
                btnCustomer.Text = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultCashAccount);
                btnCustomer.Tag = Properties.Settings.Default.DefaultCashAccount;
            }
            lblwaiter.Text = Common.getWaiterFromID(Properties.Settings.Default.DefaultWaiter);
            lblwaiter.Tag = Properties.Settings.Default.DefaultWaiter;
            if(Common.blnUsrLockWaiter && Common.iCurrentLoginWaiterID!=0)
            {
                lblwaiter.Text = Common.getWaiterFromID(Common.iCurrentLoginWaiterID);
                lblwaiter.Tag = Common.iCurrentLoginWaiterID;
                btnWaiter.Enabled = false;
            }

            lblkottype.Text = Common.getMasterValueNameFromID((int)_passedKotType);
            lblkottype.Tag = (int)_passedKotType;
            lbltablename.Tag = "";
            lbltablename.Text = "";
            btnPrint.Enabled = false;
            pnlpayments.Visible = false;
            chkcomplimentary.Checked = false;
            pnlmoreoptions.Visible = false;
            pnlnumpad.Visible = false;
            btnPayments.Enabled = false;
            lbldeliveryMan.Visible = false;
            lbldeliverymancap.Visible = false;
            btnDeliveryMan.Visible = false;
            lblnoofguests.Visible = false;
            lbltablename.Visible = false;
            btnTable.Visible = false;
            lblnoofguests.Visible = false;
            btnMergeTable.Visible = false;
            dcmServiceCharge = 0;
            dcmPackingCharge = 0;
            dcmDeliveryCharge = 0;
            dcmServiceChargePercentage = 0;
            dcmPackingChargePercentage = 0;
            dcmDeliveryChargePercentage = 0;
            btnDriveThruDetails.Visible = false;
            btnServiceProvider.Visible = false;
            btnServiceCharge.Visible = false;
            btnTakeAwayDetails.Visible = false;
            btnPackingCharge.Visible = false;
            btnDeliveryCharge.Visible = false;
            btnSplitTable.Visible = false;
            pnlCharges.Visible = false;
            if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
            {
                lbldeliveryMan.Visible = true;
                lbldeliverymancap.Visible = true;
                btnDeliveryMan.Visible = true;
                btnServiceProvider.Visible = true;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Dinein)
            {
                lbltablename.Visible = true;
                btnTable.Visible = true;
                lblnoofguests.Visible = true;
                btnMergeTable.Visible = true;
                btnSplitTable.Visible = true;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
            {
                btnServiceProvider.Visible = true;
                btnTakeAwayDetails.Visible = true;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
            {
                btnDriveThruDetails.Visible = true;
                btnServiceProvider.Visible = true;
            }
                lblTotalQty.Value = 0;
            lblGross.Value = 0;
            dcmSalesManCommissionValue = 0;
            iVoucherHDRID = 0;
            iPaymentVoucherHDRID = 0;
            iSalesManCommissionVoucherHDRID = 0;
            lblTotDiscount.Value = 0;
            lblTotTax.Value = 0;
            lblRoundoff.Value = 0;
            txtAddDiscPerc.Value = 0;
            txtAddDisc.Value = 0;
            txtAddnlRoundoff.Value = 0;
            lblGrandAmount.Value = 0;
            btnMakeBill.Enabled = true;
            btnSave.Enabled = true;
            btnPrint.Enabled = true;
            btnCashPay.Enabled = true;
            btnMakeBill.Text = "Make Bill";
            btnCardPay.Enabled = true;
            Common.dtItems = new DataTable();
            dtVoucherDate.Value = DateTime.Now;
            entDeliveryDetails = new DeliveryDetailsClass();
            entDeliveryDetails.sCustomerName = "";
            entDeliveryDetails.sMobileNumber = "";
            entDeliveryDetails.sLocation = "";
            entDeliveryDetails.sAddress = "";
            entDeliveryDetails.iDeliveryMan = 0;
            entDriveThruDetails = new DriveThruDetailsClass();
            entDriveThruDetails.VehicleName = "";
            entDriveThruDetails.VehicleNo = "";
            entDriveThruDetails.MobileNo = "";
            txtspecialNote.Text = "";
            InitDataColumns();
            isBilled = false;
            btnPrint.Enabled =false;
            isHolded = false;
            lbldepo.Text = Common.getBranchNameFromID(Properties.Settings.Default.DefaultDepo);
            lbluser.Text = Common.sCurrentUserName;
            lblsalestype.Text = Common.getMasterValueNameFromID(Properties.Settings.Default.DefaultSalesType);
            blnNewRecord = true;
            InitDataColumns();
            BindGrid();
            GetSeqNo("");
            txtVoucherNo.Tag = "";
            ihdrid = 0;
            if(!Common.blnUsrSaveOrder)
            {
                btnSave.Enabled = false;
            }
            if(!Common.blnUsrSaveBill)
            {
                btnMakeBill.Enabled = false;
            }
            btnPayments.Enabled = false;
            flowlayoutproducts.Visible = false;
            flowlayoutgroups.Visible = true;
            btnBack.Enabled = false;
            flowpages.Visible = false;
            btncustomerbill.Enabled = true;
            Common.dcmCurrentBillAmount = 0;
            chkcomplimentary.Enabled = true;


            txtBarcode.Focus();
        }
        private bool isUnderAnyProducts(int iGroupId)
        {
            string sql = "select top 1 id from TB_Adm_Product where MenuItem=1 and Status=1 and FK_ProductGroupID=" + iGroupId;
            object obj= DbHelper.ExecuteScalar(sql);
            if(obj!=null && obj.ToString()!="")
            {
                return true;
            }
            else 
            {
                return false;
            }
        }
        private bool isUnderAnyGroup(int iGroupId)
        {
            string sql = "select top 1 id from TB_Adm_ProductGroup where  FK_Under=" + iGroupId;
            object obj = DbHelper.ExecuteScalar(sql);
            if (obj != null && obj.ToString() != "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void LoadGroupsHirarchy()
        {
          
            flowlayoutgroups.Visible = true;
            flowlayoutproducts.Visible = false;
            flowpages.Visible = false;
            dtGroups = new DataTable();
            dtGroups = DbHelper.FillData("select id,Name from TB_ADM_ProductGroup where id=1 ORDER by Name asc ");
            flowlayoutgroups.Controls.Clear();
            int iGroupId;
            string sql = "";
            foreach (DataRow drow in dtGroups.Rows)
            {
                iGroupId = drow["id"].ToString().ToInt32();
                if (!isUnderAnyProducts(iGroupId) && !isUnderAnyGroup(iGroupId)) { continue; }
                POSButtonTouch btnGroup = new POSButtonTouch();
                btnGroup.Text = drow["Name"].ToString();
                btnGroup.Tag = iGroupId;
                //btnGroup.FlatStyle = FlatStyle.Flat; 
                //btnGroup.FlatAppearance.BorderSize = 0;
                btnGroup.RoundedRadius = Properties.Settings.Default.RoundedRadiusProductGroup;
                btnGroup.Font = Properties.Settings.Default.ProductGroupFont;
                btnGroup.lblproduct.Font = Properties.Settings.Default.ProductGroupFont;
                btnGroup.ForeColor = Properties.Settings.Default.ProductGroupForeColor;
                btnGroup.BackColor = Properties.Settings.Default.ProductGroupBackColor;
                btnGroup.Size = new Size(Properties.Settings.Default.ProductGroupWidth, Properties.Settings.Default.ProductGroupHeight);
                btnGroup.Cursor = Cursors.Hand;
                if (Properties.Settings.Default.blnProductImageInPOS)
                {
                    sql = "select GroupImage from TB_ADM_ProductGroupVRL where FK_ProductGroupID=" + iGroupId;
                    object objImg = DbHelper.ExecuteScalar(sql);
                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnGroup.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnGroup.picimg.BackgroundImage = null;
                    }
                }
                btnGroup.Clicked += (snd, e) =>
                {
                    int iGroupID = btnGroup.Tag.ToString().ToInt32();

                    btnBack.Enabled = true;
                    iCurrentGroupID = iGroupID;
                    if (isUnderAnyGroup(iGroupID))
                    {
                        LoadGroupsById(iGroupID);

                    }
                    else if (isUnderAnyProducts(iGroupID))
                    {
                        sql = @"select top " + iProductsPerPage + " p.id,p.Name,isnull(pr.SalesRate,0) as SalesRate ";
                        sql += @" from TB_ADM_Product p
                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id  and pu.isBaseUnit = 1
                        left JOIN TB_ADM_ProductRates pr on p.id = pr.FK_ProductID and pr.isDefault = 1 and
                        (pr.FK_UnitID = pu.id or(pr.FK_UnitID is null and pu.id is null)) and pr.FK_RateID is null
                        and pr.FK_BatchID is null
                    where p.status=1 and p.MenuItem=1 and p.FK_ProductGroupID=" + iCurrentGroupID + " order by p.Name ";
                        dtProducts = DbHelper.FillData(sql);
                        sql = "select count(id) from TB_ADM_Product where MenuItem=1 and FK_ProductGroupID=" + iCurrentGroupID;
                        string sCount = DbHelper.ExecuteScalar2(sql);
                        int itemCount = sCount.ToInt32();
                        LoadPages(itemCount);
                        LoadProducts();
                        flowlayoutgroups.Visible = false;
                        flowlayoutproducts.Visible = true;
                        btnBack.Enabled = true;
                        flowpages.Visible = true;
                    }
                    
                };
                flowlayoutgroups.Controls.Add(btnGroup);

            }
        }

        private void LoadGroupsById(int id)
        {
            iCurrentGroupID = id;
            dtGroups = new DataTable();
            dtGroups = DbHelper.FillData("select id,Name from TB_ADM_ProductGroup where FK_Under=" + id + " ORDER by Name asc ");
            flowlayoutgroups.Controls.Clear();
            int iGroupId;
            string sql = "";
            foreach (DataRow drow in dtGroups.Rows)
            {
                iGroupId = drow["id"].ToString().ToInt32();
                if (!isUnderAnyProducts(iGroupId) && !isUnderAnyGroup(iGroupId)) { continue; }
                POSButtonTouch btnGroup = new POSButtonTouch();
                btnGroup.Text = drow["Name"].ToString();
                btnGroup.Tag = iGroupId;
                //btnGroup.FlatStyle = FlatStyle.Flat; 
                //btnGroup.FlatAppearance.BorderSize = 0;
                btnGroup.RoundedRadius = Properties.Settings.Default.RoundedRadiusProductGroup;
                btnGroup.Font = Properties.Settings.Default.ProductGroupFont;
                btnGroup.lblproduct.Font = Properties.Settings.Default.ProductGroupFont;
                btnGroup.ForeColor = Properties.Settings.Default.ProductGroupForeColor;
                btnGroup.BackColor = Properties.Settings.Default.ProductGroupBackColor;
                btnGroup.Size = new Size(Properties.Settings.Default.ProductGroupWidth, Properties.Settings.Default.ProductGroupHeight);
                btnGroup.Cursor = Cursors.Hand;
                if (Properties.Settings.Default.blnProductImageInPOS)
                {
                    sql = "select GroupImage from TB_ADM_ProductGroupVRL where FK_ProductGroupID=" + iGroupId;
                    object objImg = DbHelper.ExecuteScalar(sql);
                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnGroup.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnGroup.picimg.BackgroundImage = null;
                    }
                }
                btnGroup.Clicked += (snd, e) =>
                {
                    int iGroupID = btnGroup.Tag.ToString().ToInt32();
                    btnBack.Enabled = true;

                    iCurrentGroupID = iGroupID;
                    if (isUnderAnyProducts(iGroupID))
                    {
                        sql = @"select top " + iProductsPerPage + " p.id,p.Name,isnull(pr.SalesRate,0) as SalesRate ";
                        sql += @" from TB_ADM_Product p
                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id  and pu.isBaseUnit = 1
                        left JOIN TB_ADM_ProductRates pr on p.id = pr.FK_ProductID and pr.isDefault = 1 and
                        (pr.FK_UnitID = pu.id or(pr.FK_UnitID is null and pu.id is null)) and pr.FK_RateID is null
                        and pr.FK_BatchID is null
                    where p.status=1 and p.MenuItem=1 and p.FK_ProductGroupID=" + iCurrentGroupID + " order by p.Name ";
                        dtProducts = DbHelper.FillData(sql);
                        sql = "select count(id) from TB_ADM_Product where MenuItem=1 and FK_ProductGroupID=" + iCurrentGroupID;
                        string sCount = DbHelper.ExecuteScalar2(sql);
                        int itemCount = sCount.ToInt32();
                        LoadPages(itemCount);
                        LoadProducts();
                        flowlayoutgroups.Visible = false;
                        flowlayoutproducts.Visible = true;
                        btnBack.Enabled = true;
                        flowpages.Visible = true;
                    }
                    else if (isUnderAnyGroup(iGroupID))
                    {
                        LoadGroupsById(iGroupID);

                    }
                };
                flowlayoutgroups.Controls.Add(btnGroup);

            }

        }

        private void LoadGroups()
        {
            flowlayoutgroups.Visible = true;
            flowlayoutproducts.Visible = false;
            flowpages.Visible = false;
            dtGroups = new DataTable();
            dtGroups= DbHelper.FillData("select id,Name from TB_ADM_ProductGroup ORDER by Name asc ");
            flowlayoutgroups.Controls.Clear();
            int iGroupId;
            string sql = "";
            foreach (DataRow drow in dtGroups.Rows)
            {
                iGroupId=drow["id"].ToString().ToInt32();
                if (!isUnderAnyProducts(iGroupId)) { continue; }
                POSButtonTouch btnGroup = new POSButtonTouch();
                btnGroup.Text = drow["Name"].ToString();
                btnGroup.Tag = iGroupId;
                //btnGroup.FlatStyle = FlatStyle.Flat; 
                //btnGroup.FlatAppearance.BorderSize = 0;
                btnGroup.RoundedRadius = Properties.Settings.Default.RoundedRadiusProductGroup;
                btnGroup.Font = Properties.Settings.Default.ProductGroupFont;
                btnGroup.lblproduct.Font= Properties.Settings.Default.ProductGroupFont;
                btnGroup.ForeColor = Properties.Settings.Default.ProductGroupForeColor;
                btnGroup.BackColor = Properties.Settings.Default.ProductGroupBackColor;
                btnGroup.Size = new Size(Properties.Settings.Default.ProductGroupWidth, Properties.Settings.Default.ProductGroupHeight);
                btnGroup.Cursor = Cursors.Hand;
                if (Properties.Settings.Default.blnProductImageInPOS)
                {
                    sql = "select GroupImage from TB_ADM_ProductGroupVRL where FK_ProductGroupID=" + iGroupId;
                    object objImg = DbHelper.ExecuteScalar(sql);
                    if (objImg != DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        btnGroup.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);
                    }
                    else
                    {
                        btnGroup.picimg.BackgroundImage = null;
                    }
                }
                btnGroup.Clicked += (snd, e) =>
                {
                    int iGroupID = btnGroup.Tag.ToString().ToInt32();
                    iCurrentGroupID = iGroupID;
                    sql = @"select top " + iProductsPerPage + " p.id,p.Name,isnull(pr.SalesRate,0) as SalesRate ";
                    sql+=@" from TB_ADM_Product p
                        left join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id  and pu.isBaseUnit = 1
                        left JOIN TB_ADM_ProductRates pr on p.id = pr.FK_ProductID and pr.isDefault = 1 and
                        (pr.FK_UnitID = pu.id or(pr.FK_UnitID is null and pu.id is null)) and pr.FK_RateID is null
                        and pr.FK_BatchID is null
                    where p.status=1 and p.MenuItem=1 and p.FK_ProductGroupID=" + iCurrentGroupID + " order by p.Name " ;
                    dtProducts = DbHelper.FillData(sql);
                    sql= "select count(id) from TB_ADM_Product where MenuItem=1 and FK_ProductGroupID=" + iCurrentGroupID ;
                    string sCount = DbHelper.ExecuteScalar2(sql);
                    int itemCount = sCount.ToInt32();
                    LoadPages(itemCount);
                    LoadProducts();
                    flowlayoutgroups.Visible = false;
                    flowlayoutproducts.Visible = true;
                    btnBack.Enabled = true;
                    flowpages.Visible = true;
                    txtBarcode.Focus();
                };
                flowlayoutgroups.Controls.Add(btnGroup);
                
            }
        }
        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages = (decimal)itemCount / (decimal)iProductsPerPage;
            decimal dcrounded = dcmNoofPages - Math2.Round(dcmNoofPages, 0);
            if (dcrounded != 0)
            {
                dcmNoofPages = dcmNoofPages + 1;
            }
            iNoofPages = (int)dcmNoofPages;
            flowpages.Controls.Clear();
            for (int i = 1; i <= iNoofPages; i++)
            {
                atPOSButton btnPage = new atPOSButton();
                btnPage.Text = i.ToString();
                btnPage.Size = new Size(60, 40);
                btnPage.Cursor = Cursors.Hand;
                //btnPage.FlatStyle = FlatStyle.Flat;
                //btnPage.FlatAppearance.BorderSize = 0;
                btnPage.BackColor = Color.FromArgb(61, 77, 125);
                btnPage.ForeColor = Color.White;
                
                btnPage.Click += (sdd, ee) =>
                {
                    int iPageNumber = btnPage.Text.ToInt32();
                    string sql = @"select  p.id,p.Name,isnull(pr.SalesRate,0) as SalesRate from TB_ADM_Product p
                    left join TB_ADM_ProductUnits pu on pu.FK_ProductID=p.id  and pu.isBaseUnit=1
			        left JOIN TB_ADM_ProductRates pr on p.id=pr.FK_ProductID and pr.isDefault=1 and 
			        (pr.FK_UnitID=pu.id or (pr.FK_UnitID is null and pu.id is null )) and pr.FK_RateID is null
			        and pr.FK_BatchID is null
                     where p.MenuItem=1 and p.FK_ProductGroupID=" + iCurrentGroupID + @" order by p.Name 
                     OFFSET     " + (iPageNumber - 1) * iProductsPerPage + @" ROWS      
                     FETCH NEXT " + iProductsPerPage + " ROWS ONLY;";
                     dtProducts = DbHelper.FillData(sql);
                     LoadProducts();
                };
                flowpages.Controls.Add(btnPage);
            }
        }
        private void LoadProducts()
        {

            string sql = "";
            
            flowlayoutproducts.Controls.Clear();

            

            foreach (DataRow drow in dtProducts.Rows)
            {
                POSButtonTouch btnProduct = new POSButtonTouch();
                if (Properties.Settings.Default.ShowSalesRateInProductButton)
                {
                    btnProduct.Text = drow["Name"].ToString() + Environment.NewLine + " " + drow["SalesRate"].ToString().ToDecimal().ToString(sNumberFormat);
                }
                else
                {
                    btnProduct.Text = drow["Name"].ToString();
                }
                btnProduct.Size = new Size(Properties.Settings.Default.ProductWidth, Properties.Settings.Default.ProductHeight);

                //   btnProduct.FlatStyle = FlatStyle.Flat;
                //  btnProduct.FlatAppearance.BorderSize = 0;
                btnProduct.ForeColor = Properties.Settings.Default.ProductForeColor;
                btnProduct.Cursor = Cursors.Hand;
                btnProduct.RoundedRadius = Properties.Settings.Default.RoundedRadiusProduct;
                btnProduct.BackColor = Properties.Settings.Default.ProductBackColor;
                btnProduct.Margin = new Padding(7, 3, 0, 3);
                btnProduct.Font = Properties.Settings.Default.ProductFont;
                btnProduct.lblproduct.Font= Properties.Settings.Default.ProductFont;
                btnProduct.Tag = drow;
                if (Properties.Settings.Default.blnProductImageInPOS)
                {
                    int _id = drow["id"].ToString().ToInt32();

                    sql = "select ProductImage from TB_ADM_ProductVRL where FK_ProductID=" + _id;
                    object objImg = DbHelper.ExecuteScalar(sql);

                    if (objImg!=DBNull.Value)
                    {
                        byte[] objprdImage = (byte[])objImg;
                        //btnProduct.BackgroundImage = Common.byteArrayToImage(objprdImage);
                       // btnProduct.BackgroundImageLayout = ImageLayout.Stretch;
                        btnProduct.picimg.BackgroundImage = Common.byteArrayToImage(objprdImage);

                        //btnProduct.TextAlign = ContentAlignment.BottomCenter;
                        //btnProduct.FlatAppearance.BorderSize = 1;

                    }
                    else
                    {
                        //  btnProduct.BackgroundImage = null;
                        btnProduct.picimg.BackgroundImage = null;
                    }
                }
                btnProduct.Clicked += (sndd, ee) =>
                {
                    DataRow _selectedProduct = (DataRow)btnProduct.Tag;
                    if (_selectedProduct!=null)
                    {
                        AddProducts(_selectedProduct["id"].ToString().ToInt32());
                    }
                    txtBarcode.Focus();
                };
                flowlayoutproducts.Controls.Add(btnProduct);
            }
        }
        private void RateSelection(DataRow drow,ENRateSelectionFocus _rateSelection)
        {
            if (drow["FK_ProductID"] == DBNull.Value) { return; }
            if(drow["OrderStatus"].ToString().ToInt32()== (int)ItemOrderStatus.PrintedToKitchen)
            {
                AnimatedMsgBox.Show("Can't edit printed order!");
                return;
            }
            if (drow["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
            {
                AnimatedMsgBox.Show("Can't edit cancelled order!");
                return;
            }
            RateSelectionView frm = new RateSelectionView(drow, sNumberFormat,lblkottype.Tag.ToString().ToInt32(), _rateSelection);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                drow["Rate"] = frm.drowItem["Rate"].ToString().ToDecimal();
                drow["Qty"] = frm.drowItem["Qty"].ToString().ToDecimal();
                drow["FreeQty"] = frm.drowItem["FreeQty"].ToString().ToDecimal();
                drow["SpcialDiscount"]= frm.drowItem["SpcialDiscount"].ToString().ToDecimal();
                _rateHelper.TaxCalculations(drow);
                SplitAddnlDiscountGross(false);
                ChangeGridStatusColor();
                fnRefreshDisplay(drow);
                SelectLastRow();
            }

        }
        private bool ReadBarcode(string sBarcode)
        {
            DataSet dsBarcodeData = new DataSet();
            SqlParameter _paramBarcode = new SqlParameter("Barcode", SqlDbType.VarChar);
            _paramBarcode.Value = sBarcode;
            List<SqlParameter> _params = new List<SqlParameter>();
            _params.Add(_paramBarcode);
            dsBarcodeData = DbHelper.FillDataDs("spReadBarcode", _params);
            if(dsBarcodeData.Tables[0].Rows.Count>0)
            {
                int iProductid = dsBarcodeData.Tables[0].Rows[0]["ProductID"].ToString().ToInt32();
                if (iProductid == 0)
                {
                    ProductNotFoundInfo info = new ProductNotFoundInfo();
                    info.Show();
                    return false;
                }
                else
                {
                    int iUnitID = dsBarcodeData.Tables[0].Rows[0]["UnitID"].ToString().ToInt32();
                    decimal dcmQty = dsBarcodeData.Tables[0].Rows[0]["Qty"].ToString().ToDecimal();
                    decimal dcmSalesRate = dsBarcodeData.Tables[0].Rows[0]["SalesRate"].ToString().ToDecimal();
                    AddProducts(iProductid, dcmQty, dcmSalesRate, iUnitID);
                    return true;
                }
            }
            else
            {
                ProductNotFoundInfo info = new ProductNotFoundInfo();
                info.Show();
                return false;
            }


        }
        private void AddProducts(int iProductID,decimal dcmQty,decimal dcmSalesRate,int iUnitID)
        {
            int iprdID = iProductID;
            DataTable dtprd = new DataTable();
            string sql = @"select p.Code,p.Name,pu.id as UnitID,pu.Name,pu.CF
             from TB_ADM_Product p
            inner
             join TB_ADM_ProductVRL vrl on vrl.FK_ProductID = p.id
            left
             join TB_ADM_ProductUnits pu on pu.FK_ProductID = p.id and pu.id = vrl.FK_DefaultSalesUnit 
               where  p.id=" + iprdID + @" ";

            dtprd = DbHelper.FillData(sql);
            if (dtprd.Rows.Count <= 0) { return; }
            DataRow _newRow = Common.dtItems.NewRow();
            _newRow["SlNo"] = Common.dtItems.Rows.Count + 1;
            _newRow["FK_ProductID"] = iprdID;
            if(iUnitID!=0)
            {
                _newRow["FK_UnitID"] = iUnitID;
            }
            else if (dtprd.Rows[0]["UnitID"].ToString().ToInt32() != 0)
            {
                _newRow["FK_UnitID"] = dtprd.Rows[0]["UnitID"].ToString().ToInt32();
            }
            _newRow["Code"] = dtprd.Rows[0]["Code"].ToString();
            _newRow["ProductName"] = dtprd.Rows[0]["Name"].ToString();
            _newRow["ActualPName"] = dtprd.Rows[0]["Name"].ToString();
            _newRow["Qty"] = dcmQty;
            _newRow["FreeQty"] = 0;
            _newRow["OrderStatus"] = (int)ItemOrderStatus.NewOrder;
            if (Common.blnKOTTypeWiseRateSelection)
            {
                int? iRateID = Common.getRateIDFromKotType(lblkottype.Tag.ToString().ToInt32());
                if (iRateID != null)
                {
                    _newRow["FK_RateID"] = iRateID;
                }
                else
                {
                    _newRow["FK_RateID"] = DBNull.Value;
                }
            }
            _newRow["Rate"] = dcmSalesRate;
            _newRow["InclusiveRate"] = dcmSalesRate;
            if (dcmSalesRate == 0)
            {
                _rateHelper.ApplyRates(_newRow);
            }
            _rateHelper.TaxCalculations(_newRow);
            Common.dtItems.Rows.Add(_newRow);
            SplitAddnlDiscountGross(false);
            ChangeGridStatusColor();
            fnRefreshDisplay(_newRow);
           
            SelectLastRow();


        }
        private void AddProducts(int iProductID)
        {
            int iprdID = iProductID;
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
            DataRow _newRow = Common.dtItems.NewRow();
            _newRow["SlNo"] = Common.dtItems.Rows.Count + 1;
            _newRow["FK_ProductID"] = iprdID;
            if (dtprd.Rows[0]["UnitID"].ToString().ToInt32() != 0)
            {
                _newRow["FK_UnitID"] = dtprd.Rows[0]["UnitID"].ToString().ToInt32();
            }
            _newRow["Code"] = dtprd.Rows[0]["Code"].ToString();
            _newRow["ProductName"] = dtprd.Rows[0]["Name"].ToString();
            _newRow["ActualPName"] = dtprd.Rows[0]["Name"].ToString();
            _newRow["Qty"] = 1;
            _newRow["FreeQty"] = 0;
            _newRow["OrderStatus"] = (int)ItemOrderStatus.NewOrder;
            if (Common.blnKOTTypeWiseRateSelection)
            {
                int? iRateID = Common.getRateIDFromKotType(lblkottype.Tag.ToString().ToInt32());
                if (iRateID != null)
                {
                    _newRow["FK_RateID"] = iRateID;
                }
                else
                {
                    _newRow["FK_RateID"] = DBNull.Value;
                }
            }
            _rateHelper.ApplyRates(_newRow);
            _rateHelper.TaxCalculations(_newRow);
            Common.dtItems.Rows.Add(_newRow);
            SplitAddnlDiscountGross(false);
            ChangeGridStatusColor();
            fnRefreshDisplay(_newRow);
            if (Properties.Settings.Default.UnitAndModifierSelectionInAddingItems)
            {
                int iUnitCount = 0;
                sql = "select count(id) from TB_ADM_ProductUnits where FK_ProductID=" + iprdID;
                iUnitCount = DbHelper.ExecuteScalar2(sql).ToInt32();
                int iModifiers = 0;
                sql = "select count(*) from TB_RMS_ProductModifiers where FK_ProductID = " + iprdID;
                iModifiers = DbHelper.ExecuteScalar2(sql).ToInt32();
                if (iUnitCount > 1 || iModifiers > 0)
                {
                    RateSelection(_newRow, ENRateSelectionFocus.Qty);
                }
            }
            SelectLastRow();


        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (Properties.Settings.Default.ServiceChargeAccount != 0 && Properties.Settings.Default.Autoapplyservicecharge)
            {
                dcmServiceChargePercentage = Properties.Settings.Default.ServiceChargePercentage;
                if (dcmServiceChargePercentage == 0)
                {
                    dcmServiceCharge = 0;
                }
                else
                {

                    decimal dcmBillAmount = Common.dtItems.AsEnumerable().Where(x =>
                     x.RowState != DataRowState.Deleted
                    && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                 .Sum(y => y["NetAmount"].ToString().ToDecimal());
                    dcmServiceCharge = dcmBillAmount * dcmServiceChargePercentage / 100;
                }
            }
            if (Common.dtItems == null) { return; }
            if (Common.dtItems.Rows.Count <= 0) { return; }
            bool blnAnyNonCancelledItem = Common.dtItems.AsEnumerable().Where(x =>
            x.RowState != DataRowState.Deleted
            && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled).Any();
            if (!blnAnyNonCancelledItem) { return; }
            lblGross.Value = Common.dtItems.Compute("sum(Amount)", "").ToDecimal();
            foreach (DataRow posDTL in Common.dtItems.Rows)
            {
                if (posDTL.RowState == DataRowState.Deleted) { continue; }
                if (posDTL["FK_ProductID"] != DBNull.Value && posDTL["OrderStatus"].ToString().ToInt32()!=(int)ItemOrderStatus.Cancelled)
                {
                    posDTL["GrossAmount"] = (posDTL["Qty"].ToDecimal() * posDTL["Rate"].ToDecimal()).ToDecimal();
                    posDTL["AddnlDiscPerc"] = txtAddDiscPerc.Value;
                    posDTL["AddnlDiscount"] = posDTL["GrossAmount"].ToDecimal() * posDTL["AddnlDiscPerc"].ToDecimal() / 100;
                    posDTL["AddnlDiscount"] = Math2.Round(posDTL["AddnlDiscount"].ToDecimal(), "N2".Substring(1, 1).ToInt32());
                    _rateHelper.TaxCalculations(posDTL);
                }
            }
            //Adjust round off diff
            if (!blnFromPercentage && blnAnyNonCancelledItem)
            {
                    decimal dcCalculatedTotalDiscount = Common.dtItems.Compute("sum(AddnlDiscount)", "").ToDecimal();
                    decimal dcActualEnteredDiscount = txtAddDisc.Value;
                    decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                    DataRow pdtl = Common.dtItems.AsEnumerable().Where(x =>
                     x.RowState != DataRowState.Deleted
                    && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled).First();
                    if (pdtl != null)
                    {
                        pdtl["AddnlDiscount"] = pdtl["AddnlDiscount"].ToDecimal() + dcDiff;
                        _rateHelper.TaxCalculations(pdtl, false);
                    }
            }
            else
            {
                    decimal dcmAddDiscountAmount = Common.dtItems.AsEnumerable().Where(x =>
                     x.RowState != DataRowState.Deleted
                    && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled
                    ).Sum(y => y["AddnlDiscount"].ToString().ToDecimal());
                    txtAddDisc.Value = dcmAddDiscountAmount;
            }
            CalcGrandTotal();
            dgItems.Refresh();
        }
        private void CalcGrandTotal()
        {
            lblTotalQty.Value = Common.dtItems.AsEnumerable().Where(x =>
              x.RowState != DataRowState.Deleted &&
            x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Qty"].ToString().ToDecimal());
            lblGross.Value=Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Amount"].ToString().ToDecimal());

            decimal dcmSlabDiscount= Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["SlabDiscount"].ToString().ToDecimal());
            decimal dcmSpcialDiscount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["SpcialDiscount"].ToString().ToDecimal());
            decimal dcmAdditionalDiscount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["AddnlDiscount"].ToString().ToDecimal());
            lblTotDiscount.Value = dcmSlabDiscount + dcmSpcialDiscount + dcmAdditionalDiscount;
            decimal dcmCGSTAmount= Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["CGSTAmount"].ToString().ToDecimal());
            decimal dcmSGSTAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["SGSTAmount"].ToString().ToDecimal());
            decimal dcmIGSTAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["IGSTAmount"].ToString().ToDecimal());
            decimal dcmVATAmount= Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["VATAmount"].ToString().ToDecimal());
            decimal dcmTax1Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax1Amount"].ToString().ToDecimal());
            decimal dcmTax2Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax2Amount"].ToString().ToDecimal());
            decimal dcmTax3Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax3Amount"].ToString().ToDecimal());

            lblTotTax.Value = dcmCGSTAmount + dcmSGSTAmount + dcmIGSTAmount + dcmVATAmount + dcmTax1Amount + dcmTax2Amount + dcmTax3Amount;
            lblGrandAmount.Value= Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
               .Sum(y => y["NetAmount"].ToString().ToDecimal());
            lblGrandAmount.Value = lblGrandAmount.Value + dcmServiceCharge + dcmPackingCharge + dcmDeliveryCharge;
            lblGrandAmount.Value = lblGrandAmount.Value + txtAddnlRoundoff.Value;
            Common.dcmCurrentBillAmount = lblGrandAmount.Value;
        }
        private void CalculateAdditionalDiscountPercentage()
        {
            decimal _GTSValue = Common.dtItems.AsEnumerable().Sum(x =>
            x["GrossAmount"].ToDecimal()).ToString().ToDecimal() -
                (Common.dtItems.AsEnumerable()
                .Where(x=> x.RowState != DataRowState.Deleted)
                .Sum(x =>
                x["SlabDiscount"].ToDecimal()).ToString().ToDecimal()
                + Common.dtItems.AsEnumerable()
                .Where(x => x.RowState != DataRowState.Deleted)
                .Sum(x =>  x["SpcialDiscount"].ToDecimal()).ToString().ToDecimal());
            if (_GTSValue == 0) { return; }
            txtAddDiscPerc.Value = Math2.Round(((txtAddDisc.Value * 100) / _GTSValue), 2);
        }

        public void GetSeqNo(string sVno)
        {
            int iSalesTypeID = Properties.Settings.Default.DefaultSalesType;
            int iDepoID = Properties.Settings.Default.DefaultDepo;

            txtVoucherNo.Text = Common.getSequenceNo((int)ENMVMTTransactionType.RMSKOT, iSalesTypeID, iDepoID, sVno, Common.iCurrentFinancialPeriodID);
            if(txtVoucherNo.Text=="")
            {
                txtVoucherNo.Text = "SI1";
            }
            string sql = "";
            string sResult = "";
            if (Properties.Settings.Default.ResetTockenNumberDaily)
            {
                sql = @"select max(isnull(TockenNumber," + Properties.Settings.Default.StartingTockenNumber + @"))+1 AS MaxTockenNumber from TB_RMS_KOTHDR
                where convert(date,VoucherDate)='" + dtVoucherDate.Value.ToString("yyyyMMdd") + "'";
                sResult = DbHelper.ExecuteScalar2(sql);   
            }
            else
            {
                sql = @"select max(isnull(TockenNumber," + Properties.Settings.Default.StartingTockenNumber + @"))+1 AS MaxTockenNumber from TB_RMS_KOTHDR ";
                sResult = DbHelper.ExecuteScalar2(sql);
            }
            if (sResult != "")
            {
                txttockenNumber.Text = sResult;
            }
            else
            {
                txttockenNumber.Text = Properties.Settings.Default.StartingTockenNumber;
            }
        }
        private bool KOTTypeBasedValidation(int _kottype)
        {
            if (_kottype ==(int) ENMVKOTType.Dinein)
            {
                if (lbltablename.Tag.ToString() == "")
                {
                    TableSelectionView frmTable = new TableSelectionView(ihdrid);
                    if (frmTable.ShowDialog() == DialogResult.OK)
                    {
                        lbltablename.Tag = frmTable.SelectedTableID;
                        lbltablename.Text = frmTable.SelectedTableName;
                        lblnoofguests.Text = frmTable.iNoofChairs.ToString();
                    }

                }
                if (lbltablename.Tag.ToString() == "")
                {
                    AnimatedMsgBox.Show("Table must be selected for Dine In!");
                    return false;

                }
                if (lblnoofguests.Text == "0")
                {
                    AnimatedMsgBox.Show("Must enter No of guestes for Dine In!");
                    return false;
                }

            }
            else if (_kottype == (int)ENMVKOTType.TakeAway)
            {
                if (entDriveThruDetails.MobileNo.Trim() == "")
                {
                    SelectDriveThruDetails(ENMVKOTType.TakeAway);
                   
                }
                if (Properties.Settings.Default.ServiceProviderSelectiononMakeBill && isBilled && btnCustomer.Tag.ToString().ToInt32() == Properties.Settings.Default.DefaultCashAccount)
                {
                    SelectServiceProvider();
                }
                if (lblmobilenumber.Text.Trim() == "")
                {
                    AnimatedMsgBox.Show("Mobile No must be entered for Take Away!");
                    return false;
                }
            }
            else if (_kottype == (int)ENMVKOTType.Delivery)
            {
                if (entDeliveryDetails.sLocation.Trim() == "")
                {
                    SelectDeliveryDetails();
                }
                if (entDeliveryDetails.sLocation.Trim() == "")
                {
                    AnimatedMsgBox.Show("Delivery details ( Location ) must enter for Delivery!");
                    return false;
                }
                if(isBilled && btnCustomer.Tag.ToString().ToInt32()==Properties.Settings.Default.DefaultCashAccount)
                {
                    SelectServiceProvider();
                }
                if (isBilled && entDeliveryDetails.iDeliveryMan == 0)
                {
                    SelectDeliveryMan();
                    if (entDeliveryDetails.iDeliveryMan == 0)
                    {
                        AnimatedMsgBox.Show("Must select delivery man for Delivery!");
                        return false;
                    }
                }


            }
            else if (_kottype == (int)ENMVKOTType.DriveThru)
            {
                if (entDriveThruDetails.MobileNo.Trim() == "")
                {
                    SelectDriveThruDetails(ENMVKOTType.DriveThru);
                }
                if (entDriveThruDetails.MobileNo.Trim() == "")
                {
                    AnimatedMsgBox.Show("Drive Thru details ( Mobile No ) must entered!");
                    return false;
                }
                if (entDriveThruDetails.VehicleNo.Trim() == "")
                {
                    AnimatedMsgBox.Show("Drive Thru details ( Vehicle No ) must entered!");
                    return false;
                }
            }
            return true;
        }
        private bool ValidateVoucher()
        {
            if (txtVoucherNo.Text.Trim() == "") { AnimatedMsgBox.Show("Voucher No can't be blank!");txtVoucherNo.Focus();return false; }
            if(!blnNewRecord)
            {
                if(!Common.blnUsrUpdateOrder && !isBilled)
                {
                    MessageBox.Show("You don't have privilege to update order!");
                    return false;
                }
            }
            if(lblwaiter.Text.Trim()=="") 
            {
                SelectWaiter();
                if(lblwaiter.Text.Trim() == "")
                {
                    AnimatedMsgBox.Show("Waiter must be selected!"); return false;
                }
            }
            if (btnCustomer.Tag.ToString().Trim() == "") { AnimatedMsgBox.Show("Customer must be selected!"); return false; }
            if (Common.dtItems.Rows.Count <= 0) { AnimatedMsgBox.Show("Atleast one row must be entred in grid!"); return false; }
            if (lblkottype.Tag == null || lblkottype.Tag.ToString().Trim() == "0") 
            {
                SelectKOTType();
                if(lblkottype.Tag == null || lblkottype.Tag.ToString().Trim() == "0")
                {
                    AnimatedMsgBox.Show("Order Type must be selected!"); return false;
                }
            }
            if (!KOTTypeBasedValidation(lblkottype.Tag.ToString().ToInt32()))
            {
                return false;
            }
            if (Properties.Settings.Default.DefaultDepo == 0) 
            { 
                AnimatedMsgBox.Show("Must set default depo!");
                lblkottype.Tag = "";
                lblkottype.Text = "";
                return false; 
            }
            
            return true;
        }
        private bool SaveOrder()
        {
            
            if (!ValidateVoucher()) { return false; }

            if (!blnNewRecord && isBilled && Properties.Settings.Default.ProductionWhileSelling)
            {
                DeleteBundle();
            }

            if (blnNewRecord)
            {
                GetSeqNo("");
            }
            SqlCommand cmd;
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                   
                    string sql = "";
                    string sqlFields = "", sqlValues = "";
                    if (isBilled)
                    {
                        PostVoucher(_trans);
                        RevertInventory(_trans);
                        SaveInventory(_trans);

                    }
                    
                    if (blnNewRecord)
                    {
                        //GetSeqNo("");
                        sqlFields = "iVersion,"; sqlValues = "'1',";
                        sqlFields += "cAction,"; sqlValues += "'A',";
                        sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                        sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                        sqlFields += "ContextID,"; sqlValues += "1,";
                        sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                        sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                        sqlFields += "VoucherNo,"; sqlValues += "'" + txtVoucherNo.Text + "',";
                        sqlFields += "VoucherDate,"; sqlValues += "'" + dtVoucherDate.Value.ToString("yyyyMMdd HH:mm:ss") + "',";
                        sqlFields += "FK_DepoBranchID,"; sqlValues += +Properties.Settings.Default.DefaultDepo + ",";
                        sqlFields += "FK_CashAccountID,"; sqlValues += +btnCustomer.Tag.ToString().ToInt32() + ",";
                        sqlFields += "FK_SalesAccountID,"; sqlValues += +Properties.Settings.Default.DefaultSalesAccount + ",";
                        sqlFields += "FK_CurrencyHDRID,"; sqlValues += +Common.iCurrencyID + ",";
                        sqlFields += "ExRate,"; sqlValues += "1,";
                        sqlFields += "PartyName,"; sqlValues += "'',";
                        sqlFields += "Remarks,"; sqlValues += "'',";
                        sqlFields += "FK_SalesType,"; sqlValues += +Properties.Settings.Default.DefaultSalesType + ",";
                        sqlFields += "FK_MVKOTType,"; sqlValues += +lblkottype.Tag.ToString().ToInt32() + ",";
                        sqlFields += "AddnlDiscountPerc,"; sqlValues += +txtAddDiscPerc.Value + ",";
                        sqlFields += "AddnlDiscount,"; sqlValues += +txtAddDisc.Value + ",";
                        sqlFields += "GrandTotal,"; sqlValues += +lblGrandAmount.Value + ",";
                        sqlFields += "AddnlRoundoff,"; sqlValues += +txtAddnlRoundoff.Value + ",";
                        sqlFields += "Cancelled,"; sqlValues += "0,";
                        sqlFields += "FK_WaiterID,"; sqlValues += lblwaiter.Tag.ToString().ToInt32() + ",";
                        sqlFields += "MobileNumber,"; sqlValues += "'" + lblmobilenumber.Text + "',";
                        sqlFields += "CardNumber,"; sqlValues += "'',";
                        sqlFields += "CashReceivedAmount,"; sqlValues += "0,";
                        sqlFields += "FK_SessionID,"; sqlValues += Common.iSessionID + ",";
                        sqlFields += "PartyBalance,"; sqlValues += "0,";
                        sqlFields += "FinancialPeriodID,"; sqlValues += Common.iCurrentFinancialPeriodID + ",";
                        sqlFields += "Note1,"; sqlValues += "'" + txtspecialNote.Text + "',";
                        sqlFields += "Note2,"; sqlValues += "'',";
                        sqlFields += "Note3,"; sqlValues += "'',";
                        sqlFields += "Note4,"; sqlValues += "'',";
                        sqlFields += "Note5,"; sqlValues += "'',";
                        sqlFields += "DeliveryAddress2,"; sqlValues += "'" + entDeliveryDetails.sRoad + "',";
                        sqlFields += "DeliveryAddress3,"; sqlValues += "'" + entDeliveryDetails.sBuilding + "',";
                        sqlFields += "DeliveryAddress4,"; sqlValues += "'" + entDeliveryDetails.sFlat + "',";
                        sqlFields += "Complimentary,"; sqlValues += (chkcomplimentary.Checked?1:0) + ",";
                        sqlFields += "TockenNumber,"; sqlValues += "'" + txttockenNumber.Text + "',";
                        
                        if (iVoucherHDRID != 0 && isBilled)
                        {
                            sqlFields += "FK_VoucherHDRID,"; sqlValues += iVoucherHDRID + ",";
                        }
                        if (iPaymentVoucherHDRID != 0 && isBilled)
                        {
                            sqlFields += "FK_PaymentVoucherHDRID,"; sqlValues += iPaymentVoucherHDRID + ",";
                        }
                        if(iSalesManCommissionVoucherHDRID!=0 && isBilled)
                        {
                            sqlFields += "FK_SalesManCommissionVoucherHDRID,"; sqlValues += iSalesManCommissionVoucherHDRID + ",";
                        }
                        sqlFields += "BilledStatus,"; sqlValues += +(isBilled ? 1 : 0) + ",";
                        sqlFields += "isHolded,"; sqlValues += +(isHolded ? 1 : 0) + ",";
                        if (lbltablename.Tag.ToString().Trim() != "")
                        {
                            sqlFields += "FK_TableID,"; sqlValues += lbltablename.Tag.ToString() + ",";
                            
                        }
                        sqlFields += "DeliveryCustomerName,"; sqlValues += "'" + entDeliveryDetails.sCustomerName + "',";
                        sqlFields += "DeliveryMobileNumber,"; sqlValues += "'" + entDeliveryDetails.sMobileNumber + "',";
                        sqlFields += "DeliveryAddress,"; sqlValues += "'" + entDeliveryDetails.sAddress + "',";
                        sqlFields += "DeliveryLocation,"; sqlValues += "'" + entDeliveryDetails.sLocation + "',";
                        if (entDeliveryDetails.iDeliveryMan != 0)
                        {
                            sqlFields += "DeliveryMan,"; sqlValues += entDeliveryDetails.iDeliveryMan + ",";
                        }
                        sqlFields += "ServiceCharge,"; sqlValues +=  dcmServiceCharge + ",";
                        sqlFields += "ServiceChargePercentage,"; sqlValues += dcmServiceChargePercentage + ",";

                        sqlFields += "PackingCharge,"; sqlValues += dcmPackingCharge + ",";
                        sqlFields += "PackingChargePercentage,"; sqlValues += dcmPackingChargePercentage + ",";

                        sqlFields += "DeliveryCharge,"; sqlValues += dcmDeliveryCharge + ",";
                        sqlFields += "DeliveryChargePercentage,"; sqlValues += dcmDeliveryChargePercentage + ",";

                        sqlFields += "VehicleName,"; sqlValues += "'" + entDriveThruDetails.VehicleName + "',";
                        sqlFields += "VehicleNo,"; sqlValues += "'" + entDriveThruDetails.VehicleNo + "',";
                        sqlFields += "VehicleMobileNo,"; sqlValues += "'" + entDriveThruDetails.MobileNo + "',";

                        sqlFields += "NoofSeats"; sqlValues += lblnoofguests.Text.ToInt32() + "";
                        sql = "insert into TB_RMS_KOTHDR (" + sqlFields + ") values(" + sqlValues + ")";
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
                        object objResult= cmd.ExecuteScalar();
                        if(objResult!=null)
                        {
                            ihdrid = objResult.ToString().ToInt32();
                        }
                    }
                    else
                    {
                      
                        ihdrid = txtVoucherNo.Tag.ToString().ToInt32();

                        sqlFields = "set iVersion=iVersion+1"; sqlFields += ",ModifiedDate=getdate()";
                        sqlFields += ",LoginUserID=" + Common.iCurrentUserID; sqlFields += ",VoucherNo='" + txtVoucherNo.Text + "'";
                        sqlFields += ",VoucherDate='" + dtVoucherDate.Value.ToString("yyyyMMdd HH:mm:ss") + "'";
                        sqlFields += ",FK_DepoBranchID=" + Properties.Settings.Default.DefaultDepo;
                        sqlFields += ",FK_CashAccountID=" + btnCustomer.Tag.ToString().ToInt32();
                        sqlFields += ",FK_SalesAccountID=" + Properties.Settings.Default.DefaultSalesAccount;
                        sqlFields += ",FK_CurrencyHDRID=" + Common.iCurrencyID;
                        sqlFields += ",ExRate=1"; sqlFields += ",PartyName=''";
                        sqlFields += ",Remarks=''"; sqlFields += ",FK_SalesType=" + Properties.Settings.Default.DefaultSalesType;
                        sqlFields += ",FK_MVKOTType=" + lblkottype.Tag.ToString().ToInt32();
                        sqlFields += ",AddnlDiscountPerc=" + txtAddDiscPerc.Value;
                        sqlFields += ",AddnlDiscount=" + txtAddDisc.Value;
                        sqlFields += ",GrandTotal=" + lblGrandAmount.Value;
                        sqlFields += ",Complimentary=" + (chkcomplimentary.Checked ? 1 : 0);

                        sqlFields += ",AddnlRoundoff=" + txtAddnlRoundoff.Value; sqlFields += ",Cancelled=0";
                        sqlFields += ",FK_WaiterID=" + lblwaiter.Tag.ToString().ToInt32();
                        sqlFields += ",MobileNumber='" + lblmobilenumber.Text + "'"; sqlFields += ",CardNumber=''";
                        if (iVoucherHDRID != 0 && isBilled)
                        {
                            sqlFields += ",FK_VoucherHDRID=" + iVoucherHDRID;
                        }
                        if (iPaymentVoucherHDRID != 0 && isBilled)
                        {
                            sqlFields += ",FK_PaymentVoucherHDRID=" + iPaymentVoucherHDRID;
                        }
                        if (iSalesManCommissionVoucherHDRID != 0 && isBilled)
                        {
                            sqlFields += ",FK_SalesManCommissionVoucherHDRID=" + iSalesManCommissionVoucherHDRID;
                        }

                        sqlFields += ",CashReceivedAmount=0"; sqlFields += ",PartyBalance=0";
                        sqlFields += ",FinancialPeriodID=" + Common.iCurrentFinancialPeriodID;
                        sqlFields += ",Note1='" + txtspecialNote.Text + "'"; sqlFields += ",Note2=''"; sqlFields += ",Note3=''";
                        sqlFields += ",Note4=''"; sqlFields += ",Note5=''";
                        sqlFields += ",BilledStatus=" + (isBilled ? 1 : 0);
                        sqlFields += ",isHolded=" + (isHolded ? 1 : 0);

                        if (lbltablename.Tag.ToString().Trim() != "")
                        {
                            sqlFields += ",FK_TableID=" + lbltablename.Tag.ToString().ToInt32();
                        }
                        sqlFields += ",DeliveryCustomerName='" + entDeliveryDetails.sCustomerName + "'";
                        sqlFields += ",DeliveryMobileNumber='" + entDeliveryDetails.sMobileNumber + "'";
                        sqlFields += ",DeliveryAddress='" + entDeliveryDetails.sAddress + "'";
                        sqlFields += ",DeliveryLocation='" + entDeliveryDetails.sLocation + "'";
                        if (entDeliveryDetails.iDeliveryMan != 0)
                        {
                            sqlFields += ",DeliveryMan=" + entDeliveryDetails.iDeliveryMan;
                        }
                        sqlFields += ",ServiceCharge=" + dcmServiceCharge ;
                        sqlFields += ",PackingCharge=" + dcmPackingCharge;
                        sqlFields += ",DeliveryCharge=" + dcmDeliveryCharge;

                        sqlFields += ",ServiceChargePercentage=" + dcmServiceChargePercentage;
                        sqlFields += ",PackingChargePercentage=" + dcmPackingChargePercentage;
                        sqlFields += ",DeliveryChargePercentage=" + dcmDeliveryChargePercentage;

                        sqlFields += ",VehicleName='" + entDriveThruDetails.VehicleName + "'";
                        sqlFields += ",VehicleNo='" + entDriveThruDetails.VehicleNo + "'";
                        sqlFields += ",VehicleMobileNo='" + entDriveThruDetails.MobileNo + "'";
                        sqlFields += ",TockenNumber='" + txttockenNumber.Text + "'";
                        
                        sql = "update TB_RMS_KOTHDR " + sqlFields + " where id=" + ihdrid;
                        cmd = new SqlCommand(sql, conn);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();
                    }
                    sql = "delete from TB_RMS_KOTDTL WHERE FK_RMSKOTHDRID=" + ihdrid;
                    cmd = new SqlCommand(sql, conn);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    foreach (DataRow drow in Common.dtItems.Rows)
                    {
                        if (drow.RowState == DataRowState.Deleted) { continue; }
                        if (drow["FK_ProductID"] != DBNull.Value)
                        {
                            if (drow.RowState==DataRowState.Unchanged || drow.RowState == DataRowState.Added || drow.RowState == DataRowState.Modified)
                            {
                                if (drow["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled) 
                                {
                                    sqlFields = "ModifiedDate,"; sqlValues = "getdate(),";
                                    sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                                    sqlFields += "SlNo,"; sqlValues += +drow["SlNo"].ToString().ToInt32() + ",";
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
                                    sql = "insert into TB_RMS_KOTDTLCancelled(" + sqlFields + ") values(" + sqlValues + ")";
                                    cmd = new SqlCommand(sql, conn);
                                    cmd.CommandType = CommandType.Text;
                                    cmd.CommandTimeout = 0;
                                    cmd.Transaction = _trans;
                                    cmd.ExecuteNonQuery();
                                    continue; 
                                
                                }
                                sqlFields = "ModifiedDate,"; sqlValues = "getdate(),";
                                sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                                sqlFields += "SlNo,"; sqlValues += +drow["SlNo"].ToString().ToInt32() + ",";
                                sqlFields += "FK_RMSKOTHDRID,"; sqlValues += +ihdrid + ",";
                                sqlFields += "FK_ProductID,"; sqlValues += +drow["FK_ProductID"].ToString().ToInt32() + ",";
                                if (drow["FK_UnitID"] != DBNull.Value)
                                {
                                    sqlFields += "FK_UnitID,"; sqlValues += + drow["FK_UnitID"].ToString().ToInt32() + ",";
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

                                int idtlid = 0;
                                sql = " select SCOPE_IDENTITY()";
                                cmd = new SqlCommand(sql, conn);
                                cmd.CommandType = CommandType.Text;
                                cmd.Transaction = _trans;
                                cmd.CommandTimeout = 0;
                                object objResult = cmd.ExecuteScalar();
                                if (objResult != null)
                                {
                                    idtlid = objResult.ToString().ToInt32();
                                }
                                if (isBilled && Properties.Settings.Default.ProductionWhileSelling)
                                {
                                    MakeBundle(drow, _trans, idtlid);
                                }
                            }
                        }
                    }

                    sql = "delete from TB_RMS_RMSPayment where FK_KOTHDRID=" + ihdrid;
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    foreach (RMSPayment pay in entRMSPayments)
                    {
                        ///Cash Pay
                        RMSPayment _cashPayment = pay.isCash == true ? pay : null;
                        if (_cashPayment != null)
                        {
                            sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                FK_KOTHDRID,isCash,InstrumentNo,Payment,FK_AccountID,TenderedAmount)
                        values(" + _cashPayment.LocationID + "," + _cashPayment.LoginUserID + "," + _cashPayment.FinancialPeriodID
                            + "," + ihdrid + ",1,''," + _cashPayment.Payment + "," + _cashPayment.FK_AccountID + "," + _cashPayment.TenderedAmount + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }

                        ///Card Pay
                        RMSPayment _cardPayment = pay.InstrumentTypeID == (int)ENMVInstrumentType.CreditCard ? pay : null;
                        if (_cardPayment != null)
                        {
                            sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                FK_KOTHDRID,isCash,FK_MVInstrumentTypeID,InstrumentNo,FK_MVCardType,Payment,FK_AccountID)
                        values(" + _cardPayment.LocationID + "," + _cardPayment.LoginUserID + "," + _cardPayment.FinancialPeriodID
                            + "," + ihdrid + ",0," + _cardPayment.InstrumentTypeID + ",'" + _cardPayment.InstrumentNo + "',"
                            + _cardPayment.MVCardTypeID + ","
                            + _cardPayment.Payment + "," + _cardPayment.FK_AccountID + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }

                        ///Ewallet Pay
                        RMSPayment _ewalletpayment = pay.InstrumentTypeID == (int)ENMVInstrumentType.EWallet ? pay : null;
                        if (_ewalletpayment != null)
                        {
                            sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                FK_KOTHDRID,isCash,FK_MVInstrumentTypeID,InstrumentNo,Payment,FK_AccountID)
                        values(" + _ewalletpayment.LocationID + "," + _ewalletpayment.LoginUserID + "," + _ewalletpayment.FinancialPeriodID
                            + "," + ihdrid + ",0," + _ewalletpayment.InstrumentTypeID + ",'" + _ewalletpayment.InstrumentNo + "',"
                            + _ewalletpayment.Payment + "," + _ewalletpayment.FK_AccountID + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }

                        ///Online Banking Pay
                        RMSPayment _onlineBankingpayment = pay.InstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking ? pay : null;
                        if (_onlineBankingpayment != null)
                        {
                            sql = @"insert into TB_RMS_RMSPayment(LocationID,LoginUserID,FinancialPeriodID,
                                FK_KOTHDRID,isCash,FK_MVInstrumentTypeID,InstrumentNo,Payment,FK_AccountID)
                        values(" + _onlineBankingpayment.LocationID + "," + _onlineBankingpayment.LoginUserID + "," + _onlineBankingpayment.FinancialPeriodID
                            + "," + ihdrid + ",0," + _onlineBankingpayment.InstrumentTypeID + ",'" + _onlineBankingpayment.InstrumentNo + "',"
                            + _onlineBankingpayment.Payment + "," + _onlineBankingpayment.FK_AccountID + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }
                    }


                    sql = "update TB_RMS_Table set Booked=0 where id=" + lbltablename.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql= "update TB_RMS_Booking set Status=0 where FK_TableID=" + lbltablename.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);

                    int icancelledcount= Common.dtItems.AsEnumerable().Where(x => x.RowState!=DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                        .ToList().Count;
                    int itotalrowcount = Common.dtItems.Rows.Count;
                    if(icancelledcount==itotalrowcount && isBilled==false) // Delete Order
                    {
                        sql = "delete from TB_RMS_KOTDTL where FK_RMSKOTHDRID=" + ihdrid;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_RMS_KOTHDR where id=" + ihdrid;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_RMS_RMSPayment where FK_KOTHDRID=" + ihdrid;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                    }



                    _trans.Commit();
                    if (!Properties.Settings.Default.removesavingandupdatemessage)
                    {
                        if (blnNewRecord)
                        {
                            AnimatedMsgBox.Show("Data Saved...");
                        }
                        else
                        {
                            AnimatedMsgBox.Show("Data Updated...");
                        }
                    }
                    return true;

                }
                catch (Exception ex)
                {
                    _trans.Rollback();
                    MessageBox.Show(ex.Message);
                    if(ex.InnerException!=null)
                    {
                        MessageBox.Show(ex.InnerException.Message);
                        MessageBox.Show(ex.StackTrace);
                    }

                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void RevertInventory(SqlTransaction _trans)
        {
            string sql = @"select hdr.VoucherDate, hdr.FK_DepoBranchID,dtl.FK_ProductID,isnull(dtl.FK_BatchID,0) as FK_BatchID
            ,dtl.FK_UnitID,dtl.Qty
            ,isnull(dtl.FreeQty ,0) as FreeQty
            ,isnull(pu.cf,1) as cf,hdr.VoucherDate from TB_RMS_KOTHDR hdr
            inner join TB_RMS_KOTDTL dtl on hdr.id=dtl.FK_RMSKOTHDRID
            left join TB_ADM_ProductUnits pu on pu.id=dtl.FK_UnitID AND pu.FK_ProductID=dtl.FK_ProductID
            where hdr.BilledStatus=1 and hdr.id=" + ihdrid;
            DataTable dt = new DataTable();
            dt= DbHelper.FillData(sql,_trans);
            int iProductID, iDepoID;
            int iBatchID;
            decimal dcmStock = 0;
            decimal dcmCF = 1;
            foreach(DataRow drow in dt.Rows)
            {
                iProductID = drow["FK_ProductID"].ToString().ToInt32();
                iDepoID = drow["FK_DepoBranchID"].ToString().ToInt32();
                iBatchID = drow["FK_BatchID"].ToString().ToInt32();
                dcmCF= drow["cf"].ToString().ToDecimal();
                dcmCF = dcmCF == 0 ? 1 : dcmCF;
                sql = @"select id from TB_ANI_Inventory where FK_DepoID=" + iDepoID + @" 
                        AND FK_ProductID=" + iProductID + @"
                        and LocationID=" + Common.iCurrentBranchID + @"               
                        AND isnull(FK_BatchID,0)=" + iBatchID + @" AND FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + @" 
                    AND CONVERT(date, InvDate)='" + drow["VoucherDate"].ToString().ToDateTime().ToString("yyyyMMdd") + "'" ;
                string sInvID = DbHelper.ExecuteScalar2(sql,_trans);
                if(sInvID!="")
                {
                    dcmStock = (drow["Qty"].ToString().ToDecimal() + drow["FreeQty"].ToString().ToDecimal())* dcmCF;
                    sql = "update TB_ANI_Inventory set Stock=Stock+" + dcmStock + " where FK_DepoID=" + iDepoID + " AND FK_ProductID=" + iProductID + @"
                        and LocationID=" + Common.iCurrentBranchID + @"
                        AND isnull(FK_BatchID,0)=" + iBatchID + @" AND FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + @" 
                        AND CONVERT(date, InvDate)='" + drow["VoucherDate"].ToString().ToDateTime().ToString("yyyyMMdd") + "'";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
            }
        }
        private void SaveInventory(SqlTransaction _trans)
        {
            string sql = "";
            int iProductID, iDepoID;
            decimal dcmStock;
            decimal dcmCF=1;
            int iUnitID = 0;
            iDepoID = Properties.Settings.Default.DefaultDepo;
            foreach (DataRow drow in Common.dtItems.Rows)
            {
                if (drow.RowState == DataRowState.Deleted) { continue; }
                if (drow["FK_ProductID"] == DBNull.Value) { continue; }
                
                iProductID = drow["FK_ProductID"].ToString().ToInt32();
                iUnitID = drow["FK_UnitID"].ToString().ToInt32();
                sql = @"select id from TB_ANI_Inventory where 
                        FK_DepoID=" + iDepoID + " AND FK_ProductID=" + iProductID + @"
                        and LocationID=" + Common.iCurrentBranchID + @"               
                        AND isnull(FK_BatchID,0)=0 AND FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + @" 
                    AND CONVERT(date, InvDate)='" + dtVoucherDate.Value.ToString("yyyyMMdd") + "'";
                string sInvID = DbHelper.ExecuteScalar2(sql,_trans);
                dcmCF = Common.getCFFromProductUnit(iProductID, iUnitID,_trans);
                dcmCF = dcmCF == 0 ? 1 : dcmCF;
                dcmStock = (drow["Qty"].ToString().ToDecimal() + drow["FreeQty"].ToString().ToDecimal())*dcmCF;
                dcmStock = dcmStock * -1;
                if (sInvID!="")
                {
                    sql = "update TB_ANI_Inventory set Stock=Stock+" + dcmStock + " where FK_DepoID=" + iDepoID  + @" 
                        AND FK_ProductID=" + iProductID + @"
                        and LocationID=" + Common.iCurrentBranchID + @"
                        AND isnull(FK_BatchID,0)=0 AND FK_TransactionTypeID=" + (int)ENMVMTTransactionType.RMSKOT + @" 
                        AND CONVERT(date, InvDate)='" + dtVoucherDate.Value.ToString("yyyyMMdd") + "'";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
                else
                {
                    SqlParameter parContextID = new SqlParameter("ContextID", (int)EnContextID.ANI_Sales);
                    SqlParameter parLoginUserID = new SqlParameter("LoginUserID", Common.iCurrentUserID);
                    SqlParameter parLocationID = new SqlParameter("LocationID", Common.iCurrentBranchID);
                    SqlParameter parInvDate = new SqlParameter("InvDate", dtVoucherDate.Value);
                    SqlParameter parDepo = new SqlParameter("FK_DepoID", Properties.Settings.Default.DefaultDepo);
                    SqlParameter parProductID = new SqlParameter("FK_ProductID", iProductID);
                    SqlParameter parBatchID = new SqlParameter("FK_BatchID", SqlDbType.Int);
                    parBatchID.Value = 0;
                    SqlParameter parUserType1 = new SqlParameter("UserType1", "");
                    SqlParameter parUserType2 = new SqlParameter("UserType2", "");
                    SqlParameter parUserType3 = new SqlParameter("UserType3", "");
                    SqlParameter parUserType4 = new SqlParameter("UserType4", "");
                    SqlParameter parTransTypeID = new SqlParameter("FK_TransactionTypeID", (int)ENMVMTTransactionType.RMSKOT);
                    SqlParameter parSupplierID = new SqlParameter("FK_SupplierAccountID",SqlDbType.Int);
                    parSupplierID.Value = 0;
                    SqlParameter parStock = new SqlParameter("Stock", dcmStock);
                    List<SqlParameter> _sqlParameters = new List<SqlParameter>();
                    _sqlParameters.Add(parContextID); _sqlParameters.Add(parLoginUserID);
                    _sqlParameters.Add(parLocationID); _sqlParameters.Add(parInvDate);
                    _sqlParameters.Add(parDepo); _sqlParameters.Add(parProductID);
                    _sqlParameters.Add(parBatchID); _sqlParameters.Add(parUserType1);
                    _sqlParameters.Add(parUserType2); _sqlParameters.Add(parUserType3);
                    _sqlParameters.Add(parUserType4); _sqlParameters.Add(parTransTypeID);
                    _sqlParameters.Add(parSupplierID); _sqlParameters.Add(parStock);
                    DbHelper.ExecuteProcedure("spInsertInventory", _sqlParameters, _trans);

                }
            }
        }
        private bool DeleteSales()
        {
            if (blnNewRecord) { return false; }
            if(isBilled)
            {
                if(!Common.blnUsrDeleteBill)
                {
                    AnimatedMsgBox.Show("You don't have privilege to delete bill!");
                    return false;
                }
            }
            else
            {
                if(!Common.blnUsrDeleteOrder)
                {
                    AnimatedMsgBox.Show("You don't have privilege to delete order!");
                    return false;
                }
            }
            if (AnimatedMsgBox.Show("Are you sure to delete " + (isBilled ? "Invoice" : "Order") + " ?"
                , "RMS", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.No)
            {
                return false;
            }
            if (isBilled && Properties.Settings.Default.ProductionWhileSelling)
            {
                DeleteBundle();
            }
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = "";
                    if (isBilled)
                    {
                        
                        RevertInventory(_trans);
                        // Delete Account Posting
                        sql = "Update TB_RMS_KOTHDR set FK_VoucherHDRID=null,FK_PaymentVoucherHDRID=null where id=" + ihdrid;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        // Delete Posting
                        sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_ANI_VoucherHDR where id=" + iVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        // Delete Payments
                        sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iPaymentVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_ANI_VoucherHDR where id=" + iPaymentVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_RMS_RMSPayment where FK_KOTHDRID=" + ihdrid;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        // Delete Sales Man Commission
                        sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iSalesManCommissionVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        sql = "delete from TB_ANI_VoucherHDR where id=" + iSalesManCommissionVoucherHDRID;
                        DbHelper.ExecuteNonQuery(sql, _trans);
                      

                    }
                    sql = "delete from TB_RMS_KOTDTL where FK_RMSKOTHDRID=" + txtVoucherNo.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql = "delete from TB_RMS_KOTHDR where id=" + txtVoucherNo.Tag.ToString().ToInt32();
                    DbHelper.ExecuteNonQuery(sql, _trans);
                  
                    _trans.Commit();
                    AnimatedMsgBox.Show((isBilled ? "Invoice" : "Order") + " Deleted ","RMS");
                    return true;
                }
                catch (Exception ex)
                {
                    _trans.Rollback();
                    AnimatedMsgBox.Show(ex.Message,"RMS");
                    return false;
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void ChangeGridStatusColor()
        {
            if (!Properties.Settings.Default.GridStatusColor) { return; }
            foreach (DataGridViewRow grow in dgItems.Rows)
            {
                DataRowView drow = (DataRowView)grow.DataBoundItem;
                if (drow == null)
                    continue;

                if (drow.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.NewOrder)
                {
                    grow.DefaultCellStyle.BackColor = Properties.Settings.Default.Newordercolor;
                }
                else if (drow.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.PrintedToKitchen)
                {
                    grow.DefaultCellStyle.BackColor = Properties.Settings.Default.PrintedItemColor;
                }
                else if (drow.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                {
                    grow.DefaultCellStyle.BackColor = Properties.Settings.Default.CancelledItemColor;
                }
            }
        }
        public static string GetKSAEncriptedText(string BranchName, string VATNO, DateTime InvDate, decimal NetTotal, decimal VatTotal)
        {
            string rt = Convert.ToString(Convert.ToChar(1)) + Convert.ToString(Convert.ToChar(BranchName.Length)) + BranchName +
                Convert.ToString(Convert.ToChar(2)) + Convert.ToString(Convert.ToChar(VATNO.Length)) + VATNO + Convert.ToString(Convert.ToChar(3)) + Convert.ToString(Convert.ToChar(InvDate.ToString("yyyy-MM-dd HH:mm:ss").Length)) +

                InvDate.ToString("yyyy-MM-dd HH:mm:ss") + Convert.ToString(Convert.ToChar(4)) + Convert.ToString(Convert.ToChar(NetTotal.ToString("N2").Length)) +
                 NetTotal.ToString("N2") + Convert.ToString(Convert.ToChar(5)) + Convert.ToString(Convert.ToChar(VatTotal.ToString("N2").Length)) + VatTotal.ToString("N2")
                ;
            return Base64Encode(rt);
        }
        public static string Base64Encode(string text)
        {
            var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(text);
            return System.Convert.ToBase64String(plainTextBytes);
        }
        private void PrintBill()
        {
            if (!Common.blnUsrPrintBill)
            {
                AnimatedMsgBox.Show("You don't have privilege to print bill!");
                return;
            }
            string sQrPath = "";
            if (Common.blnQRCodeWhilePrinting)
            {
                string sTransChar = "KOT";
                string scode = GetKSAEncriptedText(Common.sCompanyName, Common.sVatNumber, dtVoucherDate.Value, lblGrandAmount.Value, lblTotTax.Value);
                sQrPath =Common.GenerateQrCode(scode, sTransChar + ihdrid);
            }

            InitTable();
            AddToPrintDataTable();
            string sPrinterName = "";
            string sPrintFormat = "";
            if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Dinein)
            {
                sPrinterName = Properties.Settings.Default.DineinPrinter;
                sPrintFormat = Properties.Settings.Default.DineInPrintFile;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
            {
                sPrinterName = Properties.Settings.Default.TakeAwayPrinter;
                sPrintFormat = Properties.Settings.Default.TakeAwayPrintFile;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
            {
                sPrinterName = Properties.Settings.Default.DeliveryPrinter;
                sPrintFormat = Properties.Settings.Default.DeliveryPrintFile;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
            {
                sPrinterName = Properties.Settings.Default.DriveThruPrinter;
                sPrintFormat = Properties.Settings.Default.DriveThruPrintFile;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.QuickServe)
            {
                sPrinterName = Properties.Settings.Default.QuickServePrinter;
                sPrintFormat = Properties.Settings.Default.QuickServePrintFile;
            }
            if(sPrintFormat.Trim()=="")
            {
                AnimatedMsgBox.Show("You must set print format for " + lblkottype.Text);
                return;
            }
            if (entRMSPayments.Count > 0 && Properties.Settings.Default.paymentprintformat.Trim()!="")
            {
                sPrintFormat = Properties.Settings.Default.paymentprintformat;
            }
            PrintDataTable(DataTbl, "", sPrinterName, sPrintFormat, sQrPath);
            
        }
        private void PrintOrder()
        {
            if (!Common.blnUsrPrintOrder)
            {
                AnimatedMsgBox.Show("You don't have privilege to print order");
                return;
            }
            if(Properties.Settings.Default.orderprintformat.Trim()=="")
            {
                AnimatedMsgBox.Show("You must set print format for order!");
                return;
            }
            InitTable();
            AddToPrintDataTable();
            string sPrinterName = "";
            //if(lblkottype.Tag.ToString().ToInt32()==(int)ENMVKOTType.Dinein)
            //{
            //    sPrinterName = Properties.Settings.Default.DineinPrinter;
            //}
            //else if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
            //{
            //    sPrinterName = Properties.Settings.Default.TakeAwayPrinter;
            //}
            //else if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
            //{
            //    sPrinterName = Properties.Settings.Default.DeliveryPrinter;
            //}
            //else if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
            //{
            //    sPrinterName = Properties.Settings.Default.DriveThruPrinter;
            //}
            //else if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.QuickServe)
            //{
            //    sPrinterName = Properties.Settings.Default.QuickServePrinter;
            //}
            if (Properties.Settings.Default.SecondFullPrintTakeAway && lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway
               && Properties.Settings.Default.SecondPrinter != "" && Properties.Settings.Default.orderprintformat != "")
            {
                if (DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                           != (int)ItemOrderStatus.Cancelled).Any())
                {
                    if (Properties.Settings.Default.SecondFullPrintCreditorsOnly)
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            DataTable dt = DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                              != (int)ItemOrderStatus.Cancelled).ToList().CopyToDataTable();
                            sPrinterName = Properties.Settings.Default.SecondPrinter;
                            string sPrintFormat = Properties.Settings.Default.orderprintformat;  //Application.StartupPath + "\\RMS.Reports\\OrderPrint.rdlc"; 
                            PrintDataTable(dt, "", sPrinterName, sPrintFormat);
                        }
                    }
                    else
                    {
                        DataTable dt = DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                             != (int)ItemOrderStatus.Cancelled).ToList().CopyToDataTable();
                        sPrinterName = Properties.Settings.Default.SecondPrinter;
                        string sPrintFormat = Properties.Settings.Default.orderprintformat;  //Application.StartupPath + "\\RMS.Reports\\OrderPrint.rdlc"; 
                        PrintDataTable(dt, "", sPrinterName, sPrintFormat);
                    }
                }

            }
            if (Properties.Settings.Default.SecondfullprintDineIn && lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Dinein
               && Properties.Settings.Default.SecondPrinter != "" && Properties.Settings.Default.orderprintformat != "")
            {
                if (DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                           != (int)ItemOrderStatus.Cancelled).Any())
                {
                        DataTable dt = DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                             != (int)ItemOrderStatus.Cancelled).ToList().CopyToDataTable();
                        sPrinterName = Properties.Settings.Default.SecondPrinter;
                        string sPrintFormat = Properties.Settings.Default.orderprintformat;  //Application.StartupPath + "\\RMS.Reports\\OrderPrint.rdlc"; 
                        PrintDataTable(dt, "", sPrinterName, sPrintFormat);
                   
                }

            }
            if (Properties.Settings.Default.GroupwisePrint)
            {
                GroupWisePrint();
                RemovingCancelledItemOnPrint();
            }
            else
            {
                sPrinterName = Properties.Settings.Default.OrderPrinter;
                if (DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                    != (int)ItemOrderStatus.PrintedToKitchen).Any())
                {
                    DataTable dt = DataTbl.AsEnumerable().Where(x => x["OrderStatus"].ToString().ToInt32()
                        != (int)ItemOrderStatus.PrintedToKitchen).ToList().CopyToDataTable();
                    string sPrintFormat = Properties.Settings.Default.orderprintformat;  //Application.StartupPath + "\\RMS.Reports\\OrderPrint.rdlc"; 
                    PrintDataTable(dt, "", sPrinterName, sPrintFormat);
                }
            }
           

            ChangeStatusNewToKitchenPrint();

        }
        private void ChangeStatusNewToKitchenPrint()
        {
            foreach (DataRow drow in Common.dtItems.Rows)
            {
                if (drow.RowState != DataRowState.Deleted)
                {
                    drow["OrderStatus"] = (int)ItemOrderStatus.PrintedToKitchen;
                }
            }
            string sql = "update TB_RMS_KOTDTL set OrderStatus=" + (int)ItemOrderStatus.PrintedToKitchen;
            sql += " where FK_RMSKOTHDRID=" + ihdrid;
            DbHelper.ExecuteNonQuery(sql);
            ChangeGridStatusColor();
        }
        private void AddToPrintDataTable()
        {
            string sql = "select dbo.fnNumToWords(hdr.GrandTotal,'Y',FK_CurrencyHDRID) AS AmountInWords from TB_RMS_KOTHDR hdr where id=" + ihdrid ;
            string sAmountInWords= DbHelper.ExecuteScalar2(sql);
            decimal dcmCashPayment = 0;
            decimal dcmCardPayment = 0;
            decimal dcmWalletPayment = 0;
            decimal dcmOnlineBankingPayment = 0;
            decimal dcmTenderedAmount = 0;
            foreach (DataRow row in Common.dtItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted) { continue; }
                DataRow drow = DataTbl.NewRow();
                drow["VoucherNo"] = txtVoucherNo.Text;
                drow["VoucherDate"] = dtVoucherDate.Value;
                drow["Depo"] = Common.getBranchNameFromID(Properties.Settings.Default.DefaultDepo);
                drow["Party"] = btnCustomer.Text;
                drow["SalesType"] = Common.getMasterValueNameFromID(Properties.Settings.Default.DefaultSalesType);
                drow["KOTType"] = lblkottype.Text;
                drow["AddnlDiscountPerc"] = txtAddDiscPerc.Value;
                drow["AddnlDiscountBill"] = txtAddDisc.Value;
                drow["GrandTotal"] = lblGrandAmount.Value;
                drow["AddnlRoundoff"] = txtAddnlRoundoff.Value;
                drow["Waiter"] = lblwaiter.Text;
                drow["MobileNumber"] = lblmobilenumber.Text;
                drow["TableName"] = lbltablename.Text;
                drow["NoofSeats"] = lblnoofguests.Text;
                drow["DeliveryCustomerName"] = entDeliveryDetails.sCustomerName;
                drow["DeliveryMobileNumber"] = entDeliveryDetails.sMobileNumber;
                drow["DeliveryAddress"] = entDeliveryDetails.sAddress;
                drow["DeliveryLocation"] = entDeliveryDetails.sLocation;
                drow["DeliveryMan"] =Common.getEmployeeNameFromID(  entDeliveryDetails.iDeliveryMan);
                drow["DriveThruVehicleName"] = entDriveThruDetails.VehicleName;
                drow["DriveThruVehicleNo"] = entDriveThruDetails.VehicleNo;
                drow["DriveThruMobileNo"] = entDriveThruDetails.MobileNo;
                drow["SlNo"] = row["SlNo"].ToString().ToInt32();
                drow["PCode"] = row["Code"].ToString();
                drow["PName"] = row["ProductName"].ToString();
                drow["Unit"] = Common.getUnitNameFromID(row["FK_UnitID"].ToString().ToInt32(), row["FK_ProductID"].ToString().ToInt32());
                drow["Rate"] = row["Rate"].ToString().ToDecimal();
                drow["Qty"] = row["Qty"].ToString().ToDecimal();
                drow["FreeQty"] = row["FreeQty"].ToString().ToDecimal();
                drow["Amount"] = row["Amount"].ToString().ToDecimal();
                drow["SlabDiscountPerc"] = row["SlabDiscountPerc"].ToString().ToDecimal();
                drow["SlabDiscount"] = row["SlabDiscount"].ToString().ToDecimal();
                drow["SpcialDiscount"] = row["SpcialDiscount"].ToString().ToDecimal();
                drow["AddnlDiscount"] = row["AddnlDiscount"].ToString().ToDecimal();
                drow["TaxableAmount"] = row["TaxableAmount"].ToString().ToDecimal();
                drow["CGSTPerc"] = row["CGSTPerc"].ToString().ToDecimal();
                drow["CGSTAmount"] = row["CGSTAmount"].ToString().ToDecimal();
                drow["SGSTPerc"] = row["SGSTPerc"].ToString().ToDecimal();
                drow["SGSTAmount"] = row["SGSTAmount"].ToString().ToDecimal();
                drow["IGSTPerc"] = row["IGSTPerc"].ToString().ToDecimal();
                drow["IGSTAmount"] = row["IGSTAmount"].ToString().ToDecimal();
                drow["VATPerc"] = row["VATPerc"].ToString().ToDecimal();
                drow["VATAmount"] = row["VATAmount"].ToString().ToDecimal();
                drow["InclusiveRate"] = row["InclusiveRate"].ToString().ToDecimal();
                drow["NetAmount"] = row["NetAmount"].ToString().ToDecimal();
                drow["DiscountPerc"] = row["DiscountPerc"].ToString().ToDecimal();
                drow["AddnlDiscPerc"] = row["AddnlDiscPerc"].ToString().ToDecimal();
                drow["CancelReason"] = row["CancelReason"].ToString();
                drow["ActualPName"] = row["ActualPName"].ToString();
                drow["Modifiers"] = row["Modifiers"].ToString();
                drow["KitchenNote"] = row["KitchenNote"].ToString();

                GroupPrinterMapp mapp = Common.getPrinterNameAndGroupFromProductID(row["FK_ProductID"].ToString().ToInt32());
                drow["GroupName"] = mapp.GroupName;
                drow["PrinterName"] = mapp.PrinterName;
                drow["PrinterName2"] = mapp.PrinterName2;
                drow["OrderStatus"] = row["OrderStatus"].ToString().ToInt32();
                drow["CompanyName"] = Common.sCompanyName;
                drow["Address1"] = Common.sAddress1;
                drow["Address2"] = Common.sAddress2;
                drow["Address3"] = Common.sAddress3;
                drow["City"] = Common.sCity;
                drow["State"] = Common.sState;
                drow["Mobile"] = Common.sMobile;
                drow["Email"] = Common.sEmail;
                drow["GSTNumber"] = Common.sGSTNumber;
                drow["VATNumber"] = Common.sVatNumber;
                drow["CashPayment"] = 0;
                drow["CardPayment"] = 0;
                List<RMSPayment> _cashPayment= entRMSPayments.Where(x => x.isCash == true).ToList();
                List<RMSPayment> _cardPayment = entRMSPayments.Where(x => x.isCash == false && x.InstrumentTypeID==(int)ENMVInstrumentType.CreditCard).ToList();
                List<RMSPayment> _WalletPayment = entRMSPayments.Where(x => x.isCash == false && x.InstrumentTypeID == (int)ENMVInstrumentType.EWallet).ToList();
                List<RMSPayment> _OnlineBankingPayment = entRMSPayments.Where(x => x.isCash == false && x.InstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking).ToList();
                dcmCashPayment = 0; dcmCardPayment = 0; dcmWalletPayment = 0;
                dcmTenderedAmount=0;
                if (_cashPayment.Count != 0)
                {
                    dcmCashPayment = _cashPayment.Sum(x=>x.Payment).ToDecimal();
                    dcmTenderedAmount = _cashPayment.Sum(x => x.TenderedAmount).ToDecimal();
                }
                if (_cardPayment.Count != 0)
                {
                    dcmCardPayment = _cardPayment.Sum(x => x.Payment).ToDecimal();
                }
                if (_WalletPayment.Count != 0)
                {
                    dcmWalletPayment = _WalletPayment.Sum(x => x.Payment).ToDecimal();
                }
                if (_OnlineBankingPayment.Count != 0) 
                {
                    dcmOnlineBankingPayment = _OnlineBankingPayment.Sum(x => x.Payment).ToDecimal();
                }
                if (dcmCashPayment!=0 && !blnPartyUnderCashInHand)
                {
                    drow["CashPayment"] = dcmCashPayment;
                }
                else if(blnPartyUnderCashInHand)
                {
                    drow["CashPayment"] = lblGrandAmount.Value- dcmCardPayment;
                }
                if(_cardPayment!=null)
                {
                    drow["CardPayment"] = dcmCardPayment;
                }
                drow["TockenNumber"] = txttockenNumber.Text;
                drow["AmountInWords"] = sAmountInWords;
                drow["Tax1Perc"] = row["Tax1Perc"].ToString().ToDecimal();
                drow["Tax1Amount"] = row["Tax1Amount"].ToString().ToDecimal();
                drow["Tax2Perc"] = row["Tax2Perc"].ToString().ToDecimal();
                drow["Tax2Amount"] = row["Tax2Amount"].ToString().ToDecimal();
                drow["Tax3Perc"] = row["Tax3Perc"].ToString().ToDecimal();
                drow["Tax3Amount"] = row["Tax3Amount"].ToString().ToDecimal();

                drow["SpecialNote"] = txtspecialNote.Text;

                drow["ServiceCharge"] = dcmServiceCharge;
                drow["PackingCharge"] = dcmPackingCharge;
                drow["DeliveryCharge"] = dcmDeliveryCharge;
                drow["ServiceChargePercentage"] = dcmServiceChargePercentage;
                drow["PackingChargePercentage"] = dcmPackingChargePercentage;
                drow["DeliveryChargePercentage"] = dcmDeliveryChargePercentage;
                drow["PDesc"] =Common.getPDescFromProduct(row["FK_ProductID"].ToString().ToInt32());
                drow["WalletPayment"] = dcmWalletPayment;
                drow["TenderedAmount"] = dcmTenderedAmount;
                drow["OnlineBankingPayment"] = dcmOnlineBankingPayment;
                drow["DeliveryAddress2"] = entDeliveryDetails.sRoad;
                drow["DeliveryAddress3"] = entDeliveryDetails.sBuilding;
                drow["DeliveryAddress4"] = entDeliveryDetails.sFlat;
                DataTbl.Rows.Add(drow);
            }
        }
        private void InitTable()
        {
            DataTbl = new DataTable();
            DataCol = new DataColumn("VoucherNo", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("VoucherDate", Type.GetType("System.DateTime")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Depo", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Party", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SalesType", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("KOTType", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AddnlDiscountPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AddnlDiscountBill", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("GrandTotal", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AddnlRoundoff", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Waiter", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("MobileNumber", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("TableName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("NoofSeats", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryCustomerName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryMobileNumber", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryAddress", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryLocation", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryMan", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DriveThruVehicleName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DriveThruVehicleNo", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DriveThruMobileNo", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SlNo", Type.GetType("System.Int64")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PCode", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Unit", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Rate", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Qty", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("FreeQty", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Amount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SlabDiscountPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SlabDiscount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SpcialDiscount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AddnlDiscount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("TaxableAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CGSTPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CGSTAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SGSTPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SGSTAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("IGSTPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("IGSTAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("VATPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("VATAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("InclusiveRate", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("NetAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DiscountPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AddnlDiscPerc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CancelReason", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("GroupName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PrinterName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("ActualPName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Modifiers", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("KitchenNote", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("OrderStatus", Type.GetType("System.Int32")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CompanyName", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Address1", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Address2", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Address3", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("City", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("State", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Mobile", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Email", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("GSTNumber", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("VATNumber", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CashPayment", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("CardPayment", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("TockenNumber", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("AmountInWords", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax1Perc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax1Amount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax2Perc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax2Amount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax3Perc", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("Tax3Amount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("SpecialNote", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("ServiceCharge", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PackingCharge", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryCharge", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("ServiceChargePercentage", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PackingChargePercentage", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryChargePercentage", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PDesc", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("WalletPayment", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("TenderedAmount", Type.GetType("System.Double")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("PrinterName2", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("OnlineBankingPayment", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryAddress2", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryAddress3", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
            DataCol = new DataColumn("DeliveryAddress4", Type.GetType("System.String")); DataCol.AllowDBNull = true; DataTbl.Columns.Add(DataCol);
        }
        private void GroupWisePrint()
        {
            string sPrinterName="", sGroupName="";
            string sGroupOption = Properties.Settings.Default.GroupingType == 0 ? "GroupName" : "PrinterName";
            string sPrinterName2 = "";
            var results = DataTbl.AsEnumerable()
                .Where(x=>x["OrderStatus"].ToString().ToInt32()!=(int)ItemOrderStatus.PrintedToKitchen)
                .ToList().GroupBy(
                x => x[sGroupOption].ToString(),
                (key, g) => new { Group = key, dtable = g.ToList() });
            foreach (var res in results)
            {
                DataTable dt = res.dtable.CopyToDataTable();
                dt.TableName = "SalesOrder";
                sGroupName =dt.Rows[0]["GroupName"].ToString();
                sPrinterName = dt.Rows[0]["PrinterName"].ToString();
                sPrinterName2 = dt.Rows[0]["PrinterName2"].ToString();
                 string sPrintFormat = Properties.Settings.Default.orderprintformat; // Application.StartupPath + "\\RMS.Reports\\OrderPrint.rdlc";
                if(sPrinterName!="")
                {
                    PrintDataTable(dt, sGroupName, sPrinterName, sPrintFormat);
                }
                if(sPrinterName2.Trim()!="" && Properties.Settings.Default.GroupingType==0)
                {
                    PrintDataTable(dt.Copy(), sGroupName, sPrinterName2, sPrintFormat);
                }
            }
            if (Properties.Settings.Default.GroupingType==1)
            {
                var results2 = DataTbl.AsEnumerable()
               .Where(x => x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.PrintedToKitchen
               && x["PrinterName2"].ToString()!=""
               )
               .ToList().GroupBy(
               x => x["PrinterName2"].ToString(),
               (key, g) => new { Group = key, dtable = g.ToList() });

                foreach (var res in results2)
                {
                    DataTable dt = res.dtable.CopyToDataTable();
                    dt.TableName = "SalesOrder";
                    sGroupName = dt.Rows[0]["GroupName"].ToString();
                    sPrinterName2 = dt.Rows[0]["PrinterName2"].ToString();
                    string sPrintFormat = Properties.Settings.Default.orderprintformat; 
                    if (sPrinterName2 != "")
                    {
                        PrintDataTable(dt, sGroupName, sPrinterName2, sPrintFormat);
                    }
                }
            }
        }
        private void RemovingCancelledItemOnPrint()
        {
            // Removing Cancelled Item
            foreach (DataRow row in Common.dtItems.Rows)
            {
                if (row.RowState == DataRowState.Deleted)
                    continue;
                if (row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                {
                    row.Delete();
                }
            }
        }
        public void PrintDataTable(DataTable dtPrint, string sGroupName, string sPrinterName, string sReportPath, string QRPath="")
        {
            if (Properties.Settings.Default.printPreview)
            {
                frmreportRdl frm = new frmreportRdl();
                frm.Show();
                frm.reportViewer1.ProcessingMode = ProcessingMode.Local;
                frm.reportViewer1.LocalReport.ReportPath = sReportPath;
                frm.reportViewer1.LocalReport.EnableHyperlinks = false;
                frm.reportViewer1.LocalReport.DataSources.Clear();
                frm.reportViewer1.LocalReport.EnableExternalImages = true;
                if (QRPath!="")
                {
                    ReportParameter _paramQR = new ReportParameter("QRPath", QRPath);
                    frm.reportViewer1.LocalReport.SetParameters(_paramQR);
                }
                dtPrint.TableName = "OrderPrint";
                ReportDataSource rds = new ReportDataSource(dtPrint.TableName, dtPrint);
                frm.reportViewer1.LocalReport.DataSources.Add(rds);
                frm.reportViewer1.RefreshReport();
            }
            else
            {
                dtPrint.TableName = "OrderPrint";
                System.Drawing.Printing.PrinterSettings sett = new System.Drawing.Printing.PrinterSettings();
                if (sPrinterName.Trim() != "")
                {
                    sett.PrinterName = sPrinterName;
                    sett.DefaultPageSettings.Landscape = false;

                }
                else
                {

                }
                
                List<ReportParameter> entReportParameters = new List<ReportParameter>();
                if (QRPath != "")
                {
                    ReportParameter _paramQR = new ReportParameter("QRPath", QRPath);
                    entReportParameters.Add(_paramQR);
                }
                DataSet ds = new DataSet();
                ds.Tables.Add(dtPrint);
                DirectReportPrint rdlprint = new DirectReportPrint();
                rdlprint.PrintReport(sReportPath, sett, ds, entReportParameters);

            }
        }
        public bool isCanPayorBill()
        {
            if(lblkottype.Tag!=null)
            {
                if(lblkottype.Tag.ToString().ToInt32()==(int)ENMVKOTType.TakeAway && Properties.Settings.Default.TakeAwayWithoutOrder)
                {
                    return true;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery && Properties.Settings.Default.DeliveryWithOutOrder)
                {
                    return true;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru && Properties.Settings.Default.DriveThroughWithOutOrder)
                {
                    return true;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.QuickServe && Properties.Settings.Default.QuickServeWithOutOrder)
                {
                    return true;
                }


            }

            if(Common.dtItems.AsEnumerable()
                .Where(x => x.RowState != DataRowState.Deleted)
                .ToList().Count==0)
            {
                return false;
            }
            if (Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.PrintedToKitchen).Any())
            {
               
                return false;
            }
            else
            {
                return true;
            }
        }
        private bool MergeTable(int iTableID)
        {
            string sql = @"select hdr.id as hdrid,
                    dtl.id,SlNo, dtl.FK_ProductID,p.Code,p.Name as ProductName,  dtl.FK_UnitID, dtl.FK_RateID, dtl.Rate, dtl.Qty, dtl.FreeQty, dtl.Amount
                 , dtl.SlabDiscountPerc, dtl.SlabDiscount, dtl.SpcialDiscount, dtl.AddnlDiscount, dtl.TaxableAmount
                 , dtl.CGSTPerc, dtl.CGSTAmount, dtl.SGSTPerc,
                  dtl.SGSTAmount, dtl.IGSTPerc, dtl.IGSTAmount, dtl.VATPerc, dtl.VATAmount, dtl.InclusiveRate,(dtl.Qty * dtl.Rate) as GrossAmount
                , dtl.NetAmount, dtl.DiscountPerc,
                 dtl.AddnlDiscPerc, dtl.FK_DiscountSlabID, dtl.FK_GSTSlabID, dtl.FK_VatSlabID, dtl.OrderStatus, dtl.CancelReason
                 ,p.Name as ActualPName,isnull(dtl.Modifiers, '') as Modifiers,isnull(dtl.KitchenNote, '') as KitchenNote
                ,Tax1Perc,Tax1Amount,FK_Tax1SlabID
                ,Tax2Perc,Tax2Amount,FK_Tax2SlabID
                ,Tax3Perc,Tax3Amount,FK_Tax3SlabID
                
             from TB_RMS_KOTHDR hdr
            inner join TB_RMS_KOTDTL dtl on hdr.id = dtl.FK_RMSKOTHDRID
            inner join TB_ADM_Product p on dtl.FK_ProductID = p.id
            where hdr.FK_TableID = " + iTableID + @" and isnull(hdr.isHolded,0)= 0
            and isnull(hdr.Cancelled,0)= 0 and isnull(hdr.BilledStatus,0)= 0
            and hdr.FK_MVKOTType =" + lblkottype.Tag.ToString().ToInt32();
            DataTable dtMerge = new DataTable();
            dtMerge = DbHelper.FillData(sql);
            foreach (DataRow drow in dtMerge.Rows)
            {
                drow["ProductName"] = drow["ProductName"].ToString() + Environment.NewLine + drow["Modifiers"].ToString();
            }
            if (dtMerge.Rows.Count <= 0) { AnimatedMsgBox.Show("Nothing to Merge!");return false; }

            var varHdrIDs = dtMerge.AsEnumerable().GroupBy(x => x["hdrid"].ToString()).ToList();
            foreach (var itm in varHdrIDs)
            {
                DeleteOrder(itm.Key.ToInt32());
            }
            int islno = Common.dtItems.Rows.Count+1;
            foreach(DataRow drow in dtMerge.Rows)
            {
                DataRow newRow = Common.dtItems.NewRow();
                newRow["SlNo"] = islno;
                newRow["FK_ProductID"] = drow["FK_ProductID"].ToString().ToInt32();
                newRow["Code"] = drow["Code"].ToString();
                newRow["ProductName"] = drow["ProductName"].ToString();
                newRow["FK_UnitID"] = drow["FK_UnitID"];
                newRow["FK_RateID"] = drow["FK_RateID"];
                newRow["Rate"] = drow["Rate"].ToString().ToDecimal();
                newRow["Qty"] = drow["Qty"].ToString().ToDecimal();
                newRow["FreeQty"] = drow["FreeQty"].ToString().ToDecimal();
                newRow["Amount"] = drow["Amount"].ToString().ToDecimal();
                newRow["SlabDiscountPerc"] = drow["SlabDiscountPerc"].ToString().ToDecimal();
                newRow["SlabDiscount"] = drow["SlabDiscount"].ToString().ToDecimal();
                newRow["SpcialDiscount"] = drow["SpcialDiscount"].ToString().ToDecimal();
                newRow["AddnlDiscount"] = drow["AddnlDiscount"].ToString().ToDecimal();
                newRow["TaxableAmount"] = drow["TaxableAmount"].ToString().ToDecimal();
                newRow["CGSTPerc"] = drow["CGSTPerc"].ToString().ToDecimal();
                newRow["CGSTAmount"] = drow["CGSTAmount"].ToString().ToDecimal();
                newRow["SGSTPerc"] = drow["SGSTPerc"].ToString().ToDecimal();
                newRow["SGSTAmount"] = drow["SGSTAmount"].ToString().ToDecimal();
                newRow["IGSTPerc"] = drow["IGSTPerc"].ToString().ToDecimal();
                newRow["IGSTAmount"] = drow["IGSTAmount"].ToString().ToDecimal();
                newRow["VATPerc"] = drow["VATPerc"].ToString().ToDecimal();
                newRow["VATAmount"] = drow["VATAmount"].ToString().ToDecimal();
                newRow["InclusiveRate"] = drow["InclusiveRate"].ToString().ToDecimal();
                newRow["GrossAmount"] = drow["GrossAmount"].ToString().ToDecimal();
                newRow["NetAmount"] = drow["NetAmount"].ToString().ToDecimal();
                newRow["DiscountPerc"] = drow["DiscountPerc"].ToString().ToDecimal();
                newRow["AddnlDiscPerc"] = drow["AddnlDiscPerc"].ToString().ToDecimal();
                newRow["NetAmount"] = drow["NetAmount"].ToString().ToDecimal();
                newRow["DiscountPerc"] = drow["DiscountPerc"].ToString().ToDecimal();
                newRow["AddnlDiscPerc"] = drow["AddnlDiscPerc"].ToString().ToDecimal();
                newRow["FK_DiscountSlabID"] = drow["FK_DiscountSlabID"];
                newRow["FK_GSTSlabID"] = drow["FK_GSTSlabID"];
                newRow["FK_VatSlabID"] = drow["FK_VatSlabID"];
                newRow["OrderStatus"] = drow["OrderStatus"].ToString().ToInt32();
                newRow["ActualPName"] = drow["ActualPName"].ToString();
                newRow["Modifiers"] = drow["Modifiers"].ToString();
                newRow["KitchenNote"] = drow["KitchenNote"].ToString();
                newRow["Tax1Perc"] = drow["Tax1Perc"].ToString().ToDecimal();
                newRow["Tax1Amount"] = drow["Tax1Amount"].ToString().ToDecimal();
                newRow["Tax2Perc"] = drow["Tax2Perc"].ToString().ToDecimal();
                newRow["Tax2Amount"] = drow["Tax2Amount"].ToString().ToDecimal();
                newRow["Tax3Perc"] = drow["Tax3Perc"].ToString().ToDecimal();
                newRow["Tax3Amount"] = drow["Tax3Amount"].ToString().ToDecimal();
                newRow["FK_Tax1SlabID"] = drow["FK_Tax1SlabID"];
                newRow["FK_Tax2SlabID"] = drow["FK_Tax2SlabID"];
                newRow["FK_Tax3SlabID"] = drow["FK_Tax3SlabID"];
                Common.dtItems.Rows.Add(newRow);
                islno++;
            }
            BindGrid();
            CalcGrandTotal();
            ChangeGridStatusColor();
            return true;
        }
        private void DeleteOrder(int iOrderID)
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {
                    string sql = "delete from TB_RMS_KOTDTL where FK_RMSKOTHDRID=" + iOrderID;
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql = "delete from TB_RMS_RMSPayment where FK_KOTHDRID=" + iOrderID;
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql = "delete from TB_RMS_KOTHDR where id=" + iOrderID;
                    DbHelper.ExecuteNonQuery(sql, _trans);
                  
                    _trans.Commit();
                }
                catch(Exception ex)
                {
                    _trans.Rollback();
                }
                finally
                {
                    conn.Close();
                }
            }
        }
        private void SelectKOTType()
        {
            SelectKOTTypeView frm = new SelectKOTTypeView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblkottype.Tag = frm.SelectedKOTType.ToString().ToInt32();
                lblkottype.Text = Common.getMasterValueNameFromID(lblkottype.Tag.ToString().ToInt32());
            }
        }
        private void SelectDeliveryDetails()
        {
            DeliveryDetailsView frm = new DeliveryDetailsView(entDeliveryDetails);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entDeliveryDetails = frm.entDeliveryDetails;
                lblmobilenumber.Text = entDeliveryDetails.sMobileNumber;
            }
        }
        private void SelectDriveThruDetails(ENMVKOTType _kottype)
        {
            
            DriveThruDetailsView frm = new DriveThruDetailsView(entDriveThruDetails, _kottype);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entDriveThruDetails = frm.entDriveThruDetails;
                lblmobilenumber.Text = entDriveThruDetails.MobileNo;
            }
        }
        private void SelectServiceProvider()
        {
            ServiceProviderListView frm = new ServiceProviderListView();
            if(frm.ShowDialog()==DialogResult.OK)
            {
                if (frm.SelectedServiceProviderID != 0)
                {
                    btnCustomer.Text = frm.SelectedServiceProviderName;
                    btnCustomer.Tag = frm.SelectedServiceProviderID;
                    blnPartyUnderCashInHand = Common.isUnderCashInHand(btnCustomer.Tag.ToString().ToInt32());
                }
            }
        }
        private void SelectDeliveryMan()
        {
            this.Cursor = Cursors.WaitCursor;
            DeliveryManListView frm = new DeliveryManListView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entDeliveryDetails.iDeliveryMan = frm.SelectedDeliveryManID;
            }
            this.Cursor = Cursors.Default;
        }
        private void SelectWaiter()
        {
            this.Cursor = Cursors.WaitCursor;
            WaiterListView frm = new WaiterListView();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lblwaiter.Text = frm.SelectedWaiterName;
                lblwaiter.Tag = frm.SelectedWaiterID;
            }
            this.Cursor = Cursors.Default;
        }
        private void SelectAdditionalChargeAccount(ENAdditionalChargeType _chargeType)
        {
            string sql = @"select id,LedgerName as Name from TB_ANI_AccountLedger where FK_AccountGroupID=" + (int)ENAccountGroups.IndirectExpenses + " order by LedgerName ";
            DataTable dt = new DataTable();
            dt = DbHelper.FillData(sql);
            string sHead = "";
            if(_chargeType==ENAdditionalChargeType.ServiceCharge)
            {
                sHead = "Select Service Charge A/C";
            }
            else if (_chargeType == ENAdditionalChargeType.DeliveryCharge)
            {
                sHead = "Select Delivery Charge A/C";
            }
            else if (_chargeType == ENAdditionalChargeType.PackingCharge)
            {
                sHead = "Select Packing Charge A/C";
            }

            CommonSearchView frm = new CommonSearchView(sHead, "Name", dt);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (_chargeType == ENAdditionalChargeType.ServiceCharge)
                {
                    Properties.Settings.Default.ServiceChargeAccount = frm.iSelectedID;
                }
                else if (_chargeType == ENAdditionalChargeType.DeliveryCharge)
                {
                    Properties.Settings.Default.DeliveryChargeAccount = frm.iSelectedID;
                }
                else if (_chargeType == ENAdditionalChargeType.PackingCharge)
                {
                    Properties.Settings.Default.PackingChargeAccount = frm.iSelectedID;
                }
                Properties.Settings.Default.Save();
                
            }
            
        }
        private void CardPay()
        {
            if (!Common.blnUsrPayment)
            {
                AnimatedMsgBox.Show("You don't have previleges to make payments!");
                return;
            }
            pnlpayments.Visible = false;
            if (!isCanPayorBill()) { return; }
            decimal dcmOtherPay = entRMSPayments
               .Where(x => x.InstrumentTypeID != (int)ENMVInstrumentType.CreditCard)
               .Sum(x => x.Payment).ToDecimal();
            decimal dcmGrand = lblGrandAmount.Value - dcmOtherPay;
            RMSPayment _cardPayment = entRMSPayments.Where(x => x.InstrumentTypeID == (int)ENMVInstrumentType.CreditCard).FirstOrDefault();
            if (_cardPayment == null)
            {
                _cardPayment = new RMSPayment();
                _cardPayment.InstrumentTypeID = (int)ENMVInstrumentType.CreditCard;
                _cardPayment.FK_KOTHDRID = ihdrid;
            }
            CardPaymentView frm = new CardPaymentView(sNumberFormat, dcmGrand, _cardPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (!entRMSPayments.Where(x => x.InstrumentTypeID == (int)ENMVInstrumentType.CreditCard).Any())
                {
                    entRMSPayments.Add(_cardPayment);
                }
                if (Properties.Settings.Default.showpaymentselectiononbilling)
                {
                    isBilled = true;
                    btnPrint.Enabled = true;
                    if (SaveOrder())
                    {
                        PrintBill();
                        ClearAll();
                    }
                }
            }

        }
        private void CashPay()
        {
            if (!Common.blnUsrPayment)
            {
                AnimatedMsgBox.Show("You don't have previleges to make payments!");
                return;
            }
            pnlpayments.Visible = false;
            if (!isCanPayorBill()) { return; }
            decimal dcmOtherPay = entRMSPayments
                .Where(x => x.isCash == false)
                .Sum(x => x.Payment).ToDecimal();
            decimal dcmGrand = lblGrandAmount.Value - dcmOtherPay;

            RMSPayment _cashPayment = entRMSPayments.Where(x => x.InstrumentTypeID != (int)ENMVInstrumentType.CreditCard
            && x.isCash == true
            ).FirstOrDefault();
            if (_cashPayment == null)
            {
                _cashPayment = new RMSPayment();
                _cashPayment.FK_KOTHDRID = ihdrid;
            }
            CashPaymentView frm = new CashPaymentView(sNumberFormat, dcmGrand, _cashPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (!entRMSPayments.Where(x => x.InstrumentTypeID != (int)ENMVInstrumentType.CreditCard
                && x.isCash == true
                ).Any())
                {
                    entRMSPayments.Add(_cashPayment);
                }
                if (Properties.Settings.Default.showpaymentselectiononbilling)
                {
                    isBilled = true;
                    btnPrint.Enabled = true;
                    if (SaveOrder())
                    {
                        PrintBill();
                        ClearAll();
                    }
                }
            }
        }
        private void MorePay()
        {
            if (!Common.blnUsrPayment)
            {
                AnimatedMsgBox.Show("You don't have previleges to make payments!");
                return;
            }
            pnlpayments.Visible = false;
            if (!isCanPayorBill()) { return; }
            int DefaultBankAccountID = Properties.Settings.Default.DefaultBankAccount;
            List<RMSPayment> entTempRMSPayment = new List<RMSPayment>(entRMSPayments);
            MultiplePaymentView frm = new MultiplePaymentView(entRMSPayments, lblGrandAmount.Value, sNumberFormat, blnPartyUnderCashInHand, DefaultBankAccountID);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                entRMSPayments = frm.entRMSPayments;
            }
            else
            {
                entRMSPayments = entTempRMSPayment;
            }
        }
        private void EwalletPay()
        {
            if (!Common.blnUsrPayment)
            {
                AnimatedMsgBox.Show("You don't have previleges to make payments!");
                return;
            }
            pnlpayments.Visible = false;
            if (!isCanPayorBill()) { AnimatedMsgBox.Show("Kot printing pending!"); return; }
            decimal dcmOtherPay = entRMSPayments
               .Where(x => x.InstrumentTypeID != (int)ENMVInstrumentType.EWallet)
               .Sum(x => x.Payment).ToDecimal();
            decimal dcmGrand = lblGrandAmount.Value - dcmOtherPay;
            dcmGrand=Math.Round(dcmGrand);
            RMSPayment _ewalletPayment = entRMSPayments.Where(x => x.InstrumentTypeID == (int)ENMVInstrumentType.EWallet).FirstOrDefault();
            if (_ewalletPayment == null)
            {
                _ewalletPayment = new RMSPayment();
                _ewalletPayment.InstrumentTypeID = (int)ENMVInstrumentType.EWallet;
                _ewalletPayment.FK_KOTHDRID = ihdrid;
            }
            CardPaymentView frm = new CardPaymentView(sNumberFormat, dcmGrand, _ewalletPayment);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (!entRMSPayments.Where(x => x.InstrumentTypeID == (int)ENMVInstrumentType.EWallet).Any())
                {
                    entRMSPayments.Add(_ewalletPayment);
                }
                if (Properties.Settings.Default.showpaymentselectiononbilling)
                {
                    isBilled = true;
                    btnPrint.Enabled = true;
                    if (SaveOrder())
                    {
                        PrintBill();
                        ClearAll();
                    }
                }
            }
        }
        #endregion
        #region PoleDisplay
        private void initPoleDisplay()
        {
            if (Properties.Settings.Default.EnablePoleDisplay)
            {
                try
                {
                    spPort = new System.IO.Ports.SerialPort();
                    spPort.PortName = Properties.Settings.Default.PortName;
                    spPort.BaudRate = Properties.Settings.Default.BaudRate.ToInt32();
                    spPort.DataBits = Properties.Settings.Default.DataBits.ToInt32();
                    spPort.Parity = (System.IO.Ports.Parity)getParity(Properties.Settings.Default.Parity);
                    spPort.ReadBufferSize = Properties.Settings.Default.ReadBufferSize.ToInt32();
                    spPort.WriteBufferSize = Properties.Settings.Default.WriteBufferSize.ToInt32();
                    spPort.StopBits = (System.IO.Ports.StopBits)Properties.Settings.Default.StopBits.ToInt32();

                }
                catch (Exception ex)
                {
                    lblerror.Visible = true;
                    lblerror.Text = ex.Message;
                    toolTip1.SetToolTip(lblerror, ex.Message);
                }
            }
        }
        public static int getParity(string name)
        {
            int iparity;
            switch (name)
            {
                case "None":
                    iparity = 0;
                    break;
                case "Odd":
                    iparity = 1;
                    break;
                case "Even":
                    iparity = 2;
                    break;
                case "Mark":
                    iparity = 3;
                    break;
                case "Space":
                    iparity = 4;
                    break;
                default:
                    iparity = 0;
                    break;
            }
            return iparity;
        }
        public void ShowDisplayMessage(string strData)
        {
            if (Properties.Settings.Default.EnablePoleDisplay)
            {
                try
                {
                    if (spPort.IsOpen)
                        spPort.Close();
                    spPort.Open();
                    spPort.Write(bytesToSend, 0, 1);
                    spPort.Write(strData);
                    spPort.Close();
                }
                catch (Exception ex)
                {
                    lblerror.Text = ex.Message;
                    toolTip1.SetToolTip(lblerror, ex.Message);
                }

            }
        }
        private void fnRefreshOnDiscount()
        {
            if (Properties.Settings.Default.EnablePoleDisplay)
            {
                string sMessage = "Tot:" + lblGross.Text;
                sMessage = sMessage + " Disc:" + lblTotDiscount.Text;
                sMessage = sMessage + " Grand:" + lblGrandAmount.Text;
                ShowDisplayMessage(sMessage);
            }
        }
        private void fnRefreshDisplay(DataRow _drow)
        {
            if (Properties.Settings.Default.EnablePoleDisplay)
            {
                try
                {
                    if (_drow != null)
                    {
                        string sMessage = String.Format("{0,-15}", _drow["ActualPName"].ToString()).Substring(0, 15);
                        sMessage = sMessage + " " + String.Format("{0,-4}", _drow["Qty"].ToString().ToDecimal().ToString("0.00")).Substring(0, 4);
                        sMessage = sMessage + String.Format("{0,-6}", _drow["Rate"].ToString().ToDecimal().ToString("0.00")).Substring(0, 6) + " TOT:" + lblGrandAmount.Text;
                        ShowDisplayMessage(sMessage);
                    }
                    else
                    {
                        string sMessage = lblGrandAmount.Text;
                        ShowDisplayMessage(sMessage);
                    }
                }
                catch { }
            }
        }
        private void initEntities()
        {
            dtSlabAccountSettings = new DataTable();
            string sql = @"SELECT FK_MVSlabTypeID,FK_AccountID FROM TB_ANI_SlabAccountSetting where FK_MVTransactionTypeID=20 order by id asc ";
            dtSlabAccountSettings= DbHelper.FillData(sql);

            if (dtSlabAccountSettings.Rows.Count > 0)
            {
                DataRow drowVat = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENMVMTSlabType.VAT).FirstOrDefault();
                if(drowVat!=null)
                {
                    iVatAccountID = drowVat["FK_AccountID"].ToString().ToInt32();
                }
                DataRow drowcgst = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENAdditionalSlabType.CGST).FirstOrDefault();
                if (drowVat != null)
                {
                    iCGSTAccountID = drowcgst["FK_AccountID"].ToString().ToInt32();
                }
                DataRow drowsgst = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENAdditionalSlabType.SGST).FirstOrDefault();
                if (drowsgst != null)
                {
                    iSGSTAccountID = drowsgst["FK_AccountID"].ToString().ToInt32();
                }
                DataRow drowigst = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENAdditionalSlabType.IGST).FirstOrDefault();
                if (drowigst != null)
                {
                    iIGSTAccountID = drowigst["FK_AccountID"].ToString().ToInt32();
                }
                DataRow drowDiscount = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENMVMTSlabType.Discount).FirstOrDefault();
                if (drowDiscount != null)
                {
                    iDiscountAccountID = drowDiscount["FK_AccountID"].ToString().ToInt32();
                }
                DataRow drowRoundoff = dtSlabAccountSettings.AsEnumerable()
                    .Where(x => x["FK_MVSlabTypeID"].ToString().ToInt32() == (int)ENAdditionalSlabType.RoundoffSales).FirstOrDefault();
                if (drowRoundoff != null)
                {
                    iRoundoffSalesID = drowRoundoff["FK_AccountID"].ToString().ToInt32();
                }
                
            }

        }
        #endregion
        #region AccountPosting
        public void PostVoucher(SqlTransaction _trans)
        {
            int iCashorPartyAccountID = btnCustomer.Tag.ToString().ToInt32();
            int iDefaultSalesAccountID = Properties.Settings.Default.DefaultSalesAccount;
            string sSalesAccountName = Common.getLedgerNameFromID(Properties.Settings.Default.DefaultSalesAccount);
            decimal dcmGrandTotal = lblGrandAmount.Value;
            string sql = "";
            bool isOtherPaymentFound = entRMSPayments.Where(x => x.isCash == false).Any();
            decimal dcmPartyAmount, dcmOtherPaymentSum;
            if(chkcomplimentary.Checked)
            {
              
                entRMSPayments = new List<RMSPayment>();
                
            }
            
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entRMSPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = dcmGrandTotal;
            }
            #region Normal Posting
            string sVoucherNo = "GL-KOT-" + txtVoucherNo.Text;
            sql = "Update TB_RMS_KOTHDR set FK_VoucherHDRID=null,FK_PaymentVoucherHDRID=null,FK_SalesManCommissionVoucherHDRID=null where id=" + ihdrid;
            DbHelper.ExecuteNonQuery(sql, _trans);
            // Delete Posting
            sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = "delete from TB_ANI_VoucherHDR where id=" + iVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);
           
            // Voucher HDR
            sql = @"insert into TB_ANI_VoucherHDR(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
              ,VoucherNo,FK_FiscalPeriodID,VoucherDate,FK_TransactionCurrencyID,VoucherTotal,ReferenceNumber,TransactionType,FK_SessionID)
              values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + ",'" + sVoucherNo + @"'
              ," + Common.iCurrentFinancialPeriodID + ",'" + dtVoucherDate.Value.ToString("yyyyMMdd HH:mm: ss") + "'," + Common.iCurrencyID + @"
              ," + dcmGrandTotal + ",'" + txtVoucherNo.Text + "','KOT'," + Common.iSessionID + ")";
            //List<SqlParameter> _parameters = new List<SqlParameter>();
            //SqlParameter _parVoucherDate = new SqlParameter("VoucherDate", SqlDbType.DateTime);
            //_parVoucherDate.Value = dtVoucherDate.Value;
            //_parameters.Add(_parVoucherDate);
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = " select SCOPE_IDENTITY()";
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Connection = _trans.Connection;
            cmd.CommandType = CommandType.Text;
            cmd.Transaction = _trans;
            cmd.CommandTimeout = 0;
            object objResult = cmd.ExecuteScalar();
            if (objResult != null)
            {
                iVoucherHDRID = objResult.ToString().ToInt32();
            }
            if (dcmPartyAmount > 0 && !chkcomplimentary.Checked)
            {
                // Debit Amount to Party Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iCashorPartyAccountID + ",'" + sSalesAccountName + "',1," + dcmPartyAmount + "," + dcmPartyAmount + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }

            //Credit Gross Amount to Sales Account
            sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
            sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
            sql += "," + iDefaultSalesAccountID + ",'" + btnCustomer.Text  + "',1," + lblGross.Value*-1 + "," + lblGross.Value*-1 + ",'',''," + Common.iSessionID + ")";
            DbHelper.ExecuteNonQuery(sql, _trans);

            if (txtAddnlRoundoff.Value != 0)
            {
                // Debit Round off Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iRoundoffSalesID + ",'" + btnCustomer.Text + "',1," + txtAddnlRoundoff.Value  + "," + txtAddnlRoundoff.Value  + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            decimal dcmTotalDiscount = Common.dtItems.AsEnumerable()
                .Where(x=>x.RowState!=DataRowState.Deleted)
                .Sum(x => x["SpcialDiscount"].ToString().ToDecimal()
            + x["AddnlDiscount"].ToString().ToDecimal()
            );
            decimal dcmTotalVat = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted).Sum(x => x["VATAmount"].ToString().ToDecimal());
            decimal dcmTotalCGST = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted).Sum(x => x["CGSTAmount"].ToString().ToDecimal());
            decimal dcmTotalSGST = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted).Sum(x => x["SGSTAmount"].ToString().ToDecimal());
            decimal dcmTotalIGST = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted).Sum(x => x["IGSTAmount"].ToString().ToDecimal());

            if (dcmTotalDiscount!=0)
            {
                // Debit Discount Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iDiscountAccountID + ",'" + btnCustomer.Text + "',1," + dcmTotalDiscount + "," + dcmTotalDiscount + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if(chkcomplimentary.Checked)
            {
                // Debit Complimentary Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + Properties.Settings.Default.ComplimentaryAccount + ",'Sales Account',1," + dcmPartyAmount + "," + dcmPartyAmount + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if (dcmServiceCharge != 0)
            {
                if(Properties.Settings.Default.ServiceChargeAccount==0)
                {
                    throw new Exception("Service charge account must set!");
                }
                // Service Charge Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + Properties.Settings.Default.ServiceChargeAccount + ",'" + btnCustomer.Text + "',1," + dcmServiceCharge * -1 + "," + dcmServiceCharge * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if (dcmPackingCharge != 0)
            {
                if (Properties.Settings.Default.PackingChargeAccount == 0)
                {
                    throw new Exception("Packing charge account must set!");
                }
                // Packing Charge Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + Properties.Settings.Default.PackingChargeAccount + ",'" + btnCustomer.Text + "',1," + dcmPackingCharge * -1 + "," + dcmPackingCharge * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if(dcmDeliveryCharge!=0)
            {
                if (Properties.Settings.Default.DeliveryChargeAccount == 0)
                {
                    throw new Exception("Delivery charge account must set!");
                }
                // Delivery Charge Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + Properties.Settings.Default.DeliveryChargeAccount + ",'" + btnCustomer.Text + "',1," + dcmDeliveryCharge * -1 + "," + dcmDeliveryCharge * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);

            }

            if (dcmTotalVat != 0)
            {
                // Credit VAT Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iVatAccountID + ",'" + btnCustomer.Text + "',1," + dcmTotalVat*-1 + "," + dcmTotalVat*-1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if (dcmTotalCGST != 0)
            {
                // Credit CGST Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iCGSTAccountID + ",'" + btnCustomer.Text + "',1," + dcmTotalCGST * -1 + "," + dcmTotalCGST * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if (dcmTotalSGST != 0)
            {
                // Credit SGST Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iSGSTAccountID + ",'" + btnCustomer.Text + "',1," + dcmTotalSGST * -1 + "," + dcmTotalSGST * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            if (dcmTotalIGST != 0)
            {
                // Credit IGST Account
                sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iVoucherHDRID;
                sql += "," + iIGSTAccountID + ",'" + btnCustomer.Text + "',1," + dcmTotalIGST * -1 + "," + dcmTotalIGST * -1 + ",'',''," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
            }
            #endregion
            #region Payment Posting
            sVoucherNo = "GL-KOT-PAY-" + txtVoucherNo.Text;
            // Delete Posting
            sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iPaymentVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);
            sql = "delete from TB_ANI_VoucherHDR where id=" + iPaymentVoucherHDRID;
            DbHelper.ExecuteNonQuery(sql, _trans);

            if (entRMSPayments.Count > 0)
            {
                // Voucher HDR
                sql = @"insert into TB_ANI_VoucherHDR(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
              ,VoucherNo,FK_FiscalPeriodID,VoucherDate,FK_TransactionCurrencyID,VoucherTotal,ReferenceNumber,TransactionType,FK_SessionID)
              values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + ",'" + sVoucherNo + @"'
              ," + Common.iCurrentFinancialPeriodID + ",'" + dtVoucherDate.Value.ToString("yyyyMMdd HH: mm: ss") + "'," + Common.iCurrencyID + @"
              ," + dcmGrandTotal + ",'" + txtVoucherNo.Text + "','KOT'," + Common.iSessionID + ")";
                DbHelper.ExecuteNonQuery(sql, _trans);
                sql = " select SCOPE_IDENTITY()";
                cmd = new SqlCommand(sql);
                cmd.Connection = _trans.Connection;
                cmd.CommandType = CommandType.Text;
                cmd.Transaction = _trans;
                cmd.CommandTimeout = 0;
                objResult = cmd.ExecuteScalar();
                if (objResult != null)
                {
                    iPaymentVoucherHDRID = objResult.ToString().ToInt32();
                }
                foreach (RMSPayment _rmsPay in entRMSPayments)
                {
                    #region isCash
                    if (_rmsPay.isCash.toBool()) // Cash Payment
                    {
                        if (!blnPartyUnderCashInHand)
                        {
                            int iCashAccountID = _rmsPay.FK_AccountID == null ? (int)ENAccountLedgers.CashAccount_10 : (int)_rmsPay.FK_AccountID;
                            string sAccountName = Common.getLedgerNameFromID(iCashAccountID);
                            // Debit to Cash Account
                            sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                            sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                            sql += "," + iCashAccountID + ",'" + btnCustomer.Text + "',1," + _rmsPay.Payment + "," + _rmsPay.Payment + ",'',''," + Common.iSessionID + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);

                            // Credit From Party Account
                            sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                            sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                            sql += "," + btnCustomer.Tag.ToString().ToInt32() + ",'" + sAccountName + "',1," + _rmsPay.Payment * -1 + "," + _rmsPay.Payment * -1 + ",'',''," + Common.iSessionID + ")";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }
                    }
                    #endregion
                    #region Non Cash
                    int iSelectedBankAccount = _rmsPay.FK_AccountID == null ? Properties.Settings.Default.DefaultBankAccount : (int)_rmsPay.FK_AccountID;
                    string sBankName = Common.getLedgerNameFromID(iSelectedBankAccount);
                    if (_rmsPay.InstrumentTypeID == (int)ENMVInstrumentType.CreditCard)
                    {
                        // Debit to Credit Card Received
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + (int)ENAccountLedgers.CreditCardReceived_16 + ",'Sales Account',1," + _rmsPay.Payment + "," + _rmsPay.Payment + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks) ";
                            sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                            sql += "," + btnCustomer.Tag.ToString().ToInt32() + ",'Credit Card Received',1," + _rmsPay.Payment * -1 + "," + _rmsPay.Payment * -1 + ",'','')";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }
                        //Debit to Bank Account
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + iSelectedBankAccount + ",'Credit Card Received',1," + _rmsPay.Payment + "," + _rmsPay.Payment + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        //Credit From Credit Card Received
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + (int)ENAccountLedgers.CreditCardReceived_16 + ",'" + sBankName + "',1," + _rmsPay.Payment * -1 + "," + _rmsPay.Payment * -1 + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                    }
                    else if (_rmsPay.InstrumentTypeID == (int)ENMVInstrumentType.DD
                           || _rmsPay.InstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || _rmsPay.InstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                    {


                        // Debit to EWallet Received
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + (int)ENAccountLedgers.EWalletReceived_191 + ",'Sales Account',1," + _rmsPay.Payment + "," + _rmsPay.Payment + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        if (!blnPartyUnderCashInHand)
                        {
                            // Credit From Party Account
                            sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks) ";
                            sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                            sql += "," + btnCustomer.Tag.ToString().ToInt32() + ",'EWallet Received',1," + _rmsPay.Payment * -1 + "," + _rmsPay.Payment * -1 + ",'','')";
                            DbHelper.ExecuteNonQuery(sql, _trans);
                        }
                        //Debit to Bank Account
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + iSelectedBankAccount + ",'EWallet Received',1," + _rmsPay.Payment + "," + _rmsPay.Payment + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);
                        //Credit From EWallet Received
                        sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                          ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                        sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iPaymentVoucherHDRID;
                        sql += "," + (int)ENAccountLedgers.EWalletReceived_191 + ",'" + sBankName + "',1," + _rmsPay.Payment * -1 + "," + _rmsPay.Payment * -1 + ",'',''," + Common.iSessionID + ")";
                        DbHelper.ExecuteNonQuery(sql, _trans);

                    }
                    #endregion
                }
            }
            if (Common.blnSalesManCommission)
            {
                dcmSalesManCommissionValue = Common.CalculateSalesmanCommission(lblwaiter.Tag.ToString().ToInt32()
                    , dtVoucherDate.Value, lblGrandAmount.Value);

                int SalesmanCommissionAccID =(int) ENAccountLedgers.ProvisionforSalesmanCommission_51 ;
                sVoucherNo = "GL-KOT-CMN-" + txtVoucherNo.Text;
                // Delete Posting
                sql = "delete from TB_ANI_VoucherDTL where FK_VoucherHDRID=" + iSalesManCommissionVoucherHDRID;
                DbHelper.ExecuteNonQuery(sql, _trans);
                sql = "delete from TB_ANI_VoucherHDR where id=" + iSalesManCommissionVoucherHDRID;
                DbHelper.ExecuteNonQuery(sql, _trans);
                if (dcmSalesManCommissionValue > 0)
                {
                    // Voucher HDR
                    sql = @"insert into TB_ANI_VoucherHDR(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                     ,VoucherNo,FK_FiscalPeriodID,VoucherDate,FK_TransactionCurrencyID,VoucherTotal,ReferenceNumber,TransactionType,FK_SessionID)
                     values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + ",'" + sVoucherNo + @"'
                     ," + Common.iCurrentFinancialPeriodID + ",'" + dtVoucherDate.Value.ToString("yyyyMMdd HH: mm: ss") + "'," + Common.iCurrencyID + @"
                     ," + dcmSalesManCommissionValue + ",'" + txtVoucherNo.Text + "','KOT'," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    sql = " select SCOPE_IDENTITY()";
                    cmd = new SqlCommand(sql);
                    cmd.Connection = _trans.Connection;
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    objResult = cmd.ExecuteScalar();
                    if (objResult != null)
                    {
                        iSalesManCommissionVoucherHDRID = objResult.ToString().ToInt32();
                    }
                    // Debit Waiter Commission Account
                    sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                    sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iSalesManCommissionVoucherHDRID;
                    sql += "," + SalesmanCommissionAccID + ",'Salesman Commission',1," + dcmSalesManCommissionValue + "," + dcmSalesManCommissionValue + ",'',''," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                    // Credit Waiter Account
                    int iWaiterAccount = Common.GetAccountIDFromEmployeeID(lblwaiter.Tag.ToString().ToInt32());
                    sql = @"insert into TB_ANI_VoucherDTL(iVersion,cAction,CreatedDate,ModifiedDate,ContextID,LoginUserID,LocationID
                ,FK_VoucherHDRID,FK_AccountID,Narration,ExRate,HomeCurrencyAmount,TransactionCurrencyAmount,Comments,Remarks,FK_SessionID) ";
                    sql += " values(1,'A',getdate(),getdate(),1," + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + iSalesManCommissionVoucherHDRID;
                    sql += "," + iWaiterAccount + ",'" + lblwaiter.Text + "',1," + dcmSalesManCommissionValue * -1 + "," + dcmSalesManCommissionValue * -1 + ",'',''," + Common.iSessionID + ")";
                    DbHelper.ExecuteNonQuery(sql, _trans);
                }
            }
            #endregion

        }
        #endregion
        #region Events
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (blnNewRecord)
            {
                lblcurrentdatetime.Text = DateTime.Now.ToString();
            }
        }

        private void KOTView_Load(object sender, EventArgs e)
        {
            chkprintwhilesave.Checked = Properties.Settings.Default.Printwhilesaving;
            iProductsPerPage = Properties.Settings.Default.NoofProductsPerPage;
            initFormats();
            initEntities();
            LoadVouchers();
            ClearAll();
            if(Properties.Settings.Default.GroupHirarchy)
            {
                LoadGroupsHirarchy();
            }
            else
            {
                LoadGroups();
            }
           
            initPoleDisplay();
            splitContainer1.SplitterDistance = Properties.Settings.Default.SplitterDistance;
            if (Properties.Settings.Default.SecondDisplay)
            {
                frmSecond = new SecondDisplayView();
                frmSecond.Show();
            }
            btnDeliveryDetails.Visible = false;
            btnDriveThruDetails.Visible = false;
            btnServiceProvider.Visible = false;
            btnTakeAwayDetails.Visible = false;
            if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
            {
                btnDeliveryDetails.Visible = true;
                btnServiceProvider.Visible = true;
            }
            if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
            {
                btnDriveThruDetails.Visible = true;
                btnServiceProvider.Visible = true;
            }
            if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
            {
                btnTakeAwayDetails.Visible = true;
                btnServiceProvider.Visible = true;
            }
            txtBarcode.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            LoadVouchers();
            ClearAll();
            lbltablename.Tag = "";
            lbltablename.Text = "";
            lblnoofguests.Text = "";
            txtBarcode.Focus();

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
                blnPartyUnderCashInHand = Common.isUnderCashInHand(btnCustomer.Tag.ToString().ToInt32());
            }
            txtBarcode.Focus();
        }

        private void btnLookup_Click(object sender, EventArgs e)
        {
            ItemSearchPOSView frm = new ItemSearchPOSView("",sNumberFormat,sQtyFormat, Properties.Settings.Default.DefaultDepo);
            frm.StartPosition = FormStartPosition.CenterParent;
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                AddProducts(frm.selectedProductID);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
          
            
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void txtAddDiscPerc_KeyUp(object sender, KeyEventArgs e)
        {
            SplitAddnlDiscountGross(true);
        }

        private void txtAddDisc_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAdditionalDiscountPercentage();
            SplitAddnlDiscountGross(false);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(SaveOrder())
            {
                if (chkprintwhilesave.Checked)
                {
                    PrintOrder();
                }
                ClearAll();
            }
            txtBarcode.Focus();
        }

        private void btnPanelDown_Click(object sender, EventArgs e)
        {
            pnlheader.Height = 150;
            btnPanelDown.Visible = false;
            btnPanelUp.Visible = true;
        }

        private void btnPanelUp_Click(object sender, EventArgs e)
        {
            pnlheader.Height = 48;
            btnPanelDown.Visible = true;
            btnPanelUp.Visible = false;
        }

        private void btnFindWaiter_Click(object sender, EventArgs e)
        {
            

        }

        private void btnkottype_Click(object sender, EventArgs e)
        {
            SelectKOTTypeView frmkot = new SelectKOTTypeView();
            if (frmkot.ShowDialog() == DialogResult.OK)
            {
                lblkottype.Text =Common.getMasterValueNameFromID( frmkot.SelectedKOTType);
                lblkottype.Tag = frmkot.SelectedKOTType;
                btnServiceCharge.Visible = false;
                btnPackingCharge.Visible = false;
                btnDeliveryCharge.Visible = false;
                btnSplitTable.Visible = false;
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Dinein)
                {
                    lbltablename.Visible = true;
                    btnTable.Visible = true;
                    lblnoofguests.Visible = true;
                    btnMergeTable.Visible = true;
                    btnServiceCharge.Visible = true;
                    btnSplitTable.Visible = true;


                }
                else
                {
                    lbltablename.Visible = false;
                    btnTable.Visible = false;
                    lblnoofguests.Visible = false;
                    btnMergeTable.Visible = false;
                    btnSplitTable.Visible = false;
                }
                btnDeliveryDetails.Visible = false;
                btnDriveThruDetails.Visible = false;
                btnServiceProvider.Visible = false;
                btnTakeAwayDetails.Visible = false;
              
               

                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
                {
                    btnServiceProvider.Visible = true;
                    btnPackingCharge.Visible = true;
                    btnTakeAwayDetails.Visible = true;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
                {
                    btnDeliveryDetails.Visible = true;
                    btnServiceProvider.Visible = true;
                    btnPackingCharge.Visible = true;
                    btnDeliveryCharge.Visible = true;
                }
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
                {
                    btnDriveThruDetails.Visible = true;
                    btnServiceProvider.Visible = true;
                    btnPackingCharge.Visible = true;
                }

            }
            txtBarcode.Focus();
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            TableSelectionView frm = new TableSelectionView(ihdrid);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                lbltablename.Tag = frm.SelectedTableID;
                lbltablename.Text = frm.SelectedTableName;
                lblnoofguests.Text = frm.iNoofChairs.ToString() ;
                
            }
            txtBarcode.Focus();
        }

        private void btnSearchBill_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
            ENMVKOTType _kottype;
            if(lblkottype.Tag.ToString().ToInt32()==(int)ENMVKOTType.Dinein)
            {
                _kottype = ENMVKOTType.Dinein;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
            {
                _kottype = ENMVKOTType.TakeAway;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.Delivery)
            {
                _kottype = ENMVKOTType.Delivery;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
            {
                _kottype = ENMVKOTType.DriveThru;
            }
            else if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.QuickServe)
            {
                _kottype = ENMVKOTType.QuickServe;
            }
            else
            {
                _kottype = 0;
            }
            int iwaiterid = lblwaiter.Tag.ToString().ToInt32();
            //Properties.Settings.Default.Lockwaiterinkotsearch
            if(Common.blnUsrLockWaiter)
            {
                if(lblwaiter.Tag.ToString().ToInt32()==0)
                {
                    AnimatedMsgBox.Show("Waiter must be selected!");
                    txtBarcode.Focus();
                    return;
                }
            }
            else
            {
                iwaiterid = 0;
            }
          

            SearchInvoiceView frm = new SearchInvoiceView(_kottype, sNumberFormat,false, iwaiterid);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                ReLoadData(frm.SelectedID);
            }
            txtBarcode.Focus();
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { txtBarcode.Focus(); return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { txtBarcode.Focus(); return; }

            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if(dv!=null)
            {
                if (dv.Row["FK_ProductID"] == DBNull.Value) { txtBarcode.Focus(); return; }
                if (dv.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.PrintedToKitchen)
                {
                    AnimatedMsgBox.Show("Can't edit printed order!");
                    txtBarcode.Focus();
                    return;
                }
                if (dv.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                {
                    AnimatedMsgBox.Show("Can't edit cancelled order!");
                    txtBarcode.Focus();
                    return;
                }

                dv.Row["Qty"] = dv.Row["Qty"].ToDecimal() + 1;
                SplitAddnlDiscountGross(false);
                
            }
            txtBarcode.Focus();
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { txtBarcode.Focus(); return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { txtBarcode.Focus(); return; }
           
            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                if (dv.Row["FK_ProductID"] == DBNull.Value) { txtBarcode.Focus(); return; }
                if (dv.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.PrintedToKitchen)
                {
                    AnimatedMsgBox.Show("Can't edit printed order!");
                    txtBarcode.Focus();
                    return;
                }
                if (dv.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                {
                    AnimatedMsgBox.Show("Can't edit cancelled order!");
                    txtBarcode.Focus();
                    return;
                }
                if (dv.Row["Qty"].ToDecimal() > 1)
                {
                    dv.Row["Qty"] = dv.Row["Qty"].ToDecimal() - 1;
                    SplitAddnlDiscountGross(false);
                }

            }
            txtBarcode.Focus();
        }

        private void btnRemoveRow_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow == null) { txtBarcode.Focus(); return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { txtBarcode.Focus(); return; }
            int iValidRowCount = Common.dtItems.AsEnumerable().Where
                (X => X.RowState != DataRowState.Deleted && X["Qty"] != null).ToList().Count;
            if(iValidRowCount<=1)
            {
                MessageBox.Show("You can't remove last item!");
                txtBarcode.Focus();
                return;
            }

            if (Properties.Settings.Default.AdminPrivilegeRemoveItem)
            {
                AdminVerificationView frm = new AdminVerificationView();
                if(frm.ShowDialog()==DialogResult.OK)
                {
                    if(!frm.blnSuccess)
                    {
                        txtBarcode.Focus();
                        return;
                    }
                }
                else
                {
                    txtBarcode.Focus();
                    return;
                }
            }

            dgItems.Rows.Remove(dgItems.CurrentRow);
            SplitAddnlDiscountGross(false);
            txtBarcode.Focus();
        }

        private void btnItemSearch_Click(object sender, EventArgs e)
        {

        }

        private void btnMakeBill_Click(object sender, EventArgs e)
        {
            if (!isCanPayorBill()) { AnimatedMsgBox.Show("Kot printing pending!"); txtBarcode.Focus(); return; }
            if(Properties.Settings.Default.showpaymentselectiononbilling)
            {
                btnPayments_Click(sender, e);
                txtBarcode.Focus();
                return;
            }
            isBilled = true;
            btnPrint.Enabled = true;
            if (SaveOrder())
            {
                PrintBill();
                ClearAll();
            }
            txtBarcode.Focus();
        }
       
        private void btnDeliveryDetails_Click(object sender, EventArgs e)
        {
            SelectDeliveryDetails();
            txtBarcode.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.AdminPrivilegeDeleteBill)
            {
                AdminVerificationView frm = new AdminVerificationView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (!frm.blnSuccess)
                    {
                        return;
                    }
                }
                else
                {
                    return;
                }
            }
            pnlmoreoptions.Visible = false;
            if (DeleteSales())
            {
                ClearAll();
            }
            txtBarcode.Focus();
        }

        private void btnCancelItem_Click(object sender, EventArgs e)
        {
            if(isBilled==true)
            {
                AnimatedMsgBox.Show("You can't cancel item after bill is generated! ");
                txtBarcode.Focus();
                return;
            }
            if (dgItems.CurrentRow == null) { txtBarcode.Focus(); return; }
            if (dgItems.CurrentRow.DataBoundItem == null) { txtBarcode.Focus(); return; }
            
            DataRowView dv = (DataRowView)dgItems.CurrentRow.DataBoundItem;
            if (dv != null)
            {
                if (AnimatedMsgBox.Show("Are you sure to cancel this item ?", "RMS", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.No)
                {
                    txtBarcode.Focus();
                    return;
                }
                if (Properties.Settings.Default.AdminPrivilegeCancelItem)
                {
                    AdminVerificationView frm = new AdminVerificationView();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        if (!frm.blnSuccess)
                        {
                            txtBarcode.Focus();
                            return;
                        }
                    }
                    else
                    {
                        txtBarcode.Focus();
                        return;
                    }
                }
                if (dv.Row["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                {
                    AnimatedMsgBox.Show("Item Already Cancelled!");
                    txtBarcode.Focus();
                    return;
                }
                if(dv.Row["OrderStatus"].ToString().ToInt32()!=(int)ItemOrderStatus.PrintedToKitchen)
                {
                    AnimatedMsgBox.Show("Item Not Printed to Kitchen!");
                    txtBarcode.Focus();
                    return ;
                }
                
                CancelReasonView _cancelReason = new CancelReasonView(dv.Row["CancelReason"].ToString());
                if (_cancelReason.ShowDialog() == DialogResult.OK)
                {
                    dv.Row["CancelReason"] = _cancelReason.sCancelReason;
                    dv.Row["OrderStatus"] = (int)ItemOrderStatus.Cancelled;
                    SplitAddnlDiscountGross(false);
                    ChangeGridStatusColor();
                }

            }
            txtBarcode.Focus();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
            if (isBilled)
            {
               
                PrintBill();
            }
            else
            {
              
                if (blnNewRecord) { AnimatedMsgBox.Show("Save before print order!"); return; }
               
                PrintOrder();
            }
            txtBarcode.Focus();
        }

        private void dgItems_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DataRow drow = getCurrentRow();
            if (drow != null)
            {
                if(dgItems.CurrentCell.OwningColumn.Name==colQty.Name)
                {
                    RateSelection(drow, ENRateSelectionFocus.Qty);
                }
                else if(dgItems.CurrentCell.OwningColumn.Name == colRate.Name)
                {
                    RateSelection(drow, ENRateSelectionFocus.Rate);
                }
                else if (dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name)
                {
                    RateSelection(drow, ENRateSelectionFocus.FreeQty);
                }
                else if (dgItems.CurrentCell.OwningColumn.Name == colFreeQty.Name)
                {
                    RateSelection(drow, ENRateSelectionFocus.Discount);
                }
                else
                {
                    RateSelection(drow, ENRateSelectionFocus.Qty);
                }

            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsView frm = new SettingsView();
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
            txtBarcode.Focus();
        }

        private void btnHold_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
            if (isBilled)
            {
                AnimatedMsgBox.Show("You can't hold invoiced bill!");
                return;
            }
            isHolded = true;
            if (SaveOrder())
            {
                ClearAll();
            }
            txtBarcode.Focus();
        }

        private void btnRetrive_Click(object sender, EventArgs e)
        {
            if (Common.blnUsrLockWaiter)
            {
                if (lblwaiter.Tag.ToString().ToInt32() == 0)
                {
                    AnimatedMsgBox.Show("Waiter must be selected!");
                    return;
                }
            }
            pnlmoreoptions.Visible = false;
            SearchInvoiceView frm = new SearchInvoiceView(_passedKotType,sNumberFormat,true,lblwaiter.Tag.ToString().ToInt32());
            if (frm.ShowDialog() == DialogResult.OK)
            {
                ReLoadData(frm.SelectedID);
            }
            txtBarcode.Focus();
        }

        private void btnKeyboard_Click(object sender, EventArgs e)
        {
            Process[] oskProcessArray = Process.GetProcessesByName("TabTip");
            foreach (Process onscreenProcess in oskProcessArray)
            {
                onscreenProcess.Kill();
            }
            System.Diagnostics.Process.Start(@"C:\Program Files\Common Files\Microsoft Shared\ink\TabTip.exe");
        }

        private void KOTView_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.F3)
            {
                btnCustomer_Click(sender, e);
            }
            if (e.KeyCode == Keys.F6)
            {
                btnKitchenNote2_Click(sender, e);
            }
            if (e.KeyCode==Keys.Add)
            {
                btnPlus_Click(sender, e);
            }
            if(e.KeyCode==Keys.Subtract)
            {
                btnMinus_Click(sender, e);
            }
            if(e.KeyCode==Keys.F9)
            {
                if (lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.TakeAway)
                {
                    SelectDriveThruDetails(ENMVKOTType.TakeAway);
                }
                else if(lblkottype.Tag.ToString().ToInt32() == (int)ENMVKOTType.DriveThru)
                {
                    SelectDriveThruDetails(ENMVKOTType.DriveThru);
                }
            }
        }

        private void lblTotalTaxCap_Click(object sender, EventArgs e)
        {
            decimal dcmCGSTAmount = Common.dtItems.AsEnumerable().Where(x =>x.RowState!=DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["CGSTAmount"].ToString().ToDecimal());
            decimal dcmSGSTAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["SGSTAmount"].ToString().ToDecimal());
            decimal dcmIGSTAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["IGSTAmount"].ToString().ToDecimal());
            decimal dcmVATAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["VATAmount"].ToString().ToDecimal());
            decimal dcmTax1Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax1Amount"].ToString().ToDecimal());
            decimal dcmTax2Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax2Amount"].ToString().ToDecimal());
            decimal dcmTax3Amount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
                .Sum(y => y["Tax3Amount"].ToString().ToDecimal());

            TaxDetailsView frm = new TaxDetailsView(sNumberFormat, dcmVATAmount, dcmCGSTAmount, dcmSGSTAmount, dcmIGSTAmount, dcmTax1Amount, dcmTax2Amount, dcmTax3Amount);
            frm.ShowDialog();
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.Add)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Return)
            {
                ReadBarcode(txtBarcode.Text);
                txtBarcode.Text = "";
                e.Handled = true;
            }
        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
          

            
        }
      
        private void btnDriveThruDetails_Click(object sender, EventArgs e)
        {
            SelectDriveThruDetails(ENMVKOTType.DriveThru);
            txtBarcode.Focus();
        }

        private void btnMergeTable_Click(object sender, EventArgs e)
        {
            if(lblkottype.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("KOT Type must be selected before merge!");
                txtBarcode.Focus();
                return;
            }
            if(lbltablename.Tag==null || lbltablename.Text.Trim()=="")
            {
                AnimatedMsgBox.Show("Current Table must be selected before merge!");
                txtBarcode.Focus();
                return;
            }
            if(AnimatedMsgBox.Show("Are you sure to merge tables ? this will clear orders of selected table ? ","RMS",AnimatedMsgBox.Buttons.YesNo
                ,AnimatedMsgBox.Icon.Question)==DialogResult.No)
            {
                txtBarcode.Focus();
                return;
            }
            TableSelectionView frm = new TableSelectionView(0,true);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                if(frm.SelectedTableID==lbltablename.Tag.ToString().ToInt32())
                {
                    AnimatedMsgBox.Show("You can't merge same table!");
                    txtBarcode.Focus();
                    return ;
                }
                MergeTable(frm.SelectedTableID);
                

            }
            txtBarcode.Focus();

        }
        private void btnEwallet_Click(object sender, EventArgs e)
        {
            EwalletPay();
            if (entRMSPayments.Count > 0)
            {
                chkcomplimentary.Enabled = false;
            }
            txtBarcode.Focus();
        }
        private void btnServiceProvider_Click(object sender, EventArgs e)
        {
            SelectServiceProvider();
            txtBarcode.Focus();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            flowlayoutproducts.Visible = false;
            flowlayoutgroups.Visible = true;
            flowpages.Visible = false;
            if(Properties.Settings.Default.GroupHirarchy)
            {
                string sql = @"select FK_Under from TB_ADM_ProductGroup where id=" + iCurrentGroupID;
                string sPreGroupID = DbHelper.ExecuteScalar2(sql);
                int iPreviousGroup = sPreGroupID.ToInt32();

                if (iPreviousGroup != 0)
                {
                   LoadGroupsById(iPreviousGroup); 
                }
                else
                {
                    btnBack.Enabled = false;
                    LoadGroupsHirarchy();
                }
            }
           
            
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            if(chkcomplimentary.Checked)
            {
                AnimatedMsgBox.Show("Not able to pay on complimentary bill!");
                txtBarcode.Focus();
                return;
            }
            if(!Common.blnUsrPayment)
            {
                AnimatedMsgBox.Show("You don't have previleges to make payments!");
                txtBarcode.Focus();
                return;
            }
            pnlpayments.Visible = true;
            
        }

        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = true;
            txtBarcode.Focus();
        }

        private void txtAddDiscPerc_Enter(object sender, EventArgs e)
        {
            pnlnumpad.Visible = true;
        }

        private void txtAddDiscPerc_Leave(object sender, EventArgs e)
        {
            pnlnumpad.Visible = false;
        }

        private void txtAddDisc_Enter(object sender, EventArgs e)
        {
            pnlnumpad.Visible = true;
        }

        private void txtAddDisc_Leave(object sender, EventArgs e)
        {
            pnlnumpad.Visible = false;
        }

        private void txtAddnlRoundoff_Enter(object sender, EventArgs e)
        {
            pnlnumpad.Visible = true;
        }

        private void txtAddnlRoundoff_Leave(object sender, EventArgs e)
        {
            pnlnumpad.Visible = false;
        }

        private void txtnoofguests_Enter(object sender, EventArgs e)
        {
            pnlnumpad.Visible = true;
        }

        private void txtnoofguests_Leave(object sender, EventArgs e)
        {
            pnlpayments.Visible = false;
        }

        private void txtMobileNo_Enter(object sender, EventArgs e)
        {
            
        }

        private void txtMobileNo_Leave(object sender, EventArgs e)
        {
            
        }

        private void btnclosenumpad_Click(object sender, EventArgs e)
        {
            pnlnumpad.Visible = false;
        }

        private void btnclosemore_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
        }

        private void btnclosepay_Click(object sender, EventArgs e)
        {
            pnlpayments.Visible = false;
        }

        private void btnNumPad_Click(object sender, EventArgs e)
        {
            pnlnumpad.Visible = true;
            txtBarcode.Focus();
        }

        private void btnAddnlDisc_Click(object sender, EventArgs e)
        {
            if(chkcomplimentary.Checked)
            {
                AnimatedMsgBox.Show("Complimentary bill!");
                txtBarcode.Focus();
                return;
            }
            if (!isCanPayorBill()) 
            {
                AnimatedMsgBox.Show("Kot printing pending!");
                txtBarcode.Focus();
                return;
            }
            if(pnlAddnlDiscount.Visible)
            {
                pnlAddnlDiscount.Visible = false;
                txtBarcode.Focus();
            }
            else
            {
                pnlAddnlDiscount.Visible = true;
                txtAddDiscPerc.Focus();
            }
            txtBarcode.Focus();
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            pnlAddnlDiscount.Visible = false;
            txtBarcode.Focus();
        }

        private void txtAddDiscPerc_MouseClick(object sender, MouseEventArgs e)
        {
            txtAddDiscPerc.SelectionStart = 0;
            txtAddDiscPerc.SelectionLength = txtAddDiscPerc.Text.Length;
        }

        private void txtAddDisc_MouseClick(object sender, MouseEventArgs e)
        {
           txtAddDisc.SelectionStart = 0;
           txtAddDisc.SelectionLength = txtAddDisc.Text.Length;
        }

        private void btnCloseAdnlDisc_Click(object sender, EventArgs e)
        {
            pnlAddnlDiscount.Visible = false;
        }

        private void txtAddnlRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
            SplitAddnlDiscountGross(false);
        }

        private void txtAddnlRoundoff_MouseClick(object sender, MouseEventArgs e)
        {
            txtAddnlRoundoff.SelectionStart = 0;
            txtAddnlRoundoff.SelectionLength = txtAddnlRoundoff.Text.Length;
        }

        private void btnoktotals_Click(object sender, EventArgs e)
        {
            pnlTotals.Visible = false;
        }

        private void btntotals_Click(object sender, EventArgs e)
        {
            pnlTotals.Visible = !pnlTotals.Visible;
            txtBarcode.Focus();
        }

        private void btnDeliveryMan_Click(object sender, EventArgs e)
        {
            SelectDeliveryMan();
            txtBarcode.Focus();
        }
        private void btnWaiter_Click(object sender, EventArgs e)
        {
            SelectWaiter();
            txtBarcode.Focus();
        }

        private void btnServiceCharge_Click(object sender, EventArgs e)
        {
            if(Properties.Settings.Default.ServiceChargeAccount==0)
            {
                SelectAdditionalChargeAccount(ENAdditionalChargeType.ServiceCharge);
            }
            
            decimal dcmBillAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
               .Sum(y => y["NetAmount"].ToString().ToDecimal());
            AdditionalChargeView frm = new AdditionalChargeView(ENAdditionalChargeType.ServiceCharge, dcmBillAmount, dcmServiceChargePercentage,dcmServiceCharge,sNumberFormat);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                dcmServiceChargePercentage = frm.dcmPercentage;
                dcmServiceCharge = frm.dcmAmount;
                SplitAddnlDiscountGross(false);
            }
            txtBarcode.Focus();
        }

        private void btnPackingCharge_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.PackingChargeAccount == 0)
            {
                SelectAdditionalChargeAccount(ENAdditionalChargeType.PackingCharge);
            }
            decimal dcmBillAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
              .Sum(y => y["NetAmount"].ToString().ToDecimal());
            AdditionalChargeView frm = new AdditionalChargeView(ENAdditionalChargeType.PackingCharge, dcmBillAmount, dcmPackingChargePercentage, dcmPackingCharge,sNumberFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dcmPackingChargePercentage = frm.dcmPercentage;
                dcmPackingCharge = frm.dcmAmount;
                SplitAddnlDiscountGross(false);
            }
            txtBarcode.Focus();
        }

        private void btnDeliveryCharge_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.DeliveryChargeAccount == 0)
            {
                SelectAdditionalChargeAccount(ENAdditionalChargeType.DeliveryCharge);
            }
            decimal dcmBillAmount = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted && x["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.Cancelled)
              .Sum(y => y["NetAmount"].ToString().ToDecimal());
            AdditionalChargeView frm = new AdditionalChargeView(ENAdditionalChargeType.DeliveryCharge, dcmBillAmount, dcmDeliveryChargePercentage, dcmDeliveryCharge,sNumberFormat);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                dcmDeliveryChargePercentage = frm.dcmPercentage;
                dcmDeliveryCharge = frm.dcmAmount;
                SplitAddnlDiscountGross(false);
            }
            txtBarcode.Focus();
        }

        private void lblUserCaption_Click(object sender, EventArgs e)
        {

        }

        private void btnSplitTable_Click(object sender, EventArgs e)
        {
            if (isBilled) { AnimatedMsgBox.Show("You can't transfer billed items to another table!"); txtBarcode.Focus(); return; }

            if(Common.dtItems.Rows.Count<2)
            {
                AnimatedMsgBox.Show("Nothing to transfer!");
                txtBarcode.Focus();
                return;
            }
            if(lblkottype.Tag==null || lblkottype.Tag.ToString().Trim()=="")
            {
                AnimatedMsgBox.Show("Kot Type must be selected!");
                txtBarcode.Focus();
                return;
            }
            if(lblwaiter.Tag==null || lblwaiter.Tag.ToString().Trim()=="")
            {
                AnimatedMsgBox.Show("Waiter must be selected!");
                txtBarcode.Focus();
                return;
            }
            if (lbltablename.Tag == null || lbltablename.Tag.ToString().Trim() == "")
            {
                AnimatedMsgBox.Show("Table must be selected!");
                txtBarcode.Focus();
                return;
            }
          
            TableSplittingView frm = new TableSplittingView(Common.dtItems,dtVoucherDate.Value
                ,lblkottype.Tag.ToString().ToInt32()
                ,lblwaiter.Tag.ToString().ToInt32(),lbltablename.Tag.ToString().ToInt32(),sNumberFormat,sQtyFormat);
            if(frm.ShowDialog()==DialogResult.OK)
            {
                DataTable dtCopy = Common.dtItems.Copy();
                foreach (DataRow drow in dtCopy.Rows)
                {
                    if (frm.selectedItems.Where(x => x["slno"].ToString().ToInt32() == drow["slno"].ToString().ToInt32()).Any())
                    {
                        DataRow drowSearch = Common.dtItems.AsEnumerable().Where(x => x.RowState != DataRowState.Deleted &&
                          x["slno"].ToString().ToInt32() == drow["slno"].ToString().ToInt32()).SingleOrDefault();
                        if(drowSearch!=null)
                        {
                            Common.dtItems.Rows.Remove(drowSearch);
                        }
                    }
                }
                int i = 1;
                foreach(DataRow drow in Common.dtItems.Rows)
                {
                    drow["slno"] = i;
                    i++;
                }
               dgItems.Refresh();
                CalcGrandTotal();
            }
            txtBarcode.Focus();
        }

        private void btncustomerbill_Click(object sender, EventArgs e)
        {
            if (!isCanPayorBill()) { AnimatedMsgBox.Show("Kot printing pending!"); txtBarcode.Focus(); return; }
            PrintBill();
            if(Properties.Settings.Default.ClearAftercustomerBill)
            {
                ClearAll();
            }
            txtBarcode.Focus();
        }

        private void btncredit_Click(object sender, EventArgs e)
        {
            if (Properties.Settings.Default.showpaymentselectiononbilling)
            {
                isBilled = true;
                btnPrint.Enabled = true;
                if (SaveOrder())
                {
                    PrintBill();
                    ClearAll();
                }
            }
            pnlpayments.Visible = false;
            if (entRMSPayments.Count > 0)
            {
                chkcomplimentary.Enabled = false;
            }
            txtBarcode.Focus();
        }

        private void btnlocksplitter_Click(object sender, EventArgs e)
        {
            if(!splitContainer1.IsSplitterFixed)
            {
                splitContainer1.IsSplitterFixed = true;
                btnlocksplitter.Image = Properties.Resources.Lock;
                toolTip1.SetToolTip(btnlocksplitter, "Click to unlock split container!");
            }
            else
            {
                splitContainer1.IsSplitterFixed =false;
                btnlocksplitter.Image = Properties.Resources.Unlock;
                toolTip1.SetToolTip(btnlocksplitter, "Click to lock split container!");
            }
        }

        private void btnKitchenNote_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
            if (isBilled) { AnimatedMsgBox.Show("Not able to add kitchen notes in Billed Item"); return; }
            DataRow drow= getCurrentRow();
            if (drow != null)
            {
                string sNotes = drow["KitchenNote"].ToString();
                KitchenNoteView frm = new KitchenNoteView(sNotes);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    drow["KitchenNote"] = frm.sKitchenNotes;
                    drow["ProductName"] = drow["ActualPName"].ToString() + Environment.NewLine
                        + drow["Modifiers"].ToString() + Environment.NewLine + drow["KitchenNote"].ToString();
                }
            }
            txtBarcode.Focus();
        }

        private void KOTView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (Properties.Settings.Default.SecondDisplay && frmSecond != null)
            {
                frmSecond.Close();
            }
            Properties.Settings.Default.Printwhilesaving = chkprintwhilesave.Checked;
            Properties.Settings.Default.SplitterDistance = splitContainer1.SplitterDistance;
            Properties.Settings.Default.Save();
            string sql = "update TB_RMS_APISettings set PrintWhileSaving=" + (chkprintwhilesave.Checked ? 1 : 0);
            DbHelper.ExecuteNonQuery(sql);
            this.Dispose();
            GC.Collect();

        }
         private void btnCardPay_Click(object sender, EventArgs e)
        {
            CardPay();
            if (entRMSPayments.Count > 0)
            {
                chkcomplimentary.Enabled = false;
            }
            txtBarcode.Focus();
        }
        private void btnCashPay_Click(object sender, EventArgs e)
        {
            CashPay();
            if(entRMSPayments.Count>0)
            {
                chkcomplimentary.Enabled = false;
            }
            txtBarcode.Focus();
        }

        private void btnTakeAwayDetails_Click(object sender, EventArgs e)
        {
            SelectDriveThruDetails(ENMVKOTType.TakeAway);
            txtBarcode.Focus();
        }

        private void btnSaveOnly_Click(object sender, EventArgs e)
        {
            isBilled = true;
            if (SaveOrder())
            {
                if(chkprintwhilesave.Checked)
                {
                    if (Properties.Settings.Default.OrderPrintInDirectBill)
                    {
                        PrintOrder();
                    }
                    if(Properties.Settings.Default.BillPrintInDirectBill)
                    {
                        PrintBill();
                    }
                    
                }
                ClearAll();
            }
            txtBarcode.Focus();
        }

        private void btnCancelOrder_Click(object sender, EventArgs e)
        {
            if (isBilled == true)
            {
                AnimatedMsgBox.Show("You can't cancel item after bill is generated! ");
                txtBarcode.Focus();
                return;
            }
            if (dgItems.Rows.Count <= 0)
            {
                AnimatedMsgBox.Show("Atleast one row must be entered in grid! ");
                txtBarcode.Focus();
                return;
            }
            if (AnimatedMsgBox.Show("Are you sure to cancel this item ?", "RMS", AnimatedMsgBox.Buttons.YesNo, AnimatedMsgBox.Icon.Question) == DialogResult.No)
            {
                txtBarcode.Focus();
                return;
            }
            if (Properties.Settings.Default.AdminPrivilegeCancelFullOrder)
            {
                AdminVerificationView frm = new AdminVerificationView();
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    if (!frm.blnSuccess)
                    {
                        txtBarcode.Focus();
                        return;
                    }
                }
                else
                {
                    txtBarcode.Focus();
                    return;
                }
            }
            bool blnsaveok = true;
            string sCancelReason = "";
            CancelReasonView _cancelReason = new CancelReasonView("");
            if (_cancelReason.ShowDialog() == DialogResult.OK)
            {
                sCancelReason= _cancelReason.sCancelReason;
            }
            foreach (DataRow drow in Common.dtItems.Rows)
            {
                if (drow.RowState == DataRowState.Deleted) { continue; }
                if (drow["FK_ProductID"] != DBNull.Value)
                {
                    if (drow["OrderStatus"].ToString().ToInt32() == (int)ItemOrderStatus.Cancelled)
                    {
                        continue;
                    }
                    if (drow["OrderStatus"].ToString().ToInt32() != (int)ItemOrderStatus.PrintedToKitchen)
                    {
                        MessageBox.Show("Item not printed to kitchen");
                        blnsaveok = false;
                        continue;
                    }
                    drow["OrderStatus"] = (int)ItemOrderStatus.Cancelled;
                    drow["CancelReason"] = sCancelReason;
                }
            }
            SplitAddnlDiscountGross(false);
            ChangeGridStatusColor();
            if (blnsaveok)
            {
                btnSave_Click(sender, e);
            }
            txtBarcode.Focus();
        }
        private void btnMorePay_Click(object sender, EventArgs e)
        {
            MorePay();
            if (entRMSPayments.Count > 0)
            {
                chkcomplimentary.Enabled = false;
            }
            txtBarcode.Focus();

        }

        private void chkcomplimentary_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void chkcomplimentary_MouseEnter(object sender, EventArgs e)
        {
            if (entRMSPayments.Count > 0)
            {
                chkcomplimentary.Checked = false;
            }
        }

        private void btnKitchenNote2_Click(object sender, EventArgs e)
        {
            pnlmoreoptions.Visible = false;
            if (isBilled) { AnimatedMsgBox.Show("Not able to add kitchen notes in Billed Item"); return; }
            DataRow drow = getCurrentRow();
            if (drow != null)
            {
                string sNotes = drow["KitchenNote"].ToString();
                KitchenNoteView frm = new KitchenNoteView(sNotes);
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    drow["KitchenNote"] = frm.sKitchenNotes;
                    drow["ProductName"] = drow["ActualPName"].ToString() + Environment.NewLine
                        + drow["Modifiers"].ToString() + Environment.NewLine + drow["KitchenNote"].ToString();
                }
            }
            txtBarcode.Focus();
        }
        #endregion

        #region Bundling

        private void DeleteBundle()
        {
            using (SqlConnection conn = new SqlConnection(DbHelper.sConnectionstring))
            {
                conn.Open();
                SqlTransaction _trans = conn.BeginTransaction();
                try
                {

                    SqlCommand cmd;
                    int ibundlehdrid = 0;
                    string sql = @"select id,FK_KOTHDRID,FK_KOTDTLID,FK_BundlingHDRID from TB_RMS_KOTBundlingMapping where 
                FK_KOTHDRID=" + ihdrid;
                    DataTable dtOldBundling = new DataTable();
                    dtOldBundling = DbHelper.FillData(sql);

                    sql = "delete from TB_RMS_KOTBundlingMapping where FK_KOTHDRID=" + ihdrid;
                    cmd = new SqlCommand(sql, _trans.Connection);
                    cmd.CommandType = CommandType.Text;
                    cmd.Transaction = _trans;
                    cmd.CommandTimeout = 0;
                    cmd.ExecuteNonQuery();
                    //DataTable dtOldBundlingdtls = new DataTable();
                    foreach (DataRow dr in dtOldBundling.Rows)
                    {
                        ibundlehdrid = dr["FK_BundlingHDRID"].ToString().ToInt32();
                        //dtOldBundlingdtls = new DataTable();
                        //sql = "select id,FK_ProductID,FK_UnitID,Qty from TB_ANI_BundlingDTL where FK_BundlingHDRID=" + ibundlehdrid;
                        //dtOldBundlingdtls = DbHelper.FillData(sql);
                        //foreach (DataRow drDtl in dtOldBundlingdtls.Rows)
                        //{
                        //    int ibundledtlid = drDtl["id"].ToString().ToInt32();
                        //    sql = "delete from TB_ANI_BundlingDTL where FK_BundlingHDRID=" + ibundlehdrid + " and id=" + ibundledtlid;
                        //    cmd = new SqlCommand(sql, _trans.Connection);
                        //    cmd.CommandType = CommandType.Text;
                        //    cmd.Transaction = _trans;
                        //    cmd.CommandTimeout = 0;
                        //    cmd.ExecuteNonQuery();
                        //}
                        sql = "delete from TB_ANI_BundlingDTL WHERE FK_BundlingHDRID=" + ibundlehdrid;
                        cmd = new SqlCommand(sql, _trans.Connection);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                        sql = "delete from TB_ANI_BundlingHDR where id=" + ibundlehdrid;
                        cmd = new SqlCommand(sql, _trans.Connection);
                        cmd.CommandType = CommandType.Text;
                        cmd.Transaction = _trans;
                        cmd.CommandTimeout = 0;
                        cmd.ExecuteNonQuery();

                    }
                  
                  
                    _trans.Commit();
                }
                catch (Exception ex)
                {
                    _trans.Rollback();
                    throw ex;
                }
                finally
                {
                    conn.Close();
                }
            }

        }
        private void MakeBundle(DataRow drow,SqlTransaction _trans,int idtlid)
        {
            string sql = "";
            int iproductID = drow["FK_ProductID"].ToString().ToInt32();
            decimal dcmMainRate= drow["Rate"].ToString().ToDecimal();
            decimal dcmMainQty= drow["Qty"].ToString().ToDecimal();
            decimal dcmMainFreeQty= drow["FreeQty"].ToString().ToDecimal();
            int? iUnitID=null;
            if (drow["FK_UnitID"] != DBNull.Value)
            {
                iUnitID = drow["FK_UnitID"].ToString().ToInt32();
                sql = "select id,FK_ProductID,FK_UnitID,Qty from TB_ANI_BundleComponentHDR where FK_ProductID=" + iproductID + " and FK_UnitID=" + iUnitID;
            }
            else
            {
                sql = "select id,FK_ProductID,FK_UnitID,Qty from TB_ANI_BundleComponentHDR where FK_ProductID=" + iproductID + " and FK_UnitID is null ";
            }
            DataTable dtComponentHDR = new DataTable();
            dtComponentHDR= DbHelper.FillData(sql);
            int iComponentHDRID;
            decimal dcmComponentQty;
            int iBundlehdrid=0;
            decimal dcmGrandTotal = 0;
            decimal dcmCost = 0;
            string sBundleNo = "";
            DataTable dtComponetDTLs = new DataTable();
            List<BundleDTL> entBundlingdtls = new List<BundleDTL>();
            if (dtComponentHDR.Rows.Count > 0)
            {
                iComponentHDRID = dtComponentHDR.Rows[0]["id"].ToString().ToInt32();
                dcmComponentQty = dtComponentHDR.Rows[0]["Qty"].ToString().ToDecimal();
                sql = " select id, slno, FK_ProductID, FK_UnitID, Qty from TB_ANI_BundleComponentDTL WHERE FK_BundleComponentHDRID=" + iComponentHDRID;
                dtComponetDTLs = DbHelper.FillData(sql);
                entBundlingdtls = dtComponetDTLs.AsEnumerable().Select(x => new BundleDTL
                {
                    id = x["id"].ToString().ToInt32(),
                    iProductID = x["FK_ProductID"].ToString().ToInt32(),
                    Qty = x["Qty"].ToString().ToDecimal(),
                    Rate = 0,
                    Amount = 0,
                    slno = x["slno"].ToString().ToInt32(),
                    UnitID = x["FK_UnitID"].ToString().ToInt32()
                }).ToList();

                foreach (BundleDTL dtl in entBundlingdtls)
                {
                    dtl.Rate = GetDefaultRate(dtl.iProductID, dtl.UnitID,_trans);
                    dtl.Qty = dtl.Qty / dcmComponentQty * (dcmMainQty + dcmMainFreeQty);
                    dtl.Amount = dtl.Rate * dtl.Qty;
                }
                dcmGrandTotal = entBundlingdtls.Sum(x => x.Amount);
                dcmCost = dcmGrandTotal / (dcmMainQty + dcmMainFreeQty);

                sBundleNo = GetBundleSeqNo("",_trans);
                sql = "";
                string sqlFields = "", sqlValues = "";
                sqlFields = "iVersion,"; sqlValues = "'1',";
                sqlFields += "cAction,"; sqlValues += "'A',";
                sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                sqlFields += "ContextID,"; sqlValues += "1,";
                sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                sqlFields += "VoucherNo,"; sqlValues += "'" + sBundleNo + "',";
                sqlFields += "VoucherDate,"; sqlValues += "'" + dtVoucherDate.Value.ToString("yyyyMMdd HH:mm:ss") + "',";
                sqlFields += "FK_DepoBranchID,"; sqlValues += +Properties.Settings.Default.DefaultDepo + ",";
                sqlFields += "Remarks,"; sqlValues += "'',";
                sqlFields += "UnBundling,"; sqlValues += "0,";
                sqlFields += "FK_ProductID,"; sqlValues += +iproductID + ",";
                if (iUnitID != null)
                {
                    sqlFields += "FK_UnitID,"; sqlValues += +iUnitID + ",";
                }
                sqlFields += "Rate,"; sqlValues += +dcmMainRate + ",";
                sqlFields += "Qty,"; sqlValues += +dcmMainQty + dcmMainFreeQty + ",";
                sqlFields += "Amount,"; sqlValues += +(dcmMainRate * dcmMainQty) + ",";
                sqlFields += "Cost,"; sqlValues += +dcmCost + ",";
                sqlFields += "Sanctioned,"; sqlValues += "1,";
                sqlFields += "GrandTotal,"; sqlValues += +dcmGrandTotal + ",";
                sqlFields += "FinancialPeriodID"; sqlValues += +Common.iCurrentFinancialPeriodID + "";
                sql = "insert into TB_ANI_BundlingHDR (" + sqlFields + ") values(" + sqlValues + ")";
                SqlCommand cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text;
                cmd.Transaction = _trans;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();

                sql = " select SCOPE_IDENTITY()";
                cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text;
                cmd.Transaction = _trans;
                cmd.CommandTimeout = 0;
                object objResult = cmd.ExecuteScalar();
                if (objResult != null)
                {
                    iBundlehdrid = objResult.ToString().ToInt32();
                }
                sql = "delete from TB_ANI_BundlingDTL WHERE FK_BundlingHDRID=" + iBundlehdrid;
                cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text;
                cmd.Transaction = _trans;
                cmd.CommandTimeout = 0;
                cmd.ExecuteNonQuery();
                int i = 1;
                foreach (BundleDTL dtl in entBundlingdtls)
                {
                    sqlFields = "iVersion,"; sqlValues = "'1',";
                    sqlFields += "cAction,"; sqlValues += "'A',";
                    sqlFields += "CreatedDate,"; sqlValues += "getdate(),";
                    sqlFields += "ModifiedDate,"; sqlValues += "getdate(),";
                    sqlFields += "ContextID,"; sqlValues += "1,";
                    sqlFields += "LoginUserID,"; sqlValues += +Common.iCurrentUserID + ",";
                    sqlFields += "LocationID,"; sqlValues += +Common.iCurrentBranchID + ",";
                    sqlFields += "FK_ProductID,"; sqlValues += + dtl.iProductID + ",";
                    if (dtl.UnitID!=0)
                    {
                        sqlFields += "FK_UnitID,"; sqlValues += + dtl.UnitID + ",";
                    }
                    sqlFields += "SlNo,"; sqlValues += +i + ",";
                    sqlFields += "FK_BundlingHDRID,"; sqlValues += +iBundlehdrid + ",";
                    sqlFields += "Rate,"; sqlValues += + dtl.Rate + ",";
                    sqlFields += "Qty,"; sqlValues += + dtl.Qty + ",";
                    sqlFields += "Amount"; sqlValues += + dtl.Amount + "";

                    sql = "insert into TB_ANI_BundlingDTL(" + sqlFields + ") values(" + sqlValues + ")";

                    cmd = new SqlCommand(sql, _trans.Connection);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandTimeout = 0;
                    cmd.Transaction = _trans;
                    cmd.ExecuteNonQuery();
                    i++;
                }
                // Updating Cost 
                sql = @"update TB_ADM_ProductRates set PurchaseRate=" + dcmCost + @" where FK_ProductID=" + iproductID;
                if (iUnitID != null)
                {
                    sql = sql + "  AND FK_UnitID=" + iUnitID;
                }
                else
                {
                    sql = sql + "  AND FK_UnitID is null ";
                }
                sql = sql + "   and FK_BatchID is null and FK_RateID is null and isDefault = 1 ";
                cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.Transaction = _trans;
                cmd.ExecuteNonQuery();
                // Save to Mapping
                sql = @"insert into TB_RMS_KOTBundlingMapping(LoginUserID,LocationID,FK_KOTHDRID,FK_KOTDTLID,FK_BundlingHDRID) 
                    values(" + Common.iCurrentUserID + "," + Common.iCurrentBranchID + "," + ihdrid + "," + idtlid + "," + iBundlehdrid + ")";
                cmd = new SqlCommand(sql, _trans.Connection);
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 0;
                cmd.Transaction = _trans;
                cmd.ExecuteNonQuery();
            }
        }
        
        public string GetBundleSeqNo(string sVno,SqlTransaction _trans)
        {
            string sBundleNo = "";
            int iPurchaseTypeID = 0;
            int iDepoID = Properties.Settings.Default.DefaultDepo;
            sBundleNo = Common.getSequenceNoBundle((int)ENMVMTTransactionType.Bundling, iPurchaseTypeID, iDepoID, sVno, Common.iCurrentFinancialPeriodID, _trans);
            if (sBundleNo == "")
            {
                sBundleNo = "BND1";
            }
            return sBundleNo;
        }
        private decimal GetDefaultRate(int iProductID,int iUnitID,SqlTransaction _trans)
        {
            decimal dcmRate = 0;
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
            SqlCommand cmd = new SqlCommand(sql);
            cmd.Connection = _trans.Connection;
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 0;
            cmd.Transaction = _trans;
            SqlDataAdapter dad = new SqlDataAdapter(cmd);
            dad.Fill(dtRates);
            if (dtRates.Rows.Count > 0)
            {
                dcmRate = dtRates.Rows[0]["PurchaseRate"].ToString().ToDecimal();
            }
            else
            {
                dcmRate = 0;
            }
            return dcmRate;
        }
        #endregion
    }
}
