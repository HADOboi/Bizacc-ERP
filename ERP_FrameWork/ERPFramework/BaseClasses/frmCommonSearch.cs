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
using atACC.Common;
using atACC.CommonExtensions;
using System.Data.Objects;
namespace atACCFramework.BaseClasses
{
    public partial class frmCommonSearch : FormBaseWindow
    {
        #region Private Variables
        atACCContextEntities db;
        public IEnumerable<Object> SearchEntityList { get; set; }
        public Object selectedEntity;
        public List<EntityField> SearchFields;
        public int MVTransactionType;
        #endregion
        #region Constructor
        public frmCommonSearch()
        {
            DoubleBuffered = true;
            InitializeComponent();
            db = atContext.CreateContext();
        }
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
            cbFields.Items.Clear();
            foreach (EntityField fld in SearchFields)
            {
                if (!isFwkField(fld.DisplayName))
                {
                    cbFields.Items.Add(fld.DisplayName);
                }
            }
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
							item.DefaultCellStyle.Format = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
							item.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
						}
						else
						{
							item.DefaultCellStyle.Format = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimals;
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
        }
        private void SelectVoucher()
        {
            selectedEntity = (Object)dgSearch.CurrentRow.DataBoundItem;
            this.DialogResult = DialogResult.OK;
        }
        #endregion
        #region Private Events
        private void dgSearch_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            SelectVoucher();
        }   
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            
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
        #endregion
        #region Transaction Wise Search
        private void fillFieldsTransactionWise()
        {
            switch (MVTransactionType)
            {
                case (int)ENMVMTTransactionType.Purchase:
                    fnFillPurchaseInvoiceFields();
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
                case (int)ENMVMTTransactionType.Product:
                    fnFillProductFields();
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
                case (int)ENMVMTTransactionType.Product:
                    fnSearchProduct();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo=hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x=>x.Id).ToList();
                                    
                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseInvoice:

                    bndSearch.DataSource = (from hdr in db.ServicePurchaseHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServicePurchaseOrder:

                    bndSearch.DataSource = (from hdr in db.ServicePurchaseOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServiceSalesOrder:
                    bndSearch.DataSource = (from hdr in db.ServiceSalesOrderHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.ServiceSalesInvoice:

                    bndSearch.DataSource = (from hdr in db.ServiceSalesHDRs
                                            join Supp in db.Suppliers on hdr.FK_PartyHdrID equals Supp.id into gSupp
                                            from Supp1 in gSupp.DefaultIfEmpty()
                                            join party in db.Parties on hdr.FK_PartyHdrID equals party.id into gParty
                                            from party1 in gParty.DefaultIfEmpty()
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.Sales:

                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.Product:

                    bndSearch.DataSource = (from prd in db.Products
                                            join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                            select new ProductSearch
                                            {
                                                Id = prd.id,
                                                ProductCode = prd.Code,
                                                ProductName = prd.Name,
                                                GroupName = pg.Name
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.CounterSales:
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.FloorSales:

                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesReturn: 
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesOrder:
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.SalesEstimation:
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.DeliveryNote:
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case (int)ENMVMTTransactionType.PurchaseOrder:
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.PurchaseEstimation:
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.MaterialReceipt:
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.PurchaseReturn:
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.OpeningStock:
                    bndSearch.DataSource = (from hdr in db.OpeningStockHDRs
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.Excess:
                    bndSearch.DataSource = (from hdr in db.ExcessHDRs
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.Shortage:
                    bndSearch.DataSource = (from hdr in db.ShortageHDRs
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.Damage:
                    bndSearch.DataSource = (from hdr in db.DamageHDRs
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
				case (int)ENMVMTTransactionType.StockTransfer:
					bndSearch.DataSource = (from hdr in db.StockTransferHDRs
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
					break;
				case (int)ENMVMTTransactionType.StockReceive:
					bndSearch.DataSource = (from hdr in db.StockReceiveHDRs
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
					break;
				case (int)ENMVMTTransactionType.Bundling:
					bndSearch.DataSource = (from hdr in db.BundlingHDRs
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
					break;
                case (int)ENMVMTTransactionType.CashReceipt:
                    bndSearch.DataSource = (from hdr in db.CashHDRs 
                                            where hdr.FK_MVMode==(int)ENMVMTVoucherMode.Receipt
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.CashPayment:
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.BankReceipt:
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case (int)ENMVMTTransactionType.BankPayment:
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
				case (int)ENMVMTTransactionType.CreditNote:
					bndSearch.DataSource = (from hdr in db.CreditNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();
					dgSearch.Columns[4].DefaultCellStyle.Format = "N2";
					break;
				case (int)ENMVMTTransactionType.DebitNote:
					bndSearch.DataSource = (from hdr in db.DebitNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();
					break;
                case (int)ENMVMTTransactionType.LoyaltyCustomer:
                      bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName = hdr.CustomerName,
                                                MobileNumber = hdr.MobileNo
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.OpeningStockHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ExcessHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.ShortageHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.DamageHDRs
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new OpeningStockSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.StockTransferHDRs
											where hdr.GrandTotal == txtSearch.Value
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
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
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.StockReceiveHDRs
											where hdr.GrandTotal == txtSearch.Value
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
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
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();

					break;
				case "BillAmount":
					bndSearch.DataSource = (from hdr in db.BundlingHDRs
											where hdr.GrandTotal == txtSearch.Value
											select new OpeningStockSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												VoucherDate = hdr.VoucherDate,
												DcBillAmount = hdr.GrandTotal
											}).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo=hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x=>x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id into gacc
                                            from acc1 in gacc.DefaultIfEmpty()
                                            where hdr.GrandTotal==txtSearch.Value
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc1.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x=>x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where 
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x=>x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            (Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            (Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            (Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            (Supp1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (party1.Name.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            ||
                                            (acc1.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper()))
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = (Supp1 == null ? (party1 == null ? acc1.LedgerName : party1.Name) : Supp1.Name),
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.SalesHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where

                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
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
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode==(int)ENMVMTVoucherMode.Receipt
                                            && hdr.GrandTotal == txtSearch.Value
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Receipt
                                            && hdr.GrandTotal == txtSearch.Value
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.BankVoucherHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.GrandTotal == txtSearch.Value
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Amount":
                    bndSearch.DataSource = (from hdr in db.CashHDRs
                                            where hdr.FK_MVMode == (int)ENMVMTVoucherMode.Payment
                                            && hdr.GrandTotal == txtSearch.Value
                                            select new VoucherSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                DcAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                    bndSearch.DataSource = (from prd in db.Products 
                                            join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                            where prd.Code.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new ProductSearch
                                            {
                                                Id =prd.id,
                                                ProductCode= prd.Code,
                                                ProductName =prd.Name,
                                                GroupName=pg.Name
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "Product Name":
                    bndSearch.DataSource = (from prd in db.Products
                                            join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                            where prd.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new ProductSearch
                                            {
                                                Id = prd.id,
                                                ProductCode = prd.Code,
                                                ProductName = prd.Name,
                                                GroupName = pg.Name
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Group Name":
                    bndSearch.DataSource = (from prd in db.Products
                                            join pg in db.ProductGroups on prd.FK_ProductGroupID equals pg.id
                                            where pg.Name.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new ProductSearch
                                            {
                                                Id = prd.id,
                                                ProductCode = prd.Code,
                                                ProductName = prd.Name,
                                                GroupName = pg.Name
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                default:

                    break;

            }
            this.Cursor = Cursors.Arrow;
        }
        private void fnFillProductFields()
        {
            cbFields.Items.Clear();
            cbFields.Items.Add("Product Code");
            cbFields.Items.Add("Product Name");
            cbFields.Items.Add("Group Name");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.CounterSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.FloorSalesHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.SalesReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.SalesOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where

                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.SalesEstimationHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                             acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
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
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.DeliveryNoteHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new SalesSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
            cbFields.Items.Add("Supplier");
            cbFields.Items.Add("BillAmount");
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseReturnHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier =  acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName ,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseOrderHDRs
                                           
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where

                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.PurchaseEstimationHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 
                                            where
                                           acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "BillAmount":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                            
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id
                                            where hdr.GrandTotal == txtSearch.Value
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "Supplier":
                    bndSearch.DataSource = (from hdr in db.MaterialReceiptHDRs
                                          
                                            join acc in db.AccountLedgers on hdr.FK_CashAccountID equals acc.id 

                                            where
                                            acc.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new PurchaseSearch
                                            {
                                                Id = hdr.id,
                                                VoucherNo = hdr.VoucherNo,
                                                VoucherDate = hdr.VoucherDate,
                                                Supplier = acc.LedgerName,
                                                DcBillAmount = hdr.GrandTotal
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();

					break;
				case "Party / Suppl":
					bndSearch.DataSource = (from hdr in db.CreditNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where al.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();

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
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();

					break;
				case "Party / Suppl":
					bndSearch.DataSource = (from hdr in db.DebitNoteHDRs
											join al in db.AccountLedgers on hdr.FK_PartyorSupplierID equals al.id
											where al.LedgerName.ToUpper().Contains(txtSearch.Text.ToUpper())
											select new CreditDebitNoteSearch
											{
												Id = hdr.id,
												VoucherNo = hdr.VoucherNo,
												PartySuppl = al.LedgerName,
												VoucherDate = hdr.VoucherDate,
												GrandTotal = hdr.GrandTotal,
											}).Take(100).OrderByDescending(x => x.Id).ToList();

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
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
                    break;
                case "CustomerName":
                    bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            where hdr.CustomerName.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName=hdr.CustomerName,
                                                MobileNumber=hdr.MobileNo
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();

                    break;
                case "MobileNumber":
                    bndSearch.DataSource = (from hdr in db.LoyaltyCustomers
                                            where hdr.MobileNo.ToUpper().Contains(txtSearch.Text.ToUpper())
                                            select new LoyaltyCustomerSearch
                                            {
                                                Id = hdr.id,
                                                CustomerName = hdr.CustomerName,
                                                MobileNumber = hdr.MobileNo
                                            }).Take(100).OrderByDescending(x => x.Id).ToList();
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

        private void lblClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCommonSearch_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(new Pen(Color.Black, 2),
                           this.DisplayRectangle);   
        }

       
	}
}
