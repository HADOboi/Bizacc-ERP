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
using atACC.CommonMessages;
using atACC.Common;
using atACC.CommonExtensions;
using System.Text.RegularExpressions;
using atACC.ANI.Transactions.SubForms;
using System.Data.Objects;
using System.Data.Entity.Validation;
using System.Data.Entity.Infrastructure;
using atACCFramework;
using LocalORM;
using System.Data.SqlClient;
namespace atACC.ANI.Transactions
{
    
    public partial class POSView1 :FormBase, IPOSView
    {
        byte[] bytesToSend = new byte[1] { 0x0C }; // send hex code 0C to clear screen
        #region Private Variable
        LoyaltyTransaction entLoyaltyTransaction;
        int iCurrentGroupID;
        int iProductsPerPage;
        string chCurrentMobileNoKey;
        int iNoofPages;
        bool NewRecord=false;
        int iDefaultBankAccount;
        SqlHelper sqlHelper;
        atACCContextEntities db;
        List<ProductGroup> entProductGroups;
        List<Product> entproducts;
        int iContextID, iDefaultSalesAccount, iCurrencyID, iDefaultCash, iDefaultDepo,iDefaultSalesMan,iDefaultSalesType;
        decimal dcmExRate=1;
        ANIHelper aniHelper;
        string NumberFormat, sQtyFormat;
        POSHDR entPOSHdr;
        List<POSDTL> entOldPOSDTL;
        bool blnSanctioningRequired = false;
        List<AccountLedger> entCustomers;
        List<Branch> entDepoBranches;
        List<Employee> entSalesMans;
        List<MasterValue> entSalesTypes;
        List<POSPayment> entPOSPayments;
        List<POSPayment> entOldPOSPayments;
		ENMVMTTransactionType transType;
        List<POSDTL> entPOSDtls;
        int iTmr = 0;
        PoleDisplay entPoleDisplay;
        VoucherHDR entVoucherHdr;
        VoucherHDR entVoucherHdrPayment;
        Bank entDefaultBank;
        List<UpDownData> _Vouchers;
        int iDefaultBankAccountID;
        private bool blnPartyUnderCashInHand = false;
        WeighScale _weighScale;
        #endregion
        #region Constructor
        public POSView1()
        {
            InitializeComponent();
            db = atContext.CreateContext();
            aniHelper = new ANIHelper();
            iProductsPerPage = 500;
			transType = ENMVMTTransactionType.POS;
            sqlHelper = new SqlHelper();
            LoadVouchers();
            GetSeqNo("");
        }
        #endregion
        #region Public Methods
        public  void LoadVouchers()
        {
            string sTempVno = txtVoucherNo.Text;
            db = atContext.CreateContext();
            _Vouchers = db.POSHDRs.OrderByDescending(x => x.id)
                .Select(x => new UpDownData { id = x.id, Value = x.VoucherNo }).ToList();
            txtVoucherNo.DataSource = _Vouchers;
            if (_Vouchers.Count > 0) { txtVoucherNo.SelectedIndex = 0; }
            txtVoucherNo.Text = sTempVno;
        }

