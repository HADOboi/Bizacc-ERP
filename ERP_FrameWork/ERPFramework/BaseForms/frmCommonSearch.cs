using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.Entity.Core.Objects.DataClasses;
using atACCORM;
//using atACC.Common;
using atACC.CommonExtensions;
using System.Data.Objects;
namespace atACCFramework.BaseClasses
{
    public partial class frmCommonSearch : FormBase
    {
        #region Private Variables
        atACCContextEntities db;
        public IEnumerable<Object> SearchEntityList { get; set; }
        public Object selectedEntity;
        public List<EntityField> SearchFields;
        public int MVTransactionType;
        string m_NumberFormat;
        #endregion
        #region Constructor
        public frmCommonSearch()
        {
            DoubleBuffered = true;
            InitializeComponent();
            db = atContext.CreateContext();
            m_NumberFormat = m_NumberFormat = "N" + GlobalFunctions2.CompanyNoofDecimals;
        }
        #endregion
        #region Public Properties
        public string sGuidID { get { return dgSearch.sGridID; } set { dgSearch.sGridID = value; } }
        #endregion
        #region Private Methods
        private bool isFwkField(string sFieldName)
        {
            bool isFound=false;
            switch (sFieldName)
            {
                case "iVersion":
                    isFound = true;
                    break;
                case "cAction":
                    isFound = true;
                    break;
                case "ContextID":
                    isFound = true;
                    break;
                case "LoginUserID":
                    isFound = true;
                    break;
                case "LocationID":
                    isFound = true;
                    break;
            }
            return isFound;
        }
        private void fillFields()
        {
            int iSelectedIndex = 0;
            cbFields.Items.Clear();
            foreach (EntityField fld in SearchFields)
            {
                if (!isFwkField(fld.DisplayName))
                {
                    cbFields.Items.Add(fld.DisplayName);
                    if (fld.DisplayName.Contains("Name")) iSelectedIndex = cbFields.Items.Count - 1;
                }
            }
            if(cbFields.Items.Count > 0)
                cbFields.SelectedIndex = iSelectedIndex;
        }
		private void FormatDecimalColumns()
		{
			foreach(DataGridViewColumn item in dgSearch.Columns)
			{
				Type colType = item.ValueType;
				if(colType != null)
				{
					if(colType.FullName.Contains(typeof(System.Decimal).FullName))
					{
						if(item.HeaderText.Contains("Qty"))
						{
							item.DefaultCellStyle.Format = GlobalFunctions2.NmChar + GlobalFunctions2.CompanyNoofDecimalsQty;
							item.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
						}
						else
						{
							item.DefaultCellStyle.Format = GlobalFunctions2.NmChar + GlobalFunctions2.CompanyNoofDecimals;
							item.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
						}
					}
				}
			}
		}
        private void fnSearch()
        {

            string SelectedName = cbFields.Text;
            if (SearchFields.Where(x => x.DisplayName == SelectedName).ToList().Count <= 0) { return; }
            EntityField entField = SearchFields.Where(x => x.DisplayName == SelectedName).Single();
            string DataType = entField.DataType;
            bndSearch.DataSource = SearchEntityList;
            switch (DataType)
            {
                case "System.String":
                    bndSearch.DataSource = SearchEntityList.Where(x => x.GetType().GetProperty(cbFields.Text).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
                    break;
                case "System.Int32":
                    bndSearch.DataSource = SearchEntityList.Where(x => x.GetType().GetProperty(cbFields.Text).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
                    break;
                case "System.DateTime":
                    bndSearch.DataSource = SearchEntityList.Where(x => x.GetType().GetProperty(cbFields.Text).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
                    break;
                case "System.Nullable`1[System.Decimal]":
                    bndSearch.DataSource = SearchEntityList.Where(x => x.GetType().GetProperty(cbFields.Text).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
                    break;
                case "":
                    bndSearch.DataSource = SearchEntityList.Where(x => x.GetType().GetProperty(cbFields.Text).GetValue(x, null).ToString().ToUpper().Contains(txtSearch.Text.ToUpper())).ToList();
                    break;
                default:

                    break;

            }


        }
        private void fnSetGridID()
        {
            switch (MVTransactionType)
            {

                case (int)ENMVMTTransactionType.Purchase:
                    dgSearch.sGridID = "13D23555-D255-4990-B1EE-334E48675D92";
                    break;
                case (int)ENMVMTTransactionType.WAC:
                    dgSearch.sGridID = "00BFA705-8B10-48AE-A44E-A2AAF3F5DFBE";
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseInvoice:
                    dgSearch.sGridID = "876195AB-0617-446E-95EC-14EAAAC2AA86";
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseOrder:
                    dgSearch.sGridID = "7D154869-1109-4318-AB2E-E166B42ECF7F";
                    break;
                case (int)ENMVMTTransactionType.CashReceipt:
                case (int)ENMVMTTransactionType.ContraVoucher:
                case (int)ENMVMTTransactionType.CashPayment:
                case (int)ENMVMTTransactionType.BankReceipt:
                case (int)ENMVMTTransactionType.BankPayment:
                    dgSearch.sGridID = "AFC40E79-4620-4DF9-90E8-9CFC054F3C0C";
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesInvoice:
                    dgSearch.sGridID = "019AF554-4F89-4A0D-B797-63A3CC93EABF";
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesOrder:
                    dgSearch.sGridID = "CD93ABDA-6279-4E20-9260-F4400E27EC43";
                    break;
                case (int)ENMVMTTransactionType.Sales:
                case (int)ENMVMTTransactionType.POS:
                    dgSearch.sGridID = "763B4292-96CF-43F7-8125-BC4EF3A8D12A";
                    break;
                case (int)ENMVMTTransactionType.Product:
                    dgSearch.sGridID = "503E4A48-949B-459F-85A1-CAEC6904D67A";
                    break;
                case (int)ENMVMTTransactionType.DiscountVoucher:
                    dgSearch.sGridID = "4BB8245E-BE24-4A6E-A1CA-3F14F79215A0";
                    break;
                case (int)ENMVMTTransactionType.CounterSales:
                    dgSearch.sGridID = "63B391CA-0DEC-4841-B4DA-9189F0F8B825";
                    break;
                case (int)ENMVMTTransactionType.FloorSales:
                    dgSearch.sGridID = "1F7ABC86-28A4-4701-ABE9-D8773E4492FD";
                    break;
                case (int)ENMVMTTransactionType.SalesReturn:
                    dgSearch.sGridID = "74FAE7F5-B1D0-4AF0-B54B-AC8716C5D6F4";
                    break;
                case (int)ENMVMTTransactionType.SalesOrder:
                    dgSearch.sGridID = "882FF29F-39E9-461D-8AF2-86EA4C8947D2";
                    break;
                case (int)ENMVMTTransactionType.SalesEstimation:
                    dgSearch.sGridID ="1C0BB2FD-9AC9-4C13-941E-359C1A96C836";
                    break;
                case (int)ENMVMTTransactionType.DeliveryNote:
                    dgSearch.sGridID = "7273507A-5286-474A-B899-52E047FDD6AE";
                    break;
                case (int)ENMVMTTransactionType.PurchaseOrder:
                    dgSearch.sGridID = "FECB54C2-D1B1-44C0-B459-0FCEF3CDB3B6";
                    break;
                case (int)ENMVMTTransactionType.PurchaseEstimation:
                    dgSearch.sGridID = "1D182991-BFD3-4D22-9BD4-93D0FBAD09E7";
                    break;
                case (int)ENMVMTTransactionType.MaterialReceipt:
                    dgSearch.sGridID = "582B0D87-9842-4166-BEE1-DBB521D729D5";
                    break;
                case (int)ENMVMTTransactionType.PurchaseReturn:
                    dgSearch.sGridID = "D3839039-D634-4F44-9501-D5349839AA0A";
                    break;
                case (int)ENMVMTTransactionType.OpeningStock:                    
                case (int)ENMVMTTransactionType.Excess:
                case (int)ENMVMTTransactionType.Shortage:
                case (int)ENMVMTTransactionType.Damage:
                case (int)ENMVMTTransactionType.StockTransfer:
                case (int)ENMVMTTransactionType.StockReceive:
                case (int)ENMVMTTransactionType.Bundling:
                case (int)ENMVMTTransactionType.MaterialIssue:
                    dgSearch.sGridID = "2747AA03-F51B-4646-B5F8-5512926B4568";
                    break;
                case (int)ENMVMTTransactionType.BundleComponents:
                    dgSearch.sGridID = "F2288C1E-BC94-49BF-A333-1E5504337A4D";
                    break;
                case (int)ENMVMTTransactionType.CreditNote:
                case (int)ENMVMTTransactionType.DebitNote:
                    dgSearch.sGridID = "BE6A8930-BADA-4E22-8BF6-5781907FC878";
                    break;
                case (int)ENMVMTTransactionType.LoyaltyCustomer:
                    dgSearch.sGridID = "E01F52B3-9CFD-40CF-B98B-05B78D84D119";
                    break;
            }
        }
        #endregion
        #region Public Methods
        public void fnFillGrid()
        {
            if (SearchEntityList == null)
            {
                fillFieldsTransactionWise();
                BindGridTransactionWise();
            }
            else
            {
                fillFields();
                bndSearch.DataSource = null;
                bndSearch.DataSource = SearchEntityList;
                dgSearch.DataSource = bndSearch;
            }
			FormatDecimalColumns();
            fnSetGridID();
            if(cbFields.SelectedIndex == -1)
                cbFields.SelectedIndex = 0;
            
        }
        private void SelectVoucher()
        {
            selectedEntity = (Object)dgSearch.CurrentRow.DataBoundItem;
            this.DialogResult = DialogResult.OK;
        }
        #endregion
        #region Override Methods
        public override Font Font
        {
            get
            {
                return base.Font;
            }
            set
            {
                base.Font = value;
                base.Font = new Font("Open Sans", base.Font.Size);
            }
        }
        #endregion
        #region Private Events
        private void dgSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectVoucher();
        }   
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FormatDecimalColumns();
        }
        private void imgSearch_Click(object sender, EventArgs e)
        {
            if (SearchEntityList == null)
            {
                SearchTransactionWise();
            }
            else
            {
                fnSearch();
            }
			FormatDecimalColumns();
        }
        private void frmCommonSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.W)
            {
                btnClose_Click(null, null);
            }
        }
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (SearchEntityList == null)
                {
                    SearchTransactionWise();
                }
                else
                {
                    fnSearch();
                }
				FormatDecimalColumns();
                e.Handled = true;
            }

        }
        private void txtSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (SearchEntityList == null)
            {
                SearchTransactionWise();
                FormatDecimalColumns();
            }
            else
            {
                fnSearch();
            }
        }
        #endregion
        #region Transaction Wise Search
        private void fillFieldsTransactionWise()
        {
            switch (MVTransactionType)
            {
                case (int)ENMVMTTransactionType.Purchase:
                    fnFillPurchaseInvoiceFields();
                    break;
                case (int)ENMVMTTransactionType.WAC:
                    fnFillWACFields();
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseInvoice:
                    fnFillServicePurchaseInvoiceFields();
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseOrder:
                    fnFillServicePurchaseOrderFields();
                    break;
                case (int)ENMVMTTransactionType.CashReceipt:
                    fnFillVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.ContraVoucher:
                    fnFillVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.CashPayment:
                    fnFillVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.BankReceipt:
                    fnFillVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.BankPayment:
                    fnFillVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesInvoice:
                    fnFillServiceSalesInvoiceFields();
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesOrder:
                    fnFillServiceSalesOrderFields();
                    break;
                case (int)ENMVMTTransactionType.Sales:
                    fnFillSalesInvoiceFields();
                    break;
                case (int)ENMVMTTransactionType.POS:
                    fnFillSalesInvoiceFields();
                    break;
                case (int)ENMVMTTransactionType.Product:
                    fnFillProductFields();
                    break;
                case (int)ENMVMTTransactionType.DiscountVoucher:
                    fnFillDiscountVoucherFields();
                    break;
                case (int)ENMVMTTransactionType.CounterSales:
                    fnFillCounterSalesFields();
                    break;
                case (int)ENMVMTTransactionType.FloorSales:
                    fnFillFloorFields();
                    break;
                case (int)ENMVMTTransactionType.SalesReturn:
                    fnFillSalesReturnFields();
                    break;
                case (int)ENMVMTTransactionType.SalesOrder:
                    fnFillSalesOrderFields();
                    break;
                case (int)ENMVMTTransactionType.SalesEstimation:
                    fnFillSalesEstimationFields();
                    break;
                case (int)ENMVMTTransactionType.DeliveryNote:
                    fnFillDeliveryNoteFields();
                    break;
                case (int)ENMVMTTransactionType.SalesCosting:
                    fnFillSalesCostingFields();
                    break;
                case (int)ENMVMTTransactionType.SalesPacking:
                    fnFillSalesPackingFields();
                    break;
                case (int)ENMVMTTransactionType.PurchaseOrder:
                    fnFillPurchaseOrderFields();
                    break;
                case (int)ENMVMTTransactionType.PurchaseEstimation:
                    fnFillPurchaseEstimationFields();
                    break;
                case (int)ENMVMTTransactionType.MaterialReceipt:
                    fnFillMaterialReceiptFields();
                    break;
                case (int)ENMVMTTransactionType.PurchaseReturn:
                    fnFillPurchaseReturnFields();
                    break;
                case (int)ENMVMTTransactionType.OpeningStock:
                    fnFillOpningStockFields();
                    break;
                case (int)ENMVMTTransactionType.Excess:
                    fnFillOpningStockFields(); // Same as Opening Stock
                    break;
                case (int)ENMVMTTransactionType.Shortage:
                    fnFillOpningStockFields(); // Same as Opening Stock
                    break;
                case (int)ENMVMTTransactionType.Damage:
                    fnFillOpningStockFields(); // Same as Opening Stock
                    break;
				case (int)ENMVMTTransactionType.StockTransfer:
					fnFillOpningStockFields(); // Same as Opening Stock
					break;
				case (int)ENMVMTTransactionType.StockReceive:
					fnFillOpningStockFields(); // Same as Opening Stock
					break;
				case (int)ENMVMTTransactionType.Bundling:
					fnFillOpningStockFields(); // Same as Opening Stock
					break;
                case (int)ENMVMTTransactionType.MaterialIssue:
                    fnFillOpningStockFields(); // Same as Opening Stock
                    break;
                case (int)ENMVMTTransactionType.BundleComponents:
                    fnFillBundleComponentFields(); 
                    break;
                case (int)ENMVMTTransactionType.CreditNote:
					fnFillCreditDebitNote();
					break;
				case (int)ENMVMTTransactionType.DebitNote:
					fnFillCreditDebitNote();
					break;
                case (int)ENMVMTTransactionType.LoyaltyCustomer:
                    fnFillLoyaltyCustomerFields();
                    break;

            }  
        }
        private void SearchTransactionWise()
        {
           
            switch (MVTransactionType)
            {
                case (int)ENMVMTTransactionType.Purchase:
                    fnSearchPurchaseInvoice();
                    break;
                case (int)ENMVMTTransactionType.WAC:
                    fnSearchWAC();
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseInvoice:
                    fnSearchServicePurchase();
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseOrder:
                    fnSearchServicePurchaseOrder();
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesOrder:
                    fnSearchServiceSalesOrder();
                    break;
                case (int)ENMVMTTransactionType.CashReceipt:
                    fnSearchCashReceipt();
                    break;
                case (int)ENMVMTTransactionType.CashPayment:
                    fnSearchCashPayment();
                    break;
                case (int)ENMVMTTransactionType.BankReceipt:
                    fnSearchBankReceipt();
                    break;
                case (int)ENMVMTTransactionType.BankPayment:
                    fnSearchBankPayment();
                    break;
                case (int)ENMVMTTransactionType.ServiceSalesInvoice:
                    fnSearchServiceSales();
                    break;
                case (int)ENMVMTTransactionType.Sales:
                    fnSearchSalesInvoice();
                    break;
                case (int)ENMVMTTransactionType.POS:
                    fnSearchPOS();
                    break;
                case (int)ENMVMTTransactionType.Product:
                    fnSearchProduct();
                    break;
                case (int)ENMVMTTransactionType.DiscountVoucher:
                    fnSearchDiscountVoucher();
                    break;
                case (int)ENMVMTTransactionType.CounterSales:
                    fnSearchCounterSales();
                    break;
                case (int)ENMVMTTransactionType.FloorSales:
                    fnSearchFloorSales();
                    break;
                case (int)ENMVMTTransactionType.SalesReturn:
                    fnSearchSalesReturn();
                    break;
                case (int)ENMVMTTransactionType.SalesOrder:
                    fnSearchSalesOrder();
                    break;
                case (int)ENMVMTTransactionType.SalesEstimation:
                    fnSearchSalesEstimation();
                    break;
                case (int)ENMVMTTransactionType.DeliveryNote:
                    fnSearchDeliveryNote();
                    break;
                case (int)ENMVMTTransactionType.SalesCosting:
                    fnSearchSalesCosting();
                    break;
                case (int)ENMVMTTransactionType.PurchaseOrder:
                    fnSearchPurchaseOrder();
                    break;
                case (int)ENMVMTTransactionType.PurchaseEstimation:
                    fnSearchPurchaseEstimation();
                    break;
                case (int)ENMVMTTransactionType.MaterialReceipt:
                    fnSearchMaterialReceipt();
                    break;
                case (int)ENMVMTTransactionType.PurchaseReturn:
                    fnSearchPurchaseReturn();
                    break;
                case (int)ENMVMTTransactionType.OpeningStock:
                    fnSearchOpningStock();
                    break;
                case (int)ENMVMTTransactionType.Excess:
                    fnSearchExess();
                    break;
                case (int)ENMVMTTransactionType.Shortage:
                    fnSearchShortage();
                    break;
                case (int)ENMVMTTransactionType.Damage:
                    fnSearchDamage();
                    break;
				case (int)ENMVMTTransactionType.StockTransfer:
					fnSearchStockTransfer();
					break;
				case (int)ENMVMTTransactionType.StockReceive:
					fnSearchStockReceive();
					break;
				case (int)ENMVMTTransactionType.Bundling:
					fnSearchBundling();
					break;
                case (int)ENMVMTTransactionType.BundleComponents:
                    fnSearchBundleComponents();
                    break;
                case (int)ENMVMTTransactionType.MaterialIssue:
                    fnSearchMaterialIssue();
                    break;
                case (int)ENMVMTTransactionType.CreditNote:
					fnSearchCreditNote();
					break;
				case (int)ENMVMTTransactionType.DebitNote:
					fnSearchDebitNote();
					break;
                case (int)ENMVMTTransactionType.LoyaltyCustomer:
                    fnSearchLoyaltyCustomer();
                    break;
            }  
        }
        private void BindGridTransactionWise()
        {
            bndSearch.DataSource = null;
            dgSearch.DataSource = null;
            

            switch (MVTransactionType)
            {
                case (int)ENMVMTTransactionType.Purchase:

                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where 
                                            (GlobalFunctions2.blnLockBranch==false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo=hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            })
                                           .OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.WAC:
                    var WacAdj = db.WacHDRs.Select(x => new { hdrid = x.id, amount = db.WacDTLs.Where(y => y.FK_WacHDRID == x.id).Sum(z => z.InvoiceAmount + z.Adjustment + z.ProAdjustment) });
                    List<WACSearch> pSearch = (from hdr in db.WacHDRs
                                            //join phdr in db.PurchaseHDRs on hdr.FK_PurchaseHDRID equals phdr.id
                                            //join pacct in db.AccountLedgers on phdr.FK_CashAccountID equals pacct.id
                                            join waj in WacAdj on hdr.id equals waj.hdrid
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            && hdr.IsPurchase == true
                                            select new WACSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.WacDate,
                                                //Supplier =pacct.LedgerName,
                                                BillAmount = waj.amount,
                                                Against="Purchase"
                                            }).ToList();
                     List<WACSearch> mSearch = (from hdr in db.WacHDRs
                                                     //join mhdr in db.MaterialReceiptHDRs on hdr.FK_MaterialReceiptHDRID equals mhdr.id
                                                     //join macct in db.AccountLedgers on mhdr.FK_CashAccountID equals macct.id
                                                     join waj in WacAdj on hdr.id equals waj.hdrid
                                                     where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                                     && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                                     && hdr.IsPurchase == false
                                                select new WACSearch
                                                     {
                                                         Id = hdr.id,
                                                         VoucherNo = hdr.VoucherNo,
                                                         VoucherDate = hdr.WacDate,
                                                         //Supplier = macct.LedgerName,
                                                         BillAmount =waj.amount,
                                                         Against="Material Receipt"
                                                     }).ToList();

                     bndSearch.DataSource =(pSearch.Union(mSearch).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x => x.Id).ToList());
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseInvoice:

                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseOrder:

                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServiceSalesOrder:
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServiceSalesInvoice:

                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.Sales:

                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName ,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.POS:

                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.Product:
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID == GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id                                                
                                                where (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))                                                
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                case (int)ENMVMTTransactionType.DiscountVoucher:

                    bndSearch.DataSource = (from dv in db.DiscountVouchers
                                            where (GlobalFunctions2.entCurrentLocations.Contains((int)dv.LocationID))
                                            select new DiscountVoucherSearch
                                            {
                                                id = dv.id,
                                                MobileNo = dv.MobileNo,
                                                CustomerName = dv.CustomerName,
                                                Remarks = dv.Remarks
                                            }).OrderByDescending(x => x.id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.CounterSales:
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.FloorSales:

                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesReturn: 
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesOrder:
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesEstimation:
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.DeliveryNote:
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesCosting:
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesPacking:
                    bndSearch.DataSource = (from hdr in db.SalesPackingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.TotalGrossWeight
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case (int)ENMVMTTransactionType.PurchaseOrder:
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.PurchaseEstimation:
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.MaterialReceipt:
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.PurchaseReturn:
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.OpeningStock:
                    bndSearch.DataSource = (from hdr in db.OpeningStockHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.Excess:
                    bndSearch.DataSource = (from hdr in db.ExcessHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.Shortage:
                    bndSearch.DataSource = (from hdr in db.ShortageHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.Damage:
                    bndSearch.DataSource = (from hdr in db.DamageHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
				case (int)ENMVMTTransactionType.StockTransfer:
					bndSearch.DataSource = (from hdr in db.StockTransferHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
				case (int)ENMVMTTransactionType.StockReceive:
					bndSearch.DataSource = (from hdr in db.StockReceiveHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
				case (int)ENMVMTTransactionType.Bundling:
					bndSearch.DataSource = (from hdr in db.BundlingHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.BundleComponents:
                    bndSearch.DataSource = (from hdr in db.BundleComponentHDRs
                                            join p in db.Products on hdr.FK_ProductID equals p.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new BundleComponentSearch
                                            {
                                                Id = hdr.id,
                                                Product = p.Name
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.MaterialIssue:
                    bndSearch.DataSource = (from hdr in db.MaterialIssueHDRs
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.CashReceipt:
                    bndSearch.DataSource = (from hdr in db.CashHDRs 
                                            where hdr.FK_MVMode==(int)ENMVMTVoucherMode.Receipt
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo = hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.ContraVoucher:
                    bndSearch.DataSource = (from hdr in db.ContraVouchers
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.Amount,
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.CashPayment:
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.BankReceipt:
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo = hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.BankPayment:
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
				case (int)ENMVMTTransactionType.CreditNote:
					bndSearch.DataSource = (from hdr in db.CreditNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    dgSearch.Columns[4].DefaultCellStyle.Format = "N2";
					break;
				case (int)ENMVMTTransactionType.DebitNote:
					bndSearch.DataSource = (from hdr in db.DebitNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case (int)ENMVMTTransactionType.LoyaltyCustomer:
                      bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                              where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName = hdr.CustomerName,
                                                MobileNumber = hdr.MobileNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;

            }
            dgSearch.DataSource = bndSearch;
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region OpeningStock
        private void fnSearchOpningStock()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.OpeningStockHDRs
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.OpeningStockHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillOpningStockFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("BillAmount");
        }
		
        #endregion
        #region Excess
        private void fnSearchExess()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ExcessHDRs
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ExcessHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Shortage
        private void fnSearchShortage()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ShortageHDRs
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ShortageHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Damage
        private void fnSearchDamage()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.DamageHDRs
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.DamageHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
		#region StockTransfer
		private void fnSearchStockTransfer()
		{
			this.Cursor = Cursors.WaitCursor;
			if(txtSearch.Text == "") { BindGridTransactionWise(); return; }
			switch(cbFields.Text)
			{
				case "VoucherNo":
					bndSearch.DataSource = (from hdr in db.StockTransferHDRs
											where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.StockTransferHDRs
											where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
					break;
				default:

					break;

			}
			this.Cursor = Cursors.Arrow;
		}
		#endregion
		#region StockReceive
		private void fnSearchStockReceive()
		{
			this.Cursor = Cursors.WaitCursor;
			if(txtSearch.Text == "") { BindGridTransactionWise(); return; }
			switch(cbFields.Text)
			{
				case "VoucherNo":
					bndSearch.DataSource = (from hdr in db.StockReceiveHDRs
											where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.StockReceiveHDRs
											where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
					break;
				default:

					break;

			}
			this.Cursor = Cursors.Arrow;
		}
		#endregion
		#region Bundling
		private void fnSearchBundling()
		{
			this.Cursor = Cursors.WaitCursor;
			if(txtSearch.Text == "") { BindGridTransactionWise(); return; }
			switch(cbFields.Text)
			{
				case "VoucherNo":
					bndSearch.DataSource = (from hdr in db.BundlingHDRs
											where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.BundlingHDRs
											where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												BillAmount = hdr.GrandTotal
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
					break;
				default:

					break;

			}
			this.Cursor = Cursors.Arrow;
		}
        #endregion
        #region BundleComponents
        private void fnSearchBundleComponents()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "Product":
                    bndSearch.DataSource = (from hdr in db.BundleComponentHDRs
                                            join p in db.Products on hdr.FK_ProductID equals p.id
                                            where p.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new BundleComponentSearch
                                            {
                                                Id = hdr.id,
                                                Product = p.Name
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;                
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillBundleComponentFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("Product");
        }
        #endregion
        #region MaterialIssue
        private void fnSearchMaterialIssue()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.MaterialIssueHDRs
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.MaterialIssueHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region PurchaseInvoice
        private void fnSearchPurchaseInvoice()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where  hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID==GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo=hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x=>x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal==txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc1.LedgerName ,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x=>x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where 
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                           && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x=>x.Id).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).Take(GlobalFunctions2.iSearchLimit).OrderByDescending(x => x.Id).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillPurchaseInvoiceFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region WAC
        private void fnSearchWAC()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            

			var WacAdj = db.WacHDRs.Select(x => new { hdrid = x.id, amount = db.WacDTLs.Where(y => y.FK_WacHDRID == x.id).Sum(z => z.InvoiceAmount + z.Adjustment + z.ProAdjustment) });
            List<WACSearch> pSearch = (from hdr in db.WacHDRs
											join waj in WacAdj on hdr.id equals waj.hdrid
                                            where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            && hdr.IsPurchase == true
                                       select new WACSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.WacDate,
												BillAmount = waj.amount,
                                                Against=  "Purchase"
											}).ToList();
            List<WACSearch> mSearch = (from hdr in db.WacHDRs
											join waj in WacAdj on hdr.id equals waj.hdrid
                                       where (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                       && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                       && hdr.IsPurchase == false
                                       select new WACSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.WacDate,
												BillAmount = waj.amount,
                                                Against = "Material Receipt"
											}).ToList();

            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (pSearch.Union(mSearch).Where(x =>x.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())))
                                            .Select( x => x).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
					bndSearch.DataSource = (pSearch.Union(mSearch).Where(x => Convert.ToString(x.BillAmount).Contains(txtSearch.Text)))
											.Select(x => x).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
     //           case "Supplier":
					//bndSearch.DataSource = (pSearch.Union(mSearch).Where(x => x.Supplier.ToUpper().Contains(txtSearch.Text.ToUpper())))
					//						.Select(x => x).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();                    
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillWACFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            //cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
        }
        #endregion
        #region ServicePurchaseInvoice
        private void fnSearchServicePurchase()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where
                                            ((Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())))
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillServicePurchaseInvoiceFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region ServicePurchaseOrder
        private void fnSearchServicePurchaseOrder()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where
                                            ((Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())))
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillServicePurchaseOrderFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region ServiceSalesOrder
        private void fnSearchServiceSalesOrder()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where
                                            ((Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())))
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillServiceSalesOrderFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region ServiceSalesInvoice
        private void fnSearchServiceSales()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where
                                            ((Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())))
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillServiceSalesInvoiceFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region Sales Invoice
        private void fnSearchSalesInvoice()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo=hdr.VANSalesVoucherNo==null?"":hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal.Value == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "PartyMobile":
                    List<SalesSearch> creditParties = (from hdr in db.SalesHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            join pty in db.Parties on hdr.FK_CashAccountID equals pty.FK_Account
                                            join ptydtl in db.PartyDTLs on pty.id equals ptydtl.FK_PartyID
                                            where ptydtl.MobileNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            })
                                            .OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    List<SalesSearch> cashParties = (from hdr in db.SalesHDRs
                                                       join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                                       where hdr.MobileNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                       && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                                       && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                                       select new SalesSearch
                                                       {
                                                           Id = hdr.id,
                                                           VoucherNo = hdr.VoucherNo,
                                                           VoucherDate = hdr.VoucherDate,
                                                           Party = acc.LedgerName,
                                                           BillAmount = hdr.GrandTotal,
                                                           VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                                       })
                                            .OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    bndSearch.DataSource = creditParties.Union(cashParties).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnSearchPOS()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal.Value == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.POSHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.POSHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = ""
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesInvoiceFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
            cbFields.Items.Add("PartyMobile");
        }
        #endregion
        #region Contra Voucher
        private void fnSearchContraVouchers()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.ContraVouchers
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.Amount,
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.ContraVouchers
                                            where hdr.Amount == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.Amount,
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Cash Receipt
        private void fnSearchCashReceipt()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode==(int)ENMVMTVoucherMode.Receipt
                                            && hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo=hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode==(int)ENMVMTVoucherMode.Receipt
                                            && hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo=hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Bank Receipt
        private void fnSearchBankReceipt()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            && hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo = hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            && hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal,
                                                MobileVNo = hdr.MobileVNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Bank Payment
        private void fnSearchBankPayment()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        #endregion
        #region Cash Payment
        private void fnSearchCashPayment()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Amount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillVoucherFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Amount");
           

        }
        #endregion
        #region Product Master
        private void fnSearchProduct()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "Product Code":
                case "Profile Code":
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where prd.Code.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID==GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                where prd.Code.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))

                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                case "Product Name":
                case "Profile Name":
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where prd.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID == GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                where prd.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                case "Group Name":
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where pg.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID == GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                where pg.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                case "International Barcode":
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where prd.InterNationalBarcode.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID == GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                where prd.InterNationalBarcode.ToUpper().Contains(txtSearch.Text.ToUpper())
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                case "Unit Barcode":
                    List<int?> productIds = db.ProductRates
                        .Where(x => x.UnitBarcode.ToUpper().Contains(txtSearch.Text.ToUpper()))
                        .Select(x => x.FK_ProductID).Distinct().ToList();
                    if (GlobalFunctions2.blnLoginUserWiseProductGroup && !GlobalFunctions2.blnIsAdmin)
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                join mapp in db.LoginUserProductGroupMapps on pg.id equals mapp.FK_ProductGroupID
                                                where productIds.Contains(prd.id)
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                && mapp.FK_UserID == GlobalFunctions2.LoginUserID
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    else
                    {
                        bndSearch.DataSource = (from prd in db.Products
                                                join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                                where productIds.Contains(prd.id)
                                                && (GlobalFunctions2.blnFilterBranchInMasters == false || GlobalFunctions2.entCurrentLocations.Contains((int)prd.LocationID))
                                                select new ProductSearch
                                                {
                                                    Id = prd.id,
                                                    ProductCode = prd.Code,
                                                    ProductName = prd.Name,
                                                    GroupName = pg.Name
                                                }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    }
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillProductFields()
        {
            cbFields.Items.Clear();
            if (GlobalFunctions2.blnManpowerSupplyManagement)
            {
                cbFields.Items.Add("Profile Code");
                cbFields.Items.Add("Profile Name");
            }
            else
            {
                cbFields.Items.Add("Product Code");
                cbFields.Items.Add("Product Name");
            }
            cbFields.Items.Add("Group Name");
            cbFields.Items.Add("International Barcode");
            if(GlobalFunctions2.blnUnit)
                cbFields.Items.Add("Unit Barcode");
            cbFields.SelectedIndex = 1;
        }
        #endregion
        #region DiscountVoucher
        private void fnSearchDiscountVoucher()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "Mobile No":
                    bndSearch.DataSource = (from dv in db.DiscountVouchers                                            
                                            where dv.MobileNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.entCurrentLocations.Contains((int)dv.LocationID))
                                            select new DiscountVoucherSearch
                                            {
                                                id = dv.id,
                                                MobileNo = dv.MobileNo,
                                                CustomerName = dv.CustomerName,
                                                Remarks = dv.Remarks
                                            }).OrderByDescending(x => x.id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Customer Name":
                    bndSearch.DataSource = (from dv in db.DiscountVouchers
                                            where dv.CustomerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.entCurrentLocations.Contains((int)dv.LocationID))
                                            select new DiscountVoucherSearch
                                            {
                                                id = dv.id,
                                                MobileNo = dv.MobileNo,
                                                CustomerName = dv.CustomerName,
                                                Remarks = dv.Remarks
                                            }).OrderByDescending(x => x.id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Remarks":
                    bndSearch.DataSource = (from dv in db.DiscountVouchers
                                            where dv.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.entCurrentLocations.Contains((int)dv.LocationID))
                                            select new DiscountVoucherSearch
                                            {
                                                id = dv.id,
                                                MobileNo = dv.MobileNo,
                                                CustomerName = dv.CustomerName,
                                                Remarks = dv.Remarks
                                            }).OrderByDescending(x => x.id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillDiscountVoucherFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("Mobile No");
            cbFields.Items.Add("Customer Name");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region Counter Sales
        private void fnSearchCounterSales()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                           && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                           && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillCounterSalesFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
        }
        #endregion
        #region Floor Sales
        private void fnSearchFloorSales()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillFloorFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
        }
        #endregion
        #region Sales Return
        private void fnSearchSalesReturn()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesReturnFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
        }
        #endregion
        #region Sales Order
        private void fnSearchSalesOrder()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where

                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal,
                                                VANSalesNo = hdr.VANSalesVoucherNo == null ? "" : hdr.VANSalesVoucherNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesOrderFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
        }

        #endregion
        #region Sales Estimation
        private void fnSearchSalesEstimation()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                             acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                             && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                             && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesEstimationFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
        }
        #endregion
        #region Sales Costing
        private void fnSearchSalesCosting()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                             acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                             && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                             && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.SalesCostingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesCostingFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
        }
        #endregion

        #region Sales Packing
        private void fnSearchSalesPacking()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.SalesPackingHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.TotalGrossWeight
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;

                case "Party":
                    bndSearch.DataSource = (from hdr in db.SalesPackingHDRs
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                             acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                             && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                             && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.TotalGrossWeight
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;


                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillSalesPackingFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
        }
        #endregion
        #region DeliveryNote
        private void fnSearchDeliveryNote()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Party's Name":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "CardNumber":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.CardNumber.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Party = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillDeliveryNoteFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Party");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Party's Name");
            cbFields.Items.Add("Remarks");
            cbFields.Items.Add("CardNumber");
        }
        #endregion
        #region PurchaseReturnInvoice
        private void fnSearchPurchaseReturn()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillPurchaseReturnFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region PurchaseOrder
        private void fnSearchPurchaseOrder()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillPurchaseOrderFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region PurchaseEstimation
        private void fnSearchPurchaseEstimation()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                           && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                           && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillPurchaseEstimationFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
        #region MaterialReceipt
        private void fnSearchMaterialReceipt()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "VoucherNo":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal == txtSearch.Value
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 

                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "Supplier's Name":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Reference Bill No.":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.PartysVno.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "Remarks":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs

                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.Remarks.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                BillAmount = hdr.GrandTotal
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillMaterialReceiptFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("VoucherNo");
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
            cbFields.Items.Add("Supplier's Name");
            cbFields.Items.Add("Reference Bill No.");
            cbFields.Items.Add("Remarks");
        }
        #endregion
		#region Credit Note
		private void fnSearchCreditNote()
		{
			this.Cursor = Cursors.WaitCursor;
			if(txtSearch.Text == "") { BindGridTransactionWise(); return; }
			switch(cbFields.Text)
			{
				case "Voucher No":
					bndSearch.DataSource = (from hdr in db.CreditNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where  hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				case "Party / Suppl":
					bndSearch.DataSource = (from hdr in db.CreditNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where al.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;

				default:

					break;

			}
			this.Cursor = Cursors.Arrow;
		}
		private void fnFillCreditDebitNote()
		{
			cbFields.Items.Clear();
			cbFields.Items.Add("Voucher No");
			cbFields.Items.Add("Party / Suppl");
		}
		#endregion
		#region Debit Note
		private void fnSearchDebitNote()
		{
			this.Cursor = Cursors.WaitCursor;
			if(txtSearch.Text == "") { BindGridTransactionWise(); return; }
			switch(cbFields.Text)
			{
				case "Voucher No":
					bndSearch.DataSource = (from hdr in db.DebitNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where hdr.VoucherNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				case "Party / Suppl":
					bndSearch.DataSource = (from hdr in db.DebitNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where al.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            && (GlobalFunctions2.blnLockBranch == false || GlobalFunctions2.entCurrentLocations.Contains((int)hdr.LocationID))
                                            && hdr.FinancialPeriodID == GlobalFunctions2.CurrentFiscalPeriodID
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

					break;
				default:

					break;

			}
			this.Cursor = Cursors.Arrow;
		}
		#endregion
        #region Loyalty Customer
        private void fnSearchLoyaltyCustomer()
        {
            this.Cursor = Cursors.WaitCursor;
            if (txtSearch.Text == "") { BindGridTransactionWise(); return; }
            switch (cbFields.Text)
            {
                case "All":
                    bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            where hdr.CustomerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            || hdr.MobileNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            || hdr.Address1.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            || hdr.Address2.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            || hdr.Address3.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName = hdr.CustomerName,
                                                MobileNumber = hdr.MobileNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                case "CustomerName":
                    bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            where hdr.CustomerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName=hdr.CustomerName,
                                                MobileNumber=hdr.MobileNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();

                    break;
                case "MobileNumber":
                    bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            where hdr.MobileNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName = hdr.CustomerName,
                                                MobileNumber = hdr.MobileNo
                                            }).OrderByDescending(x => x.Id).Take(GlobalFunctions2.iSearchLimit).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillLoyaltyCustomerFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("All");
            cbFields.Items.Add("CustomerName");
            cbFields.Items.Add("MobileNumber");
            
        }
        #endregion

        private void dgSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                SelectVoucher();   
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmCommonSearch_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Silver, 2),
                           this.DisplayRectangle);   
        }
        private void btnClose_MouseEnter(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.White;
        }
        private void btnClose_MouseLeave(object sender, EventArgs e)
        {
            btnClose.ForeColor = Color.DarkGray;
        }

        private void pnlHeader_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = new Point(e.X, e.Y);
        }
        private void pnlHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (downPoint == Point.Empty)
            {
                return;
            }
            Point location = new Point(
                this.Left + e.X - downPoint.X,
                this.Top + e.Y - downPoint.Y);
            this.Location = location;
        }
        private void pnlHeader_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                return;
            }
            downPoint = Point.Empty;
        }

        private void dgSearch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmCommonSearch_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        private void frmCommonSearch_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        
	}
}