        public  void ReLoadData(string sVNo)
        {
            db = atContext.CreateContext();
            int _id = db.POSHDRs.Where(x => x.VoucherNo == sVNo).Select(x => x.id).FirstOrDefault();
            if (_id != 0)
            {
                ReLoadData(_id);
            }
            else
            {
                string sEnteredVNO = txtVoucherNo.Text;
                ClearAll();
                
                txtVoucherNo.Text = sEnteredVNO;
            }
        }
        public void ReLoadData(int iSelected)
        {
            ClearAll();
            NewRecord = false;
                db = atContext.CreateContext();
                entPOSHdr = db.POSHDRs.Where(x => x.id == iSelected).SingleOrDefault();
                if (entPOSHdr != null)
                {
                    txtVoucherNo.Text = entPOSHdr.VoucherNo;
                    dtVoucherDate.Value = entPOSHdr.VoucherDate.Value;
                    txtAddnlRoundoff.Value = entPOSHdr.AddnlRoundoff.ToDecimal();
                    entLoyaltyTransaction = db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text
                   && x.VType == "POS").SingleOrDefault();
                    Branch brDepo = db.Branches.Where(x => x.id == entPOSHdr.FK_DepoBranchID).SingleOrDefault();
                    if (brDepo != null)
                    {
                        btnDepo.Tag = entPOSHdr.FK_DepoBranchID;
                        btnDepo.Text = brDepo.Name;
                    }
                    AccountLedger customerAc = db.AccountLedgers.Where(x => x.id == entPOSHdr.FK_CashAccountID).SingleOrDefault();
                    if (customerAc != null)
                    {
                        btnCustomer.Tag = entPOSHdr.FK_CashAccountID;
                        btnCustomer.Text = customerAc.LedgerName;
                    }
                    MasterValue mvSalesType = db.MasterValues.Where(x => x.id == entPOSHdr.FK_SalesType).SingleOrDefault();
                    if (mvSalesType != null)
                    {
                        btnSalesType.Tag = entPOSHdr.FK_SalesType;
                        btnSalesType.Text = mvSalesType.Name;
                    }
                    if (!entPOSHdr.Sanctioned.toBool())
                    {
                        lblStatus.Text = MessageKeys.MsgSanctioningRequired;
                        lblStatus.Visible = true;
                    }
                    if (entPOSHdr.Cancelled.toBool())
                    {
                        lblStatus.Text = MessageKeys.MsgCancelledVoucher;
                        lblStatus.Visible = true;
                    }
                    Employee empSalesMan = db.Employees.Where(x => x.id == entPOSHdr.FK_SalesmanID).SingleOrDefault();
                    if (empSalesMan != null)
                    {
                        btnSalesMan.Tag = entPOSHdr.FK_SalesmanID;
                        btnSalesMan.Text = empSalesMan.Name;
                    }
                    else
                    {
                        btnSalesMan.Tag = "";
                        btnSalesMan.Text = "";
                    }
                    if (entLoyaltyTransaction != null)
                    {
                        lblPreviousBillPoints.Value = entLoyaltyTransaction.PreviousPoint.toInt32();
                        lblCurrentBillPoints.Value = entLoyaltyTransaction.Point.toInt32();
                        txtRedeemPoints.Value = entLoyaltyTransaction.Redemption.toInt32();
                        lblLoyaltyDiscount.Value = entLoyaltyTransaction.LoyaltyDiscount.ToDecimal();
                        getAvailablePoints();
                    }
                    else
                    {
                        txtRedeemPoints.Value = 0;
                        lblPreviousBillPoints.Value = 0;
                        lblCurrentBillPoints.Value = 0;
                        lblLoyaltyDiscount.Value = 0;
                        lblLoyaltyDiscountPercentage.Value = 0;

                    }
                    txtPartyName.Text = entPOSHdr.PartysName;
                    txtAddDisc.Value = entPOSHdr.AddnlDiscount.ToDecimal();
                    txtAddDiscPerc.Value = entPOSHdr.AddnlDiscountPerc.ToDecimal();
                    txtMobileNo.Text = entPOSHdr.MobileNumber.ToString();
                    txtRemarks.Text = entPOSHdr.Remarks;
                    var pUnits = (from pdtl in db.POSDTLs
                                  join unit in db.ProductUnits on pdtl.FK_ProductID equals unit.FK_ProductID
                                  where pdtl.FK_POSHDRID == entPOSHdr.id
                                  && unit.id == pdtl.FK_UnitID
                                  select new { id=pdtl.id,UnitName=unit.Name }
                                ).ToList();
                    var CurrentDtl = (from pdtl in db.POSDTLs
                                      join prd in db.Products on pdtl.FK_ProductID equals prd.id
                                      where pdtl.FK_POSHDRID == entPOSHdr.id
                                      select new { pdtl, prd}).ToList();
                    var FinalResult = (from main in CurrentDtl
                                       join unit in pUnits on main.pdtl.id equals unit.id into UnitGrp
                                       from pu in UnitGrp.DefaultIfEmpty()
                                       select new { main.pdtl, main.prd, pu }).ToList();
                    FinalResult.ForEach(x =>
                    {
                        x.pdtl.ProductCode = x.prd.Code;
                        x.pdtl.ProductName = x.prd.Name;
                        x.pdtl.UnitName =x.pu==null?GlobalFunctions.strDefaultCaption: x.pu.UnitName;
                    });
                    entPOSDtls = FinalResult.Select(x => x.pdtl).OrderBy(x => x.SlNo).ToList();
                    bindDTL.DataSource = entPOSDtls;
                    entOldPOSDTL = new List<POSDTL>(entPOSDtls);
                    entPOSPayments = db.POSPayments.Where(x => x.FK_POSHDRID == entPOSHdr.id).ToList();
                    entOldPOSPayments = new List<POSPayment>(entPOSPayments);
                    fnBindGrid();
                }
                CalcNetTotal();
        }
#endregion
        #region PoleDisplay
        private void LoadPoleDisplayEntity()
        {
             using (SettingsDbEntities sdb = new SettingsDbEntities())
             {
                 entPoleDisplay = sdb.PoleDisplays.SingleOrDefault();
             }
        }
        public void ShowDisplayMessage(string strData)
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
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
                catch (Exception e)
                {
                    atMessageBox.Show(e.Message, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }
        private void initPoleDisplay()
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                         spPort = new System.IO.Ports.SerialPort();
                         spPort.PortName = entPoleDisplay.PORTName;
                        spPort.BaudRate = entPoleDisplay.BaudRate.ToInt32();
                        spPort.DataBits = entPoleDisplay.DataBits.toInt32();
                        spPort.Parity = (System.IO.Ports.Parity)GlobalFunctions.getParity(entPoleDisplay.Parity);
                        spPort.ReadBufferSize = entPoleDisplay.ReadBufferSize.toInt32();
                        spPort.WriteBufferSize = entPoleDisplay.WriteBufferSize.toInt32();
                        spPort.StopBits = (System.IO.Ports.StopBits)entPoleDisplay.StopBits;
                    
                }
                catch (Exception ex)
                {
                    atMessageBox.Show(ex.Message);
                }
            }
        }
        #endregion
        #region Private Methods
        private void fnBindGrid()
        {
            dgItems.AutoGenerateColumns = false;
            dgItems.DataSource = null;
            bindDTL.DataSource = null;
            bindDTL.DataSource = entPOSDtls;
            dgItems.DataSource = bindDTL;
        }
        private void initEntities()
        {
            entCustomers = aniHelper.GetCashorPartyEntity(db);
            entDepoBranches = db.Branches.Where(x => x.FK_BranchType == (int)ENMVBranchType.Depot && x.FK_Under==GlobalFunctions.LoginLocationID).ToList();
            entSalesMans = db.Employees.Where(x => x.FK_MVEmployeeTypeID == (int)ENMVEmployeeType.SalesMan).OrderBy(x=>x.Name).ToList();
            entSalesTypes = db.MasterValues.Where(x => x.FK_MasterTypeID == (int)ENMasterTypeT4.MTSalesType).ToList();
            entLoyaltyTransaction = new LoyaltyTransaction();
        }
        private int getAvailablePoints()
        {
            int iPreviousPoints = 0;
            using (atACCContextEntities db1 = atContext.CreateContext())
            {
                int? iLoyaltyCardID = entLoyaltyTransaction.FK_LoyaltyCardID;
                int? iLoyaltyCustomerID = entLoyaltyTransaction.FK_LoyaltyCustomerID;
                if (iLoyaltyCustomerID == null) { return 0; }
                iPreviousPoints = db1.LoyaltyTransactions.Where(x =>
                    (iLoyaltyCardID == null ? x.FK_LoyaltyCardID == null : x.FK_LoyaltyCardID == iLoyaltyCardID)
                    && x.FK_LoyaltyCustomerID == iLoyaltyCustomerID
                    && ((x.VNo + "-" + x.VType)!=(txtVoucherNo.Text + "-POS"))
                    ).Sum(x => x.Point - (x.Redemption == null ? 0 : x.Redemption)).toInt32();
            }
            return iPreviousPoints;
        }
        private void fnCalculateLoyaltyPoint()
        {
            if (entLoyaltyTransaction == null) { return; }
            if (entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { return; }
            int iPoint = 0;
            var varGroupSales = (from dtl in entPOSDtls
                                 join p in db.Products.ToList()
                                 on dtl.FK_ProductID equals p.id
                                 join grp in db.ProductGroups.ToList()
                                 on p.FK_ProductGroupID equals grp.id
                                 select new
                                 {
                                     NetAmount = dtl.NetAmount,
                                     GroupID = grp.id,
                                 })
                                .GroupBy(x => x.GroupID)
                                .Select(c => new
                                {
                                    SumAmount = c.Sum(c1 => c1.NetAmount),
                                    GroupID = c.Key
                                });
            DataSet dsResult = new DataSet();
            int iPointExpiryDays = 0;
            int iCurrentPointExpiry = 0;
            foreach (var dtl in varGroupSales)
            {
                sqlHelper = new SqlHelper();
                List<SqlParameter> sqlPrameters = new List<SqlParameter>();
                sqlPrameters.Add(new SqlParameter("CardID", entLoyaltyTransaction.FK_LoyaltyCardID == null ? 0 : entLoyaltyTransaction.FK_LoyaltyCardID));
                sqlPrameters.Add(new SqlParameter("CustomerID", entLoyaltyTransaction.FK_LoyaltyCustomerID));
                sqlPrameters.Add(new SqlParameter("VoucherDate", dtVoucherDate.Value));
                sqlPrameters.Add(new SqlParameter("GroupID", dtl.GroupID.ToInt32()));
                sqlPrameters.Add(new SqlParameter("NetAmount", dtl.SumAmount.ToDecimal()));
                dsResult = sqlHelper.ExecuteProcedure("SpCalculateLoyaltyPoint", sqlPrameters);
                if (dsResult.Tables[0].Rows.Count > 0)
                {
                    iPoint = iPoint + dsResult.Tables[0].Rows[0]["SumPoint"].ToString().ToInt32();
                }
                iCurrentPointExpiry = dsResult.Tables[0].Rows[0]["PointExpiryDays"].ToString().ToInt32();
                if (iCurrentPointExpiry > iPointExpiryDays)
                {
                    iPointExpiryDays = iCurrentPointExpiry;
                }
            }
            entLoyaltyTransaction.Point = iPoint;
            entLoyaltyTransaction.PointExpiryDate = dtVoucherDate.Value.AddDays(iPointExpiryDays);
            lblCurrentBillPoints.Value = iPoint;
        }
        private void getPointDiscount()
        {
            if (lblPreviousBillPoints.Value < txtRedeemPoints.Value)
            {
                txtRedeemPoints.Value = 0;
            }
            lblLoyaltyDiscount.Value = 0;
            lblLoyaltyDiscountPercentage.Value = 0;
            var varPointSett = (from pnt in db.LoyaltyPointSettings
                                join prd in db.PeriodRanges on pnt.FK_PeriodRangeID equals prd.id
                                where (EntityFunctions.TruncateTime(prd.StartDate) <= EntityFunctions.TruncateTime(dtVoucherDate.Value)
                                && EntityFunctions.TruncateTime(prd.EndDate) >= EntityFunctions.TruncateTime(dtVoucherDate.Value))
                                && (pnt.isRangeBased == false || pnt.isRangeBased == null)
                                select pnt
                                  ).ToList();


            if (varPointSett != null && varPointSett.Count > 0)
            {
                LoyaltyPointSetting sett = varPointSett.FirstOrDefault();
                if (sett != null)
                {
                    int iPoint = sett.StartPoint.toInt32();
                    if (iPoint <= 0) { return; }
                    decimal dcmValue = sett.Value.ToDecimal();
                    decimal dcmValueofOnePoint = dcmValue / iPoint;
                    if (sett.FK_MVValueType == (int)ENMVMTValueType.FLAT)
                    {
                        lblLoyaltyDiscount.Value = txtRedeemPoints.Value * dcmValueofOnePoint;
                    }
                    else
                    {
                        lblLoyaltyDiscountPercentage.Value = txtRedeemPoints.Value * dcmValueofOnePoint;
                    }
                }

            }
            else
            {
                LoyaltyPointSetting sett = (from pnt in db.LoyaltyPointSettings
                                            join prd in db.PeriodRanges on pnt.FK_PeriodRangeID equals prd.id
                                            where (EntityFunctions.TruncateTime(prd.StartDate) <= EntityFunctions.TruncateTime(dtVoucherDate.Value)
                                            && EntityFunctions.TruncateTime(prd.EndDate) >= EntityFunctions.TruncateTime(dtVoucherDate.Value))
                                            && pnt.isRangeBased == true
                                            && (pnt.StartPoint <= txtRedeemPoints.Value && pnt.EndPoint >= txtRedeemPoints.Value)
                                            select pnt
                                  ).ToList().FirstOrDefault();
                if (sett != null)
                {
                    if (sett.FK_MVValueType == (int)ENMVMTValueType.FLAT)
                    {
                        lblLoyaltyDiscount.Value = sett.Value.ToDecimal();
                    }
                    else
                    {
                        lblLoyaltyDiscountPercentage.Value = sett.Value.ToDecimal();
                    }
                }

            }
            entLoyaltyTransaction.Redemption = txtRedeemPoints.Value.ToInt32();
            entLoyaltyTransaction.LoyaltyDiscount = lblLoyaltyDiscount.Value;

        }
        private void LoadSettings()
        {
            NumberFormat = GlobalFunctions.NmChar + GlobalFunctions.ANIDecimalSettings.Where(x => x.FK_MVTransactionType == (int)ENMVMTTransactionType.Sales).Single().NoofDecimals.ToString2();
            sQtyFormat = GlobalFunctions.NmChar + GlobalFunctions.CompanyNoofDecimalsQty;
            colFreeQty.DefaultCellStyle.Format = sQtyFormat;
            colQty.DefaultCellStyle.Format = NumberFormat;
            colRate.DefaultCellStyle.Format = NumberFormat;
            colNetAmount.DefaultCellStyle.Format = NumberFormat;
            txtAddDisc.Format = NumberFormat;
            txtAddDiscPerc.Format = NumberFormat;
            lblGrandAmount.Format = NumberFormat;
            lblGross.Format = NumberFormat;
            lblRoundoff.Format = NumberFormat;
            lblTotDiscount.Format = NumberFormat;
            lblTotTax.Format = NumberFormat;
            if (GlobalFunctions.blnVoucherCancelling) { btnDelete.Text = "Cancel"; }
            colFreeQty.Visible = GlobalFunctions.blnFreeIssues;
            colUnit.Visible = GlobalFunctions.blnUnit;
            txtAddDiscPerc.Visible = GlobalFunctions.blnAddnlDiscount;
            lblAddDiscCap.Visible = GlobalFunctions.blnAddnlDiscount;
            txtAddDisc.Visible = GlobalFunctions.blnAddnlDiscount;
            btnSalesType.Visible = GlobalFunctions.blnShowSalesType;
            using (SettingsDbEntities sdb = new SettingsDbEntities())
            {
                _weighScale=sdb.WeighScales.SingleOrDefault();
            }
        }
        private void LoadGroups()
        {
            entProductGroups = db.ProductGroups.ToList();
            foreach (ProductGroup prdGroup in entProductGroups)
            {
                atPOSButton btnGroup = new atPOSButton();
                btnGroup.Text = prdGroup.Name;
                btnGroup.Tag = prdGroup.id;
                btnGroup.FlatStyle = FlatStyle.Flat;
                btnGroup.FlatAppearance.BorderSize = 0;
                btnGroup.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnGroup.ForeColor = Color.Black;
                btnGroup.BackColor =SystemColors.ButtonShadow;
                btnGroup.Size = new Size(100, 60);
                btnGroup.Click += (snd, e) =>
                {
                    int iGroupID = btnGroup.Tag.ToString().ToInt32();
                    iCurrentGroupID = iGroupID;
                    int itemCount = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).Count();
                    LoadPages(itemCount);
                    entproducts = db.Products.Where(x => x.FK_ProductGroupID == iGroupID).OrderBy(x=>x.Name).Take(iProductsPerPage).ToList();
                    LoadProducts();
                };
                flowGroup.Controls.Add(btnGroup);
            }
        }
        private void LoadPages(int itemCount)
        {
            decimal dcmNoofPages=itemCount / iProductsPerPage;
            decimal dcrounded = dcmNoofPages - Math.Round(dcmNoofPages, 0);
            if (dcrounded != 0)
            {
                dcmNoofPages = dcmNoofPages + 1;
            }
            iNoofPages=dcmNoofPages.ToString().ToInt32();
            flowpages.Controls.Clear();
            for (int i = 1; i <= iNoofPages; i++)
            {
                atPOSButton btnPage = new atPOSButton();
                btnPage.Text = i.ToString();
                btnPage.Size = new Size(50, 30);
                btnPage.FlatStyle = FlatStyle.Flat;
                btnPage.FlatAppearance.BorderSize = 0;
                btnPage.BackColor = Color.FromArgb(163, 158, 239);
                btnPage.ForeColor = Color.Black;
                btnPage.Click += (sdd, ee) =>
                {
                    int iPageNumber=btnPage.Text.ToInt32();
                    entproducts = db.Products.Where(x => x.FK_ProductGroupID == iCurrentGroupID)
                        .OrderBy(x=>x.Name)
                        .Skip((iPageNumber - 1) * iProductsPerPage)
                        .Take(iProductsPerPage).ToList();
                    LoadProducts();
                };
                flowpages.Controls.Add(btnPage);
            }
        }
        private void LoadProducts()
        {
           
            flowProducts.Controls.Clear();

            foreach (Product product in entproducts)
            {
                atPOSButton btnProduct = new atPOSButton();
                btnProduct.Text = product.Name;
                btnProduct.Size = new Size(150, 80);
                btnProduct.FlatStyle = FlatStyle.Flat;
                btnProduct.FlatAppearance.BorderSize = 0;
                btnProduct.ForeColor = Color.Black;
                btnProduct.BackColor =SystemColors.ButtonShadow;
                btnProduct.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
                btnProduct.Tag = product;
                if (GlobalFunctions.blnProductImageInPOSButton)
                {
                    ProductVRL pvrl = db.ProductVRLs.Where(x => x.FK_ProductID == product.id).SingleOrDefault();
                    if (pvrl != null && pvrl.ProductImage != null)
                    {
                        btnProduct.BackgroundImage = ANIHelper.byteArrayToImage(pvrl.ProductImage);
                        btnProduct.BackgroundImageLayout = ImageLayout.Stretch;
                        btnProduct.TextAlign = ContentAlignment.BottomCenter;
                        btnProduct.FlatAppearance.BorderSize = 1;
                        
                    }
                    else
                    {
                        btnProduct.Image = null;
                    }
                }
                btnProduct.Click += (sndd, ee) =>
                {
                    Product _selectedProduct = (Product)btnProduct.Tag;
                    POSDTL _posdtl = AddProduct(_selectedProduct);
                    if (GlobalFunctions.blnShowRateEditWindow)
                    {
                        EditPOSItem(_posdtl);
                    }
                    txtItemSearch.Focus();
                };
                flowProducts.Controls.Add(btnProduct);
            }
        }
        private POSDTL AddWeighScaleProduct(Product _selectedProduct,decimal dcmQty,decimal dcmAmount)
        {
            POSDTL _newposdtl = new POSDTL();
            _newposdtl.FK_ProductID = _selectedProduct.id;
            _newposdtl.ProductCode = _selectedProduct.Code;
            _newposdtl.ProductName = _selectedProduct.Name;
            decimal dcmSalesRate;
            if(dcmAmount!=0)
            {
                dcmSalesRate = dcmAmount / dcmQty;
            }
            else
            {
                dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.Sales).ToDecimal();
            }
            _newposdtl.Rate = dcmSalesRate;
            _newposdtl.SalesRate = dcmSalesRate;
            _newposdtl.InclusiveRate = _newposdtl.Rate;
            _newposdtl.Qty = dcmQty;
            _newposdtl.UnitName = GlobalFunctions.strDefaultCaption;
            _newposdtl.FK_UnitID = null;
            _newposdtl.FK_BatchID = null;
            _newposdtl.SlNo = entPOSDtls.Count + 1;
            bindDTL.Add(_newposdtl);
            TaxCalculations(_newposdtl, true);
            CalcNetTotal(true);
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            fnRefreshDisplay(_newposdtl);
            return _newposdtl;
        }
        private POSDTL AddProduct(Product _selectedProduct,int? _UnitID=null,int? _BatchID=null,decimal dcmSalesRate=0)
        {
            POSDTL _newposdtl = new POSDTL();
            _newposdtl.FK_ProductID = _selectedProduct.id;
            _newposdtl.ProductCode = _selectedProduct.Code;
            _newposdtl.ProductName = _selectedProduct.Name;
            if (dcmSalesRate == 0)
            {
                dcmSalesRate = aniHelper.SelectRateFromProduct(_newposdtl, db, ENMVMTTransactionType.Sales).ToDecimal();
            }
            _newposdtl.Rate = dcmSalesRate;
            _newposdtl.SalesRate = dcmSalesRate;
            _newposdtl.InclusiveRate = _newposdtl.Rate;
            _newposdtl.Qty = 1;
            ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == _newposdtl.FK_ProductID
                && x.id == _UnitID).SingleOrDefault();
            if (productUnit != null)
            {
                _newposdtl.UnitName = productUnit.Name;
            }
            else
            {
                _newposdtl.UnitName = GlobalFunctions.strDefaultCaption;
            }
            _newposdtl.FK_UnitID = _UnitID;
            _newposdtl.FK_BatchID = _BatchID;
            _newposdtl.SlNo = entPOSDtls.Count+1;
            bindDTL.Add(_newposdtl);
            TaxCalculations(_newposdtl, true);
            CalcNetTotal(true);
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            fnRefreshDisplay(_newposdtl);
            return _newposdtl;
        }
        private void fnRefreshOnDiscount()
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                string sMessage = "Tot:" + (lblGross.Value + lblTotTax.Value).ToString("0.00");
                sMessage = sMessage + " Disc:" + txtAddDisc.Value.ToString("0.00");
                sMessage = sMessage + " Grand:" + lblGrandAmount.Value.ToString("0.00");
                ShowDisplayMessage(sMessage);
            }
        }
        private void fnRefreshDisplay(POSDTL posDtl)
        {
            if (GlobalFunctions.blnEnablePoleDisplay)
            {
                try
                {
                    if (posDtl != null)
                    {
                        string sMessage = String.Format("{0,-15}", posDtl.ProductName).Substring(0, 15);
                        sMessage = sMessage + " " + String.Format("{0,-4}", posDtl.Qty.ToString()).Substring(0, 4);
                        sMessage = sMessage + String.Format("{0,-6}", posDtl.Rate.ToString()).Substring(0, 6) + " TOT:" + lblGrandAmount.Value.ToString();
                        ShowDisplayMessage(sMessage);
                    }
                    else
                    {
                        string sMessage = lblGrandAmount.Value.ToString();
                        ShowDisplayMessage(sMessage);
                    }
                }
                catch { }
            }
        }
        private void CalcNetTotal(bool blnUpdateAddDiscAmount = true)
        {
            if (entPOSDtls == null) { return; }
            if (entPOSDtls.Count > 0)
            {
                lblGross.Value = entPOSDtls.Sum(x => x.Amount).ToDecimal();
                lblTotalQty.Value = entPOSDtls.Sum(x => x.Qty).ToDecimal();
                lblTotDiscount.Value = (entPOSDtls.Sum(x => x.SlabDiscount).ToDecimal() + entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal() + entPOSDtls.Sum(x => x.SpcialDiscount).ToDecimal());
                if (blnUpdateAddDiscAmount)
                {
                    txtAddDisc.Value = entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                }
                lblTotTax.Value = entPOSDtls.Sum(x => x.Tax1Amount).ToDecimal() + entPOSDtls.Sum(x => x.Tax2Amount).ToDecimal()
                  + entPOSDtls.Sum(x => x.Tax3Amount).ToDecimal() + entPOSDtls.Sum(x => x.AddnlTaxAmount).ToDecimal()
                  + entPOSDtls.Sum(x => x.ExciseAmount).ToDecimal() + entPOSDtls.Sum(x => x.VATAmount).ToDecimal()
                  + entPOSDtls.Sum(x => x.CGSTAmount).ToDecimal() + entPOSDtls.Sum(x => x.SGSTAmount).ToDecimal()
                  + entPOSDtls.Sum(x => x.IGSTAmount).ToDecimal();
                ;
                CalcGrandTotal();
            }
            else
            {
                lblGross.Value = 0;
                lblTotalQty.Value = 0;
                lblTotTax.Value = 0;
                lblGrandAmount.Value = 0;
                lblRoundoff.Value = 0;
            }
           
        }
        private void CalcGrandTotal()
        {
            lblGrandAmount.Value = entPOSDtls.Sum(x => x.NetAmount).ToDecimal();
            if (GlobalFunctions.strRoundoffSaleses != "")
            {
                decimal dcBeforeRoundOff = lblGrandAmount.Value;
                lblGrandAmount.Value = Math.Round(lblGrandAmount.Value, GlobalFunctions.strRoundoffSaleses.ToInt32());
                lblRoundoff.Value = dcBeforeRoundOff - lblGrandAmount.Value;
            }
            lblGrandAmount.Value = lblGrandAmount.Value + txtAddnlRoundoff.Value;
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                if (lblLoyaltyDiscountPercentage.Value > 0)
                {
                    lblLoyaltyDiscount.Value = (lblGrandAmount.Value * lblLoyaltyDiscountPercentage.Value / 100);
                }

                lblGrandAmount.Value = lblGrandAmount.Value - lblLoyaltyDiscount.Value;
            }
        }
        public void ClearAll()
        {
            errPvdr.Clear();
            dtVoucherDate.MaxDate = DateTime.Now.ToEnd();
            entLoyaltyTransaction = new LoyaltyTransaction();
            txtRedeemPoints.Value = 0;
            lblPreviousBillPoints.Value = 0;
            lblCurrentBillPoints.Value = 0;
            lblLoyaltyDiscount.Value = 0;
            lblLoyaltyDiscountPercentage.Value = 0;
            NewRecord = true;
            lblGross.Value = 0;
            chCurrentMobileNoKey = "";
            lblTotDiscount.Value = 0;
            lblTotTax.Value = 0;
            lblGrandAmount.Value = 0;
            txtMobileNo.Text = "";
            txtRemarks.Text = "";
            txtPartyName.Text = "";
            btnCustomer.Text = "Select Customer [F3]";
            btnDepo.Text = "Select Depo [F5]";
            btnCustomer.Tag = null;
            btnDepo.Tag = null;
            lblTotalQty.Value = 0;
            if (iDefaultCash != 0)
            {
                btnCustomer.Tag = iDefaultCash;
                btnCustomer.Text = entCustomers.Where(x => x.id == iDefaultCash).SingleOrDefault().LedgerName;
                blnPartyUnderCashInHand = true;
            }
            if (iDefaultDepo != 0)
            {
                btnDepo.Tag = iDefaultDepo;
                btnDepo.Text = entDepoBranches.Where(x => x.id == iDefaultDepo).SingleOrDefault().Name;
            }
            txtAddDisc.Value = 0;
            txtAddDiscPerc.Value = 0;
            lblRoundoff.Value = 0;
            txtAddnlRoundoff.Value = 0;
            dtVoucherDate.Value = DateTime.Now;
            bindDTL.DataSource = null;
            entPOSHdr = new POSHDR();
            entPOSDtls = new List<POSDTL>();
            entOldPOSDTL = new List<POSDTL>();
            entPOSPayments = new List<POSPayment>();
            entOldPOSPayments = new List<POSPayment>();
            txtVoucherNo.Enabled = true;
            fnBindGrid();
            string sDisplayText1 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText1).Substring(0, 20);
            string sDisplayText2 = String.Format("{0,-20}", GlobalFunctions.strIdleDisplayText2).Substring(0, 20);
            ShowDisplayMessage(sDisplayText1 + sDisplayText2);
            ApplyLoginUserSettings();
            
        }
        private void ApplyLoginUserSettings()
        {
            btnSalesMan.Enabled = !GlobalFunctions.blnUsrLockSalesMan;
            btnDepo.Enabled = !GlobalFunctions.blnUsrLockDepot;
            dtVoucherDate.Enabled = !GlobalFunctions.blnUsrDateLock;
            if (GlobalFunctions.blnAddnlDiscount)
            {
                txtAddDiscPerc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                lblAddDiscCap.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
                txtAddDisc.Visible = !GlobalFunctions.blnUsrHideAdditionalDiscount;
            }
            txtVoucherNo.Enabled = !GlobalFunctions.blnUsrLockVoucherNo;
            
        }
        public void GetSeqNo(string sVno)
        {
                int iSalesTypeID = btnSalesType.Tag == null ? 0 : btnSalesType.Tag.ToString().ToInt32();
                int iDepoID = btnDepo.Tag == null ? 0 : btnDepo.Tag.ToString().ToInt32();
                txtVoucherNo.Text = GlobalFunctions.getSequenceNo((int)ENMVMTTransactionType.POS, iSalesTypeID, iDepoID, sVno);
            
        }
        private bool ValidateSave()
        {
            if (txtVoucherNo.Text.Trim() == "")
            {
                errPvdr.SetError(txtVoucherNo, MessageKeys.MsgVoucherNumberCannotBeBlank);
                txtVoucherNo.Focus();
                return false;
            }
            if (btnCustomer.Tag == null)
            {
                errPvdr.SetError(btnCustomer, MessageKeys.MsgCustomerMustBeSelected);
                return false;
            }
            if (btnDepo.Tag == null)
            {
                errPvdr.SetError(btnDepo, MessageKeys.MsgDepoMustbeSelected);
                return false;
            }
            if (btnSalesMan.Tag == null)
            {
                errPvdr.SetError(btnSalesMan, MessageKeys.MsgSalesManMustBeSelected);
                return false;
            }
            if (btnSalesType.Tag == null)
            {
                errPvdr.SetError(btnSalesType, MessageKeys.MsgSalesTypeMustbBeSelected);
                return false;
            }
            if (entPOSDtls.Count == 0)
            {
                errPvdr.SetError(btnSalesType, MessageKeys.MsgAtleastOneRowMustBeEntered);
                return false;
            }
            foreach (DataGridViewRow drow in dgItems.Rows)
            {
                POSDTL posdtl = (POSDTL)drow.DataBoundItem;
                if (posdtl != null && posdtl.FK_ProductID != null)
                {
                    try
                    {
                        aniHelper.ValidateSalesRate(posdtl);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "")
                        {
                            drow.ErrorText = ex.Message;
                            dgItems.CurrentCell = drow.Cells[colRate.Name];
                            return false;
                        }
                    }
                    try
                    {
                        aniHelper.ValidateNegetiveStock(posdtl, NewRecord);
                    }
                    catch (Exception ex)
                    {
                        if (ex.Message != "")
                        {
                            drow.ErrorText = ex.Message;
                            dgItems.CurrentCell = drow.Cells[colQty.Name];
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        private bool SaveData(EnSaveType saveType)
        {
            try
            {

                if (!NewRecord)
                {
                    if (saveType == EnSaveType.Hold)
                    {
                        atMessageBox.Show("You can't hold already saved invoice!");
                        return false;
                    }
                    if (aniHelper.IsEditLocked(ENMVMTTransactionType.POS, dtVoucherDate.Value))
                    {
                        atMessageBox.Show(MessageKeys.MsgYouDonotHaveThePrevilegeForEdit);
                        return false;
                    }
                }
                if (!ValidateSave()) { return false; }
                if (NewRecord)
                {
                    db = atContext.CreateContext();
                    entPOSHdr = new POSHDR();
                    GetSeqNo(txtVoucherNo.Text);
                }
                #region Voucher Posting
                if (!blnSanctioningRequired)
                {
                    entPOSHdr.Sanctioned = true;
                    if (saveType != EnSaveType.Hold)
                    {
                        PostVoucher();
                        entPOSHdr.FK_VoucherHdrID = entVoucherHdr.id;
                        if (entPOSPayments.Count() > 0)
                        {
                            entPOSHdr.FK_PaymentHDRID = entVoucherHdrPayment.id;
                        }
                    }
                }
                else
                {
                    entPOSHdr.Sanctioned = false;
                }
                #endregion
                #region Saving POS  Hdr Entity
                entPOSHdr.ContextID = iContextID;
                entPOSHdr.LocationID = GlobalFunctions.LoginLocationID;
                entPOSHdr.LoginUserID = GlobalFunctions.LoginUserID;
                entPOSHdr.VoucherNo = txtVoucherNo.Text;
                entPOSHdr.VoucherDate = dtVoucherDate.Value;

                entPOSHdr.FK_DepoBranchID = btnDepo.Tag.ToString().ToInt32();
                entPOSHdr.GrandTotal = lblGrandAmount.Value;
                entPOSHdr.AddnlRoundoff = txtAddnlRoundoff.Value;
                entPOSHdr.FK_CashAccountID = btnCustomer.Tag.ToString2().ToInt32();
                entPOSHdr.FK_SalesType = btnSalesType.Tag.ToString2().ToInt32();
                entPOSHdr.FK_SalesAccountID = iDefaultSalesAccount;
                entPOSHdr.FK_CurrencyHdrID = iCurrencyID;
                entPOSHdr.ExRate = dcmExRate;
                entPOSHdr.DueDays = 0;
                entPOSHdr.PartysName = txtPartyName.Text;
                entPOSHdr.AddnlDiscount = txtAddDisc.Value;
                entPOSHdr.AddnlDiscountPerc = txtAddDiscPerc.Value;
                entPOSHdr.FK_SalesmanID = btnSalesMan.Tag.ToString().ToInt32();
                entPOSHdr.MobileNumber = txtMobileNo.Text.ToInt32();
                entPOSHdr.Remarks = txtRemarks.Text;
                if (saveType == EnSaveType.Hold)
                {
                    entPOSHdr.HoldStatus = true;
                }
                else
                {
                    entPOSHdr.HoldStatus = false;
                }
                if (NewRecord)
                {
                    db.POSHDRs.AddObject(entPOSHdr);
                }
                else
                {
                    db.ObjectStateManager.ChangeObjectState(entPOSHdr, System.Data.EntityState.Modified);
                }
                #endregion
                #region Removing Deleted Grid Items
                var a1 = entOldPOSDTL.Select(x => new { id = x.id });
                var a2 = entPOSDtls.Select(y => new { id = y.id });
                var deletedItems = a1.Except(a2);
                foreach (var deletedItem in deletedItems)
                {
                    POSDTL delItem = entOldPOSDTL.Where(x => x.id == deletedItem.id).First();
                    db.POSDTLs.DeleteObject(delItem);
                    aniHelper.DeleteInventory(ref db, transType, entPOSHdr, delItem);
                }
                #endregion
                #region Removing Deleted Payments
                var p1 = entOldPOSPayments.Select(x => new { id = x.id });
                var p2 = entPOSPayments.Select(y => new { id = y.id });
                var deletedpayments = p1.Except(p2);
                foreach (var deletedItem in deletedpayments)
                {
                    POSPayment delItPay = entOldPOSPayments.Where(x => x.id == deletedItem.id).First();
                    db.POSPayments.DeleteObject(delItPay);
                }
                #endregion
                #region Adding or Updating SalesDTLs
                foreach (POSDTL posDTL in entPOSDtls)
                {
                    if (posDTL.FK_ProductID != null)
                    {
                        posDTL.FK_POSHDRID = entPOSHdr.id;
                        posDTL.ContextID = iContextID;
                        posDTL.LocationID = GlobalFunctions.LoginLocationID;
                        posDTL.LoginUserID = GlobalFunctions.LoginUserID;

                        if (db.POSDTLs.Where(x => x.id == posDTL.id).ToList().Count == 0)
                        {
                            db.POSDTLs.AddObject(posDTL);
                            aniHelper.SaveInventory(ref db, transType, entPOSHdr, posDTL);
                        }
                        else
                        {
                            db.ObjectStateManager.ChangeObjectState(posDTL, System.Data.EntityState.Modified);
                            aniHelper.UpdateInventory(ref db, transType, entPOSHdr, posDTL);
                        }
                    }
                }
                #endregion
                #region Adding or Updating Payments
                foreach (POSPayment posPayment in entPOSPayments)
                {
                    posPayment.FK_POSHDRID = entPOSHdr.id;
                    if (db.POSPayments.Where(x => x.id == posPayment.id).ToList().Count == 0)
                    {
                        db.POSPayments.AddObject(posPayment);

                    }
                    else
                    {
                        db.ObjectStateManager.ChangeObjectState(posPayment, System.Data.EntityState.Modified);
                    }
                }
                #endregion
                #region LoyaltyTransactions
                if (entLoyaltyTransaction != null)
                {
                    if (db.LoyaltyTransactions.Where(x => x.VNo == txtVoucherNo.Text && x.VType == "POS").Any())
                    {
                        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_POSView;
                        db.ObjectStateManager.ChangeObjectState(entLoyaltyTransaction, System.Data.EntityState.Modified);
                    }
                    else
                    {
                        entLoyaltyTransaction.PreviousPoint = lblPreviousBillPoints.Value.ToInt32();
                        entLoyaltyTransaction.VNo = txtVoucherNo.Text;
                        entLoyaltyTransaction.VType = "POS";
                        entLoyaltyTransaction.ContextID = (int)EnContextID.ANI_POSView;
                        entLoyaltyTransaction.LocationID = GlobalFunctions.LoginLocationID;
                        entLoyaltyTransaction.LoginUserID = GlobalFunctions.LoginUserID;
                        db.LoyaltyTransactions.AddObject(entLoyaltyTransaction);
                    }
                }
                #endregion
                db.SaveChanges();
                if (NewRecord)
                {
                    _Vouchers.Add(new UpDownData() { id = entPOSHdr.id, Value = txtVoucherNo.Text });
                }
                #region Add To Product Rates
                if (saveType != EnSaveType.Hold)
                {
                    db = atContext.CreateContext();
                    if (!NewRecord)
                    {
                        aniHelper.RevertPreviousQty(ref db, iContextID, entPOSHdr.id, ENMVMTTransactionType.POS);
                        foreach (var deletedItem in deletedItems)
                        {
                            aniHelper.DeleteCurrentBarcodeTrans(ref db, iContextID, entPOSHdr.id, deletedItem.id, ENMVMTTransactionType.POS);
                        }
                    }
                    int i = 1;
                    foreach (POSDTL posDTL in entPOSDtls)
                    {
                        if (posDTL.FK_ProductID != null)
                        {
                            IInventoryDTL2 inventoryDtl = (IInventoryDTL2)posDTL;
                            aniHelper.CreateNewBarcode(i, ref db, iContextID, entPOSHdr.id, inventoryDtl, ENMVMTTransactionType.POS);
                        }
                        i++;
                    }
                    db.SaveChanges();
                }
                #endregion
                if (saveType == EnSaveType.Hold)
                {
                    atMessageBox.Show(MessageKeys.MsgVoucherHolded);
                }
                else
                {
                   // atMessageBox.Show(MessageKeys.MsgVoucherSaved); 
                }
            }
			catch(UpdateException updEx)
            {
				db.DetachAllEntities();
				if(updEx.InnerException != null)
				{
					if(updEx.InnerException.Message.Contains("UC_POSVoucherNo"))
					{
						return SaveData(saveType);
					}
				}

				ExceptionManager.Publish(updEx);
				atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
				return false; 
            }
            catch (Exception ex)
            {
				db.DetachAllEntities();
                ExceptionManager.Publish(ex);
				atMessageBox.Show(MessageKeys.MsgExceptionOccurredWhileSaving);
                return false;                
            }
            return true;
            
        }
        private void DeleteInvoice()
        {
            int hdrid = entPOSHdr.id;
            aniHelper.DeleteBarcodeTrans(ref db, iContextID, hdrid, ENMVMTTransactionType.POS);
            UpDownData _currentUpDown= _Vouchers.Where(x => x.id == entPOSHdr.id).FirstOrDefault();
            _Vouchers.Remove(_currentUpDown);
            foreach (POSDTL posDTL in entPOSDtls)
            {
				if(posDTL.FK_ProductID != null)
				{
					db.POSDTLs.DeleteObject(posDTL);
					aniHelper.DeleteInventory(ref db, transType, entPOSHdr, posDTL);
				}
            }
            foreach (POSPayment posPayment in entPOSPayments)
            {
                db.POSPayments.DeleteObject(posPayment);
            }
            aniHelper.DeleteVoucher(entPOSHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            db.POSHDRs.DeleteObject(entPOSHdr);
            db.SaveChanges();
            
        }
        private void CancelInvoice()
        {
            entPOSHdr.Cancelled = true;
            foreach (POSDTL posDTL in entPOSDtls)
			{
				if(posDTL.FK_ProductID != null)				
					aniHelper.DeleteInventory(ref db, transType, entPOSHdr, posDTL);				
			}
            aniHelper.DeleteVoucher(entPOSHdr.FK_VoucherHdrID, ref db);
            aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            db.ObjectStateManager.ChangeObjectState(entPOSHdr, System.Data.EntityState.Modified);
            db.SaveChanges();
        }
        private void LoadDefaultSettings()
        {
            Company company = db.Companies.Single();
            iCurrencyID = company.FK_Currency.toInt32();
            iDefaultCash = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultCash).Single().Value.toInt32();
            iDefaultDepo = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultDepo).Single().Value.toInt32();
            iDefaultSalesAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesAccount).Single().Value.toInt32();
            iDefaultBankAccount = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultBank).Single().Value.toInt32();
            entDefaultBank = db.Banks.Where(x => x.id == iDefaultBankAccount).SingleOrDefault();
            if (entDefaultBank == null)
            {
                atMessageBox.Show("Default Bank Account Not Set!");
                this.Close();
                return;
            }
            iDefaultBankAccountID = entDefaultBank.FK_AccountID.ToInt32();
            iDefaultSalesMan = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesMan).Single().Value.toInt32();
            iDefaultSalesType = GlobalFunctions.ANIDefaultSettings.Where(x => x.DefaultSettingsType == (int)ENMVMTDefault.DefaultSalesType).Single().Value.toInt32();
        }
        private void ApplyDefaultSettings()
        {
            Branch branch = db.Branches.Where(x => x.id == iDefaultDepo).FirstOrDefault();
            if (branch != null)
            {
                btnDepo.Text = branch.Name;
                btnDepo.Tag = branch.id;
                btnDepo.Refresh();
            }
            AccountLedger customerAccount = db.AccountLedgers.Where(x => x.id == iDefaultCash).FirstOrDefault();
            if (customerAccount != null)
            {
                btnCustomer.Text = customerAccount.LedgerName;
                btnCustomer.Tag = iDefaultCash;
                btnCustomer.Refresh();
            }

            MasterValue mvSlabType;
            if (iDefaultSalesType!=0)
            {
                mvSlabType = db.MasterValues.Where(x => x.id == iDefaultSalesType).FirstOrDefault();
            }
            else
            {
                mvSlabType = db.MasterValues.Where(x => x.id == (int)ENMVMTSalesType.None).FirstOrDefault();
            }
            if (mvSlabType != null)
            {
                btnSalesType.Text = mvSlabType.Name;
                btnSalesType.Tag = mvSlabType.id;
                btnSalesType.Refresh();
            }
            
            var defaultSalesMan = db.Employees.Where(x => x.id == iDefaultSalesMan).SingleOrDefault();
            if (defaultSalesMan != null)
            {
                btnSalesMan.Text = defaultSalesMan.Name;
                btnSalesMan.Tag = defaultSalesMan.id;
                btnSalesMan.Refresh();
            }
            var salesMan=(from login in db.LoginUsers 
                         join emp in db.Employees on login.FK_EmployeeID equals emp.id
                         where emp.FK_MVEmployeeTypeID ==(int)ENMVEmployeeType.SalesMan
                         && login.id==GlobalFunctions.LoginUserID     
                         select emp
                         ).FirstOrDefault();
            if(salesMan!=null)
            {
                btnSalesMan.Text = salesMan.Name;
                btnSalesMan.Tag = salesMan.id;
                btnSalesMan.Refresh();
            }
        }
        private bool FillProductRateBarcode(int iProductRateID)
        {
            POSDTL posDtl = new POSDTL();
            if (posDtl == null) { return false; }
           
            ProductRates prate = db.ProductRates.Where(x => x.id == iProductRateID).Single();
            Product p = db.Products.Where(x => x.id == prate.FK_ProductID).Single();
            posDtl.ProductCode = p.Code;
            posDtl.ProductName = p.Name;
            posDtl.SlNo = entPOSDtls.Count + 1;
            //  purchaseDtl.FK_ProductRateID = prate.id;
            posDtl.FK_ProductID = prate.FK_ProductID;
            posDtl.FK_BatchID = prate.FK_BatchID;
            posDtl.FK_RateID = prate.FK_RateID;
            posDtl.FK_UnitID = prate.FK_UnitID;
            posDtl.UserType1 = prate.UserType1;
            posDtl.UserType2 = prate.UserType2;
            posDtl.UserType3 = prate.UserType3;
            posDtl.UserType4 = prate.UserType4;
            posDtl.Qty = 1;
            posDtl.Rate = prate.SalesRate;
            posDtl.InclusiveRate = posDtl.Rate;
            posDtl.iBarcode = iProductRateID;
            TaxCalculations(posDtl, true, true, false);
            ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == posDtl.FK_ProductID
           && x.id == posDtl.FK_UnitID).SingleOrDefault();
            if (productUnit != null)
            {
                posDtl.UnitName = productUnit.Name;
            }
            else
            {
                posDtl.UnitName = GlobalFunctions.strDefaultCaption;
            }
            bindDTL.Add(posDtl);
            dgItems.Refresh();
            dgItems.FirstDisplayedScrollingRowIndex = dgItems.RowCount - 1;
            CalcNetTotal();
            fnRefreshDisplay(posDtl);
            return true;
        }
        private bool isWeughScaleBarcode(string sBarcode)
        {
            decimal dcmWeightWhole=0, dcmWeightFraction=0, dcmRateWhole=0, dcmRateFraction=0;
            decimal dcmQty=0,dcmAmount=0;
            string sCheckDigit="";
            if (_weighScale == null) { return false; }
            if (_weighScale.POSChar != "")
            {
                if (sBarcode.Substring(0, _weighScale.POSChar.Length) == _weighScale.POSChar) // Check POS Char Found in Barcode
                {
                    return false;
                }
            }
            string spcode = sBarcode.Substring(_weighScale.POSChar.Length , _weighScale.PcodeLength.toInt32());
            Product _product = db.Products.Where(x => x.Code == spcode).FirstOrDefault();
            if (_product == null) { return false; }
            ProductVRL _productVRL = db.ProductVRLs.Where(x => x.id == _product.id).SingleOrDefault();
            if (_productVRL == null) { return false; }
            if (_productVRL.WeighScaleReadMode == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct == null) { return false; }
            if (_productVRL.IsWeighingScaleProduct.toInt32() == 0) { return false; }
            if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.QtyWise)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.CheckDigit.Length))
                {
                    return false;
                }
                dcmWeightWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32(), _weighScale.WheightWholeLength.ToInt32()).ToDecimal();
                dcmWeightFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32(), _weighScale.WeightFractionLength.ToInt32()).ToDecimal();
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32()
                + _weighScale.WeightFractionLength.ToInt32()
                , _weighScale.CheckDigit.Length);
                dcmQty = (dcmWeightWhole.ToString() + "." + dcmWeightFraction.ToString()).ToDecimal();
                if (dcmQty == 0) { return false; }
                dcmAmount = 0;
            }
            else if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.AmountWise)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.toInt32()
                    + _weighScale.CheckDigit.Length))
                {
                    return false;
                }
                dcmRateWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() , _weighScale.RateWholeLength.toInt32()).ToDecimal();
                dcmRateFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() 
                    + _weighScale.RateWholeLength.toInt32(), _weighScale.RateFractionLength.toInt32()).ToDecimal();
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() 
                + _weighScale.RateWholeLength.toInt32()
                + _weighScale.RateFractionLength.toInt32(), _weighScale.CheckDigit.Length);
                dcmAmount = (dcmRateWhole.ToString() + "." + dcmRateFraction.ToString()).ToDecimal();
                if (dcmAmount == 0) { return false; }
                dcmQty = 1;
            }
            else if (_productVRL.WeighScaleReadMode == (int)ENMVWeighScaleReadMethod.AmountAndQty)
            {
                if (sBarcode.Length != (_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.ToInt32()
                    + _weighScale.CheckDigit.Length))
                {
                    return false;
                }
                dcmWeightWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32(), _weighScale.WheightWholeLength.ToInt32()).ToDecimal();
                dcmWeightFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32(), _weighScale.WeightFractionLength.ToInt32()).ToDecimal();
                dcmRateWhole = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    , _weighScale.RateWholeLength.toInt32()).ToDecimal();
                dcmRateFraction = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32()
                    + _weighScale.WheightWholeLength.toInt32() + _weighScale.WeightFractionLength.toInt32()
                    + _weighScale.RateWholeLength.toInt32(), _weighScale.RateFractionLength.toInt32()).ToDecimal();
                sCheckDigit = sBarcode.Substring(_weighScale.POSChar.Length + _weighScale.PcodeLength.toInt32() + _weighScale.WheightWholeLength.ToInt32()
                + _weighScale.WeightFractionLength.ToInt32()
                + _weighScale.RateWholeLength.toInt32() + _weighScale.RateFractionLength.ToInt32()
                , _weighScale.CheckDigit.Length);
                dcmQty = (dcmWeightWhole.ToString() + "." + dcmWeightFraction.ToString()).ToDecimal();
                dcmAmount = (dcmRateWhole.ToString() + "." + dcmRateFraction.ToString()).ToDecimal();
                if (dcmAmount == 0 && dcmQty == 0) { return false; }
            }
            if (sCheckDigit != _weighScale.CheckDigit)
            {
                return false;
            }
            AddWeighScaleProduct(_product,dcmQty,dcmAmount);
            return true;
           
            
        }
        private bool FillBarcodeDetails(string sBarcodeID)
        {
            if (sBarcodeID.Trim() == "") { return false; }
            int iBarcodeID = sBarcodeID.ToInt32();
            if (db.ProductRates.Any(x => x.id == iBarcodeID) && GlobalFunctions.blnUsingBarcodeSales && GlobalFunctions.blnRateWiseBarcodeReading)
            {
                return FillProductRateBarcode(sBarcodeID.ToInt32());
            }
            else if (db.Products.Where(x => x.Code == sBarcodeID).Any()) // Product Based Code
            {
                Product product = db.Products.Where(x => x.Code == sBarcodeID).FirstOrDefault();
                if (product != null)
                {
                    AddProduct(product);
                }
                return true;
            }
            else if (db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).Any() && GlobalFunctions.blnUsingBarcodeSales) // Unit Based Barcode
            {
                ProductRates prateUnit = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID && x.isDefault == true).FirstOrDefault();
                Product product = db.Products.Where(x => x.id == prateUnit.FK_ProductID).FirstOrDefault();
                if (product != null)
                {
                    AddProduct(product,prateUnit.FK_UnitID,null,prateUnit.SalesRate.ToDecimal());
                }
                return true;
            }
            else if (db.ProductRates.Where(x => x.BatchBarcode == sBarcodeID).Any() && GlobalFunctions.blnUsingBarcodeSales) // Batch Barcode
            {
                ProductRates prateBatch = db.ProductRates.Where(x => x.UnitBarcode == sBarcodeID).FirstOrDefault();
                Product product = db.Products.Where(x => x.id == prateBatch.FK_ProductID).FirstOrDefault();
                if (product != null)
                {
                    AddProduct(product,null,prateBatch.FK_BatchID,prateBatch.SalesRate.ToDecimal());
                }
                return true;
            }
            else if (isWeughScaleBarcode(sBarcodeID))
            {

                return true;
            }
            else
            {
                return false;
            }
        }
        private void EditPOSItem(POSDTL posdtl)
        {
            //EditPOSItemView frm = new EditPOSItemView(posdtl, NumberFormat, sQtyFormat, this);
            //if (frm.ShowDialog() == DialogResult.OK)
            //{
            //    ProductUnit productUnit = db.ProductUnits.Where(x => x.FK_ProductID == posdtl.FK_ProductID
            //     && x.id == posdtl.FK_UnitID).SingleOrDefault();
            //    if (productUnit != null)
            //    {
            //        posdtl.UnitName = productUnit.Name;
            //    }
            //    else
            //    {
            //        posdtl.UnitName = GlobalFunctions.strDefaultCaption;
            //    }
            //    CalcNetTotal(true);
            //    dgItems.Refresh();
            //    fnRefreshDisplay(posdtl);
            //}
        }
        private void SaveAndPrint(EnSaveType _saveType)
        {
            if (SaveData(_saveType))
            {
                if (btnSalesType.Tag == null)
                {
                    atMessageBox.Show(MessageKeys.MsgSalesTypeMustbBeSelected);
                    return;
                }
                //if (entPOSHdr.id == 0)
                //{
                //    atMessageBox.Show("Save Invoice Before Print!");
                //}
                if (GlobalFunctions.blnPrintWhileSavingSales)
                {
                    PrintInvoiceHelper printInvoice = new PrintInvoiceHelper();
                    printInvoice.PrintOut("POS", entPOSHdr.id, btnSalesType.Tag.ToString2().ToInt32(), GlobalFunctions.blnPrintPreview);
                }
                ClearAll();
                GetSeqNo("");
                
            }
        }
        #endregion
        #region SlabCalculations
        private void CalculateAdditionalDiscountPercentage()
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                //SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - (SalesDTL.SlabDiscount + SalesDTL.SpcialDiscount)) * SalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SlabDiscount) * SalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SpcialDiscount) * SalesDTL.AddnlDiscPerc;
            }
            else
            {
                lblGross.Value = entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();

                if (lblGross.Value > 0 && txtAddDisc.Value > 0)
                {
                    txtAddDiscPerc.Value = Math.Round(((txtAddDisc.Value * 100) / lblGross.Value), NumberFormat.Substring(1, 1).ToInt32());
                }
                else
                {
                    txtAddDiscPerc.Value = 0m;
                }

            }

        }
        private void SplitAdditionalDiscount(bool blnFromPercentage)
        {
            if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
            {
                //SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - (SalesDTL.SlabDiscount + SalesDTL.SpcialDiscount)) * SalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
            {
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SlabDiscount) * SalesDTL.AddnlDiscPerc;
            }
            else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
            {
                // SalesDTL.AddnlDiscount = (SalesDTL.GrossAmount - SalesDTL.SpcialDiscount) * SalesDTL.AddnlDiscPerc;
            }
            else
            {
                SplitAddnlDiscountGross(blnFromPercentage);
            }
            
            CalcNetTotal(blnFromPercentage);
            dgItems.Refresh();
        }
        private void SplitAddnlDiscountGross(bool blnFromPercentage)
        {
            if (entPOSDtls == null) { return; }
            if (entPOSDtls.Count <= 0) { return; }
            lblGross.Value = entPOSDtls.Sum(x => x.GrossAmount).ToString().ToDecimal();
            foreach (POSDTL posDTL in entPOSDtls)
            {
                if (posDTL.FK_ProductID != null)
                {
                    posDTL.GrossAmount = (posDTL.Qty * posDTL.Rate).ToDecimal();
                    posDTL.AddnlDiscPerc = txtAddDiscPerc.Value;
                    posDTL.AddnlDiscount = posDTL.GrossAmount * posDTL.AddnlDiscPerc / 100;
                    posDTL.AddnlDiscount = Math.Round(posDTL.AddnlDiscount.ToDecimal(), NumberFormat.Substring(1, 1).ToInt32());
                    TaxCalculations(posDTL);
                }
            }
            //Adjust round off diff
            if (!blnFromPercentage)
            {
                decimal dcCalculatedTotalDiscount = entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                decimal dcActualEnteredDiscount = txtAddDisc.Value;
                decimal dcDiff = dcActualEnteredDiscount - dcCalculatedTotalDiscount;
                POSDTL pdtl = entPOSDtls.First();
                pdtl.AddnlDiscount = pdtl.AddnlDiscount + dcDiff;
                TaxCalculations(pdtl, false);
            }
            else
            {
                decimal dcmAddDiscountAmount = entPOSDtls.Sum(x => x.AddnlDiscount).ToDecimal();
                txtAddDisc.Value = dcmAddDiscountAmount;
            }
        }
        public void TaxCalculations(POSDTL _posDTL,bool blnUpdateAddDiscAmount=true,bool blnFetchSlabs=true,bool blnFromRate=false)
        {

             ENMVMTTransactionType TransactionType=ENMVMTTransactionType.Sales;
            List<Slab> Slabs;
            Slab Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab;
            int iProductID, iTransactionType;
            if (_posDTL != null)
            {
                if (_posDTL.FK_ProductID == null) { return; }

                iProductID = _posDTL.FK_ProductID.toInt32();
                iTransactionType = (int)TransactionType;
                if (blnFetchSlabs)
                {
                    initSlabPercentage(_posDTL);
                    Slabs = (from slab in db.Slabs
                             join prdSlab in db.ProductSlabs on slab.id equals prdSlab.FK_SlabID
                             where (EntityFunctions.TruncateTime(dtVoucherDate.Value) >= EntityFunctions.TruncateTime(slab.StartDate) && EntityFunctions.TruncateTime(dtVoucherDate.Value) <= EntityFunctions.TruncateTime(slab.EndDate))
                             && prdSlab.FK_ProductID == iProductID
                             && prdSlab.FK_MasterValueTransactionType == iTransactionType
                             select slab).ToList();
                    Tax1Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Tax1).FirstOrDefault();
                    Tax2Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Tax2).FirstOrDefault();
                    Tax3Slab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Tax3).FirstOrDefault();
                    GSTSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.GST).FirstOrDefault();
                    VATSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.VAT).FirstOrDefault();
                    AddnlTaxSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.AdditionalTax).FirstOrDefault();
                    DiscountSlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.Discount).FirstOrDefault();
                    ExciseDutySlab = Slabs.Where(x => x.FK_MasterValueSlabType == (int)ENMVMTSlabType.ExciseDuty).FirstOrDefault();
                    if (Tax1Slab != null) _posDTL.FK_TAX1SlabID = Tax1Slab.id;
                    if (Tax2Slab != null) _posDTL.FK_TAX2SlabID = Tax2Slab.id;
                    if (Tax3Slab != null) _posDTL.FK_TAX3SlabID = Tax3Slab.id;
                    if (VATSlab != null) _posDTL.FK_VATSlabID = VATSlab.id;
                    if (AddnlTaxSlab != null) _posDTL.FK_AddnlTaxSlabID = AddnlTaxSlab.id;
                    if (DiscountSlab != null) _posDTL.FK_DiscountSlabID = DiscountSlab.id;
                    if (ExciseDutySlab != null) _posDTL.FK_ExciseSlabID = ExciseDutySlab.id;
                    if (GSTSlab != null) _posDTL.FK_GSTSlabID = GSTSlab.id;
                }
                else
                {
                    Slabs = (from slab in db.Slabs
                             select slab).ToList();
                    Tax1Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX1SlabID).SingleOrDefault();
                    Tax2Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX2SlabID).SingleOrDefault();
                    Tax3Slab = Slabs.Where(x => x.id == _posDTL.FK_TAX3SlabID).SingleOrDefault();
                    GSTSlab = Slabs.Where(x => x.id == _posDTL.FK_GSTSlabID).SingleOrDefault();
                    VATSlab = Slabs.Where(x => x.id == _posDTL.FK_VATSlabID).SingleOrDefault();
                    AddnlTaxSlab = Slabs.Where(x => x.id == _posDTL.FK_AddnlTaxSlabID).SingleOrDefault();
                    DiscountSlab = Slabs.Where(x => x.id == _posDTL.FK_DiscountSlabID).SingleOrDefault();
                    ExciseDutySlab = Slabs.Where(x => x.id == _posDTL.FK_ExciseSlabID).SingleOrDefault();
                }

                decimal dcTotalInclusiveTaxPerc = getTotalInclusiveTaxPercentage(Tax1Slab, Tax2Slab, Tax3Slab, GSTSlab, VATSlab, AddnlTaxSlab, DiscountSlab, ExciseDutySlab);

                #region Exclusive Rate From Inclusive Rate



                if (blnFromRate==false)
                {
                    if (TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
                    {
                        _posDTL.Rate = (_posDTL.InclusiveRate * 100) / (100 + dcTotalInclusiveTaxPerc);// Exclusive Rate
                    }
                }
                #endregion
                #region Applying Slab
                _posDTL.Amount = (_posDTL.Qty * _posDTL.Rate).ToDecimal();
                _posDTL.GrossAmount = (_posDTL.Qty * _posDTL.Rate).ToDecimal();
                _posDTL.NetAmount = _posDTL.GrossAmount;
                ApplyDiscount(DiscountSlab, _posDTL);
                ApplyAdditionalDiscount(_posDTL, blnUpdateAddDiscAmount);
                _posDTL.TaxableAmount = _posDTL.NetAmount;
                ApplyExcise(ExciseDutySlab, _posDTL);
                ApplyTax1(Tax1Slab, _posDTL);
                ApplyTax2(Tax2Slab, _posDTL, db);
                ApplyTax3(Tax3Slab, _posDTL, db);
                ApplyAddnlTax(AddnlTaxSlab, _posDTL, db);
                ApplyVAT(VATSlab, _posDTL, db);
                ApplyGST(GSTSlab, _posDTL, db, TransactionType, btnSalesType.Tag.ToString2().ToInt32());
                #endregion
                //#region Inclusive
                if (blnFromRate)
                {
                    if (TransactionType == ENMVMTTransactionType.Sales && GlobalFunctions.blnInclusiveRateInSales)
                    {
                        _posDTL.InclusiveRate = (_posDTL.Rate * (100 + dcTotalInclusiveTaxPerc)) / 100;// Inclusive  Rate
                    }
                }
                //#endregion
                tmrGrandTotal.Enabled = true;
                if (GlobalFunctions.blnEnableLoyaltyCard)
                {
                    fnCalculateLoyaltyPoint();
                }
            }
        }
        private decimal getTotalInclusiveTaxPercentage(params Slab[] slabs)
        {
            decimal totalPerc = 0;
            foreach (Slab slab in slabs)
            {
                if (slab != null && slab.isInclusive.toInt32() == 1 && slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount)
                {
                    totalPerc += slab.Value.ToDecimal();
                }
            }
            return totalPerc;
        }
        private void initSlabPercentage(IInventoryDTL inventoryDtl)
        {
            inventoryDtl.FK_TAX1SlabID = null;
            inventoryDtl.FK_TAX2SlabID = null;
            inventoryDtl.FK_TAX3SlabID = null;
            inventoryDtl.FK_VATSlabID = null;
            inventoryDtl.FK_ExciseSlabID = null;
            inventoryDtl.FK_AddnlTaxSlabID = null;
            inventoryDtl.FK_DiscountSlabID = null;
            inventoryDtl.FK_GSTSlabID = null;
            inventoryDtl.SlabDiscount = 0;
            inventoryDtl.SlabDiscountPerc = 0;
            inventoryDtl.ExciseAmount = 0;
            inventoryDtl.ExcisePerc = 0;
            inventoryDtl.Tax1Amount = 0;
            inventoryDtl.Tax1Perc = 0;
            inventoryDtl.Tax2Amount = 0;
            inventoryDtl.Tax2Perc = 0;
            inventoryDtl.Tax3Amount = 0;
            inventoryDtl.Tax3Perc = 0;
            inventoryDtl.AddnlTaxAmount = 0;
            inventoryDtl.AddnlTaxPerc = 0;
            inventoryDtl.VATAmount = 0;
            inventoryDtl.VATPerc = 0;
            inventoryDtl.CGSTAmount = 0;
            inventoryDtl.CGSTPerc = 0;
            inventoryDtl.SGSTAmount = 0;
            inventoryDtl.SGSTPerc = 0;
            inventoryDtl.IGSTAmount = 0;
            inventoryDtl.IGSTPerc = 0;
        }
        private void ApplyDiscount(Slab DiscountSlab, IInventoryDTL purchaseDtl)
        {
            if (DiscountSlab == null) { return; }
            if (DiscountSlab.Value == 0) { return; }
            if (DiscountSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                if (DiscountSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)
                {
                    purchaseDtl.SlabDiscountPerc = DiscountSlab.Value;
                    purchaseDtl.SlabDiscount = (purchaseDtl.GrossAmount * purchaseDtl.SlabDiscountPerc / 100);
                }
                purchaseDtl.NetAmount = purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount;
            }
        }
        
        private void ApplyAdditionalDiscount(IInventoryDTL purchaseDtl, bool IsUpdateAddlDiscount)
        {
            if (IsUpdateAddlDiscount)
            {
                if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GTS")
                {
                    //purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - (purchaseDtl.SlabDiscount + purchaseDtl.SpcialDiscount)) * purchaseDtl.AddnlDiscPerc;
                }
                else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GT")
                {
                    // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SlabDiscount) * purchaseDtl.AddnlDiscPerc;
                }
                else if (GlobalFunctions.getANIVariable((int)ENAniVariables.AddnlDiscountCalculation) == "GS")
                {
                    // purchaseDtl.AddnlDiscount = (purchaseDtl.GrossAmount - purchaseDtl.SpcialDiscount) * purchaseDtl.AddnlDiscPerc;
                }
                else
                {
                    purchaseDtl.AddnlDiscount = purchaseDtl.GrossAmount * (purchaseDtl.AddnlDiscPerc ?? 0) / 100;
                }
            }
            purchaseDtl.NetAmount -= purchaseDtl.AddnlDiscount ?? 0;
        }
        private void ApplyExcise(Slab ExciseSlab, IInventoryDTL purchaseDtl)
        {
            if (ExciseSlab == null) { return; }
            if (ExciseSlab.Value == 0) { return; }
            if (ExciseSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.ExcisePerc = ExciseSlab.Value;
                if (ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.ExciseAmount = (purchaseDtl.GrossAmount * purchaseDtl.ExcisePerc / 100);
                }
                else if (ExciseSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.ExciseAmount = (purchaseDtl.TaxableAmount * purchaseDtl.ExcisePerc / 100);
                }
                if (ExciseSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.ExciseAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.ExciseAmount;
                }
            }
        }
        private void ApplyTax1(Slab Tax1Slab, IInventoryDTL purchaseDtl)
        {
            if (Tax1Slab == null) { return; }
            if (Tax1Slab.Value == 0) { return; }
            if (Tax1Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax1Perc = Tax1Slab.Value;
                if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax1Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax1Perc / 100);
                }
                else if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax1Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax1Perc / 100);
                }
                else if (Tax1Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax1Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount) * purchaseDtl.Tax1Perc / 100);
                }
                if (Tax1Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax1Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax1Amount;
                }
            }

        }
        private void ApplyTax2(Slab Tax2Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (Tax2Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax2Slab.Value == 0) { return; }
            if (Tax2Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax2Perc = Tax2Slab.Value;
                if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax2Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax2Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax2Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.Tax2Perc / 100);
                }
                else if (Tax2Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax2Slab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.Tax2Amount = (dcanotherSlabAmount * purchaseDtl.Tax2Perc / 100);
                }
                if (Tax2Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax2Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax2Amount;
                }
            }
        }
        private void ApplyTax3(Slab Tax3Slab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (Tax3Slab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (Tax3Slab.Value == 0) { return; }
            if (Tax3Slab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.Tax3Perc = Tax3Slab.Value;
                if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.Tax3Amount = (purchaseDtl.GrossAmount * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.Tax3Amount = (purchaseDtl.TaxableAmount * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.Tax3Amount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount) * purchaseDtl.Tax3Perc / 100);
                }
                else if (Tax3Slab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(Tax3Slab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.Tax3Amount = (dcanotherSlabAmount * purchaseDtl.Tax3Perc / 100);
                }
                if (Tax3Slab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.Tax3Amount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.Tax3Amount;
                }
            }
        }
        private void ApplyAddnlTax(Slab AddnlTaxSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (AddnlTaxSlab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (AddnlTaxSlab.Value == 0) { return; }
            if (AddnlTaxSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.AddnlTaxPerc = AddnlTaxSlab.Value;
                if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.AddnlTaxAmount = (purchaseDtl.GrossAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.AddnlTaxAmount = (purchaseDtl.TaxableAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.AddnlTaxAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount + purchaseDtl.Tax2Amount + purchaseDtl.Tax3Amount) * purchaseDtl.AddnlTaxPerc / 100);
                }
                else if (AddnlTaxSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(AddnlTaxSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.AddnlTaxAmount = (dcanotherSlabAmount * purchaseDtl.AddnlTaxPerc / 100);
                }
                if (AddnlTaxSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.AddnlTaxAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.AddnlTaxAmount;
                }
            }
        }
        private void ApplyVAT(Slab VATSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            if (VATSlab == null) { return; }
            decimal? dcanotherSlabAmount = 0;
            if (VATSlab.Value == 0) { return; }
            if (VATSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.VATPerc = VATSlab.Value;
                if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.VATAmount = (purchaseDtl.GrossAmount * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.VATAmount = (purchaseDtl.TaxableAmount * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.VATAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.VATPerc / 100);
                }
                else if (VATSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(VATSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.VATAmount = (dcanotherSlabAmount * purchaseDtl.VATPerc / 100);
                }
                if (VATSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.VATAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.VATAmount;
                }
            }
        }
        private void ApplyGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db, ENMVMTTransactionType TransactionType, int? PurchaseSalesType)
        {
            if (GSTSlab == null) { return; }
            if (PurchaseSalesType == null) { return; }
            if (GSTSlab.Value == 0) { return; }
            if (GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                bool? blnInterState = IsInterStateGST(TransactionType, PurchaseSalesType.Value);
                if (blnInterState != null)
                {
                    if (blnInterState.Value)
                    {
                        purchaseDtl.CGSTPerc = GSTSlab.Value / 2;
                        purchaseDtl.SGSTPerc = GSTSlab.Value / 2;
                        ApplyCGSTAndSGST(GSTSlab, purchaseDtl, db);
                    }
                    else
                    {
                        purchaseDtl.IGSTPerc = GSTSlab.Value;
                        ApplyIGST(GSTSlab, purchaseDtl, db);
                    }
                }
            }
        }
        private void ApplyCGSTAndSGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcanotherSlabAmount = 0;

            if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
            {
                purchaseDtl.CGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
            {
                purchaseDtl.CGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
            {
                purchaseDtl.CGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.SGSTPerc / 100);
            }
            else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
            {
                dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, purchaseDtl, db);
                purchaseDtl.CGSTAmount = (dcanotherSlabAmount * purchaseDtl.CGSTPerc / 100);
                purchaseDtl.SGSTAmount = (dcanotherSlabAmount * purchaseDtl.SGSTPerc / 100);
            }
            if (GSTSlab.AddorLess == 1)
            {
                purchaseDtl.NetAmount = purchaseDtl.NetAmount + (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount);
            }
            else
            {
                purchaseDtl.NetAmount = purchaseDtl.NetAmount - (purchaseDtl.CGSTAmount + purchaseDtl.SGSTAmount);
            }
        }
        private void ApplyIGST(Slab GSTSlab, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcanotherSlabAmount = 0;
            if (GSTSlab.Value == 0) { return; }
            if (GSTSlab.FK_MasterValueValueType == (int)ENMVMTValueType.Percentage)
            {
                purchaseDtl.IGSTPerc = GSTSlab.Value;
                if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.Gross)  // Gross
                {
                    purchaseDtl.IGSTAmount = (purchaseDtl.GrossAmount * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.TaxableAmount) // Taxable
                {
                    purchaseDtl.IGSTAmount = (purchaseDtl.TaxableAmount * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.NetAmount) // NetAmount
                {
                    purchaseDtl.IGSTAmount = ((purchaseDtl.TaxableAmount + purchaseDtl.ExciseAmount + purchaseDtl.Tax1Amount) * purchaseDtl.IGSTPerc / 100);
                }
                else if (GSTSlab.FK_MasterValueBase == (int)ENMVMTBase.AnotherSlabValue)
                {
                    dcanotherSlabAmount = getAnotherSlabAmount(GSTSlab.FK_AnotherSlab, purchaseDtl, db);
                    purchaseDtl.IGSTAmount = (dcanotherSlabAmount * purchaseDtl.IGSTPerc / 100);
                }
                if (GSTSlab.AddorLess == 1)
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount + purchaseDtl.IGSTAmount;
                }
                else
                {
                    purchaseDtl.NetAmount = purchaseDtl.NetAmount - purchaseDtl.IGSTAmount;
                }
            }
        }
        private decimal? getAnotherSlabAmount(int? slabTypeID, IInventoryDTL purchaseDtl, atACCContextEntities db)
        {
            decimal? dcAmount = 0;
            switch (slabTypeID)
            {
                case (int)ENMVMTSlabType.Tax1:
                    dcAmount = purchaseDtl.Tax1Amount;
                    break;
                case (int)ENMVMTSlabType.Tax2:
                    dcAmount = purchaseDtl.Tax2Amount;
                    break;
                case (int)ENMVMTSlabType.Tax3:
                    dcAmount = purchaseDtl.Tax3Amount;
                    break;
                case (int)ENMVMTSlabType.VAT:
                    dcAmount = purchaseDtl.VATAmount;
                    break;
            }

            return dcAmount;
        }
        public bool? IsInterStateGST(ENMVMTTransactionType TransType, int PurchaseSalesType)
        {
            if ((int)TransType == (int)ENMVMTTransactionType.Purchase)
            {
                if (PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTInterStateB2BUnreg)
                {
                    return true;
                }
                else if (PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTPurchaseType.GSTIntraStateB2BUnreg)
                {
                    return false;
                }
                else
                {
                    return null;
                }
            }
            else if ((int)TransType == (int)ENMVMTTransactionType.Sales)
            {
                if (PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTInterStateB2C)
                {
                    return true;
                }
                else if (PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2B || PurchaseSalesType == (int)ENMVMTSalesType.GSTIntraStateB2C)
                {
                    return false;
                }
                else
                {
                    return null;
                }
            }
            else
            {
                return null;
            }
        }
        #endregion
        #region Control Events
        private void txtAddDiscPerc_Enter(object sender, EventArgs e)
        {
            
        }
        private void txtAddDiscPerc_Leave(object sender, EventArgs e)
        {
            
        }
        private void txtAddDisc_Enter(object sender, EventArgs e)
        {
            
        }
        private void txtAddDisc_Leave(object sender, EventArgs e)
        {
            
        }
        private void txtAddnlRoundoff_Enter(object sender, EventArgs e)
        {
            
        }
        private void txtAddnlRoundoff_Leave(object sender, EventArgs e)
        {
            
        }
        private void btnPlus_Click(object sender, EventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                if (posdtl.Qty == -1)
                {
                    posdtl.Qty = 1;
                }
                else
                {
                    posdtl.Qty = posdtl.Qty + 1;
                }
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
        }
        private void btnMinus_Click(object sender, EventArgs e)
        {
            POSDTL posdtl = getCurrent();
            if (posdtl != null)
            {
                if (posdtl.Qty == 1)
                {
                    posdtl.Qty = -1;
                }
                else
                {
                    posdtl.Qty = posdtl.Qty - 1;
                }
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(posdtl);
            }
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgItems.CurrentRow != null)
            {
                if (atMessageBox.Show("Are you sure to delete this item?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                
                    
                
                dgItems.Rows.Remove(dgItems.CurrentRow);
                SplitAdditionalDiscount(false);
                fnRefreshDisplay(null);
            }
        }
        private void posItemList_POSListRemove(object source, POSRemoveItemEventArgs e)
        {
            CalcNetTotal(true);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            SelectCustomerView customer = new SelectCustomerView(entCustomers);
            if (customer.ShowDialog() == DialogResult.OK)
            {
                if (customer.SelectedID != null)
                {
                    blnPartyUnderCashInHand = aniHelper.isUnderCashInHand(customer.SelectedID.toInt32());
                    AccountLedger al = db.AccountLedgers.Where(x => x.id == customer.SelectedID).SingleOrDefault();
                    btnCustomer.Text = al.LedgerName;
                    btnCustomer.Tag = al.id;
                    btnCustomer.Refresh();
                }
            }
        }
        private void btnSalesMan_Click(object sender, EventArgs e)
        {
            SelectSalesMan salesMan = new SelectSalesMan(entSalesMans);
            if (salesMan.ShowDialog() == DialogResult.OK)
            {
                if (salesMan.SelectedID != null)
                {
                    Employee emp = db.Employees.Where(x => x.id == salesMan.SelectedID).SingleOrDefault();
                    btnSalesMan.Text = emp.Name;
                    btnSalesMan.Tag = emp.id;
                    btnSalesMan.Refresh();
                }
            }
        }
        private void btnSalesType_Click(object sender, EventArgs e)
        {
            SelectSalesTypeView salesType = new SelectSalesTypeView(entSalesTypes);
            if (salesType.ShowDialog() == DialogResult.OK)
            {
                if (salesType.SelectedID != null)
                {
                    MasterValue stype = db.MasterValues.Where(x => x.id == salesType.SelectedID).SingleOrDefault();
                    btnSalesType.Text = stype.Name;
                    btnSalesType.Tag = stype.id;
                    btnSalesType.Refresh();
                    if (bindDTL.DataSource != null)
                    {
                        foreach (POSDTL dtl in entPOSDtls)
                        {
                            if (dtl.FK_ProductID != null)
                                TaxCalculations(dtl);
                        }
                        CalcNetTotal();
                    }
                    if (NewRecord)
                    {
                        GetSeqNo("");
                    }
                }
            }
        }
        private void btnDepo_Click(object sender, EventArgs e)
        {
            SelectDepoView depot = new SelectDepoView(entDepoBranches);
            if (depot.ShowDialog() == DialogResult.OK)
            {
                if (depot.SelectedID != null)
                {
                    Branch branch = db.Branches.Where(x => x.id == depot.SelectedID).SingleOrDefault();
                    btnDepo.Text = branch.Name;
                    btnDepo.Tag = branch.id;
                    btnDepo.Refresh();
                    GetSeqNo("");
                }
            }
        }
        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                FillBarcodeDetails(txtBarcode.Text);
                txtBarcode.Text = "";
                e.Handled = true;
            }
        }
        private void tmrGrandTotal_Tick(object sender, EventArgs e)
        {
            if (lblGrandAmount.ForeColor == Color.Green)
            {
                lblGrandAmount.ForeColor = Color.Red;
            }
            else
            {
                lblGrandAmount.ForeColor = Color.Green;
            }
            iTmr++;
            if (iTmr > 10)
            {
                iTmr = 0;
                tmrGrandTotal.Enabled = false;
            }
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (frmAdm.blnSuccess)
                {
                    POSSettingsView sett = new POSSettingsView();
                    if (sett.ShowDialog() == DialogResult.OK)
                    {
                        GlobalFunctions.fnLoadANILocalSettings();
                        initPoleDisplay();
                    }
                    // Impliment Code Here
                }
            }
        }
        private void btnOpenCashDrawer_Click(object sender, EventArgs e)
        {
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (frmAdm.blnSuccess)
                {
                    // Impliment Code Here
                }
            }
        }
        #endregion
        #region Form Events
        private void POSView_Load(object sender, EventArgs e)
        {
            iContextID =(int)EnContextID.ANI_POSView;
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                pnlLoyaltyDetails.Location = atACC.Common.atLocalSettings.Default.LoyaltyPanelLocationPOS;
                pnlLoyaltyDetails.Visible = atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails;
                btnShowLoyaltyHistory.Visible = true;
                btnShowLoyaltyDetails.Visible = true;
            }
            initEntities();
            LoadPoleDisplayEntity();
            initPoleDisplay();
            LoadSettings();
            LoadDefaultSettings();
            ApplyDefaultSettings();
            LoadGroups();
            ClearAll();
            GetSeqNo("");
            
        }
        private void POSView_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.D:
                        txtAddDiscPerc.Focus();
                        break;
                    case Keys.R:
                        txtAddnlRoundoff.Focus();
                        break;
                    case Keys.T:
                        btnTaxDetails_Click(sender, e);
                        break;
                    case Keys.F6:
                        btnSalesType_Click(sender, e);
                        break;
                    case Keys.M:
                        if (txtMobileNo.Enabled) { txtMobileNo.Focus(); }
                        break;
                    case Keys.L:
                        if (pnlLoyaltyDetails.Visible) { txtRedeemPoints.Focus(); }
                        break;
                }
                return;
            }
            switch (e.KeyCode)
            {
                case Keys.F3:
                    btnCustomer_Click(sender, e);
                    break;
                case Keys.F4:
                    btnSalesMan_Click(sender, e);
                    break;
                case Keys.F5:
                    btnDepo_Click(sender, e);
                    break;
                case Keys.F6:
                    btnHold_Click(sender, e);
                    break;
                case Keys.F7:
                    btnRetrive_Click(sender, e);
                    break;
                case Keys.F8:
                    btnSave_Click(sender, e);
                    break;
                case Keys.F12:
                    btnSaveAndPrint_Click(sender, e);
                    break;
                case Keys.F9:
                    txtItemSearch.Focus();
                    break;
                case Keys.F10:
                    txtBarcode.Focus();
                    break;
                case Keys.F11:
                    btnCashPay_Click(sender, e);
                    break;
                case Keys.F1:
                    btnCardPay_Click(sender, e);
                    break;
                case Keys.F2:
                    dgItems.Focus();
                    break;
            }
           
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
           
            ClearAll();
            GetSeqNo("");
           
           
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveAndPrint(EnSaveType.Save);
            
        }
        private void btnFind_Click(object sender, EventArgs e)
        {
            FindInvoicesView find = new FindInvoicesView(EnSaveType.Save);
            if (find.ShowDialog() == DialogResult.OK)
            {
                ReLoadData(find.SelectedID);
                
            }
        }
        private void btnSaveAndPrint_Click(object sender, EventArgs e)
        {
            if (!ValidateSave()) { return; }
            POSPaymentView payment = new POSPaymentView(entPOSPayments,lblGrandAmount.Value,NumberFormat,blnPartyUnderCashInHand);
            if (payment.ShowDialog() == DialogResult.OK)
            {
                SaveAndPrint(EnSaveType.Payments);   
            }
        }
        private void btnHold_Click(object sender, EventArgs e)
        {
            SaveData(EnSaveType.Hold);
            ClearAll();
            GetSeqNo("");
        }
        private void btnRetrive_Click(object sender, EventArgs e)
        {
            FindInvoicesView find = new FindInvoicesView(EnSaveType.Hold);
            if (find.ShowDialog() == DialogResult.OK)
            {
                ReLoadData(find.SelectedID);
            }
        }    
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (NewRecord) { return; }
                atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
                if (frmAdm.ShowDialog() == DialogResult.OK)
                {
                    if (!frmAdm.blnSuccess)
                    {
                        return;
                    }
                }
                if (GlobalFunctions.blnVoucherCancelling)
                {
                    CancelInvoice();
                }
                else
                {
                    DeleteInvoice();
                }
                ClearAll();
                GetSeqNo("");
                
            }
            catch (Exception ex)
            {
                atMessageBox.Show(ex.Message);
            }
        }
        private void txtAddDiscPerc_KeyUp(object sender, KeyEventArgs e)
        {
            SplitAdditionalDiscount(true);
            fnRefreshOnDiscount();
        }
        private void txtAddDisc_KeyUp(object sender, KeyEventArgs e)
        {
            CalculateAdditionalDiscountPercentage();
            SplitAdditionalDiscount(false);
            fnRefreshOnDiscount();
        }
        private void btnTaxDetails_Click(object sender, EventArgs e)
        {
            POSTaxDetailsView frm = new POSTaxDetailsView(entPOSDtls);
            frm.ShowDialog();
        }
        private void txtItemSearch_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.F9) { return; }
            if (e.KeyCode == Keys.F8) { return; }
            e.Handled = true;
            ItemSearchView frm = new ItemSearchView(((char)e.KeyValue).ToString(), ENMVMTTransactionType.Sales,ENMVMTTransactionType.Sales);
            frm.StartPosition = FormStartPosition.Manual;
            frm.Top = txtItemSearch.Top;
            frm.Left = txtItemSearch.Left;
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                int SelectedProductRateID;
                SelectedProductRateID = frm.SelectedProductRateID;
                int _SelectedProductID = frm.selectedProductID;
                if (SelectedProductRateID != 0)
                {
                    FillProductRateBarcode(SelectedProductRateID);
                }
                else
                {
                  Product product = db.Products.Where(x => x.id == _SelectedProductID).SingleOrDefault();
                  if (product != null)
                  {
                      POSDTL _posdtl = AddProduct(product);
                      if (GlobalFunctions.blnShowRateEditWindow)
                      {
                          EditPOSItem(_posdtl);
                      }
                  }
                }
            }
            
            txtItemSearch.Text = "";
        }
        private void txtAddnlRoundoff_KeyUp(object sender, KeyEventArgs e)
        {
            CalcGrandTotal();
        }
        #endregion
        #region Grid Methods
        private POSDTL getCurrent()
        {
            try
            {

                if (dgItems.CurrentRow != null)
                {
                    POSDTL posDTL = (POSDTL)dgItems.CurrentRow.DataBoundItem;
                    return posDTL;
                }
                else
                {
                    return null;
                }
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }
#endregion
        #region Grid Events
        private void dgItems_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            POSDTL posdtl =getCurrent();
            EditPOSItem(posdtl);
           
        }
        private void dgItems_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Add:
                    btnPlus_Click(sender, e);
                    break;
                case Keys.Subtract:
                    btnMinus_Click(sender, e);
                    break;
            }
            if (e.KeyCode == Keys.Delete)
            {
                if (dgItems.CurrentRow != null)
                {
                    if (atMessageBox.Show("Are you sure to delete this item?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    {
                        return;
                    }
                  dgItems.Rows.Remove(dgItems.CurrentRow); 
                }
                CalcNetTotal(true);
                fnRefreshDisplay(null);
            }
        }
        #endregion
        #region Instant Payment Methods
        private void CashPay()
        {
            POSPayment entcashPay = entPOSPayments.Where(x => x.isCash == true).FirstOrDefault();
            decimal dcmPaid = 0;
            if (entcashPay != null)
            {
                dcmPaid = entcashPay.Payment.ToDecimal();
            }
            PaymentDenominations frm = new PaymentDenominations(lblGrandAmount.Value, NumberFormat, dcmPaid);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                
                if (frm.dcmTendered == 0) { return; }
                entPOSPayments.Clear();
                if (!blnPartyUnderCashInHand)
                {
                    AddCashPayment(frm.dcmTendered);
                }
                SaveAndPrint(EnSaveType.Payments);   
            }
        }
        private void OtherPay(ENMVInstrumentType instrumentType)
        {
            POSPayment otherPay = entPOSPayments.Where(x => x.FK_MVInstrumentTypeID == (int)instrumentType).FirstOrDefault();
            CardPaymentView frm = new CardPaymentView(lblGrandAmount.Value, NumberFormat, instrumentType, otherPay);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                if (frm.dcmTenderAmount == 0) { return; }
                entPOSPayments.Clear();
                AddOtherPayment(frm.dcmTenderAmount, instrumentType, frm.iCardTypeID, frm.sInstrumentNo, frm.dtInstrument, frm.iInstrumentStatus);
                SaveAndPrint(EnSaveType.Payments);   
            }
        }
        private void AddCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment = new POSPayment();
            payment.id = entPOSPayments.Count + 1 *-1;
            payment.isCash = true;
            payment.Payment = dcmPaidAmount;
            entPOSPayments.Add(payment);
        }
        private void AddOtherPayment(decimal dcmPaidAmount, ENMVInstrumentType instrumentType, int? iCardType, string sInstrumentNo, DateTime? instrumentDate, Int16? blnInstrumentStatus)
        {
            POSPayment payment = new POSPayment();
            payment.id = entPOSPayments.Count + 1 *-1;
            payment.isCash = false;
            payment.Payment = dcmPaidAmount;
            payment.FK_MVInstrumentTypeID = (int)instrumentType;
            payment.InstrumentNo = sInstrumentNo;
            payment.InstrumentDate = instrumentDate;
            payment.InstrumentStatus = blnInstrumentStatus;
            entPOSPayments.Add(payment);
        }
        private void UpdateCashPayment(decimal dcmPaidAmount)
        {
            POSPayment payment = entPOSPayments.Where(x => x.FK_MVInstrumentTypeID == null).SingleOrDefault();
            decimal dcmCurrent = payment.Payment.ToDecimal();
            payment.Payment = dcmCurrent + dcmPaidAmount;
        }
        #endregion

        #region Account Posting
        private void PostVoucher()
        {

            List<SlabAccountSetting> entSlabAccountSettings=new List<SlabAccountSetting>();
            entSlabAccountSettings=db.SlabAccountSettings.ToList();
            bool blnNewRecord;
            if (NewRecord)
            {
                entVoucherHdr = new VoucherHDR();
                entVoucherHdrPayment = new VoucherHDR();
                blnNewRecord = true;
            }
            else
            {
                if (entPOSHdr.FK_VoucherHdrID != null && entPOSHdr.FK_VoucherHdrID != 0)
                {
                    entVoucherHdr = db.VoucherHDRs.Where(x => x.id == entPOSHdr.FK_VoucherHdrID).SingleOrDefault();
                    blnNewRecord = false;  
                }
                else
                {
                    entVoucherHdr = new VoucherHDR();
                    blnNewRecord = true;  
                }
            }
            List<VoucherDTL> entVoucherDtls=new List<VoucherDTL>();
            int CashorPartyAccountID = btnCustomer.Tag.ToString2().ToInt32();
            int iSalesAccountID = iDefaultSalesAccount;
            int iTax1AccountID=aniHelper.getAccountIDofTax1Sales(entSlabAccountSettings);
            int iTax2AccountID=aniHelper.getAccountIDofTax2Sales(entSlabAccountSettings);
            int iTax3AccountID=aniHelper.getAccountIDofTax3Sales(entSlabAccountSettings);
            int iAddnlTaxAccountID=aniHelper.getAccountIDofAdditionalTaxSales(entSlabAccountSettings);
            int iVatAccountID = aniHelper.getAccountIDofVATSales(entSlabAccountSettings);
            int iCGSTAccountID=aniHelper.getAccountIDofCGSTSales(entSlabAccountSettings);
            int iSGSTAccountID=aniHelper.getAccountIDofSGSTSales(entSlabAccountSettings);
            int iIGSTAccountID=aniHelper.getAccountIDofIGSTSales(entSlabAccountSettings);
            int iDiscountAccountID = aniHelper.getAccountIDofDiscountSales(entSlabAccountSettings);
            int iExiseDutyAccountID = aniHelper.getAccountIDofExciseSales(entSlabAccountSettings);
            int iRoundoffSalesID = aniHelper.getAccountIDofRoundoffSales(entSlabAccountSettings);
            
            AccountLedger entSalesAccount = db.AccountLedgers.Where(x => x.id == iSalesAccountID).SingleOrDefault();
            decimal dcTotalRoundoff = lblRoundoff.Value - txtAddnlRoundoff.Value;
            decimal dcmGrandTotal = lblGrandAmount.Value;
            decimal dcExRate = 1;
            bool isOtherPaymentFound = entPOSPayments.Where(x => x.isCash == false).Any();
            decimal dcmPartyAmount,dcmOtherPaymentSum;
            if (blnPartyUnderCashInHand && isOtherPaymentFound)
            {
                dcmOtherPaymentSum = entPOSPayments.Where(x => x.isCash == false).Sum(x => x.Payment).ToDecimal();
                dcmPartyAmount = dcmGrandTotal - dcmOtherPaymentSum;
            }
            else
            {
                dcmPartyAmount = lblGrandAmount.Value;
            }
            //Voucher Hdr Entry
            aniHelper.DecorateVoucherHdr(entVoucherHdr, iContextID, "", dtVoucherDate.Value
                , iCurrencyID, lblGrandAmount.Value, txtVoucherNo.Text, "POS");
            // Debit Bill Amount to Party or Cash Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, CashorPartyAccountID, entSalesAccount.LedgerName, dcExRate, dcmPartyAmount, dcmPartyAmount);
            //Debit Gross Amount to Sales Account
            aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSalesAccountID, btnCustomer.Text, dcExRate, (lblGross.Value * dcExRate) * (-1), lblGross.Value * (-1));
            decimal dcmTax1, dcmTax2, dcmTax3, dcmExciseDuty, dcmVat, dcmCGST, dcmSGST, dcmIGST, dcmAddnlTax;
            dcmTax1 = entPOSDtls.Sum(x => x.Tax1Amount).ToDecimal();
            dcmTax2 = entPOSDtls.Sum(x => x.Tax2Amount).ToDecimal();
            dcmTax3 = entPOSDtls.Sum(x => x.Tax3Amount).ToDecimal();
            dcmExciseDuty = entPOSDtls.Sum(x => x.ExciseAmount).ToDecimal();
            dcmVat = entPOSDtls.Sum(x => x.VATAmount).ToDecimal();
            dcmCGST = entPOSDtls.Sum(x => x.CGSTAmount).ToDecimal();
            dcmSGST = entPOSDtls.Sum(x => x.SGSTAmount).ToDecimal();
            dcmIGST = entPOSDtls.Sum(x => x.IGSTAmount).ToDecimal();
            dcmAddnlTax = entPOSDtls.Sum(x => x.AddnlTaxAmount).ToDecimal();
            //Tax1 Posting
            if (dcmTax1 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax1AccountID, btnCustomer.Text, dcExRate, (dcmTax1 * dcExRate) * (-1), dcmTax1 * (-1));
            // Tax2 Posting
            if (dcmTax2 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax2AccountID, btnCustomer.Text, dcExRate, (dcmTax2 * dcExRate) * (-1), dcmTax2 * (-1));
            // Tax3 Posting
            if (dcmTax3 != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iTax3AccountID, btnCustomer.Text, dcExRate, (dcmTax3 * dcExRate) * (-1), dcmTax3 * (-1));
            //Excise Duty
            if (dcmExciseDuty != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iExiseDutyAccountID, btnCustomer.Text, dcExRate, (dcmExciseDuty * dcExRate) * (-1), dcmExciseDuty * (-1));
            // Credit Total Discount 
            if (lblTotDiscount.Value != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountAccountID, btnCustomer.Text, dcExRate, (lblTotDiscount.Value * dcExRate), lblTotDiscount.Value);
            // Round off Posting
            if(dcTotalRoundoff!=0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iRoundoffSalesID, btnCustomer.Text, dcExRate, (dcTotalRoundoff * dcExRate), dcTotalRoundoff);
            //Debit Vat
            if (dcmVat != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iVatAccountID, btnCustomer.Text, dcExRate, (dcmVat * dcExRate) * (-1), dcmVat * (-1));
            //Debit CGST
            if (dcmCGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iCGSTAccountID, btnCustomer.Text, dcExRate, (dcmCGST * dcExRate) * (-1), dcmCGST * (-1));
            //Debit SGST
            if (dcmSGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iSGSTAccountID, btnCustomer.Text, dcExRate, (dcmSGST * dcExRate) * (-1), dcmSGST * (-1));
            //Debit IGST
            if (dcmIGST != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iIGSTAccountID, btnCustomer.Text, dcExRate, (dcmIGST * dcExRate) * (-1), dcmIGST * (-1));
            //AddnlTax
            if (dcmAddnlTax != 0)
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iAddnlTaxAccountID, btnCustomer.Text, dcExRate, (dcmAddnlTax * dcExRate) * (-1), dcmAddnlTax * (-1));
            // Credit Total Discount 
            if (entLoyaltyTransaction != null && entLoyaltyTransaction.LoyaltyDiscount > 0)
            {
                int iDiscountOnLoyalty = (int)ENAccountLedgers.DiscountOnLoyalty_39;
                aniHelper.AddVoucherDtl(entVoucherDtls, 0, iDiscountOnLoyalty, btnCustomer.Text, dcExRate, (entLoyaltyTransaction.LoyaltyDiscount.ToDecimal() * dcExRate), entLoyaltyTransaction.LoyaltyDiscount.ToDecimal());
            }
            aniHelper.PostVoucher(blnNewRecord, entVoucherHdr, entVoucherDtls, ref db,false);

            #region Payment Posting
            if (entPOSHdr.FK_PaymentHDRID != null && entPOSHdr.FK_PaymentHDRID != 0)
            {
                aniHelper.DeleteVoucher(entPOSHdr.FK_PaymentHDRID, ref db);
            }
            entVoucherHdrPayment = new VoucherHDR();
            List<VoucherDTL> entVoucherDtlsPayment = new List<VoucherDTL>();
            if (entPOSPayments.Count() > 0) // Payment Found
            {
                if (entVoucherHdrPayment.id == 0)
                {
                    entVoucherHdrPayment.id = -1;
                }
                //Voucher Hdr Entry
                aniHelper.DecorateVoucherHdr(entVoucherHdrPayment, iContextID, "", dtVoucherDate.Value
                    , iCurrencyID, lblGrandAmount.Value, txtVoucherNo.Text, "POS-PAY");
                
            }
            foreach (POSPayment payment in entPOSPayments)
            {
                #region isCash
                if (payment.isCash.toBool()) // Cash Payment
                {
                    if (!blnPartyUnderCashInHand)
                    {
                        // Debit to Cash Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CashAccount_10, btnCustomer.Text, dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                        // Credit From Party Account
                        aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Cash Account", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                    }
                    
                }
                #endregion
                #region Non Cash
                else
                {
                        if (payment.FK_MVInstrumentTypeID ==(int)ENMVInstrumentType.CreditCard)
                        {
                            // Debit to Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16,"Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                            }
                            //Debit to Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1,iDefaultBankAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                            //Credit From Credit Card Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.CreditCardReceived_16, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.Cheque)
                        {
                            //Debit to Cheque Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, "Sales Account", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                            if (!blnPartyUnderCashInHand)
                            {
                                // Credit From Party Account
                                aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, "Credit Card Received", dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                            }
                            //Debit to Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iDefaultBankAccountID, "Cheque Received", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                            //Credit From Cheque Received
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, (int)ENAccountLedgers.ChequesReceived_15, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                        }
                        else if (payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.DD
                            || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.OnlineBanking || payment.FK_MVInstrumentTypeID == (int)ENMVInstrumentType.EWallet)
                        {
                            //Debit to Bank Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, iDefaultBankAccountID, "Other Payment", dcExRate, payment.Payment.ToDecimal(), payment.Payment.ToDecimal());
                            //Credit From Party Account
                            aniHelper.AddVoucherDtl(entVoucherDtlsPayment, -1, CashorPartyAccountID, entDefaultBank.Name, dcExRate, payment.Payment.ToDecimal() * (-1), payment.Payment.ToDecimal() * (-1));
                        }
                }
                #endregion
            }
            if (entVoucherDtlsPayment.Count > 0)
            {
                aniHelper.PostVoucher(true, entVoucherHdrPayment, entVoucherDtlsPayment, ref db, false);
            }
            #endregion


            
            
        }

        #endregion

        private void btnCashPay_Click(object sender, EventArgs e)
        {
            CashPay();
        }

        private void btnCardPay_Click(object sender, EventArgs e)
        {
            OtherPay(ENMVInstrumentType.CreditCard);
        }

        private void txtMobileNo_KeyUp(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Home) { return; }
            if (e.KeyCode == Keys.End) { return; }
            if (e.KeyCode == Keys.Back) { return; }
            if (e.KeyCode == Keys.Return) { return; }
            if (e.KeyCode == Keys.Escape) { return; }
            if (e.KeyCode == Keys.F9) { return; }
            if (e.KeyCode == Keys.F8) { return; }
            if (chCurrentMobileNoKey == "") { return; }
            e.Handled = true;
            LoyaltyCustomerSearchView frm = new LoyaltyCustomerSearchView(chCurrentMobileNoKey, true, btnCustomer.Tag.ToInt32());
            frm.StartPosition = FormStartPosition.Manual;
            frm.Top = txtMobileNo.Top;
            frm.Left = txtMobileNo.Left;
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtMobileNo.Text = frm.SelectedMobileNo;
                txtPartyName.Text = frm.SelectedCustomerName;
                if (entLoyaltyTransaction == null)
                {
                    entLoyaltyTransaction = new LoyaltyTransaction();
                }
                if (frm.SelectedCardID != 0)
                {
                    entLoyaltyTransaction.FK_LoyaltyCardID = frm.SelectedCardID;
                }
                entLoyaltyTransaction.FK_LoyaltyCustomerID = frm.SelectedCustomerID;
                lblPreviousBillPoints.Value = getAvailablePoints();
                 SplitAdditionalDiscount(false);
                 txtRedeemPoints.Value = 0;
                 lblLoyaltyDiscount.Value = 0;
                 lblLoyaltyDiscountPercentage.Value = 0;
                 CalcGrandTotal();
            }
            chCurrentMobileNoKey = "";
        }

        private void txtMobileNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            chCurrentMobileNoKey = e.KeyChar.ToString();
        }

        private void txtRedeemPoints_Validating(object sender, CancelEventArgs e)
        {
            getPointDiscount();
            CalcGrandTotal();
        }

        private void btnShowLoyaltyDetails_Click(object sender, EventArgs e)
        {
            pnlLoyaltyDetails.Visible = !pnlLoyaltyDetails.Visible;
        }

        private void btnShowLoyaltyHistory_Click(object sender, EventArgs e)
        {
            if (entLoyaltyTransaction == null) { atMessageBox.Show("Select Customer!"); return; }
            if (entLoyaltyTransaction.FK_LoyaltyCustomerID == null) { atMessageBox.Show("Select Customer!"); return; }
            LoyaltyPointHistoryView frm = new LoyaltyPointHistoryView(entLoyaltyTransaction.FK_LoyaltyCustomerID.toInt32(), dtVoucherDate.Value);
            if (frm.ShowDialog() == DialogResult.OK)
            {

            }
        }

        private void btnLoyaltyClose_Click(object sender, EventArgs e)
        {
            pnlLoyaltyDetails.Visible = false;
        }

        private void POSView_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (GlobalFunctions.blnEnableLoyaltyCard)
            {
                atACC.Common.atLocalSettings.Default.blnVisibleLoyaltyDetails = pnlLoyaltyDetails.Visible;
                if (pnlLoyaltyDetails.Location.X > 0 && pnlLoyaltyDetails.Location.Y > 0)
                {
                    atACC.Common.atLocalSettings.Default.LoyaltyPanelLocationPOS = pnlLoyaltyDetails.Location;
                }
            }
        }

        private void dgItems_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void btnWeighScale_Click(object sender, EventArgs e)
        {
            atACC.ADM.Tools.AdminVerificationView frmAdm = new atACC.ADM.Tools.AdminVerificationView();
            if (frmAdm.ShowDialog() == DialogResult.OK)
            {
                if (frmAdm.blnSuccess)
                {
                    WeighScaleSettingView sett = new WeighScaleSettingView();
                    if (sett.ShowDialog() == DialogResult.OK)
                    {
                        using (SettingsDbEntities sdb = new SettingsDbEntities())
                        {
                            _weighScale = sdb.WeighScales.SingleOrDefault();
                        }
                    }

                }
            }
        }
        #region Pending Works
        // Weiugh Scale
        // User Wise Settings
        // Loyalty Card
        

        #endregion

    }
}
